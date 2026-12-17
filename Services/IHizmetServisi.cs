using VetKlinik.Models;

namespace VetKlinik.Services;

public interface IHizmetServisi
{
    // Returns a query (not executed yet). The caller can add Where/OrderBy/Skip/Take,
    // and everything becomes ONE SQL statement (H11 §2.2).
    IQueryable<Hizmet> Sorgu();

    Task<List<Hizmet>> HepsiAsync();
    Task<Hizmet?> BulAsync(int id);
    Task EkleAsync(Hizmet hizmet);
    Task<bool> AdVarMiAsync(string ad, int? haricId = null);
    Task<bool> GuncelleAsync(int id, string ad, int sureDakika, decimal ucret);
    Task<bool> SilAsync(int id);
    Task<bool> RandevusuVarMiAsync(int id);
}
