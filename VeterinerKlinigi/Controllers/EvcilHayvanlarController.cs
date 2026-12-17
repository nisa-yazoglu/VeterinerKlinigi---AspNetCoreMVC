using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.Dtos;
using VeterinerKlinigi.Models.ViewModels;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize]
public class EvcilHayvanlarController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ErisimServisi _erisim;
    private readonly AsiServisi _asiServisi;

    public EvcilHayvanlarController(ApplicationDbContext db, ErisimServisi erisim, AsiServisi asiServisi)
    {
        _db = db;
        _erisim = erisim;
        _asiServisi = asiServisi;
    }

    public async Task<IActionResult> Index()
    {
        var liste = await (await _erisim.ErisilebilirHayvanlarAsync(User))
            .Include(h => h.Sahip)
            .OrderBy(h => h.Ad)
            .ToListAsync();
        return View(liste);
    }

    public async Task<IActionResult> Details(int id)
    {
        if (!await _erisim.HayvanaErisebilirMiAsync(User, id)) return NotFound();

        var hayvan = await _db.EvcilHayvanlar
            .Include(h => h.Sahip)
            .FirstAsync(h => h.Id == id);

        var randevular = await _db.Randevular
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .Where(r => r.EvcilHayvanId == id)
            .OrderByDescending(r => r.BaslangicZamani)
            .ToListAsync();

        var model = new EvcilHayvanDetayViewModel
        {
            Hayvan = hayvan,
            AsiTakvimi = await _asiServisi.AsiTakvimiGetirAsync(id) ?? new AsiTakvimiDto(),
            Randevular = randevular,
            YonetebilirMi = await _erisim.HayvaniYonetebilirMiAsync(User, id),
            RandevuAlabilirMi = hayvan.SahipId == ErisimServisi.KullaniciId(User) && User.IsInRole(Roller.Uye)
        };
        return View(model);
    }

    [Authorize(Roles = Roller.Uye)]
    public IActionResult Create()
    {
        return View(new EvcilHayvan { DogumTarihi = DateTime.Today.AddYears(-1) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Uye)]
    public async Task<IActionResult> Create([Bind("Ad,Tur,Irk,DogumTarihi,Kilo")] EvcilHayvan hayvan)
    {
        if (!ModelState.IsValid) return View(hayvan);

        hayvan.SahipId = ErisimServisi.KullaniciId(User)!;

        _db.EvcilHayvanlar.Add(hayvan);
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{hayvan.Ad} kaydedildi.";
        return RedirectToAction(nameof(Details), new { id = hayvan.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        if (!await _erisim.HayvaniYonetebilirMiAsync(User, id)) return NotFound();

        var hayvan = await _db.EvcilHayvanlar.FindAsync(id);
        return View(hayvan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,Tur,Irk,DogumTarihi,Kilo")] EvcilHayvan form)
    {
        if (id != form.Id || !await _erisim.HayvaniYonetebilirMiAsync(User, id)) return NotFound();

        if (!ModelState.IsValid) return View(form);

        var hayvan = await _db.EvcilHayvanlar.FirstAsync(h => h.Id == id);
        hayvan.Ad = form.Ad;
        hayvan.Tur = form.Tur;
        hayvan.Irk = form.Irk;
        hayvan.DogumTarihi = form.DogumTarihi;
        hayvan.Kilo = form.Kilo;

        await _db.SaveChangesAsync();
        TempData["Basari"] = $"{hayvan.Ad} güncellendi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (!await _erisim.HayvaniYonetebilirMiAsync(User, id)) return NotFound();

        var hayvan = await _db.EvcilHayvanlar.FindAsync(id);
        ViewBag.RandevuSayisi = await _db.Randevular.CountAsync(r => r.EvcilHayvanId == id);
        ViewBag.AsiSayisi = await _db.AsiKayitlari.CountAsync(a => a.EvcilHayvanId == id);
        return View(hayvan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await _erisim.HayvaniYonetebilirMiAsync(User, id)) return NotFound();

        var hayvan = await _db.EvcilHayvanlar.FirstAsync(h => h.Id == id);
        _db.EvcilHayvanlar.Remove(hayvan);
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{hayvan.Ad} silindi.";
        return RedirectToAction(nameof(Index));
    }
}
