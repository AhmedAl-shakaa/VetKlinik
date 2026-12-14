using VetKlinik.Models;

namespace VetKlinik.Services;

public class KlinikServisi : IKlinikServisi
{
    // عيادة واحدة (مسموح في المشروع)؛ ستنتقل لقاعدة البيانات في درس EF Core
    private readonly Klinik _klinik = new()
    {
        Id = 1,
        Ad = "VetKlinik Sakarya",
        AcilisSaati = new TimeOnly(9, 0),
        KapanisSaati = new TimeOnly(18, 0)
    };

    public Klinik Getir() => _klinik;
}