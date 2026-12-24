using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public partial class GirisFormu : XtraForm
{
    private readonly CancellationTokenSource kapanis = new();

    public GirisFormu()
    {
        InitializeComponent();
        if (mvvmContext.IsDesignMode) return;
        AcceptButton = sbLogin;
        closeButton.Click += (_, _) => Close();
        FormClosed += (_, _) => kapanis.Cancel();
        sbLogin.Click += Gonder;
        sifremiUnuttum.CheckedChanged += (_, _) =>
        {
            passwordTextEdit.Text = "";
            passwordTextEdit.Enabled = !sifremiUnuttum.Checked;
            sbLogin.Text = sifremiUnuttum.Checked ? "Bağlantı al" : "Giriş yap";
            labelControl2.Text = "";
        };
    }

    private async void Gonder(object? sender, EventArgs e)
    {
        if (!dataLayoutControl1.Enabled) return;
        dataLayoutControl1.Enabled = false;
        labelControl2.Text = "Lütfen bekleyin…";
        try
        {
            var hesaplar = mvvmContext.GetViewModel<GirisViewModel>().Hesaplar;
            string kimlik = userNameTextEdit.Text;
            if (sifremiUnuttum.Checked)
            {
                await hesaplar.SifirlaAsync(kimlik, kapanis.Token);
                if (!IsDisposed) labelControl2.Text = "Kayıtlıysa e-postanızı kontrol edin.";
                return;
            }

            var oturum = await hesaplar.GirisAsync(kimlik, passwordTextEdit.Text, kapanis.Token);
            if (IsDisposed) return;
            passwordTextEdit.Text = "";
            labelControl2.Text = "";
            PanelAc(oturum);
        }
        catch (HesapHatasi hata)
        {
            if (!IsDisposed) labelControl2.Text = hata.Message;
        }
        catch (OperationCanceledException) when (kapanis.IsCancellationRequested) { }
        finally
        {
            if (!IsDisposed) dataLayoutControl1.Enabled = true;
        }
    }

    private void PanelAc(Oturum oturum)
    {
        using Form panel = oturum.Rol switch
        {
            Rol.Yonetici => new YoneticiFormu(),
            Rol.Kullanici => new KullaniciFormu(),
            _ => throw new HesapHatasi("Yetki doğrulanamadı.")
        };
        panel.Tag = oturum;
        Hide();
        try { panel.ShowDialog(); }
        finally { if (!IsDisposed) Show(); }
    }
}
