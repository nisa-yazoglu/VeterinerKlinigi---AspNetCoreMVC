using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.ViewModels;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var saatler = await _db.KlinikCalismaSaatleri.ToListAsync();

        var model = new AnaSayfaViewModel
        {
            Hizmetler = await _db.Hizmetler.OrderBy(h => h.Ad).ToListAsync(),
            Veterinerler = await _db.Veterinerler
                .Include(v => v.UzmanlikAlanlari)
                .OrderBy(v => v.Ad)
                .ToListAsync(),
            CalismaSaatleri = saatler.OrderBy(k => GorunumYardimcisi.GunSirasi(k.Gun)).ToList()
        };
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
