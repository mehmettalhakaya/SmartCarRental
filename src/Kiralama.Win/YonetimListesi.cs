using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class YonetimListesi : IslemPaneli
{
    private Func<Task>? yenile;
    private bool araclar;
    private AracSatiri? taslak;
    internal event Func<AracSatiri, CancellationToken, Task<long>>? Kaydet;
    internal event Func<long, CancellationToken, Task>? Sil;
    internal event Action<bool>? GezisIzni;

    public YonetimListesi()
    {
        InitializeComponent();
        ekle.Click += (_, _) => Duzenle(new AracSatiri());
        duzenle.Click += (_, _) =>
        {
            if (gridView.GetFocusedRow() is AracSatiri arac) Duzenle(arac);
        };
        sil.Click += async (_, _) =>
        {
            if (Mesgul || Sil == null || gridView.GetFocusedRow() is not AracSatiri arac) return;
            if (XtraMessageBox.Show(this, $"{arac.Plaka} plakalı araç silinsin mi?", "Araç sil",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                != DialogResult.Yes) return;
            await CalistirAsync(async () =>
            {
                await Sil(arac.Id, Iptal);
                if (!IsDisposed) await YenileAsync();
            });
        };
        yenileDugmesi.Click += async (_, _) =>
        {
            if (taslak != null) OkumayaDon();
            await CalistirAsync(YenileAsync);
        };
        kaydet.Click += async (_, _) => await KaydetAsync();
        aramaAlani.EditValueChanged += (_, _) =>
        {
            if (Mesgul || taslak != null) return;
            gridView.ApplyFindFilter(aramaAlani.Text.Trim());
            durum.Text = $"{gridView.DataRowCount} kayıt";
            Komutlar();
        };
        gridView.FocusedRowChanged += (_, _) => Komutlar();
    }

    private void Komutlar()
    {
        aramaAlani.Enabled = !Mesgul && taslak == null;
        ekle.Enabled = araclar && !Mesgul && taslak == null;
        duzenle.Enabled = sil.Enabled = ekle.Enabled && gridView.GetFocusedRow() is AracSatiri;
        yenileDugmesi.Enabled = !Mesgul;
        kaydet.Enabled = !Mesgul && taslak != null;
        yenileDugmesi.Text = taslak == null ? "Yenile" : "Vazgeç";
    }

    internal async Task ListeleAsync<T>(string baslik, Func<CancellationToken, Task<T[]>> getir)
    {
        if (Mesgul) return;
        sayfaBasligi.Text = baslik;
        araclar = typeof(T) == typeof(AracSatiri);
        ekle.Visible = duzenle.Visible = sil.Visible = araclar;
        kaydet.Visible = araclar;
        yenileDugmesi.Left = araclar ? sil.Right + ekle.Left : ekle.Left;
        aramaAlani.Text = "";
        aramaAlani.Properties.NullValuePrompt = araclar
            ? "Araç, plaka, marka veya model ara…" : "Listede ara…";
        yenile = async () =>
        {
            var liste = await getir(Iptal);
            if (IsDisposed) return;
            Goster(liste);
            durum.Text = liste.Length == 0 ? "Henüz kayıt yok." : $"{liste.Length} kayıt";
        };
        await CalistirAsync(YenileAsync);
    }

    private async Task YenileAsync()
    {
        if (yenile == null) return;
        aramaAlani.Text = "";
        gridControl.DataSource = null;
        gridView.Columns.Clear();
        durum.Text = "Yükleniyor…";
        await yenile();
    }

    private void Goster<T>(T[] liste)
    {
        gridControl.BeginUpdate();
        gridView.ApplyFindFilter("");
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

    protected override void MesgulDegisti(bool mesgul)
    {
        gridControl.Enabled = !mesgul;
        GezisIzni?.Invoke(!mesgul && taslak == null);
        Komutlar();
    }

    protected override void HataGoster(string mesaj) => durum.Text = mesaj;

    private void Duzenle(AracSatiri arac)
    {
        if (!araclar || Mesgul || taslak != null) return;
        GezisIzni?.Invoke(false);
        aramaAlani.Text = "";
        taslak = arac with { };
        Goster(new[] { taslak });
        gridView.OptionsBehavior.ReadOnly = false;
        gridView.OptionsBehavior.Editable = true;
        gridView.OptionsCustomization.AllowFilter = false;
        durum.Text = "Hücreleri doldurup Kaydet’e basın. İptal etmek için Vazgeç’i seçin.";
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
        if (Mesgul || taslak == null || Kaydet == null) return;
        if (!gridView.PostEditor() || !gridView.UpdateCurrentRow())
        {
            durum.Text = "Hücredeki değeri kontrol edin.";
            return;
        }
        await CalistirAsync(async () =>
        {
            long id = await Kaydet(taslak, Iptal);
            if (IsDisposed) return;
            OkumayaDon();
            await YenileAsync();
            if (IsDisposed) return;
            gridView.FocusedRowHandle = gridView.LocateByValue(nameof(AracSatiri.Id), id);
            durum.Text = $"Araç kaydedildi.   •   {gridView.DataRowCount} kayıt";
        });
    }
}
