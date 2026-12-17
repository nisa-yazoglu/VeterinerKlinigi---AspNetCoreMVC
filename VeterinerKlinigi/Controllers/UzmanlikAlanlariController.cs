using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roller.Admin)]
public class UzmanlikAlanlariController : Controller
{
    private readonly ApplicationDbContext _db;

    public UzmanlikAlanlariController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var liste = await _db.UzmanlikAlanlari
            .Include(u => u.Veterinerler)
            .OrderBy(u => u.Ad)
            .ToListAsync();
        return View(liste);
    }

    public IActionResult Create()
    {
        return View(new UzmanlikAlani());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Ad")] UzmanlikAlani alan)
    {
        if (await _db.UzmanlikAlanlari.AnyAsync(u => u.Ad == alan.Ad))
            ModelState.AddModelError(nameof(UzmanlikAlani.Ad), "Bu uzmanlık alanı zaten var.");

        if (!ModelState.IsValid) return View(alan);

        _db.UzmanlikAlanlari.Add(alan);
        await _db.SaveChangesAsync();
        TempData["Basari"] = $"'{alan.Ad}' eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var alan = await _db.UzmanlikAlanlari.FindAsync(id);
        if (alan == null) return NotFound();
        return View(alan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad")] UzmanlikAlani form)
    {
        if (id != form.Id) return NotFound();

        var alan = await _db.UzmanlikAlanlari.FindAsync(id);
        if (alan == null) return NotFound();

        if (await _db.UzmanlikAlanlari.AnyAsync(u => u.Ad == form.Ad && u.Id != id))
            ModelState.AddModelError(nameof(UzmanlikAlani.Ad), "Bu uzmanlık alanı zaten var.");

        if (!ModelState.IsValid) return View(form);

        alan.Ad = form.Ad;
        await _db.SaveChangesAsync();
        TempData["Basari"] = "Uzmanlık alanı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var alan = await _db.UzmanlikAlanlari
            .Include(u => u.Veterinerler)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (alan == null) return NotFound();
        return View(alan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var alan = await _db.UzmanlikAlanlari.FindAsync(id);
        if (alan == null) return NotFound();

        _db.UzmanlikAlanlari.Remove(alan);
        await _db.SaveChangesAsync();
        TempData["Basari"] = $"'{alan.Ad}' silindi.";
        return RedirectToAction(nameof(Index));
    }
}
