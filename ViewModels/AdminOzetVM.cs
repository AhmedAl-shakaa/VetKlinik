using VetKlinik.Dtos;

namespace VetKlinik.ViewModels;

public class AdminOzetVM
{
    public int HizmetSayisi { get; set; }
    public int VeterinerSayisi { get; set; }
    public int HayvanSayisi { get; set; }
    public int UyeSayisi { get; set; }
    public int BekleyenRandevu { get; set; }
    public int BugunkuRandevu { get; set; }
    public List<HizmetRaporDto> Rapor { get; set; } = new();
}