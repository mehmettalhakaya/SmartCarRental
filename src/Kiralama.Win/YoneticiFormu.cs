using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class YoneticiFormu : XtraForm
{
    private readonly Oturum? oturum;
    private readonly IProfilServisi? profil;

    public YoneticiFormu()
    {
        InitializeComponent();
        PanelGezintisi.Bagla(yanMenu, menuDugmesi, araclarMenusu, ustCubuk);
    }

    internal YoneticiFormu(Oturum oturum, IProfilServisi servis, IYonetimServisi yonetim,
        Action<string> sonuc) : this()
    {
        if (oturum.Rol != Rol.Yonetici) throw new HesapHatasi("Panel yetkisi doğrulanamadı.");
        this.oturum = oturum;
        profil = servis;
        void Kapat(string mesaj)
        {
            sonuc(mesaj);
            Close();
        }
        profilAyarlari1.Visible = false;
        profilAyarlari1.OturumuKapat += Kapat;
        yonetimListesi1.OturumuKapat += Kapat;
        yonetimListesi1.GezisIzni += izin => yanMenu.Enabled = izin;
        yonetimListesi1.FotografGetir += (id, iptal) => yonetim.FotografAsync(oturum, id, iptal);
        yonetimListesi1.Kaydet += (satir, iptal) => satir switch
        {
            AracSatiri arac => yonetim.KaydetAsync(oturum, arac, iptal),
            HizmetSatiri hizmet => yonetim.HizmetKaydetAsync(oturum, hizmet, iptal),
            _ => throw new HesapHatasi("Bu kayıt düzenlenemez.")
        };
        yonetimListesi1.Sil += (satir, iptal) => satir switch
        {
            AracSatiri => yonetim.SilAsync(oturum, satir.Id, iptal),
            HizmetSatiri => yonetim.HizmetSilAsync(oturum, satir.Id, iptal),
            _ => throw new HesapHatasi("Bu kayıt silinemez.")
        };

        asistanPaneli1.Bagla((konu, tercih, ct) =>
            KiralamaOzeti.YoneticiAsync(oturum, yonetim, konu, ct, tercih), Kapat);
        asistanMenusu.Click += (_, _) =>
        {
            yonetimListesi1.Visible = profilAyarlari1.Visible = analizPaneli1.Visible = false;
            asistanPaneli1.Visible = true;
        };

        analizPaneli1.Bagla();
        analizMenusu.Click += (_, _) =>
        {
            yonetimListesi1.Visible = profilAyarlari1.Visible = asistanPaneli1.Visible = false;
            analizPaneli1.Visible = true;
        };

        Task AraclariAc() => Ac(araclarMenusu.AccessibleName!, token => yonetim.AraclarAsync(oturum, token));
        Shown += async (_, _) => await AraclariAc();
        araclarMenusu.Click += async (_, _) => await AraclariAc();
        musterilerMenusu.Click += async (_, _) =>
            await Ac(musterilerMenusu.AccessibleName!, token => yonetim.MusterilerAsync(oturum, token));
        hizmetlerMenusu.Click += async (_, _) =>
            await Ac(hizmetlerMenusu.AccessibleName!, token => yonetim.HizmetlerAsync(oturum, token));
        rezervasyonlarMenusu.Click += async (_, _) =>
            await Ac(rezervasyonlarMenusu.AccessibleName!, token => yonetim.RezervasyonlarAsync(oturum, token));
        kazalarMenusu.Click += async (_, _) =>
            await Ac(kazalarMenusu.AccessibleName!, token => yonetim.KazalarAsync(oturum, token));
    }

    private Task Ac<T>(string baslik, Func<CancellationToken, Task<T[]>> getir)
    {
        profilAyarlari1.Visible = false;
        asistanPaneli1.Visible = analizPaneli1.Visible = false;
        yonetimListesi1.Visible = true;
        return yonetimListesi1.ListeleAsync(baslik, getir);
    }

    private async void HesapAc(object? sender, EventArgs e)
    {
        if (oturum == null || profil == null) return;
        yonetimListesi1.Visible = false;
        asistanPaneli1.Visible = analizPaneli1.Visible = false;
        profilAyarlari1.Visible = true;
        await profilAyarlari1.BaglaAsync(oturum, profil);
    }
}
