using System.Text.Json;
using Kiralama.Ai;

if (args.Contains("--ayar"))
{
    var model = new KonuModeli(Veri.Oku("egitim"));
    var sorular = Veri.Oku("sinama").ToArray();
    foreach (var (konu, soru) in sorular)
        if ((model.Tahmin(soru) ?? "-") != konu)
            Console.WriteLine($"Geliştirme hatası | {konu} | {soru}");
    foreach (double sinir in new[] { 0.18, 0.21, 0.24, 0.27, 0.30 })
    foreach (double fark in new[] { 0.03, 0.06, 0.09, 0.12 })
    {
        int dogru = sorular.Count(x => (model.Tahmin(x.Metin, sinir, fark) ?? "-") == x.Konu);
        Console.WriteLine($"sinama.tsv | alt sınır {sinir:F2} | fark {fark:F2} | {dogru}/{sorular.Length}");
    }
    return;
}

var asistan = new KiralamaAsistani();
foreach (string kume in new[] { "test", "yeni", "kontrol" })
{
    var test = asistan.Sina(kume);
    Console.WriteLine($"TF-IDF {kume}.tsv {test.Dogru}/{test.Toplam} ({test.Oran:P2})");
    foreach (var hata in test.Hatalar) Console.WriteLine($"Yanlış sınıf | {hata}");
}
if (args.Contains("--yerel")) return;

var deney = await asistan.OlcAsync(null, CancellationToken.None);
foreach (var s in deney.Satirlar)
    Console.WriteLine($"{s.Konu} | {s.Tam} -> {s.Secili} | çıkış {s.TamCikis} -> {s.SeciliCikis} | {s.SeciliMs} ms");
Console.WriteLine($"{Ollama.Model} | {deney.Once} -> {deney.Sonra} | {deney.Tasarruf:P2} azalma | {deney.OrtalamaMs:N0} ms");
Console.WriteLine($"Giriş + çıkış | {deney.ToplamOnce} -> {deney.ToplamSonra} | {deney.ToplamTasarruf:P2} azalma");
if (args is ["--json", var yol])
    File.WriteAllText(yol, JsonSerializer.Serialize(deney, new JsonSerializerOptions { WriteIndented = true }));
