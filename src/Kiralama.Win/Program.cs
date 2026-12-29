using DevExpress.XtraEditors;
using Kiralama.Core;
using Kiralama.Data;

namespace Kiralama.Win;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try { SiteHesapServisi.OrtamAdresi(); }
        catch (HesapHatasi hata)
        {
            XtraMessageBox.Show(hata.Message, "API adresi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        Application.Run(new GirisFormu());
    }
}
