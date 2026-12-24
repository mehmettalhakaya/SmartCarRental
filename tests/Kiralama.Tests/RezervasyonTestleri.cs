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
    public void AyniAracVeKesisenTarihEngellenir(int ilk, int son, bool engel)
    {
        var r = new Rezervasyon(1, Tarihler(4, 7), 1000, new Dictionary<long, decimal>());
        Assert.Equal(engel, r.Engeller(1, Tarihler(ilk, son)));
        Assert.False(r.Engeller(2, Tarihler(ilk, son)));
        r.IptalEt();
        Assert.False(r.Engeller(1, Tarihler(ilk, son)));
    }

    [Fact]
    public void EkBedellerBirKezAlinir()
    {
        var ekler = new Dictionary<long, decimal> { [1] = 100.25m, [2] = 149.75m };
        var r = new Rezervasyon(7, Tarihler(1, 4), 1000, ekler);
        ekler.Clear();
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
