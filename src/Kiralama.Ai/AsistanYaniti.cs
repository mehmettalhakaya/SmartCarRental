using System.Text.Json;
using Kiralama.Core;

namespace Kiralama.Ai;

public sealed record AsistanYaniti(string? Konu, string Kaynak, string? Aciklama,
    string Durum, int? Giris, int? Cikis, FiyatTercihi Tercih = FiyatTercihi.Yok, string Guncel = "");

public sealed partial class KiralamaAsistani
{
    private readonly IDilModeli dil;
    public KiralamaAsistani() : this(new Ollama()) { }
    public KiralamaAsistani(IDilModeli dil) => this.dil = dil;

    public async Task<AsistanYaniti> SorAsync(string soru, bool acikla, CancellationToken iptal,
        Func<string, FiyatTercihi, CancellationToken, Task<string>>? ozet = null)
    {
        iptal.ThrowIfCancellationRequested();
        if (soru.Length > 300) throw new ArgumentException("En fazla 300 karakter yazın.");
        var (konu, tercih) = SorguSec(soru);
        if (konu == null)
            return new(null, Yanitla(soru), null, "Konu belirsiz", 0, 0);
        bool fiyat = tercih != FiyatTercihi.Yok;
        string guncel = "";
        string? hata = null;
        if (ozet != null)
        {
            try { guncel = await ozet(konu, tercih, iptal); }
            catch (HesapHatasi e) { hata = $"Güncel bilgiler alınamadı. {e.Message}"; }
            iptal.ThrowIfCancellationRequested();
        }
        string durum = fiyat ? "Fiyat karşılaştırması" : "TF-IDF";
        var yanit = new AsistanYaniti(konu, bilgi[konu], null, durum, 0, 0, tercih, hata ?? guncel);
        if (!acikla) return yanit;

        // Yalnızca fiyat karşılaştırmasının sonucu modele gider. Hesap ve geçmiş özetleri ekranda kalır.
        string kaynak = yanit.Kaynak;
        if (fiyat)
        {
            if (string.IsNullOrWhiteSpace(guncel))
                return yanit with { Durum = "Fiyat alınamadı · Qwen çağrılmadı" };
            kaynak = guncel;
            soru = "Kiralama asistanı olarak verilen sonucu tek cümlede özetle. " +
                "Yalnızca hangi aracın en pahalı veya en ucuz olduğunu ve belirtilen ücretini yaz.";
        }
        try
        {
            var u = await dil.CalistirAsync(soru, kaynak, iptal);
            iptal.ThrowIfCancellationRequested();
            bool uygun = u.Bitis == "stop" && !u.Metin.Contains("://") &&
                !u.Metin.Contains("Bilmiyorum", StringComparison.OrdinalIgnoreCase);
            return yanit with
            {
                Aciklama = uygun ? u.Metin.Trim() : null,
                Durum = uygun ? $"{durum} + Qwen" : "Qwen açıklaması gösterilemedi",
                Giris = u.Giris, Cikis = u.Cikis
            };
        }
        catch (Exception e) when (e is HttpRequestException or IOException or InvalidDataException
            or JsonException or OperationCanceledException)
        {
            iptal.ThrowIfCancellationRequested();
            return yanit with { Durum = "Ollama yanıt vermedi", Giris = null, Cikis = null };
        }
    }
}
