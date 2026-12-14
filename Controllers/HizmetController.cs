using Microsoft.AspNetCore.Mvc;
using VetKlinik.Services;

namespace VetKlinik.Controllers;

public class HizmetController : Controller
{
    private readonly IHizmetServisi _servis;

    // Constructor injection: الإطار يعطينا الخدمة، ولا نكتب new (H02 §5.2)
    public HizmetController(IHizmetServisi servis)
    {
        _servis = servis;
    }

    // GET /Hizmet
    public IActionResult Index()
    {
       return View(_servis.Hepsi());  
    }

    // GET /Hizmet/Detay/2
    public IActionResult Detay(int? id)       // int? لأن {id?} اختياري (H02 §3.2)
    {
        if (id is null) return NotFound();     // 404

        var hizmet = _servis.Bul(id.Value);
        if (hizmet is null) return NotFound(); // 404

         return View(hizmet);  
    }
}