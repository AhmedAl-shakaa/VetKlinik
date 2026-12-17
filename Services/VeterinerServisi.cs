using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services;

public class VeterinerServisi : IVeterinerServisi
{
    private readonly VetKlinikContext _db;

    public VeterinerServisi(VetKlinikContext db)
    {
        _db = db;
    }

    // Include = JOIN. Without it, v.Hizmetler would be an EMPTY list,
    // with no error (H11 §1.5). Loading them one by one in a loop = N+1.
    public IQueryable<Veteriner> SorguHizmetlerle() =>
        _db.Veterinerler.Include(v => v.Hizmetler);

    // Two Includes: services and availability, in one round trip.
    // Find() cannot be combined with Include, so we use FirstOrDefaultAsync (H11 §1.5).
    // The availability list is ordered inside the Include (filtered include).
    public async Task<Veteriner?> DetayGetirAsync(int id) =>
        await _db.Veterinerler
            .Include(v => v.Hizmetler)
            .Include(v => v.Musaitlikler
                .OrderBy(m => m.Gun)
                .ThenBy(m => m.Baslangic))
            .FirstOrDefaultAsync(v => v.Id == id);
}