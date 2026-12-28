namespace Kiralama.Win {
    partial class KullaniciFormu {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            fluentDesignFormContainer1 = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            asistanPaneli1 = new AsistanPaneli();
            profilAyarlari1 = new ProfilAyarlari();
            accordionControl1 = new DevExpress.XtraBars.Navigation.AccordionControl();
            araclarMenusu = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            rezervasyonlarMenusu = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            asistanMenusu = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            accordionControlElement1 = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            fluentDesignFormControl1 = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            fluentFormDefaultManager1 = new DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager(components);
            kiralamaPaneli1 = new KiralamaPaneli();
            fluentDesignFormContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)accordionControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fluentDesignFormControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fluentFormDefaultManager1).BeginInit();
            SuspendLayout();
            //
            // fluentDesignFormContainer1
            //
            fluentDesignFormContainer1.Controls.Add(kiralamaPaneli1);
            fluentDesignFormContainer1.Controls.Add(asistanPaneli1);
            fluentDesignFormContainer1.Controls.Add(profilAyarlari1);
            fluentDesignFormContainer1.Dock = DockStyle.Fill;
            fluentDesignFormContainer1.Location = new Point(191, 31);
            fluentDesignFormContainer1.Margin = new Padding(2);
            fluentDesignFormContainer1.Name = "fluentDesignFormContainer1";
            fluentDesignFormContainer1.Size = new Size(920, 600);
            fluentDesignFormContainer1.TabIndex = 0;
            //
            // asistanPaneli1
            //
            asistanPaneli1.Dock = DockStyle.Fill;
            asistanPaneli1.Location = new Point(0, 0);
            asistanPaneli1.Name = "asistanPaneli1";
            asistanPaneli1.Size = new Size(920, 600);
            asistanPaneli1.TabIndex = 3;
            asistanPaneli1.Visible = false;
            //
            // profilAyarlari1
            //
            profilAyarlari1.AutoValidate = AutoValidate.EnableAllowFocusChange;
            profilAyarlari1.Location = new Point(50, 9);
            profilAyarlari1.Name = "profilAyarlari1";
            profilAyarlari1.Size = new Size(550, 458);
            profilAyarlari1.TabIndex = 0;
            //
            // accordionControl1
            //
            accordionControl1.Dock = DockStyle.Left;
            accordionControl1.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { araclarMenusu, rezervasyonlarMenusu, asistanMenusu, accordionControlElement1 });
            accordionControl1.Location = new Point(0, 31);
            accordionControl1.Margin = new Padding(2);
            accordionControl1.Name = "accordionControl1";
            accordionControl1.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch;
            accordionControl1.Size = new Size(191, 600);
            accordionControl1.TabIndex = 1;
            accordionControl1.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            //
            // araclarMenusu
            //
            araclarMenusu.Name = "araclarMenusu";
            araclarMenusu.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            araclarMenusu.Text = "Ana sayfa";
            //
            // rezervasyonlarMenusu
            //
            rezervasyonlarMenusu.Name = "rezervasyonlarMenusu";
            rezervasyonlarMenusu.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            rezervasyonlarMenusu.Text = "Rezervasyonlarım";
            //
            // asistanMenusu
            //
            asistanMenusu.Name = "asistanMenusu";
            asistanMenusu.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            asistanMenusu.Text = "Kiralama asistanı";
            //
            // accordionControlElement1
            //
            accordionControlElement1.Name = "accordionControlElement1";
            accordionControlElement1.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            accordionControlElement1.Text = "Hesap ayarları";
            //
            // fluentDesignFormControl1
            //
            fluentDesignFormControl1.FluentDesignForm = this;
            fluentDesignFormControl1.Location = new Point(0, 0);
            fluentDesignFormControl1.Manager = fluentFormDefaultManager1;
            fluentDesignFormControl1.Margin = new Padding(2);
            fluentDesignFormControl1.Name = "fluentDesignFormControl1";
            fluentDesignFormControl1.Size = new Size(1111, 31);
            fluentDesignFormControl1.TabIndex = 2;
            fluentDesignFormControl1.TabStop = false;
            //
            // fluentFormDefaultManager1
            //
            fluentFormDefaultManager1.Form = this;
            //
            // kiralamaPaneli1
            //
            kiralamaPaneli1.Dock = DockStyle.Fill;
            kiralamaPaneli1.Location = new Point(0, 0);
            kiralamaPaneli1.Name = "kiralamaPaneli1";
            kiralamaPaneli1.Size = new Size(920, 600);
            kiralamaPaneli1.TabIndex = 1;
            //
            // KullaniciFormu
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1111, 631);
            ControlContainer = fluentDesignFormContainer1;
            Controls.Add(fluentDesignFormContainer1);
            Controls.Add(accordionControl1);
            Controls.Add(fluentDesignFormControl1);
            FluentDesignFormControl = fluentDesignFormControl1;
            Margin = new Padding(2);
            Name = "KullaniciFormu";
            StartPosition = FormStartPosition.CenterScreen;
            NavigationControl = accordionControl1;
            Text = "Akıllı Araç Kiralama · Kullanıcı";
            fluentDesignFormContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)accordionControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)fluentDesignFormControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)fluentFormDefaultManager1).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer fluentDesignFormContainer1;
        private DevExpress.XtraBars.Navigation.AccordionControl accordionControl1;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl fluentDesignFormControl1;
        private DevExpress.XtraBars.Navigation.AccordionControlElement araclarMenusu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement rezervasyonlarMenusu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement asistanMenusu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement accordionControlElement1;
        private DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager fluentFormDefaultManager1;
        private AsistanPaneli asistanPaneli1;
        private ProfilAyarlari profilAyarlari1;
        private KiralamaPaneli kiralamaPaneli1;
    }
}
