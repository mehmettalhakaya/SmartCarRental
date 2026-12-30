using System.Net;
using System.Text.Json;
using Kiralama.Ai;
using Kiralama.Core;
using Kiralama.Data;

namespace Kiralama.Tests;

public sealed class YonetimTestleri
{
    private static readonly Oturum Admin = new(7, "deniz", "deniz@example.org", Rol.Yonetici, "test");
    private static readonly AracSatiri Arac = new()
        { Plaka = "34 abc 56", Marka = "Örnek", Model = "A", GunlukBedel = 1500.25m };

    private sealed class Sunucu(string yanit, HttpStatusCode kod = HttpStatusCode.OK) : HttpMessageHandler
    {
        public string? Yol { get; private set; }
        public string? Govde { get; private set; }
        public HttpContent? Icerik { get; init; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken token)
        {
            Assert.Equal("https", req.RequestUri!.Scheme);
            Assert.Equal("mtkaya.me", req.RequestUri.Host);
            Assert.Equal("Bearer test", req.Headers.Authorization?.ToString());
            Yol = $"{req.Method} {req.RequestUri.AbsolutePath}";
            Govde = req.Content == null ? null : await req.Content.ReadAsStringAsync(token);
            return new HttpResponseMessage(kod) { Content = Icerik ?? new StringContent(yanit) };
        }
    }

    [Theory]
    [InlineData("En pahalı araç hangisi?", false, true)]
    [InlineData("En ucuz araç hangisi?", true, false)]
    [InlineData("En pahalı ve en ucuz araçları göster", true, true)]
    public async Task AsistanFilodaIstenenFiyatiVeEsitModelleriGosterir(string soru, bool ucuz, bool pahali)
    {
        var site = new Sunucu("""
            [{"id":1,"marka":"Volkswagen","model":"Passat","gunlukBedel":"2700.50"},
             {"id":2,"marka":"Fiat","model":"Egea","gunlukBedel":"200.00"},
             {"id":3,"marka":"Hyundai","model":"Tucson","gunlukBedel":"2700.50"},
             {"id":4,"marka":"Toyota","model":"Corolla","gunlukBedel":"1825.50"}]
            """);
        using var http = new HttpClient(site);
        var yanit = await new KiralamaAsistani().SorAsync(soru, true, default);
        var ozet = await KiralamaOzeti.YoneticiAsync(Admin, new SiteHesapServisi(http, adres: null),
            yanit.Konu!, default, yanit.Tercih);
        Assert.Equal("GET /api/rental/admin/vehicles", site.Yol);
        Assert.Equal(ucuz, ozet.Contains("Fiat Egea"));
        Assert.Equal(ucuz, ozet.Contains($"{200m:N2} TL"));
        Assert.Equal(pahali, ozet.Contains("Volkswagen Passat"));
        Assert.Equal(pahali, ozet.Contains("Hyundai Tucson"));
        Assert.Equal(pahali, ozet.Contains($"{2700.50m:N2} TL"));
        Assert.DoesNotContain("Toyota", ozet);
    }

    [Fact]
    public async Task BosFilodaKarsilastirmaYapilmaz()
    {
        using var http = new HttpClient(new Sunucu("[]"));
        var ozet = await KiralamaOzeti.YoneticiAsync(Admin, new SiteHesapServisi(http, adres: null),
            "ucret", default, FiyatTercihi.EnPahali);
        Assert.Equal("Filoda araç yok.", ozet);
    }

    [Fact]
    public async Task YetkisizRolAgIstegiYapamaz()
    {
        var sunucu = new Sunucu("[]");
        using var http = new HttpClient(sunucu);
        var servis = new SiteHesapServisi(http, adres: null);
        var normal = new Oturum(1, "test", "test@example.org", Rol.Kullanici, "test");
        await Assert.ThrowsAsync<OturumGecersiz>(() => servis.AraclarAsync(normal, default));
        await Assert.ThrowsAsync<OturumGecersiz>(() => servis.KaydetAsync(normal, Arac, default));
        await Assert.ThrowsAsync<OturumGecersiz>(() => servis.SilAsync(normal, 1, default));
        await Assert.ThrowsAsync<OturumGecersiz>(() => servis.HizmetlerAsync(normal, default));
        await Assert.ThrowsAsync<OturumGecersiz>(() => servis.HizmetKaydetAsync(normal, new(0, "Koltuk", 0), default));
        await Assert.ThrowsAsync<OturumGecersiz>(() => servis.HizmetSilAsync(normal, 1, default));
        await Assert.ThrowsAsync<OturumGecersiz>(() => servis.FotografAsync(normal, 1, default));
        Assert.Null(sunucu.Yol);
    }

    private sealed class UzunluguBilinmeyenAkis(byte[] veri) : MemoryStream(veri)
    {
        public override bool CanSeek => false;
    }

    private static Sunucu FotografSunucusu(byte[] veri, bool uzunlukBiliniyor = true)
    {
        HttpContent icerik = uzunlukBiliniyor
            ? new ByteArrayContent(veri) : new StreamContent(new UzunluguBilinmeyenAkis(veri));
        icerik.Headers.ContentType = new("image/jpeg");
        return new Sunucu("") { Icerik = icerik };
    }

    [Fact]
    public async Task FotografBesMiBSinirindaBaytOlarakOkunur()
    {
        byte[] veri = new byte[5 * 1024 * 1024];
        veri[0] = 0xff;
        veri[1] = 0xd8;
        veri[2] = 0xff;
        var sunucu = FotografSunucusu(veri);
        using var http = new HttpClient(sunucu);
        var sonuc = await new SiteHesapServisi(http, adres: null).FotografAsync(Admin, 17, default);
        Assert.Equal("GET /api/rental/admin/accidents/17/photo", sunucu.Yol);
        Assert.Equal(veri, sonuc);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task FotografBesMiBiAsarsaIndirmeReddedilir(bool uzunlukBiliniyor)
    {
        var sunucu = FotografSunucusu(new byte[5 * 1024 * 1024 + 1], uzunlukBiliniyor);
        Assert.Equal(uzunlukBiliniyor, sunucu.Icerik!.Headers.ContentLength.HasValue);
        using var http = new HttpClient(sunucu);
        var hata = await Assert.ThrowsAsync<HesapHatasi>(() =>
            new SiteHesapServisi(http, adres: null).FotografAsync(Admin, 1, default));
        Assert.Contains("5 MiB", hata.Message);
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.Unauthorized)]
    public async Task FotografYetkisiReddedilirseOturumKapanir(HttpStatusCode kod)
    {
        using var http = new HttpClient(new Sunucu("", kod));
        await Assert.ThrowsAsync<OturumGecersiz>(() => new SiteHesapServisi(http, adres: null).FotografAsync(Admin, 1, default));
    }

    [Fact]
    public async Task EksikFotografVeGecersizKimlikAyirtEdilir()
    {
        var sunucu = new Sunucu("", HttpStatusCode.NotFound);
        using var http = new HttpClient(sunucu);
        var servis = new SiteHesapServisi(http, adres: null);
        foreach (var id in new long[] { -1, 0 })
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => servis.FotografAsync(Admin, id, default));
        Assert.Null(sunucu.Yol);
        var hata = await Assert.ThrowsAsync<HesapHatasi>(() => servis.FotografAsync(Admin, 1, default));
        Assert.Contains("Fotoğraf bulunamadı", hata.Message);
    }

    [Fact]
    public async Task FotografYerineMetinVeyaBozukBaslikKabulEdilmez()
    {
        foreach (var sunucu in new[] { new Sunucu("metin"), FotografSunucusu([]), FotografSunucusu([1, 2, 3]) })
        {
            using var http = new HttpClient(sunucu);
            await Assert.ThrowsAsync<HesapHatasi>(() => new SiteHesapServisi(http, adres: null).FotografAsync(Admin, 1, default));
        }
    }

    [Fact]
    public async Task HizmetListesiDuzenlenebilirVeKuruslariKorur()
    {
        var sunucu = new Sunucu("""[{"id":5,"ad":"Koltuk","bedel":"100.25"}]""");
        using var http = new HttpClient(sunucu);
        var satir = Assert.Single(await new SiteHesapServisi(http, adres: null).HizmetlerAsync(Admin, default));
        Assert.Equal("GET /api/rental/admin/services", sunucu.Yol);
        Assert.Equal(5, satir.Id);
        Assert.Equal(100.25m, satir.Bedel);
        var taslak = satir with { };
        taslak.Ad = "Ek sürücü";
        taslak.Bedel = 120m;
        Assert.Equal("Koltuk", satir.Ad);
        Assert.Contains("Ek sürücü", ((IDuzenlenebilir)taslak).SilmeSorusu);
    }

    [Fact]
    public async Task HizmetKaydiEklemeGuncellemeVeSilmeYollariniKullanir()
    {
        var sunucu = new Sunucu("""{"id":17}""");
        using var http = new HttpClient(sunucu);
        var servis = new SiteHesapServisi(http, adres: null);
        var hizmet = new HizmetSatiri { Ad = "  Çocuk koltuğu  ", Bedel = 0 };
        Assert.Equal(17, await servis.HizmetKaydetAsync(Admin, hizmet, default));
        Assert.Equal("POST /api/rental/admin/services", sunucu.Yol);
        var veri = JsonSerializer.Deserialize<JsonElement>(sunucu.Govde!);
        Assert.Equal("Çocuk koltuğu", veri.GetProperty("ad").GetString());
        Assert.Equal(0m, veri.GetProperty("bedel").GetDecimal());
        Assert.False(veri.TryGetProperty("id", out _));
        var guncel = hizmet with { Id = 17, Ad = new string('Ü', 100), Bedel = 9999999999.99m };
        Assert.Equal(17, await servis.HizmetKaydetAsync(Admin, guncel, default));
        Assert.Equal("PUT /api/rental/admin/services/17", sunucu.Yol);
        veri = JsonSerializer.Deserialize<JsonElement>(sunucu.Govde!);
        Assert.Equal(guncel.Ad, veri.GetProperty("ad").GetString());
        Assert.Equal(guncel.Bedel, veri.GetProperty("bedel").GetDecimal());
        await servis.HizmetSilAsync(Admin, 17, default);
        Assert.Equal("DELETE /api/rental/admin/services/17", sunucu.Yol);
        Assert.Null(sunucu.Govde);
    }

    [Fact]
    public async Task GecersizHizmetAgIstegiYapmaz()
    {
        var sunucu = new Sunucu("{}");
        using var http = new HttpClient(sunucu);
        var servis = new SiteHesapServisi(http, adres: null);
        foreach (string ad in new[] { "", "  ", new string('a', 101), "A\nB", "\tAd", "Ad\u007f" })
            await Assert.ThrowsAsync<HesapHatasi>(() => servis.HizmetKaydetAsync(Admin, new(0, ad, 5), default));
        foreach (decimal bedel in new[] { -1m, 0.001m, 10000000000m })
            await Assert.ThrowsAsync<HesapHatasi>(() => servis.HizmetKaydetAsync(Admin, new(5, "Koltuk", bedel), default));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => servis.HizmetSilAsync(Admin, 0, default));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            servis.HizmetKaydetAsync(Admin, new(-1, "Koltuk", 5), default));
        Assert.Null(sunucu.Yol);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, "hizmet adını")]
    [InlineData(HttpStatusCode.Conflict, "hizmet adı zaten kayıtlı")]
    [InlineData(HttpStatusCode.NotFound, "bulunamadı")]
    public async Task HizmetHatasiAracaAitMesajGostermez(HttpStatusCode kod, string mesaj)
    {
        using var http = new HttpClient(new Sunucu("{}", kod));
        var servis = new SiteHesapServisi(http, adres: null);
        var hata = await Assert.ThrowsAsync<HesapHatasi>(() =>
            servis.HizmetKaydetAsync(Admin, new(8, "Koltuk", 5), default));
        Assert.Contains(mesaj, hata.Message);
    }

    [Fact]
    public async Task KullanilanHizmetSilinemez()
    {
        using var http = new HttpClient(new Sunucu("{}", HttpStatusCode.Conflict));
        var hata = await Assert.ThrowsAsync<HesapHatasi>(() => new SiteHesapServisi(http, adres: null).HizmetSilAsync(Admin, 7, default));
        Assert.Contains("Rezervasyonda kullanılan ek hizmet silinemez", hata.Message);
    }

    [Fact]
    public async Task HizmetYanitindaFarkliKimlikReddedilir()
    {
        using var http = new HttpClient(new Sunucu("""{"id":2}"""));
        var servis = new SiteHesapServisi(http, adres: null);
        await Assert.ThrowsAsync<HesapHatasi>(() => servis.HizmetKaydetAsync(Admin, new(7, "Koltuk", 0), default));
        await Assert.ThrowsAsync<HesapHatasi>(() => servis.HizmetSilAsync(Admin, 7, default));
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.Unauthorized)]
    public async Task YetkiKaybiOturumuKapatir(HttpStatusCode kod)
    {
        using var http = new HttpClient(new Sunucu("{}", kod));
        await Assert.ThrowsAsync<OturumGecersiz>(() => new SiteHesapServisi(http, adres: null).MusterilerAsync(Admin, default));
    }

    [Fact]
    public async Task KaydetmeKimligeGoreMetotSecer()
    {
        var sunucu = new Sunucu("""{"id":17}""");
        using var http = new HttpClient(sunucu);
        var servis = new SiteHesapServisi(http, adres: null);
        Assert.Equal(17, await servis.KaydetAsync(Admin, Arac, default));
        Assert.Equal("POST /api/rental/admin/vehicles", sunucu.Yol);
        var veri = JsonSerializer.Deserialize<JsonElement>(sunucu.Govde!);
        Assert.Equal("34ABC56", veri.GetProperty("plaka").GetString());
        Assert.Equal(1500.25m, veri.GetProperty("gunlukBedel").GetDecimal());
        await servis.KaydetAsync(Admin, Arac with { Id = 17 }, default);
        Assert.Equal("PUT /api/rental/admin/vehicles/17", sunucu.Yol);
        await servis.SilAsync(Admin, 17, default);
        Assert.Equal("DELETE /api/rental/admin/vehicles/17", sunucu.Yol);
        Assert.Null(sunucu.Govde);
    }

    [Fact]
    public async Task MySqlFiyatVeTarihleriKayipsizOkunur()
    {
        var sunucu = new Sunucu("""
            [{"id":1,"musteri":"Örnek","plaka":"34ABC56","baslangic":"2026-03-01",
              "bitis":"2026-03-03","toplam":"3125.75","durum":"Onaylı"}]
            """);
        using var http = new HttpClient(sunucu);
        var r = Assert.Single(await new SiteHesapServisi(http, adres: null).RezervasyonlarAsync(Admin, default));
        Assert.Equal(new DateOnly(2026, 3, 1), r.Baslangic);
        Assert.Equal(3125.75m, r.Toplam);
        Assert.Equal("GET /api/rental/admin/reservations", sunucu.Yol);
    }

    [Fact]
    public async Task KazaSaatiGunDegisiminiHesaplar()
    {
        using var http = new HttpClient(new Sunucu("""
            [{"id":1,"rezervasyonNo":2,"plaka":"34ABC56","musteri":"Örnek",
              "zaman":"2026-12-25T22:15:00Z","aciklama":"Çizik","fotografSayisi":2}]
            """));
        var kaza = Assert.Single(await new SiteHesapServisi(http, adres: null).KazalarAsync(Admin, default));
        Assert.Equal(new DateTime(2026, 12, 26, 1, 15, 0), kaza.Tarih);
        Assert.Equal(2, kaza.FotografSayisi);
    }

    [Fact]
    public async Task BagliAracSilinemez()
    {
        using var http = new HttpClient(new Sunucu("{}", HttpStatusCode.Conflict));
        var hata = await Assert.ThrowsAsync<HesapHatasi>(() => new SiteHesapServisi(http, adres: null).SilAsync(Admin, 7, default));
        Assert.Contains("Rezervasyon", hata.Message);
    }

    [Fact]
    public void GecersizGirdilerKaydedilmez()
    {
        foreach (var ucret in new[] { -1m, 0m, 0.001m, 10000000000m })
            Assert.Throws<HesapHatasi>(() => (Arac with { GunlukBedel = ucret }).Dogrula());
        Assert.Throws<HesapHatasi>(() => (Arac with { Marka = " " }).Dogrula());
        Assert.Throws<HesapHatasi>(() => (Arac with { Plaka = "?" }).Dogrula());
    }
}
