using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models;

public class Veteriner
{
    public int Id { get; set; }

    [MaxLength(60)]
    public string AdSoyad { get; set; } = "";

    [MaxLength(100)]
    public string Uzmanlik { get; set; } = "";   // e.g. "Küçük hayvan", "Cerrahi"

    // Login account of the vet (will be linked with Identity in H12).
    public string? KullaniciId { get; set; }

    public List<Hizmet> Hizmetler { get; set; } = [];        // many-to-many
    public List<Musaitlik> Musaitlikler { get; set; } = [];  // one-to-many
    public List<Randevu> Randevular { get; set; } = [];      // one-to-many
}