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

            
        public async Task EkleAsync(Veteriner veteriner, List<int> hizmetIdler)
    {
        // Load the chosen services, then attach them; EF fills the HizmetVeteriner join table itself
        veteriner.Hizmetler = await _db.Hizmetler
            .Where(h => hizmetIdler.Contains(h.Id))   // Contains -> SQL "IN (1, 3, 5)"
            .ToListAsync();

        _db.Veterinerler.Add(veteriner);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> GuncelleAsync(int id, string adSoyad, string uzmanlik, List<int> hizmetIdler)
    {
        // Include is required: we must know the CURRENT services to compare
        var v = await _db.Veterinerler
            .Include(x => x.Hizmetler)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (v == null) return false;

        v.AdSoyad = adSoyad;     // change tracking (H10): no Update() call needed
        v.Uzmanlik = uzmanlik;

        // 1) Remove services that were unchecked -> DELETE rows from join table
        foreach (var h in v.Hizmetler.Where(h => !hizmetIdler.Contains(h.Id)).ToList())
            v.Hizmetler.Remove(h);

        // 2) Add services that were newly checked -> INSERT rows into join table
        var mevcut = v.Hizmetler.Select(h => h.Id).ToList();
        var eklenecek = await _db.Hizmetler
            .Where(h => hizmetIdler.Contains(h.Id) && !mevcut.Contains(h.Id))
            .ToListAsync();
        foreach (var h in eklenecek)
            v.Hizmetler.Add(h);

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task SilAsync(int id)
    {
        var v = await _db.Veterinerler.FindAsync(id);
        if (v == null) return;
        // Musaitlik rows + join rows are deleted by CASCADE; Randevu is RESTRICT (checked before)
        _db.Veterinerler.Remove(v);
        await _db.SaveChangesAsync();
    }

    public Task<bool> RandevusuVarMiAsync(int id) =>
        _db.Randevular.AnyAsync(r => r.VeterinerId == id);

    public async Task<bool> MusaitlikCakisiyorMuAsync(int veterinerId, DayOfWeek gun, TimeOnly baslangic, TimeOnly bitis)
    {
        // Only a few rows (one vet, one day) -> load them, compare TimeOnly in memory (safe on SQLite)
        var gunun = await _db.Musaitlikler
            .Where(m => m.VeterinerId == veterinerId && m.Gun == gun)
            .ToListAsync();

        // Two intervals overlap if: A starts before B ends AND B starts before A ends
        return gunun.Any(m => m.Baslangic < bitis && baslangic < m.Bitis);
    }

    public async Task MusaitlikEkleAsync(Musaitlik musaitlik)
    {
        _db.Musaitlikler.Add(musaitlik);
        await _db.SaveChangesAsync();
    }

    public async Task<int?> MusaitlikSilAsync(int musaitlikId)
    {
        var m = await _db.Musaitlikler.FindAsync(musaitlikId);
        if (m == null) return null;
        int veterinerId = m.VeterinerId;   // remember it to redirect back to the vet's page
        _db.Musaitlikler.Remove(m);
        await _db.SaveChangesAsync();
        return veterinerId;
    }
}