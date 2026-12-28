namespace Kiralama.Win {
    partial class AnalizPaneli {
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
            baslik = new DevExpress.XtraEditors.LabelControl();
            yenile = new DevExpress.XtraEditors.SimpleButton();
            pdfKaydet = new DevExpress.XtraEditors.SimpleButton();
            kaynak = new DevExpress.XtraEditors.LabelControl();
            etiket0 = new DevExpress.XtraEditors.LabelControl();
            deger0 = new DevExpress.XtraEditors.LabelControl();
            etiket1 = new DevExpress.XtraEditors.LabelControl();
            deger1 = new DevExpress.XtraEditors.LabelControl();
            etiket2 = new DevExpress.XtraEditors.LabelControl();
            deger2 = new DevExpress.XtraEditors.LabelControl();
            etiket3 = new DevExpress.XtraEditors.LabelControl();
            deger3 = new DevExpress.XtraEditors.LabelControl();
            tur = new DevExpress.XtraEditors.ComboBoxEdit();
            ((System.ComponentModel.ISupportInitialize)tur.Properties).BeginInit();
            detay = new DevExpress.XtraEditors.LabelControl();
            grafik = new DevExpress.XtraCharts.ChartControl();
            ((System.ComponentModel.ISupportInitialize)grafik).BeginInit();
            durum = new DevExpress.XtraEditors.LabelControl();
            SuspendLayout();
            //
            //
            // baslik
            //
            baslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            baslik.Text = "Yapay zekâ ve token analizi";
            baslik.Appearance.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            baslik.Appearance.Options.UseFont = true;
            baslik.Location = new Point(28, 21);
            baslik.Name = "baslik";
            baslik.Size = new Size(505, 40);
            baslik.TabIndex = 0;
            //
            //
            // yenile
            // pdfKaydet
            //
            yenile.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Primary;
            yenile.Appearance.Options.UseBackColor = true;
            yenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pdfKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            yenile.Text = "Deneyi tekrarla";
            pdfKaydet.Text = "PDF kaydet";
            yenile.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            pdfKaydet.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            yenile.Appearance.Options.UseFont = true;
            pdfKaydet.Appearance.Options.UseFont = true;
            yenile.Location = new Point(690, 25);
            pdfKaydet.Location = new Point(539, 25);
            yenile.Name = "yenile";
            pdfKaydet.Name = "pdfKaydet";
            yenile.Size = new Size(180, 36);
            pdfKaydet.Size = new Size(137, 36);
            yenile.TabIndex = 1;
            pdfKaydet.TabIndex = 16;
            //
            //
            // kaynak
            //
            kaynak.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            kaynak.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            kaynak.Text = "Ölçüm hazırlanıyor…";
            kaynak.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            kaynak.Appearance.Options.UseFont = true;
            kaynak.Location = new Point(30, 65);
            kaynak.Name = "kaynak";
            kaynak.Size = new Size(842, 24);
            kaynak.TabIndex = 2;
            //
            //
            // etiket0
            //
            etiket0.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            etiket0.Text = "Giriş tokenı";
            etiket0.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            etiket0.Appearance.Options.UseFont = true;
            etiket0.Location = new Point(30, 111);
            etiket0.Name = "etiket0";
            etiket0.Size = new Size(205, 20);
            etiket0.TabIndex = 3;
            //
            //
            // deger0
            //
            deger0.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            deger0.Text = "—";
            deger0.Appearance.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            deger0.Appearance.Options.UseFont = true;
            deger0.Appearance.ForeColor = Color.FromArgb(25, 99, 174);
            deger0.Appearance.Options.UseForeColor = true;
            deger0.Location = new Point(28, 133);
            deger0.Name = "deger0";
            deger0.Size = new Size(211, 38);
            deger0.TabIndex = 4;
            //
            //
            // etiket1
            //
            etiket1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            etiket1.Text = "Giriş tasarrufu";
            etiket1.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            etiket1.Appearance.Options.UseFont = true;
            etiket1.Location = new Point(244, 111);
            etiket1.Name = "etiket1";
            etiket1.Size = new Size(205, 20);
            etiket1.TabIndex = 5;
            //
            //
            // deger1
            //
            deger1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            deger1.Text = "—";
            deger1.Appearance.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            deger1.Appearance.Options.UseFont = true;
            deger1.Appearance.ForeColor = Color.FromArgb(25, 99, 174);
            deger1.Appearance.Options.UseForeColor = true;
            deger1.Location = new Point(242, 133);
            deger1.Name = "deger1";
            deger1.Size = new Size(211, 38);
            deger1.TabIndex = 6;
            //
            //
            // etiket2
            //
            etiket2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            etiket2.Text = "Konu doğruluğu";
            etiket2.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            etiket2.Appearance.Options.UseFont = true;
            etiket2.Location = new Point(458, 111);
            etiket2.Name = "etiket2";
            etiket2.Size = new Size(205, 20);
            etiket2.TabIndex = 7;
            //
            //
            // deger2
            //
            deger2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            deger2.Text = "—";
            deger2.Appearance.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            deger2.Appearance.Options.UseFont = true;
            deger2.Appearance.ForeColor = Color.FromArgb(25, 99, 174);
            deger2.Appearance.Options.UseForeColor = true;
            deger2.Location = new Point(456, 133);
            deger2.Name = "deger2";
            deger2.Size = new Size(211, 38);
            deger2.TabIndex = 8;
            //
            //
            // etiket3
            //
            etiket3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            etiket3.Text = "Ortalama yanıt";
            etiket3.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            etiket3.Appearance.Options.UseFont = true;
            etiket3.Location = new Point(672, 111);
            etiket3.Name = "etiket3";
            etiket3.Size = new Size(205, 20);
            etiket3.TabIndex = 9;
            //
            //
            // deger3
            //
            deger3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            deger3.Text = "—";
            deger3.Appearance.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            deger3.Appearance.Options.UseFont = true;
            deger3.Appearance.ForeColor = Color.FromArgb(25, 99, 174);
            deger3.Appearance.Options.UseForeColor = true;
            deger3.Location = new Point(670, 133);
            deger3.Name = "deger3";
            deger3.Size = new Size(211, 38);
            deger3.TabIndex = 10;
            //
            //
            // tur
            //
            tur.Properties.AutoHeight = false;
            tur.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            tur.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            tur.Properties.Items.AddRange(new object[] { "Giriş tokenı", "Çıkış tokenı", "Yanıt süresi (ms)", "Giriş tasarrufu (%)", "Konu doğruluğu (%)" });
            tur.Properties.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            tur.Properties.Appearance.Options.UseFont = true;
            tur.Location = new Point(28, 194);
            tur.Name = "tur";
            tur.Size = new Size(249, 32);
            tur.TabIndex = 11;
            //
            //
            // detay
            //
            detay.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            detay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            detay.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            detay.Appearance.Options.UseFont = true;
            detay.Location = new Point(295, 192);
            detay.Name = "detay";
            detay.Size = new Size(580, 35);
            detay.TabIndex = 12;
            //
            //
            // grafik
            //
            grafik.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            grafik.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center;
            grafik.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.BottomOutside;
            grafik.Legend.Border.Visibility = DevExpress.Utils.DefaultBoolean.False;
            grafik.Legend.Direction = DevExpress.XtraCharts.LegendDirection.LeftToRight;
            grafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            grafik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            grafik.SeriesDataMember = "Seri";
            grafik.SeriesTemplate.ArgumentDataMember = "Ad";
            grafik.SeriesTemplate.ValueDataMembersSerializable = "Deger";
            grafik.Location = new Point(27, 239);
            grafik.Name = "grafik";
            grafik.Size = new Size(845, 279);
            grafik.TabIndex = 13;
            //
            //
            // durum
            //
            durum.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            durum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            durum.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            durum.Appearance.Options.UseFont = true;
            durum.Location = new Point(28, 530);
            durum.Name = "durum";
            durum.Size = new Size(850, 40);
            durum.TabIndex = 14;
            //
            // AnalizPaneli
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Name = "AnalizPaneli";
            Size = new Size(900, 590);
            Controls.Add(baslik);
            Controls.Add(yenile);
            Controls.Add(pdfKaydet);
            Controls.Add(kaynak);
            Controls.Add(etiket0);
            Controls.Add(deger0);
            Controls.Add(etiket1);
            Controls.Add(deger1);
            Controls.Add(etiket2);
            Controls.Add(deger2);
            Controls.Add(etiket3);
            Controls.Add(deger3);
            Controls.Add(tur);
            ((System.ComponentModel.ISupportInitialize)tur.Properties).EndInit();
            Controls.Add(detay);
            Controls.Add(grafik);
            ((System.ComponentModel.ISupportInitialize)grafik).EndInit();
            Controls.Add(durum);
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private DevExpress.XtraEditors.LabelControl durum;
        private DevExpress.XtraCharts.ChartControl grafik;
        private DevExpress.XtraEditors.LabelControl detay;
        private DevExpress.XtraEditors.ComboBoxEdit tur;
        private DevExpress.XtraEditors.LabelControl deger3;
        private DevExpress.XtraEditors.LabelControl etiket3;
        private DevExpress.XtraEditors.LabelControl deger2;
        private DevExpress.XtraEditors.LabelControl etiket2;
        private DevExpress.XtraEditors.LabelControl deger1;
        private DevExpress.XtraEditors.LabelControl etiket1;
        private DevExpress.XtraEditors.LabelControl deger0;
        private DevExpress.XtraEditors.LabelControl etiket0;
        private DevExpress.XtraEditors.LabelControl kaynak;
        private DevExpress.XtraEditors.SimpleButton yenile;
        private DevExpress.XtraEditors.SimpleButton pdfKaydet;
        private DevExpress.XtraEditors.LabelControl baslik;
    }
}
