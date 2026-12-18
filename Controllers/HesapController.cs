using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.ViewModels;
using System.Security.Cryptography;
using VetKlinik.Mcp;
using Microsoft.AspNetCore.Authorization;

namespace VetKlinik.Controllers;

public class HesapController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;       // create users, roles
    private readonly SignInManager<IdentityUser> _signInManager;   // login / logout (cookie)

    public HesapController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // ───── Login ─────

    // returnUrl: the page the user tried to open before being sent here (e.g. /Hizmet/Ekle)
    [HttpGet]
    public IActionResult Giris(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new GirisVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisVM girdi, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(girdi);

        // Checks the password hash; on success writes the encrypted+signed login cookie
        var sonuc = await _signInManager.PasswordSignInAsync(
            girdi.Email!, girdi.Parola!, girdi.BeniHatirla, lockoutOnFailure: false);

        if (!sonuc.Succeeded)
        {
            // Same message for "no such user" and "wrong password":
            // do not tell an attacker which e-mails exist.
            ModelState.AddModelError(string.Empty, "E-posta veya parola hatalı.");
            return View(girdi);
        }

        // Only redirect to OUR OWN pages (prevents open redirect: ?returnUrl=https://evil.com)
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    // ───── Register (new members get the "Uye" role) ─────

    [HttpGet]
    public IActionResult Kayit() => View(new KayitVM());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(KayitVM girdi)
    {
        if (!ModelState.IsValid)
            return View(girdi);

        var kullanici = new IdentityUser { UserName = girdi.Email, Email = girdi.Email };

        // Identity hashes the password; the plain text is never stored
        var sonuc = await _userManager.CreateAsync(kullanici, girdi.Parola!);
        if (!sonuc.Succeeded)
        {
            // e.g. "Email is already taken" -> shown in the summary (H06 §3.4)
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);
            return View(girdi);
        }

        // The role is decided by the SERVER, never by the form (over-posting, H04)
        await _userManager.AddToRoleAsync(kullanici, Roller.Uye);

        await _signInManager.SignInAsync(kullanici, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    // ───── Logout (POST + token: a GET logout link could be triggered by other sites, H05) ─────

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await _signInManager.SignOutAsync();   // deletes the login cookie
        return RedirectToAction("Index", "Home");
    }

    // ───── 403 page ─────
    [HttpGet]
    public IActionResult ErisimEngellendi() => View();

        // ───────── PERSONAL MCP TOKEN ─────────
    [Authorize]
    public IActionResult McpAnahtar() => View();

    [Authorize]
    [HttpPost, ActionName("McpAnahtar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> McpAnahtarOlustur()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        // 256-bit random token; only its hash is saved. A new token replaces (revokes) the old one.
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        await _userManager.SetAuthenticationTokenAsync(user, McpTokenHandler.Saglayici,
                                                       McpTokenHandler.TokenAdi, McpTokenHandler.Hashle(token));

        ViewData["Token"] = token;   // shown ONCE, never stored in plain text
        return View();
    }
}