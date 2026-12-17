using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Auth;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.Dtos;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers.Api;

[ApiController]
[Route("api/randevular")]
[Authorize(Policy = Politikalar.Api)]
public class RandevularApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly ErisimServisi _erisim;
    private readonly RandevuServisi _randevuServisi;

    public RandevularApiController(ApplicationDbContext db, ErisimServisi erisim, RandevuServisi randevuServisi)
    {
        _db = db;
        _erisim = erisim;
        _randevuServisi = randevuServisi;
    }

    [HttpGet]
    public async Task<ActionResult<List<RandevuDto>>> Listele(
        [FromQuery] RandevuDurumu? durum, [FromQuery] DateTime? baslangic, [FromQuery] DateTime? bitis)
    {
        if (baslangic.HasValue && bitis.HasValue && baslangic > bitis)
            return BadRequest(new HataDto { Mesaj = "baslangic, bitis tarihinden sonra olamaz." });

        var sorgu = (await _erisim.ErisilebilirRandevularAsync(User))
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .AsQueryable();

        if (durum.HasValue)
        {
            var d = durum.Value;
            sorgu = sorgu.Where(r => r.Durum == d);
        }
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

        var liste = await sorgu.OrderBy(r => r.BaslangicZamani).ToListAsync();
        return Ok(liste.Select(DtoDonusturucu.RandevuDtosu).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RandevuDto>> Getir(int id)
    {
        var randevu = await (await _erisim.ErisilebilirRandevularAsync(User))
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (randevu == null)
            return NotFound(new HataDto { Mesaj = $"{id} numaralı randevu bulunamadı." });

        return Ok(DtoDonusturucu.RandevuDtosu(randevu));
    }

    [HttpPost]
    public async Task<ActionResult<RandevuDto>> Olustur([FromBody] RandevuOlusturDto dto)
    {
        var kullaniciId = ErisimServisi.KullaniciId(User)!;

        var sonuc = await _randevuServisi.RandevuOlusturAsync(
            kullaniciId, dto.EvcilHayvanId, dto.HizmetId, dto.VeterinerId, dto.Baslangic!.Value);

        if (!sonuc.Basarili)
            return BadRequest(new HataDto { Mesaj = sonuc.Mesaj });

        var randevu = await _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .FirstAsync(r => r.Id == sonuc.Kayit!.Id);

        return CreatedAtAction(nameof(Getir), new { id = randevu.Id }, DtoDonusturucu.RandevuDtosu(randevu));
    }
}
