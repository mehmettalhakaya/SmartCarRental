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
        private void InitializeComponent() {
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
            ((System.ComponentModel.ISupportInitialize)(gridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(gridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(ribbonControl)).BeginInit();
            SuspendLayout();
            //
            // gridControl
            //
            gridControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridControl.Location = new System.Drawing.Point(0, 211);
            gridControl.MainView = gridView;
            gridControl.MenuManager = ribbonControl;
            gridControl.Name = "gridControl";
            gridControl.Size = new System.Drawing.Size(800, 362);
            gridControl.TabIndex = 2;
            gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            gridView});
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
            ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            ribbonControl.ExpandCollapseItem,
            bbiKaydet,
            bsiRecordsCount,
            bbiNew,
            bbiEdit,
            bbiDelete,
            bbiRefresh});
            ribbonControl.Location = new System.Drawing.Point(0, 0);
            ribbonControl.MaxItemId = 20;
            ribbonControl.Name = "ribbonControl";
            ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            ribbonPage1});
            ribbonControl.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2013;
            ribbonControl.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbonControl.Size = new System.Drawing.Size(800, 116);
            ribbonControl.StatusBar = ribbonStatusBar;
            ribbonControl.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            //
            // bbiKaydet
            //
            bbiKaydet.Caption = "Rezervasyon yap";
            bbiKaydet.Id = 14;
            bbiKaydet.ImageUri.Uri = "Save";
            bbiKaydet.Name = "bbiKaydet";
            //
            // bsiRecordsCount
            //
            bsiRecordsCount.Caption = "0 kayıt";
            bsiRecordsCount.Id = 15;
            bsiRecordsCount.Name = "bsiRecordsCount";
            bsiRecordsCount.TextAlignment = System.Drawing.StringAlignment.Near;
            //
            // bbiNew
            //
            bbiNew.Caption = "Araç bul";
            bbiNew.Id = 16;
            bbiNew.ImageUri.Uri = "New";
            bbiNew.Name = "bbiNew";
            //
            // bbiEdit
            //
            bbiEdit.Caption = "Hasar bildir";
            bbiEdit.Id = 17;
            bbiEdit.ImageUri.Uri = "Edit";
            bbiEdit.Name = "bbiEdit";
            //
            // bbiDelete
            //
            bbiDelete.Caption = "İptal et";
            bbiDelete.Id = 18;
            bbiDelete.ImageUri.Uri = "Delete";
            bbiDelete.Name = "bbiDelete";
            //
            // bbiRefresh
            //
            bbiRefresh.Caption = "Yenile";
            bbiRefresh.Id = 19;
            bbiRefresh.ImageUri.Uri = "Refresh";
            bbiRefresh.Name = "bbiRefresh";
            //
            // ribbonPage1
            //
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            ribbonPageGroup1,
            ribbonPageGroup2});
            ribbonPage1.MergeOrder = 0;
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "Araç kirala";
            //
            // ribbonPageGroup1
            //
            ribbonPageGroup1.AllowTextClipping = false;
            ribbonPageGroup1.ItemLinks.Add(bbiNew);
            ribbonPageGroup1.ItemLinks.Add(bbiEdit);
            ribbonPageGroup1.ItemLinks.Add(bbiDelete);
            ribbonPageGroup1.ItemLinks.Add(bbiRefresh);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.ShowCaptionButton = false;
            ribbonPageGroup1.Text = "İşlemler";
            //
            // ribbonPageGroup2
            //
            ribbonPageGroup2.AllowTextClipping = false;
            ribbonPageGroup2.ItemLinks.Add(bbiKaydet);
            ribbonPageGroup2.Name = "ribbonPageGroup2";
            ribbonPageGroup2.ShowCaptionButton = false;
            ribbonPageGroup2.Text = "Değişiklikler";
            //
            // ribbonStatusBar
            //
            ribbonStatusBar.ItemLinks.Add(bsiRecordsCount);
            ribbonStatusBar.Location = new System.Drawing.Point(0, 573);
            ribbonStatusBar.Name = "ribbonStatusBar";
            ribbonStatusBar.Ribbon = ribbonControl;
            ribbonStatusBar.Size = new System.Drawing.Size(800, 27);
            //
            // KiralamaPaneli
            //
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(gridControl);
            Controls.Add(ribbonStatusBar);
            Controls.Add(ribbonControl);
            Name = "KiralamaPaneli";
            Size = new System.Drawing.Size(800, 600);
            ((System.ComponentModel.ISupportInitialize)(gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(ribbonControl)).EndInit();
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
    }
}
