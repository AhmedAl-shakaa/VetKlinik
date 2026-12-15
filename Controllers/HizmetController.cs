using Microsoft.AspNetCore.Mvc;
using VetKlinik.Services;
using VetKlinik.Models;
using VetKlinik.ViewModels;  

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
    
    // 1) عرض الـ form: GET /Hizmet/Ekle
[HttpGet]
public IActionResult Ekle()
{
    return View(new HizmetEkleVM());
}

// 2) معالجة الـ form: POST /Hizmet/Ekle
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Ekle(HizmetEkleVM girdi)
{
    // قاعدة عمل: تحتاج البيانات، فلا يحلها attribute (H06 §3.4)
    // ⚠️ يجب أن تأتي قبل فحص IsValid
    if (!string.IsNullOrWhiteSpace(girdi.Ad) && _servis.AdVarMi(girdi.Ad))
        ModelState.AddModelError(nameof(HizmetEkleVM.Ad), "Bu isimde bir hizmet zaten var.");

    if (!ModelState.IsValid)
        return View(girdi);                          // 200

    // بعد IsValid نعرف أن القيم ليست null، فنستخدم .Value و!
    var hizmet = new Hizmet
    {
        Ad = girdi.Ad!.Trim(),
        SureDakika = girdi.SureDakika!.Value,
        Ucret = girdi.Ucret!.Value
    };
    _servis.Ekle(hizmet);

    TempData["Mesaj"] = $"'{hizmet.Ad}' hizmeti eklendi.";
    return RedirectToAction(nameof(Index));          // 302 (PRG)
}
}

