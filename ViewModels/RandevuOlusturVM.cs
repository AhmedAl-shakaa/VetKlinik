using VetKlinik.Models;

namespace VetKlinik.ViewModels;

public class RandevuOlusturVM
{
    // Search inputs (GET form)
    public int? HizmetId { get; set; }
    public int? VeterinerId { get; set; }
    public DateTime? Tarih { get; set; }

    // Display data
    public List<EvcilHayvan> Hayvanlar { get; set; } = new();
    public List<Hizmet> Hizmetler { get; set; } = new();
    public List<Veteriner> Veterinerler { get; set; } = new();
    public List<DateTime> Saatler { get; set; } = new();
    public bool Arandi { get; set; }   // true after "Uygun saatleri göster"
}