using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kiralama.Ai;

public sealed record Uretim(
    [property: JsonPropertyName("response")] string Metin,
    [property: JsonPropertyName("prompt_eval_count")] int Giris,
    [property: JsonPropertyName("eval_count")] int Cikis,
    [property: JsonPropertyName("done_reason")] string? Bitis);

public interface IDilModeli
{
    Task<Uretim> CalistirAsync(string soru, string bilgi, CancellationToken iptal);
}

public sealed class Ollama : IDilModeli
{
    public const string Model = "qwen3.5:4b";
    private static readonly HttpClient Yerel = new(new HttpClientHandler
    {
        AllowAutoRedirect = false, UseProxy = false
    }) { Timeout = TimeSpan.FromSeconds(90) };

    public async Task<Uretim> CalistirAsync(string soru, string bilgi, CancellationToken iptal)
    {
        var istek = new
        {
            model = Model, stream = false, think = false,
            prompt = $"Yalnızca kaynağa dayanarak Türkçe, en çok iki kısa cümle yaz. " +
                $"İşlem yapma, bağlantı verme. Bilgi yoksa 'Bilmiyorum' de.\nKaynak: {bilgi}\nSoru: {soru}",
            options = new { temperature = 0, num_predict = 112, num_ctx = 2048 }
        };
        using var mesaj = new HttpRequestMessage(HttpMethod.Post, "http://127.0.0.1:11434/api/generate")
        {
            Content = JsonContent.Create(istek)
        };
        // Durdurulan üretimin bağlantısını bir sonraki deneyde kullanma.
        mesaj.Headers.ConnectionClose = true;
        using var yanit = await Yerel.SendAsync(mesaj, iptal).ConfigureAwait(false);
        yanit.EnsureSuccessStatusCode();
        var sonuc = await yanit.Content.ReadFromJsonAsync<Uretim>(iptal);
        if (sonuc is not { Giris: > 0, Cikis: > 0 } || string.IsNullOrWhiteSpace(sonuc.Metin))
            throw new InvalidDataException("Model yanıtı veya sayaçlar eksik.");
        return sonuc;
    }
}
