using Microsoft.EntityFrameworkCore;
using VetKlinik.Models;

namespace VetKlinik.Data;

// باب قاعدة البيانات (H10 §4.3). يقوم بثلاثة أعمال:
// 1) يدير الاتصال  2) يتتبّع الكائنات التي يقرؤها  3) SaveChanges يحوّل التغييرات إلى SQL
public class VetKlinikContext : DbContext
{
    // الإعدادات (provider ونص الاتصال) تأتي من الخارج عبر AddDbContext
    public VetKlinikContext(DbContextOptions<VetKlinikContext> options) : base(options) { }

    // كل DbSet = جدول. اسم الجدول = اسم الخاصية: "Hizmetler"
    public DbSet<Hizmet> Hizmetler { get; set; }

    // البيانات الأولية: حتى لا يكون الجدول فارغاً عند إنشائه (H10 §5.5)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hizmet>().HasData(
            new Hizmet { Id = 1, Ad = "Muayene",        SureDakika = 30, Ucret = 500 },
            new Hizmet { Id = 2, Ad = "Aşı",            SureDakika = 15, Ucret = 300 },
            new Hizmet { Id = 3, Ad = "Kısırlaştırma",  SureDakika = 90, Ucret = 3000 },
            new Hizmet { Id = 4, Ad = "Diş temizliği",  SureDakika = 60, Ucret = 1500 },
            new Hizmet { Id = 5, Ad = "Tıraş ve bakım", SureDakika = 45, Ucret = 600 }
        );
    }
}