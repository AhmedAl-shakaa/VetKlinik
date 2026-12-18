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

       // GET /api/hayvanlar/1/asilar  -> history + upcoming doses (logic lives in the service)
    [HttpGet("{id:int}/asilar")]
    public async Task<ActionResult<AsiTakvimiDto>> Asilar(int id)
    {
        var dto = await _servis.AsiTakvimiAsync(id, KullaniciId, Admin);
        return dto == null ? NotFound() : Ok(dto);
    }
}