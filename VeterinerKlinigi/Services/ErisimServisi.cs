using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public class ErisimServisi
{
    private readonly ApplicationDbContext _db;

    public ErisimServisi(ApplicationDbContext db)
    {
        _db = db;
    }

    public static string? KullaniciId(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier);

    public async Task<int?> VeterinerIdAsync(ClaimsPrincipal user)
    {
        var kullaniciId = KullaniciId(user);
        if (kullaniciId == null || !user.IsInRole(Roller.Veteriner)) return null;

        return await _db.Veterinerler
            .Where(v => v.KullaniciId == kullaniciId)
            .Select(v => (int?)v.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<IQueryable<EvcilHayvan>> ErisilebilirHayvanlarAsync(ClaimsPrincipal user)
    {
        if (user.IsInRole(Roller.Admin)) return _db.EvcilHayvanlar;

        var kullaniciId = KullaniciId(user);
        var vetId = await VeterinerIdAsync(user);

        return _db.EvcilHayvanlar.Where(h =>
            h.SahipId == kullaniciId ||
            (vetId != null && h.Randevular.Any(r => r.VeterinerId == vetId)));
    }

    public async Task<IQueryable<Randevu>> ErisilebilirRandevularAsync(ClaimsPrincipal user)
    {
        if (user.IsInRole(Roller.Admin)) return _db.Randevular;

        var kullaniciId = KullaniciId(user);
        var vetId = await VeterinerIdAsync(user);

        return _db.Randevular.Where(r =>
            r.EvcilHayvan!.SahipId == kullaniciId ||
            (vetId != null && r.VeterinerId == vetId));
    }

    public async Task<bool> HayvanaErisebilirMiAsync(ClaimsPrincipal user, int hayvanId)
    {
        var sorgu = await ErisilebilirHayvanlarAsync(user);
        return await sorgu.AnyAsync(h => h.Id == hayvanId);
    }

    public async Task<bool> HayvaniYonetebilirMiAsync(ClaimsPrincipal user, int hayvanId)
    {
        if (user.IsInRole(Roller.Admin))
            return await _db.EvcilHayvanlar.AnyAsync(h => h.Id == hayvanId);

        var kullaniciId = KullaniciId(user);
        return await _db.EvcilHayvanlar.AnyAsync(h => h.Id == hayvanId && h.SahipId == kullaniciId);
    }

    public async Task<bool> RandevuyuYonetebilirMiAsync(ClaimsPrincipal user, Randevu randevu)
    {
        if (user.IsInRole(Roller.Admin)) return true;

        var vetId = await VeterinerIdAsync(user);
        return vetId != null && randevu.VeterinerId == vetId;
    }

    public async Task<(EvcilHayvan? Hayvan, string? Hata)> SahibinHayvaniniBulAsync(ClaimsPrincipal? user, string hayvanAdi)
    {
        var kullaniciId = user == null ? null : KullaniciId(user);
        if (kullaniciId == null) return (null, "Bu işlem için kimlik doğrulaması gerekiyor.");

        var hayvanlar = await _db.EvcilHayvanlar
            .Where(h => h.SahipId == kullaniciId)
            .OrderBy(h => h.Ad)
            .ToListAsync();

        if (hayvanlar.Count == 0) return (null, "Kayıtlı evcil hayvanınız bulunmuyor.");

        var aranan = (hayvanAdi ?? string.Empty).Trim();
        var bulunanlar = hayvanlar
            .Where(h => string.Equals(h.Ad.Trim(), aranan, StringComparison.CurrentCultureIgnoreCase))
            .ToList();

        if (bulunanlar.Count == 0)
        {
            var adlar = string.Join(", ", hayvanlar.Select(h => h.Ad));
            return (null, $"'{aranan}' adında bir evcil hayvanınız yok. Kayıtlı hayvanlarınız: {adlar}.");
        }

        if (bulunanlar.Count > 1)
            return (null, $"'{aranan}' adında birden fazla hayvanınız var. Lütfen işlemi web sitesinden yapın.");

        return (bulunanlar[0], null);
    }
}
