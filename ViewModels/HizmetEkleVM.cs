namespace VetKlinik.ViewModels;


public class HizmetEkleVM
{
    public string Ad { get; set; } = "";
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    // Id غير موجود: حتى لو أرسله أحد، لا يوجد مكان يُربط فيه فيُتجاهل
}