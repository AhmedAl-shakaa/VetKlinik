using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models;

// Model: "البيانات كيف تبدو؟" (H02 §1.1)
public class Hizmet
{
    public int Id { get; set; }

    [MaxLength(50)]   
    public string Ad { get; set; } = "";     // اسم الخدمة: Muayene, Aşı...
    
    public int SureDakika { get; set; }      // المدة بالدقائق
    public decimal Ucret { get; set; }       // السعر
}