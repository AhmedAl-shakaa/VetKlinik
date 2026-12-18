using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Route("api")]
public class RandevuApiController : ControllerBase
{
    private readonly IRandevuServisi _servis;
    private readonly IHizmetServisi _hizmetServisi;

    public RandevuApiController(IRandevuServisi servis, IHizmetServisi hizmetServisi)
    {
        _servis = servis;
        _hizmetServisi = hizmetServisi;
    }

    private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool Admin => User.IsInRole(Roller.Admin);

    // GET /api/uygun-hekimler?hizmetId=3&tarih=2026-12-21
    [HttpGet("uygun-hekimler")]
    public async Task<ActionResult<List<UygunHekimDto>>> UygunHekimler([FromQuery] int? hizmetId, [FromQuery] DateOnly? tarih)
    {
        if (hizmetId == null || tarih == null)
            return BadRequest(new { hata = "hizmetId ve tarih (yyyy-MM-dd) zorunludur." });   // 400

        if (await _hizmetServisi.BulAsync(hizmetId.Value) == null)
            return NotFound(new { hata = "Hizmet bulunamadı." });                              // 404

        return Ok(await _servis.UygunHekimlerAsync(hizmetId.Value, tarih.Value));             // 200
    }

    // GET /api/randevular/7  (visibility rules = same as MVC)
    [Authorize]
    [HttpGet("randevular/{id:int}")]
    public async Task<ActionResult<RandevuDto>> Getir(int id)
    {
        int? vetId = User.IsInRole(Roller.Veteriner) ? await _servis.VeterinerIdBulAsync(KullaniciId) : null;
        var r = await _servis.BulAsync(id, KullaniciId, Admin, vetId);
        if (r == null) return NotFound();
        return Ok(RandevuDto.From(r));
    }

    // POST /api/randevular   body: { "evcilHayvanId":1, "hizmetId":1, "veterinerId":1, "baslangic":"2026-12-21T09:00" }
    [Authorize(Roles = Roller.Uye)]
    [HttpPost("randevular")]
    public async Task<ActionResult<RandevuDto>> Olustur(RandevuOlusturDto dto)
    {
        // Same service method as the MVC page -> same conflict rules
        var (randevu, hata) = await _servis.OlusturAsync(
            dto.EvcilHayvanId!.Value, dto.HizmetId!.Value, dto.VeterinerId!.Value, dto.Baslangic!.Value, KullaniciId);

        if (hata != null)
            return BadRequest(new { hata });   // 400 + the reason (e.g. conflict)

        var tam = await _servis.BulAsync(randevu!.Id, KullaniciId, false, null);   // load names for the DTO
        // 201 Created + Location header: /api/randevular/{id}
        return CreatedAtAction(nameof(Getir), new { id = randevu.Id }, RandevuDto.From(tam!));
    }

    // GET /api/rapor/hizmetler  (LINQ GroupBy report)
    [Authorize(Roles = Roller.Admin)]
    [HttpGet("rapor/hizmetler")]
    public async Task<ActionResult<List<HizmetRaporDto>>> HizmetRaporu(
        [FromServices] IRaporServisi rapor) => Ok(await rapor.HizmetRaporuAsync());
}