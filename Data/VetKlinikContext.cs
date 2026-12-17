using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;

namespace VetKlinik.Data;

// IdentityDbContext adds the Identity tables (AspNetUsers, AspNetRoles, AspNetUserRoles...)
// to our own database, next to our tables.
public class VetKlinikContext : IdentityDbContext<IdentityUser>
{
    public VetKlinikContext(DbContextOptions<VetKlinikContext> options) : base(options) { }

    // Each DbSet = one table. Table name = property name.
    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<Veteriner> Veterinerler { get; set; }
    public DbSet<Musaitlik> Musaitlikler { get; set; }
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
    public DbSet<AsiKaydi> AsiKayitlari { get; set; }
    public DbSet<Randevu> Randevular { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // MUST be first: configures the Identity tables (keys, indexes).
        // Without it: "The entity type 'IdentityUserLogin<string>' requires a primary key".
        base.OnModelCreating(modelBuilder);                          // ③ جديد
        
        // ─────────────────────────────────────────────────────────
        // 1) RELATIONSHIP CONFIGURATION (Fluent API, H11 §1.8)
        // ─────────────────────────────────────────────────────────
        
        // Appointment -> Service: Restrict.
        // Default for a required FK is Cascade (deleting a service would
        // silently delete all its appointments). Restrict makes the
        // database refuse to delete a service that has appointments.
        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Hizmet)
            .WithMany()                          // Hizmet has no Randevular list
            .HasForeignKey(r => r.HizmetId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment -> Vet: Restrict (same reason).
        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Veteriner)
            .WithMany(v => v.Randevular)
            .HasForeignKey(r => r.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Pet -> Appointments and Pet -> Vaccines use the convention
        // (required FK => Cascade): deleting a pet deletes its records.

        // ─────────────────────────────────────────────────────────
        // 2) SEED DATA (H10 §5.5): IDs are given explicitly
        // ─────────────────────────────────────────────────────────

        // Services (durations are multiples of 5, see [DakikaKati])
        modelBuilder.Entity<Hizmet>().HasData(
            new Hizmet { Id = 1, Ad = "Muayene",        SureDakika = 30, Ucret = 500 },
            new Hizmet { Id = 2, Ad = "Aşı",            SureDakika = 15, Ucret = 300 },
            new Hizmet { Id = 3, Ad = "Kısırlaştırma",  SureDakika = 90, Ucret = 3000 },
            new Hizmet { Id = 4, Ad = "Diş temizliği",  SureDakika = 60, Ucret = 1500 },
            new Hizmet { Id = 5, Ad = "Tıraş ve bakım", SureDakika = 45, Ucret = 600 },
            new Hizmet { Id = 6, Ad = "Kan tahlili",    SureDakika = 20, Ucret = 450 },
            new Hizmet { Id = 7, Ad = "Röntgen",        SureDakika = 30, Ucret = 900 },
            new Hizmet { Id = 8, Ad = "Mikroçip takma", SureDakika = 15, Ucret = 350 }
        );

        // Vets
        modelBuilder.Entity<Veteriner>().HasData(
            new Veteriner { Id = 1, AdSoyad = "Dr. Ayşe Yılmaz",  Uzmanlik = "Küçük hayvan" },
            new Veteriner { Id = 2, AdSoyad = "Dr. Mehmet Demir", Uzmanlik = "Cerrahi" },
            new Veteriner { Id = 3, AdSoyad = "Dr. Zeynep Kaya",  Uzmanlik = "Dermatoloji" },
            new Veteriner { Id = 4, AdSoyad = "Dr. Can Öztürk",   Uzmanlik = "Egzotik hayvan" },
            new Veteriner { Id = 5, AdSoyad = "Dr. Elif Şahin",   Uzmanlik = "Radyoloji ve laboratuvar" }
        );

        // Many-to-many Vet <-> Service.
        // EF Core creates the join table "HizmetVeteriner" itself.
        // Its columns are named <navigation name> + "Id":
        // "VeterinerlerId" and "HizmetlerId" (H11 §1.7).
        modelBuilder.Entity<Veteriner>()
            .HasMany(v => v.Hizmetler)
            .WithMany(h => h.Veterinerler)
            .UsingEntity(j => j.HasData(
                // Ayşe: Muayene, Aşı, Tıraş, Mikroçip
                new { VeterinerlerId = 1, HizmetlerId = 1 },
                new { VeterinerlerId = 1, HizmetlerId = 2 },
                new { VeterinerlerId = 1, HizmetlerId = 5 },
                new { VeterinerlerId = 1, HizmetlerId = 8 },
                // Mehmet: Muayene, Kısırlaştırma, Diş temizliği
                new { VeterinerlerId = 2, HizmetlerId = 1 },
                new { VeterinerlerId = 2, HizmetlerId = 3 },
                new { VeterinerlerId = 2, HizmetlerId = 4 },
                // Zeynep: Muayene, Aşı, Tıraş
                new { VeterinerlerId = 3, HizmetlerId = 1 },
                new { VeterinerlerId = 3, HizmetlerId = 2 },
                new { VeterinerlerId = 3, HizmetlerId = 5 },
                // Can: Muayene, Aşı, Kan tahlili
                new { VeterinerlerId = 4, HizmetlerId = 1 },
                new { VeterinerlerId = 4, HizmetlerId = 2 },
                new { VeterinerlerId = 4, HizmetlerId = 6 },
                // Elif: Kan tahlili, Röntgen
                new { VeterinerlerId = 5, HizmetlerId = 6 },
                new { VeterinerlerId = 5, HizmetlerId = 7 }
            ));

        // Availability slots
        modelBuilder.Entity<Musaitlik>().HasData(
            // Ayşe: Monday–Friday 09:00–13:00
            new Musaitlik { Id = 1,  VeterinerId = 1, Gun = DayOfWeek.Monday,    Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(13, 0) },
            new Musaitlik { Id = 2,  VeterinerId = 1, Gun = DayOfWeek.Tuesday,   Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(13, 0) },
            new Musaitlik { Id = 3,  VeterinerId = 1, Gun = DayOfWeek.Wednesday, Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(13, 0) },
            new Musaitlik { Id = 4,  VeterinerId = 1, Gun = DayOfWeek.Thursday,  Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(13, 0) },
            new Musaitlik { Id = 5,  VeterinerId = 1, Gun = DayOfWeek.Friday,    Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(13, 0) },
            // Mehmet: Monday, Wednesday, Friday 13:00–18:00
            new Musaitlik { Id = 6,  VeterinerId = 2, Gun = DayOfWeek.Monday,    Baslangic = new TimeOnly(13, 0), Bitis = new TimeOnly(18, 0) },
            new Musaitlik { Id = 7,  VeterinerId = 2, Gun = DayOfWeek.Wednesday, Baslangic = new TimeOnly(13, 0), Bitis = new TimeOnly(18, 0) },
            new Musaitlik { Id = 8,  VeterinerId = 2, Gun = DayOfWeek.Friday,    Baslangic = new TimeOnly(13, 0), Bitis = new TimeOnly(18, 0) },
            // Zeynep: Tuesday, Thursday 09:00–17:00
            new Musaitlik { Id = 9,  VeterinerId = 3, Gun = DayOfWeek.Tuesday,   Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(17, 0) },
            new Musaitlik { Id = 10, VeterinerId = 3, Gun = DayOfWeek.Thursday,  Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(17, 0) },
            // Can: Monday, Thursday 10:00–16:00 and Saturday 10:00–14:00
            new Musaitlik { Id = 11, VeterinerId = 4, Gun = DayOfWeek.Monday,    Baslangic = new TimeOnly(10, 0), Bitis = new TimeOnly(16, 0) },
            new Musaitlik { Id = 12, VeterinerId = 4, Gun = DayOfWeek.Thursday,  Baslangic = new TimeOnly(10, 0), Bitis = new TimeOnly(16, 0) },
            new Musaitlik { Id = 13, VeterinerId = 4, Gun = DayOfWeek.Saturday,  Baslangic = new TimeOnly(10, 0), Bitis = new TimeOnly(14, 0) },
            // Elif: Tuesday, Wednesday, Friday 09:00–15:00
            new Musaitlik { Id = 14, VeterinerId = 5, Gun = DayOfWeek.Tuesday,   Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(15, 0) },
            new Musaitlik { Id = 15, VeterinerId = 5, Gun = DayOfWeek.Wednesday, Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(15, 0) },
            new Musaitlik { Id = 16, VeterinerId = 5, Gun = DayOfWeek.Friday,    Baslangic = new TimeOnly(9, 0),  Bitis = new TimeOnly(15, 0) }
        );

        // Pets (3 owners, 2 pets each). Owner IDs match the users
        // that will be created in H12 (see SeedIds).
        modelBuilder.Entity<EvcilHayvan>().HasData(
            new EvcilHayvan { Id = 1, Ad = "Pamuk",   Tur = "Kedi",   Irk = "Tekir",             DogumTarihi = new DateOnly(2022, 3, 14), Kilo = 4.2m,  SahipId = SeedIds.Sahip1 },
            new EvcilHayvan { Id = 2, Ad = "Karabaş", Tur = "Köpek",  Irk = "Kangal",            DogumTarihi = new DateOnly(2020, 7, 1),  Kilo = 38.5m, SahipId = SeedIds.Sahip1 },
            new EvcilHayvan { Id = 3, Ad = "Boncuk",  Tur = "Kedi",   Irk = "British Shorthair", DogumTarihi = new DateOnly(2023, 1, 20), Kilo = 3.8m,  SahipId = SeedIds.Sahip2 },
            new EvcilHayvan { Id = 4, Ad = "Zeytin",  Tur = "Köpek",  Irk = "Golden Retriever",  DogumTarihi = new DateOnly(2021, 11, 5), Kilo = 29.0m, SahipId = SeedIds.Sahip2 },
            new EvcilHayvan { Id = 5, Ad = "Maviş",   Tur = "Kuş",    Irk = "Muhabbet kuşu",     DogumTarihi = new DateOnly(2024, 2, 10), Kilo = 0.04m, SahipId = SeedIds.Sahip3 },
            new EvcilHayvan { Id = 6, Ad = "Fıstık",  Tur = "Tavşan", Irk = "Hollanda Lop",      DogumTarihi = new DateOnly(2023, 6, 18), Kilo = 1.7m,  SahipId = SeedIds.Sahip3 }
        );

        // Vaccine records: some next doses are in the past, some upcoming,
        // so "upcoming vaccines" (API + MCP) has something to return.
        modelBuilder.Entity<AsiKaydi>().HasData(
            new AsiKaydi { Id = 1, EvcilHayvanId = 1, AsiAdi = "Karma aşı",       YapildigiTarih = new DateOnly(2025, 12, 20), SonrakiDoz = new DateOnly(2026, 12, 20) },
            new AsiKaydi { Id = 2, EvcilHayvanId = 1, AsiAdi = "Kuduz",           YapildigiTarih = new DateOnly(2026, 3, 10),  SonrakiDoz = new DateOnly(2027, 3, 10) },
            new AsiKaydi { Id = 3, EvcilHayvanId = 1, AsiAdi = "İç parazit",      YapildigiTarih = new DateOnly(2026, 10, 1),  SonrakiDoz = new DateOnly(2027, 1, 1) },
            new AsiKaydi { Id = 4, EvcilHayvanId = 2, AsiAdi = "Kuduz",           YapildigiTarih = new DateOnly(2026, 5, 15),  SonrakiDoz = new DateOnly(2027, 5, 15) },
            new AsiKaydi { Id = 5, EvcilHayvanId = 2, AsiAdi = "Karma aşı (DHPPi)", YapildigiTarih = new DateOnly(2026, 1, 10), SonrakiDoz = new DateOnly(2027, 1, 10) },
            new AsiKaydi { Id = 6, EvcilHayvanId = 3, AsiAdi = "Karma aşı",       YapildigiTarih = new DateOnly(2026, 11, 2),  SonrakiDoz = new DateOnly(2026, 12, 28) },
            new AsiKaydi { Id = 7, EvcilHayvanId = 4, AsiAdi = "Kuduz",           YapildigiTarih = new DateOnly(2026, 8, 20),  SonrakiDoz = new DateOnly(2027, 8, 20) },
            new AsiKaydi { Id = 8, EvcilHayvanId = 4, AsiAdi = "Lyme",            YapildigiTarih = new DateOnly(2026, 9, 1),   SonrakiDoz = null },
            new AsiKaydi { Id = 9, EvcilHayvanId = 6, AsiAdi = "RHD",             YapildigiTarih = new DateOnly(2026, 6, 1),   SonrakiDoz = new DateOnly(2027, 6, 1) }
        );

        // Appointments. Each one is inside the vet's availability,
        // and the vet offers that service. Duration and price are
        // copied from the service. All four statuses are represented.
        modelBuilder.Entity<Randevu>().HasData(
            // Completed (with exam notes)
            new Randevu { Id = 1, EvcilHayvanId = 1, HizmetId = 2, VeterinerId = 1, Baslangic = new DateTime(2026, 12, 10, 9, 30, 0),  SureDakika = 15, Ucret = 300,  Durum = RandevuDurum.Tamamlandi, MuayeneNotu = "Karma aşı yapıldı. Genel durumu iyi." },
            new Randevu { Id = 2, EvcilHayvanId = 2, HizmetId = 4, VeterinerId = 2, Baslangic = new DateTime(2026, 12, 9, 14, 0, 0),   SureDakika = 60, Ucret = 1500, Durum = RandevuDurum.Tamamlandi, MuayeneNotu = "Diş taşları temizlendi, iki hafta yumuşak mama önerildi." },
            new Randevu { Id = 3, EvcilHayvanId = 4, HizmetId = 7, VeterinerId = 5, Baslangic = new DateTime(2026, 12, 15, 11, 0, 0),  SureDakika = 30, Ucret = 900,  Durum = RandevuDurum.Tamamlandi, MuayeneNotu = "Kalça röntgeni normal." },
            // Rejected
            new Randevu { Id = 4, EvcilHayvanId = 3, HizmetId = 2, VeterinerId = 3, Baslangic = new DateTime(2026, 12, 3, 14, 0, 0),   SureDakika = 15, Ucret = 300,  Durum = RandevuDurum.Reddedildi },
            // Approved (upcoming)
            new Randevu { Id = 5, EvcilHayvanId = 3, HizmetId = 1, VeterinerId = 3, Baslangic = new DateTime(2026, 12, 22, 10, 0, 0),  SureDakika = 30, Ucret = 500,  Durum = RandevuDurum.Onaylandi },
            new Randevu { Id = 6, EvcilHayvanId = 5, HizmetId = 6, VeterinerId = 5, Baslangic = new DateTime(2026, 12, 18, 9, 30, 0),  SureDakika = 20, Ucret = 450,  Durum = RandevuDurum.Onaylandi },
            // Waiting for approval
            new Randevu { Id = 7, EvcilHayvanId = 4, HizmetId = 3, VeterinerId = 2, Baslangic = new DateTime(2026, 12, 21, 13, 30, 0), SureDakika = 90, Ucret = 3000, Durum = RandevuDurum.Bekliyor },
            new Randevu { Id = 8, EvcilHayvanId = 6, HizmetId = 1, VeterinerId = 4, Baslangic = new DateTime(2026, 12, 24, 11, 0, 0),  SureDakika = 30, Ucret = 500,  Durum = RandevuDurum.Bekliyor },
            new Randevu { Id = 9, EvcilHayvanId = 1, HizmetId = 5, VeterinerId = 1, Baslangic = new DateTime(2026, 12, 21, 10, 0, 0),  SureDakika = 45, Ucret = 600,  Durum = RandevuDurum.Bekliyor }
        );
    }
}