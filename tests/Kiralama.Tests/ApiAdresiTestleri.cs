using Kiralama.Core;
using Kiralama.Data;

namespace Kiralama.Tests;

public sealed class ApiAdresiTestleri
{
    [Fact]
    public void AcikAdresIstemcininHedefiniBelirler()
    {
        using var http = new HttpClient();
        var servis = new SiteHesapServisi(http, "http://localhost:5138/api");
        Assert.True(servis.Yerel);
        Assert.Equal("localhost", servis.SunucuAdi);
    }

    [Theory]
    [InlineData(null, "https://mtkaya.me/api/")]
    [InlineData("http://127.0.0.1:5138/api", "http://127.0.0.1:5138/api/")]
    [InlineData("http://localhost:5000/api/", "http://localhost:5000/api/")]
    [InlineData("https://ornek.test/demo/api", "https://ornek.test/demo/api/")]
    public void ApiYoluKorunur(string? adres, string beklenen) =>
        Assert.Equal(beklenen, SiteHesapServisi.ApiAdresi(adres).AbsoluteUri);

    [Theory]
    [InlineData("api/")]
    [InlineData("http://mtkaya.me/api/")]
    [InlineData("http://localhost.ornek.test/api")]
    [InlineData("http://127.0.0.2/api")]
    [InlineData("http://[::1]/api/")]
    [InlineData("file:///api/")]
    [InlineData("ftp://localhost/api")]
    [InlineData("https://kisi@ornek.test/")]
    [InlineData("https://ornek.test/api?x=1")]
    [InlineData("https://ornek.test/api#x")]
    [InlineData("http://localhost:0/")]
    public void GecersizAdresteCanliyaDonulmez(string adres) =>
        Assert.Throws<HesapHatasi>(() => SiteHesapServisi.ApiAdresi(adres));
}
