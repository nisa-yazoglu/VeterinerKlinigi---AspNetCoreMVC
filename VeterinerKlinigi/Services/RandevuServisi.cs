using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.Dtos;

namespace VeterinerKlinigi.Services;

public record IslemSonucu(bool Basarili, string Mesaj, Randevu? Kayit = null);

public class RandevuServisi
{
    public const int SaatAdimiDakika = 15;

    private static readonly RandevuDurumu[] DoluSayilanDurumlar =
    {
        RandevuDurumu.Bekliyor, RandevuDurumu.Onaylandi, RandevuDurumu.Tamamlandi
    };

    private readonly ApplicationDbContext _db;

    public RandevuServisi(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<UygunHekimDto>> UygunSaatleriGetirAsync(int hizmetId, DateOnly tarih, int? veterinerId = null)
    {
        var sonuc = new List<UygunHekimDto>();

        var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null) return sonuc;

        var gun = tarih.DayOfWeek;
        var klinik = await KlinikGunuAsync(gun);
        if (klinik.Kapali) return sonuc;

        var hekimler = await _db.Veterinerler
            .Where(v => v.Hizmetler.Any(h => h.Id == hizmetId))
            .Where(v => v.Musaitlikler.Any(m => m.Gun == gun))
            .Where(v => veterinerId == null || v.Id == veterinerId)
            .Include(v => v.Musaitlikler.Where(m => m.Gun == gun))
            .OrderBy(v => v.Ad).ThenBy(v => v.Soyad)
            .ToListAsync();

        if (hekimler.Count == 0) return sonuc;

        var gunBasi = tarih.ToDateTime(TimeOnly.MinValue);
        var gunSonu = gunBasi.AddDays(1);
        var hekimIdleri = hekimler.Select(h => h.Id).ToList();

        var doluRandevular = await _db.Randevular
            .Where(r => hekimIdleri.Contains(r.VeterinerId)
                     && DoluSayilanDurumlar.Contains(r.Durum)
                     && r.BaslangicZamani >= gunBasi
                     && r.BaslangicZamani < gunSonu)
            .ToListAsync();

        var simdi = DateTime.Now;

        foreach (var hekim in hekimler)
        {
            var saatler = new List<string>();

            foreach (var aralik in hekim.Musaitlikler.OrderBy(m => m.BaslangicSaati))
            {
                var bas = aralik.BaslangicSaati > klinik.Acilis ? aralik.BaslangicSaati : klinik.Acilis;
                var bit = aralik.BitisSaati < klinik.Kapanis ? aralik.BitisSaati : klinik.Kapanis;
                var aralikSonu = tarih.ToDateTime(bit);

                for (var slot = tarih.ToDateTime(bas);
                     slot.AddMinutes(hizmet.SureDakika) <= aralikSonu;
                     slot = slot.AddMinutes(SaatAdimiDakika))
                {
                    if (slot <= simdi) continue;

                    var slotBitis = slot.AddMinutes(hizmet.SureDakika);

                    var cakisiyor = doluRandevular.Any(r =>
                        r.VeterinerId == hekim.Id &&
                        r.BaslangicZamani < slotBitis &&
                        slot < r.BitisZamani);

                    if (!cakisiyor) saatler.Add(slot.ToString("HH:mm"));
                }
            }

            if (saatler.Count > 0)
            {
                sonuc.Add(new UygunHekimDto
                {
                    VeterinerId = hekim.Id,
                    VeterinerAdi = hekim.AdSoyad,
                    Saatler = saatler.Distinct().ToList()
                });
            }
        }

        return sonuc;
    }

    public async Task<string?> UygunlukKontrolEtAsync(
        int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic, int? haricRandevuId = null)
    {
        var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null) return "Seçilen hizmet bulunamadı.";

        var vet = await _db.Veterinerler
            .Include(v => v.Hizmetler)
            .Include(v => v.Musaitlikler)
            .FirstOrDefaultAsync(v => v.Id == veterinerId);
        if (vet == null) return "Seçilen veteriner bulunamadı.";

        if (!vet.Hizmetler.Any(h => h.Id == hizmetId))
            return $"{vet.AdSoyad}, '{hizmet.Ad}' hizmetini vermiyor.";

        if (baslangic <= DateTime.Now)
            return "Geçmiş bir tarih veya saate randevu alınamaz.";

        var bitis = baslangic.AddMinutes(hizmet.SureDakika);
        if (bitis.Date != baslangic.Date)
            return "Randevu aynı gün içinde bitmelidir.";

        var basSaat = TimeOnly.FromDateTime(baslangic);
        var bitSaat = TimeOnly.FromDateTime(bitis);
        var gunAdi = GorunumYardimcisi.GunAdi(baslangic.DayOfWeek);

        var klinik = await KlinikGunuAsync(baslangic.DayOfWeek);
        if (klinik.Kapali)
            return $"Klinik {gunAdi} günleri kapalı.";
        if (basSaat < klinik.Acilis || bitSaat > klinik.Kapanis)
            return $"Randevu, kliniğin çalışma saatleri ({klinik.Acilis:HH:mm}-{klinik.Kapanis:HH:mm}) dışında kalıyor.";

        var calisiyor = vet.Musaitlikler.Any(m =>
            m.Gun == baslangic.DayOfWeek &&
            m.BaslangicSaati <= basSaat &&
            bitSaat <= m.BitisSaati);

        if (!calisiyor)
        {
            var araliklar = vet.Musaitlikler
                .Where(m => m.Gun == baslangic.DayOfWeek)
                .OrderBy(m => m.BaslangicSaati)
                .Select(m => $"{m.BaslangicSaati:HH:mm}-{m.BitisSaati:HH:mm}")
                .ToList();

            return araliklar.Count == 0
                ? $"{vet.AdSoyad} {gunAdi} günleri çalışmıyor."
                : $"{vet.AdSoyad} bu saatte müsait değil. {gunAdi} çalışma saatleri: {string.Join(", ", araliklar)}. " +
                  $"({hizmet.Ad} {hizmet.SureDakika} dakika sürüyor.)";
        }

        var gunBasi = baslangic.Date;
        var gunSonu = gunBasi.AddDays(1);

        var ayniGunRandevular = await _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Where(r => (r.VeterinerId == veterinerId || r.EvcilHayvanId == evcilHayvanId)
                     && DoluSayilanDurumlar.Contains(r.Durum)
                     && r.BaslangicZamani >= gunBasi
                     && r.BaslangicZamani < gunSonu
                     && (haricRandevuId == null || r.Id != haricRandevuId))
            .ToListAsync();

        var hekimCakisma = ayniGunRandevular.FirstOrDefault(r =>
            r.VeterinerId == veterinerId &&
            r.BaslangicZamani < bitis &&
            baslangic < r.BitisZamani);

        if (hekimCakisma != null)
        {
            return $"Seçilen saat uygun değil: {vet.AdSoyad} hekiminin " +
                   $"{hekimCakisma.BaslangicZamani:HH:mm}-{hekimCakisma.BitisZamani:HH:mm} arasında başka bir randevusu var. " +
                   $"({hizmet.Ad} {hizmet.SureDakika} dakika sürdüğü için {baslangic:HH:mm}-{bitis:HH:mm} aralığı boş olmalı.)";
        }

        var hayvanCakisma = ayniGunRandevular.FirstOrDefault(r =>
            r.EvcilHayvanId == evcilHayvanId &&
            r.BaslangicZamani < bitis &&
            baslangic < r.BitisZamani);

        if (hayvanCakisma != null)
        {
            return $"{hayvanCakisma.EvcilHayvan?.Ad} için " +
                   $"{hayvanCakisma.BaslangicZamani:HH:mm}-{hayvanCakisma.BitisZamani:HH:mm} arasında zaten bir randevu var.";
        }

        return null;
    }

    public async Task<IslemSonucu> RandevuOlusturAsync(
        string sahipId, int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic)
    {
        var hayvan = await _db.EvcilHayvanlar
            .FirstOrDefaultAsync(h => h.Id == evcilHayvanId && h.SahipId == sahipId);
        if (hayvan == null) return new IslemSonucu(false, "Evcil hayvan bulunamadı.");

        baslangic = SaniyeleriAt(baslangic);

        var hata = await UygunlukKontrolEtAsync(evcilHayvanId, hizmetId, veterinerId, baslangic);
        if (hata != null) return new IslemSonucu(false, hata);

        var hizmet = (await _db.Hizmetler.FindAsync(hizmetId))!;

        var randevu = new Randevu
        {
            EvcilHayvanId = evcilHayvanId,
            HizmetId = hizmetId,
            VeterinerId = veterinerId,
            BaslangicZamani = baslangic,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,
            Durum = RandevuDurumu.Bekliyor,
            OlusturulmaZamani = DateTime.Now
        };

        _db.Randevular.Add(randevu);
        await _db.SaveChangesAsync();

        return new IslemSonucu(true,
            $"{hayvan.Ad} için {baslangic:dd.MM.yyyy HH:mm} randevusu oluşturuldu. Durum: Bekliyor (onay bekleniyor).",
            randevu);
    }

    public async Task<IslemSonucu> RandevuGuncelleAsync(
        int randevuId, int veterinerId, DateTime baslangic, RandevuDurumu durum, string? muayeneNotu)
    {
        var randevu = await _db.Randevular.FindAsync(randevuId);
        if (randevu == null) return new IslemSonucu(false, "Randevu bulunamadı.");

        baslangic = SaniyeleriAt(baslangic);
        var zamanDegisti = randevu.VeterinerId != veterinerId || randevu.BaslangicZamani != baslangic;

        if (zamanDegisti && DoluSayilanDurumlar.Contains(durum))
        {
            var hata = await UygunlukKontrolEtAsync(randevu.EvcilHayvanId, randevu.HizmetId, veterinerId, baslangic, randevu.Id);
            if (hata != null) return new IslemSonucu(false, hata);
        }

        randevu.VeterinerId = veterinerId;
        randevu.BaslangicZamani = baslangic;
        randevu.Durum = durum;
        randevu.MuayeneNotu = string.IsNullOrWhiteSpace(muayeneNotu) ? null : muayeneNotu.Trim();

        await _db.SaveChangesAsync();
        return new IslemSonucu(true, "Randevu güncellendi.", randevu);
    }

    public Task<IslemSonucu> OnaylaAsync(int randevuId) =>
        DurumDegistirAsync(randevuId, RandevuDurumu.Bekliyor, RandevuDurumu.Onaylandi, "Randevu onaylandı.");

    public Task<IslemSonucu> ReddetAsync(int randevuId) =>
        DurumDegistirAsync(randevuId, RandevuDurumu.Bekliyor, RandevuDurumu.Reddedildi, "Randevu reddedildi.");

    public async Task<IslemSonucu> MuayeneNotuKaydetAsync(int randevuId, string not)
    {
        var randevu = await _db.Randevular.FindAsync(randevuId);
        if (randevu == null) return new IslemSonucu(false, "Randevu bulunamadı.");

        if (randevu.Durum != RandevuDurumu.Onaylandi && randevu.Durum != RandevuDurumu.Tamamlandi)
            return new IslemSonucu(false, "Muayene notu sadece onaylanmış randevulara girilebilir.");

        randevu.MuayeneNotu = not.Trim();
        randevu.Durum = RandevuDurumu.Tamamlandi;
        await _db.SaveChangesAsync();
        return new IslemSonucu(true, "Muayene notu kaydedildi, randevu tamamlandı.", randevu);
    }

    private async Task<IslemSonucu> DurumDegistirAsync(
        int randevuId, RandevuDurumu beklenenDurum, RandevuDurumu yeniDurum, string mesaj)
    {
        var randevu = await _db.Randevular.FindAsync(randevuId);
        if (randevu == null) return new IslemSonucu(false, "Randevu bulunamadı.");

        if (randevu.Durum != beklenenDurum)
        {
            return new IslemSonucu(false,
                $"Bu işlem sadece '{GorunumYardimcisi.DurumMetni(beklenenDurum)}' durumundaki randevulara yapılabilir.");
        }

        randevu.Durum = yeniDurum;
        await _db.SaveChangesAsync();
        return new IslemSonucu(true, mesaj, randevu);
    }

    private record KlinikGunu(bool Kapali, TimeOnly Acilis, TimeOnly Kapanis);

    private async Task<KlinikGunu> KlinikGunuAsync(DayOfWeek gun)
    {
        if (!await _db.KlinikCalismaSaatleri.AnyAsync())
            return new KlinikGunu(false, TimeOnly.MinValue, TimeOnly.MaxValue);

        var kayit = await _db.KlinikCalismaSaatleri.FirstOrDefaultAsync(k => k.Gun == gun);
        return kayit == null
            ? new KlinikGunu(true, TimeOnly.MinValue, TimeOnly.MinValue)
            : new KlinikGunu(false, kayit.AcilisSaati, kayit.KapanisSaati);
    }

    private static DateTime SaniyeleriAt(DateTime t) =>
        new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0);
}
