using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public static class SeedData
{
    public const string AdminEmail = "G231210061@sakarya.edu.tr";
    public const string AdminSifre = "sau";

    public static async Task BaslatAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        await db.Database.MigrateAsync();

        foreach (var rol in new[] { Roller.Admin, Roller.Veteriner, Roller.Uye })
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole(rol));
        }

        await KullaniciOlusturAsync(userManager, AdminEmail, AdminSifre, Roller.Admin);

        if (!await db.KlinikCalismaSaatleri.AnyAsync())
        {
            for (var gun = DayOfWeek.Monday; gun <= DayOfWeek.Friday; gun++)
            {
                db.KlinikCalismaSaatleri.Add(new KlinikCalismaSaati
                {
                    Gun = gun,
                    AcilisSaati = new TimeOnly(9, 0),
                    KapanisSaati = new TimeOnly(18, 0)
                });
            }
            db.KlinikCalismaSaatleri.Add(new KlinikCalismaSaati
            {
                Gun = DayOfWeek.Saturday,
                AcilisSaati = new TimeOnly(10, 0),
                KapanisSaati = new TimeOnly(14, 0)
            });
            await db.SaveChangesAsync();
        }

        if (!await db.UzmanlikAlanlari.AnyAsync())
        {
            db.UzmanlikAlanlari.AddRange(
                new UzmanlikAlani { Ad = "Küçük Hayvan" },
                new UzmanlikAlani { Ad = "Egzotik Hayvan" },
                new UzmanlikAlani { Ad = "Cerrahi" },
                new UzmanlikAlani { Ad = "Dermatoloji" });
            await db.SaveChangesAsync();
        }

        if (!await db.Hizmetler.AnyAsync())
        {
            db.Hizmetler.AddRange(
                new Hizmet { Ad = "Genel Muayene", SureDakika = 30, Ucret = 500, Aciklama = "Genel sağlık kontrolü" },
                new Hizmet { Ad = "Aşı", SureDakika = 15, Ucret = 350, Aciklama = "Aşı uygulaması" },
                new Hizmet { Ad = "Kısırlaştırma", SureDakika = 120, Ucret = 3000, Aciklama = "Operasyon ve kontrol" },
                new Hizmet { Ad = "Diş Temizliği", SureDakika = 60, Ucret = 1500, Aciklama = "Diş taşı temizliği" },
                new Hizmet { Ad = "Tıraş ve Bakım", SureDakika = 60, Ucret = 800, Aciklama = "Tüy kesimi, tırnak bakımı" });
            await db.SaveChangesAsync();
        }

        var vetHesap = await KullaniciOlusturAsync(userManager, "veteriner@klinik.com", "vet123", Roller.Veteriner);

        if (!await db.Veterinerler.AnyAsync(v => v.KullaniciId == vetHesap.Id))
        {
            var vet = new Veteriner
            {
                Ad = "Nisa",
                Soyad = "Yazoğlu",
                Telefon = "05550000001",
                KullaniciId = vetHesap.Id,
                UzmanlikAlanlari = await db.UzmanlikAlanlari
                    .Where(u => u.Ad == "Küçük Hayvan" || u.Ad == "Cerrahi").ToListAsync(),
                Hizmetler = await db.Hizmetler.ToListAsync()
            };
            for (var gun = DayOfWeek.Monday; gun <= DayOfWeek.Friday; gun++)
            {
                vet.Musaitlikler.Add(new Musaitlik { Gun = gun, BaslangicSaati = new TimeOnly(9, 0), BitisSaati = new TimeOnly(17, 0) });
            }
            vet.Musaitlikler.Add(new Musaitlik { Gun = DayOfWeek.Saturday, BaslangicSaati = new TimeOnly(10, 0), BitisSaati = new TimeOnly(14, 0) });

            db.Veterinerler.Add(vet);
            await db.SaveChangesAsync();
        }

        var uye = await KullaniciOlusturAsync(userManager, "uye@klinik.com", "uye123", Roller.Uye);

        if (!await db.EvcilHayvanlar.AnyAsync(h => h.SahipId == uye.Id))
        {
            var bugun = DateTime.Today;
            var pamuk = new EvcilHayvan
            {
                Ad = "Pamuk",
                Tur = "Kedi",
                Irk = "Tekir",
                DogumTarihi = bugun.AddYears(-2).AddMonths(-3),
                Kilo = 4.2,
                SahipId = uye.Id
            };
            pamuk.AsiKayitlari.Add(new AsiKaydi { AsiAdi = "Karma Aşı", YapildigiTarih = bugun.AddMonths(-11), SonrakiDozTarihi = bugun.AddDays(20) });
            pamuk.AsiKayitlari.Add(new AsiKaydi { AsiAdi = "Kuduz", YapildigiTarih = bugun.AddMonths(-5), SonrakiDozTarihi = bugun.AddMonths(7) });
            pamuk.AsiKayitlari.Add(new AsiKaydi { AsiAdi = "İç Parazit", YapildigiTarih = bugun.AddMonths(-4), SonrakiDozTarihi = bugun.AddDays(-10) });

            var karabas = new EvcilHayvan
            {
                Ad = "Karabaş",
                Tur = "Köpek",
                Irk = "Kangal",
                DogumTarihi = bugun.AddYears(-4),
                Kilo = 38.5,
                SahipId = uye.Id
            };
            karabas.AsiKayitlari.Add(new AsiKaydi { AsiAdi = "Kuduz", YapildigiTarih = bugun.AddMonths(-2), SonrakiDozTarihi = bugun.AddMonths(10) });

            db.EvcilHayvanlar.AddRange(pamuk, karabas);
            await db.SaveChangesAsync();
        }
    }

    private static async Task<IdentityUser> KullaniciOlusturAsync(
        UserManager<IdentityUser> userManager, string email, string sifre, string rol)
    {
        var kullanici = await userManager.FindByEmailAsync(email);
        if (kullanici == null)
        {
            kullanici = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var sonuc = await userManager.CreateAsync(kullanici, sifre);
            if (!sonuc.Succeeded)
            {
                throw new Exception($"{email} oluşturulamadı: " +
                    string.Join(", ", sonuc.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(kullanici, rol))
            await userManager.AddToRoleAsync(kullanici, rol);

        return kullanici;
    }
}
