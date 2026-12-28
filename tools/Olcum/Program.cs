using System.Text.Json;
using Kiralama.Ai;

var asistan = new KiralamaAsistani();
var test = asistan.Sina();
Console.WriteLine($"TF-IDF {test.Dogru}/{test.Toplam} ({test.Oran:P2})");
foreach (var hata in test.Hatalar) Console.WriteLine($"Yanlış sınıf | {hata}");
if (args.Contains("--yerel")) return;

var deney = await asistan.OlcAsync(null, CancellationToken.None);
foreach (var s in deney.Satirlar)
    Console.WriteLine($"{s.Konu} | {s.Tam} -> {s.Secili} | çıkış {s.TamCikis} -> {s.SeciliCikis} | {s.SeciliMs} ms");
Console.WriteLine($"{Ollama.Model} | {deney.Once} -> {deney.Sonra} | {deney.Tasarruf:P2} azalma | {deney.OrtalamaMs:N0} ms");
Console.WriteLine($"Giriş + çıkış | {deney.ToplamOnce} -> {deney.ToplamSonra} | {deney.ToplamTasarruf:P2} azalma");
if (args is ["--json", var yol])
    File.WriteAllText(yol, JsonSerializer.Serialize(deney, new JsonSerializerOptions { WriteIndented = true }));
