using System.Net;
using System.Text.Json;
using Kiralama.Core;
using Kiralama.Data;

namespace Kiralama.Tests;

public sealed class ProfilTestleri
{
    private static Oturum Ornek(Rol rol = Rol.Kullanici) =>
        new(7, "deniz", "deniz@example.org", rol, "beklenen");

    private sealed class Taklit(HttpMethod metot, string veri, HttpStatusCode kod = HttpStatusCode.OK)
        : HttpMessageHandler
    {
        public JsonElement Govde { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
        {
            Assert.Equal("https://mtkaya.me/api/me", istek.RequestUri!.AbsoluteUri);
            Assert.Equal(metot, istek.Method);
            Assert.Equal("Bearer beklenen", istek.Headers.Authorization?.ToString());
            if (metot == HttpMethod.Get) Assert.Null(istek.Content);
            else Govde = JsonSerializer.Deserialize<JsonElement>(await istek.Content!.ReadAsStringAsync(iptal));
            return new HttpResponseMessage(kod) { Content = new StringContent(veri) };
        }
    }

    [Theory]
    [InlineData(Rol.Yonetici, "admin")]
    [InlineData(Rol.Kullanici, "user")]
    public async Task YalnizcaKendiProfiliniOkur(Rol rol, string apiRol)
    {
        var cevap = new { user = new { id = 7, username = "deniz", email = "d@example.org", role = apiRol } };
        using var http = new HttpClient(new Taklit(HttpMethod.Get, JsonSerializer.Serialize(cevap)));
        var profil = await new SiteHesapServisi(http, adres: null).OkuAsync(Ornek(rol));
        Assert.Equal(rol, profil.Rol);
        Assert.Equal("d@example.org", profil.Eposta);
        Assert.Null(http.DefaultRequestHeaders.Authorization);
    }

    [Theory]
    [InlineData(8, "user")]
    [InlineData(7, "admin")]
    public async Task FarkliKimlikVeyaRoldeOturumuKapatir(int id, string role)
    {
        var cevap = new { user = new { id, username = "ornek", email = "d@example.org", role } };
        using var http = new HttpClient(new Taklit(HttpMethod.Get, JsonSerializer.Serialize(cevap)));
        await Assert.ThrowsAsync<OturumGecersiz>(() => new SiteHesapServisi(http, adres: null).OkuAsync(Ornek()));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("yenisi123")]
    public async Task IzinliAlanlarDisindaBilgiGondermez(string? yeni)
    {
        var taklit = new Taklit(HttpMethod.Patch, """{"updated":true}""");
        using var http = new HttpClient(taklit);
        await new SiteHesapServisi(http, adres: null).GuncelleAsync(Ornek(), " adim ", " a@b.co ", " eski ", yeni);
        var govde = taklit.Govde;
        Assert.Equal(yeni == null ? 3 : 4, govde.EnumerateObject().Count());
        Assert.Equal("adim", govde.GetProperty("username").GetString());
        Assert.Equal("a@b.co", govde.GetProperty("email").GetString());
        Assert.Equal(" eski ", govde.GetProperty("currentPassword").GetString());
        if (yeni != null) Assert.Equal(yeni, govde.GetProperty("newPassword").GetString());
    }

    [Theory]
    [InlineData(401)]
    [InlineData(409)]
    [InlineData(429)]
    [InlineData(500)]
    [InlineData(200)]
    public async Task EksikVeyaHataliYanitiBasariSaymaz(int durum)
    {
        using var http = new HttpClient(new Taklit(HttpMethod.Patch, "{}", (HttpStatusCode)durum));
        await Assert.ThrowsAsync<HesapHatasi>(() =>
            new SiteHesapServisi(http, adres: null).GuncelleAsync(Ornek(), "adim", "a@b.co", "mevcut"));
    }

    [Fact]
    public async Task SuresiBitenOturumuAyirtEder()
    {
        using var http = new HttpClient(new Taklit(HttpMethod.Patch, "{}", HttpStatusCode.Forbidden));
        await Assert.ThrowsAsync<OturumGecersiz>(() =>
            new SiteHesapServisi(http, adres: null).GuncelleAsync(Ornek(), "adim", "a@b.co", "mevcut"));
    }

    [Fact]
    public void UzunluguUtf8BaytiOlarakDenetler()
    {
        HesapKurallari.YeniSifreyiDogrula(new string('ü', 36));
        Assert.Throws<HesapHatasi>(() => HesapKurallari.YeniSifreyiDogrula(new string('ü', 37)));
        Assert.Throws<HesapHatasi>(() => HesapKurallari.YeniSifreyiDogrula("        "));
    }
}
