using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;

namespace VetKlinik.Dtos;

// DTOs: only what the client needs. No navigation cycles, no SahipId/KullaniciId leaks.

public record VeterinerDto(int Id, string AdSoyad, string Uzmanlik, List<string> Hizmetler);

public record UygunHekimDto(int VeterinerId, string AdSoyad, List<string> Saatler);

public record AsiDto(int Id, string AsiAdi, DateOnly YapildigiTarih, DateOnly? SonrakiDoz);

public record AsiTakvimiDto(int HayvanId, string HayvanAdi, List<AsiDto> Gecmis, List<AsiDto> Yaklasan);

public record RandevuDto(int Id, string Hayvan, string Hizmet, string Veteriner,
                         DateTime Baslangic, DateTime Bitis, int SureDakika, decimal Ucret, string Durum)
{
    // Entity -> DTO mapping in one place
    public static RandevuDto From(Randevu r) => new(
        r.Id, r.EvcilHayvan!.Ad, r.Hizmet!.Ad, r.Veteriner!.AdSoyad,
        r.Baslangic, r.Bitis, r.SureDakika, r.Ucret, r.Durum.Yazi());
}

// Request body for POST /api/randevular. [ApiController] returns 400 automatically if invalid.
public class RandevuOlusturDto
{
    [Required] public int? EvcilHayvanId { get; set; }
    [Required] public int? HizmetId { get; set; }
    [Required] public int? VeterinerId { get; set; }
    [Required] public DateTime? Baslangic { get; set; }
}
    public record HizmetDto(int Id, string Ad, int SureDakika, decimal Ucret);