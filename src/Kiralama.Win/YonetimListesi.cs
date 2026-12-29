using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class YonetimListesi : IslemPaneli
{
    private Func<Task>? yenile;
    private string? kayitTuru;
    private IDuzenlenebilir? taslak;
    internal event Func<IDuzenlenebilir, CancellationToken, Task<long>>? Kaydet;
    internal event Func<IDuzenlenebilir, CancellationToken, Task>? Sil;
    internal event Func<long, CancellationToken, Task<byte[]>>? FotografGetir;
    internal event Action<bool>? GezisIzni;

    public YonetimListesi()
    {
        InitializeComponent();
        ekle.Click += (_, _) => Duzenle(null);
        duzenle.Click += (_, _) =>
        {
            if (gridView.GetFocusedRow() is IDuzenlenebilir satir) Duzenle(satir);
        };
        sil.Click += async (_, _) =>
        {
            if (Mesgul || taslak != null || Sil == null || gridView.GetFocusedRow() is not IDuzenlenebilir satir) return;
            if (XtraMessageBox.Show(this, satir.SilmeSorusu, $"{kayitTuru} sil",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                != DialogResult.Yes) return;
            await CalistirAsync(async () =>
            {
                await Sil(satir, Iptal);
                if (!IsDisposed) await YenileAsync();
            });
        };
        yenileDugmesi.Click += async (_, _) =>
        {
            if (taslak != null) OkumayaDon();
            await CalistirAsync(YenileAsync);
        };
        kaydet.Click += async (_, _) => await KaydetAsync();
        fotografGoster.Click += async (_, _) => await CalistirAsync(FotografGosterAsync);
        aramaAlani.EditValueChanged += (_, _) =>
        {
            if (Mesgul || taslak != null) return;
            gridView.ApplyFindFilter(aramaAlani.Text.Trim());
            durum.Text = $"{gridView.DataRowCount} kayıt";
            Komutlar();
        };
        gridView.FocusedRowChanged += (_, _) => Komutlar();
        gridView.ColumnFilterChanged += (_, _) => Komutlar();
    }

    private void Komutlar()
    {
        aramaAlani.Enabled = !Mesgul && taslak == null;
        ekle.Enabled = gridControl.DataSource is IDuzenlenebilir[] && !Mesgul && taslak == null;
        duzenle.Enabled = sil.Enabled = ekle.Enabled && gridView.GetFocusedRow() is IDuzenlenebilir;
        yenileDugmesi.Enabled = !Mesgul;
        kaydet.Enabled = !Mesgul && taslak != null;
        fotografGoster.Enabled = !Mesgul && gridView.GetFocusedRow() is KazaSatiri { FotografSayisi: > 0 };
        yenileDugmesi.Text = taslak == null ? "Yenile" : "Vazgeç";
    }

    private async Task FotografGosterAsync()
    {
        if (FotografGetir == null || gridView.GetFocusedRow() is not KazaSatiri { FotografSayisi: > 0 } kaza)
            return;
        durum.Text = "Fotoğraf yükleniyor…";
        var veri = await FotografGetir(kaza.Id, Iptal);
        Iptal.ThrowIfCancellationRequested();
        durum.Text = $"{gridView.DataRowCount} kayıt";
        HasarFotografi.Goster(this, veri, $"Hasar fotoğrafı • {kaza.Plaka} • Kaza no {kaza.Id}");
    }

    internal async Task ListeleAsync<T>(string baslik, Func<CancellationToken, Task<T[]>> getir)
    {
        if (Mesgul || taslak != null) return;
        sayfaBasligi.Text = baslik;
        bool araclar = typeof(T) == typeof(AracSatiri);
        bool hizmetler = typeof(T) == typeof(HizmetSatiri);
        kayitTuru = araclar ? "Araç" : hizmetler ? "Hizmet" : null;
        ekle.Text = $"{kayitTuru} ekle";
        ekle.Visible = duzenle.Visible = sil.Visible = kaydet.Visible = kayitTuru != null;
        fotografGoster.Visible = typeof(T) == typeof(KazaSatiri);
        yenileDugmesi.Left = kayitTuru != null ? sil.Right + ekle.Left : ekle.Left;
        aramaAlani.Text = "";
        aramaAlani.Properties.NullValuePrompt = araclar
            ? "Araç, plaka, marka veya model ara…" : hizmetler ? "Hizmet ara…" : "Listede ara…";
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

    private void Duzenle(IDuzenlenebilir? satir)
    {
        if (gridControl.DataSource is not IDuzenlenebilir[] || Mesgul || taslak != null) return;
        GezisIzni?.Invoke(false);
        aramaAlani.Text = "";
        // Grid sütunlarını somut satır türünden üretir. Düzenleme asıl kaydı değiştirmez.
        if (gridControl.DataSource is HizmetSatiri[])
            TaslagiGoster(satir is HizmetSatiri hizmet ? hizmet with { } : new HizmetSatiri());
        else
            TaslagiGoster(satir is AracSatiri arac ? arac with { } : new AracSatiri());
        gridView.OptionsBehavior.ReadOnly = false;
        gridView.OptionsBehavior.Editable = true;
        gridView.OptionsCustomization.AllowFilter = false;
        durum.Text = "Hücreleri doldurup Kaydet’e basın. İptal etmek için Vazgeç’i seçin.";
        Komutlar();
        gridControl.Focus();
        gridView.FocusedColumn = gridView.VisibleColumns[0];
        gridView.ShowEditor();
    }

    private void TaslagiGoster<T>(T satir) where T : IDuzenlenebilir
    {
        taslak = satir;
        Goster(new[] { satir });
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
            gridView.FocusedRowHandle = gridView.LocateByValue(nameof(IDuzenlenebilir.Id), id);
            durum.Text = $"{kayitTuru} kaydedildi.   •   {gridView.DataRowCount} kayıt";
        });
    }
}
