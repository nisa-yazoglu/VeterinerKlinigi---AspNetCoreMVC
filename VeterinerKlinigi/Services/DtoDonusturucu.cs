using VeterinerKlinigi.Models;
using VeterinerKlinigi.Models.Dtos;

namespace VeterinerKlinigi.Services;

public static class DtoDonusturucu
{
    public static VeterinerDto VeterinerDtosu(Veteriner v) => new()
    {
        Id = v.Id,
        AdSoyad = v.AdSoyad,
        Telefon = v.Telefon,
        UzmanlikAlanlari = v.UzmanlikAlanlari.Select(u => u.Ad).OrderBy(a => a).ToList(),
        Hizmetler = v.Hizmetler.Select(h => h.Ad).OrderBy(a => a).ToList()
    };

    public static EvcilHayvanDto HayvanDtosu(EvcilHayvan h) => new()
    {
        Id = h.Id,
        Ad = h.Ad,
        Tur = h.Tur,
        Irk = h.Irk,
        DogumTarihi = DateOnly.FromDateTime(h.DogumTarihi),
        Kilo = h.Kilo
    };

    public static AsiKaydiDto AsiDtosu(AsiKaydi a) => new()
    {
        Id = a.Id,
        AsiAdi = a.AsiAdi,
        YapildigiTarih = DateOnly.FromDateTime(a.YapildigiTarih),
        SonrakiDozTarihi = a.SonrakiDozTarihi.HasValue ? DateOnly.FromDateTime(a.SonrakiDozTarihi.Value) : null
    };

    public static RandevuDto RandevuDtosu(Randevu r) => new()
    {
        Id = r.Id,
        EvcilHayvan = r.EvcilHayvan?.Ad ?? string.Empty,
        Hizmet = r.Hizmet?.Ad ?? string.Empty,
        Veteriner = r.Veteriner?.AdSoyad ?? string.Empty,
        Baslangic = r.BaslangicZamani,
        Bitis = r.BitisZamani,
        SureDakika = r.SureDakika,
        Ucret = r.Ucret,
        Durum = GorunumYardimcisi.DurumMetni(r.Durum),
        MuayeneNotu = r.MuayeneNotu
    };
}
