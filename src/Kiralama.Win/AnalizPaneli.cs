using System.IO;
using System.Net.Http;
using System.Text.Json;
using DevExpress.XtraEditors;
using Kiralama.Ai;

namespace Kiralama.Win;

public partial class AnalizPaneli : XtraUserControl
{
    private readonly KiralamaAsistani asistan = new();
    private Sinama ilkTest = null!;
    private Sinama yeniTest = null!;
    private Sinama kontrol = null!;
    private Deney deney = Deney.Referans();
    private CancellationTokenSource? islem;
    private sealed record Nokta(string Seri, string Ad, double Deger);

    public AnalizPaneli()
    {
        InitializeComponent();
    }

    internal void Bagla()
    {
        ilkTest = asistan.Sina("test");
        yeniTest = asistan.Sina("yeni");
        kontrol = asistan.Sina("kontrol");
        Disposed += (_, _) => islem?.Cancel();
        VisibleChanged += (_, _) => { if (!Visible) islem?.Cancel(); };
        pdfKaydet.Click += (_, _) => Kaydet();
        yenile.Click += async (_, _) => await Tekrarla();
        tur.SelectedIndexChanged += (_, _) => Ciz();
        tur.SelectedIndex = 0;
        Goster("Kayıtlı deney");
    }

    private void Goster(string kaynakAdi)
    {
        kaynak.Text = $"{kaynakAdi}   ·   {deney.Tarih.LocalDateTime:dd.MM.yyyy HH:mm}   ·   {Ollama.Model}   ·   {deney.Satirlar.Length} soru, {2 * deney.Satirlar.Length} yanıt";
        deger0.Text = $"{deney.Once:N0} → {deney.Sonra:N0}";
        deger1.Text = $"{deney.Tasarruf:P2}";
        deger2.Text = $"{kontrol.Oran:P2}";
        deger2.ToolTip = $"Kontrol kümesinde {kontrol.Dogru}/{kontrol.Toplam} doğru sınıflandırma veya doğru ret";
        deger3.Text = $"{deney.OrtalamaMs:N0} ms";
        durum.Text = $"Konu doğruluğu   İlk {ilkTest.Dogru}/{ilkTest.Toplam}   ·   İkinci {yeniTest.Dogru}/{yeniTest.Toplam}" +
            $"   ·   Kontrol {kontrol.Dogru}/{kontrol.Toplam} ({kontrol.Oran:P2})";
        Ciz();
    }

    private void Kaydet()
    {
        using var secim = new SaveFileDialog
        {
            Filter = "PDF belgesi (*.pdf)|*.pdf",
            FileName = $"Token-Analizi-{deney.Tarih:yyyyMMdd-HHmm}.pdf",
            DefaultExt = "pdf", AddExtension = true, OverwritePrompt = true
        };
        if (secim.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var pdf = new MemoryStream();
            AnalizRaporu.Yaz(pdf, deney, ilkTest, yeniTest, kontrol);
            File.WriteAllBytes(secim.FileName, pdf.ToArray());
            durum.Text = $"PDF kaydedildi. {Path.GetFileName(secim.FileName)}";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException
            or System.Runtime.InteropServices.ExternalException or ArgumentException)
        {
            durum.Text = "PDF kaydedilemedi. Dosya açıksa kapatın veya başka bir klasör seçin.";
        }
    }

    private void Ciz()
    {
        int mod = tur.SelectedIndex;
        var seri = new List<Nokta>();
        if (mod == 4)
        {
            void DogrulukEkle(string kume, string baslik, Sinama sonuc)
            {
                var hatalar = sonuc.Hatalar.ToHashSet();
                foreach (var grup in Veri.Oku(kume).GroupBy(x => x.Konu))
                    seri.Add(new(baslik, AsistanPaneli.Baslik(grup.Key),
                        100d * grup.Count(x => !hatalar.Contains(x.Metin)) / grup.Count()));
            }
            DogrulukEkle("test", "İlk küme (%)", ilkTest);
            DogrulukEkle("yeni", "İkinci (%)", yeniTest);
            DogrulukEkle("kontrol", "Kontrol (%)", kontrol);
        }
        else foreach (var s in deney.KonuToplamlari)
        {
            string ad = AsistanPaneli.Baslik(s.Konu);
            if (mod == 3)
                seri.Add(new("Giriş tasarrufu (%)", ad, Math.Round(100d * (s.Tam - s.Secili) / s.Tam, 2)));
            else
            {
                seri.Add(new("Tüm kaynaklar", ad, mod == 2 ? s.TamMs : mod == 1 ? s.TamCikis : s.Tam));
                seri.Add(new("TF-IDF ile seçilen kaynak", ad, mod == 2 ? s.SeciliMs : mod == 1 ? s.SeciliCikis : s.Secili));
            }
        }
        detay.Text = mod switch
        {
            1 => $"Üretilen token toplamı   {deney.Satirlar.Sum(x => x.TamCikis)} → {deney.Satirlar.Sum(x => x.SeciliCikis)}",
            2 => $"Grafikte konu toplamları   ·   Soru başına ortalama   {deney.Satirlar.Average(x => x.TamMs):N0} → {deney.OrtalamaMs:N0} ms",
            3 => $"Giriş ve çıkış toplamı   {deney.ToplamOnce:N0} → {deney.ToplamSonra:N0}  ({deney.ToplamTasarruf:P2} azalma)",
            4 => "Her grupta sırasıyla 4, 6 ve 5 soru var. Kart kontrol kümesini gösterir.",
            _ => "Her soruda aynı model ve aynı talimat kullanıldı."
        };
        grafik.DataSource = seri;
    }

    private async Task Tekrarla()
    {
        if (islem != null) { islem.Cancel(); return; }
        using var cts = new CancellationTokenSource();
        islem = cts;
        yenile.Text = "Durdur";
        pdfKaydet.Enabled = false;
        durum.Text = "Yerel model hazırlanıyor. Karşılaştırma birkaç dakika sürebilir.";
        var ilerleme = new Progress<int>(n =>
        {
            if (islem == cts && !IsDisposed) durum.Text = $"{n}/{KiralamaAsistani.DeneySoruSayisi} soru karşılaştırıldı…";
        });
        try
        {
            var sonuc = await asistan.OlcAsync(ilerleme, cts.Token);
            cts.Token.ThrowIfCancellationRequested();
            deney = sonuc;
            Goster("Bu oturumdaki deney");
        }
        catch (Exception e) when (e is HttpRequestException or JsonException or IOException
            or InvalidDataException or OperationCanceledException)
        {
            if (!IsDisposed) durum.Text = cts.IsCancellationRequested ? "Deney durduruldu. Önceki ölçüm korundu."
                : "Deney tamamlanamadı. Yerel Ollama ve qwen3.5:4b kurulumunu kontrol edin. Önceki ölçüm korundu.";
        }
        finally
        {
            islem = null;
            if (!IsDisposed)
            {
                yenile.Text = "Deneyi tekrarla";
                pdfKaydet.Enabled = true;
            }
        }
    }
}
