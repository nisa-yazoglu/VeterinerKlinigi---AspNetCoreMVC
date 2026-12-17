using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.Dtos;

namespace VeterinerKlinigi.Services;

public class RaporServisi
{
    private readonly ApplicationDbContext _db;

    public RaporServisi(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<HizmetRaporDto>> HizmetRaporuAsync(DateTime? baslangic, DateTime? bitis)
    {
        var sorgu = _db.Randevular.AsQueryable();

        if (baslangic.HasValue)
        {
            var bas = baslangic.Value.Date;
            sorgu = sorgu.Where(r => r.BaslangicZamani >= bas);
        }
        if (bitis.HasValue)
        {
            var son = bitis.Value.Date.AddDays(1);
            sorgu = sorgu.Where(r => r.BaslangicZamani < son);
        }

        var satirlar = await sorgu
            .Select(r => new { r.HizmetId, HizmetAdi = r.Hizmet!.Ad, r.Durum, r.Ucret })
            .ToListAsync();

        return satirlar
            .GroupBy(r => new { r.HizmetId, r.HizmetAdi })
            .Select(g => new HizmetRaporDto
            {
                HizmetId = g.Key.HizmetId,
                HizmetAdi = g.Key.HizmetAdi,
                ToplamRandevu = g.Count(),
                TamamlananRandevu = g.Count(r => r.Durum == RandevuDurumu.Tamamlandi),
                IptalVeyaRed = g.Count(r => r.Durum == RandevuDurumu.IptalEdildi || r.Durum == RandevuDurumu.Reddedildi),
                Ciro = g.Where(r => r.Durum == RandevuDurumu.Tamamlandi).Sum(r => r.Ucret)
            })
            .OrderByDescending(x => x.Ciro)
            .ThenByDescending(x => x.ToplamRandevu)
            .ToList();
    }
}
