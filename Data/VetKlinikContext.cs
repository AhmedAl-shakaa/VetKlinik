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
}