using DevExpress.XtraEditors;
using Kiralama.Core;

namespace Kiralama.Win;

public class IslemPaneli : XtraUserControl
{
    private readonly CancellationTokenSource kapanis = new();
    protected CancellationToken Iptal { get; }
    protected bool Mesgul { get; private set; }
    internal event Action<string>? OturumuKapat;

    public IslemPaneli()
    {
        Iptal = kapanis.Token;
        Disposed += (_, _) =>
        {
            if (Iptal.IsCancellationRequested) return;
            kapanis.Cancel();
            kapanis.Dispose();
        };
    }

    protected void OturumuSonlandir(string mesaj)
    {
        if (!IsDisposed && !Disposing) OturumuKapat?.Invoke(mesaj);
    }

    protected virtual void MesgulDegisti(bool mesgul) => Enabled = !mesgul;
    protected virtual void HataGoster(string mesaj) => XtraMessageBox.Show(this, mesaj);

    protected async Task CalistirAsync(Func<Task> islem)
    {
        if (Mesgul || IsDisposed || Disposing) return;
        Mesgul = true;
        string? hataMesaji = null;
        try
        {
            MesgulDegisti(true);
            await islem();
        }
        catch (OturumGecersiz hata) { OturumuSonlandir(hata.Message); }
        catch (HesapHatasi hata) { hataMesaji = hata.Message; }
        catch (OperationCanceledException) when (Iptal.IsCancellationRequested) { }
        finally
        {
            Mesgul = false;
            if (!IsDisposed && !Disposing)
            {
                MesgulDegisti(false);
                // Ekran yenilenirken durum metni değişebildiği için hatayı en son göster.
                if (hataMesaji != null) HataGoster(hataMesaji);
            }
        }
    }
}
