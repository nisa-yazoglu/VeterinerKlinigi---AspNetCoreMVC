using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public static class GorunumYardimcisi
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private static readonly DayOfWeek[] HaftaSirasi =
    {
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
        DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    };

    public static string GunAdi(DayOfWeek gun) => Tr.DateTimeFormat.GetDayName(gun);

    public static int GunSirasi(DayOfWeek gun) => ((int)gun + 6) % 7;

    public static List<SelectListItem> GunListesi() =>
        HaftaSirasi.Select(g => new SelectListItem(GunAdi(g), g.ToString())).ToList();

    public static string DurumMetni(RandevuDurumu durum) => durum switch
    {
        RandevuDurumu.Bekliyor => "Bekliyor",
        RandevuDurumu.Onaylandi => "Onaylandı",
        RandevuDurumu.Reddedildi => "Reddedildi",
        RandevuDurumu.Tamamlandi => "Tamamlandı",
        RandevuDurumu.IptalEdildi => "İptal Edildi",
        _ => durum.ToString()
    };

    public static string DurumRenk(RandevuDurumu durum) => durum switch
    {
        RandevuDurumu.Bekliyor => "warning",
        RandevuDurumu.Onaylandi => "primary",
        RandevuDurumu.Reddedildi => "danger",
        RandevuDurumu.Tamamlandi => "success",
        _ => "secondary"
    };

    public static List<SelectListItem> DurumListesi() =>
        Enum.GetValues<RandevuDurumu>()
            .Select(d => new SelectListItem(DurumMetni(d), d.ToString()))
            .ToList();
}
