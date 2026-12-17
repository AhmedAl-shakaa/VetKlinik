using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models;

public enum RandevuDurum
{
    Bekliyor,     // created state (required by the assignment)
    Onaylandi,
    Reddedildi,
    Tamamlandi    // after this, the vet can write an examination note
}

public class Randevu
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public DateTime Baslangic { get; set; }

    // Copied from the service at booking time: if the service price
    // changes later, old appointments keep their original values.
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }

    public RandevuDurum Durum { get; set; } = RandevuDurum.Bekliyor;

    [MaxLength(1000)]
    public string? MuayeneNotu { get; set; }

    // Computed, no setter -> EF Core does not create a column (H10 §5.6).
    // Used later for the overlap (conflict) check.
    public DateTime Bitis => Baslangic.AddMinutes(SureDakika);
}