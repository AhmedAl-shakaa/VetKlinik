using VetKlinik.Models;
using VetKlinik.Dtos;

namespace VetKlinik.Services;

public interface IEvcilHayvanServisi
{
    Task<List<EvcilHayvan>> ListeAsync(string kullaniciId, bool admin);
    Task<EvcilHayvan?> BulAsync(int id, string kullaniciId, bool admin);
    Task EkleAsync(EvcilHayvan hayvan);
    Task KaydetAsync();
    Task SilAsync(EvcilHayvan hayvan);
    Task<bool> RandevusuVarMiAsync(int id);

    Task AsiEkleAsync(AsiKaydi asi);
    Task<int?> AsiSilAsync(int asiId, string kullaniciId, bool admin);

    Task<AsiKaydi?> AsiBulAsync(int asiId, string kullaniciId, bool admin);

    Task<EvcilHayvan?> AdIleBulAsync(string ad, string kullaniciId, bool admin);
    Task<AsiTakvimiDto?> AsiTakvimiAsync(int id, string kullaniciId, bool admin);
}