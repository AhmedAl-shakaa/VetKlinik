using VetKlinik.Models;

namespace VetKlinik.ViewModels;

// Everything the vet list page needs: vets, the selected filter,
// and all services for the filter dropdown.
public class VeterinerListeVM
{
    public List<Veteriner> Veterinerler { get; set; } = [];
    public int? HizmetId { get; set; }                 // selected filter (null = all)
    public List<Hizmet> Hizmetler { get; set; } = [];  // dropdown options
}