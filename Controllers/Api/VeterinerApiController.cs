using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Dtos;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api;

[ApiController]                 // automatic 400 for invalid input, [FromBody] inference
[Route("api/veterinerler")]
public class VeterinerApiController : ControllerBase   // ControllerBase: no Views, API only
{
    private readonly IVeterinerServisi _servis;
    public VeterinerApiController(IVeterinerServisi servis) => _servis = servis;

    // GET /api/veterinerler?hizmetId=1
    [HttpGet]
    public async Task<ActionResult<List<VeterinerDto>>> Liste([FromQuery] int? hizmetId)
    {
        var sorgu = _servis.SorguHizmetlerle();
        if (hizmetId != null)
            sorgu = sorgu.Where(v => v.Hizmetler.Any(h => h.Id == hizmetId));   // LINQ filter -> SQL EXISTS

        var liste = await sorgu
            .OrderBy(v => v.AdSoyad)
            .Select(v => new VeterinerDto(v.Id, v.AdSoyad, v.Uzmanlik,
                         v.Hizmetler.OrderBy(h => h.Ad).Select(h => h.Ad).ToList()))
            .ToListAsync();

        return Ok(liste);   // 200
    }

    // GET /api/veterinerler/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<VeterinerDto>> Getir(int id)
    {
        var v = await _servis.DetayGetirAsync(id);
        if (v == null) return NotFound();   // 404

        return Ok(new VeterinerDto(v.Id, v.AdSoyad, v.Uzmanlik,
                  v.Hizmetler.OrderBy(h => h.Ad).Select(h => h.Ad).ToList()));
    }
}