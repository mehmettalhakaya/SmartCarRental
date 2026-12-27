using System.ComponentModel;

namespace Kiralama.Core;

public sealed record Musaitlik(AracSatiri[] Araclar, HizmetSatiri[] Hizmetler);

public sealed record KiralamaTalebi(long AracId, DateOnly Alis, DateOnly Iade, long[] Hizmetler, decimal Toplam)
{
    public static KiralamaTalebi Hazirla(AracSatiri arac, KiralamaAraligi aralik, IEnumerable<HizmetSatiri> ekler)
    {
        var hizmetler = ekler.ToDictionary(h => h.Id, h => h.Bedel);
        var kayit = new Rezervasyon(arac.Id, aralik, arac.GunlukBedel, hizmetler);
        return new(arac.Id, aralik.Alis, aralik.Iade, hizmetler.Keys.ToArray(), kayit.Toplam);
    }
}

public sealed record Kiralamam([property: DisplayName("No")] long Id,
    [property: DisplayName("Araç")] string Arac, string Plaka,
    [property: DisplayName("Alış")] DateOnly Alis, [property: DisplayName("İade")] DateOnly Iade,
    [property: DisplayName("Toplam (₺)")] decimal Toplam, string Durum,
    [property: DisplayName("Ek hizmetler")] string Hizmetler, int Hasar)
{
    [Browsable(false)] public bool IptalEdilebilir => Hasar == 0 && Durum is "Aktif" or "Yaklaşan" && Alis >= Turkiye.Bugun;
    [Browsable(false)] public bool Bildirilebilir => Durum is "Aktif" or "Tamamlandı";
}

public static class Turkiye
{
    public static DateTime Simdi => DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(3)).DateTime;
    public static DateOnly Bugun => DateOnly.FromDateTime(Simdi);
}
