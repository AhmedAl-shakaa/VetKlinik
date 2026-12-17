using VetKlinik.Models;

namespace VetKlinik.Services;

public interface IVeterinerServisi
{
    // Query of vets WITH their services loaded (Include). Not executed yet.
    IQueryable<Veteriner> SorguHizmetlerle();

    // One vet with services and availability slots (null if not found).
    Task<Veteriner?> DetayGetirAsync(int id);
}