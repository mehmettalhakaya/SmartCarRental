using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.Utils;

namespace Kiralama.Win;

partial class PencereBasligi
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PencereBasligi));
        harfler = new LabelControl();
        simge = new LabelControl();
        marka = new LabelControl();
        ayrac = new PanelControl();
        sayfa = new LabelControl();
        kucult = new SimpleButton();
        buyut = new SimpleButton();
        kapat = new SimpleButton();
        cizgi = new PanelControl();
        ((System.ComponentModel.ISupportInitialize)ayrac).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cizgi).BeginInit();
        SuspendLayout();
        ayrac.SuspendLayout();
        cizgi.SuspendLayout();
        // harfler
        harfler.AutoSizeMode = LabelAutoSizeMode.None;
        harfler.Name = "harfler";
        harfler.Location = new Point(18, 0);
        harfler.Size = new Size(72, 54);
        harfler.TabIndex = 1;
        harfler.Text = "MTK";
        harfler.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        harfler.Appearance.Options.UseForeColor = true;
        harfler.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold | FontStyle.Italic);
        harfler.Appearance.Options.UseFont = true;
        harfler.Appearance.Options.UseTextOptions = true;
        harfler.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        harfler.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        // simge
        simge.AutoSizeMode = LabelAutoSizeMode.None;
        simge.Name = "simge";
        simge.Location = new Point(89, 10);
        simge.Size = new Size(86, 36);
        simge.TabIndex = 2;
        simge.Text = "";
        simge.ImageOptions.Alignment = ContentAlignment.MiddleCenter;
        simge.ImageOptions.Image = (Image)resources.GetObject("simge.ImageOptions.Image");
        // marka
        marka.AutoSizeMode = LabelAutoSizeMode.None;
        marka.Name = "marka";
        marka.Location = new Point(193, 0);
        marka.Size = new Size(223, 55);
        marka.TabIndex = 3;
        marka.Text = "Akıllı Araç Kiralama";
        marka.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        marka.Appearance.Options.UseForeColor = true;
        marka.Appearance.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        marka.Appearance.Options.UseFont = true;
        marka.Appearance.Options.UseTextOptions = true;
        marka.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        marka.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        // ayrac
        ayrac.Name = "ayrac";
        ayrac.Location = new Point(424, 16);
        ayrac.Size = new Size(1, 24);
        ayrac.TabIndex = 4;
        ayrac.BorderStyle = BorderStyles.NoBorder;
        ayrac.Appearance.BackColor = Color.FromArgb(120, 173, 217);
        ayrac.Appearance.Options.UseBackColor = true;
        // sayfa
        sayfa.AutoSizeMode = LabelAutoSizeMode.None;
        sayfa.Name = "sayfa";
        sayfa.Location = new Point(448, 0);
        sayfa.Size = new Size(470, 55);
        sayfa.TabIndex = 5;
        sayfa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        sayfa.Text = "Araçlar";
        sayfa.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        sayfa.Appearance.Options.UseForeColor = true;
        sayfa.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Regular);
        sayfa.Appearance.Options.UseFont = true;
        sayfa.Appearance.Options.UseTextOptions = true;
        sayfa.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        sayfa.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        // kucult
        kucult.Name = "kucult";
        kucult.Location = new Point(998, 0);
        kucult.Size = new Size(54, 56);
        kucult.TabIndex = 6;
        kucult.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        kucult.Text = "";
        kucult.ButtonStyle = BorderStyles.NoBorder;
        kucult.AllowFocus = true;
        kucult.ShowFocusRectangle = DefaultBoolean.False;
        kucult.Appearance.BackColor = Color.FromArgb(3, 34, 70);
        kucult.Appearance.Options.UseBackColor = true;
        kucult.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        kucult.Appearance.Options.UseForeColor = true;
        kucult.Appearance.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular);
        kucult.Appearance.Options.UseFont = true;
        kucult.AppearanceHovered.BackColor = Color.FromArgb(16, 59, 105);
        kucult.AppearanceHovered.Options.UseBackColor = true;
        kucult.AppearanceHovered.ForeColor = Color.FromArgb(255, 255, 255);
        kucult.AppearanceHovered.Options.UseForeColor = true;
        kucult.AppearancePressed.BackColor = Color.FromArgb(7, 95, 229);
        kucult.AppearancePressed.Options.UseBackColor = true;
        kucult.AppearancePressed.ForeColor = Color.FromArgb(255, 255, 255);
        kucult.AppearancePressed.Options.UseForeColor = true;
        kucult.ImageOptions.Image = (Image)resources.GetObject("kucult.ImageOptions.Image");
        kucult.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        kucult.ImageOptions.ImageToTextIndent = 10;
        kucult.AccessibleName = "Simge durumuna küçült";
        kucult.TabStop = false;
        // buyut
        buyut.Name = "buyut";
        buyut.Location = new Point(1052, 0);
        buyut.Size = new Size(54, 56);
        buyut.TabIndex = 7;
        buyut.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        buyut.Text = "";
        buyut.ButtonStyle = BorderStyles.NoBorder;
        buyut.AllowFocus = true;
        buyut.ShowFocusRectangle = DefaultBoolean.False;
        buyut.Appearance.BackColor = Color.FromArgb(3, 34, 70);
        buyut.Appearance.Options.UseBackColor = true;
        buyut.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        buyut.Appearance.Options.UseForeColor = true;
        buyut.Appearance.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular);
        buyut.Appearance.Options.UseFont = true;
        buyut.AppearanceHovered.BackColor = Color.FromArgb(16, 59, 105);
        buyut.AppearanceHovered.Options.UseBackColor = true;
        buyut.AppearanceHovered.ForeColor = Color.FromArgb(255, 255, 255);
        buyut.AppearanceHovered.Options.UseForeColor = true;
        buyut.AppearancePressed.BackColor = Color.FromArgb(7, 95, 229);
        buyut.AppearancePressed.Options.UseBackColor = true;
        buyut.AppearancePressed.ForeColor = Color.FromArgb(255, 255, 255);
        buyut.AppearancePressed.Options.UseForeColor = true;
        buyut.ImageOptions.Image = (Image)resources.GetObject("buyut.ImageOptions.Image");
        buyut.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        buyut.ImageOptions.ImageToTextIndent = 10;
        buyut.AccessibleName = "Ekranı kapla veya geri yükle";
        buyut.TabStop = false;
        // kapat
        kapat.Name = "kapat";
        kapat.Location = new Point(1106, 0);
        kapat.Size = new Size(54, 56);
        kapat.TabIndex = 8;
        kapat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        kapat.Text = "";
        kapat.ButtonStyle = BorderStyles.NoBorder;
        kapat.AllowFocus = true;
        kapat.ShowFocusRectangle = DefaultBoolean.False;
        kapat.Appearance.BackColor = Color.FromArgb(3, 34, 70);
        kapat.Appearance.Options.UseBackColor = true;
        kapat.Appearance.ForeColor = Color.FromArgb(255, 255, 255);
        kapat.Appearance.Options.UseForeColor = true;
        kapat.Appearance.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular);
        kapat.Appearance.Options.UseFont = true;
        kapat.AppearanceHovered.BackColor = Color.FromArgb(195, 44, 65);
        kapat.AppearanceHovered.Options.UseBackColor = true;
        kapat.AppearanceHovered.ForeColor = Color.FromArgb(255, 255, 255);
        kapat.AppearanceHovered.Options.UseForeColor = true;
        kapat.AppearancePressed.BackColor = Color.FromArgb(166, 38, 54);
        kapat.AppearancePressed.Options.UseBackColor = true;
        kapat.AppearancePressed.ForeColor = Color.FromArgb(255, 255, 255);
        kapat.AppearancePressed.Options.UseForeColor = true;
        kapat.ImageOptions.Image = (Image)resources.GetObject("kapat.ImageOptions.Image");
        kapat.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        kapat.ImageOptions.ImageToTextIndent = 10;
        kapat.AccessibleName = "Kapat";
        kapat.TabStop = false;
        // cizgi
        cizgi.Name = "cizgi";
        cizgi.Location = new Point(0, 56);
        cizgi.Size = new Size(1160, 2);
        cizgi.TabIndex = 9;
        cizgi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cizgi.BorderStyle = BorderStyles.NoBorder;
        cizgi.Appearance.BackColor = Color.FromArgb(0, 123, 255);
        cizgi.Appearance.Options.UseBackColor = true;
        // PencereBasligi
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1160, 58);
        Name = "PencereBasligi";
        Appearance.BackColor = Color.FromArgb(3, 34, 70);
        Appearance.Options.UseBackColor = true;
        Controls.Add(harfler);
        Controls.Add(simge);
        Controls.Add(marka);
        Controls.Add(ayrac);
        Controls.Add(sayfa);
        Controls.Add(kucult);
        Controls.Add(buyut);
        Controls.Add(kapat);
        Controls.Add(cizgi);
        ((System.ComponentModel.ISupportInitialize)cizgi).EndInit();
        ((System.ComponentModel.ISupportInitialize)ayrac).EndInit();
        cizgi.ResumeLayout(false);
        ayrac.ResumeLayout(false);
        ResumeLayout(false);
    }
    #endregion

    private LabelControl harfler;
    private LabelControl simge;
    private LabelControl marka;
    private PanelControl ayrac;
    private LabelControl sayfa;
    private SimpleButton kucult;
    private SimpleButton buyut;
    private SimpleButton kapat;
    private PanelControl cizgi;
}
