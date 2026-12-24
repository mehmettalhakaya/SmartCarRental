namespace Kiralama.Ai;

public static class Veri
{
    public static IEnumerable<(string Konu, string Metin)> Oku(string ad)
    {
        using var akis = typeof(Veri).Assembly.GetManifestResourceStream($"Kiralama.Ai.{ad}.tsv")
            ?? throw new InvalidDataException("Model verisi bulunamadı.");
        using var okuyucu = new StreamReader(akis);
        while (okuyucu.ReadLine() is { } satir)
        {
            if (string.IsNullOrWhiteSpace(satir)) continue;
            var alan = satir.Split('\t', 2);
            if (alan.Length != 2 || alan.Any(string.IsNullOrWhiteSpace))
                throw new InvalidDataException("Eksik konu veya metin.");
            yield return (alan[0], alan[1]);
        }
    }
}
