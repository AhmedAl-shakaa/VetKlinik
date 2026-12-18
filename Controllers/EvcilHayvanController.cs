using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

[Authorize]   // every action requires login
public class EvcilHayvanController : Controller
{
    private readonly IEvcilHayvanServisi _servis;
    public EvcilHayvanController(IEvcilHayvanServisi servis) => _servis = servis;

    // User id comes from the signed Identity cookie — cannot be faked like a URL or form value
    private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool Admin => User.IsInRole(Roller.Admin);

    private void TarihKontrol(EvcilHayvanFormVM vm)
    {
        if (vm.DogumTarihi > DateTime.Today)
            ModelState.AddModelError(nameof(vm.DogumTarihi), "Doğum tarihi gelecekte olamaz.");
    }

    // NEW: shared server-side validation for vaccine add + edit
    private static string? AsiHatasi(string? asiAdi, DateTime? yapildigiTarih, DateTime? sonrakiDoz)
    {
        if (string.IsNullOrWhiteSpace(asiAdi) || asiAdi.Trim().Length > 60)
            return "Aşı adı zorunludur (en fazla 60 karakter).";
        if (yapildigiTarih == null || yapildigiTarih > DateTime.Today)
            return "Yapıldığı tarih zorunludur ve gelecekte olamaz.";
        if (sonrakiDoz != null && sonrakiDoz <= yapildigiTarih)
            return "Sonraki doz, yapıldığı tarihten sonra olmalıdır.";
        return null;
    }

    public async Task<IActionResult> Index() =>
        View(await _servis.ListeAsync(KullaniciId, Admin));

    public async Task<IActionResult> Detay(int id)
    {
        var e = await _servis.BulAsync(id, KullaniciId, Admin);
        if (e == null) return NotFound();   // 404, not 403: don't reveal that the id exists
        return View(e);
    }

    // ───────── ADD (members only: the pet's owner is the logged-in member) ─────────
    [Authorize(Roles = Roller.Uye)]
    public IActionResult Ekle() => View(new EvcilHayvanFormVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Uye)]
    public async Task<IActionResult> Ekle(EvcilHayvanFormVM vm)
    {
        TarihKontrol(vm);
        if (!ModelState.IsValid) return View(vm);

        var e = new EvcilHayvan
        {
            Ad = vm.Ad!.Trim(),
            Tur = vm.Tur!.Trim(),
            Irk = vm.Irk!.Trim(),
            DogumTarihi = DateOnly.FromDateTime(vm.DogumTarihi!.Value),
            Kilo = vm.Kilo!.Value,
            SahipId = KullaniciId          // owner from the cookie
        };
        await _servis.EkleAsync(e);
        TempData["Mesaj"] = $"{e.Ad} eklendi.";
        return RedirectToAction(nameof(Detay), new { id = e.Id });
    }

    // ───────── EDIT ─────────
    public async Task<IActionResult> Duzenle(int id)
    {
        var e = await _servis.BulAsync(id, KullaniciId, Admin);
        if (e == null) return NotFound();

        ViewData["Id"] = id;
        return View(new EvcilHayvanFormVM
        {
            Ad = e.Ad, Tur = e.Tur, Irk = e.Irk,
            DogumTarihi = e.DogumTarihi.ToDateTime(TimeOnly.MinValue),
            Kilo = e.Kilo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, EvcilHayvanFormVM vm)
    {
        TarihKontrol(vm);
        if (!ModelState.IsValid) { ViewData["Id"] = id; return View(vm); }

        // Ownership re-checked on POST too: a forged POST to /Duzenle/3 gets 404
        var e = await _servis.BulAsync(id, KullaniciId, Admin);
        if (e == null) return NotFound();

        e.Ad = vm.Ad!.Trim();
        e.Tur = vm.Tur!.Trim();
        e.Irk = vm.Irk!.Trim();
        e.DogumTarihi = DateOnly.FromDateTime(vm.DogumTarihi!.Value);
        e.Kilo = vm.Kilo!.Value;
        await _servis.KaydetAsync();       // change tracking -> UPDATE only changed columns

        TempData["Mesaj"] = "Bilgiler güncellendi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    // ───────── DELETE ─────────
    public async Task<IActionResult> Sil(int id)
    {
        var e = await _servis.BulAsync(id, KullaniciId, Admin);
        if (e == null) return NotFound();
        ViewData["Silinemez"] = await _servis.RandevusuVarMiAsync(id);
        return View(e);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var e = await _servis.BulAsync(id, KullaniciId, Admin);
        if (e == null) return NotFound();

        if (await _servis.RandevusuVarMiAsync(id))
        {
            TempData["Hata"] = "Bu hayvanın randevuları olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }
        await _servis.SilAsync(e);
        TempData["Mesaj"] = "Kayıt silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ───────── VACCINE RECORDS ─────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiEkle(int evcilHayvanId, string? asiAdi, DateTime? yapildigiTarih, DateTime? sonrakiDoz)
    {
        // First: is this pet mine? (hidden field can be edited in the browser)
        var e = await _servis.BulAsync(evcilHayvanId, KullaniciId, Admin);
        if (e == null) return NotFound();

        var hata = AsiHatasi(asiAdi, yapildigiTarih, sonrakiDoz);   // NEW: shared check
        if (hata != null)
        {
            TempData["Hata"] = hata;
            return RedirectToAction(nameof(Detay), new { id = evcilHayvanId });
        }

        await _servis.AsiEkleAsync(new AsiKaydi
        {
            EvcilHayvanId = evcilHayvanId,
            AsiAdi = asiAdi!.Trim(),
            YapildigiTarih = DateOnly.FromDateTime(yapildigiTarih!.Value),
            SonrakiDoz = sonrakiDoz == null ? null : DateOnly.FromDateTime(sonrakiDoz.Value)
        });
        TempData["Mesaj"] = "Aşı kaydı eklendi.";
        return RedirectToAction(nameof(Detay), new { id = evcilHayvanId });
    }

    // NEW: edit vaccine record (GET)
    public async Task<IActionResult> AsiDuzenle(int id)
    {
        var asi = await _servis.AsiBulAsync(id, KullaniciId, Admin);
        if (asi == null) return NotFound();
        return View(asi);
    }

    // NEW: edit vaccine record (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiDuzenle(int id, string? asiAdi, DateTime? yapildigiTarih, DateTime? sonrakiDoz)
    {
        // Ownership re-checked on POST (forged POST -> 404)
        var asi = await _servis.AsiBulAsync(id, KullaniciId, Admin);
        if (asi == null) return NotFound();

        var hata = AsiHatasi(asiAdi, yapildigiTarih, sonrakiDoz);
        if (hata != null)
        {
            TempData["Hata"] = hata;
            return RedirectToAction(nameof(AsiDuzenle), new { id });
        }

        asi.AsiAdi = asiAdi!.Trim();
        asi.YapildigiTarih = DateOnly.FromDateTime(yapildigiTarih!.Value);
        asi.SonrakiDoz = sonrakiDoz == null ? null : DateOnly.FromDateTime(sonrakiDoz.Value);
        await _servis.KaydetAsync();   // change tracking -> UPDATE

        TempData["Mesaj"] = "Aşı kaydı güncellendi.";
        return RedirectToAction(nameof(Detay), new { id = asi.EvcilHayvanId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiSil(int id)
    {
        int? hayvanId = await _servis.AsiSilAsync(id, KullaniciId, Admin);
        if (hayvanId == null) return NotFound();
        TempData["Mesaj"] = "Aşı kaydı silindi.";
        return RedirectToAction(nameof(Detay), new { id = hayvanId });
    }
}