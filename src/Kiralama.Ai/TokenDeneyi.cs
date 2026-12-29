using System.Diagnostics;

namespace Kiralama.Ai;

public sealed record Olcum(string Konu, int Tam, int Secili, int TamCikis, int SeciliCikis,
    long TamMs, long SeciliMs);

public sealed record Deney(DateTimeOffset Tarih, Olcum[] Satirlar)
{
    public static Deney Referans()
    {
        using var akis = typeof(Deney).Assembly.GetManifestResourceStream("Kiralama.Ai.deney.json");
        return System.Text.Json.JsonSerializer.Deserialize<Deney>(akis!)!;
    }

    public IEnumerable<Olcum> KonuToplamlari => Satirlar.GroupBy(x => x.Konu).Select(g =>
        new Olcum(g.Key, g.Sum(s => s.Tam), g.Sum(s => s.Secili),
            g.Sum(s => s.TamCikis), g.Sum(s => s.SeciliCikis),
            g.Sum(s => s.TamMs), g.Sum(s => s.SeciliMs)));

    public int Once => Satirlar.Sum(x => x.Tam);
    public int Sonra => Satirlar.Sum(x => x.Secili);
    public double Tasarruf => 1d - (double)Sonra / Once;
    public int ToplamOnce => Once + Satirlar.Sum(x => x.TamCikis);
    public int ToplamSonra => Sonra + Satirlar.Sum(x => x.SeciliCikis);
    public double ToplamTasarruf => 1d - (double)ToplamSonra / ToplamOnce;
    public double OrtalamaMs => Satirlar.Average(x => x.SeciliMs);
}

public sealed partial class KiralamaAsistani
{
    internal static IEnumerable<(string Konu, string Metin)> DeneySorulari =>
        Veri.Oku("sinama").Where(x => x.Konu != "-");

    public static int DeneySoruSayisi => DeneySorulari.Count();

    public async Task<Deney> OlcAsync(IProgress<int>? ilerleme, CancellationToken iptal)
    {
        var tumu = string.Join("\n", bilgi.Values);
        var satirlar = new List<Olcum>();
        foreach (var (konu, soru) in DeneySorulari)
        {
            iptal.ThrowIfCancellationRequested();
            if (model.Tahmin(soru) != konu)
                throw new InvalidDataException("Deney sorusu doğru yönlendirilemedi.");
            async Task<(Uretim Yanit, long Ms)> Olc(string kaynak)
            {
                var saat = Stopwatch.StartNew();
                var yanit = await dil.CalistirAsync(soru, kaynak, iptal).ConfigureAwait(false);
                return (yanit, saat.ElapsedMilliseconds);
            }

            // Sıra etkisini dengelemek için her ikinci soruda kısa kaynakla başla.
            bool tamIlk = satirlar.Count % 2 == 0;
            var ilk = await Olc(tamIlk ? tumu : bilgi[konu]);
            var ikinci = await Olc(tamIlk ? bilgi[konu] : tumu);
            var (tam, secili) = tamIlk ? (ilk, ikinci) : (ikinci, ilk);
            satirlar.Add(new(konu, tam.Yanit.Giris, secili.Yanit.Giris,
                tam.Yanit.Cikis, secili.Yanit.Cikis, tam.Ms, secili.Ms));
            ilerleme?.Report(satirlar.Count);
        }
        return new(DateTimeOffset.Now, satirlar.ToArray());
    }
}
