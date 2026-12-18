namespace VetKlinik.Dtos;

// DTO = only the data we want to expose (no navigation properties, no internal fields)
public record HizmetRaporDto(
    int HizmetId,
    string HizmetAdi,
    int RandevuSayisi,      // all non-rejected appointments
    int TamamlananSayisi,   // completed ones
    decimal Gelir);         // revenue from completed appointments