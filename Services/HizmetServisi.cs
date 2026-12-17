using VetKlinik.Models;
using VetKlinik.Data;
using Microsoft.EntityFrameworkCore;
                    
namespace VetKlinik.Services;

public class HizmetServisi : IHizmetServisi
{
    private readonly VetKlinikContext _db;

    // The context comes from DI (H10 §4.4); we never write "new".
    public HizmetServisi(VetKlinikContext db)
    {
        _db = db;
    }

    // DbSet is an IQueryable: nothing is sent to the database here.
    public IQueryable<Hizmet> Sorgu() => _db.Hizmetler;

    // Full list, ordered in SQL (used e.g. for dropdowns / checkboxes).
    public async Task<List<Hizmet>> HepsiAsync() =>
        await _db.Hizmetler.OrderBy(h => h.Ad).ToListAsync();

    // SELECT ... WHERE "Id" = @id LIMIT 1. Returns null if not found.
    public async Task<Hizmet?> BulAsync(int id) =>
        await _db.Hizmetler.FindAsync(id);

    // INSERT. Add() is not async (it only marks the entity);
    // the database call is SaveChangesAsync (H11 §3.3).
    public async Task EkleAsync(Hizmet hizmet)
    {
        _db.Hizmetler.Add(hizmet);
        await _db.SaveChangesAsync();
    }
    // haricId: when editing, exclude the service itself,
    // otherwise "Muayene" would conflict with itself when saved with the same name.
    // Turkish-aware comparison cannot be translated to SQL (H11 §2.6),
    // so we load ONLY Id and Ad into memory on purpose, then compare in C#.
    public async Task<bool> AdVarMiAsync(string ad, int? haricId = null)
    {
        var adlar = await _db.Hizmetler
            .Select(h => new { h.Id, h.Ad })     // only 2 columns, not the whole row
            .ToListAsync();                       // executed here (conscious client evaluation)

        return adlar.Any(h =>
            h.Id != haricId &&
            string.Equals(h.Ad, ad.Trim(), StringComparison.CurrentCultureIgnoreCase));
    }
    
    // UPDATE via change tracking (no Update() call, H10 §6.4).
    public async Task<bool> GuncelleAsync(int id, string ad, int sureDakika, decimal ucret)
    {
        var hizmet = await _db.Hizmetler.FindAsync(id);
        if (hizmet is null) return false;

        hizmet.Ad = ad;
        hizmet.SureDakika = sureDakika;
        hizmet.Ucret = ucret;

        await _db.SaveChangesAsync();            // UPDATE only the changed columns
        return true;
    }

    // DELETE.
    public async Task<bool> SilAsync(int id)
    {
        var hizmet = await _db.Hizmetler.FindAsync(id);
        if (hizmet is null) return false;

        _db.Hizmetler.Remove(hizmet);
        await _db.SaveChangesAsync();
        return true;
    }
    
    // Business rule: a service with appointments cannot be deleted.
    // AnyAsync -> SQL "EXISTS": runs in the database, returns true/false only.
    public async Task<bool> RandevusuVarMiAsync(int id) =>
        await _db.Randevular.AnyAsync(r => r.HizmetId == id);
}