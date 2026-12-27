using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class KiralamaPaneli : XtraUserControl
{
    private readonly CancellationTokenSource kapanis = new();
    private IKiralamaServisi servis = null!;
    private Oturum oturum = null!;
    private KiralamaAraligi? arama;
    private HizmetSatiri[] ekler = [];
    private Kiralamam? bildirim;
    private bool gecmis;
    private bool mesgul;
    internal event Action<string>? OturumuKapat;
    internal event Action<bool>? GezisIzni;
    private CancellationToken Iptal => kapanis.Token;
    private Kiralamam? Secili => gridView.GetFocusedRow() as Kiralamam;

    public KiralamaPaneli()
    {
        InitializeComponent();
    }

    internal void Bagla(Oturum kullanici, IKiralamaServisi hizmet)
    {
        oturum = kullanici;
        servis = hizmet;
        Disposed += (_, _) => kapanis.Cancel();
        dateEdit1.DateTime = Turkiye.Simdi.Date;
        dateEdit2.DateTime = dateEdit1.DateTime.AddDays(1);
        dateEdit1.EditValueChanged += TarihDegisti;
        dateEdit2.EditValueChanged += TarihDegisti;
        checkedComboBoxEdit1.EditValueChanged += (_, _) => Goster();
        gridView.FocusedRowChanged += (_, _) => Goster();
        bbiKaydet.ItemClick += async (_, _) => await Kirala();
        bbiDelete.ItemClick += async (_, _) => await IptalEt();
        bbiNew.ItemClick += async (_, _) => await AcAsync(false);
        bbiRefresh.ItemClick += async (_, _) => await AcAsync(gecmis);
    }

    private void TarihDegisti(object? sender, EventArgs e)
    {
        if (mesgul || gecmis) return;
        arama = null;
        gridControl.DataSource = null;
        Goster();
    }

    internal Task AcAsync(bool rezervasyonlar) => Calistir(async () =>
    {
        gecmis = rezervasyonlar;
        await Yukle();
    });

    private async Task Yukle()
    {
        arama = null;
        gridControl.DataSource = null;
        gridView.Columns.Clear();
        gridView.ActiveFilter.Clear();
        bsiRecordsCount.Caption = "Yükleniyor…";
        if (gecmis)
        {
            var liste = await servis.GecmisAsync(oturum, Iptal);
            Iptal.ThrowIfCancellationRequested();
            gridControl.DataSource = liste;
        }
        else
        {
            var alis = DateOnly.FromDateTime(dateEdit1.DateTime);
            var iade = DateOnly.FromDateTime(dateEdit2.DateTime);
            if (alis < Turkiye.Bugun || iade <= alis)
                throw new HesapHatasi("Alış bugünden önce olamaz. İade alıştan sonra olmalı.");
            var aralik = new KiralamaAraligi(alis, iade);
            var sonuc = await servis.AraAsync(oturum, aralik, Iptal);
            Iptal.ThrowIfCancellationRequested();
            checkedComboBoxEdit1.EditValue = null;
            checkedComboBoxEdit1.Properties.Items.Clear();
            ekler = sonuc.Hizmetler;
            foreach (var hizmet in ekler)
                checkedComboBoxEdit1.Properties.Items.Add(hizmet.Id, $"{hizmet.Ad}  •  {hizmet.Bedel:N2} ₺", CheckState.Unchecked, true);
            gridControl.DataSource = sonuc.Araclar;
            arama = aralik;
        }
        gridView.PopulateColumns();
        var sutun = gridView.Columns[gecmis ? "Toplam" : "GunlukBedel"];
        if (sutun != null)
        {
            sutun.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            sutun.DisplayFormat.FormatString = "n2";
        }
    }

    private KiralamaTalebi? Talep()
    {
        if (gecmis || arama == null || gridView.GetFocusedRow() is not AracSatiri arac) return null;
        var secim = checkedComboBoxEdit1.Properties.Items.Cast<DevExpress.XtraEditors.Controls.CheckedListBoxItem>()
            .Where(x => x.CheckState == CheckState.Checked).Select(x => Convert.ToInt64(x.Value)).ToHashSet();
        return KiralamaTalebi.Hazirla(arac, arama, ekler.Where(h => secim.Contains(h.Id)));
    }

    private void Goster()
    {
        if (mesgul || IsDisposed) return;
        bool hasar = bildirim != null;
        ribbonPage1.Text = hasar ? "Hasar bildirimi" : gecmis ? "Rezervasyonlarım" : "Araç kirala";
        labelControl1.Visible = dateEdit1.Visible = !gecmis || hasar;
        labelControl2.Visible = !gecmis || hasar;
        labelControl1.Text = hasar ? "Olay zamanı (Türkiye)" : "Alış tarihi";
        labelControl2.Text = hasar ? "Hasar açıklaması" : "İade tarihi";
        dateEdit2.Visible = labelControl3.Visible = checkedComboBoxEdit1.Visible = !gecmis;
        hasarAciklamasi.Visible = hasar;
        checkedComboBoxEdit1.Enabled = arama != null;
        gridControl.Enabled = !hasar;
        bbiNew.Visibility = gecmis ? BarItemVisibility.Never : BarItemVisibility.Always;
        bbiEdit.Visibility = bbiDelete.Visibility = gecmis && !hasar ? BarItemVisibility.Always : BarItemVisibility.Never;
        bbiEdit.Enabled = Secili?.Bildirilebilir == true;
        bbiDelete.Enabled = Secili?.IptalEdilebilir == true;
        bbiRefresh.Caption = hasar ? "Vazgeç" : "Yenile";
        ribbonPageGroup2.Visible = !gecmis || hasar;
        bbiKaydet.Caption = hasar ? "Fotoğraf seç ve gönder" : "Rezervasyon yap";
        var talep = Talep();
        bbiKaydet.Enabled = talep != null || hasar;
        bsiRecordsCount.Caption = hasar ? $"#{bildirim!.Id} • {bildirim.Plaka}   |   JPEG veya PNG, en fazla 5 MB"
            : gecmis ? (gridView.DataRowCount == 0 ? "Henüz rezervasyonunuz yok." : $"{gridView.DataRowCount} rezervasyon")
            : talep != null ? $"{gridView.DataRowCount} araç   •   {arama!.GunSayisi} gün   •   Ek hizmetler dahil toplam {talep.Toplam:N2} ₺"
            : arama == null ? "Tarihleri seçip Araç bul düğmesine basın." : "Bu tarihler için müsait araç bulunamadı.";
    }

    private async Task Calistir(Func<Task> islem)
    {
        if (mesgul || IsDisposed) return;
        mesgul = true;
        Enabled = false;
        GezisIzni?.Invoke(false);
        string? hata = null;
        try { await islem(); }
        catch (OturumGecersiz e) { if (!IsDisposed) OturumuKapat?.Invoke(e.Message); }
        catch (HesapHatasi e) { hata = e.Message; }
        catch (OperationCanceledException) when (kapanis.IsCancellationRequested) { }
        finally
        {
            mesgul = false;
            if (!IsDisposed)
            {
                Enabled = true;
                GezisIzni?.Invoke(bildirim == null);
                Goster();
                if (hata != null) bsiRecordsCount.Caption = hata;
            }
        }
    }

    private bool Onay(string mesaj, string baslik) =>
        XtraMessageBox.Show(this, mesaj, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    private async Task Kirala()
    {
        if (Talep() is not { } talep || gridView.GetFocusedRow() is not AracSatiri arac) return;
        var bilgi = $"{arac.Marka} {arac.Model} • {arac.Plaka}\n{talep.Alis:dd.MM.yyyy} – {talep.Iade:dd.MM.yyyy}\n" +
            $"Ek hizmetler dahil toplam {talep.Toplam:N2} ₺\nRezervasyonu onaylıyor musunuz?";
        if (!Onay(bilgi, "Rezervasyon yap")) return;
        await Calistir(async () =>
        {
            var id = await servis.KiralaAsync(oturum, talep, Iptal);
            Iptal.ThrowIfCancellationRequested();
            gecmis = true;
            await Yukle();
            gridView.FocusedRowHandle = gridView.LocateByValue(nameof(Kiralamam.Id), id);
        });
    }

    private async Task IptalEt()
    {
        if (Secili is not { IptalEdilebilir: true } kayit ||
            !Onay($"#{kayit.Id} • {kayit.Plaka} rezervasyonu iptal edilsin mi?", "Rezervasyon iptali")) return;
        await Calistir(async () =>
        {
            await servis.IptalAsync(oturum, kayit.Id, Iptal);
            Iptal.ThrowIfCancellationRequested();
            await Yukle();
        });
    }
}
