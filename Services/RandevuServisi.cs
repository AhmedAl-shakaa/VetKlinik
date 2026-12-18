using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Dtos;

namespace VetKlinik.Services;

public class RandevuServisi : IRandevuServisi
{
    private const int AdimDakika = 15;   // slots every 15 minutes
    private readonly VetKlinikContext _db;
    public RandevuServisi(VetKlinikContext db) => _db = db;

    // Which Veteriner row belongs to this login? (linked in VeriTohumu via KullaniciId)
    public Task<int?> VeterinerIdBulAsync(string kullaniciId) =>
        _db.Veterinerler.Where(v => v.KullaniciId == kullaniciId)
                        .Select(v => (int?)v.Id)
                        .FirstOrDefaultAsync();

    // ONE visibility filter for all roles:
    // admin -> all, member -> his pets' appointments, vet -> his own appointments
    private IQueryable<Randevu> Gorunur(string kullaniciId, bool admin, int? vetId) =>
        _db.Randevular.Where(r => admin
                               || r.EvcilHayvan!.SahipId == kullaniciId
                               || (vetId != null && r.VeterinerId == vetId));

    public Task<List<Randevu>> ListeAsync(string kullaniciId, bool admin, int? vetId) =>
        Gorunur(kullaniciId, admin, vetId)
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .OrderByDescending(r => r.Baslangic)
            .ToListAsync();

    public Task<Randevu?> BulAsync(int id, string kullaniciId, bool admin, int? vetId) =>
        Gorunur(kullaniciId, admin, vetId)
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == id);

    // Active (not rejected) appointments of one vet on one day
    private Task<List<Randevu>> GununRandevulariAsync(int veterinerId, DateOnly tarih)
    {
        var gunBas = tarih.ToDateTime(TimeOnly.MinValue);
        var gunSon = gunBas.AddDays(1);
        return _db.Randevular
            .Where(r => r.VeterinerId == veterinerId
                     && r.Durum != RandevuDurum.Reddedildi       // rejected ones free the slot
                     && r.Baslangic >= gunBas && r.Baslangic < gunSon)
            .ToListAsync();
    }

    // SINGLE SOURCE OF TRUTH: booking page, POST check and MCP all use this
    public async Task<List<DateTime>> UygunSaatlerAsync(int veterinerId, int hizmetId, DateOnly tarih)
    {
        var sonuc = new List<DateTime>();

        var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null) return sonuc;

        // Rule 1: the vet must offer this service (N-N, H11)
        bool veriyor = await _db.Veterinerler
            .AnyAsync(v => v.Id == veterinerId && v.Hizmetler.Any(h => h.Id == hizmetId));
        if (!veriyor) return sonuc;

        var araliklar = await _db.Musaitlikler
            .Where(m => m.VeterinerId == veterinerId && m.Gun == tarih.DayOfWeek)
            .ToListAsync();
        var dolu = await GununRandevulariAsync(veterinerId, tarih);

        foreach (var a in araliklar.OrderBy(a => a.Baslangic))
        {
            // Rule 2: the WHOLE appointment (start + duration) must fit inside working hours
            for (var t = a.Baslangic; t.AddMinutes(hizmet.SureDakika) <= a.Bitis; t = t.AddMinutes(AdimDakika))
            {
                var bas = tarih.ToDateTime(t);
                var bit = bas.AddMinutes(hizmet.SureDakika);

                if (bas <= DateTime.Now) continue;                                   // Rule 4: not in the past
                if (dolu.Any(r => r.Baslangic < bit && bas < r.Bitis)) continue;     // Rule 3: no overlap
                sonuc.Add(bas);
            }
        }
        return sonuc;
    }

    // Returns either the new appointment or an error message (tuple)
    public async Task<(Randevu? Randevu, string? Hata)> OlusturAsync(
        int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic, string sahipId)
    {
        // Ownership: a member can book only for his own pet
        bool benim = await _db.EvcilHayvanlar.AnyAsync(e => e.Id == evcilHayvanId && e.SahipId == sahipId);
        if (!benim) return (null, "Hayvan bulunamadı.");

        var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null) return (null, "Hizmet bulunamadı.");

        // Re-check on the server: the page may be old or the POST may be forged
        var saatler = await UygunSaatlerAsync(veterinerId, hizmetId, DateOnly.FromDateTime(baslangic));
        if (!saatler.Contains(baslangic))
            return (null, "Seçilen saat uygun değil (çalışma saati dışında, dolu veya geçmiş).");

        // The same pet cannot be in two appointments at once
        var bitis = baslangic.AddMinutes(hizmet.SureDakika);
        var gunBas = baslangic.Date;
        var hayvaninRandevulari = await _db.Randevular
            .Where(r => r.EvcilHayvanId == evcilHayvanId && r.Durum != RandevuDurum.Reddedildi
                     && r.Baslangic >= gunBas && r.Baslangic < gunBas.AddDays(1))
            .ToListAsync();
        if (hayvaninRandevulari.Any(r => r.Baslangic < bitis && baslangic < r.Bitis))
            return (null, "Bu hayvanın aynı saatte başka bir randevusu var.");

        var yeni = new Randevu
        {
            EvcilHayvanId = evcilHayvanId,
            HizmetId = hizmetId,
            VeterinerId = veterinerId,
            Baslangic = baslangic,
            SureDakika = hizmet.SureDakika,   // snapshot: later price/duration changes don't
            Ucret = hizmet.Ucret,             // alter existing appointments
            Durum = RandevuDurum.Bekliyor
        };
        _db.Randevular.Add(yeni);
        await _db.SaveChangesAsync();
        return (yeni, null);
    }

    public async Task<bool> DurumDegistirAsync(int id, RandevuDurum yeni, bool admin, int? vetId)
    {
        // NOT Gorunur(): the owner must NOT be able to approve his own appointment
        var r = await _db.Randevular
            .FirstOrDefaultAsync(x => x.Id == id && (admin || (vetId != null && x.VeterinerId == vetId)));
        if (r == null) return false;

        // Allowed transitions: Bekliyor -> Onaylandi / Reddedildi
        if (r.Durum != RandevuDurum.Bekliyor) return false;
        if (yeni != RandevuDurum.Onaylandi && yeni != RandevuDurum.Reddedildi) return false;

        r.Durum = yeni;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> NotKaydetAsync(int id, string not, int vetId)
    {
        // Only the appointment's own vet, only after approval
        var r = await _db.Randevular
            .FirstOrDefaultAsync(x => x.Id == id && x.VeterinerId == vetId && x.Durum == RandevuDurum.Onaylandi);
        if (r == null) return false;

        r.MuayeneNotu = not;
        r.Durum = RandevuDurum.Tamamlandi;
        await _db.SaveChangesAsync();
        return true;
    }
        // Returns null on success, otherwise an error message
    public async Task<string?> SilAsync(int id, string kullaniciId, bool admin)
    {
        // Admin: any appointment. Member: only his own pets' appointments. Vet: not included.
        var r = await _db.Randevular
            .FirstOrDefaultAsync(x => x.Id == id && (admin || x.EvcilHayvan!.SahipId == kullaniciId));
        if (r == null) return "Randevu bulunamadı.";

        // A member may cancel only while it is still waiting
        if (!admin && r.Durum != RandevuDurum.Bekliyor)
            return "Sadece onay bekleyen randevular iptal edilebilir.";

        _db.Randevular.Remove(r);
        await _db.SaveChangesAsync();
        return null;
    }
        // "On a given date, which vets are free for this service?" (API + MCP uygun_saatler)
    public async Task<List<UygunHekimDto>> UygunHekimlerAsync(int hizmetId, DateOnly tarih)
    {
        // LINQ filter on N-N: only vets who offer the service
        var vetler = await _db.Veterinerler
            .Where(v => v.Hizmetler.Any(h => h.Id == hizmetId))
            .OrderBy(v => v.AdSoyad)
            .Select(v => new { v.Id, v.AdSoyad })
            .ToListAsync();

        var sonuc = new List<UygunHekimDto>();
        foreach (var v in vetler)
        {
            // Same business rule as the MVC booking page (single source of truth)
            var saatler = await UygunSaatlerAsync(v.Id, hizmetId, tarih);
            if (saatler.Count > 0)
                sonuc.Add(new UygunHekimDto(v.Id, v.AdSoyad, saatler.Select(s => s.ToString("HH:mm")).ToList()));
        }
        return sonuc;
    }
}