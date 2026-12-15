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
    // فشل التحويل (مثلاً "abc" في المدة): نرجع الـ form (H04 §3.7)
    if (!ModelState.IsValid)
        return View(girdi);

    // الـ Entity ينشئه السيرفر، والقرار لنا (H04 §4.4)
    var hizmet = new Hizmet
    {
        Ad = girdi.Ad,
        SureDakika = girdi.SureDakika,
        Ucret = girdi.Ucret
    };
    _servis.Ekle(hizmet);

    // الرسالة يجب أن تعبر الـ redirect، فنستخدم TempData (H04 §1.2)
    TempData["Mesaj"] = $"'{hizmet.Ad}' hizmeti eklendi.";

    // PRG: لا نرجع View()، بل نعيد التوجيه (H04 §4.2)
    return RedirectToAction("Index");
}
}
