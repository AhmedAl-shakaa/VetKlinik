using VetKlinik.Models;

namespace VetKlinik.Services;

public interface IHizmetServisi
{
    List<Hizmet> Hepsi();
    Hizmet? Bul(int id);
    void Ekle(Hizmet hizmet);   
    bool AdVarMi(string ad);
}
