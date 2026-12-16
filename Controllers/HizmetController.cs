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

    // GET /Hizmet?kelime=aşı&sirala=fiyat&sayfa=2
    public IActionResult Index(string? kelime, string? sirala, int sayfa = 1)
    {
        // Cookie من H07 (كما هو)
        if (int.TryParse(Request.Cookies["SonBakilanHizmet"], out var sonId))
            ViewData["SonBakilan"] = _servis.Bul(sonId);

        // 1) البداية: كل الخدمات (وصفة، لم يُفحص شيء)
        IEnumerable<Hizmet> sorgu = _servis.Hepsi();

        // 2) فلتر عند الحاجة (H09 §3.1)
        //    CurrentCultureIgnoreCase: حتى تطابق "aşı" كلمة "Aşı" بقواعد التركية
        if (!string.IsNullOrWhiteSpace(kelime))
            sorgu = sorgu.Where(h => h.Ad.Contains(kelime.Trim(), StringComparison.CurrentCultureIgnoreCase));

        // 3) رتّب (H09 §3.3): ThenBy معيار ثانٍ عند التساوي
        sorgu = sirala switch
        {
            "fiyat"        => sorgu.OrderBy(h => h.Ucret).ThenBy(h => h.Ad),
            "fiyat-azalan" => sorgu.OrderByDescending(h => h.Ucret).ThenBy(h => h.Ad),
            "sure"         => sorgu.OrderBy(h => h.SureDakika).ThenBy(h => h.Ad),
            _              => sorgu.OrderBy(h => h.Ad)       // الافتراضي: حسب الاسم
        }; 

        // 4) قسّم الصفحات (H09 §3.5)
        const int sayfaBoyu = 3;
        var vm = new HizmetListeVM { Kelime = kelime, Sirala = sirala };
        vm.ToplamHizmet = sorgu.Count();                                    // قبل التقسيم
        vm.ToplamSayfa  = Math.Max(1, (int)Math.Ceiling(vm.ToplamHizmet / (double)sayfaBoyu));
        vm.Sayfa        = Math.Clamp(sayfa, 1, vm.ToplamSayfa);             // لا نثق بـ ?sayfa=99

        // 5) الآن نفّذ (ToList): القائمة تُنسخ مرة واحدة
        vm.Hizmetler = sorgu.Skip((vm.Sayfa - 1) * sayfaBoyu).Take(sayfaBoyu).ToList();

        return View(vm);
   }
    // GET /Hizmet/Detay/2
    public IActionResult Detay(int? id)
    {
        if (id is null) return NotFound();

        var hizmet = _servis.Bul(id.Value);
        if (hizmet is null) return NotFound();

        // نكتب رقم الخدمة في cookie (H07 §2.2)
        Response.Cookies.Append("SonBakilanHizmet", hizmet.Id.ToString(), new CookieOptions
       {
            Expires = DateTimeOffset.Now.AddDays(30),   // دائمة 30 يوماً، وبدونه تُحذف عند إغلاق المتصفح
            HttpOnly = true,                            // JavaScript لا يقرؤها (ضد سرقة XSS)
            Secure = true,                              // تُرسل عبر HTTPS فقط
            SameSite = SameSiteMode.Lax                 // لا تُرسل مع POST من موقع آخر (CSRF)
        });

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

