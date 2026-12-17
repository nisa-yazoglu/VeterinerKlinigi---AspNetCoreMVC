using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roller.Admin)]
public class HizmetlerController : Controller
{
    private readonly ApplicationDbContext _db;

    public HizmetlerController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var hizmetler = await _db.Hizmetler
            .Include(h => h.Veterinerler)
            .OrderBy(h => h.Ad)
            .ToListAsync();
        return View(hizmetler);
    }

    public IActionResult Create()
    {
        return View(new Hizmet { SureDakika = 30 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Ad,Aciklama,SureDakika,Ucret")] Hizmet hizmet)
    {
        if (await _db.Hizmetler.AnyAsync(h => h.Ad == hizmet.Ad))
            ModelState.AddModelError(nameof(Hizmet.Ad), "Bu isimde bir hizmet zaten var.");

        if (!ModelState.IsValid) return View(hizmet);

        _db.Hizmetler.Add(hizmet);
        await _db.SaveChangesAsync();
        TempData["Basari"] = $"'{hizmet.Ad}' hizmeti eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var hizmet = await _db.Hizmetler.FindAsync(id);
        if (hizmet == null) return NotFound();
        return View(hizmet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,Aciklama,SureDakika,Ucret")] Hizmet form)
    {
        if (id != form.Id) return NotFound();

        var hizmet = await _db.Hizmetler.FindAsync(id);
        if (hizmet == null) return NotFound();

        if (await _db.Hizmetler.AnyAsync(h => h.Ad == form.Ad && h.Id != id))
            ModelState.AddModelError(nameof(Hizmet.Ad), "Bu isimde bir hizmet zaten var.");

        if (!ModelState.IsValid) return View(form);

        hizmet.Ad = form.Ad;
        hizmet.Aciklama = form.Aciklama;
        hizmet.SureDakika = form.SureDakika;
        hizmet.Ucret = form.Ucret;
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"'{hizmet.Ad}' güncellendi. (Mevcut randevuların süre ve ücreti değişmez.)";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var hizmet = await _db.Hizmetler.FindAsync(id);
        if (hizmet == null) return NotFound();

        ViewBag.RandevuSayisi = await _db.Randevular.CountAsync(r => r.HizmetId == id);
        return View(hizmet);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hizmet = await _db.Hizmetler.FindAsync(id);
        if (hizmet == null) return NotFound();

        if (await _db.Randevular.AnyAsync(r => r.HizmetId == id))
        {
            TempData["Hata"] = "Bu hizmete ait randevular olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _db.Hizmetler.Remove(hizmet);
        await _db.SaveChangesAsync();
        TempData["Basari"] = $"'{hizmet.Ad}' silindi.";
        return RedirectToAction(nameof(Index));
    }
}
