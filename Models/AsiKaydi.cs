using System.ComponentModel.DataAnnotations;

namespace VetKlinik.Models;

public class AsiKaydi
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }          // foreign key
    public EvcilHayvan? EvcilHayvan { get; set; }   // navigation

    [MaxLength(60)]
    public string AsiAdi { get; set; } = "";

    public DateOnly YapildigiTarih { get; set; }
    public DateOnly? SonrakiDoz { get; set; }       // nullable: maybe no next dose
}