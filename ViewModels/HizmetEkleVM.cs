using System.ComponentModel.DataAnnotations;


namespace VetKlinik.ViewModels;

public class HizmetEkleVM
{
    [Display(Name = "Hizmet adı")]
    public string Ad { get; set; } = "";
    [Display(Name = "Süre (dakika)")]
    public int SureDakika { get; set; }
    [Display(Name = "Ücret (TL)")]
    public decimal Ucret { get; set; }
    // Id غير موجود: حتى لو أرسله أحد، لا يوجد مكان يُربط فيه فيُتجاهل
}