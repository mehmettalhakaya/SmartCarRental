using Kiralama.Ai;

namespace Kiralama.Tests;

public class ModelTestleri
{
    [Fact]
    public void KonuDisiSinifRehberSecmez()
    {
        var model = new KonuModeli([("ucret", "ödeme TL"), ("-", "yemek siparişi")]);
        Assert.Null(model.Tahmin("yemek siparişi"));
        Assert.Equal("ucret", model.Tahmin("TL"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("kuantum fiziği")]
    [InlineData("123 !?")]
    public void BilinmeyenSorudaBaglamGondermez(string soru) =>
        Assert.Null(new KiralamaAsistani().BaglamSec(soru));

    [Theory]
    [InlineData("musaitlik", "Pazartesi müsait araç var mı?")]
    [InlineData("musaitlik", "Hangi tarihlerde boş araç bulabilirim?")]
    [InlineData("ucret", "Dört gün için toplam kaç lira öderim?")]
    [InlineData("ucret", "Günlük fiyat toplamı nasıl hesaplanıyor?")]
    [InlineData("iptal", "Yaptığım rezervasyonu iptal edebilir miyim?")]
    [InlineData("iptal", "Kiralamadan vazgeçtim ne yapmalıyım?")]
    [InlineData("hasar", "Kaza fotoğrafı hangi formatta olmalı?")]
    [InlineData("hasar", "Aracım çizildi hasar bildirimi lazım")]
    [InlineData("hizmet", "Rezervasyona ek hizmet ekleyebilir miyim?")]
    [InlineData("hizmet", "İlave hizmetleri nasıl seçerim?")]
    [InlineData("sifre", "Şifremi hatırlamıyorum ne yapayım?")]
    [InlineData("sifre", "Parola sıfırlama e-postası nasıl gelir?")]
    public void AyrilmisSoruDogruBilgiyiGetirir(string konu, string soru)
    {
        Assert.DoesNotContain(Veri.Oku("egitim"), x => x.Metin == soru);
        var beklenen = Veri.Oku("bilgi").Single(x => x.Konu == konu).Metin;
        Assert.Equal(beklenen, new KiralamaAsistani().BaglamSec(soru));
    }
}
