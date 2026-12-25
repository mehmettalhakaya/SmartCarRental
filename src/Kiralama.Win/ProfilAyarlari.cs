using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class ProfilAyarlari : XtraUserControl
{
    private readonly CancellationTokenSource iptal = new();
    private IProfilServisi? servis;
    private Oturum? oturum;
    private Profil? profil;
    private bool mesgul;

    internal event Action<string>? OturumuKapat;

    public ProfilAyarlari()
    {
        InitializeComponent();
        if (mvvmContext.IsDesignMode) return;
        Disposed += (_, _) => iptal.Cancel();
        cikisDugmesi.Click += (_, _) => OturumuKapat?.Invoke("");
        closeButton.Click += (_, _) => OturumuKapat?.Invoke("");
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
        if (mesgul) return;
        oturum = kullanici;
        servis = hesaplar;
        await CalistirAsync(async () =>
        {
            profil = await hesaplar.OkuAsync(kullanici, iptal.Token);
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
        if (mesgul || oturum == null || servis == null) return;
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
            await servis.GuncelleAsync(oturum, ad, eposta, mevcutSifreAlani.Text, yeni, iptal.Token);
            if (!IsDisposed) OturumuKapat?.Invoke("Profil güncellendi. Yeni bilgilerinizle giriş yapın.");
        });
    }

    private async Task CalistirAsync(Func<Task> islem)
    {
        mesgul = true;
        dataLayoutControl1.Enabled = false;
        durum.Text = "Lütfen bekleyin…";
        try
        {
            await islem();
            if (!IsDisposed) durum.Text = "";
        }
        catch (OturumGecersiz hata)
        {
            if (!IsDisposed) OturumuKapat?.Invoke(hata.Message);
        }
        catch (HesapHatasi hata)
        {
            if (!IsDisposed)
            {
                durum.Text = "";
                yonlendirme.Text = hata.Message;
                if (profil == null) kaydetDugmesi.Text = "Tekrar dene";
                mevcutSifreAlani.Text = "";
            }
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested) { }
        finally
        {
            mesgul = false;
            if (!IsDisposed)
            {
                dataLayoutControl1.Enabled = true;
                kullaniciAdiAlani.Enabled = epostaAlani.Enabled = mevcutSifreAlani.Enabled =
                    sifreDegistir.Enabled = profil != null;
                yeniSifreAlani.Enabled = profil != null && sifreDegistir.Checked;
            }
        }
    }
}
