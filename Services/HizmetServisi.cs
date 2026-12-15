using VetKlinik.Models;

namespace VetKlinik.Services;

public class HizmetServisi : IHizmetServisi
{
    // بيانات مؤقتة؛ ستُستبدل بقاعدة البيانات في درس EF Core
private readonly List<Hizmet> _hizmetler =
[
    new() { Id = 1, Ad = "Muayene",          SureDakika = 30, Ucret = 500 },
    new() { Id = 2, Ad = "Aşı",              SureDakika = 15, Ucret = 300 },
    new() { Id = 3, Ad = "Kısırlaştırma",    SureDakika = 90, Ucret = 3000 },
    new() { Id = 4, Ad = "Diş temizliği",    SureDakika = 60, Ucret = 1500 },
    new() { Id = 5, Ad = "Tıraş ve bakım",   SureDakika = 45, Ucret = 600 },
];

public List<Hizmet> Hepsi() => _hizmetler;

 public Hizmet? Bul(int id) => _hizmetler.FirstOrDefault(h => h.Id == id);
    
public void Ekle(Hizmet hizmet)
{
    // الـ Id يحدده السيرفر، لا العميل
hizmet.Id = _hizmetler.Count == 0 ? 1 : _hizmetler.Max(h => h.Id) + 1;
_hizmetler.Add(hizmet);
}
public bool AdVarMi(string ad) =>
    _hizmetler.Any(h => string.Equals(h.Ad, ad.Trim(),
                                      StringComparison.CurrentCultureIgnoreCase));
}