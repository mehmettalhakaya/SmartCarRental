using System.Drawing.Printing;
using System.IO;
using DevExpress.XtraPrinting;
using Kiralama.Ai;

namespace Kiralama.Win;

internal static class AnalizRaporu
{
    internal static void Yaz(Stream hedef, Deney deney, Sinama ilk, Sinama yeni, Sinama kontrol)
    {
        using var sistem = new PrintingSystem();
        using var belge = new Link(sistem)
        {
            PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4,
            Margins = new Margins(50, 50, 55, 55)
        };
        using var govde = new Font("Segoe UI", 10);
        using var vurgu = new Font("Segoe UI", 10, FontStyle.Bold);
        using var baslik = new Font("Segoe UI", 19, FontStyle.Bold);
        var lacivert = Color.FromArgb(32, 63, 107);
        belge.CreateDetailArea += (_, e) =>
        {
            var g = e.Graph;
            g.PageUnit = DevExpress.Drawing.DXGraphicsUnit.Pixel;
            void Metin(string metin, int x, int y, int genislik = 670, Font? font = null)
            {
                g.Font = font ?? govde;
                g.DrawString(metin, font == null ? Color.FromArgb(36, 48, 65) : lacivert,
                    new RectangleF(x, y, genislik, font == baslik ? 46 : 29), BorderSide.None);
            }
            Metin("SMART CAR RENTAL", 0, 0, font: vurgu);
            Metin("Token analizi", 0, 28, font: baslik);
            Metin($"Deney tarihi {deney.Tarih:dd.MM.yyyy HH:mm zzz}     /     {Ollama.Model}     /     {deney.Satirlar.Length} soru", 0, 81);
            Metin($"Giriş tasarrufu {deney.Tasarruf:P2}       Toplam tasarruf {deney.ToplamTasarruf:P2}", 0, 136, font: vurgu);
            Metin($"Seçili kaynakla ortalama süre {deney.OrtalamaMs:N0} ms", 0, 166);
            int[] x = [0, 145, 325, 492, 678];
            void Satir(int y, Font? stil, params string[] alanlar)
            {
                for (int i = 0; i < alanlar.Length; i++)
                    Metin(alanlar[i], x[i], y, x[i + 1] - x[i], stil);
            }
            Satir(225, vurgu, "Konu", "Giriş tokenı", "Çıkış tokenı", "Süre (ms)");
            int y = 266;
            foreach (var s in deney.KonuToplamlari)
            {
                Satir(y, null, AsistanPaneli.Baslik(s.Konu), $"{s.Tam:N0} → {s.Secili:N0}",
                    $"{s.TamCikis:N0} → {s.SeciliCikis:N0}", $"{s.TamMs:N0} → {s.SeciliMs:N0}");
                y += 38;
            }
            Satir(y, vurgu, "Toplam", $"{deney.Once:N0} → {deney.Sonra:N0}",
                $"{deney.Satirlar.Sum(s => s.TamCikis):N0} → {deney.Satirlar.Sum(s => s.SeciliCikis):N0}",
                $"{deney.Satirlar.Sum(s => s.TamMs):N0} → {deney.Satirlar.Sum(s => s.SeciliMs):N0}");
            Metin($"Giriş ve çıkış toplamı    {deney.ToplamOnce:N0} → {deney.ToplamSonra:N0} token", 0, y + 61, font: vurgu);
            Metin("Okun solundaki değer tüm rehberi, sağındaki değer yalnızca seçilen kaynağı gösterir.", 0, y + 110);
            Metin("Her konu dört sorunun toplamıdır. Soruların yarısında önce kısa kaynak kullanıldı.", 0, y + 139);
            Metin("Konu doğruluğu", 0, y + 196, font: vurgu);
            Metin($"İlk {ilk.Dogru}/{ilk.Toplam} ({ilk.Oran:P2})     İkinci {yeni.Dogru}/{yeni.Toplam} ({yeni.Oran:P2})     Kontrol {kontrol.Dogru}/{kontrol.Toplam} ({kontrol.Oran:P2})", 0, y + 225);
            Metin("Doğru konu seçimleri ve konu dışı soruların doğru reddi birlikte sayılır.", 0, y + 254);
            Metin("Kontrol soruları ayrı tutuldu. Qwen yanıtları puanlanmadı.", 0, y + 283);
        };
        belge.CreateDocument();
        belge.ExportToPdf(hedef);
    }
}
