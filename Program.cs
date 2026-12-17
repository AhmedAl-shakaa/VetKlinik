using VetKlinik.Services;     
using System.Globalization;
using Microsoft.AspNetCore.Localization;         
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;                          

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IHizmetServisi, HizmetServisi>();  
builder.Services.AddSingleton<IKlinikServisi, KlinikServisi>(); 
builder.Services.AddDbContext<VetKlinikContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("VetKlinik")));
builder.Services.AddScoped<IVeterinerServisi, VeterinerServisi>();  

var app = builder.Build();

// ← جديد ②: middleware يسجّل كل طلب (H02 §4.4)
app.Use(async (context, next) =>
{
    Console.WriteLine($"→ {context.Request.Method} {context.Request.Path}");
    await next();
    Console.WriteLine($"← {context.Response.StatusCode}");
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// تثبيت الثقافة tr-TR: يجب أن يعمل قبل الـ Model Binding (H06 §4.4)
var trKultur = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(trKultur),
    SupportedCultures = [trKultur],
    SupportedUICultures = [trKultur]
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
