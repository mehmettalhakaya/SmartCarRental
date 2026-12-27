namespace Kiralama.Win {
    partial class KiralamaPaneli {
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
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
            bbiKaydet = new DevExpress.XtraBars.BarButtonItem();
            bsiRecordsCount = new DevExpress.XtraBars.BarStaticItem();
            bbiNew = new DevExpress.XtraBars.BarButtonItem();
            bbiEdit = new DevExpress.XtraBars.BarButtonItem();
            bbiDelete = new DevExpress.XtraBars.BarButtonItem();
            bbiRefresh = new DevExpress.XtraBars.BarButtonItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            dateEdit1 = new DevExpress.XtraEditors.DateEdit();
            dateEdit2 = new DevExpress.XtraEditors.DateEdit();
            hasarAciklamasi = new DevExpress.XtraEditors.TextEdit();
            checkedComboBoxEdit1 = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit1.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit1.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit2.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit2.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hasarAciklamasi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)checkedComboBoxEdit1.Properties).BeginInit();
            SuspendLayout();
            //
            // gridControl
            //
            gridControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridControl.Location = new Point(0, 211);
            gridControl.MainView = gridView;
            gridControl.MenuManager = ribbonControl;
            gridControl.Name = "gridControl";
            gridControl.Size = new Size(800, 362);
            gridControl.TabIndex = 2;
            gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView });
            //
            // gridView
            //
            gridView.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            gridView.GridControl = gridControl;
            gridView.Name = "gridView";
            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsBehavior.ReadOnly = true;
            gridView.OptionsView.ShowGroupPanel = false;
            //
            // ribbonControl
            //
            ribbonControl.ExpandCollapseItem.Id = 0;
            ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem, bbiKaydet, bsiRecordsCount, bbiNew, bbiEdit, bbiDelete, bbiRefresh });
            ribbonControl.Location = new Point(0, 0);
            ribbonControl.MaxItemId = 20;
            ribbonControl.Name = "ribbonControl";
            ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbonControl.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2013;
            ribbonControl.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbonControl.Size = new Size(800, 126);
            ribbonControl.StatusBar = ribbonStatusBar;
            ribbonControl.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            //
            // bbiKaydet
            //
            bbiKaydet.Caption = "Rezervasyon yap";
            bbiKaydet.Id = 14;
            bbiKaydet.ImageOptions.ImageUri.Uri = "Save";
            bbiKaydet.Name = "bbiKaydet";
            //
            // bsiRecordsCount
            //
            bsiRecordsCount.Caption = "0 kayıt";
            bsiRecordsCount.Id = 15;
            bsiRecordsCount.Name = "bsiRecordsCount";
            //
            // bbiNew
            //
            bbiNew.Caption = "Araç bul";
            bbiNew.Id = 16;
            bbiNew.ImageOptions.ImageUri.Uri = "Find";
            bbiNew.Name = "bbiNew";
            //
            // bbiEdit
            //
            bbiEdit.Caption = "Hasar bildir";
            bbiEdit.Id = 17;
            bbiEdit.ImageOptions.ImageUri.Uri = "Edit";
            bbiEdit.Name = "bbiEdit";
            //
            // bbiDelete
            //
            bbiDelete.Caption = "İptal et";
            bbiDelete.Id = 18;
            bbiDelete.ImageOptions.ImageUri.Uri = "Delete";
            bbiDelete.Name = "bbiDelete";
            //
            // bbiRefresh
            //
            bbiRefresh.Caption = "Yenile";
            bbiRefresh.Id = 19;
            bbiRefresh.ImageOptions.ImageUri.Uri = "Refresh";
            bbiRefresh.Name = "bbiRefresh";
            //
            // ribbonPage1
            //
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1, ribbonPageGroup2 });
            ribbonPage1.MergeOrder = 0;
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "Araç kirala";
            //
            // ribbonPageGroup1
            //
            ribbonPageGroup1.AllowTextClipping = false;
            ribbonPageGroup1.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            ribbonPageGroup1.ItemLinks.Add(bbiNew);
            ribbonPageGroup1.ItemLinks.Add(bbiEdit);
            ribbonPageGroup1.ItemLinks.Add(bbiDelete);
            ribbonPageGroup1.ItemLinks.Add(bbiRefresh);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "İşlemler";
            //
            // ribbonPageGroup2
            //
            ribbonPageGroup2.AllowTextClipping = false;
            ribbonPageGroup2.CaptionButtonVisible = DevExpress.Utils.DefaultBoolean.False;
            ribbonPageGroup2.ItemLinks.Add(bbiKaydet);
            ribbonPageGroup2.Name = "ribbonPageGroup2";
            ribbonPageGroup2.Text = "Kiralama";
            //
            // ribbonStatusBar
            //
            ribbonStatusBar.ItemLinks.Add(bsiRecordsCount);
            ribbonStatusBar.Location = new Point(0, 573);
            ribbonStatusBar.Name = "ribbonStatusBar";
            ribbonStatusBar.Ribbon = ribbonControl;
            ribbonStatusBar.Size = new Size(800, 27);
            //
            // dateEdit1
            //
            dateEdit1.EditValue = null;
            dateEdit1.Location = new Point(18, 162);
            dateEdit1.MenuManager = ribbonControl;
            dateEdit1.Name = "dateEdit1";
            dateEdit1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEdit1.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEdit1.Properties.AutoHeight = false;
            dateEdit1.Size = new Size(170, 30);
            dateEdit1.TabIndex = 5;
            //
            // dateEdit2
            //
            dateEdit2.EditValue = null;
            dateEdit2.Location = new Point(206, 162);
            dateEdit2.MenuManager = ribbonControl;
            dateEdit2.Name = "dateEdit2";
            dateEdit2.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEdit2.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEdit2.Properties.AutoHeight = false;
            dateEdit2.Size = new Size(170, 30);
            dateEdit2.TabIndex = 8;
            //
            hasarAciklamasi.Location = new Point(206, 162);
            hasarAciklamasi.MaximumSize = new Size(0, 30);
            hasarAciklamasi.MinimumSize = new Size(0, 30);
            hasarAciklamasi.Name = "hasarAciklamasi";
            hasarAciklamasi.Properties.ValidateOnEnterKey = true;
            hasarAciklamasi.Size = new Size(574, 30);
            hasarAciklamasi.TabIndex = 13;
            hasarAciklamasi.Properties.MaxLength = 2000;
            hasarAciklamasi.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            hasarAciklamasi.Visible = false;
            // checkedComboBoxEdit1
            //
            checkedComboBoxEdit1.Location = new Point(394, 162);
            checkedComboBoxEdit1.MenuManager = ribbonControl;
            checkedComboBoxEdit1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            checkedComboBoxEdit1.Properties.NullText = "Ek hizmet seçin";
            checkedComboBoxEdit1.Name = "checkedComboBoxEdit1";
            checkedComboBoxEdit1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            checkedComboBoxEdit1.Properties.AutoHeight = false;
            checkedComboBoxEdit1.Size = new Size(386, 30);
            checkedComboBoxEdit1.TabIndex = 9;
            //
            // labelControl1
            //
            labelControl1.Location = new Point(18, 142);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(63, 13);
            labelControl1.TabIndex = 10;
            labelControl1.Text = "Alış tarihi";
            //
            // labelControl3
            //
            labelControl3.Location = new Point(394, 142);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new Size(63, 13);
            labelControl3.TabIndex = 12;
            labelControl3.Text = "Ek hizmetler (isteğe bağlı)";
            //
            // labelControl2
            //
            labelControl2.Location = new Point(206, 142);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new Size(63, 13);
            labelControl2.TabIndex = 11;
            labelControl2.Text = "İade tarihi";
            //
            // KiralamaPaneli
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(labelControl3);
            Controls.Add(labelControl2);
            Controls.Add(labelControl1);
            Controls.Add(hasarAciklamasi);
            Controls.Add(checkedComboBoxEdit1);
            Controls.Add(dateEdit2);
            Controls.Add(dateEdit1);
            Controls.Add(gridControl);
            Controls.Add(ribbonStatusBar);
            Controls.Add(ribbonControl);
            Name = "KiralamaPaneli";
            Size = new Size(800, 600);
            ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit1.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit1.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit2.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit2.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)hasarAciklamasi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)checkedComboBoxEdit1.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.BarButtonItem bbiKaydet;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.BarStaticItem bsiRecordsCount;
        private DevExpress.XtraBars.BarButtonItem bbiNew;
        private DevExpress.XtraBars.BarButtonItem bbiEdit;
        private DevExpress.XtraBars.BarButtonItem bbiDelete;
        private DevExpress.XtraBars.BarButtonItem bbiRefresh;
        private DevExpress.XtraEditors.DateEdit dateEdit1;
        private DevExpress.XtraEditors.DateEdit dateEdit2;
        private DevExpress.XtraEditors.TextEdit hasarAciklamasi;
        private DevExpress.XtraEditors.CheckedComboBoxEdit checkedComboBoxEdit1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
    }
}
