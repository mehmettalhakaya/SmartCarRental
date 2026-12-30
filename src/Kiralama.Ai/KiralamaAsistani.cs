using System.Globalization;
using System.Text.RegularExpressions;
using Kiralama.Core;

namespace Kiralama.Ai;

public sealed partial class KiralamaAsistani
{
    private readonly KonuModeli model = new(Veri.Oku("egitim"));
    private readonly Dictionary<string, string> bilgi = Veri.Oku("bilgi")
        .ToDictionary(x => x.Konu, x => x.Metin);

    private (string? Konu, FiyatTercihi Tercih) SorguSec(string soru)
    {
        var tercih = FiyatSorusu(soru);
        return (tercih == FiyatTercihi.Yok ? model.Tahmin(soru) : "ucret", tercih);
    }

    private static FiyatTercihi FiyatSorusu(string soru)
    {
        string metin = soru.ToLower(CultureInfo.GetCultureInfo("tr-TR"))
            .Replace('ı', 'i').Replace('ç', 'c').Replace('ğ', 'g').Replace('ş', 's').Replace('ü', 'u');
        metin = Regex.Replace(metin, @"[^\p{L}\d]+", " ").Trim();
        if (!metin.Contains("en ")) return FiyatTercihi.Yok;

        // Araç dışındaki "en ucuz" sorularını fiyat karşılaştırmasına çevirmeyelim.
        bool arac = Regex.IsMatch(metin, @"\b(arac|araba|otomobil|filo|kiralik|model)\w*");
        bool fiyat = Regex.IsMatch(metin, @"\b(fiyat|ucret|bedel|kira)\w*");
        bool kisa = Regex.IsMatch(metin, @"^en (pahali|ucuz|ekonomik)(si|u)?( ve en (pahali|ucuz))?( hangisi)?$");
        bool gunluk = fiyat && metin.Contains("gunluk");
        if (metin.Contains("hizmet") || !(arac || kisa || gunluk)) return FiyatTercihi.Yok;

        bool ucuz = Regex.IsMatch(metin, @"\ben (ucuz|ekonomik)\w*") ||
            (fiyat && Regex.IsMatch(metin, @"\ben dusuk\b"));
        bool pahali = Regex.IsMatch(metin, @"\ben pahali\w*") ||
            (fiyat && Regex.IsMatch(metin, @"\ben yuksek\b"));
        if (ucuz && pahali) return FiyatTercihi.Ikisi;
        if (pahali) return FiyatTercihi.EnPahali;
        return ucuz ? FiyatTercihi.EnUcuz : FiyatTercihi.Yok;
    }

    public string? BaglamSec(string soru) =>
        SorguSec(soru).Konu is { } konu ? bilgi.GetValueOrDefault(konu) : null;

    public string Yanitla(string soru) => BaglamSec(soru)
        ?? "Soruyu tek bir konuya indirip biraz daha ayrıntı verebilir misiniz?";
}
