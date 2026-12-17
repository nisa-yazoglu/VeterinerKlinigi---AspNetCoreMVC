using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize]
public class AsiKayitlariController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ErisimServisi _erisim;

    public AsiKayitlariController(ApplicationDbContext db, ErisimServisi erisim)
    {
        _db = db;
        _erisim = erisim;
    }

    public async Task<IActionResult> Create(int evcilHayvanId)
    {
        if (!await _erisim.HayvanaErisebilirMiAsync(User, evcilHayvanId)) return NotFound();

        ViewBag.HayvanAdi = (await _db.EvcilHayvanlar.FindAsync(evcilHayvanId))!.Ad;
        return View(new AsiKaydi { EvcilHayvanId = evcilHayvanId, YapildigiTarih = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EvcilHayvanId,AsiAdi,YapildigiTarih,SonrakiDozTarihi")] AsiKaydi kayit)
    {
        if (!await _erisim.HayvanaErisebilirMiAsync(User, kayit.EvcilHayvanId)) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.HayvanAdi = (await _db.EvcilHayvanlar.FindAsync(kayit.EvcilHayvanId))!.Ad;
            return View(kayit);
        }

        _db.AsiKayitlari.Add(kayit);
        await _db.SaveChangesAsync();
        TempData["Basari"] = $"'{kayit.AsiAdi}' aşı kaydı eklendi.";
        return RedirectToAction("Details", "EvcilHayvanlar", new { id = kayit.EvcilHayvanId });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var kayit = await _db.AsiKayitlari.Include(a => a.EvcilHayvan).FirstOrDefaultAsync(a => a.Id == id);
        if (kayit == null || !await _erisim.HayvanaErisebilirMiAsync(User, kayit.EvcilHayvanId)) return NotFound();

        ViewBag.HayvanAdi = kayit.EvcilHayvan!.Ad;
        return View(kayit);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,AsiAdi,YapildigiTarih,SonrakiDozTarihi")] AsiKaydi form)
    {
        if (id != form.Id) return NotFound();

        var kayit = await _db.AsiKayitlari.Include(a => a.EvcilHayvan).FirstOrDefaultAsync(a => a.Id == id);
        if (kayit == null || !await _erisim.HayvanaErisebilirMiAsync(User, kayit.EvcilHayvanId)) return NotFound();

        if (!ModelState.IsValid)
        {
            form.EvcilHayvanId = kayit.EvcilHayvanId;
            ViewBag.HayvanAdi = kayit.EvcilHayvan!.Ad;
            return View(form);
        }

        kayit.AsiAdi = form.AsiAdi;
        kayit.YapildigiTarih = form.YapildigiTarih;
        kayit.SonrakiDozTarihi = form.SonrakiDozTarihi;
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Aşı kaydı güncellendi.";
        return RedirectToAction("Details", "EvcilHayvanlar", new { id = kayit.EvcilHayvanId });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var kayit = await _db.AsiKayitlari.Include(a => a.EvcilHayvan).FirstOrDefaultAsync(a => a.Id == id);
        if (kayit == null || !await _erisim.HayvanaErisebilirMiAsync(User, kayit.EvcilHayvanId)) return NotFound();
        return View(kayit);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var kayit = await _db.AsiKayitlari.FindAsync(id);
        if (kayit == null || !await _erisim.HayvanaErisebilirMiAsync(User, kayit.EvcilHayvanId)) return NotFound();

        _db.AsiKayitlari.Remove(kayit);
        await _db.SaveChangesAsync();
        TempData["Basari"] = "Aşı kaydı silindi.";
        return RedirectToAction("Details", "EvcilHayvanlar", new { id = kayit.EvcilHayvanId });
    }
}
