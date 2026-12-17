using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.ViewModels;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = Roller.Admin)]
public class VeterinerlerController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public VeterinerlerController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var liste = await _db.Veterinerler
            .Include(v => v.UzmanlikAlanlari)
            .Include(v => v.Hizmetler)
            .Include(v => v.Kullanici)
            .OrderBy(v => v.Ad).ThenBy(v => v.Soyad)
            .ToListAsync();
        return View(liste);
    }

    public async Task<IActionResult> Details(int id)
    {
        var vet = await _db.Veterinerler
            .Include(v => v.UzmanlikAlanlari)
            .Include(v => v.Hizmetler)
            .Include(v => v.Musaitlikler)
            .Include(v => v.Kullanici)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (vet == null) return NotFound();

        var bugun = DateTime.Today;
        ViewBag.YaklasanRandevular = await _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Where(r => r.VeterinerId == id
                     && r.BaslangicZamani >= bugun
                     && (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi))
            .OrderBy(r => r.BaslangicZamani)
            .Take(10)
            .ToListAsync();

        return View(vet);
    }

    public async Task<IActionResult> Create()
    {
        var model = new VeterinerFormViewModel();
        await ListeleriDoldurAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VeterinerFormViewModel model)
    {
        await HesapAlanlariniKontrolEtAsync(model, null);

        if (!ModelState.IsValid)
        {
            await ListeleriDoldurAsync(model);
            return View(model);
        }

        var vet = new Veteriner
        {
            Ad = model.Ad.Trim(),
            Soyad = model.Soyad.Trim(),
            Telefon = model.Telefon
        };
        await IliskileriAyarlaAsync(vet, model);

        if (!string.IsNullOrWhiteSpace(model.Email))
        {
            var (kullaniciId, hata) = await HesapBaglaAsync(model.Email.Trim(), model.Sifre);
            if (hata != null)
            {
                ModelState.AddModelError(nameof(model.Email), hata);
                await ListeleriDoldurAsync(model);
                return View(model);
            }
            vet.KullaniciId = kullaniciId;
        }

        _db.Veterinerler.Add(vet);
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{vet.AdSoyad} eklendi. Şimdi çalışma saatlerini ekleyin.";
        return RedirectToAction(nameof(Details), new { id = vet.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var vet = await _db.Veterinerler
            .Include(v => v.UzmanlikAlanlari)
            .Include(v => v.Hizmetler)
            .Include(v => v.Kullanici)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (vet == null) return NotFound();

        var model = new VeterinerFormViewModel
        {
            Id = vet.Id,
            Ad = vet.Ad,
            Soyad = vet.Soyad,
            Telefon = vet.Telefon,
            Email = vet.Kullanici?.Email,
            HesabiVar = vet.KullaniciId != null,
            SeciliUzmanlikIdleri = vet.UzmanlikAlanlari.Select(u => u.Id).ToList(),
            SeciliHizmetIdleri = vet.Hizmetler.Select(h => h.Id).ToList()
        };
        await ListeleriDoldurAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VeterinerFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        var vet = await _db.Veterinerler
            .Include(v => v.UzmanlikAlanlari)
            .Include(v => v.Hizmetler)
            .Include(v => v.Kullanici)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (vet == null) return NotFound();

        model.HesabiVar = vet.KullaniciId != null;
        if (!model.HesabiVar)
            await HesapAlanlariniKontrolEtAsync(model, vet.Id);

        if (!ModelState.IsValid)
        {
            model.Email = model.HesabiVar ? vet.Kullanici?.Email : model.Email;
            await ListeleriDoldurAsync(model);
            return View(model);
        }

        vet.Ad = model.Ad.Trim();
        vet.Soyad = model.Soyad.Trim();
        vet.Telefon = model.Telefon;
        await IliskileriAyarlaAsync(vet, model);

        if (!model.HesabiVar && !string.IsNullOrWhiteSpace(model.Email))
        {
            var (kullaniciId, hata) = await HesapBaglaAsync(model.Email.Trim(), model.Sifre, vet.Id);
            if (hata != null)
            {
                ModelState.AddModelError(nameof(model.Email), hata);
                await ListeleriDoldurAsync(model);
                return View(model);
            }
            vet.KullaniciId = kullaniciId;
        }

        await _db.SaveChangesAsync();
        TempData["Basari"] = $"{vet.AdSoyad} güncellendi.";
        return RedirectToAction(nameof(Details), new { id = vet.Id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var vet = await _db.Veterinerler
            .Include(v => v.UzmanlikAlanlari)
            .Include(v => v.Kullanici)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (vet == null) return NotFound();

        ViewBag.RandevuSayisi = await _db.Randevular.CountAsync(r => r.VeterinerId == id);
        return View(vet);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var vet = await _db.Veterinerler.FindAsync(id);
        if (vet == null) return NotFound();

        if (await _db.Randevular.AnyAsync(r => r.VeterinerId == id))
        {
            TempData["Hata"] = "Randevusu bulunan bir veteriner silinemez.";
            return RedirectToAction(nameof(Index));
        }

        if (vet.KullaniciId != null)
        {
            var kullanici = await _userManager.FindByIdAsync(vet.KullaniciId);
            if (kullanici != null && await _userManager.IsInRoleAsync(kullanici, Roller.Veteriner))
                await _userManager.RemoveFromRoleAsync(kullanici, Roller.Veteriner);
        }

        _db.Veterinerler.Remove(vet);
        await _db.SaveChangesAsync();
        TempData["Basari"] = $"{vet.AdSoyad} silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ListeleriDoldurAsync(VeterinerFormViewModel model)
    {
        model.Uzmanliklar = await _db.UzmanlikAlanlari
            .OrderBy(u => u.Ad)
            .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Ad })
            .ToListAsync();
        foreach (var item in model.Uzmanliklar)
            item.Selected = model.SeciliUzmanlikIdleri.Contains(int.Parse(item.Value));

        model.HizmetSecenekleri = await _db.Hizmetler
            .OrderBy(h => h.Ad)
            .Select(h => new SelectListItem { Value = h.Id.ToString(), Text = h.Ad })
            .ToListAsync();
        foreach (var item in model.HizmetSecenekleri)
            item.Selected = model.SeciliHizmetIdleri.Contains(int.Parse(item.Value));
    }

    private async Task IliskileriAyarlaAsync(Veteriner vet, VeterinerFormViewModel model)
    {
        var uzmanliklar = await _db.UzmanlikAlanlari
            .Where(u => model.SeciliUzmanlikIdleri.Contains(u.Id)).ToListAsync();
        vet.UzmanlikAlanlari.Clear();
        foreach (var u in uzmanliklar) vet.UzmanlikAlanlari.Add(u);

        var hizmetler = await _db.Hizmetler
            .Where(h => model.SeciliHizmetIdleri.Contains(h.Id)).ToListAsync();
        vet.Hizmetler.Clear();
        foreach (var h in hizmetler) vet.Hizmetler.Add(h);
    }

    private async Task HesapAlanlariniKontrolEtAsync(VeterinerFormViewModel model, int? haricVetId)
    {
        if (string.IsNullOrWhiteSpace(model.Email)) return;

        var mevcut = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (mevcut == null && string.IsNullOrWhiteSpace(model.Sifre))
            ModelState.AddModelError(nameof(model.Sifre), "Yeni hesap için şifre giriniz.");

        if (mevcut != null && await _db.Veterinerler.AnyAsync(v => v.KullaniciId == mevcut.Id && v.Id != haricVetId))
            ModelState.AddModelError(nameof(model.Email), "Bu hesap başka bir veterinere bağlı.");
    }

    private async Task<(string? KullaniciId, string? Hata)> HesapBaglaAsync(string email, string? sifre, int? haricVetId = null)
    {
        var kullanici = await _userManager.FindByEmailAsync(email);
        if (kullanici == null)
        {
            kullanici = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var sonuc = await _userManager.CreateAsync(kullanici, sifre ?? string.Empty);
            if (!sonuc.Succeeded)
                return (null, string.Join(" ", sonuc.Errors.Select(e => e.Description)));
        }
        else if (await _db.Veterinerler.AnyAsync(v => v.KullaniciId == kullanici.Id && v.Id != haricVetId))
        {
            return (null, "Bu hesap başka bir veterinere bağlı.");
        }

        if (!await _userManager.IsInRoleAsync(kullanici, Roller.Veteriner))
            await _userManager.AddToRoleAsync(kullanici, Roller.Veteriner);

        return (kullanici.Id, null);
    }
}
