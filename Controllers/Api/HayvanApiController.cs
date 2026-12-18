using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Dtos;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/hayvanlar")]
public class HayvanApiController : ControllerBase
{
    private readonly IEvcilHayvanServisi _servis;
    public HayvanApiController(IEvcilHayvanServisi servis) => _servis = servis;

    private string KullaniciId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private bool Admin => User.IsInRole(Roller.Admin);

    // GET /api/hayvanlar/1/asilar  -> history + upcoming doses
    [HttpGet("{id:int}/asilar")]
    public async Task<ActionResult<AsiTakvimiDto>> Asilar(int id)
    {
        // Same ownership filter as MVC: another member's pet -> 404
        var e = await _servis.BulAsync(id, KullaniciId, Admin);
        if (e == null) return NotFound();

        var bugun = DateOnly.FromDateTime(DateTime.Today);

        var gecmis = e.AsiKayitlari
            .OrderByDescending(a => a.YapildigiTarih)
            .Select(a => new AsiDto(a.Id, a.AsiAdi, a.YapildigiTarih, a.SonrakiDoz))
            .ToList();

        var yaklasan = e.AsiKayitlari
            .Where(a => a.SonrakiDoz != null && a.SonrakiDoz >= bugun)   // LINQ filter
            .OrderBy(a => a.SonrakiDoz)
            .Select(a => new AsiDto(a.Id, a.AsiAdi, a.YapildigiTarih, a.SonrakiDoz))
            .ToList();

        return Ok(new AsiTakvimiDto(e.Id, e.Ad, gecmis, yaklasan));
    }
}