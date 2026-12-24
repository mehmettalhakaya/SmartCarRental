namespace Kiralama.Core;

public sealed class Rezervasyon
{
    public long AracId { get; }
    public KiralamaAraligi Aralik { get; }
    public decimal Toplam { get; }
    public bool IptalEdildi { get; private set; }

    public Rezervasyon(long aracId, KiralamaAraligi aralik, decimal gunlukBedel,
        IReadOnlyDictionary<long, decimal> hizmetler)
    {
        ArgumentNullException.ThrowIfNull(aralik);
        ArgumentNullException.ThrowIfNull(hizmetler);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(aracId);
        if (gunlukBedel <= 0 || decimal.Round(gunlukBedel, 2) != gunlukBedel)
            throw new ArgumentException("Günlük bedel pozitif ve kuruş cinsinden ifade edilebilir olmalı.");
        if (hizmetler.Any(h => h.Key <= 0 || h.Value < 0 || decimal.Round(h.Value, 2) != h.Value))
            throw new ArgumentException("Hizmet kimliği veya ücreti geçersiz.");
        AracId = aracId;
        Aralik = aralik;
        Toplam = aralik.GunSayisi * gunlukBedel + hizmetler.Values.Sum();
    }

    public bool Engeller(long aracId, KiralamaAraligi aralik) =>
        !IptalEdildi && AracId == aracId && Aralik.Cakisir(aralik);

    public void IptalEt() => IptalEdildi = true;
}
