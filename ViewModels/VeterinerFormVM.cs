using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;

namespace VetKlinik.ViewModels;

// One form model for both Ekle and Duzenle (avoids over-posting: no Id, no KullaniciId here)
public class VeterinerFormVM
{
    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "{0} {2}-{1} karakter olmalıdır.")]
    [Display(Name = "Ad soyad")]
    public string? AdSoyad { get; set; }

    [Required(ErrorMessage = "{0} zorunludur.")]
    [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Uzmanlık")]
    public string? Uzmanlik { get; set; }

    // Checked checkboxes all share name="SeciliHizmetIdler" -> model binding fills this list
    public List<int> SeciliHizmetIdler { get; set; } = new();

    // Display-only data (not posted by the form, refilled by the controller)
    public List<Hizmet> TumHizmetler { get; set; } = new();
    public List<Musaitlik> Musaitlikler { get; set; } = new();
}