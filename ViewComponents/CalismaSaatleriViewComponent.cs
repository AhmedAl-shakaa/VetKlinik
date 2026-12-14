using Microsoft.AspNetCore.Mvc;
using VetKlinik.Services;

namespace VetKlinik.ViewComponents;

public class CalismaSaatleriViewComponent : ViewComponent
{
    private readonly IKlinikServisi _klinikServisi;

    // DI يعمل هنا تماماً كما في الـ Controller (H03 §3.2)
    public CalismaSaatleriViewComponent(IKlinikServisi klinikServisi)
    {
        _klinikServisi = klinikServisi;
    }

    public IViewComponentResult Invoke()
    {
        var klinik = _klinikServisi.Getir();   // ← يجلب بياناته بنفسه
        return View(klinik);                    // ← Default.cshtml
    }
}