using VetKlinik.Dtos;
using VetKlinik.ViewModels;

namespace VetKlinik.Services;

public interface IRaporServisi
{
    Task<List<HizmetRaporDto>> HizmetRaporuAsync();
    Task<AdminOzetVM> OzetAsync();

}