using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models.Dtos;

namespace VeterinerKlinigi.Services;

public class AsiServisi
{
    private readonly ApplicationDbContext _db;

    public AsiServisi(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<AsiTakvimiDto?> AsiTakvimiGetirAsync(int evcilHayvanId)
    {
        var hayvan = await _db.EvcilHayvanlar
            .Include(h => h.AsiKayitlari)
            .FirstOrDefaultAsync(h => h.Id == evcilHayvanId);
        if (hayvan == null) return null;

        var bugun = DateTime.Today;

        var kayitlar = hayvan.AsiKayitlari
            .OrderByDescending(a => a.YapildigiTarih)
            .ToList();

        var sonDozlar = kayitlar
            .GroupBy(a => a.AsiAdi.Trim().ToLower())
            .Select(g => g.First())
            .ToList();

        return new AsiTakvimiDto
        {
            EvcilHayvanId = hayvan.Id,
            HayvanAdi = hayvan.Ad,
            Gecmis = kayitlar.Select(DtoDonusturucu.AsiDtosu).ToList(),
            Yaklasan = sonDozlar
                .Where(a => a.SonrakiDozTarihi.HasValue && a.SonrakiDozTarihi.Value.Date >= bugun)
                .OrderBy(a => a.SonrakiDozTarihi)
                .Select(DtoDonusturucu.AsiDtosu)
                .ToList(),
            Geciken = sonDozlar
                .Where(a => a.SonrakiDozTarihi.HasValue && a.SonrakiDozTarihi.Value.Date < bugun)
                .OrderBy(a => a.SonrakiDozTarihi)
                .Select(DtoDonusturucu.AsiDtosu)
                .ToList()
        };
    }
}
