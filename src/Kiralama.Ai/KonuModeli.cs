namespace Kiralama.Ai;

public sealed class KonuModeli
{
    private readonly TfIdf donusum;
    private readonly Dictionary<string, Dictionary<string, double>> merkezler = [];
    private readonly Dictionary<string, Dictionary<string, double>[]> ornekVektorleri = [];

    public KonuModeli(IEnumerable<(string Konu, string Metin)> ornekler)
    {
        var egitim = ornekler.ToArray();
        donusum = new TfIdf(egitim.Select(x => x.Metin).ToArray());
        foreach (var grup in egitim.GroupBy(x => x.Konu))
        {
            var toplam = new Dictionary<string, double>();
            var vektorler = grup.Select(x => donusum.Donustur(x.Metin)).ToArray();
            ornekVektorleri.Add(grup.Key, vektorler);
            foreach (var vektor in vektorler)
                foreach (var (anahtar, deger) in vektor)
                    toplam[anahtar] = toplam.GetValueOrDefault(anahtar) + deger;
            merkezler.Add(grup.Key, TfIdf.Birim(toplam));
        }
        if (merkezler.Count < 2) throw new ArgumentException("En az iki konu gerekir.");
    }

    public string? Tahmin(string soru, double altSinir = 0.21, double fark = 0.03)
    {
        var v = donusum.Donustur(soru);
        // Birim vektörlerin skaler çarpımı kosinüs benzerliğidir.
        double Benzerlik(Dictionary<string, double> hedef) =>
            v.Sum(x => x.Value * hedef.GetValueOrDefault(x.Key));

        // Seyrek bir ifadenin sınıf ortalamasında kaybolmaması için en yakın örneği de kullan.
        var ilk = merkezler.Select(m => (Konu: m.Key,
                Puan: (Benzerlik(m.Value) + ornekVektorleri[m.Key].Max(Benzerlik)) / 2))
            .OrderByDescending(x => x.Puan).Take(2).ToArray();
        if (ilk[0].Konu == "-" || ilk[0].Puan < altSinir || ilk[0].Puan - ilk[1].Puan < fark) return null;
        return ilk[0].Konu;
    }
}
