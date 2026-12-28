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
    public async Task<Deney> OlcAsync(IProgress<int>? ilerleme, CancellationToken iptal)
    {
        var tumu = string.Join("\n", bilgi.Values);
        var satirlar = new List<Olcum>();
        foreach (var (konu, soru) in Veri.Oku("sinama").DistinctBy(x => x.Konu))
        {
            if (konu == "-") continue;
            iptal.ThrowIfCancellationRequested();
            if (model.Tahmin(soru) != konu)
                throw new InvalidDataException("Deney sorusu doğru yönlendirilemedi.");
            var saat = Stopwatch.StartNew();
            var tam = await dil.CalistirAsync(soru, tumu, iptal).ConfigureAwait(false);
            long tamMs = saat.ElapsedMilliseconds;
            saat.Restart();
            var secili = await dil.CalistirAsync(soru, bilgi[konu], iptal).ConfigureAwait(false);
            satirlar.Add(new(konu, tam.Giris, secili.Giris, tam.Cikis, secili.Cikis,
                tamMs, saat.ElapsedMilliseconds));
            ilerleme?.Report(satirlar.Count);
        }
        return new(DateTimeOffset.Now, satirlar.ToArray());
    }
}
