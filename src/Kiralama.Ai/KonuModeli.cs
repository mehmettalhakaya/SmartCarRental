namespace Kiralama.Ai;

public sealed class KonuModeli
{
    private readonly TfIdf donusum;
    private readonly Dictionary<string, Dictionary<string, double>> merkezler = [];

    public KonuModeli(IEnumerable<(string Konu, string Metin)> ornekler)
    {
        var egitim = ornekler.ToArray();
        donusum = new TfIdf(egitim.Select(x => x.Metin).ToArray());
        foreach (var grup in egitim.GroupBy(x => x.Konu))
        {
            var toplam = new Dictionary<string, double>();
            foreach (var ornek in grup)
                foreach (var (anahtar, deger) in donusum.Donustur(ornek.Metin))
                    toplam[anahtar] = toplam.GetValueOrDefault(anahtar) + deger;
            merkezler.Add(grup.Key, TfIdf.Birim(toplam));
        }
        if (merkezler.Count < 2) throw new ArgumentException("En az iki konu gerekir.");
    }

    public string? Tahmin(string soru)
    {
        var v = donusum.Donustur(soru);
        // Birim vektörlerin skaler çarpımı kosinüs benzerliğidir.
        var ilk = merkezler.Select(m => (Konu: m.Key,
                Puan: v.Sum(x => x.Value * m.Value.GetValueOrDefault(x.Key))))
            .OrderByDescending(x => x.Puan).Take(2).ToArray();
        if (ilk[0].Puan < 0.21 || ilk[0].Puan - ilk[1].Puan < 0.06) return null;
        return ilk[0].Konu;
    }
}
