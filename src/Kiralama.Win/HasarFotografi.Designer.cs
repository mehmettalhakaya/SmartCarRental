using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace Kiralama.Win;

partial class HasarFotografi
{
    private void InitializeComponent()
    {
        fotograf = new PictureEdit();
        ((System.ComponentModel.ISupportInitialize)fotograf.Properties).BeginInit();
        SuspendLayout();
        //
        // fotograf
        //
        fotograf.Dock = DockStyle.Fill;
        fotograf.Name = "fotograf";
        fotograf.Properties.ReadOnly = true;
        fotograf.Properties.ShowMenu = false;
        fotograf.Properties.SizeMode = PictureSizeMode.Zoom;
        fotograf.Size = new Size(620, 420);
        fotograf.TabStop = false;
        //
        // HasarFotografi
        //
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        Controls.Add(fotograf);
        Name = "HasarFotografi";
        Size = new Size(620, 420);
        ((System.ComponentModel.ISupportInitialize)fotograf.Properties).EndInit();
        ResumeLayout(false);
    }

    private PictureEdit fotograf;
}
