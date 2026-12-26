using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class YonetimListesi : XtraUserControl
{
    private readonly CancellationTokenSource iptal = new();
    private Func<Task>? yenile;
    private bool mesgul;
    private bool araclar;
    private AracSatiri? taslak;
    internal event Func<AracSatiri, CancellationToken, Task<long>>? Kaydet;
    internal event Func<long, CancellationToken, Task>? Sil;
    internal event Action<string>? OturumuKapat;
    internal event Action<bool>? GezisIzni;

    public YonetimListesi()
    {
        InitializeComponent();
        Disposed += (_, _) => iptal.Cancel();
        bbiNew.ItemClick += (_, _) => Duzenle(new AracSatiri());
        bbiEdit.ItemClick += (_, _) =>
        {
            if (gridView.GetFocusedRow() is AracSatiri arac) Duzenle(arac);
        };
        bbiDelete.ItemClick += async (_, _) =>
        {
            if (mesgul || Sil == null || gridView.GetFocusedRow() is not AracSatiri arac) return;
            if (XtraMessageBox.Show(this, $"{arac.Plaka} plakalı araç silinsin mi?", "Araç sil",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                != DialogResult.Yes) return;
            await CalistirAsync(async () =>
            {
                await Sil(arac.Id, iptal.Token);
                if (!IsDisposed) await YenileAsync();
            });
        };
        bbiRefresh.ItemClick += async (_, _) =>
        {
            if (taslak != null) OkumayaDon();
            await CalistirAsync(YenileAsync);
        };
        bbiKaydet.ItemClick += async (_, _) => await KaydetAsync();
        gridView.FocusedRowChanged += (_, _) => Komutlar();
    }

    private void Komutlar()
    {
        bbiNew.Enabled = araclar && !mesgul && taslak == null;
        bbiEdit.Enabled = bbiDelete.Enabled = bbiNew.Enabled && gridView.GetFocusedRow() is AracSatiri;
        bbiRefresh.Enabled = !mesgul;
        bbiKaydet.Enabled = !mesgul && taslak != null;
        bbiRefresh.Caption = taslak == null ? "Yenile" : "Vazgeç";
    }

    internal async Task ListeleAsync<T>(string baslik, Func<CancellationToken, Task<T[]>> getir)
    {
        if (mesgul) return;
        ribbonPage1.Text = baslik;
        araclar = typeof(T) == typeof(AracSatiri);
        bbiNew.Visibility = bbiEdit.Visibility = bbiDelete.Visibility = araclar
            ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
        ribbonPageGroup2.Visible = araclar;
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
            if (gridView.Columns[nameof(KazaSatiri.Tarih)] is { } tarih)
            {
                tarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            }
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
                GezisIzni?.Invoke(taslak == null);
                Komutlar();
            }
        }
    }

    private void Duzenle(AracSatiri arac)
    {
        if (!araclar || mesgul || taslak != null) return;
        GezisIzni?.Invoke(false);
        taslak = arac with { };
        Goster(new[] { taslak });
        gridView.OptionsBehavior.ReadOnly = false;
        gridView.OptionsBehavior.Editable = true;
        gridView.OptionsCustomization.AllowFilter = false;
        bsiRecordsCount.Caption = "Hücreleri doldurup Kaydet’e basın. İptal etmek için Vazgeç’i seçin.";
        Komutlar();
        gridControl.Focus();
        gridView.FocusedColumn = gridView.Columns[nameof(arac.Plaka)];
        gridView.ShowEditor();
    }

    private void OkumayaDon()
    {
        gridView.HideEditor();
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsBehavior.ReadOnly = true;
        gridView.OptionsCustomization.AllowFilter = true;
        taslak = null;
    }

    private async Task KaydetAsync()
    {
        if (mesgul || taslak == null || Kaydet == null) return;
        if (!gridView.PostEditor() || !gridView.UpdateCurrentRow())
        {
            bsiRecordsCount.Caption = "Hücredeki değeri kontrol edin.";
            return;
        }
        await CalistirAsync(async () =>
        {
            long id = await Kaydet(taslak, iptal.Token);
            if (IsDisposed) return;
            OkumayaDon();
            await YenileAsync();
            if (IsDisposed) return;
            gridView.FocusedRowHandle = gridView.LocateByValue(nameof(AracSatiri.Id), id);
            bsiRecordsCount.Caption = $"Araç kaydedildi.   •   {gridView.DataRowCount} kayıt";
        });
    }
}
