using System.Diagnostics;
using DevExpress.XtraEditors;
using Kiralama.Ai;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class AsistanPaneli : XtraUserControl
{
    private readonly KiralamaAsistani asistan = new();
    private CancellationTokenSource? islem;

    public AsistanPaneli()
    {
        InitializeComponent();
    }

    internal static string Baslik(string konu) => konu switch
    {
        "musaitlik" => "Müsaitlik", "ucret" => "Ücret", "iptal" => "İptal",
        "hasar" => "Hasar", "hizmet" => "Ek hizmet", "sifre" => "Şifre",
        "kayit" => "Geçmiş", _ => "Diğer"
    };

    internal void Bagla(Func<string, CancellationToken, Task<string>> ozet, Action<string> kapat)
    {
        sor.Click += async (_, _) => await Calistir(false);
        acikla.Click += async (_, _) => await Calistir(true);
        durdur.Click += (_, _) => islem?.Cancel();
        Disposed += (_, _) => islem?.Cancel();
        VisibleChanged += (_, _) => { if (!Visible) islem?.Cancel(); };
        soru.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            sor.PerformClick();
        };

        async Task Calistir(bool qwen)
        {
            if (islem != null) return;
            string metin = soru.Text.Trim();
            if (metin.Length == 0) { sayac.Text = "Önce bir soru yazın."; soru.Focus(); return; }
            using var kaynak = new CancellationTokenSource();
            islem = kaynak;
            var ct = kaynak.Token;
            var saat = Stopwatch.StartNew();
            sor.Enabled = acikla.Enabled = soru.Enabled = false;
            durdur.Enabled = true;
            cevap.Text = "";
            konu.Text = "Yanıt";
            sayac.Text = qwen ? "Konu seçiliyor ve yerel Qwen bekleniyor…" : "Yanıt hazırlanıyor…";
            try
            {
                var yanit = await asistan.SorAsync(metin, qwen, ct);
                ct.ThrowIfCancellationRequested();
                string guncel = "";
                if (yanit.Konu != null)
                {
                    try { guncel = await ozet(yanit.Konu, ct); }
                    catch (HesapHatasi e) { guncel = $"Güncel bilgiler alınamadı. {e.Message}"; }
                }
                ct.ThrowIfCancellationRequested();
                konu.Text = yanit.Konu == null ? "Soruyu netleştirelim" : Baslik(yanit.Konu);
                var bolumler = new List<string>();
                if (!string.IsNullOrEmpty(guncel)) bolumler.Add(guncel);
                if (yanit.Aciklama != null) bolumler.Add("Qwen açıklaması\r\n" + yanit.Aciklama);
                bolumler.Add((yanit.Konu == null ? "" : "Kiralama rehberi\r\n") + yanit.Kaynak);
                cevap.Text = string.Join("\r\n\r\n", bolumler);
                cevap.SelectionStart = 0;
                string token = yanit.Giris == null ? "Token sayısı alınamadı"
                    : $"{yanit.Giris} giriş  ·  {yanit.Cikis} çıkış tokenı";
                sayac.Text = $"{yanit.Durum}   /   {token}   /   {saat.Elapsed.TotalMilliseconds:N0} ms";
            }
            catch (OturumGecersiz e) { if (!IsDisposed) kapat(e.Message); }
            catch (OperationCanceledException) { if (!IsDisposed) sayac.Text = "İşlem durduruldu."; }
            finally
            {
                islem = null;
                if (!IsDisposed)
                {
                    durdur.Enabled = false;
                    sor.Enabled = acikla.Enabled = soru.Enabled = true;
                    if (Visible) soru.Focus();
                }
            }
        }
    }
}
