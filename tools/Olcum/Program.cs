using System.Net.Http.Json;
using System.Text.Json;
using Kiralama.Ai;

using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
int port = args.Length > 0 ? int.Parse(args[0]) : 11434;
const string model = "qwen3.5:4b";
var asistan = new KiralamaAsistani();
string tumu = string.Join("\n", Veri.Oku("bilgi").Select(x => x.Metin));
string[] sorular = [
    "Pazartesi müsait araç var mı?",
    "Dört gün için toplam kaç lira öderim?",
    "Yaptığım rezervasyonu iptal edebilir miyim?",
    "Kaza fotoğrafı hangi formatta olmalı?",
    "Rezervasyona ek hizmet ekleyebilir miyim?",
    "Şifremi hatırlamıyorum ne yapayım?",
];

async Task<int> Say(string soru, string metin)
{
    var istek = new
    {
        model, stream = false, think = false,
        prompt = $"Sadece verilen bilgiyle Türkçe yanıtla.\n{metin}\nSoru: {soru}",
        options = new { temperature = 0, num_predict = 1, num_ctx = 2048 }
    };
    using var cevap = await http.PostAsJsonAsync($"http://127.0.0.1:{port}/api/generate", istek);
    cevap.EnsureSuccessStatusCode();
    var sonuc = await cevap.Content.ReadFromJsonAsync<JsonElement>();
    return sonuc.GetProperty("prompt_eval_count").GetInt32();
}

int once = 0, sonra = 0;
foreach (var soru in sorular)
{
    var secim = asistan.BaglamSec(soru) ?? throw new InvalidDataException(soru);
    int tam = await Say(soru, tumu);
    int kisa = await Say(soru, secim);
    Console.WriteLine($"{tam} -> {kisa} | {soru}");
    once += tam;
    sonra += kisa;
}
Console.WriteLine($"{model} | {once} -> {sonra} | {(once - sonra) / (double)once:P2} azalma");
