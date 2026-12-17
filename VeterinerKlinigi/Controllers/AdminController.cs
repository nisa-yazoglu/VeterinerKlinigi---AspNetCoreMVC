using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.ViewModels;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roller.Admin)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var model = new AdminPanelViewModel
        {
            BekleyenRandevular = await _db.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Hizmet)
                .Include(r => r.Veteriner)
                .Where(r => r.Durum == RandevuDurumu.Bekliyor)
                .OrderBy(r => r.BaslangicZamani)
                .ToListAsync()
        };

        return View(model);
    }
}
