using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

[Authorize]
public class RandevuController : Controller
{
    private readonly IRandevuServisi _servis;
    private readonly IEvcilHayvanServisi _hayvanServisi;
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IVeterinerServisi _veterinerServisi;

    public RandevuController(IRandevuServisi servis, IEvcilHayvanServisi hayvanServisi,
                             IHizmetServisi hizmetServisi, IVeterinerServisi veterinerServisi)
    {
        _servis = servis;
        _hayvanServisi = hayvanServisi;
        _hizmetServisi = hizmetServisi;
        _veterinerServisi = veterinerServisi;
    }

    private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool Admin => User.IsInRole(Roller.Admin);

    private async Task<int?> VetIdAsync() =>
        User.IsInRole(Roller.Veteriner) ? await _servis.VeterinerIdBulAsync(KullaniciId) : null;

    public async Task<IActionResult> Index() =>
        View(await _servis.ListeAsync(KullaniciId, Admin, await VetIdAsync()));

    public async Task<IActionResult> Detay(int id)
    {
        var r = await _servis.BulAsync(id, KullaniciId, Admin, await VetIdAsync());
        if (r == null) return NotFound();   // someone else's appointment -> 404
        return View(r);
    }

    // ───────── BOOKING: step 1 = GET (search slots), step 2 = POST (book) ─────────
    [Authorize(Roles = Roller.Uye)]
    public async Task<IActionResult> Olustur(int? hizmetId, int? veterinerId, DateTime? tarih)
    {
        var vm = new RandevuOlusturVM
        {
            HizmetId = hizmetId,
            VeterinerId = veterinerId,
            Tarih = tarih ?? DateTime.Today.AddDays(1),
            Hayvanlar = await _hayvanServisi.ListeAsync(KullaniciId, false),   // only MY pets
            Hizmetler = (await _hizmetServisi.HepsiAsync()).ToList()
        };

        // Only vets who offer the chosen service
        var vetSorgu = _veterinerServisi.SorguHizmetlerle();
        if (hizmetId != null)
            vetSorgu = vetSorgu.Where(v => v.Hizmetler.Any(h => h.Id == hizmetId));
        vm.Veterinerler = await vetSorgu.OrderBy(v => v.AdSoyad).ToListAsync();

        if (hizmetId != null && veterinerId != null && tarih != null)
        {
            vm.Arandi = true;
            vm.Saatler = await _servis.UygunSaatlerAsync(veterinerId.Value, hizmetId.Value, DateOnly.FromDateTime(tarih.Value));
        }
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Uye)]
    public async Task<IActionResult> Olustur(int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic)
    {
        var (randevu, hata) = await _servis.OlusturAsync(evcilHayvanId, hizmetId, veterinerId, baslangic, KullaniciId);
        if (hata != null)
        {
            TempData["Hata"] = hata;
            return RedirectToAction(nameof(Olustur), new { hizmetId, veterinerId, tarih = baslangic.ToString("yyyy-MM-dd") });
        }
        TempData["Mesaj"] = "Randevu talebiniz alındı, onay bekleniyor.";
        return RedirectToAction(nameof(Index));
    }

    // ───────── APPROVE / REJECT (admin or the appointment's vet) ─────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin + "," + Roller.Veteriner)]   // comma = OR
    public async Task<IActionResult> DurumDegistir(int id, RandevuDurum durum)
    {
        bool tamam = await _servis.DurumDegistirAsync(id, durum, Admin, await VetIdAsync());
        TempData[tamam ? "Mesaj" : "Hata"] = tamam ? "Randevu durumu güncellendi." : "Bu işlem yapılamaz.";
        return RedirectToAction(nameof(Index));
    }

    // ───────── EXAM NOTE (only the appointment's vet) ─────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Veteriner)]
    public async Task<IActionResult> NotKaydet(int id, string? not)
    {
        int? vetId = await VetIdAsync();
        if (vetId == null) return Forbid();

        if (string.IsNullOrWhiteSpace(not) || not.Trim().Length > 1000)
        {
            TempData["Hata"] = "Muayene notu zorunludur (en fazla 1000 karakter).";
            return RedirectToAction(nameof(Detay), new { id });
        }

        bool tamam = await _servis.NotKaydetAsync(id, not.Trim(), vetId.Value);
        if (!tamam) return NotFound();

        TempData["Mesaj"] = "Muayene notu kaydedildi, randevu tamamlandı.";
        return RedirectToAction(nameof(Detay), new { id });
    }
    
        // ───────── CANCEL / DELETE ─────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin + "," + Roller.Uye)]   // vets cannot delete
    public async Task<IActionResult> Sil(int id)
    {
        var hata = await _servis.SilAsync(id, KullaniciId, Admin);
        TempData[hata == null ? "Mesaj" : "Hata"] = hata ?? "Randevu silindi.";
        return RedirectToAction(nameof(Index));
    }
}