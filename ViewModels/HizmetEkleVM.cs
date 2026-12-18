using System.ComponentModel.DataAnnotations;
using VetKlinik.Validation;

namespace VetKlinik.ViewModels;

public class HizmetEkleVM
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]                                         
    [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")] 
    [Display(Name = "Hizmet adı")]
    public string? Ad { get; set; } = "";
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]                                         
    [Range(5, 480, ErrorMessage = "{0} {1} ile {2} dakika arasında olmalıdır.")]               
    [DakikaKati(5)]
    [Display(Name = "Süre (dakika)")]
    public int? SureDakika { get; set; }
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]                                         
    [Range(1.0, 100000.0, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")] 
    [Display(Name = "Ücret (TL)")]
    public decimal? Ucret { get; set; }
    // No Id property: even if someone posts one, there is nothing to bind it to, so it is ignored
}