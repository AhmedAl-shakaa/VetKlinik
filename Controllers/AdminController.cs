using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Services;

namespace VetKlinik.Controllers;

[Authorize(Roles = Roller.Admin)]   // whole controller: admin only
public class AdminController : Controller
{
    private readonly IRaporServisi _rapor;
    public AdminController(IRaporServisi rapor) => _rapor = rapor;

    public async Task<IActionResult> Index() => View(await _rapor.OzetAsync());
}