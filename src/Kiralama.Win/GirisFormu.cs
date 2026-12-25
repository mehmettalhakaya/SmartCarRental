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
        simpleButton1.Click += (_, _) =>
        {
            kayit = !kayit;
            sifremiUnuttum.Checked = false;
            userNameTextEdit.Text = "";
            mruEdit1.Text = "";
            DurumuUygula();
            userNameTextEdit.Focus();
        };
        sifremiUnuttum.CheckedChanged += (_, _) => DurumuUygula();
        DurumuUygula();
    }

    private void DurumuUygula()
    {
        bool sifirla = !kayit && sifremiUnuttum.Checked;
        passwordTextEdit.Text = textEdit1.Text = "";
        passwordTextEdit.Enabled = !sifirla;
        labelControl2.Text = "";
        layoutControlItem3.Visibility = layoutControlItem4.Visibility =
            kayit ? LayoutVisibility.Always : LayoutVisibility.Never;
        lciRememberMeCheckEdit.Visibility = kayit ? LayoutVisibility.Never : LayoutVisibility.Always;
        lciUserNameTextEdit.Text = kayit ? "Kullanıcı adı" : "Kullanıcı adı veya e-posta";
        sbLogin.Text = kayit ? "Kayıt ol" : sifirla ? "Bağlantı al" : "Giriş yap";
        simpleButton1.Text = kayit ? "Geri dön" : "Kayıt ol";
        labelControl1.Text = kayit ? "mtkaya.me hesabı oluşturun. Şifreniz en az 8 karakter olmalı."
            : sifirla ? "Şifre yenileme bağlantısını kayıtlı e-postanıza gönderin."
            : "mtkaya.me hesabınızla giriş yapın";
    }

    private async void Gonder(object? sender, EventArgs e)
    {
        if (!dataLayoutControl1.Enabled) return;
        dataLayoutControl1.Enabled = false;
        labelControl2.Text = "Lütfen bekleyin…";
        try
        {
            string kimlik = userNameTextEdit.Text;
            if (!kayit && sifremiUnuttum.Checked)
            {
                await model.Hesaplar.SifirlaAsync(kimlik, kapanis.Token);
                if (IsDisposed) return;
                sifremiUnuttum.Checked = false;
                labelControl1.Text = "Hesap kayıtlıysa bağlantı gönderildi. E-postanızı kontrol edin.";
                return;
            }

            if (kayit && textEdit1.Text != passwordTextEdit.Text)
                throw new HesapHatasi("İki şifre eşleşmiyor.");
            var oturum = kayit
                ? await model.Hesaplar.KaydolAsync(kimlik, mruEdit1.Text, passwordTextEdit.Text, kapanis.Token)
                : await model.Hesaplar.GirisAsync(kimlik, passwordTextEdit.Text, kapanis.Token);
            if (IsDisposed) return;
            kayit = false;
            userNameTextEdit.Text = mruEdit1.Text = "";
            DurumuUygula();
            PanelAc(oturum);
        }
        catch (HesapHatasi hata)
        {
            if (!IsDisposed) labelControl1.Text = hata.Message;
        }
        catch (OperationCanceledException) when (kapanis.IsCancellationRequested) { }
        finally
        {
            if (!IsDisposed)
            {
                labelControl2.Text = "";
                dataLayoutControl1.Enabled = true;
            }
        }
    }

    private void PanelAc(Oturum oturum)
    {
        void Sonuc(string mesaj)
        {
            if (mesaj.Length > 0) labelControl1.Text = mesaj;
        }

        using Form panel = oturum.Rol switch
        {
            Rol.Yonetici => new YoneticiFormu(oturum, model.Profiller, Sonuc),
            Rol.Kullanici => new KullaniciFormu(oturum, model.Profiller, Sonuc),
            _ => throw new HesapHatasi("Yetki doğrulanamadı.")
        };
        Hide();
        try { panel.ShowDialog(); }
        finally { if (!IsDisposed) Show(); }
    }
}
