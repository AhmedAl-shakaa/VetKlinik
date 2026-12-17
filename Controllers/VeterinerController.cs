using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers;

public class VeterinerController : Controller
{
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IHizmetServisi _hizmetServisi;

    // Two services injected: vets, and services (for the filter dropdown)
    public VeterinerController(IVeterinerServisi veterinerServisi, IHizmetServisi hizmetServisi)
    {
        _veterinerServisi = veterinerServisi;
        _hizmetServisi = hizmetServisi;
    }

    // GET /Veteriner?hizmetId=2  -> vets who offer service 2
    public async Task<IActionResult> Index(int? hizmetId)
    {
        // IQueryable with Include: services come in the same query (no N+1)
        IQueryable<Veteriner> sorgu = _veterinerServisi.SorguHizmetlerle();

        // Filter through the many-to-many relation -> SQL "EXISTS (... join table ...)"
        if (hizmetId is not null)
            sorgu = sorgu.Where(v => v.Hizmetler.Any(h => h.Id == hizmetId));

        var vm = new VeterinerListeVM
        {
            HizmetId = hizmetId,
            Veterinerler = await sorgu.OrderBy(v => v.AdSoyad).ToListAsync(),   // executed here
            Hizmetler = await _hizmetServisi.HepsiAsync()
        };

        return View(vm);
    }

    // GET /Veteriner/Detay/1
    public async Task<IActionResult> Detay(int? id)
    {
        if (id is null) return NotFound();

        var veteriner = await _veterinerServisi.DetayGetirAsync(id.Value);
        if (veteriner is null) return NotFound();

        return View(veteriner);
    }

    // Refills display-only lists (they are not posted by the form)
    private async Task DoldurAsync(VeterinerFormVM vm, int? id = null)
    {
        vm.TumHizmetler = (await _hizmetServisi.HepsiAsync()).ToList();
        if (id.HasValue)
        {
            var v = await _veterinerServisi.DetayGetirAsync(id.Value);
            vm.Musaitlikler = v?.Musaitlikler.ToList() ?? new();
        }
    }

    // ───────── ADD ─────────
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> Ekle()
    {
        var vm = new VeterinerFormVM();
        await DoldurAsync(vm);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> Ekle(VeterinerFormVM vm)
    {
        if (vm.SeciliHizmetIdler.Count == 0)
            ModelState.AddModelError(nameof(vm.SeciliHizmetIdler), "En az bir hizmet seçilmelidir.");

        if (!ModelState.IsValid)
        {
            await DoldurAsync(vm);
            return View(vm);
        }

        var v = new Veteriner { AdSoyad = vm.AdSoyad!.Trim(), Uzmanlik = vm.Uzmanlik!.Trim() };
        await _veterinerServisi.EkleAsync(v, vm.SeciliHizmetIdler);

        TempData["Mesaj"] = $"{v.AdSoyad} eklendi. Şimdi çalışma saatlerini ekleyin.";
        return RedirectToAction(nameof(Duzenle), new { id = v.Id });   // PRG; v.Id filled by SaveChanges
    }

    // ───────── EDIT ─────────
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> Duzenle(int id)
    {
        var v = await _veterinerServisi.DetayGetirAsync(id);
        if (v == null) return NotFound();

        var vm = new VeterinerFormVM
        {
            AdSoyad = v.AdSoyad,
            Uzmanlik = v.Uzmanlik,
            SeciliHizmetIdler = v.Hizmetler.Select(h => h.Id).ToList()   // pre-check current services
        };
        await DoldurAsync(vm, id);
        ViewData["Id"] = id;
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> Duzenle(int id, VeterinerFormVM vm)   // id from URL, not from form
    {
        if (vm.SeciliHizmetIdler.Count == 0)
            ModelState.AddModelError(nameof(vm.SeciliHizmetIdler), "En az bir hizmet seçilmelidir.");

        if (!ModelState.IsValid)
        {
            await DoldurAsync(vm, id);
            ViewData["Id"] = id;
            return View(vm);
        }

        bool bulundu = await _veterinerServisi.GuncelleAsync(id, vm.AdSoyad!.Trim(), vm.Uzmanlik!.Trim(), vm.SeciliHizmetIdler);
        if (!bulundu) return NotFound();

        TempData["Mesaj"] = "Veteriner güncellendi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    // ───────── DELETE ─────────
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> Sil(int id)
    {
        var v = await _veterinerServisi.DetayGetirAsync(id);
        if (v == null) return NotFound();
        ViewData["Silinemez"] = await _veterinerServisi.RandevusuVarMiAsync(id);
        return View(v);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> SilOnay(int id)
    {
        // Re-check on POST: the GET page could be old, or the request could be forged
        if (await _veterinerServisi.RandevusuVarMiAsync(id))
        {
            TempData["Hata"] = "Bu veterinerin randevuları olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }
        await _veterinerServisi.SilAsync(id);
        TempData["Mesaj"] = "Veteriner silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ───────── AVAILABILITY (Musaitlik) ─────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> MusaitlikEkle(int veterinerId, DayOfWeek gun, TimeOnly baslangic, TimeOnly bitis)
    {
        if (bitis <= baslangic)
            TempData["Hata"] = "Bitiş saati başlangıçtan sonra olmalıdır.";
        else if (await _veterinerServisi.MusaitlikCakisiyorMuAsync(veterinerId, gun, baslangic, bitis))
            TempData["Hata"] = "Bu aralık mevcut bir çalışma saatiyle çakışıyor.";
        else
        {
            await _veterinerServisi.MusaitlikEkleAsync(new Musaitlik
            {
                VeterinerId = veterinerId, Gun = gun, Baslangic = baslangic, Bitis = bitis
            });
            TempData["Mesaj"] = "Çalışma saati eklendi.";
        }
        return RedirectToAction(nameof(Duzenle), new { id = veterinerId });   // PRG
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> MusaitlikSil(int id)
    {
        int? veterinerId = await _veterinerServisi.MusaitlikSilAsync(id);
        if (veterinerId == null) return NotFound();
        TempData["Mesaj"] = "Çalışma saati silindi.";
        return RedirectToAction(nameof(Duzenle), new { id = veterinerId });
    }
}