using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.Utils;

namespace Kiralama.Win;

partial class KullaniciFormu
{
    private System.ComponentModel.IContainer components;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KullaniciFormu));
        icerik = new PanelControl();
        kiralamaPaneli1 = new KiralamaPaneli();
        asistanPaneli1 = new AsistanPaneli();
        profilAyarlari1 = new ProfilAyarlari();
        yanMenu = new PanelControl();
        menuDugmesi = new SimpleButton();
        menuCizgisi = new PanelControl();
        araclarMenusu = new SimpleButton();
        rezervasyonlarMenusu = new SimpleButton();
        asistanMenusu = new SimpleButton();
        hesapMenusu = new SimpleButton();
        ustCubuk = new PencereBasligi();
        ((System.ComponentModel.ISupportInitialize)icerik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)yanMenu).BeginInit();
        ((System.ComponentModel.ISupportInitialize)menuCizgisi).BeginInit();
        SuspendLayout();
        icerik.SuspendLayout();
        yanMenu.SuspendLayout();
        menuCizgisi.SuspendLayout();
        // icerik
        icerik.Name = "icerik";
        icerik.Location = new Point(240, 58);
        icerik.Size = new Size(920, 644);
        icerik.TabIndex = 1;
        icerik.Dock = DockStyle.Fill;
        icerik.BorderStyle = BorderStyles.NoBorder;
        icerik.Appearance.BackColor = Color.FromArgb(243, 247, 253);
        icerik.Appearance.Options.UseBackColor = true;
        icerik.Controls.Add(kiralamaPaneli1);
        icerik.Controls.Add(asistanPaneli1);
        icerik.Controls.Add(profilAyarlari1);
        // kiralamaPaneli1
        kiralamaPaneli1.Name = "kiralamaPaneli1";
        kiralamaPaneli1.Location = new Point(0, 0);
        kiralamaPaneli1.Size = new Size(920, 644);
        kiralamaPaneli1.TabIndex = 2;
        kiralamaPaneli1.Dock = DockStyle.Fill;
        // asistanPaneli1
        asistanPaneli1.Name = "asistanPaneli1";
        asistanPaneli1.Location = new Point(0, 0);
        asistanPaneli1.Size = new Size(920, 644);
        asistanPaneli1.TabIndex = 3;
        asistanPaneli1.Dock = DockStyle.Fill;
        asistanPaneli1.Visible = false;
        // profilAyarlari1
        profilAyarlari1.Name = "profilAyarlari1";
        profilAyarlari1.Location = new Point(0, 0);
        profilAyarlari1.Size = new Size(920, 644);
        profilAyarlari1.TabIndex = 4;
        profilAyarlari1.Dock = DockStyle.Fill;
        profilAyarlari1.Visible = false;
        // yanMenu
        yanMenu.Name = "yanMenu";
        yanMenu.Location = new Point(0, 58);
        yanMenu.Size = new Size(240, 644);
        yanMenu.TabIndex = 5;
        yanMenu.Dock = DockStyle.Left;
        yanMenu.BorderStyle = BorderStyles.NoBorder;
        yanMenu.Appearance.BackColor = Color.FromArgb(3, 34, 70);
        yanMenu.Appearance.Options.UseBackColor = true;
        yanMenu.Controls.Add(menuDugmesi);
        yanMenu.Controls.Add(menuCizgisi);
        yanMenu.Controls.Add(araclarMenusu);
        yanMenu.Controls.Add(rezervasyonlarMenusu);
        yanMenu.Controls.Add(asistanMenusu);
        yanMenu.Controls.Add(hesapMenusu);
        // menuDugmesi
        menuDugmesi.Name = "menuDugmesi";
        menuDugmesi.Location = new Point(0, 0);
        menuDugmesi.Size = new Size(240, 62);
        menuDugmesi.TabIndex = 6;
        menuDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        menuDugmesi.Text = "Kullanıcı";
        menuDugmesi.ButtonStyle = BorderStyles.NoBorder;
        menuDugmesi.AllowFocus = true;
        menuDugmesi.ShowFocusRectangle = DefaultBoolean.False;
        menuDugmesi.Appearance.BackColor = Color.FromArgb(3, 34, 70);
        menuDugmesi.Appearance.Options.UseBackColor = true;
        menuDugmesi.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        menuDugmesi.Appearance.Options.UseForeColor = true;
        menuDugmesi.Appearance.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Regular);
        menuDugmesi.Appearance.Options.UseFont = true;
        menuDugmesi.AppearanceHovered.BackColor = Color.FromArgb(16, 59, 105);
        menuDugmesi.AppearanceHovered.Options.UseBackColor = true;
        menuDugmesi.AppearanceHovered.ForeColor = Color.FromArgb(255, 255, 255);
        menuDugmesi.AppearanceHovered.Options.UseForeColor = true;
        menuDugmesi.AppearancePressed.BackColor = Color.FromArgb(7, 95, 229);
        menuDugmesi.AppearancePressed.Options.UseBackColor = true;
        menuDugmesi.AppearancePressed.ForeColor = Color.FromArgb(255, 255, 255);
        menuDugmesi.AppearancePressed.Options.UseForeColor = true;
        menuDugmesi.ImageOptions.Image = (Image)resources.GetObject("menuDugmesi.ImageOptions.Image");
        menuDugmesi.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        menuDugmesi.ImageOptions.ImageToTextIndent = 10;
        menuDugmesi.Appearance.Options.UseTextOptions = true;
        menuDugmesi.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
        menuDugmesi.Padding = new Padding(23, 0, 0, 0);
        menuDugmesi.ImageOptions.ImageToTextIndent = 16;
        // menuCizgisi
        menuCizgisi.Name = "menuCizgisi";
        menuCizgisi.Location = new Point(0, 62);
        menuCizgisi.Size = new Size(240, 1);
        menuCizgisi.TabIndex = 7;
        menuCizgisi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        menuCizgisi.BorderStyle = BorderStyles.NoBorder;
        menuCizgisi.Appearance.BackColor = Color.FromArgb(17, 55, 93);
        menuCizgisi.Appearance.Options.UseBackColor = true;
        // araclarMenusu
        araclarMenusu.Name = "araclarMenusu";
        araclarMenusu.Location = new Point(0, 82);
        araclarMenusu.Size = new Size(240, 51);
        araclarMenusu.TabIndex = 8;
        araclarMenusu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        araclarMenusu.Text = "Ana sayfa";
        araclarMenusu.ButtonStyle = BorderStyles.NoBorder;
        araclarMenusu.AllowFocus = true;
        araclarMenusu.ShowFocusRectangle = DefaultBoolean.False;
        araclarMenusu.Appearance.BackColor = Color.FromArgb(3, 34, 70);
        araclarMenusu.Appearance.Options.UseBackColor = true;
        araclarMenusu.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        araclarMenusu.Appearance.Options.UseForeColor = true;
        araclarMenusu.Appearance.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular);
        araclarMenusu.Appearance.Options.UseFont = true;
        araclarMenusu.AppearanceHovered.BackColor = Color.FromArgb(16, 59, 105);
        araclarMenusu.AppearanceHovered.Options.UseBackColor = true;
        araclarMenusu.AppearanceHovered.ForeColor = Color.FromArgb(255, 255, 255);
        araclarMenusu.AppearanceHovered.Options.UseForeColor = true;
        araclarMenusu.AppearancePressed.BackColor = Color.FromArgb(7, 95, 229);
        araclarMenusu.AppearancePressed.Options.UseBackColor = true;
        araclarMenusu.AppearancePressed.ForeColor = Color.FromArgb(255, 255, 255);
        araclarMenusu.AppearancePressed.Options.UseForeColor = true;
        araclarMenusu.ImageOptions.Image = (Image)resources.GetObject("araclarMenusu.ImageOptions.Image");
        araclarMenusu.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        araclarMenusu.ImageOptions.ImageToTextIndent = 10;
        araclarMenusu.Appearance.Options.UseTextOptions = true;
        araclarMenusu.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
        araclarMenusu.Padding = new Padding(23, 0, 0, 0);
        araclarMenusu.ImageOptions.ImageToTextIndent = 16;
        // rezervasyonlarMenusu
        rezervasyonlarMenusu.Name = "rezervasyonlarMenusu";
        rezervasyonlarMenusu.Location = new Point(0, 133);
        rezervasyonlarMenusu.Size = new Size(240, 51);
        rezervasyonlarMenusu.TabIndex = 9;
        rezervasyonlarMenusu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        rezervasyonlarMenusu.Text = "Rezervasyonlarım";
        rezervasyonlarMenusu.ButtonStyle = BorderStyles.NoBorder;
        rezervasyonlarMenusu.AllowFocus = true;
        rezervasyonlarMenusu.ShowFocusRectangle = DefaultBoolean.False;
        rezervasyonlarMenusu.Appearance.BackColor = Color.FromArgb(3, 34, 70);
        rezervasyonlarMenusu.Appearance.Options.UseBackColor = true;
        rezervasyonlarMenusu.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        rezervasyonlarMenusu.Appearance.Options.UseForeColor = true;
        rezervasyonlarMenusu.Appearance.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular);
        rezervasyonlarMenusu.Appearance.Options.UseFont = true;
        rezervasyonlarMenusu.AppearanceHovered.BackColor = Color.FromArgb(16, 59, 105);
        rezervasyonlarMenusu.AppearanceHovered.Options.UseBackColor = true;
        rezervasyonlarMenusu.AppearanceHovered.ForeColor = Color.FromArgb(255, 255, 255);
        rezervasyonlarMenusu.AppearanceHovered.Options.UseForeColor = true;
        rezervasyonlarMenusu.AppearancePressed.BackColor = Color.FromArgb(7, 95, 229);
        rezervasyonlarMenusu.AppearancePressed.Options.UseBackColor = true;
        rezervasyonlarMenusu.AppearancePressed.ForeColor = Color.FromArgb(255, 255, 255);
        rezervasyonlarMenusu.AppearancePressed.Options.UseForeColor = true;
        rezervasyonlarMenusu.ImageOptions.Image = (Image)resources.GetObject("rezervasyonlarMenusu.ImageOptions.Image");
        rezervasyonlarMenusu.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        rezervasyonlarMenusu.ImageOptions.ImageToTextIndent = 10;
        rezervasyonlarMenusu.Appearance.Options.UseTextOptions = true;
        rezervasyonlarMenusu.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
        rezervasyonlarMenusu.Padding = new Padding(23, 0, 0, 0);
        rezervasyonlarMenusu.ImageOptions.ImageToTextIndent = 16;
        // asistanMenusu
        asistanMenusu.Name = "asistanMenusu";
        asistanMenusu.Location = new Point(0, 184);
        asistanMenusu.Size = new Size(240, 51);
        asistanMenusu.TabIndex = 10;
        asistanMenusu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        asistanMenusu.Text = "Kiralama asistanı";
        asistanMenusu.ButtonStyle = BorderStyles.NoBorder;
        asistanMenusu.AllowFocus = true;
        asistanMenusu.ShowFocusRectangle = DefaultBoolean.False;
        asistanMenusu.Appearance.BackColor = Color.FromArgb(3, 34, 70);
        asistanMenusu.Appearance.Options.UseBackColor = true;
        asistanMenusu.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        asistanMenusu.Appearance.Options.UseForeColor = true;
        asistanMenusu.Appearance.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular);
        asistanMenusu.Appearance.Options.UseFont = true;
        asistanMenusu.AppearanceHovered.BackColor = Color.FromArgb(16, 59, 105);
        asistanMenusu.AppearanceHovered.Options.UseBackColor = true;
        asistanMenusu.AppearanceHovered.ForeColor = Color.FromArgb(255, 255, 255);
        asistanMenusu.AppearanceHovered.Options.UseForeColor = true;
        asistanMenusu.AppearancePressed.BackColor = Color.FromArgb(7, 95, 229);
        asistanMenusu.AppearancePressed.Options.UseBackColor = true;
        asistanMenusu.AppearancePressed.ForeColor = Color.FromArgb(255, 255, 255);
        asistanMenusu.AppearancePressed.Options.UseForeColor = true;
        asistanMenusu.ImageOptions.Image = (Image)resources.GetObject("asistanMenusu.ImageOptions.Image");
        asistanMenusu.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        asistanMenusu.ImageOptions.ImageToTextIndent = 10;
        asistanMenusu.Appearance.Options.UseTextOptions = true;
        asistanMenusu.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
        asistanMenusu.Padding = new Padding(23, 0, 0, 0);
        asistanMenusu.ImageOptions.ImageToTextIndent = 16;
        // hesapMenusu
        hesapMenusu.Name = "hesapMenusu";
        hesapMenusu.Location = new Point(0, 235);
        hesapMenusu.Size = new Size(240, 51);
        hesapMenusu.TabIndex = 11;
        hesapMenusu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        hesapMenusu.Text = "Hesap ayarları";
        hesapMenusu.ButtonStyle = BorderStyles.NoBorder;
        hesapMenusu.AllowFocus = true;
        hesapMenusu.ShowFocusRectangle = DefaultBoolean.False;
        hesapMenusu.Appearance.BackColor = Color.FromArgb(3, 34, 70);
        hesapMenusu.Appearance.Options.UseBackColor = true;
        hesapMenusu.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        hesapMenusu.Appearance.Options.UseForeColor = true;
        hesapMenusu.Appearance.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular);
        hesapMenusu.Appearance.Options.UseFont = true;
        hesapMenusu.AppearanceHovered.BackColor = Color.FromArgb(16, 59, 105);
        hesapMenusu.AppearanceHovered.Options.UseBackColor = true;
        hesapMenusu.AppearanceHovered.ForeColor = Color.FromArgb(255, 255, 255);
        hesapMenusu.AppearanceHovered.Options.UseForeColor = true;
        hesapMenusu.AppearancePressed.BackColor = Color.FromArgb(7, 95, 229);
        hesapMenusu.AppearancePressed.Options.UseBackColor = true;
        hesapMenusu.AppearancePressed.ForeColor = Color.FromArgb(255, 255, 255);
        hesapMenusu.AppearancePressed.Options.UseForeColor = true;
        hesapMenusu.ImageOptions.Image = (Image)resources.GetObject("hesapMenusu.ImageOptions.Image");
        hesapMenusu.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        hesapMenusu.ImageOptions.ImageToTextIndent = 10;
        hesapMenusu.Appearance.Options.UseTextOptions = true;
        hesapMenusu.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
        hesapMenusu.Padding = new Padding(23, 0, 0, 0);
        hesapMenusu.ImageOptions.ImageToTextIndent = 16;
        // ustCubuk
        ustCubuk.Name = "ustCubuk";
        ustCubuk.Location = new Point(0, 0);
        ustCubuk.Size = new Size(1160, 58);
        ustCubuk.TabIndex = 12;
        ustCubuk.Dock = DockStyle.Top;
        // KullaniciFormu
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1160, 702);
        Name = "KullaniciFormu";
        Appearance.BackColor = Color.FromArgb(243, 247, 253);
        Appearance.Options.UseBackColor = true;
        FormBorderStyle = FormBorderStyle.None;
        Icon = (Icon)resources.GetObject("$this.Icon");
        StartPosition = FormStartPosition.CenterScreen;
        Text = "MTK · Akıllı Araç Kiralama";
        MinimumSize = new Size(1040, 680);
        Controls.Add(icerik);
        Controls.Add(yanMenu);
        Controls.Add(ustCubuk);
        ((System.ComponentModel.ISupportInitialize)menuCizgisi).EndInit();
        ((System.ComponentModel.ISupportInitialize)yanMenu).EndInit();
        ((System.ComponentModel.ISupportInitialize)icerik).EndInit();
        menuCizgisi.ResumeLayout(false);
        yanMenu.ResumeLayout(false);
        icerik.ResumeLayout(false);
        ResumeLayout(false);
    }
    #endregion

    private PanelControl icerik;
    private KiralamaPaneli kiralamaPaneli1;
    private AsistanPaneli asistanPaneli1;
    private ProfilAyarlari profilAyarlari1;
    private PanelControl yanMenu;
    private SimpleButton menuDugmesi;
    private PanelControl menuCizgisi;
    private SimpleButton araclarMenusu;
    private SimpleButton rezervasyonlarMenusu;
    private SimpleButton asistanMenusu;
    private SimpleButton hesapMenusu;
    private PencereBasligi ustCubuk;
}
