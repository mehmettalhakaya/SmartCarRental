using System.Net;
using System.Text.Json;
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

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken token)
        {
            Assert.Equal("https", req.RequestUri!.Scheme);
            Assert.Equal("mtkaya.me", req.RequestUri.Host);
            Assert.Equal("Bearer test", req.Headers.Authorization?.ToString());
            Yol = $"{req.Method} {req.RequestUri.AbsolutePath}";
            Govde = req.Content == null ? null : await req.Content.ReadAsStringAsync(token);
            return new HttpResponseMessage(kod) { Content = new StringContent(yanit) };
        }
    }

    [Fact]
    public async Task YetkisizRolAgIstegiYapamaz()
    {
        var sunucu = new Sunucu("[]");
        using var http = new HttpClient(sunucu);
        var servis = new SiteHesapServisi(http);
        var normal = new Oturum(1, "test", "test@example.org", Rol.Kullanici, "test");
        await Assert.ThrowsAsync<OturumGecersiz>(() => servis.AraclarAsync(normal, default));
        await Assert.ThrowsAsync<OturumGecersiz>(() => servis.KaydetAsync(normal, Arac, default));
        await Assert.ThrowsAsync<OturumGecersiz>(() => servis.SilAsync(normal, 1, default));
        Assert.Null(sunucu.Yol);
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.Unauthorized)]
    public async Task YetkiKaybiOturumuKapatir(HttpStatusCode kod)
    {
        using var http = new HttpClient(new Sunucu("{}", kod));
        await Assert.ThrowsAsync<OturumGecersiz>(() => new SiteHesapServisi(http).MusterilerAsync(Admin, default));
    }

    [Fact]
    public async Task KaydetmeKimligeGoreMetotSecer()
    {
        var sunucu = new Sunucu("""{"id":17}""");
        using var http = new HttpClient(sunucu);
        var servis = new SiteHesapServisi(http);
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
        var r = Assert.Single(await new SiteHesapServisi(http).RezervasyonlarAsync(Admin, default));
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
        var kaza = Assert.Single(await new SiteHesapServisi(http).KazalarAsync(Admin, default));
        Assert.Equal(new DateTime(2026, 12, 26, 1, 15, 0), kaza.Tarih);
        Assert.Equal(2, kaza.FotografSayisi);
    }

    [Fact]
    public async Task BagliAracSilinemez()
    {
        using var http = new HttpClient(new Sunucu("{}", HttpStatusCode.Conflict));
        var hata = await Assert.ThrowsAsync<HesapHatasi>(() => new SiteHesapServisi(http).SilAsync(Admin, 7, default));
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
