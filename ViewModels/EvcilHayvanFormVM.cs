using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

// No Id, no SahipId: owner is taken from the login cookie, never from the form (over-posting)
public class EvcilHayvanFormVM
{
    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "{0} {2}-{1} karakter olmalıdır.")]
    [Display(Name = "Ad")]
    public string? Ad { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(40, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Tür")]
    public string? Tur { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(40, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Irk")]
    public string? Irk { get; set; }

    // DateTime + DataType.Date -> <input type="date"> with value "yyyy-MM-dd" (browser-friendly)
    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum tarihi")]
    public DateTime? DogumTarihi { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [Range(0.01, 200.0, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public decimal? Kilo { get; set; }
}