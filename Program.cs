using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using VetKlinik.Mcp;

var builder = WebApplication.CreateBuilder(args);

// ───── 2) Services (before Build, H01 §6.2) ─────

// Keep Turkish characters readable in JSON ("Aşı" instead of "A\u015F\u0131")
builder.Services.AddControllersWithViews()
    .AddJsonOptions(o => o.JsonSerializerOptions.Encoder =
        System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All));

builder.Services.AddDbContext<VetKlinikContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("VetKlinik")));

// Identity: users + roles, stored in our VetKlinikContext.
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // The assignment requires the admin password "sau" (3 lowercase letters).
    // Identity's default policy (6+ chars, digit, uppercase, symbol) would REJECT it,
    // so the password policy is relaxed on purpose.
    options.Password.RequiredLength = 3;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredUniqueChars = 1;

    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = false;   // we do not send e-mails
})
.AddEntityFrameworkStores<VetKlinikContext>()
.AddDefaultTokenProviders();

// Where to send the user when login is needed (401) or access is denied (403)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/Giris";
    options.LogoutPath = "/Hesap/Cikis";
    options.AccessDeniedPath = "/Hesap/ErisimEngellendi";

        // API/MCP clients are not browsers: return 401/403 instead of redirecting to the login page
    options.Events.OnRedirectToLogin = ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api") || ctx.Request.Path.StartsWithSegments("/mcp"))
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        else
            ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api") || ctx.Request.Path.StartsWithSegments("/mcp"))
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        else
            ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
});

// Second authentication scheme (Bearer token) only for MCP clients; cookies stay default for the site
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, McpTokenHandler>(McpTokenHandler.Sema, null);

builder.Services.AddHttpContextAccessor();   // tools read the current user from HttpContext

// MCP server: HTTP transport, tools found by [McpServerToolType]
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

builder.Services.AddScoped<IHizmetServisi, HizmetServisi>();
builder.Services.AddScoped<IVeterinerServisi, VeterinerServisi>();
builder.Services.AddSingleton<IKlinikServisi, KlinikServisi>();
builder.Services.AddScoped<IEvcilHayvanServisi, EvcilHayvanServisi>();
builder.Services.AddScoped<IRandevuServisi, RandevuServisi>();
builder.Services.AddScoped<IRaporServisi, RaporServisi>();

// ───── 3) Build ─────
var app = builder.Build();

// Create roles and users once at startup (idempotent: skips existing ones)
using (var scope = app.Services.CreateScope())
{
    await VeriTohumu.CalistirAsync(scope.ServiceProvider);
}

// ───── 4) Pipeline (order matters, H02 §4.2) ─────

// Request logging middleware (H02 §4.4)
app.Use(async (context, next) =>
{
    Console.WriteLine($"→ {context.Request.Method} {context.Request.Path}");
    await next();
    Console.WriteLine($"← {context.Response.StatusCode}");
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Fixed tr-TR culture: must run before model binding (H06 §4.4)
var trKultur = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(trKultur),
    SupportedCultures = [trKultur],
    SupportedUICultures = [trKultur]
});

app.UseHttpsRedirection();

// Friendly error pages (404, 403...) inside the site layout instead of the browser's blank page
app.UseStatusCodePagesWithReExecute("/Home/Durum/{0}");

app.UseRouting();

app.UseAuthentication();   // WHO are you? (reads the login cookie)
app.UseAuthorization();    // ARE YOU ALLOWED? (checks [Authorize])

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// MCP endpoint: only requests with a valid personal MCP token
app.MapMcp("/mcp")
   .RequireAuthorization(new AuthorizeAttribute { AuthenticationSchemes = McpTokenHandler.Sema });

app.Run();