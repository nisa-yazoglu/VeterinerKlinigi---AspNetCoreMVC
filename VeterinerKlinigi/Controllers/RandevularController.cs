using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.ViewModels;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize]
public class RandevularController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly ErisimServisi _erisim;
    private readonly RandevuServisi _randevuServisi;

    public RandevularController(ApplicationDbContext db, ErisimServisi erisim, RandevuServisi randevuServisi)
    {
        _db = db;
        _erisim = erisim;
        _randevuServisi = randevuServisi;
    }

    public async Task<IActionResult> Index()
    {
        var liste = await (await _erisim.ErisilebilirRandevularAsync(User))
            .Include(r => r.EvcilHayvan).ThenInclude(h => h!.Sahip)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .OrderByDescending(r => r.BaslangicZamani)
            .ToListAsync();
        return View(liste);
    }

    public async Task<IActionResult> Details(int id)
    {
        var randevu = await (await _erisim.ErisilebilirRandevularAsync(User))
            .Include(r => r.EvcilHayvan).ThenInclude(h => h!.Sahip)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (randevu == null) return NotFound();

        ViewBag.Yonetebilir = await _erisim.RandevuyuYonetebilirMiAsync(User, randevu);
        ViewBag.SahibiMi = randevu.EvcilHayvan?.SahipId == ErisimServisi.KullaniciId(User);
        return View(randevu);
    }

    [Authorize(Roles = Roller.Uye)]
    public async Task<IActionResult> Create(int? evcilHayvanId)
    {
        var model = new RandevuOlusturViewModel
        {
            EvcilHayvanId = evcilHayvanId,
            Tarih = DateTime.Today.AddDays(1)
        };
        await FormListeleriniDoldurAsync(model);

        if (model.EvcilHayvanlar.Count == 0)
        {
            TempData["Hata"] = "Randevu almak için önce bir evcil hayvan eklemelisiniz.";
            return RedirectToAction("Create", "EvcilHayvanlar");
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Uye)]
    public async Task<IActionResult> Create(RandevuOlusturViewModel model)
    {
        if (ModelState.IsValid)
        {
            var baslangic = model.Tarih!.Value.Date + model.Saat!.Value.ToTimeSpan();

            var sonuc = await _randevuServisi.RandevuOlusturAsync(
                ErisimServisi.KullaniciId(User)!,
                model.EvcilHayvanId!.Value,
                model.HizmetId!.Value,
                model.VeterinerId!.Value,
                baslangic);

            if (sonuc.Basarili)
            {
                TempData["Basari"] = sonuc.Mesaj;
                return RedirectToAction(nameof(Details), new { id = sonuc.Kayit!.Id });
            }

            ModelState.AddModelError(string.Empty, sonuc.Mesaj);
        }

        await FormListeleriniDoldurAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin + "," + Roller.Veteriner)]
    public async Task<IActionResult> Onayla(int id, string? donus)
    {
        var randevu = await _db.Randevular.FindAsync(id);
        if (randevu == null || !await _erisim.RandevuyuYonetebilirMiAsync(User, randevu)) return NotFound();

        MesajYaz(await _randevuServisi.OnaylaAsync(id));
        return GeriDon(donus, id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin + "," + Roller.Veteriner)]
    public async Task<IActionResult> Reddet(int id, string? donus)
    {
        var randevu = await _db.Randevular.FindAsync(id);
        if (randevu == null || !await _erisim.RandevuyuYonetebilirMiAsync(User, randevu)) return NotFound();

        MesajYaz(await _randevuServisi.ReddetAsync(id));
        return GeriDon(donus, id);
    }

    [Authorize(Roles = Roller.Admin + "," + Roller.Veteriner)]
    public async Task<IActionResult> MuayeneNotu(int id)
    {
        var randevu = await RandevuyuDetaylariylaGetirAsync(id);
        if (randevu == null || !await _erisim.RandevuyuYonetebilirMiAsync(User, randevu)) return NotFound();

        return View(new MuayeneNotuViewModel
        {
            RandevuId = id,
            Randevu = randevu,
            MuayeneNotu = randevu.MuayeneNotu ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin + "," + Roller.Veteriner)]
    public async Task<IActionResult> MuayeneNotu(MuayeneNotuViewModel model)
    {
        var randevu = await RandevuyuDetaylariylaGetirAsync(model.RandevuId);
        if (randevu == null || !await _erisim.RandevuyuYonetebilirMiAsync(User, randevu)) return NotFound();

        if (ModelState.IsValid)
        {
            var sonuc = await _randevuServisi.MuayeneNotuKaydetAsync(model.RandevuId, model.MuayeneNotu);
            if (sonuc.Basarili)
            {
                TempData["Basari"] = sonuc.Mesaj;
                return RedirectToAction(nameof(Details), new { id = model.RandevuId });
            }
            ModelState.AddModelError(string.Empty, sonuc.Mesaj);
        }

        model.Randevu = randevu;
        return View(model);
    }

    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> Edit(int id)
    {
        var randevu = await RandevuyuDetaylariylaGetirAsync(id);
        if (randevu == null) return NotFound();

        var model = new RandevuDuzenleViewModel
        {
            Id = randevu.Id,
            HayvanAdi = randevu.EvcilHayvan?.Ad ?? string.Empty,
            HizmetAdi = randevu.Hizmet?.Ad ?? string.Empty,
            VeterinerId = randevu.VeterinerId,
            BaslangicZamani = randevu.BaslangicZamani,
            Durum = randevu.Durum,
            MuayeneNotu = randevu.MuayeneNotu
        };
        await VeterinerListesiniDoldurAsync(model, randevu.HizmetId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> Edit(int id, RandevuDuzenleViewModel model)
    {
        if (id != model.Id) return NotFound();

        var randevu = await RandevuyuDetaylariylaGetirAsync(id);
        if (randevu == null) return NotFound();

        if (ModelState.IsValid)
        {
            var sonuc = await _randevuServisi.RandevuGuncelleAsync(
                id, model.VeterinerId!.Value, model.BaslangicZamani!.Value, model.Durum, model.MuayeneNotu);

            if (sonuc.Basarili)
            {
                TempData["Basari"] = sonuc.Mesaj;
                return RedirectToAction(nameof(Details), new { id });
            }
            ModelState.AddModelError(string.Empty, sonuc.Mesaj);
        }

        model.HayvanAdi = randevu.EvcilHayvan?.Ad ?? string.Empty;
        model.HizmetAdi = randevu.Hizmet?.Ad ?? string.Empty;
        await VeterinerListesiniDoldurAsync(model, randevu.HizmetId);
        return View(model);
    }

    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var randevu = await RandevuyuDetaylariylaGetirAsync(id);
        if (randevu == null) return NotFound();
        return View(randevu);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var randevu = await _db.Randevular.FindAsync(id);
        if (randevu == null) return NotFound();

        _db.Randevular.Remove(randevu);
        await _db.SaveChangesAsync();
        TempData["Basari"] = $"#{id} numaralı randevu silindi.";
        return RedirectToAction(nameof(Index));
    }

    private Task<Randevu?> RandevuyuDetaylariylaGetirAsync(int id) =>
        _db.Randevular
            .Include(r => r.EvcilHayvan).ThenInclude(h => h!.Sahip)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
            .FirstOrDefaultAsync(r => r.Id == id);

    private async Task FormListeleriniDoldurAsync(RandevuOlusturViewModel model)
    {
        var kullaniciId = ErisimServisi.KullaniciId(User);

        var hayvanlar = await _db.EvcilHayvanlar
            .Where(h => h.SahipId == kullaniciId)
            .OrderBy(h => h.Ad)
            .ToListAsync();
        model.EvcilHayvanlar = hayvanlar
            .Select(h => new SelectListItem($"{h.Ad} ({h.Tur})", h.Id.ToString()))
            .ToList();

        var hizmetler = await _db.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
        model.HizmetListesi = hizmetler
            .Select(h => new SelectListItem($"{h.Ad} - {h.SureDakika} dk - {h.Ucret:0.##} TL", h.Id.ToString()))
            .ToList();

        var veterinerler = await _db.Veterinerler.OrderBy(v => v.Ad).ThenBy(v => v.Soyad).ToListAsync();
        model.VeterinerListesi = veterinerler
            .Select(v => new SelectListItem(v.AdSoyad, v.Id.ToString()))
            .ToList();
    }

    private async Task VeterinerListesiniDoldurAsync(RandevuDuzenleViewModel model, int hizmetId)
    {
        var veterinerler = await _db.Veterinerler
            .Where(v => v.Hizmetler.Any(h => h.Id == hizmetId))
            .OrderBy(v => v.Ad).ThenBy(v => v.Soyad)
            .ToListAsync();
        model.VeterinerListesi = veterinerler
            .Select(v => new SelectListItem(v.AdSoyad, v.Id.ToString()))
            .ToList();
    }

    private void MesajYaz(IslemSonucu sonuc)
    {
        TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
    }

    private IActionResult GeriDon(string? donus, int id) => donus switch
    {
        "liste" => RedirectToAction(nameof(Index)),
        "panel" => RedirectToAction("Index", "Admin"),
        _ => RedirectToAction(nameof(Details), new { id })
    };
}
