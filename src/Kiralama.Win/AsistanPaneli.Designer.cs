namespace Kiralama.Win {
    partial class AsistanPaneli {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            soru = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)soru.Properties).BeginInit();
            baslik = new DevExpress.XtraEditors.LabelControl();
            ipucu = new DevExpress.XtraEditors.LabelControl();
            sor = new DevExpress.XtraEditors.SimpleButton();
            acikla = new DevExpress.XtraEditors.SimpleButton();
            durdur = new DevExpress.XtraEditors.SimpleButton();
            uyari = new DevExpress.XtraEditors.LabelControl();
            konu = new DevExpress.XtraEditors.LabelControl();
            cevap = new DevExpress.XtraEditors.MemoEdit();
            ((System.ComponentModel.ISupportInitialize)cevap.Properties).BeginInit();
            sayac = new DevExpress.XtraEditors.LabelControl();
            aciklama = new DevExpress.XtraEditors.LabelControl();
            SuspendLayout();
            //
            //
            // soru
            //
            soru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            soru.Properties.AutoHeight = false;
            soru.Properties.MaxLength = 300;
            soru.Properties.NullValuePrompt = "Örneğin, en ucuz araç hangisi?";
            soru.Properties.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            soru.Properties.Appearance.Options.UseFont = true;
            soru.Location = new Point(28, 112);
            soru.Name = "soru";
            soru.Size = new Size(844, 42);
            soru.TabIndex = 0;
            //
            //
            // baslik
            //
            baslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            baslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            baslik.Text = "Kiralama asistanı";
            baslik.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            baslik.Appearance.Options.UseFont = true;
            baslik.Location = new Point(28, 21);
            baslik.Name = "baslik";
            baslik.Size = new Size(840, 40);
            baslik.TabIndex = 1;
            //
            //
            // ipucu
            //
            ipucu.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            ipucu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ipucu.Text = "Müsaitlik, fiyat, ek hizmet, iptal, hasar, geçmiş veya şifre hakkında bir soru sorun.";
            ipucu.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            ipucu.Appearance.Options.UseFont = true;
            ipucu.Location = new Point(30, 61);
            ipucu.Name = "ipucu";
            ipucu.Size = new Size(840, 32);
            ipucu.TabIndex = 2;
            //
            //
            // sor
            //
            sor.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Primary;
            sor.Appearance.Options.UseBackColor = true;
            sor.Text = "Hızlı yanıt";
            sor.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            sor.Appearance.Options.UseFont = true;
            sor.Location = new Point(28, 170);
            sor.Name = "sor";
            sor.Size = new Size(155, 37);
            sor.TabIndex = 3;
            //
            //
            // acikla
            //
            acikla.Text = "Qwen ile açıkla";
            acikla.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            acikla.Appearance.Options.UseFont = true;
            acikla.Location = new Point(195, 170);
            acikla.Name = "acikla";
            acikla.Size = new Size(176, 37);
            acikla.TabIndex = 4;
            //
            //
            // durdur
            //
            durdur.Text = "Durdur";
            durdur.Enabled = false;
            durdur.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            durdur.Appearance.Options.UseFont = true;
            durdur.Location = new Point(383, 170);
            durdur.Name = "durdur";
            durdur.Size = new Size(109, 37);
            durdur.TabIndex = 5;
            //
            //
            // uyari
            //
            uyari.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            uyari.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            uyari.Text = "Sorunuza şifre veya kişisel bilgi yazmayın.";
            uyari.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            uyari.Appearance.Options.UseFont = true;
            uyari.Location = new Point(510, 170);
            uyari.Name = "uyari";
            uyari.Size = new Size(360, 37);
            uyari.TabIndex = 6;
            //
            //
            // konu
            //
            konu.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            konu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            konu.Text = "Yanıt";
            konu.Appearance.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            konu.Appearance.Options.UseFont = true;
            konu.Appearance.ForeColor = Color.FromArgb(25, 99, 174);
            konu.Appearance.Options.UseForeColor = true;
            konu.Location = new Point(28, 234);
            konu.Name = "konu";
            konu.Size = new Size(844, 28);
            konu.TabIndex = 7;
            //
            //
            // cevap
            //
            cevap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            cevap.Properties.ReadOnly = true;
            cevap.Properties.ScrollBars = ScrollBars.Vertical;
            cevap.Properties.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            cevap.Properties.Appearance.Options.UseFont = true;
            cevap.Location = new Point(28, 272);
            cevap.Name = "cevap";
            cevap.Size = new Size(844, 235);
            cevap.TabIndex = 8;
            //
            //
            // sayac
            //
            sayac.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            sayac.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            sayac.Text = "Hızlı yanıt, dil modeli çağırmaz.";
            sayac.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            sayac.Appearance.Options.UseFont = true;
            sayac.Location = new Point(28, 515);
            sayac.Name = "sayac";
            sayac.Size = new Size(844, 28);
            sayac.TabIndex = 9;
            //
            //
            // aciklama
            //
            aciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            aciklama.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            aciklama.Text = "Qwen yalnızca bu bilgisayarda çalışır. Üretilen açıklamayı kaynak metinle karşılaştırın.";
            aciklama.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            aciklama.Appearance.Options.UseFont = true;
            aciklama.Location = new Point(28, 545);
            aciklama.Name = "aciklama";
            aciklama.Size = new Size(844, 25);
            aciklama.TabIndex = 10;
            //
            // AsistanPaneli
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Name = "AsistanPaneli";
            Size = new Size(900, 590);
            Controls.Add(soru);
            ((System.ComponentModel.ISupportInitialize)soru.Properties).EndInit();
            Controls.Add(baslik);
            Controls.Add(ipucu);
            Controls.Add(sor);
            Controls.Add(acikla);
            Controls.Add(durdur);
            Controls.Add(uyari);
            Controls.Add(konu);
            Controls.Add(cevap);
            ((System.ComponentModel.ISupportInitialize)cevap.Properties).EndInit();
            Controls.Add(sayac);
            Controls.Add(aciklama);
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private DevExpress.XtraEditors.LabelControl aciklama;
        private DevExpress.XtraEditors.LabelControl sayac;
        private DevExpress.XtraEditors.MemoEdit cevap;
        private DevExpress.XtraEditors.LabelControl konu;
        private DevExpress.XtraEditors.LabelControl uyari;
        private DevExpress.XtraEditors.SimpleButton durdur;
        private DevExpress.XtraEditors.SimpleButton acikla;
        private DevExpress.XtraEditors.SimpleButton sor;
        private DevExpress.XtraEditors.LabelControl ipucu;
        private DevExpress.XtraEditors.LabelControl baslik;
        private DevExpress.XtraEditors.TextEdit soru;
    }
}
