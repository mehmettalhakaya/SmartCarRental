using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class GirisFormu : XtraForm
{
    private readonly CancellationTokenSource kapanis = new();
    private bool kayit;
    private bool sifirla;
    private readonly GirisViewModel model;

    public GirisFormu()
    {
        InitializeComponent();
        model = mvvmContext.IsDesignMode ? new GirisViewModel() : mvvmContext.GetViewModel<GirisViewModel>();
        if (mvvmContext.IsDesignMode) return;
        AcceptButton = sbLogin;
        passwordTextEdit.ButtonClick += (_, _) =>
        {
            bool gizli = !passwordTextEdit.Properties.UseSystemPasswordChar;
            passwordTextEdit.Properties.UseSystemPasswordChar = gizli;
            passwordTextEdit.Properties.Buttons[0].ToolTip = gizli ? "Şifreyi göster" : "Şifreyi gizle";
        };
        akisim.SizeChanged += (_, _) => Ortala();
        dataLayoutControl1.Resize += (_, _) => Ortala();
        FormClosed += (_, _) => kapanis.Cancel();
        sbLogin.Click += Gonder;
        kayitGecis.Click += (_, _) =>
        {
            kayit = !kayit && !sifirla;
            sifirla = false;
            userNameTextEdit.Text = "";
            epostaAlani.Text = "";
            DurumuUygula();
            userNameTextEdit.Focus();
        };
        sifremiUnuttum.Click += (_, _) =>
        {
            sifirla = true;
            DurumuUygula();
            userNameTextEdit.Focus();
        };
        DurumuUygula();
    }

    private void Ortala()
    {
        akisim.Left = (dataLayoutControl1.ClientSize.Width - akisim.Width) / 2;
        akisim.Top = (dataLayoutControl1.ClientSize.Height - akisim.Height) / 2;
    }

    private void DurumuUygula()
    {
        passwordTextEdit.Text = sifreTekrari.Text = "";
        passwordTextEdit.Properties.UseSystemPasswordChar = true;
        passwordTextEdit.Properties.Buttons[0].ToolTip = "Şifreyi göster";
        durum.Text = "";
        epostaSatiri.Visible = tekrarSatiri.Visible = kayit;
        sifreSatiri.Visible = !sifirla;
        sifirlamaSatiri.Visible = !model.Yerel && !kayit && !sifirla;
        baslik.Text = kayit ? "Kayıt ol" : sifirla ? "Şifremi unuttum" : "Giriş yap";
        ustCubuk.Goster(baslik.Text);
        lciUserNameTextEdit.Text = kayit ? "Kullanıcı adı" : "Kullanıcı adı veya e-posta";
        sbLogin.Text = kayit ? "Kayıt ol" : sifirla ? "Bağlantı al" : "Giriş yap";
        kayitGecis.Text = kayit || sifirla ? "Girişe dön" : "Kayıt ol";
        if (model.Yerel)
            yonlendirme.Text = kayit ? "Yerel hesap oluşturun. Şifreniz en az 8 karakter olmalı."
                : "Yerel demo • Yalnızca yerel hesabınızla giriş yapın.";
        else
            yonlendirme.Text = kayit ? $"{model.SunucuAdi} hesabı oluşturun. Şifreniz en az 8 karakter olmalı."
                : sifirla ? "Şifre yenileme bağlantısını kayıtlı e-postanıza gönderin."
                : $"{model.SunucuAdi} hesabınızla giriş yapın";
    }

    private async void Gonder(object? sender, EventArgs e)
    {
        if (!dataLayoutControl1.Enabled) return;
        dataLayoutControl1.Enabled = false;
        durum.Text = "Lütfen bekleyin…";
        try
        {
            string kimlik = userNameTextEdit.Text;
            if (!kayit && sifirla)
            {
                await model.Hesaplar.SifirlaAsync(kimlik, kapanis.Token);
                if (IsDisposed) return;
                sifirla = false;
                DurumuUygula();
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
