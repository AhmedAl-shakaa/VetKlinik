using VetKlinik.Models;

namespace VetKlinik.Services;

public interface IVeterinerServisi
{
    // Query of vets WITH their services loaded (Include). Not executed yet.
    IQueryable<Veteriner> SorguHizmetlerle();

    // One vet with services and availability slots (null if not found).
    Task<Veteriner?> DetayGetirAsync(int id);

    Task EkleAsync(Veteriner veteriner, List<int> hizmetIdler);
    Task<bool> GuncelleAsync(int id, string adSoyad, string uzmanlik, List<int> hizmetIdler);
    Task SilAsync(int id);
    Task<bool> RandevusuVarMiAsync(int id);

    Task<bool> MusaitlikCakisiyorMuAsync(int veterinerId, DayOfWeek gun, TimeOnly baslangic, TimeOnly bitis);
    Task MusaitlikEkleAsync(Musaitlik musaitlik);
    Task<int?> MusaitlikSilAsync(int musaitlikId);
}