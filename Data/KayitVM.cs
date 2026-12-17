using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

public class KayitVM
{
    [Required(ErrorMessage = "{0} zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta yazın.")]
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} en az {2} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Parola")]
    public string? Parola { get; set; }

    // nameof: a typo becomes a compile error (H06 §2.5)
    [Compare(nameof(Parola), ErrorMessage = "Parolalar aynı değil.")]
    [DataType(DataType.Password)]
    [Display(Name = "Parola (tekrar)")]
    public string? ParolaTekrar { get; set; }
}