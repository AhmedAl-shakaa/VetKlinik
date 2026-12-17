using Microsoft.AspNetCore.Identity;

namespace VetKlinik.Data;

// Creates roles and users at application start (only if they do not exist yet).
// Users are not seeded with HasData because Identity stores a salted password hash:
// the hash would be different every time and every migration would change.
public static class VeriTohumu
{
    public static async Task CalistirAsync(IServiceProvider servisler)
    {
        var roleManager = servisler.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = servisler.GetRequiredService<UserManager<IdentityUser>>();
        var db = servisler.GetRequiredService<VetKlinikContext>();

        // 1) Roles (at least three, required by the assignment)
        foreach (var rol in new[] { Roller.Admin, Roller.Veteriner, Roller.Uye })
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }

        // 2) Admin account (exact e-mail and password required by the assignment)
        await KullaniciOlusturAsync(userManager, null, "b221200566@sakarya.edu.tr", "sau", Roller.Admin);

        // 3) Pet owners with FIXED IDs, so the seeded pets (SahipId) belong to them
        await KullaniciOlusturAsync(userManager, SeedIds.Sahip1, "mert@ornek.com",  "uye123", Roller.Uye);
        await KullaniciOlusturAsync(userManager, SeedIds.Sahip2, "selin@ornek.com", "uye123", Roller.Uye);
        await KullaniciOlusturAsync(userManager, SeedIds.Sahip3, "deniz@ornek.com", "uye123", Roller.Uye);

        // 4) One login account per vet, then link it: Veteriner.KullaniciId = user id
        var vetHesaplari = new (int VeterinerId, string Email)[]
        {
            (1, "ayse.yilmaz@vetklinik.com"),
            (2, "mehmet.demir@vetklinik.com"),
            (3, "zeynep.kaya@vetklinik.com"),
            (4, "can.ozturk@vetklinik.com"),
            (5, "elif.sahin@vetklinik.com")
        };

        foreach (var (veterinerId, email) in vetHesaplari)
        {
            var kullanici = await KullaniciOlusturAsync(userManager, null, email, "vet123", Roller.Veteriner);

            var veteriner = await db.Veterinerler.FindAsync(veterinerId);
            if (veteriner is not null && veteriner.KullaniciId != kullanici.Id)
                veteriner.KullaniciId = kullanici.Id;     // change tracking -> UPDATE
        }

        await db.SaveChangesAsync();
    }

    // Creates the user if missing and makes sure it has the role.
    // If Identity rejects the password, we THROW: a silent failure here would mean
    // "the admin account was never created" and we would only notice at the presentation.
    private static async Task<IdentityUser> KullaniciOlusturAsync(
        UserManager<IdentityUser> userManager, string? id, string email, string parola, string rol)
    {
        var kullanici = await userManager.FindByEmailAsync(email);

        if (kullanici is null)
        {
            kullanici = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            if (id is not null)
                kullanici.Id = id;

            var sonuc = await userManager.CreateAsync(kullanici, parola);   // hashes the password
            if (!sonuc.Succeeded)
                throw new InvalidOperationException(
                    $"{email} oluşturulamadı: " + string.Join(", ", sonuc.Errors.Select(e => e.Description)));
        }

        if (!await userManager.IsInRoleAsync(kullanici, rol))
            await userManager.AddToRoleAsync(kullanici, rol);

        return kullanici;
    }
}