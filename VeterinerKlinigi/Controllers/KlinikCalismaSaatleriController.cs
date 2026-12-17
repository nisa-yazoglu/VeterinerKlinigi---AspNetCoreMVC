using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roller.Admin)]
public class KlinikCalismaSaatleriController : Controller
{
    private readonly ApplicationDbContext _db;

    public KlinikCalismaSaatleriController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var liste = await _db.KlinikCalismaSaatleri.ToListAsync();
        return View(liste.OrderBy(k => GorunumYardimcisi.GunSirasi(k.Gun)).ToList());
    }

    public IActionResult Create()
    {
        return View(new KlinikCalismaSaati
        {
            Gun = DayOfWeek.Monday,
            AcilisSaati = new TimeOnly(9, 0),
            KapanisSaati = new TimeOnly(18, 0)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Gun,AcilisSaati,KapanisSaati")] KlinikCalismaSaati saat)
    {
        if (await _db.KlinikCalismaSaatleri.AnyAsync(k => k.Gun == saat.Gun))
            ModelState.AddModelError(nameof(KlinikCalismaSaati.Gun), "Bu gün için zaten bir kayıt var; onu düzenleyin.");

        if (!ModelState.IsValid) return View(saat);

        _db.KlinikCalismaSaatleri.Add(saat);
        await _db.SaveChangesAsync();
        TempData["Basari"] = $"{GorunumYardimcisi.GunAdi(saat.Gun)} çalışma saati eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var saat = await _db.KlinikCalismaSaatleri.FindAsync(id);
        if (saat == null) return NotFound();
        return View(saat);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Gun,AcilisSaati,KapanisSaati")] KlinikCalismaSaati form)
    {
        if (id != form.Id) return NotFound();

        var saat = await _db.KlinikCalismaSaatleri.FindAsync(id);
        if (saat == null) return NotFound();

        if (await _db.KlinikCalismaSaatleri.AnyAsync(k => k.Gun == form.Gun && k.Id != id))
            ModelState.AddModelError(nameof(KlinikCalismaSaati.Gun), "Bu gün için zaten bir kayıt var.");

        if (!ModelState.IsValid) return View(form);

        saat.Gun = form.Gun;
        saat.AcilisSaati = form.AcilisSaati;
        saat.KapanisSaati = form.KapanisSaati;
        await _db.SaveChangesAsync();
        TempData["Basari"] = "Çalışma saati güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var saat = await _db.KlinikCalismaSaatleri.FindAsync(id);
        if (saat == null) return NotFound();
        return View(saat);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var saat = await _db.KlinikCalismaSaatleri.FindAsync(id);
        if (saat == null) return NotFound();

        _db.KlinikCalismaSaatleri.Remove(saat);
        await _db.SaveChangesAsync();
        TempData["Basari"] = $"{GorunumYardimcisi.GunAdi(saat.Gun)} kaydı silindi; klinik o gün kapalı sayılacak.";
        return RedirectToAction(nameof(Index));
    }
}
