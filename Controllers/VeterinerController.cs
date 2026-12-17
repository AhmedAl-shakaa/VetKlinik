using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
}