using Kiralama.Ai;

namespace Kiralama.Tests;

public class AsistanTestleri
{
    private sealed class Model(Exception? hata = null) : IDilModeli
    {
        public List<(string Soru, string Bilgi)> Istekler { get; } = [];

        public Task<Uretim> CalistirAsync(string soru, string bilgi, CancellationToken iptal)
        {
            Istekler.Add((soru, bilgi));
            if (hata != null) throw hata;
            return Task.FromResult(new Uretim("Örnek yanıt", bilgi.Contains('\n') ? 400 : 100, 24, "stop"));
        }
    }

    [Theory]
    [InlineData("En ucuz araç hangisi?", false, "ucret")]
    [InlineData("Rezervasyonlarım nerede?", false, "kayit")]
    [InlineData("kuantum fiziği", true, null)]
    public async Task GereksizCagriYapmaz(string soru, bool acikla, string? konu)
    {
        var dil = new Model();
        var yanit = await new KiralamaAsistani(dil).SorAsync(soru, acikla, default);
        Assert.Equal(konu, yanit.Konu);
        Assert.Empty(dil.Istekler);
        Assert.Equal(0, yanit.Giris);
        Assert.Equal(0, yanit.Cikis);
    }

    [Fact]
    public async Task TekKaynakTekUretim()
    {
        var dil = new Model();
        const string soru = "Kaza fotoğrafı hangi formatta olmalı?";
        var yanit = await new KiralamaAsistani(dil).SorAsync(soru, true, default);
        Assert.Equal((soru, Veri.Oku("bilgi").Single(x => x.Konu == "hasar").Metin), Assert.Single(dil.Istekler));
        Assert.Equal("Örnek yanıt", yanit.Aciklama);
        Assert.Equal(100, yanit.Giris);
        Assert.Equal(24, yanit.Cikis);
    }
}
