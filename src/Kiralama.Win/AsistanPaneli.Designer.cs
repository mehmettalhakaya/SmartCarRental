using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.Utils;

namespace Kiralama.Win;

partial class AsistanPaneli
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AsistanPaneli));
        baslik = new LabelControl();
        ipucu = new LabelControl();
        soruKarti = new PanelControl();
        soru = new TextEdit();
        durdur = new SimpleButton();
        acikla = new SimpleButton();
        sor = new SimpleButton();
        yanitKarti = new PanelControl();
        konu = new LabelControl();
        cevap = new MemoEdit();
        olcumSeridi = new PanelControl();
        sayac = new LabelControl();
        ((System.ComponentModel.ISupportInitialize)soruKarti).BeginInit();
        ((System.ComponentModel.ISupportInitialize)soru.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)yanitKarti).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cevap.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)olcumSeridi).BeginInit();
        SuspendLayout();
        soruKarti.SuspendLayout();
        yanitKarti.SuspendLayout();
        olcumSeridi.SuspendLayout();
        // baslik
        baslik.AutoSizeMode = LabelAutoSizeMode.None;
        baslik.Name = "baslik";
        baslik.Location = new Point(28, 10);
        baslik.Size = new Size(635, 51);
        baslik.TabIndex = 1;
        baslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        baslik.Text = "Kiralama asistanı";
        baslik.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        baslik.Appearance.Options.UseForeColor = true;
        baslik.Appearance.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        baslik.Appearance.Options.UseFont = true;
        baslik.Appearance.Options.UseTextOptions = true;
        baslik.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        baslik.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        // ipucu
        ipucu.AutoSizeMode = LabelAutoSizeMode.None;
        ipucu.Name = "ipucu";
        ipucu.Location = new Point(30, 60);
        ipucu.Size = new Size(862, 32);
        ipucu.TabIndex = 2;
        ipucu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        ipucu.Text = "Müsaitlik, fiyat, ek hizmet, iptal, hasar, geçmiş veya şifre hakkında bir soru sorun.";
        ipucu.Appearance.ForeColor = Color.FromArgb(70, 89, 121);
        ipucu.Appearance.Options.UseForeColor = true;
        ipucu.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        ipucu.Appearance.Options.UseFont = true;
        ipucu.Appearance.Options.UseTextOptions = true;
        ipucu.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        ipucu.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        // soruKarti
        soruKarti.Name = "soruKarti";
        soruKarti.Location = new Point(27, 110);
        soruKarti.Size = new Size(866, 151);
        soruKarti.TabIndex = 3;
        soruKarti.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        soruKarti.BorderStyle = BorderStyles.Simple;
        soruKarti.LookAndFeel.UseDefaultLookAndFeel = false;
        soruKarti.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        soruKarti.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        soruKarti.Appearance.Options.UseBackColor = true;
        soruKarti.Appearance.BorderColor = Color.FromArgb(212, 224, 241);
        soruKarti.Appearance.Options.UseBorderColor = true;
        soruKarti.Controls.Add(soru);
        soruKarti.Controls.Add(durdur);
        soruKarti.Controls.Add(acikla);
        soruKarti.Controls.Add(sor);
        // soru
        soru.Name = "soru";
        soru.Location = new Point(21, 19);
        soru.Size = new Size(824, 46);
        soru.TabIndex = 4;
        soru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        soru.Properties.AutoHeight = false;
        soru.Properties.BorderStyle = BorderStyles.Simple;
        soru.Properties.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        soru.Properties.Appearance.Options.UseBackColor = true;
        soru.Properties.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        soru.Properties.Appearance.Options.UseForeColor = true;
        soru.Properties.Appearance.BorderColor = Color.FromArgb(178, 197, 227);
        soru.Properties.Appearance.Options.UseBorderColor = true;
        soru.Properties.Appearance.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        soru.Properties.Appearance.Options.UseFont = true;
        soru.Properties.AppearanceFocused.BorderColor = Color.FromArgb(7, 95, 229);
        soru.Properties.AppearanceFocused.Options.UseBorderColor = true;
        soru.Properties.AppearanceDisabled.BackColor = Color.FromArgb(234, 240, 248);
        soru.Properties.AppearanceDisabled.Options.UseBackColor = true;
        soru.Properties.ContextImageOptions.Image = (Image)resources.GetObject("soru.Properties.ContextImageOptions.Image");
        soru.Properties.Padding = new Padding(9, 0, 8, 0);
        soru.Properties.MaxLength = 300;
        soru.Properties.NullValuePrompt = "Örneğin, en ucuz araç hangisi?";
        soru.AccessibleName = "Sorunuz";
        // uyari
        // durdur
        durdur.Name = "durdur";
        durdur.Location = new Point(369, 83);
        durdur.Size = new Size(114, 43);
        durdur.TabIndex = 6;
        durdur.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        durdur.Text = "Durdur";
        durdur.ButtonStyle = BorderStyles.NoBorder;
        durdur.AllowFocus = true;
        durdur.ShowFocusRectangle = DefaultBoolean.False;
        durdur.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        durdur.Appearance.Options.UseBackColor = true;
        durdur.Appearance.ForeColor = Color.FromArgb(188, 28, 52);
        durdur.Appearance.Options.UseForeColor = true;
        durdur.Appearance.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular);
        durdur.Appearance.Options.UseFont = true;
        durdur.AppearanceHovered.BackColor = Color.FromArgb(255, 234, 236);
        durdur.AppearanceHovered.Options.UseBackColor = true;
        durdur.AppearanceHovered.ForeColor = Color.FromArgb(188, 28, 52);
        durdur.AppearanceHovered.Options.UseForeColor = true;
        durdur.AppearancePressed.BackColor = Color.FromArgb(255, 221, 224);
        durdur.AppearancePressed.Options.UseBackColor = true;
        durdur.AppearancePressed.ForeColor = Color.FromArgb(188, 28, 52);
        durdur.AppearancePressed.Options.UseForeColor = true;
        durdur.ImageOptions.Image = (Image)resources.GetObject("durdur.ImageOptions.Image");
        durdur.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        durdur.ImageOptions.ImageToTextIndent = 10;
        durdur.Enabled = false;
        // acikla
        acikla.Name = "acikla";
        acikla.Location = new Point(493, 83);
        acikla.Size = new Size(182, 43);
        acikla.TabIndex = 7;
        acikla.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        acikla.Text = "Qwen ile açıkla";
        acikla.ButtonStyle = BorderStyles.NoBorder;
        acikla.AllowFocus = true;
        acikla.ShowFocusRectangle = DefaultBoolean.False;
        acikla.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        acikla.Appearance.Options.UseBackColor = true;
        acikla.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        acikla.Appearance.Options.UseForeColor = true;
        acikla.Appearance.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular);
        acikla.Appearance.Options.UseFont = true;
        acikla.AppearanceHovered.BackColor = Color.FromArgb(222, 236, 255);
        acikla.AppearanceHovered.Options.UseBackColor = true;
        acikla.AppearanceHovered.ForeColor = Color.FromArgb(16, 28, 48);
        acikla.AppearanceHovered.Options.UseForeColor = true;
        acikla.AppearancePressed.BackColor = Color.FromArgb(205, 223, 246);
        acikla.AppearancePressed.Options.UseBackColor = true;
        acikla.AppearancePressed.ForeColor = Color.FromArgb(16, 28, 48);
        acikla.AppearancePressed.Options.UseForeColor = true;
        acikla.ImageOptions.Image = (Image)resources.GetObject("acikla.ImageOptions.Image");
        acikla.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        acikla.ImageOptions.ImageToTextIndent = 10;
        acikla.Appearance.BackColor = Color.FromArgb(234, 242, 252);
        acikla.Appearance.Options.UseBackColor = true;
        acikla.Appearance.ForeColor = Color.FromArgb(7, 95, 229);
        acikla.Appearance.Options.UseForeColor = true;
        // sor
        sor.Name = "sor";
        sor.Location = new Point(687, 83);
        sor.Size = new Size(158, 43);
        sor.TabIndex = 8;
        sor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        sor.Text = "Hızlı yanıt";
        sor.ButtonStyle = BorderStyles.NoBorder;
        sor.AllowFocus = true;
        sor.ShowFocusRectangle = DefaultBoolean.False;
        sor.Appearance.BackColor = Color.FromArgb(7, 95, 229);
        sor.Appearance.Options.UseBackColor = true;
        sor.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        sor.Appearance.Options.UseForeColor = true;
        sor.Appearance.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular);
        sor.Appearance.Options.UseFont = true;
        sor.AppearanceHovered.BackColor = Color.FromArgb(0, 82, 212);
        sor.AppearanceHovered.Options.UseBackColor = true;
        sor.AppearanceHovered.ForeColor = Color.FromArgb(255, 255, 255);
        sor.AppearanceHovered.Options.UseForeColor = true;
        sor.AppearancePressed.BackColor = Color.FromArgb(4, 71, 170);
        sor.AppearancePressed.Options.UseBackColor = true;
        sor.AppearancePressed.ForeColor = Color.FromArgb(255, 255, 255);
        sor.AppearancePressed.Options.UseForeColor = true;
        sor.ImageOptions.Image = (Image)resources.GetObject("sor.ImageOptions.Image");
        sor.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        sor.ImageOptions.ImageToTextIndent = 10;
        // yanitKarti
        yanitKarti.Name = "yanitKarti";
        yanitKarti.Location = new Point(27, 281);
        yanitKarti.Size = new Size(866, 303);
        yanitKarti.TabIndex = 9;
        yanitKarti.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        yanitKarti.BorderStyle = BorderStyles.Simple;
        yanitKarti.LookAndFeel.UseDefaultLookAndFeel = false;
        yanitKarti.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        yanitKarti.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        yanitKarti.Appearance.Options.UseBackColor = true;
        yanitKarti.Appearance.BorderColor = Color.FromArgb(212, 224, 241);
        yanitKarti.Appearance.Options.UseBorderColor = true;
        yanitKarti.Controls.Add(konu);
        yanitKarti.Controls.Add(cevap);
        yanitKarti.Controls.Add(olcumSeridi);
        // konu
        konu.AutoSizeMode = LabelAutoSizeMode.None;
        konu.Name = "konu";
        konu.Location = new Point(22, 10);
        konu.Size = new Size(822, 41);
        konu.TabIndex = 10;
        konu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        konu.Text = "Yanıt";
        konu.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        konu.Appearance.Options.UseForeColor = true;
        konu.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        konu.Appearance.Options.UseFont = true;
        konu.Appearance.Options.UseTextOptions = true;
        konu.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        konu.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        konu.ImageOptions.Image = (Image)resources.GetObject("konu.ImageOptions.Image");
        konu.ImageAlignToText = ImageAlignToText.LeftCenter;
        // cevap
        cevap.Name = "cevap";
        cevap.Location = new Point(21, 58);
        cevap.Size = new Size(824, 190);
        cevap.TabIndex = 11;
        cevap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        cevap.Properties.BorderStyle = BorderStyles.NoBorder;
        cevap.Properties.ReadOnly = true;
        cevap.Properties.ScrollBars = ScrollBars.Vertical;
        cevap.AccessibleName = "Asistan yanıtı";
        cevap.Properties.Appearance.BackColor = Color.FromArgb(255, 255, 255);
        cevap.Properties.Appearance.Options.UseBackColor = true;
        cevap.Properties.Appearance.ForeColor = Color.FromArgb(16, 28, 48);
        cevap.Properties.Appearance.Options.UseForeColor = true;
        cevap.Properties.Appearance.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
        cevap.Properties.Appearance.Options.UseFont = true;
        // olcumSeridi
        olcumSeridi.Name = "olcumSeridi";
        olcumSeridi.Location = new Point(1, 255);
        olcumSeridi.Size = new Size(864, 47);
        olcumSeridi.TabIndex = 12;
        olcumSeridi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        olcumSeridi.BorderStyle = BorderStyles.NoBorder;
        olcumSeridi.Appearance.BackColor = Color.FromArgb(234, 242, 252);
        olcumSeridi.Appearance.Options.UseBackColor = true;
        olcumSeridi.Controls.Add(sayac);
        // sayac
        sayac.AutoSizeMode = LabelAutoSizeMode.None;
        sayac.Name = "sayac";
        sayac.Location = new Point(20, 0);
        sayac.Size = new Size(824, 47);
        sayac.TabIndex = 13;
        sayac.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        sayac.Text = "Hızlı yanıt, dil modeli çağırmaz.";
        sayac.Appearance.ForeColor = Color.FromArgb(23, 66, 118);
        sayac.Appearance.Options.UseForeColor = true;
        sayac.Appearance.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular);
        sayac.Appearance.Options.UseFont = true;
        sayac.Appearance.Options.UseTextOptions = true;
        sayac.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        sayac.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        sayac.ImageOptions.Image = (Image)resources.GetObject("sayac.ImageOptions.Image");
        sayac.ImageAlignToText = ImageAlignToText.LeftCenter;
        // aciklama
        // AsistanPaneli
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(920, 644);
        Name = "AsistanPaneli";
        Appearance.BackColor = Color.FromArgb(243, 247, 253);
        Appearance.Options.UseBackColor = true;
        Controls.Add(baslik);
        Controls.Add(ipucu);
        Controls.Add(soruKarti);
        Controls.Add(yanitKarti);
        ((System.ComponentModel.ISupportInitialize)olcumSeridi).EndInit();
        ((System.ComponentModel.ISupportInitialize)cevap.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)yanitKarti).EndInit();
        ((System.ComponentModel.ISupportInitialize)soru.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)soruKarti).EndInit();
        olcumSeridi.ResumeLayout(false);
        yanitKarti.ResumeLayout(false);
        soruKarti.ResumeLayout(false);
        ResumeLayout(false);
    }
    #endregion

    private LabelControl baslik;
    private LabelControl ipucu;
    private PanelControl soruKarti;
    private TextEdit soru;
    private SimpleButton durdur;
    private SimpleButton acikla;
    private SimpleButton sor;
    private PanelControl yanitKarti;
    private LabelControl konu;
    private MemoEdit cevap;
    private PanelControl olcumSeridi;
    private LabelControl sayac;
}
