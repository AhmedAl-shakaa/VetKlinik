using VetKlinik.Models;

namespace VetKlinik.Services;

public interface IHizmetServisi
{
    List<Hizmet> Hepsi();
    Hizmet? Bul(int id);
    void Ekle(Hizmet hizmet);   
    bool AdVarMi(string ad, int? haricId = null);                      // ← تغيّر
    bool Guncelle(int id, string ad, int sureDakika, decimal ucret);   // ← جديد
    bool Sil(int id);
    bool RandevusuVarMi(int id);
}
