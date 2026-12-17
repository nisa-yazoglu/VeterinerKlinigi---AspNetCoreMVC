using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Auth;
using VeterinerKlinigi.Models.Dtos;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers.Api;

[ApiController]
[Route("api/evcilhayvanlar")]
[Authorize(Policy = Politikalar.Api)]
public class EvcilHayvanlarApiController : ControllerBase
{
    private readonly ErisimServisi _erisim;
    private readonly AsiServisi _asiServisi;

    public EvcilHayvanlarApiController(ErisimServisi erisim, AsiServisi asiServisi)
    {
        _erisim = erisim;
        _asiServisi = asiServisi;
    }

    [HttpGet]
    public async Task<ActionResult<List<EvcilHayvanDto>>> Listele([FromQuery] string? tur)
    {
        var sorgu = await _erisim.ErisilebilirHayvanlarAsync(User);

        if (!string.IsNullOrWhiteSpace(tur))
        {
            var t = tur.Trim();
            sorgu = sorgu.Where(h => h.Tur == t);
        }

        var liste = await sorgu.OrderBy(h => h.Ad).ToListAsync();
        return Ok(liste.Select(DtoDonusturucu.HayvanDtosu).ToList());
    }

    [HttpGet("{id:int}/asi-takvimi")]
    public async Task<ActionResult<AsiTakvimiDto>> AsiTakvimi(int id)
    {
        if (!await _erisim.HayvanaErisebilirMiAsync(User, id))
            return NotFound(new HataDto { Mesaj = $"{id} numaralı evcil hayvan bulunamadı." });

        var takvim = await _asiServisi.AsiTakvimiGetirAsync(id);
        return Ok(takvim);
    }
}
