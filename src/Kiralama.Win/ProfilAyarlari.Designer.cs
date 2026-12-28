using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.Utils;

namespace Kiralama.Win;

partial class ProfilAyarlari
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProfilAyarlari));
        baslik = new LabelControl();
        dataLayoutControl1 = new PanelControl();
        profilSeridi = new PanelControl();
        avatar = new LabelControl();
        headerTextLabel = new LabelControl();
        yonlendirme = new LabelControl();
        kullaniciAdiAlani = new TextEdit();
        epostaAlani = new TextEdit();
        mevcutSifreAlani = new TextEdit();
        sifreDegistir = new CheckEdit();
        yeniSifreAlani = new TextEdit();
        durum = new LabelControl();
        cikisDugmesi = new SimpleButton();
        kaydetDugmesi = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)dataLayoutControl1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)profilSeridi).BeginInit();
        ((System.ComponentModel.ISupportInitialize)kullaniciAdiAlani.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)epostaAlani.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)mevcutSifreAlani.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)sifreDegistir.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)yeniSifreAlani.Properties).BeginInit();
        SuspendLayout();
        dataLayoutControl1.SuspendLayout();
        profilSeridi.SuspendLayout();
        // baslik
        baslik.AutoSizeMode = LabelAutoSizeMode.None;
        baslik.Name = "baslik";
        baslik.Location = new Point(28, 10);
        baslik.Size = new Size(635, 51);
        baslik.TabIndex = 1;
        baslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        baslik.Text = "Hesap ayarları";
        baslik.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        baslik.Appearance.Options.UseForeColor = true;
        baslik.Appearance.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        baslik.Appearance.Options.UseFont = true;
        baslik.Appearance.Options.UseTextOptions = true;
        baslik.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        baslik.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        // dataLayoutControl1
        dataLayoutControl1.Name = "dataLayoutControl1";
        dataLayoutControl1.Location = new Point(28, 76);
        dataLayoutControl1.Size = new Size(864, 538);
        dataLayoutControl1.TabIndex = 2;
        dataLayoutControl1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        dataLayoutControl1.BorderStyle = BorderStyles.Simple;
        dataLayoutControl1.LookAndFeel.UseDefaultLookAndFeel = false;
        dataLayoutControl1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        dataLayoutControl1.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        dataLayoutControl1.Appearance.Options.UseBackColor = true;
        dataLayoutControl1.Appearance.BorderColor = Color.FromArgb(212, 224, 241);
        dataLayoutControl1.Appearance.Options.UseBorderColor = true;
        dataLayoutControl1.Controls.Add(profilSeridi);
        dataLayoutControl1.Controls.Add(kullaniciAdiAlani);
        dataLayoutControl1.Controls.Add(epostaAlani);
        dataLayoutControl1.Controls.Add(mevcutSifreAlani);
        dataLayoutControl1.Controls.Add(sifreDegistir);
        dataLayoutControl1.Controls.Add(yeniSifreAlani);
        dataLayoutControl1.Controls.Add(durum);
        dataLayoutControl1.Controls.Add(cikisDugmesi);
        dataLayoutControl1.Controls.Add(kaydetDugmesi);
        // profilSeridi
        profilSeridi.Name = "profilSeridi";
        profilSeridi.Location = new Point(1, 1);
        profilSeridi.Size = new Size(862, 99);
        profilSeridi.TabIndex = 3;
        profilSeridi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        profilSeridi.BorderStyle = BorderStyles.NoBorder;
        profilSeridi.Appearance.BackColor = Color.FromArgb(236, 243, 255);
        profilSeridi.Appearance.Options.UseBackColor = true;
        profilSeridi.Controls.Add(avatar);
        profilSeridi.Controls.Add(headerTextLabel);
        profilSeridi.Controls.Add(yonlendirme);
        // avatar
        avatar.AutoSizeMode = LabelAutoSizeMode.None;
        avatar.Name = "avatar";
        avatar.Location = new Point(53, 20);
        avatar.Size = new Size(60, 60);
        avatar.TabIndex = 4;
        avatar.Text = "";
        avatar.ImageOptions.Alignment = ContentAlignment.MiddleCenter;
        avatar.ImageOptions.Image = (Image)resources.GetObject("avatar.ImageOptions.Image");
        // headerTextLabel
        headerTextLabel.AutoSizeMode = LabelAutoSizeMode.None;
        headerTextLabel.Name = "headerTextLabel";
        headerTextLabel.Location = new Point(135, 15);
        headerTextLabel.Size = new Size(675, 36);
        headerTextLabel.TabIndex = 5;
        headerTextLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        headerTextLabel.Text = "Kullanıcı profili";
        headerTextLabel.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        headerTextLabel.Appearance.Options.UseForeColor = true;
        headerTextLabel.Appearance.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        headerTextLabel.Appearance.Options.UseFont = true;
        headerTextLabel.Appearance.Options.UseTextOptions = true;
        headerTextLabel.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        headerTextLabel.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        // yonlendirme
        yonlendirme.AutoSizeMode = LabelAutoSizeMode.None;
        yonlendirme.Name = "yonlendirme";
        yonlendirme.Location = new Point(136, 49);
        yonlendirme.Size = new Size(676, 41);
        yonlendirme.TabIndex = 6;
        yonlendirme.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        yonlendirme.Text = "Değişiklikleri mevcut şifrenizle onaylayın.";
        yonlendirme.Appearance.ForeColor = Color.FromArgb(70, 89, 121);
        yonlendirme.Appearance.Options.UseForeColor = true;
        yonlendirme.Appearance.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        yonlendirme.Appearance.Options.UseFont = true;
        yonlendirme.Appearance.Options.UseTextOptions = true;
        yonlendirme.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        yonlendirme.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        // alanAdi0
        // kullaniciAdiAlani
        kullaniciAdiAlani.Name = "kullaniciAdiAlani";
        kullaniciAdiAlani.Location = new Point(224, 125);
        kullaniciAdiAlani.Size = new Size(586, 42);
        kullaniciAdiAlani.TabIndex = 8;
        kullaniciAdiAlani.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        kullaniciAdiAlani.Properties.AutoHeight = false;
        kullaniciAdiAlani.Properties.BorderStyle = BorderStyles.Simple;
        kullaniciAdiAlani.Properties.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        kullaniciAdiAlani.Properties.Appearance.Options.UseBackColor = true;
        kullaniciAdiAlani.Properties.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        kullaniciAdiAlani.Properties.Appearance.Options.UseForeColor = true;
        kullaniciAdiAlani.Properties.Appearance.BorderColor = Color.FromArgb(178, 197, 227);
        kullaniciAdiAlani.Properties.Appearance.Options.UseBorderColor = true;
        kullaniciAdiAlani.Properties.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        kullaniciAdiAlani.Properties.Appearance.Options.UseFont = true;
        kullaniciAdiAlani.Properties.AppearanceFocused.BorderColor = Color.FromArgb(7, 95, 229);
        kullaniciAdiAlani.Properties.AppearanceFocused.Options.UseBorderColor = true;
        kullaniciAdiAlani.Properties.AppearanceDisabled.BackColor = Color.FromArgb(234, 240, 248);
        kullaniciAdiAlani.Properties.AppearanceDisabled.Options.UseBackColor = true;
        kullaniciAdiAlani.Properties.Padding = new Padding(10, 0, 10, 0);
        // alanAdi1
        // epostaAlani
        epostaAlani.Name = "epostaAlani";
        epostaAlani.Location = new Point(224, 186);
        epostaAlani.Size = new Size(586, 42);
        epostaAlani.TabIndex = 10;
        epostaAlani.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        epostaAlani.Properties.AutoHeight = false;
        epostaAlani.Properties.BorderStyle = BorderStyles.Simple;
        epostaAlani.Properties.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        epostaAlani.Properties.Appearance.Options.UseBackColor = true;
        epostaAlani.Properties.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        epostaAlani.Properties.Appearance.Options.UseForeColor = true;
        epostaAlani.Properties.Appearance.BorderColor = Color.FromArgb(178, 197, 227);
        epostaAlani.Properties.Appearance.Options.UseBorderColor = true;
        epostaAlani.Properties.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        epostaAlani.Properties.Appearance.Options.UseFont = true;
        epostaAlani.Properties.AppearanceFocused.BorderColor = Color.FromArgb(7, 95, 229);
        epostaAlani.Properties.AppearanceFocused.Options.UseBorderColor = true;
        epostaAlani.Properties.AppearanceDisabled.BackColor = Color.FromArgb(234, 240, 248);
        epostaAlani.Properties.AppearanceDisabled.Options.UseBackColor = true;
        epostaAlani.Properties.Padding = new Padding(10, 0, 10, 0);
        // alanAdi2
        // mevcutSifreAlani
        mevcutSifreAlani.Name = "mevcutSifreAlani";
        mevcutSifreAlani.Location = new Point(224, 247);
        mevcutSifreAlani.Size = new Size(586, 42);
        mevcutSifreAlani.TabIndex = 12;
        mevcutSifreAlani.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        mevcutSifreAlani.Properties.AutoHeight = false;
        mevcutSifreAlani.Properties.BorderStyle = BorderStyles.Simple;
        mevcutSifreAlani.Properties.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        mevcutSifreAlani.Properties.Appearance.Options.UseBackColor = true;
        mevcutSifreAlani.Properties.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        mevcutSifreAlani.Properties.Appearance.Options.UseForeColor = true;
        mevcutSifreAlani.Properties.Appearance.BorderColor = Color.FromArgb(178, 197, 227);
        mevcutSifreAlani.Properties.Appearance.Options.UseBorderColor = true;
        mevcutSifreAlani.Properties.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        mevcutSifreAlani.Properties.Appearance.Options.UseFont = true;
        mevcutSifreAlani.Properties.AppearanceFocused.BorderColor = Color.FromArgb(7, 95, 229);
        mevcutSifreAlani.Properties.AppearanceFocused.Options.UseBorderColor = true;
        mevcutSifreAlani.Properties.AppearanceDisabled.BackColor = Color.FromArgb(234, 240, 248);
        mevcutSifreAlani.Properties.AppearanceDisabled.Options.UseBackColor = true;
        mevcutSifreAlani.Properties.UseSystemPasswordChar = true;
        mevcutSifreAlani.Properties.Padding = new Padding(10, 0, 10, 0);
        // sifreDegistir
        sifreDegistir.Name = "sifreDegistir";
        sifreDegistir.Location = new Point(54, 307);
        sifreDegistir.Size = new Size(340, 36);
        sifreDegistir.TabIndex = 13;
        sifreDegistir.Properties.Caption = "Şifremi değiştir";
        sifreDegistir.Properties.AutoHeight = false;
        sifreDegistir.Properties.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        sifreDegistir.Properties.Appearance.Options.UseForeColor = true;
        sifreDegistir.Properties.Appearance.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular);
        sifreDegistir.Properties.Appearance.Options.UseFont = true;
        // alanAdi3
        // yeniSifreAlani
        yeniSifreAlani.Name = "yeniSifreAlani";
        yeniSifreAlani.Location = new Point(224, 362);
        yeniSifreAlani.Size = new Size(586, 42);
        yeniSifreAlani.TabIndex = 15;
        yeniSifreAlani.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        yeniSifreAlani.Properties.AutoHeight = false;
        yeniSifreAlani.Properties.BorderStyle = BorderStyles.Simple;
        yeniSifreAlani.Properties.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        yeniSifreAlani.Properties.Appearance.Options.UseBackColor = true;
        yeniSifreAlani.Properties.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        yeniSifreAlani.Properties.Appearance.Options.UseForeColor = true;
        yeniSifreAlani.Properties.Appearance.BorderColor = Color.FromArgb(178, 197, 227);
        yeniSifreAlani.Properties.Appearance.Options.UseBorderColor = true;
        yeniSifreAlani.Properties.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        yeniSifreAlani.Properties.Appearance.Options.UseFont = true;
        yeniSifreAlani.Properties.AppearanceFocused.BorderColor = Color.FromArgb(7, 95, 229);
        yeniSifreAlani.Properties.AppearanceFocused.Options.UseBorderColor = true;
        yeniSifreAlani.Properties.AppearanceDisabled.BackColor = Color.FromArgb(234, 240, 248);
        yeniSifreAlani.Properties.AppearanceDisabled.Options.UseBackColor = true;
        yeniSifreAlani.Properties.UseSystemPasswordChar = true;
        yeniSifreAlani.Properties.Padding = new Padding(10, 0, 10, 0);
        yeniSifreAlani.Enabled = false;
        // durum
        durum.AutoSizeMode = LabelAutoSizeMode.None;
        durum.Name = "durum";
        durum.Location = new Point(54, 445);
        durum.Size = new Size(381, 46);
        durum.TabIndex = 16;
        durum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        durum.Text = "";
        durum.Appearance.ForeColor = Color.FromArgb(70, 89, 121);
        durum.Appearance.Options.UseForeColor = true;
        durum.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        durum.Appearance.Options.UseFont = true;
        durum.Appearance.Options.UseTextOptions = true;
        durum.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        durum.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        // cikisDugmesi
        cikisDugmesi.Name = "cikisDugmesi";
        cikisDugmesi.Location = new Point(458, 445);
        cikisDugmesi.Size = new Size(163, 46);
        cikisDugmesi.TabIndex = 17;
        cikisDugmesi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        cikisDugmesi.Text = "Çıkış yap";
        cikisDugmesi.ButtonStyle = BorderStyles.NoBorder;
        cikisDugmesi.AllowFocus = true;
        cikisDugmesi.ShowFocusRectangle = DefaultBoolean.False;
        cikisDugmesi.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        cikisDugmesi.Appearance.Options.UseBackColor = true;
        cikisDugmesi.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        cikisDugmesi.Appearance.Options.UseForeColor = true;
        cikisDugmesi.Appearance.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular);
        cikisDugmesi.Appearance.Options.UseFont = true;
        cikisDugmesi.AppearanceHovered.BackColor = Color.FromArgb(222, 236, 255);
        cikisDugmesi.AppearanceHovered.Options.UseBackColor = true;
        cikisDugmesi.AppearanceHovered.ForeColor = Color.FromArgb(16, 28, 48);
        cikisDugmesi.AppearanceHovered.Options.UseForeColor = true;
        cikisDugmesi.AppearancePressed.BackColor = Color.FromArgb(205, 223, 246);
        cikisDugmesi.AppearancePressed.Options.UseBackColor = true;
        cikisDugmesi.AppearancePressed.ForeColor = Color.FromArgb(16, 28, 48);
        cikisDugmesi.AppearancePressed.Options.UseForeColor = true;
        cikisDugmesi.ImageOptions.Image = (Image)resources.GetObject("cikisDugmesi.ImageOptions.Image");
        cikisDugmesi.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        cikisDugmesi.ImageOptions.ImageToTextIndent = 10;
        cikisDugmesi.ButtonStyle = BorderStyles.Simple;
        cikisDugmesi.Appearance.BorderColor = Color.FromArgb(154, 179, 226);
        cikisDugmesi.Appearance.Options.UseBorderColor = true;
        // kaydetDugmesi
        kaydetDugmesi.Name = "kaydetDugmesi";
        kaydetDugmesi.Location = new Point(638, 445);
        kaydetDugmesi.Size = new Size(172, 46);
        kaydetDugmesi.TabIndex = 18;
        kaydetDugmesi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        kaydetDugmesi.Text = "Kaydet";
        kaydetDugmesi.ButtonStyle = BorderStyles.NoBorder;
        kaydetDugmesi.AllowFocus = true;
        kaydetDugmesi.ShowFocusRectangle = DefaultBoolean.False;
        kaydetDugmesi.Appearance.BackColor = Color.FromArgb(7, 95, 229);
        kaydetDugmesi.Appearance.Options.UseBackColor = true;
        kaydetDugmesi.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        kaydetDugmesi.Appearance.Options.UseForeColor = true;
        kaydetDugmesi.Appearance.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular);
        kaydetDugmesi.Appearance.Options.UseFont = true;
        kaydetDugmesi.AppearanceHovered.BackColor = Color.FromArgb(0, 82, 212);
        kaydetDugmesi.AppearanceHovered.Options.UseBackColor = true;
        kaydetDugmesi.AppearanceHovered.ForeColor = Color.FromArgb(255, 255, 255);
        kaydetDugmesi.AppearanceHovered.Options.UseForeColor = true;
        kaydetDugmesi.AppearancePressed.BackColor = Color.FromArgb(4, 71, 170);
        kaydetDugmesi.AppearancePressed.Options.UseBackColor = true;
        kaydetDugmesi.AppearancePressed.ForeColor = Color.FromArgb(255, 255, 255);
        kaydetDugmesi.AppearancePressed.Options.UseForeColor = true;
        kaydetDugmesi.ImageOptions.Image = (Image)resources.GetObject("kaydetDugmesi.ImageOptions.Image");
        kaydetDugmesi.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        kaydetDugmesi.ImageOptions.ImageToTextIndent = 10;
        // ProfilAyarlari
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(920, 644);
        Name = "ProfilAyarlari";
        Appearance.BackColor = Color.FromArgb(243, 247, 253);
        Appearance.Options.UseBackColor = true;
        Controls.Add(baslik);
        Controls.Add(dataLayoutControl1);
        ((System.ComponentModel.ISupportInitialize)yeniSifreAlani.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)sifreDegistir.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)mevcutSifreAlani.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)epostaAlani.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)kullaniciAdiAlani.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)profilSeridi).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataLayoutControl1).EndInit();
        profilSeridi.ResumeLayout(false);
        dataLayoutControl1.ResumeLayout(false);
        ResumeLayout(false);
    }
    #endregion

    private LabelControl baslik;
    private PanelControl dataLayoutControl1;
    private PanelControl profilSeridi;
    private LabelControl avatar;
    private LabelControl headerTextLabel;
    private LabelControl yonlendirme;
    private TextEdit kullaniciAdiAlani;
    private TextEdit epostaAlani;
    private TextEdit mevcutSifreAlani;
    private CheckEdit sifreDegistir;
    private TextEdit yeniSifreAlani;
    private LabelControl durum;
    private SimpleButton cikisDugmesi;
    private SimpleButton kaydetDugmesi;
}
