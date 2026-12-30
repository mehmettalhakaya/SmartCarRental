using Kiralama.Ai;
using Kiralama.Core;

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

    [Fact]
    public async Task CevrimdisiIkenKaynakKalirSayacUydurulmaz()
    {
        var yanit = await new KiralamaAsistani(new Model(new HttpRequestException()))
            .SorAsync("Kaza yaptım", true, default);
        Assert.Contains("JPEG", yanit.Kaynak);
        Assert.Null(yanit.Aciklama);
        Assert.Null(yanit.Giris);
        Assert.Null(yanit.Cikis);
    }

    [Fact]
    public async Task DurdurmaHatayaDonusmez()
    {
        var dil = new Model();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new KiralamaAsistani(dil).SorAsync("Kaza yaptım", true, new CancellationToken(true)));
        Assert.Empty(dil.Istekler);
    }

    [Fact]
    public async Task DeneyHerKonudaDortSoruVeDengeliSiraKullanir()
    {
        var dil = new Model();
        var deney = await new KiralamaAsistani(dil).OlcAsync(null, default);
        Assert.Equal(56, dil.Istekler.Count);
        Assert.Equal(28, dil.Istekler.Select(x => x.Soru).Distinct().Count());
        Assert.Equal(14, dil.Istekler.Chunk(2).Count(c => c[0].Bilgi.Contains('\n')));
        foreach (var cift in dil.Istekler.Chunk(2))
        {
            Assert.Equal(cift[0].Soru, cift[1].Soru);
            var tam = cift.Single(x => x.Bilgi.Contains('\n'));
            var kisa = cift.Single(x => !x.Bilgi.Contains('\n'));
            Assert.Contains(kisa.Bilgi, tam.Bilgi);
        }
        Assert.Equal(7, deney.KonuToplamlari.Count());
        Assert.All(deney.KonuToplamlari, x => Assert.Equal(1600, x.Tam));
        Assert.Equal(11200, deney.Once);
        Assert.Equal(2800, deney.Sonra);
        Assert.Equal(0.75, deney.Tasarruf);
    }

    [Fact]
    public void TestKumesiEgitimVeGelistirmedenAyridir()
    {
        var sorular = Veri.Oku("test").Select(x => x.Metin).ToArray();
        Assert.Equal(32, sorular.Distinct().Count());
        Assert.Empty(Veri.Oku("egitim").Concat(Veri.Oku("sinama")).Select(x => x.Metin).Intersect(sorular));
        var test = new KiralamaAsistani().Sina();
        Assert.Equal(sorular.Length, test.Toplam);
        Assert.True(test.Oran >= 0.8);
        Assert.Equal(28, Deney.Referans().Satirlar.Length);
        Assert.Equal(7, Deney.Referans().KonuToplamlari.Count());
    }

    [Theory]
    [InlineData("En ucuz araç hangisi?", false, "ucret")]
    [InlineData("En pahalı araç hangisi?", false, "ucret")]
    [InlineData("En pahalı araç hangisi?", true, "ucret")] // Fiyat kaynağı bağlanmadığında tahmin istenmez.
    [InlineData("En ucuz cep telefonunu bul", true, null)]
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

    [Theory]
    [InlineData("en pahalı", FiyatTercihi.EnPahali, "En pahalı · Volkswagen Passat · Günlük 2.700,00 TL")]
    [InlineData("En ucuz araç hangisi?", FiyatTercihi.EnUcuz, "En ucuz · Fiat Egea · Günlük 200,00 TL")]
    [InlineData("En ucuz ve en pahalı araçlar?", FiyatTercihi.Ikisi, "En ucuz · Fiat Egea · 200 TL\r\nEn pahalı · Volkswagen Passat · 2700 TL")]
    public async Task AyniFiyatiHizliYanitDogrudanGosterirQwenBirKezAciklar(
        string soru, FiyatTercihi beklenen, string sonuc)
    {
        var dil = new Model();
        var asistan = new KiralamaAsistani(dil);
        int sorgular = 0;
        Task<string> Ozet(string konu, FiyatTercihi tercih, CancellationToken ct)
        {
            Assert.Equal("ucret", konu);
            Assert.Equal(beklenen, tercih);
            sorgular++;
            return Task.FromResult(sonuc);
        }
        var hizli = await asistan.SorAsync(soru, false, default, Ozet);
        Assert.Empty(dil.Istekler);
        Assert.Equal(0, hizli.Giris);
        Assert.Equal(0, hizli.Cikis);
        Assert.Equal(sonuc, hizli.Guncel);
        var qwen = await asistan.SorAsync(soru, true, default, Ozet);
        Assert.Equal(2, sorgular);
        Assert.Equal(sonuc, Assert.Single(dil.Istekler).Bilgi);
        Assert.Equal(hizli.Guncel, qwen.Guncel);
        Assert.Equal(beklenen, qwen.Tercih);
        Assert.Equal("Örnek yanıt", qwen.Aciklama);
        Assert.Equal(sonuc.Contains('\n') ? 400 : 100, qwen.Giris);
        Assert.Equal(24, qwen.Cikis);
    }

    [Fact]
    public async Task FiyatAlinamazsaQwenTahminYapmaz()
    {
        var dil = new Model();
        var yanit = await new KiralamaAsistani(dil).SorAsync("En pahalı araç hangisi?", true, default,
            (_, _, _) => throw new HesapHatasi("Siteye erişilemiyor."));
        Assert.Equal("ucret", yanit.Konu);
        Assert.Empty(dil.Istekler);
        Assert.Contains("Siteye erişilemiyor", yanit.Guncel);
        Assert.Equal(0, yanit.Giris);
        Assert.Equal(0, yanit.Cikis);
    }

    [Fact]
    public async Task OllamaKapaliysaFiyatKorunurSayacSifirGostermez()
    {
        var dil = new Model(new HttpRequestException());
        const string sonuc = "En pahalı · Volkswagen Passat · Günlük 2.700,00 TL";
        var yanit = await new KiralamaAsistani(dil).SorAsync("en pahalı", true, default,
            (_, _, _) => Task.FromResult(sonuc));
        Assert.Single(dil.Istekler);
        Assert.Equal(sonuc, yanit.Guncel);
        Assert.Null(yanit.Aciklama);
        Assert.Null(yanit.Giris);
        Assert.Null(yanit.Cikis);
    }

    [Fact]
    public async Task GecmisOzetiModeleGitmez()
    {
        var dil = new Model();
        const string kayit = "Özel rezervasyon kaydı";
        var yanit = await new KiralamaAsistani(dil).SorAsync("Rezervasyonlarım nerede?", true, default,
            (_, _, _) => Task.FromResult(kayit));
        Assert.Equal(kayit, yanit.Guncel);
        var istek = Assert.Single(dil.Istekler);
        Assert.Equal(yanit.Kaynak, istek.Bilgi);
        Assert.DoesNotContain(kayit, istek.Bilgi + istek.Soru);
    }

    [Fact]
    public async Task FiyatGelirkenIptalEdilirseQwenCagrilmaz()
    {
        var dil = new Model();
        using var iptal = new CancellationTokenSource();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new KiralamaAsistani(dil).SorAsync("en pahalı", true, iptal.Token, (_, _, _) =>
            {
                iptal.Cancel();
                return Task.FromResult("En pahalı araç");
            }));
        Assert.Empty(dil.Istekler);
    }

    [Fact]
    public void YeniKumeDengeliVeDigerKumelerdenAyridir()
    {
        static string Anahtar(string metin) => string.Concat(metin.ToLower(
            System.Globalization.CultureInfo.GetCultureInfo("tr-TR")).Where(char.IsLetterOrDigit));
        var onceki = new[] { "egitim", "sinama", "test" }
            .SelectMany(Veri.Oku).Select(x => Anahtar(x.Metin)).ToHashSet();
        var yeni = Veri.Oku("yeni").ToArray();
        var konular = Veri.Oku("bilgi").Select(x => x.Konu).Append("-").Order().ToArray();
        Assert.Equal(konular, yeni.Select(x => x.Konu).Distinct().Order().ToArray());
        Assert.All(yeni.GroupBy(x => x.Konu), grup => Assert.Equal(6, grup.Count()));
        Assert.Equal(48, yeni.Select(x => Anahtar(x.Metin)).Distinct().Count());
        Assert.DoesNotContain(yeni, x => onceki.Contains(Anahtar(x.Metin)));
        var sonuc = new KiralamaAsistani().Sina("yeni");
        Assert.Equal(yeni.Length, sonuc.Toplam);
        Assert.Equal(yeni.Length - sonuc.Hatalar.Length, sonuc.Dogru);
    }

    [Theory]
    [InlineData("EN PAHALI ARAÇ HANGİSİ?", FiyatTercihi.EnPahali)]
    [InlineData("en pahali araci goster", FiyatTercihi.EnPahali)]
    [InlineData("Fiyatı en yüksek otomobil hangisi?", FiyatTercihi.EnPahali)]
    [InlineData("En pahalısı hangisi?", FiyatTercihi.EnPahali)]
    [InlineData("En düşük ücretli araba hangisi?", FiyatTercihi.EnUcuz)]
    [InlineData("En ucuz ve en pahalı araçlar?", FiyatTercihi.Ikisi)]
    [InlineData("En pahalı ve en ucuz", FiyatTercihi.Ikisi)]
    [InlineData("En pahalı ek hizmet hangisi?", FiyatTercihi.Yok)]
    [InlineData("En yüksek hız hangi araçta?", FiyatTercihi.Yok)]
    [InlineData("Kiralama ücretim neden pahalı?", FiyatTercihi.Yok)]
    public async Task YalnizcaAracFiyatlariniKarsilastirir(string soru, FiyatTercihi tercih)
    {
        var asistan = new KiralamaAsistani(new Model());
        var yanit = await asistan.SorAsync(soru, false, default);
        Assert.Equal(tercih, yanit.Tercih);
        if (tercih == FiyatTercihi.Yok) return;
        Assert.Equal("ucret", yanit.Konu);
        Assert.Equal(asistan.BaglamSec(soru), yanit.Kaynak);
    }

    [Fact]
    public void KontrolSorulariHerGruptanBesYeniOrnekIcerir()
    {
        var onceki = new[] { "egitim", "sinama", "test", "yeni" }
            .SelectMany(Veri.Oku).Select(x => x.Metin).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var kontrol = Veri.Oku("kontrol").ToArray();
        Assert.Equal(40, kontrol.Select(x => x.Metin).Distinct().Count());
        Assert.DoesNotContain(kontrol, x => onceki.Contains(x.Metin));
        foreach (var konu in Veri.Oku("bilgi").Select(x => x.Konu).Append("-"))
            Assert.Equal(5, kontrol.Count(x => x.Konu == konu));
    }

    [Fact]
    public async Task KonuDisiOrnekIcinDilModeliCagrilmaz()
    {
        var dil = new Model();
        var yanit = await new KiralamaAsistani(dil).SorAsync("Döviz kuru yükseldi mi?", true, default);
        Assert.Null(yanit.Konu);
        Assert.Empty(dil.Istekler);
        Assert.Equal(0, yanit.Giris);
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
