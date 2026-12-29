using System.Diagnostics;

namespace Kiralama.Ai;

public sealed record Sinama(int Dogru, int Toplam, string[] Hatalar)
{
    public double Oran => (double)Dogru / Toplam;
}

public sealed partial class KiralamaAsistani
{
    public Sinama Sina(string kume = "test")
    {
        var sorular = Veri.Oku(kume).ToArray();
        var hatalar = sorular.Where(x => (model.Tahmin(x.Metin) ?? "-") != x.Konu)
            .Select(x => x.Metin).ToArray();
        return new(sorular.Length - hatalar.Length, sorular.Length, hatalar);
    }
}
