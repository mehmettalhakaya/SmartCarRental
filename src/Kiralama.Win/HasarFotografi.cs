using System.IO;
using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class HasarFotografi : XtraUserControl
{
    public HasarFotografi() => InitializeComponent();

    internal static void Goster(IWin32Window sahip, byte[] veri, string baslik)
    {
        using var akis = new MemoryStream(veri, writable: false);
        using var resim = ResmiAc(akis);
        using var panel = new HasarFotografi();
        panel.fotograf.Image = resim;
        XtraDialog.Show(sahip, panel, baslik, MessageBoxButtons.OK);
    }

    private static Image ResmiAc(Stream akis)
    {
        try { return Image.FromStream(akis, false, true); }
        catch (Exception hata) when (hata is ArgumentException or OutOfMemoryException)
        {
            throw new HesapHatasi("Hasar fotoğrafı okunamadı.");
        }
    }
}
