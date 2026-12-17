using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Models.ViewModels;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize]
public class McpErisimController : Controller
{
    private readonly McpAnahtarServisi _anahtarServisi;

    public McpErisimController(McpAnahtarServisi anahtarServisi)
    {
        _anahtarServisi = anahtarServisi;
    }

    public async Task<IActionResult> Index()
    {
        var kullaniciId = ErisimServisi.KullaniciId(User)!;
        var mevcut = await _anahtarServisi.MevcutAnahtarAsync(kullaniciId);

        var model = new McpErisimViewModel
        {
            MevcutOnek = mevcut?.Onek,
            OlusturulmaZamani = mevcut?.OlusturulmaZamani,
            YeniAnahtar = TempData["YeniAnahtar"] as string,
            SunucuAdresi = $"{Request.Scheme}://{Request.Host}/mcp"
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur()
    {
        var anahtar = await _anahtarServisi.YeniAnahtarOlusturAsync(ErisimServisi.KullaniciId(User)!);

        TempData["YeniAnahtar"] = anahtar;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil()
    {
        await _anahtarServisi.SilAsync(ErisimServisi.KullaniciId(User)!);
        TempData["Basari"] = "MCP anahtarı silindi. Bu anahtarı kullanan asistanlar artık bağlanamaz.";
        return RedirectToAction(nameof(Index));
    }
}
