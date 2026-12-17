using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roller.Admin)]
public class MusaitliklerController : Controller
{
    private readonly ApplicationDbContext _db;

    public MusaitliklerController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Create(int veterinerId)
    {
        var vet = await _db.Veterinerler.FindAsync(veterinerId);
        if (vet == null) return NotFound();

        ViewBag.VeterinerAdi = vet.AdSoyad;
        return View(new Musaitlik
        {
            VeterinerId = veterinerId,
            Gun = DayOfWeek.Monday,
            BaslangicSaati = new TimeOnly(9, 0),
            BitisSaati = new TimeOnly(17, 0)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("VeterinerId,Gun,BaslangicSaati,BitisSaati")] Musaitlik musaitlik)
    {
        var vet = await _db.Veterinerler.FindAsync(musaitlik.VeterinerId);
        if (vet == null) return NotFound();

        await CakismaKontrolEtAsync(musaitlik);

        if (!ModelState.IsValid)
        {
            ViewBag.VeterinerAdi = vet.AdSoyad;
            return View(musaitlik);
        }

        _db.Musaitlikler.Add(musaitlik);
        await _db.SaveChangesAsync();
        TempData["Basari"] = "Çalışma saati eklendi.";
        return RedirectToAction("Details", "Veterinerler", new { id = musaitlik.VeterinerId });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var musaitlik = await _db.Musaitlikler.Include(m => m.Veteriner).FirstOrDefaultAsync(m => m.Id == id);
        if (musaitlik == null) return NotFound();

        ViewBag.VeterinerAdi = musaitlik.Veteriner!.AdSoyad;
        return View(musaitlik);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Gun,BaslangicSaati,BitisSaati")] Musaitlik form)
    {
        if (id != form.Id) return NotFound();

        var musaitlik = await _db.Musaitlikler.Include(m => m.Veteriner).FirstOrDefaultAsync(m => m.Id == id);
        if (musaitlik == null) return NotFound();

        form.VeterinerId = musaitlik.VeterinerId;
        await CakismaKontrolEtAsync(form);

        if (!ModelState.IsValid)
        {
            ViewBag.VeterinerAdi = musaitlik.Veteriner!.AdSoyad;
            return View(form);
        }

        musaitlik.Gun = form.Gun;
        musaitlik.BaslangicSaati = form.BaslangicSaati;
        musaitlik.BitisSaati = form.BitisSaati;
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Çalışma saati güncellendi.";
        return RedirectToAction("Details", "Veterinerler", new { id = musaitlik.VeterinerId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var musaitlik = await _db.Musaitlikler.FindAsync(id);
        if (musaitlik == null) return NotFound();

        _db.Musaitlikler.Remove(musaitlik);
        await _db.SaveChangesAsync();
        TempData["Basari"] = "Çalışma saati silindi.";
        return RedirectToAction("Details", "Veterinerler", new { id = musaitlik.VeterinerId });
    }

    private async Task CakismaKontrolEtAsync(Musaitlik m)
    {
        var ayniGun = await _db.Musaitlikler
            .Where(x => x.VeterinerId == m.VeterinerId && x.Gun == m.Gun && x.Id != m.Id)
            .ToListAsync();

        if (ayniGun.Any(x => x.BaslangicSaati < m.BitisSaati && m.BaslangicSaati < x.BitisSaati))
            ModelState.AddModelError(string.Empty, "Bu gün için girilen saatler hekimin mevcut bir çalışma aralığıyla çakışıyor.");
    }
}
