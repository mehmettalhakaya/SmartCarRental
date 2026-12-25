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
        simpleButton1.Click += (_, _) => OturumuKapat?.Invoke("");
        closeButton.Click += (_, _) => OturumuKapat?.Invoke("");
        sbLogin.Click += Kaydet;
        sifremiUnuttum.CheckedChanged += (_, _) => ParolaSecimi();
        ParolaSecimi();
    }

    private void ParolaSecimi()
    {
        textEdit1.Text = "";
        textEdit1.Enabled = sifremiUnuttum.Checked;
        labelControl2.Text = sifremiUnuttum.Checked ? "Yeni şifre en az 8 karakter olmalı." : "";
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
            userNameTextEdit.Text = profil.KullaniciAdi;
            mruEdit1.Text = profil.Eposta;
            headerTextLabel.Text = profil.Rol == Rol.Yonetici ? "Yönetici profili" : "Kullanıcı profili";
            labelControl1.Text = "Değişiklikleri mevcut şifrenizle onaylayın.";
            sbLogin.Text = "Kaydet";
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
            string ad = userNameTextEdit.Text.Trim();
            string eposta = mruEdit1.Text.Trim();
            string? yeni = sifremiUnuttum.Checked ? textEdit1.Text : null;
            if (yeni == null && ad.Equals(profil.KullaniciAdi, StringComparison.OrdinalIgnoreCase)
                && eposta.Equals(profil.Eposta, StringComparison.OrdinalIgnoreCase))
                throw new HesapHatasi("Önce bir hesap bilgisini değiştirin.");
            await servis.GuncelleAsync(oturum, ad, eposta, passwordTextEdit.Text, yeni, iptal.Token);
            if (!IsDisposed) OturumuKapat?.Invoke("Profil güncellendi. Yeni bilgilerinizle giriş yapın.");
        });
    }

    private async Task CalistirAsync(Func<Task> islem)
    {
        mesgul = true;
        dataLayoutControl1.Enabled = false;
        labelControl2.Text = "Lütfen bekleyin…";
        try
        {
            await islem();
            if (!IsDisposed) labelControl2.Text = "";
        }
        catch (OturumGecersiz hata)
        {
            if (!IsDisposed) OturumuKapat?.Invoke(hata.Message);
        }
        catch (HesapHatasi hata)
        {
            if (!IsDisposed)
            {
                labelControl2.Text = "";
                labelControl1.Text = hata.Message;
                if (profil == null) sbLogin.Text = "Tekrar dene";
                passwordTextEdit.Text = "";
            }
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested) { }
        finally
        {
            mesgul = false;
            if (!IsDisposed)
            {
                dataLayoutControl1.Enabled = true;
                userNameTextEdit.Enabled = mruEdit1.Enabled = passwordTextEdit.Enabled =
                    sifremiUnuttum.Enabled = profil != null;
                textEdit1.Enabled = profil != null && sifremiUnuttum.Checked;
            }
        }
    }
}
