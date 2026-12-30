using System.Text.Json;
using Kiralama.Core;

namespace Kiralama.Ai;

public sealed record AsistanYaniti(string? Konu, string Kaynak, string? Aciklama,
    string Durum, int? Giris, int? Cikis, FiyatTercihi Tercih = FiyatTercihi.Yok);

public sealed partial class KiralamaAsistani
{
    private readonly IDilModeli dil;
    public KiralamaAsistani() : this(new Ollama()) { }
    public KiralamaAsistani(IDilModeli dil) => this.dil = dil;

    public async Task<AsistanYaniti> SorAsync(string soru, bool acikla, CancellationToken iptal)
    {
        iptal.ThrowIfCancellationRequested();
        if (soru.Length > 300) throw new ArgumentException("En fazla 300 karakter yazın.");
        var (konu, tercih) = SorguSec(soru);
        if (konu == null)
            return new(null, Yanitla(soru), null, "Konu belirsiz", 0, 0);
        string kaynak = bilgi[konu];
        // Modelin görmediği filo için araç adı veya fiyat tahmin etmesini istemiyoruz.
        if (tercih != FiyatTercihi.Yok)
            return new(konu, kaynak, null, "Fiyat karşılaştırması", 0, 0, tercih);
        if (!acikla)
            return new(konu, kaynak, null, "TF-IDF", 0, 0);
        try
        {
            var u = await dil.CalistirAsync(soru, kaynak, iptal);
            iptal.ThrowIfCancellationRequested();
            bool uygun = u.Bitis == "stop" && !u.Metin.Contains("://") &&
                !u.Metin.Contains("Bilmiyorum", StringComparison.OrdinalIgnoreCase);
            return new(konu, kaynak, uygun ? u.Metin.Trim() : null,
                uygun ? "TF-IDF + Qwen" : "Yalnızca kaynak", u.Giris, u.Cikis);
        }
        catch (Exception e) when (e is HttpRequestException or IOException or InvalidDataException
            or JsonException or OperationCanceledException)
        {
            iptal.ThrowIfCancellationRequested();
            return new(konu, kaynak, null, "Ollama yanıt vermedi · TF-IDF", null, null);
        }
    }
}
