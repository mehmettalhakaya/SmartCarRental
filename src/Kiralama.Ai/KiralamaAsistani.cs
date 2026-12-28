namespace Kiralama.Ai;

public sealed partial class KiralamaAsistani
{
    private readonly KonuModeli model = new(Veri.Oku("egitim"));
    private readonly Dictionary<string, string> bilgi = Veri.Oku("bilgi")
        .ToDictionary(x => x.Konu, x => x.Metin);

    public string? BaglamSec(string soru) =>
        model.Tahmin(soru) is { } konu ? bilgi.GetValueOrDefault(konu) : null;

    public string Yanitla(string soru) => BaglamSec(soru)
        ?? "Soruyu tek bir konuya indirip biraz daha ayrıntı verebilir misiniz?";
}
