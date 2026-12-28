using Kiralama.Core;

namespace Kiralama.Tests;

public class RezervasyonTestleri
{
    private static KiralamaAraligi Tarihler(int ilk, int son) =>
        new(new DateOnly(2030, 1, ilk), new DateOnly(2030, 1, son));

    [Theory]
    [InlineData(2, 4, false)]
    [InlineData(3, 5, true)]
    [InlineData(4, 7, true)]
    [InlineData(5, 6, true)]
    [InlineData(2, 9, true)]
    [InlineData(7, 9, false)]
    public void TarihCakismasiIkiYondeAynidir(int ilk, int son, bool cakisir)
    {
        var aralik = Tarihler(4, 7);
        var diger = Tarihler(ilk, son);
        Assert.Equal(cakisir, aralik.Cakisir(diger));
        Assert.Equal(cakisir, diger.Cakisir(aralik));
    }

    [Theory]
    [InlineData("Aktif", 3, 5, true)]
    [InlineData("Yaklaşan", 4, 7, true)]
    [InlineData("Yaklaşan", 6, 9, true)]
    [InlineData("Aktif", 2, 4, false)]
    [InlineData("Yaklaşan", 7, 9, false)]
    [InlineData("İptal", 4, 7, false)]
    [InlineData("Tamamlandı", 4, 7, false)]
    public void YalnizCakisanAktifVeyaYaklasanKiralamaUyarir(string durum, int ilk, int son, bool beklenen)
    {
        var talep = KiralamaTalebi.Hazirla(new AracSatiri { Id = 7, GunlukBedel = 1000 }, Tarihler(4, 7), []);
        var onceki = Tarihler(ilk, son);
        var kayit = new Kiralamam(42, "Diğer araç", "06ABC", onceki.Alis, onceki.Iade, 1000, durum, "", 0);
        Assert.Equal(beklenen, talep.CakisanKiralamaVar([kayit]));
    }

    [Fact]
    public void BosGecmisUyarmazVeIlkKayittanSonrakiCakismaBulunur()
    {
        var talep = KiralamaTalebi.Hazirla(new AracSatiri { Id = 7, GunlukBedel = 1000 }, Tarihler(4, 7), []);
        var kayit = new Kiralamam(42, "Diğer araç", "06ABC", talep.Alis, talep.Iade, 3000, "Yaklaşan", "", 0);
        Assert.False(talep.CakisanKiralamaVar([]));
        Assert.True(talep.CakisanKiralamaVar([kayit with { Id = 43, Durum = "İptal" }, kayit]));
    }

    [Fact]
    public void EkBedellerBirKezAlinir()
    {
        var ekler = new Dictionary<long, decimal> { [1] = 100.25m, [2] = 149.75m };
        var r = new Rezervasyon(7, Tarihler(1, 4), 1000, ekler);
        ekler.Clear();
        Assert.Equal(7, r.AracId);
        Assert.Equal(Tarihler(1, 4), r.Aralik);
        Assert.Equal(3250m, r.Toplam);
    }

    [Fact]
    public void GecersizAralikVeUcretReddedilir()
    {
        Assert.Throws<ArgumentException>(() => Tarihler(3, 3));
        Assert.Throws<ArgumentException>(() => Tarihler(4, 3));
        Assert.Throws<ArgumentException>(() =>
            new Rezervasyon(1, Tarihler(1, 3), 0, new Dictionary<long, decimal>()));
    }
}
