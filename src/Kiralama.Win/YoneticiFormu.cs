using DevExpress.XtraBars.FluentDesignSystem;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class YoneticiFormu : FluentDesignForm
{
    public YoneticiFormu()
    {
        InitializeComponent();
    }

    internal YoneticiFormu(Oturum oturum, IProfilServisi servis, Action<string> sonuc) : this()
    {
        if (oturum.Rol != Rol.Yonetici) throw new HesapHatasi("Panel yetkisi doğrulanamadı.");
        profilAyarlari1.OturumuKapat += mesaj =>
        {
            sonuc(mesaj);
            Close();
        };
        Shown += async (_, _) => await profilAyarlari1.BaglaAsync(oturum, servis);
    }

    private void accordionControlElement1_Click(object? sender, EventArgs e)
    {
        profilAyarlari1.Select();
    }
}
