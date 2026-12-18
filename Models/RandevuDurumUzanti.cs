namespace VetKlinik.Models;

// Extension methods: Turkish label + Bootstrap color for each status (used in several views)
public static class RandevuDurumUzanti
{
    public static string Yazi(this RandevuDurum d) => d switch
    {
        RandevuDurum.Bekliyor => "Bekliyor",
        RandevuDurum.Onaylandi => "Onaylandı",
        RandevuDurum.Reddedildi => "Reddedildi",
        _ => "Tamamlandı"
    };

    public static string Renk(this RandevuDurum d) => d switch
    {
        RandevuDurum.Bekliyor => "warning text-dark",
        RandevuDurum.Onaylandi => "success",
        RandevuDurum.Reddedildi => "danger",
        _ => "secondary"
    };
}