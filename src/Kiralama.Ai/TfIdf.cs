using System.Globalization;
using System.Text.RegularExpressions;

namespace Kiralama.Ai;

internal sealed class TfIdf
{
    private readonly Dictionary<string, double> idf;
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    public TfIdf(IReadOnlyCollection<string> metinler)
    {
        idf = metinler.SelectMany(m => Terimler(m).Distinct())
            .GroupBy(t => t).ToDictionary(g => g.Key,
                g => 1 + Math.Log((metinler.Count + 1d) / (g.Count() + 1d)));
    }

    private static IEnumerable<string> Terimler(string metin)
    {
        foreach (Match eslesme in Regex.Matches(metin.ToLower(Turkce), @"[\p{L}\d]+"))
        {
            string kelime = eslesme.Value;
            if (kelime is "tl" or "ek")
            {
                yield return "w:" + kelime;
                continue;
            }
            if (kelime.StartsWith("rezervasyon", StringComparison.Ordinal))
            {
                if (kelime is "rezervasyonlarım" or "rezervasyonum" or "rezervasyonlar")
                    yield return "w:rezervasyonlar";
                continue;
            }
            if (kelime.Length < 3 || kelime.StartsWith("hangi", StringComparison.Ordinal)
                || kelime is "nasıl" or "istiyorum" or "bir" or "için"
                or "misin" or "bana" or "miyim" or "olur" or "nerede" or "kaç"
                or "nereden" or "öğrenirim" or "alabilirim" or "görebilirim" or "yapabilirim") continue;
            yield return "w:" + kelime;
            // Uzun sözcüklerin başı, çekim ekleri değiştiğinde de ayırt edici olur.
            if (kelime.Length >= 4) yield return "k:" + kelime[..4];
            // Ekleri değişen sözcüklerin ortak gövdesini de karşılaştır.
            for (int i = 0; i + 3 <= kelime.Length; i++)
                yield return "g:" + kelime.Substring(i, 3);
        }
    }

    public Dictionary<string, double> Donustur(string metin) =>
        Birim(Terimler(metin).Where(idf.ContainsKey).GroupBy(t => t)
            .ToDictionary(g => g.Key, g => (1 + Math.Log(g.Count())) * idf[g.Key]));

    internal static Dictionary<string, double> Birim(Dictionary<string, double> vektor)
    {
        double uzunluk = Math.Sqrt(vektor.Values.Sum(v => v * v));
        if (uzunluk > 0)
            foreach (var t in vektor.Keys) vektor[t] /= uzunluk;
        return vektor;
    }
}
