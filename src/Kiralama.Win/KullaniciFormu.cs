using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class KullaniciFormu : XtraForm
{
    public KullaniciFormu()
    {
        InitializeComponent();
        var sec = PanelGezintisi.Bagla(yanMenu, menuDugmesi, araclarMenusu, ustCubuk);
        kiralamaPaneli1.RezervasyonOlusturuldu += () => sec(rezervasyonlarMenusu);
    }

    internal KullaniciFormu(Oturum oturum, IProfilServisi servis, IKiralamaServisi kiralama,
        Action<string> sonuc) : this()
    {
        if (oturum.Rol != Rol.Kullanici) throw new HesapHatasi("Panel yetkisi doğrulanamadı.");
        void Kapat(string mesaj)
        {
            sonuc(mesaj);
            Close();
        }

        profilAyarlari1.Visible = false;
        profilAyarlari1.OturumuKapat += Kapat;
        kiralamaPaneli1.OturumuKapat += Kapat;
        kiralamaPaneli1.GezisIzni += izin => yanMenu.Enabled = izin;
        kiralamaPaneli1.Bagla(oturum, kiralama);
        asistanPaneli1.Bagla((konu, tercih, ct) => KiralamaOzeti.KullaniciAsync(oturum, kiralama,
            kiralamaPaneli1.SonArama, kiralamaPaneli1.Talep(), konu, ct, tercih), Kapat);
        asistanMenusu.Click += (_, _) =>
        {
            profilAyarlari1.Visible = kiralamaPaneli1.Visible = false;
            asistanPaneli1.Visible = true;
        };

        Task Ac(bool gecmis)
        {
            profilAyarlari1.Visible = false;
            asistanPaneli1.Visible = false;
            kiralamaPaneli1.Visible = true;
            return kiralamaPaneli1.AcAsync(gecmis);
        }

        Shown += async (_, _) => await Ac(false);
        araclarMenusu.Click += async (_, _) => await Ac(false);
        rezervasyonlarMenusu.Click += async (_, _) => await Ac(true);
        hesapMenusu.Click += async (_, _) =>
        {
            kiralamaPaneli1.Visible = false;
            asistanPaneli1.Visible = false;
            profilAyarlari1.Visible = true;
            await profilAyarlari1.BaglaAsync(oturum, servis);
        };
    }
}
