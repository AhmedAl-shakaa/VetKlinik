using VetKlinik.Models;

namespace VetKlinik.ViewModels;

// كل ما تحتاجه صفحة القائمة: الخدمات + حالة البحث والترتيب والصفحة
public class HizmetListeVM
{
    public List<Hizmet> Hizmetler { get; set; } = [];
    public string? Kelime { get; set; }        // كلمة البحث
    public string? Sirala { get; set; }        // نوع الترتيب
    public int Sayfa { get; set; }             // الصفحة الحالية
    public int ToplamSayfa { get; set; }
    public int ToplamHizmet { get; set; }      // العدد بعد الفلترة وقبل التقسيم
}