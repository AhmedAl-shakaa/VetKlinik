using VetKlinik.Models;

namespace VetKlinik.ViewModels;

// Everything the list page needs: services + search, sort and paging state
public class HizmetListeVM
{
    public List<Hizmet> Hizmetler { get; set; } = [];
    public string? Kelime { get; set; }        // search text
    public string? Sirala { get; set; }        // sort type
    public int Sayfa { get; set; }             // current page
    public int ToplamSayfa { get; set; }
    public int ToplamHizmet { get; set; }      // count after filtering, before paging
}