using System.ComponentModel.DataAnnotations;

namespace VetKlinik.ViewModels;

public class GirisVM
{
    [Required(ErrorMessage = "{0} zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta yazın.")]
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Password)]           // type="password" (not a validation rule, H06 §2.4)
    [Display(Name = "Parola")]
    public string? Parola { get; set; }

    [Display(Name = "Beni hatırla")]
    public bool BeniHatirla { get; set; }   // persistent cookie or session cookie (H07 §2.4)
}