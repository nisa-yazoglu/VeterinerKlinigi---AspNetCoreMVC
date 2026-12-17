using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Auth;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models.Dtos;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers.Api;

[ApiController]
[Route("api/raporlar")]
[Authorize(Policy = Politikalar.Api, Roles = Roller.Admin)]
public class RaporlarApiController : ControllerBase
{
    private readonly RaporServisi _raporServisi;

    public RaporlarApiController(RaporServisi raporServisi)
    {
        _raporServisi = raporServisi;
    }

    [HttpGet("hizmetler")]
    public async Task<ActionResult<List<HizmetRaporDto>>> Hizmetler([FromQuery] DateTime? baslangic, [FromQuery] DateTime? bitis)
    {
        if (baslangic.HasValue && bitis.HasValue && baslangic > bitis)
            return BadRequest(new HataDto { Mesaj = "baslangic, bitis tarihinden sonra olamaz." });

        return Ok(await _raporServisi.HizmetRaporuAsync(baslangic, bitis));
    }
}
