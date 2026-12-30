using System.Net;
using System.Text.Json;
using Kiralama.Ai;
using Kiralama.Core;
using Kiralama.Data;

namespace Kiralama.Tests;

public sealed class KiralamaTestleri
{
    private static readonly Oturum Kisi = new(8, "deniz", "deniz@example.org", Rol.Kullanici, "deneme");
    private static readonly DateOnly Tarih = new(2030, 5, 1);
    private static readonly KiralamaAraligi Aralik = new(Tarih, Tarih.AddDays(3));
    private static readonly AracSatiri Arac = new() { Id = 7, GunlukBedel = 100.25m };

    [Fact]
    public async Task AsistanSecimiGuncelFiyatlaTekrarHesaplar()
    {
        var site = new Ornek("""
            {"araclar":[{"id":1,"marka":"Fiat","plaka":"06SCR102","model":"Egea","gunlukBedel":"123.45"}],
             "hizmetler":[{"id":2,"ad":"Ek sürücü","bedel":"56.78"}]}
            """);
        using var http = new HttpClient(site);
        var eski = new KiralamaTalebi(1, Aralik.Alis, Aralik.Iade, [2], 1m);
        var ozet = await KiralamaOzeti.KullaniciAsync(Kisi, new SiteHesapServisi(http, adres: null), Aralik, eski, "ucret", default);
        Assert.Contains($"{427.13m:N2} TL", ozet);
        Assert.Contains($"{370.35m:N2} TL", ozet);
        Assert.DoesNotContain("06SCR102", ozet);
        Assert.DoesNotContain(Kisi.ErisimBelirteci, ozet);
        Assert.StartsWith("GET ", site.Yol);
    }

    [Fact]
    public async Task AsistanYetkiDisiVeyaGereksizSorguYapmaz()
    {
        var site = new Ornek("");
        using var http = new HttpClient(site);
        var servis = new SiteHesapServisi(http, adres: null);
        await Assert.ThrowsAsync<HesapHatasi>(() => KiralamaOzeti.YoneticiAsync(Kisi, servis, "kayit", default));
        Assert.Empty(await KiralamaOzeti.KullaniciAsync(Kisi, servis, Aralik, null, "sifre", default));
        Assert.Null(site.Yol);
    }

    [Theory]
    [InlineData("En pahalı araç hangisi?", "Volkswagen Passat", "Fiat Egea", 2700)]
    [InlineData("En ucuz araç hangisi?", "Fiat Egea", "Volkswagen Passat", 200)]
    public async Task AsistanMusaitAraclariSecimdenBagimsizKarsilastirir(
        string soru, string beklenen, string diger, int gunluk)
    {
        using var http = new HttpClient(new Ornek("""
            {"araclar":[{"id":1,"marka":"Fiat","model":"Egea","gunlukBedel":"200.00"},
                        {"id":2,"marka":"Volkswagen","model":"Passat","gunlukBedel":"2700.00"}],
             "hizmetler":[{"id":5,"ad":"Ek sürücü","bedel":"123.00"}]}
            """));
        var secim = new KiralamaTalebi(1, Aralik.Alis, Aralik.Iade, [5], 723m);
        var yanit = await new KiralamaAsistani().SorAsync(soru, false, default);
        var ozet = await KiralamaOzeti.KullaniciAsync(Kisi, new SiteHesapServisi(http, adres: null),
            Aralik, secim, yanit.Konu!, default, yanit.Tercih);
        Assert.Contains(beklenen, ozet);
        Assert.Contains($"Günlük {gunluk:N2} TL", ozet);
        Assert.Contains($"3 günlük toplam {gunluk * 3:N2} TL", ozet);
        Assert.DoesNotContain(diger, ozet);
        Assert.DoesNotContain("Seçiminiz", ozet);
    }

    [Fact]
    public async Task GenelMusaitlikSorusuTekAracOnermekYerineFiyatAraliginiGosterir()
    {
        using var http = new HttpClient(new Ornek("""
            {"araclar":[{"id":1,"marka":"Fiat","model":"Egea","gunlukBedel":"200.00"},
                        {"id":2,"marka":"Volkswagen","model":"Passat","gunlukBedel":"2700.00"}],
             "hizmetler":[]}
            """));
        var ozet = await KiralamaOzeti.KullaniciAsync(Kisi, new SiteHesapServisi(http, adres: null),
            Aralik, null, "musaitlik", default);
        Assert.Contains($"{600m:N2} – {8100m:N2} TL", ozet);
        Assert.DoesNotContain("Fiat", ozet);
    }

    [Fact]
    public async Task AsistanAramaYoksaVeyaAracKalmadiysaFiyatVermez()
    {
        var site = new Ornek("""{"araclar":[],"hizmetler":[]}""");
        using var http = new HttpClient(site);
        var servis = new SiteHesapServisi(http, adres: null);
        Task<string> Sorgula(KiralamaAraligi? tarih) => KiralamaOzeti.KullaniciAsync(
            Kisi, servis, tarih, null, "ucret", default, FiyatTercihi.EnPahali);
        Assert.Contains("Araç bul", await Sorgula(null));
        Assert.Null(site.Yol);
        Assert.Contains("Müsait araç yok", await Sorgula(Aralik));
    }

    private sealed class Ornek(string icerik, HttpStatusCode kod = HttpStatusCode.OK) : HttpMessageHandler
    {
        public string? Yol { get; private set; }
        public byte[]? Veri { get; private set; }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
        {
            Assert.Equal("Bearer deneme", istek.Headers.Authorization?.ToString());
            Assert.StartsWith("https://mtkaya.me/api/rental/me/", istek.RequestUri!.AbsoluteUri);
            Yol = istek.Method + " " + istek.RequestUri.PathAndQuery;
            if (istek.Content != null) Veri = await istek.Content.ReadAsByteArrayAsync(iptal);
            return new HttpResponseMessage(kod) { Content = new StringContent(icerik) };
        }
    }

    [Fact]
    public async Task AramaTarihleriVeKuruslarKorunur()
    {
        var site = new Ornek("""
            {"araclar":[{"id":1,"marka":"Fiat","plaka":"06SCR102","model":"Egea","gunlukBedel":"123.45"}],
             "hizmetler":[{"id":2,"ad":"Ek sürücü","bedel":"56.78"}]}
            """);
        using var http = new HttpClient(site);
        var sonuc = await new SiteHesapServisi(http, adres: null).AraAsync(Kisi, Aralik, default);
        Assert.Equal("GET /api/rental/me/available?alis=2030-05-01&iade=2030-05-04", site.Yol);
        Assert.Equal(123.45m, Assert.Single(sonuc.Araclar).GunlukBedel);
        Assert.Equal(56.78m, Assert.Single(sonuc.Hizmetler).Bedel);
    }

    [Fact]
    public async Task EkHizmetlerBirKezEklenirVeKimlikGonderilmez()
    {
        var site = new Ornek("""{"id":13}""", HttpStatusCode.Created);
        using var http = new HttpClient(site);
        var talep = KiralamaTalebi.Hazirla(Arac, Aralik, [new(2, "Ek sürücü", 150), new(3, "Koltuk", 100)]);
        Assert.Equal(550.75m, talep.Toplam);
        Assert.Equal(13, await new SiteHesapServisi(http, adres: null).KiralaAsync(Kisi, talep, default));
        Assert.Equal("POST /api/rental/me/bookings", site.Yol);
        var veri = JsonSerializer.Deserialize<JsonElement>(site.Veri);
        Assert.Equal(550.75m, veri.GetProperty("toplam").GetDecimal());
        Assert.Equal(2, veri.GetProperty("hizmetler").GetArrayLength());
        Assert.False(veri.TryGetProperty("musteriId", out _));
    }

    [Fact]
    public async Task HasarTurkiyeSaatindenUtcVeFotografBaytlarinaDonusur()
    {
        var site = new Ornek("""{"id":42}""");
        using var http = new HttpClient(site);
        byte[] foto = [0, 10, 255];
        var sonuc = await new SiteHesapServisi(http, adres: null).HasarAsync(Kisi, 13, new(2025, 5, 4, 1, 2, 3),
            "Sağ kapıda çizik", foto, default);
        Assert.Equal(42, sonuc);
        Assert.Equal("POST /api/rental/me/bookings/13/damage", site.Yol);
        var veri = site.Veri!;
        int ayir = Array.IndexOf(veri, (byte)10);
        var bilgi = JsonSerializer.Deserialize<JsonElement>(veri[..ayir]);
        Assert.Equal("2025-05-03T22:02:03Z", bilgi.GetProperty("zaman").GetString());
        Assert.Equal("Sağ kapıda çizik", bilgi.GetProperty("aciklama").GetString());
        Assert.Equal(foto, veri[(ayir + 1)..]);
    }

    [Fact]
    public async Task GecersizFotografSunucuyaGitmez()
    {
        var site = new Ornek("{}");
        using var http = new HttpClient(site);
        foreach (int boyut in new[] { 0, 5242881 })
            await Assert.ThrowsAsync<HesapHatasi>(() => new SiteHesapServisi(http, adres: null)
                .HasarAsync(Kisi, 2, Turkiye.Simdi, "Hasar", new byte[boyut], default));
        Assert.Null(site.Yol);
    }

    [Theory]
    [InlineData("busy", "doldu")]
    [InlineData("price", "Fiyat")]
    public async Task SonAndaDegisenKayitAciklanir(string kod, string mesaj)
    {
        var site = new Ornek(JsonSerializer.Serialize(new { code = kod }), HttpStatusCode.Conflict);
        using var http = new HttpClient(site);
        var hata = await Assert.ThrowsAsync<HesapHatasi>(() => new SiteHesapServisi(http, adres: null)
            .KiralaAsync(Kisi, KiralamaTalebi.Hazirla(Arac, Aralik, []), default));
        Assert.Contains(mesaj, hata.Message);
    }

    [Fact]
    public async Task IptaldeYanitKimligiEslesmeli()
    {
        var site = new Ornek("""{"id":999}""");
        using var http = new HttpClient(site);
        await Assert.ThrowsAsync<HesapHatasi>(() => new SiteHesapServisi(http, adres: null).IptalAsync(Kisi, 21, default));
        Assert.Equal("POST /api/rental/me/bookings/21/cancel", site.Yol);
    }

    [Fact]
    public async Task YoneticiMusteriOlarakIslemYapamaz()
    {
        var site = new Ornek("[]");
        using var http = new HttpClient(site);
        var admin = new Oturum(10, "admin", "admin@example.org", Rol.Yonetici, "test");
        await Assert.ThrowsAsync<OturumGecersiz>(() => new SiteHesapServisi(http, adres: null).GecmisAsync(admin, default));
        Assert.Null(site.Yol);
    }
}
