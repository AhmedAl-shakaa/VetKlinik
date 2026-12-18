using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Models;
using VetKlinik.ViewModels;

namespace VetKlinik.Services;

public class RaporServisi : IRaporServisi
{
    private readonly VetKlinikContext _db;
    public RaporServisi(VetKlinikContext db) => _db = db;

    public async Task<List<HizmetRaporDto>> HizmetRaporuAsync()
    {
        // 1) SQL side: filter + select ONLY the 4 columns we need (no full entities)
        var satirlar = await _db.Randevular
            .Where(r => r.Durum != RandevuDurum.Reddedildi)
            .Select(r => new { r.HizmetId, HizmetAdi = r.Hizmet!.Ad, r.Ucret, r.Durum })
            .ToListAsync();

        // 2) Memory side: GroupBy + Sum.
        //    SQLite has no decimal type, so EF Core cannot translate Sum(decimal) to SQL
        //    -> we aggregate the already-small projected list in memory (H11: client vs server evaluation)
        return satirlar
            .GroupBy(x => new { x.HizmetId, x.HizmetAdi })
            .Select(g => new HizmetRaporDto(
                g.Key.HizmetId,
                g.Key.HizmetAdi,
                g.Count(),
                g.Count(x => x.Durum == RandevuDurum.Tamamlandi),
                g.Where(x => x.Durum == RandevuDurum.Tamamlandi).Sum(x => x.Ucret)))
            .OrderByDescending(d => d.RandevuSayisi)
            .ThenBy(d => d.HizmetAdi)
            .ToList();
    }

    public async Task<AdminOzetVM> OzetAsync()
    {
        var bugun = DateTime.Today;
        var yarin = bugun.AddDays(1);

        return new AdminOzetVM
        {
            // CountAsync -> SELECT COUNT(*) in SQL (no rows loaded)
            HizmetSayisi = await _db.Hizmetler.CountAsync(),
            VeterinerSayisi = await _db.Veterinerler.CountAsync(),
            HayvanSayisi = await _db.EvcilHayvanlar.CountAsync(),
            // Identity tables are in the same context (IdentityDbContext)
            UyeSayisi = await _db.UserRoles.CountAsync(ur =>
                            _db.Roles.Any(r => r.Id == ur.RoleId && r.Name == Roller.Uye)),
            BekleyenRandevu = await _db.Randevular.CountAsync(r => r.Durum == RandevuDurum.Bekliyor),
            BugunkuRandevu = await _db.Randevular.CountAsync(r =>
                                r.Baslangic >= bugun && r.Baslangic < yarin && r.Durum != RandevuDurum.Reddedildi),
            Rapor = await HizmetRaporuAsync()
        };
    }
}