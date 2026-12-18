using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VetKlinik.Data;

namespace VetKlinik.Mcp;

// Authentication scheme for MCP clients: "Authorization: Bearer <personal token>"
public class McpTokenHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string Sema = "McpToken";
    public const string Saglayici = "VetKlinikMcp";   // LoginProvider column in AspNetUserTokens
    public const string TokenAdi = "Token";

    private readonly VetKlinikContext _db;
    private readonly SignInManager<IdentityUser> _signIn;

    public McpTokenHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger,
                           UrlEncoder encoder, VetKlinikContext db, SignInManager<IdentityUser> signIn)
        : base(options, logger, encoder)
    {
        _db = db;
        _signIn = signIn;
    }

    // Only the SHA-256 hash is stored in the DB (like a password): a DB leak does not leak tokens
    public static string Hashle(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? header = Request.Headers.Authorization;
        if (string.IsNullOrEmpty(header) || !header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return AuthenticateResult.NoResult();                 // no token -> 401 on /mcp

        var hash = Hashle(header["Bearer ".Length..].Trim());
        var kayit = await _db.UserTokens.FirstOrDefaultAsync(t =>
            t.LoginProvider == Saglayici && t.Name == TokenAdi && t.Value == hash);
        if (kayit == null) return AuthenticateResult.Fail("Geçersiz MCP anahtarı.");

        var user = await _signIn.UserManager.FindByIdAsync(kayit.UserId);
        if (user == null) return AuthenticateResult.Fail("Kullanıcı bulunamadı.");

        // Same principal as a normal login: user id + role claims -> same authorization rules
        var principal = await _signIn.CreateUserPrincipalAsync(user);
        return AuthenticateResult.Success(new AuthenticationTicket(principal, Sema));
    }
}