namespace VetKlinik.Models;

public class Klinik
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public TimeOnly AcilisSaati { get; set; }    // ساعة الفتح
    public TimeOnly KapanisSaati { get; set; }   // ساعة الإغلاق
}