using Kiralama.Core;
using Kiralama.Data;

namespace Kiralama.Tests;

public sealed partial class SiteTestleri
{
    [Fact]
    public async Task KayitSitedekiAyniHesabiDondurur()
    {
        var taklit = new Taklit("register", Cevap("user"), System.Net.HttpStatusCode.Created);
        using var http = new HttpClient(taklit);
        var sonuc = await new SiteHesapServisi(http, adres: null).KaydolAsync("ornek", "ornek@example.org", "deneme123");
        Assert.Equal(5, sonuc.Id);
        Assert.Equal(sonuc.Eposta, taklit.Govde.GetProperty("email").GetString());
        Assert.Equal(sonuc.KullaniciAdi, taklit.Govde.GetProperty("username").GetString());
    }

    [Theory]
    [InlineData("a!", "a@b.c", "12345678")]
    [InlineData("ornek", "a@", "12345678")]
    [InlineData("ornek", "a@b.c", "1234567")]
    public void HataliKaydiReddeder(string ad, string posta, string sifre) =>
        Assert.Throws<HesapHatasi>(() => HesapKurallari.KaydiDogrula(ad, posta, sifre));

    [Fact]
    public async Task SifirlamaYalnizcaKimlikGonderir()
    {
        var taklit = new Taklit("forgot-password", """{"message":"ok"}""");
        using var http = new HttpClient(taklit);
        await new SiteHesapServisi(http, adres: null).SifirlaAsync("ornek");
        Assert.Single(taklit.Govde.EnumerateObject());
        Assert.Equal("ornek", taklit.Govde.GetProperty("login").GetString());
    }
}
