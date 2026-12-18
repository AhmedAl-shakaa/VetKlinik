using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using ModelContextProtocol.Server;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Services;

namespace VetKlinik.Mcp;

// MCP tools. They call THE SAME services as MVC pages and REST API -> business rules in one place.
[McpServerToolType]
public class VetKlinikAraclari
{
    private readonly IRandevuServisi _randevu;
    private readonly IEvcilHayvanServisi _hayvan;
    private readonly IHizmetServisi _hizmet;
    private readonly IHttpContextAccessor _http;

    public VetKlinikAraclari(IRandevuServisi randevu, IEvcilHayvanServisi hayvan,
                             IHizmetServisi hizmet, IHttpContextAccessor http)
    {
        _randevu = randevu;
        _hayvan = hayvan;
        _hizmet = hizmet;
        _http = http;
    }

    // The user who owns the Bearer token (set by McpTokenHandler)
    private ClaimsPrincipal Kullanici => _http.HttpContext!.User;
    private string KullaniciId => Kullanici.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool Admin => Kullanici.IsInRole(Roller.Admin);

    private static readonly JsonSerializerOptions JsonAyar = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)   // keep Turkish characters readable
    };
    private static string Json(object o) => JsonSerializer.Serialize(o, JsonAyar);

    [McpServerTool(Name = "hizmetler"), Description("Klinikteki hizmetleri id, süre (dakika) ve ücretleriyle listeler.")]
    public async Task<string> Hizmetler()
    {
        var liste = (await _hizmet.HepsiAsync())
            .Select(h => new HizmetDto(h.Id, h.Ad, h.SureDakika, h.Ucret))
            .ToList();
        return Json(liste);
    }

    [McpServerTool(Name = "uygun_saatler"),
     Description("Belirtilen gün için seçilen hizmeti veren ve boş saati olan hekimleri ve saatleri listeler.")]
    public async Task<string> UygunSaatler(
        [Description("Hizmet id'si (hizmetler aracından alınır)")] int hizmetId,
        [Description("Tarih, yyyy-MM-dd formatında (ör. 2026-12-21)")] string tarih)
    {
        if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gun))
            return Json(new { hata = "Tarih yyyy-MM-dd formatında olmalıdır." });

        var liste = await _randevu.UygunHekimlerAsync(hizmetId, gun);
        return liste.Count == 0
            ? Json(new { mesaj = "Bu gün için uygun hekim veya saat yok." })
            : Json(liste);
    }

    [McpServerTool(Name = "asi_takvimi"),
     Description("Kullanıcıya ait evcil hayvanın geçmiş ve yaklaşan aşılarını döner.")]
    public async Task<string> AsiTakvimi(
        [Description("Evcil hayvanın adı (ör. Pamuk)")] string hayvanAdi)
    {
        // Search only among the token owner's pets
        var e = await _hayvan.AdIleBulAsync(hayvanAdi, KullaniciId, Admin);
        if (e == null)
            return Json(new { hata = $"'{hayvanAdi}' adında size ait bir hayvan bulunamadı." });

        return Json((await _hayvan.AsiTakvimiAsync(e.Id, KullaniciId, Admin))!);
    }

    [McpServerTool(Name = "randevu_olustur"),
     Description("Kullanıcının hayvanı için 'Bekliyor' durumunda randevu oluşturur. Çakışma varsa nedenini açıklar.")]
    public async Task<string> RandevuOlustur(
        [Description("Evcil hayvanın adı")] string hayvanAdi,
        [Description("Hizmet id'si")] int hizmetId,
        [Description("Veteriner id'si (uygun_saatler aracından)")] int veterinerId,
        [Description("Başlangıç, yyyy-MM-ddTHH:mm formatında (ör. 2026-12-21T15:00)")] string baslangic)
    {
        if (!Kullanici.IsInRole(Roller.Uye))
            return Json(new { hata = "Randevu yalnızca üye (hayvan sahibi) hesabıyla oluşturulabilir." });

        if (!DateTime.TryParseExact(baslangic, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var bas))
            return Json(new { hata = "Başlangıç yyyy-MM-ddTHH:mm formatında olmalıdır." });

        var e = await _hayvan.AdIleBulAsync(hayvanAdi, KullaniciId, false);
        if (e == null)
            return Json(new { hata = $"'{hayvanAdi}' adında size ait bir hayvan bulunamadı." });

        // SAME method as the MVC booking page and POST /api/randevular
        var (randevu, hata) = await _randevu.OlusturAsync(e.Id, hizmetId, veterinerId, bas, KullaniciId);
        if (hata != null)
            return Json(new { hata });   // the reason (conflict, outside hours, ...)

        var tam = await _randevu.BulAsync(randevu!.Id, KullaniciId, false, null);
        return Json(new { mesaj = "Randevu oluşturuldu, onay bekleniyor.", randevu = RandevuDto.From(tam!) });
    }
}