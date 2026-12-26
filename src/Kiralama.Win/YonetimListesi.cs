using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class YonetimListesi : XtraUserControl
{
    private readonly CancellationTokenSource iptal = new();
    private Func<Task>? yenile;
    private bool mesgul;
    private bool araclar;
    internal event Action<string>? OturumuKapat;
    internal event Action<bool>? GezisIzni;

    public YonetimListesi()
    {
        InitializeComponent();
        Disposed += (_, _) => iptal.Cancel();
        bbiRefresh.ItemClick += async (_, _) => await CalistirAsync(YenileAsync);
        gridView.FocusedRowChanged += (_, _) => Komutlar();
    }

    private void Komutlar()
    {
        bbiNew.Enabled = araclar && !mesgul;
        bbiEdit.Enabled = bbiDelete.Enabled = bbiNew.Enabled && gridView.GetFocusedRow() is AracSatiri;
        bbiRefresh.Enabled = !mesgul;
        bbiKaydet.Enabled = false;
    }

    internal async Task ListeleAsync<T>(string baslik, Func<CancellationToken, Task<T[]>> getir)
    {
        if (mesgul) return;
        ribbonPage1.Text = baslik;
        araclar = typeof(T) == typeof(AracSatiri);
        yenile = async () =>
        {
            var liste = await getir(iptal.Token);
            if (IsDisposed) return;
            Goster(liste);
            bsiRecordsCount.Caption = liste.Length == 0 ? "Henüz kayıt yok." : $"{liste.Length} kayıt";
        };
        await CalistirAsync(YenileAsync);
    }

    private async Task YenileAsync()
    {
        if (yenile == null) return;
        gridControl.DataSource = null;
        gridView.Columns.Clear();
        bsiRecordsCount.Caption = "Yükleniyor…";
        await yenile();
    }

    private void Goster<T>(T[] liste)
    {
        gridControl.BeginUpdate();
        try
        {
            gridView.ActiveFilter.Clear();
            gridView.Columns.Clear();
            gridControl.DataSource = liste;
            gridView.PopulateColumns();
            foreach (var alan in new[] { "GunlukBedel", "Bedel", "Toplam" })
            {
                var sutun = gridView.Columns[alan];
                if (sutun == null) continue;
                sutun.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                sutun.DisplayFormat.FormatString = "n2";
            }
        }
        finally { gridControl.EndUpdate(); }
    }

    private async Task CalistirAsync(Func<Task> islem)
    {
        if (mesgul || IsDisposed) return;
        mesgul = true;
        GezisIzni?.Invoke(false);
        Komutlar();
        gridControl.Enabled = false;
        try { await islem(); }
        catch (OturumGecersiz hata) { if (!IsDisposed) OturumuKapat?.Invoke(hata.Message); }
        catch (HesapHatasi hata) { if (!IsDisposed) bsiRecordsCount.Caption = hata.Message; }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested) { }
        finally
        {
            mesgul = false;
            if (!IsDisposed)
            {
                gridControl.Enabled = true;
                GezisIzni?.Invoke(true);
                Komutlar();
            }
        }
    }
}
