using System.Net;
using System.Text.Json;
using Kiralama.Core;
using Kiralama.Data;

namespace Kiralama.Tests;

public sealed partial class SiteTestleri
{
    private sealed class Taklit(string yol, string yanit, HttpStatusCode kod = HttpStatusCode.OK)
        : HttpMessageHandler
    {
        public JsonElement Govde { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
        {
            Assert.Equal(HttpMethod.Post, istek.Method);
            Assert.Equal("https://mtkaya.me/api/" + yol, istek.RequestUri!.AbsoluteUri);
            Govde = JsonSerializer.Deserialize<JsonElement>(await istek.Content!.ReadAsStringAsync(iptal));
            return new HttpResponseMessage(kod) { Content = new StringContent(yanit) };
        }
    }

    private static string Cevap(string role) => JsonSerializer.Serialize(new
    {
        token = "TEST",
        user = new { id = 5, username = "ornek", email = "ornek@example.org", role }
    });

    [Theory]
    [InlineData("user", Rol.Kullanici)]
    [InlineData("admin", Rol.Yonetici)]
    public async Task SiteRolunuKullanir(string rol, Rol beklenen)
    {
        var taklit = new Taklit("login", Cevap(rol));
        using var http = new HttpClient(taklit);
        var sonuc = await new SiteHesapServisi(http, adres: null).GirisAsync(" ornek ", " test ");
        Assert.Equal(beklenen, sonuc.Rol);
        Assert.Equal("ornek", taklit.Govde.GetProperty("login").GetString());
        Assert.Equal(" test ", taklit.Govde.GetProperty("password").GetString());
    }

    [Theory]
    [InlineData(401)]
    [InlineData(429)]
    [InlineData(200)]
    public async Task GecersizYanitYetkiVermez(int kod)
    {
        using var http = new HttpClient(new Taklit("login", Cevap("unknown"), (HttpStatusCode)kod));
        await Assert.ThrowsAsync<HesapHatasi>(() => new SiteHesapServisi(http, adres: null).GirisAsync("ornek", "test"));
    }
}
