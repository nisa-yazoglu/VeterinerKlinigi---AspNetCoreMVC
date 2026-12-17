using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Mcp;

[McpServerToolType]
public class KlinikAraclari
{
    private readonly ApplicationDbContext _db;
    private readonly RandevuServisi _randevuServisi;
    private readonly AsiServisi _asiServisi;
    private readonly ErisimServisi _erisim;

    public KlinikAraclari(ApplicationDbContext db, RandevuServisi randevuServisi, AsiServisi asiServisi, ErisimServisi erisim)
    {
        _db = db;
        _randevuServisi = randevuServisi;
        _asiServisi = asiServisi;
        _erisim = erisim;
    }

    [McpServerTool(Name = "uygun_saatler")]
    [Description("Belirtilen günde, seçilen hizmet için boş olan hekimleri ve saatleri listeler.")]
    public async Task<string> UygunSaatler(
        [Description("Hizmet Id. Örnek: 1 = Genel Muayene")] int hizmetId,
        [Description("Tarih, yyyy-MM-dd biçiminde. Örnek: 2026-12-21")] string tarih)
    {
        if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gun))
            return "Tarih yyyy-MM-dd biçiminde olmalıdır. Örnek: 2026-12-21";

        var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null)
        {
            var hizmetler = await _db.Hizmetler.OrderBy(h => h.Id).ToListAsync();
            return $"{hizmetId} numaralı hizmet bulunamadı. Geçerli hizmetler: " +
                   string.Join(", ", hizmetler.Select(h => $"{h.Id} = {h.Ad}"));
        }

        if (gun < DateOnly.FromDateTime(DateTime.Today))
            return "Geçmiş bir tarih için uygun saat listelenemez.";

        var sonuc = await _randevuServisi.UygunSaatleriGetirAsync(hizmetId, gun);
        var gunAdi = GorunumYardimcisi.GunAdi(gun.DayOfWeek);

        if (sonuc.Count == 0)
            return $"{gun:dd.MM.yyyy} {gunAdi} günü '{hizmet.Ad}' için boş saat yok. Başka bir gün deneyin.";

        var sb = new StringBuilder($"{gun:dd.MM.yyyy} {gunAdi} - {hizmet.Ad} ({hizmet.SureDakika} dk) için uygun saatler:\n");
        foreach (var hekim in sonuc)
            sb.AppendLine($"- {hekim.VeterinerAdi} (veterinerId {hekim.VeterinerId}): {string.Join(", ", hekim.Saatler)}");
        return sb.ToString();
    }

    [McpServerTool(Name = "asi_takvimi")]
    [Description("Kullanıcının evcil hayvanının geçmiş, yaklaşan ve geciken aşılarını döner. Örnek soru: 'Pamuk'un bir sonraki aşısı ne zaman?'")]
    public async Task<string> AsiTakvimi(
        ClaimsPrincipal? user,
        [Description("Evcil hayvanın adı. Örnek: Pamuk")] string hayvanAdi)
    {
        var (hayvan, hata) = await _erisim.SahibinHayvaniniBulAsync(user, hayvanAdi);
        if (hayvan == null) return hata!;

        var takvim = await _asiServisi.AsiTakvimiGetirAsync(hayvan.Id);
        if (takvim == null) return "Aşı bilgisi bulunamadı.";

        var sb = new StringBuilder($"{takvim.HayvanAdi} - aşı takvimi\n");

        sb.AppendLine("\nYaklaşan aşılar:");
        if (takvim.Yaklasan.Count == 0) sb.AppendLine("- Yok");
        foreach (var a in takvim.Yaklasan)
            sb.AppendLine($"- {a.AsiAdi}: {a.SonrakiDozTarihi:dd.MM.yyyy}");

        sb.AppendLine("\nTarihi geçmiş (geciken) aşılar:");
        if (takvim.Geciken.Count == 0) sb.AppendLine("- Yok");
        foreach (var a in takvim.Geciken)
            sb.AppendLine($"- {a.AsiAdi}: {a.SonrakiDozTarihi:dd.MM.yyyy} tarihinde yapılmalıydı");

        sb.AppendLine("\nGeçmiş aşılar:");
        if (takvim.Gecmis.Count == 0) sb.AppendLine("- Kayıt yok");
        foreach (var a in takvim.Gecmis)
            sb.AppendLine($"- {a.YapildigiTarih:dd.MM.yyyy}: {a.AsiAdi}");

        return sb.ToString();
    }

    [McpServerTool(Name = "randevu_olustur")]
    [Description("'Bekliyor' durumunda yeni randevu oluşturur. Saat uygun değilse (çakışma, hekimin çalışmaması vb.) nedenini açıklar.")]
    public async Task<string> RandevuOlustur(
        ClaimsPrincipal? user,
        [Description("Evcil hayvanın adı. Örnek: Pamuk")] string hayvanAdi,
        [Description("Hizmet Id")] int hizmetId,
        [Description("Veteriner Id (uygun_saatler aracından)")] int veterinerId,
        [Description("Randevu zamanı, yyyy-MM-dd HH:mm biçiminde. Örnek: 2026-12-21 10:30")] string tarihSaat)
    {
        var bicimler = new[] { "yyyy-MM-dd HH:mm", "yyyy-MM-ddTHH:mm", "yyyy-MM-ddTHH:mm:ss" };
        if (!DateTime.TryParseExact(tarihSaat, bicimler, CultureInfo.InvariantCulture, DateTimeStyles.None, out var baslangic))
            return "Tarih ve saat yyyy-MM-dd HH:mm biçiminde olmalıdır. Örnek: 2026-12-21 10:30";

        var (hayvan, hata) = await _erisim.SahibinHayvaniniBulAsync(user, hayvanAdi);
        if (hayvan == null) return hata!;

        var sonuc = await _randevuServisi.RandevuOlusturAsync(hayvan.SahipId, hayvan.Id, hizmetId, veterinerId, baslangic);

        return sonuc.Basarili
            ? $"{sonuc.Mesaj} Randevu no: #{sonuc.Kayit!.Id}"
            : $"Randevu oluşturulamadı: {sonuc.Mesaj}";
    }
}
