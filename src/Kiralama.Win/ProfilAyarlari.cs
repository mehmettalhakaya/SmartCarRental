using Kiralama.Core;

namespace Kiralama.Win;

public partial class ProfilAyarlari : IslemPaneli
{
    private IProfilServisi? servis;
    private Oturum? oturum;
    private Profil? profil;

    public ProfilAyarlari()
    {
        InitializeComponent();
        cikisDugmesi.Click += (_, _) => OturumuSonlandir("");
        kaydetDugmesi.Click += Kaydet;
        sifreDegistir.CheckedChanged += (_, _) => ParolaSecimi();
        ParolaSecimi();
    }

    private void ParolaSecimi()
    {
        yeniSifreAlani.Text = "";
        yeniSifreAlani.Enabled = sifreDegistir.Checked;
        durum.Text = sifreDegistir.Checked ? "Yeni şifre en az 8 karakter olmalı." : "";
    }

    internal async Task BaglaAsync(Oturum kullanici, IProfilServisi hesaplar)
    {
        if (Mesgul) return;
        oturum = kullanici;
        servis = hesaplar;
        await CalistirAsync(async () =>
        {
            profil = await hesaplar.OkuAsync(kullanici, Iptal);
            if (IsDisposed) return;
            kullaniciAdiAlani.Text = profil.KullaniciAdi;
            epostaAlani.Text = profil.Eposta;
            headerTextLabel.Text = profil.Rol == Rol.Yonetici ? "Yönetici profili" : "Kullanıcı profili";
            yonlendirme.Text = "Değişiklikleri mevcut şifrenizle onaylayın.";
            kaydetDugmesi.Text = "Kaydet";
        });
    }

    private async void Kaydet(object? sender, EventArgs e)
    {
        if (Mesgul || oturum == null || servis == null) return;
        if (profil == null)
        {
            await BaglaAsync(oturum, servis);
            return;
        }

        await CalistirAsync(async () =>
        {
            string ad = kullaniciAdiAlani.Text.Trim();
            string eposta = epostaAlani.Text.Trim();
            string? yeni = sifreDegistir.Checked ? yeniSifreAlani.Text : null;
            if (yeni == null && ad.Equals(profil.KullaniciAdi, StringComparison.OrdinalIgnoreCase)
                && eposta.Equals(profil.Eposta, StringComparison.OrdinalIgnoreCase))
                throw new HesapHatasi("Önce bir hesap bilgisini değiştirin.");
            await servis.GuncelleAsync(oturum, ad, eposta, mevcutSifreAlani.Text, yeni, Iptal);
            OturumuSonlandir("Profil güncellendi. Yeni bilgilerinizle giriş yapın.");
        });
    }

    protected override void MesgulDegisti(bool mesgul)
    {
        dataLayoutControl1.Enabled = !mesgul;
        durum.Text = mesgul ? "Lütfen bekleyin…" : "";
        if (mesgul) return;
        kullaniciAdiAlani.Enabled = epostaAlani.Enabled = mevcutSifreAlani.Enabled =
            sifreDegistir.Enabled = profil != null;
        yeniSifreAlani.Enabled = profil != null && sifreDegistir.Checked;
    }

    protected override void HataGoster(string mesaj)
    {
        yonlendirme.Text = mesaj;
        if (profil == null) kaydetDugmesi.Text = "Tekrar dene";
        mevcutSifreAlani.Text = "";
    }
}
