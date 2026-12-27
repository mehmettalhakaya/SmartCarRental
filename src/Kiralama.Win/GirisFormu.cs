using DevExpress.XtraEditors;
using DevExpress.XtraLayout.Utils;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class GirisFormu : XtraForm
{
    private readonly CancellationTokenSource kapanis = new();
    private bool kayit;
    private readonly GirisViewModel model;

    public GirisFormu()
    {
        InitializeComponent();
        model = mvvmContext.IsDesignMode ? new GirisViewModel() : mvvmContext.GetViewModel<GirisViewModel>();
        if (mvvmContext.IsDesignMode) return;
        AcceptButton = sbLogin;
        closeButton.Click += (_, _) => Close();
        FormClosed += (_, _) => kapanis.Cancel();
        sbLogin.Click += Gonder;
        kayitGecis.Click += (_, _) =>
        {
            kayit = !kayit;
            sifremiUnuttum.Checked = false;
            userNameTextEdit.Text = "";
            epostaAlani.Text = "";
            DurumuUygula();
            userNameTextEdit.Focus();
        };
        sifremiUnuttum.CheckedChanged += (_, _) => DurumuUygula();
        DurumuUygula();
    }

    private void DurumuUygula()
    {
        bool sifirla = !kayit && sifremiUnuttum.Checked;
        passwordTextEdit.Text = sifreTekrari.Text = "";
        passwordTextEdit.Enabled = !sifirla;
        durum.Text = "";
        epostaSatiri.Visibility = tekrarSatiri.Visibility =
            kayit ? LayoutVisibility.Always : LayoutVisibility.Never;
        sifirlamaSatiri.Visibility = kayit ? LayoutVisibility.Never : LayoutVisibility.Always;
        lciUserNameTextEdit.Text = kayit ? "Kullanıcı adı" : "Kullanıcı adı veya e-posta";
        sbLogin.Text = kayit ? "Kayıt ol" : sifirla ? "Bağlantı al" : "Giriş yap";
        kayitGecis.Text = kayit ? "Geri dön" : "Kayıt ol";
        yonlendirme.Text = kayit ? "mtkaya.me hesabı oluşturun. Şifreniz en az 8 karakter olmalı."
            : sifirla ? "Şifre yenileme bağlantısını kayıtlı e-postanıza gönderin."
            : "mtkaya.me hesabınızla giriş yapın";
    }

    private async void Gonder(object? sender, EventArgs e)
    {
        if (!dataLayoutControl1.Enabled) return;
        dataLayoutControl1.Enabled = false;
        durum.Text = "Lütfen bekleyin…";
        try
        {
            string kimlik = userNameTextEdit.Text;
            if (!kayit && sifremiUnuttum.Checked)
            {
                await model.Hesaplar.SifirlaAsync(kimlik, kapanis.Token);
                if (IsDisposed) return;
                sifremiUnuttum.Checked = false;
                yonlendirme.Text = "Hesap kayıtlıysa bağlantı gönderildi. E-postanızı kontrol edin.";
                return;
            }

            if (kayit && sifreTekrari.Text != passwordTextEdit.Text)
                throw new HesapHatasi("İki şifre eşleşmiyor.");
            var oturum = kayit
                ? await model.Hesaplar.KaydolAsync(kimlik, epostaAlani.Text, passwordTextEdit.Text, kapanis.Token)
                : await model.Hesaplar.GirisAsync(kimlik, passwordTextEdit.Text, kapanis.Token);
            if (IsDisposed) return;
            kayit = false;
            userNameTextEdit.Text = epostaAlani.Text = "";
            DurumuUygula();
            PanelAc(oturum);
        }
        catch (HesapHatasi hata)
        {
            if (!IsDisposed) yonlendirme.Text = hata.Message;
        }
        catch (OperationCanceledException) when (kapanis.IsCancellationRequested) { }
        finally
        {
            if (!IsDisposed)
            {
                durum.Text = "";
                dataLayoutControl1.Enabled = true;
            }
        }
    }

    private void PanelAc(Oturum oturum)
    {
        void Sonuc(string mesaj)
        {
            if (mesaj.Length > 0) yonlendirme.Text = mesaj;
        }

        using Form panel = oturum.Rol switch
        {
            Rol.Yonetici => new YoneticiFormu(oturum, model.Profiller, model.Yonetim, Sonuc),
            Rol.Kullanici => new KullaniciFormu(oturum, model.Profiller, model.Kiralama, Sonuc),
            _ => throw new HesapHatasi("Yetki doğrulanamadı.")
        };
        Hide();
        try { panel.ShowDialog(); }
        finally { if (!IsDisposed) Show(); }
    }
}
