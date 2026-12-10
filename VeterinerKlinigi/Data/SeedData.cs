using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public static class SeedData
{
    public static async Task BaslatAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        // Uygulanmamış migration varsa uygula
        await db.Database.MigrateAsync();

        // 1) Roller
        foreach (var rol in new[] { Roller.Admin, Roller.Veteriner, Roller.Uye })
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }

        // 2) Admin hesabı
        await KullaniciOlusturAsync(userManager, "G231210061@sakarya.edu.tr", "sau", Roller.Admin);

        // 3) Uzmanlık alanları
        if (!await db.UzmanlikAlanlari.AnyAsync())
        {
            db.UzmanlikAlanlari.AddRange(
                new UzmanlikAlani { Ad = "Küçük Hayvan" },
                new UzmanlikAlani { Ad = "Egzotik Hayvan" },
                new UzmanlikAlani { Ad = "Cerrahi" },
                new UzmanlikAlani { Ad = "Dermatoloji" });
            await db.SaveChangesAsync();
        }

        // 4) Hizmetler
        if (!await db.Hizmetler.AnyAsync())
        {
            db.Hizmetler.AddRange(
                new Hizmet { Ad = "Genel Muayene", SureDakika = 30, Ucret = 500 },
                new Hizmet { Ad = "Aşı", SureDakika = 15, Ucret = 350 },
                new Hizmet { Ad = "Kısırlaştırma", SureDakika = 120, Ucret = 3000 },
                new Hizmet { Ad = "Diş Temizliği", SureDakika = 60, Ucret = 1500 },
                new Hizmet { Ad = "Tıraş ve Bakım", SureDakika = 60, Ucret = 800 });
            await db.SaveChangesAsync();
        }

        // 5) Test için örnek bir veteriner ve onun giriş hesabı
        var vetHesap = await KullaniciOlusturAsync(userManager, "veteriner@klinik.com", "vet123", Roller.Veteriner);

        if (!await db.Veterinerler.AnyAsync())
        {
            var vet = new Veteriner
            {
                Ad = "Ayşe",
                Soyad = "Demir",
                Telefon = "05550000000",
                KullaniciId = vetHesap.Id,
                UzmanlikAlanlari = await db.UzmanlikAlanlari
                    .Where(u => u.Ad == "Küçük Hayvan" || u.Ad == "Cerrahi").ToListAsync(),
                Hizmetler = await db.Hizmetler.ToListAsync()
            };

            // Pazartesi–Cuma 09:00–17:00
            for (var gun = DayOfWeek.Monday; gun <= DayOfWeek.Friday; gun++)
            {
                vet.Musaitlikler.Add(new Musaitlik
                {
                    Gun = gun,
                    BaslangicSaati = new TimeOnly(9, 0),
                    BitisSaati = new TimeOnly(17, 0)
                });
            }

            db.Veterinerler.Add(vet);
            await db.SaveChangesAsync();
        }
    }

    // Kullanıcı yoksa oluşturur, rolü yoksa ekler
    private static async Task<IdentityUser> KullaniciOlusturAsync(
        UserManager<IdentityUser> userManager, string email, string sifre, string rol)
    {
        var kullanici = await userManager.FindByEmailAsync(email);
        if (kullanici == null)
        {
            kullanici = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var sonuc = await userManager.CreateAsync(kullanici, sifre);
            if (!sonuc.Succeeded)
                throw new Exception($"{email} oluşturulamadı: " +
                    string.Join(", ", sonuc.Errors.Select(e => e.Description)));
        }

        if (!await userManager.IsInRoleAsync(kullanici, rol))
            await userManager.AddToRoleAsync(kullanici, rol);

        return kullanici;
    }
}