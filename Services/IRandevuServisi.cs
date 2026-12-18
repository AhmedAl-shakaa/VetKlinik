using VetKlinik.Models;
using VetKlinik.Dtos;

namespace VetKlinik.Services;

public interface IRandevuServisi
{
    Task<int?> VeterinerIdBulAsync(string kullaniciId);
    Task<List<Randevu>> ListeAsync(string kullaniciId, bool admin, int? vetId);
    Task<Randevu?> BulAsync(int id, string kullaniciId, bool admin, int? vetId);
    Task<List<DateTime>> UygunSaatlerAsync(int veterinerId, int hizmetId, DateOnly tarih);
    Task<(Randevu? Randevu, string? Hata)> OlusturAsync(int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic, string sahipId);
    Task<bool> DurumDegistirAsync(int id, RandevuDurum yeni, bool admin, int? vetId);
    Task<bool> NotKaydetAsync(int id, string not, int vetId);

    Task<string?> SilAsync(int id, string kullaniciId, bool admin);
    
    Task<List<UygunHekimDto>> UygunHekimlerAsync(int hizmetId, DateOnly tarih);
}