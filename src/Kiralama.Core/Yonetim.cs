using System.ComponentModel;

namespace Kiralama.Core;

public interface IDuzenlenebilir
{
    long Id { get; }
    string SilmeSorusu { get; }
}

public sealed record AracSatiri : IDuzenlenebilir
{
    [Browsable(false)] public long Id { get; init; }
    public string Plaka { get; set; } = "";
    public string Marka { get; set; } = "";
    public string Model { get; set; } = "";
    [DisplayName("Günlük ücret (₺)")] public decimal GunlukBedel { get; set; }
    string IDuzenlenebilir.SilmeSorusu => $"{Plaka} plakalı araç silinsin mi?";

    public AracSatiri Dogrula()
    {
        string plaka = (Plaka ?? "").Trim().Replace(" ", "").ToUpperInvariant();
        string marka = (Marka ?? "").Trim(), model = (Model ?? "").Trim();
        if (plaka.Length is < 2 or > 15 || !plaka.All(char.IsAsciiLetterOrDigit))
            throw new HesapHatasi("Plakayı 2–15 harf veya rakamla yazın.");
        if (marka.Length is < 1 or > 50 || model.Length is < 1 or > 80 ||
            marka.Any(char.IsControl) || model.Any(char.IsControl))
            throw new HesapHatasi("Marka (1–50) ve model (1–80) alanlarını kontrol edin.");
        if (GunlukBedel is <= 0 or > 9999999999.99m || decimal.Round(GunlukBedel, 2) != GunlukBedel)
            throw new HesapHatasi("Pozitif bir günlük ücret girin. En fazla iki ondalık basamak kullanın.");
        return this with { Plaka = plaka, Marka = marka, Model = model };
    }
}

public sealed record MusteriSatiri([property: DisplayName("Hesap no")] int Id,
    [property: DisplayName("Kullanıcı adı")] string KullaniciAdi,
    [property: DisplayName("E-posta")] string Eposta, string Durum,
    [property: DisplayName("Rezervasyon sayısı")] int RezervasyonSayisi);

public sealed record HizmetSatiri : IDuzenlenebilir
{
    [Browsable(false)] public long Id { get; init; }
    [DisplayName("Ek hizmet")] public string Ad { get; set; } = "";
    [DisplayName("Ücret (₺)")] public decimal Bedel { get; set; }
    string IDuzenlenebilir.SilmeSorusu => $"“{Ad}” adlı ek hizmet silinsin mi?";

    public HizmetSatiri() { }

    public HizmetSatiri(long id, string ad, decimal bedel) =>
        (Id, Ad, Bedel) = (id, ad, bedel);

    public HizmetSatiri Dogrula()
    {
        string giris = Ad ?? "";
        string ad = giris.Trim();
        if (ad.Length == 0 || ad.EnumerateRunes().Count() > 100 || giris.Any(char.IsControl))
            throw new HesapHatasi("Hizmet adı 1–100 karakter olmalı ve kontrol karakteri içermemeli.");
        if (Bedel is < 0 or > 9999999999.99m || decimal.Round(Bedel, 2) != Bedel)
            throw new HesapHatasi("Hizmet ücreti 0 ile 9.999.999.999,99 TL arasında ve en fazla iki ondalık basamaklı olmalı.");
        return this with { Ad = ad };
    }
}

public sealed record RezervasyonSatiri([property: DisplayName("No")] long Id,
    [property: DisplayName("Müşteri")] string Musteri, string Plaka,
    [property: DisplayName("Başlangıç")] DateOnly Baslangic,
    [property: DisplayName("Bitiş")] DateOnly Bitis,
    [property: DisplayName("Toplam (₺)")] decimal Toplam, string Durum);

public sealed record KazaSatiri([property: DisplayName("No")] long Id,
    [property: DisplayName("Rezervasyon")] long RezervasyonNo, string Plaka,
    [property: DisplayName("Müşteri")] string Musteri,
    [property: Browsable(false)] DateTimeOffset Zaman,
    [property: DisplayName("Açıklama")] string Aciklama,
    [property: DisplayName("Fotoğraf")] int FotografSayisi)
{
    [DisplayName("Olay zamanı (TR)")]
    public DateTime Tarih => Zaman.ToOffset(TimeSpan.FromHours(3)).DateTime;
}

public interface IYonetimServisi
{
    Task<AracSatiri[]> AraclarAsync(Oturum oturum, CancellationToken iptal);
    Task<MusteriSatiri[]> MusterilerAsync(Oturum oturum, CancellationToken iptal);
    Task<HizmetSatiri[]> HizmetlerAsync(Oturum oturum, CancellationToken iptal);
    Task<RezervasyonSatiri[]> RezervasyonlarAsync(Oturum oturum, CancellationToken iptal);
    Task<KazaSatiri[]> KazalarAsync(Oturum oturum, CancellationToken iptal);
    Task<byte[]> FotografAsync(Oturum oturum, long kazaId, CancellationToken iptal);
    Task<long> KaydetAsync(Oturum oturum, AracSatiri arac, CancellationToken iptal);
    Task SilAsync(Oturum oturum, long id, CancellationToken iptal);
    Task<long> HizmetKaydetAsync(Oturum oturum, HizmetSatiri hizmet, CancellationToken iptal);
    Task HizmetSilAsync(Oturum oturum, long id, CancellationToken iptal);
}
