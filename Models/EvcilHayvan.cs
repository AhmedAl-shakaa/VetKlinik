using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models;

public class EvcilHayvan
{
    public int Id { get; set; }

    [MaxLength(40)]
    public string Ad { get; set; } = "";

    [MaxLength(40)]
    public string Tur { get; set; } = "";        // species: Kedi, Köpek...

    [MaxLength(40)]
    public string Irk { get; set; } = "";        // breed

    public DateOnly DogumTarihi { get; set; }
    public decimal Kilo { get; set; }

    // Owner = Identity user id (H12). Every query for pets
    // will filter by this, so a member cannot see other members' pets.
    public string SahipId { get; set; } = "";

    public List<AsiKaydi> AsiKayitlari { get; set; } = [];   // one-to-many
    public List<Randevu> Randevular { get; set; } = [];      // one-to-many
}