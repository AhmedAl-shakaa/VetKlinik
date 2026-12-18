using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Dtos;

namespace VetKlinik.Services;

public class EvcilHayvanServisi : IEvcilHayvanServisi
{
    private readonly VetKlinikContext _db;
    public EvcilHayvanServisi(VetKlinikContext db) => _db = db;

    // THE ownership filter. Every read goes through here:
    // a member sees only his own pets, admin sees all.
    // SQL: WHERE @admin OR "SahipId" = @kullaniciId
    private IQueryable<EvcilHayvan> Gorunur(string kullaniciId, bool admin) =>
        _db.EvcilHayvanlar.Where(e => admin || e.SahipId == kullaniciId);

    public Task<List<EvcilHayvan>> ListeAsync(string kullaniciId, bool admin) =>
        Gorunur(kullaniciId, admin).OrderBy(e => e.Ad).ToListAsync();

    // id AND owner in the same WHERE: another member's pet simply "does not exist" -> null
    public Task<EvcilHayvan?> BulAsync(int id, string kullaniciId, bool admin) =>
        Gorunur(kullaniciId, admin)
            .Include(e => e.AsiKayitlari.OrderBy(a => a.YapildigiTarih))
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task EkleAsync(EvcilHayvan hayvan)
    {
        _db.EvcilHayvanlar.Add(hayvan);
        await _db.SaveChangesAsync();
    }

    // For updates: entity loaded by BulAsync is tracked -> change fields, then save (H10)
    public Task KaydetAsync() => _db.SaveChangesAsync();

    public async Task SilAsync(EvcilHayvan hayvan)
    {
        _db.EvcilHayvanlar.Remove(hayvan);   // AsiKayitlari deleted by CASCADE
        await _db.SaveChangesAsync();
    }

    public Task<bool> RandevusuVarMiAsync(int id) =>
        _db.Randevular.AnyAsync(r => r.EvcilHayvanId == id);

    public async Task AsiEkleAsync(AsiKaydi asi)
    {
        _db.AsiKayitlari.Add(asi);
        await _db.SaveChangesAsync();
    }

    public async Task<int?> AsiSilAsync(int asiId, string kullaniciId, bool admin)
    {
        // Ownership checked THROUGH the pet (navigation -> SQL JOIN)
        var asi = await _db.AsiKayitlari
            .FirstOrDefaultAsync(a => a.Id == asiId && (admin || a.EvcilHayvan!.SahipId == kullaniciId));
        if (asi == null) return null;

        int hayvanId = asi.EvcilHayvanId;
        _db.AsiKayitlari.Remove(asi);
        await _db.SaveChangesAsync();
        return hayvanId;
    }
        // Same ownership rule as AsiSilAsync: checked THROUGH the pet (JOIN)
    public Task<AsiKaydi?> AsiBulAsync(int asiId, string kullaniciId, bool admin) =>
        _db.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == asiId && (admin || a.EvcilHayvan!.SahipId == kullaniciId));

                // MCP: the assistant says "Pamuk", not an id. Search ONLY inside the user's own pets.
    public async Task<EvcilHayvan?> AdIleBulAsync(string ad, string kullaniciId, bool admin)
    {
        // Few rows per owner -> compare in memory with Turkish rules (İ/ı), like AdVarMiAsync
        var liste = await Gorunur(kullaniciId, admin).ToListAsync();
        return liste.FirstOrDefault(e => string.Equals(e.Ad, ad.Trim(), StringComparison.CurrentCultureIgnoreCase));
    }

    // Vaccine history + upcoming doses. Used by BOTH the REST API and MCP (rule written once)
    public async Task<AsiTakvimiDto?> AsiTakvimiAsync(int id, string kullaniciId, bool admin)
    {
        var e = await BulAsync(id, kullaniciId, admin);   // ownership filter
        if (e == null) return null;

        var bugun = DateOnly.FromDateTime(DateTime.Today);

        var gecmis = e.AsiKayitlari
            .OrderByDescending(a => a.YapildigiTarih)
            .Select(a => new AsiDto(a.Id, a.AsiAdi, a.YapildigiTarih, a.SonrakiDoz))
            .ToList();

        var yaklasan = e.AsiKayitlari
            .Where(a => a.SonrakiDoz != null && a.SonrakiDoz >= bugun)
            .OrderBy(a => a.SonrakiDoz)
            .Select(a => new AsiDto(a.Id, a.AsiAdi, a.YapildigiTarih, a.SonrakiDoz))
            .ToList();

        return new AsiTakvimiDto(e.Id, e.Ad, gecmis, yaklasan);
    }
}