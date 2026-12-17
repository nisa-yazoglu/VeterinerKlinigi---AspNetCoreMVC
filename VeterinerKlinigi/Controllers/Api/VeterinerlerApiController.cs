using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models.Dtos;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers.Api;

[ApiController]
[Route("api/veterinerler")]
public class VeterinerlerApiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly RandevuServisi _randevuServisi;

    public VeterinerlerApiController(ApplicationDbContext db, RandevuServisi randevuServisi)
    {
        _db = db;
        _randevuServisi = randevuServisi;
    }

    [HttpGet]
    public async Task<ActionResult<List<VeterinerDto>>> Listele([FromQuery] string? uzmanlik, [FromQuery] int? hizmetId)
    {
        var sorgu = _db.Veterinerler
            .Include(v => v.UzmanlikAlanlari)
            .Include(v => v.Hizmetler)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(uzmanlik))
        {
            var aranan = uzmanlik.Trim();
            sorgu = sorgu.Where(v => v.UzmanlikAlanlari.Any(u => u.Ad.Contains(aranan)));
        }
        if (hizmetId.HasValue)
        {
            var hid = hizmetId.Value;
            sorgu = sorgu.Where(v => v.Hizmetler.Any(h => h.Id == hid));
        }

        var liste = await sorgu.OrderBy(v => v.Ad).ThenBy(v => v.Soyad).ToListAsync();
        return Ok(liste.Select(DtoDonusturucu.VeterinerDtosu).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VeterinerDto>> Getir(int id)
    {
        var vet = await _db.Veterinerler
            .Include(v => v.UzmanlikAlanlari)
            .Include(v => v.Hizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vet == null)
            return NotFound(new HataDto { Mesaj = $"{id} numaralı veteriner bulunamadı." });

        return Ok(DtoDonusturucu.VeterinerDtosu(vet));
    }

    [HttpGet("uygun")]
    public async Task<ActionResult<List<UygunHekimDto>>> Uygun([FromQuery] DateOnly? tarih, [FromQuery] int? hizmetId)
    {
        if (tarih == null || hizmetId == null)
            return BadRequest(new HataDto { Mesaj = "tarih (yyyy-MM-dd) ve hizmetId parametreleri zorunludur." });

        if (tarih.Value < DateOnly.FromDateTime(DateTime.Today))
            return BadRequest(new HataDto { Mesaj = "Geçmiş bir tarih seçilemez." });

        var hid = hizmetId.Value;
        if (!await _db.Hizmetler.AnyAsync(h => h.Id == hid))
            return NotFound(new HataDto { Mesaj = $"{hid} numaralı hizmet bulunamadı." });

        return Ok(await _randevuServisi.UygunSaatleriGetirAsync(hid, tarih.Value));
    }
}
