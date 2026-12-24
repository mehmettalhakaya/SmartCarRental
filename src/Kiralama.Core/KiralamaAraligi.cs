namespace Kiralama.Core;

public sealed record KiralamaAraligi
{
    public DateOnly Alis { get; }
    public DateOnly Iade { get; }
    public int GunSayisi => Iade.DayNumber - Alis.DayNumber;

    public KiralamaAraligi(DateOnly alis, DateOnly iade)
    {
        if (iade <= alis) throw new ArgumentException("İade tarihi alıştan sonra olmalı.");
        Alis = alis;
        Iade = iade;
    }

    public bool Cakisir(KiralamaAraligi diger) => Alis < diger.Iade && diger.Alis < Iade;
}
