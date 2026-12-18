using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;
using Microsoft.AspNetCore.Authorization;
using VetKlinik.Data;

namespace VetKlinik.Controllers;

public class HizmetController : Controller
{
    private readonly IHizmetServisi _servis;

    // Constructor injection (H02 §5.2)
    public HizmetController(IHizmetServisi servis)
    {
        _servis = servis;
    }

    // GET /Hizmet?kelime=aşı&sirala=fiyat&sayfa=2
    // Filtering, sorting and paging now run IN THE DATABASE (H11 §2.3).
    public async Task<IActionResult> Index(string? kelime, string? sirala, int sayfa = 1)
    {
        // Last viewed service from the cookie (H07). Never trust it: TryParse.
        if (int.TryParse(Request.Cookies["SonBakilanHizmet"], out var sonId))
            ViewData["SonBakilan"] = await _servis.BulAsync(sonId);

        // 1) Start: IQueryable, NOT IEnumerable.
        //    With IEnumerable the next Where would run in memory (H11 §2.2).
        IQueryable<Hizmet> sorgu = _servis.Sorgu();

        // 2) Filter -> SQL WHERE.
        //    ToLower() -> SQL lower(), Contains -> SQL instr().
        //    (StringComparison overloads cannot be translated, H11 §2.6.)
        if (!string.IsNullOrWhiteSpace(kelime))
        {
            var aranan = kelime.Trim().ToLower();
            sorgu = sorgu.Where(h => h.Ad.ToLower().Contains(aranan));
        }

        // 3) Sort -> SQL ORDER BY. ThenBy = second key.
        sorgu = sirala switch
        {
            "fiyat"        => sorgu.OrderBy(h => h.Ucret).ThenBy(h => h.Ad),
            "fiyat-azalan" => sorgu.OrderByDescending(h => h.Ucret).ThenBy(h => h.Ad),
            "sure"         => sorgu.OrderBy(h => h.SureDakika).ThenBy(h => h.Ad),
            _              => sorgu.OrderBy(h => h.Ad)
        };

        // 4) Page -> SQL LIMIT/OFFSET.
        const int sayfaBoyu = 6;
        var vm = new HizmetListeVM { Kelime = kelime, Sirala = sirala };
        vm.ToplamHizmet = await sorgu.CountAsync();          // SQL: SELECT COUNT(*) ... WHERE ...
        vm.ToplamSayfa  = Math.Max(1, (int)Math.Ceiling(vm.ToplamHizmet / (double)sayfaBoyu));
        vm.Sayfa        = Math.Clamp(sayfa, 1, vm.ToplamSayfa);   // never trust ?sayfa=99

        // 5) Execute at the very end: only the rows of this page come from the database.
        vm.Hizmetler = await sorgu
            .Skip((vm.Sayfa - 1) * sayfaBoyu)
            .Take(sayfaBoyu)
            .ToListAsync();

        return View(vm);
    }

    // GET /Hizmet/Detay/2
    public async Task<IActionResult> Detay(int? id)
    {
        if (id is null) return NotFound();

        var hizmet = await _servis.BulAsync(id.Value);
        if (hizmet is null) return NotFound();

        // Remember the last viewed service in a cookie (H07 §2.2)
        Response.Cookies.Append("SonBakilanHizmet", hizmet.Id.ToString(), new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddDays(30),
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax
        });

        return View(hizmet);
    }

    // ───── Create ─────

    [HttpGet]
    [Authorize(Roles = Roller.Admin)]      // only admins (others: login page or 403)
    public IActionResult Ekle() => View(new HizmetEkleVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin)]      // only admins (others: login page or 403)
    public async Task<IActionResult> Ekle(HizmetEkleVM girdi)
    {
        // Business rule before IsValid (H06 §3.4)
        if (!string.IsNullOrWhiteSpace(girdi.Ad) && await _servis.AdVarMiAsync(girdi.Ad))
            ModelState.AddModelError(nameof(HizmetEkleVM.Ad), "Bu isimde bir hizmet zaten var.");

        if (!ModelState.IsValid)
            return View(girdi);                        // 200, form with errors

        // ViewModel -> entity on the server (prevents over-posting, H04 §4.4)
        var hizmet = new Hizmet
        {
            Ad = girdi.Ad!.Trim(),
            SureDakika = girdi.SureDakika!.Value,
            Ucret = girdi.Ucret!.Value
        };
        await _servis.EkleAsync(hizmet);

        TempData["Mesaj"] = $"'{hizmet.Ad}' hizmeti eklendi.";
        return RedirectToAction(nameof(Index));        // 302, PRG
    }

    // ───── Update ─────

    [HttpGet]
    [Authorize(Roles = Roller.Admin)]      // only admins (others: login page or 403)
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id is null) return NotFound();
        var hizmet = await _servis.BulAsync(id.Value);
        if (hizmet is null) return NotFound();

        ViewData["Id"] = hizmet.Id;
        return View(new HizmetEkleVM
        {
            Ad = hizmet.Ad,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> Duzenle(int id, HizmetEkleVM girdi)
    {
        // The id comes from the URL, not from the form (no over-posting)
        if (!string.IsNullOrWhiteSpace(girdi.Ad) && await _servis.AdVarMiAsync(girdi.Ad, id))
            ModelState.AddModelError(nameof(HizmetEkleVM.Ad), "Bu isimde bir hizmet zaten var.");

        if (!ModelState.IsValid)
        {
            ViewData["Id"] = id;
            return View(girdi);
        }

        if (!await _servis.GuncelleAsync(id, girdi.Ad!.Trim(), girdi.SureDakika!.Value, girdi.Ucret!.Value))
            return NotFound();

        TempData["Mesaj"] = $"'{girdi.Ad.Trim()}' hizmeti güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // ───── Delete ─────

    // GET only asks for confirmation (GET must not change data, H04)
    [HttpGet]
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> Sil(int? id)
    {
        if (id is null) return NotFound();
        var hizmet = await _servis.BulAsync(id.Value);
        if (hizmet is null) return NotFound();

        ViewData["Silinemez"] = await _servis.RandevusuVarMiAsync(hizmet.Id);
        return View(hizmet);
    }

    // POST deletes. Same parameter as GET, so a different C# name + [ActionName] (H10 §6.5)
    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> SilOnay(int id)
    {
        // Check again on POST: the GET page can be bypassed
        if (await _servis.RandevusuVarMiAsync(id))
        {
            TempData["Hata"] = "Bu hizmete ait randevular olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        if (!await _servis.SilAsync(id)) return NotFound();

        TempData["Mesaj"] = "Hizmet silindi.";
        return RedirectToAction(nameof(Index));
    }
}