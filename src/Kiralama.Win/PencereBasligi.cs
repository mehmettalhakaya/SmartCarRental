using DevExpress.XtraEditors;

namespace Kiralama.Win;

public partial class PencereBasligi : XtraUserControl
{
    private Point? tutus;

    public PencereBasligi()
    {
        InitializeComponent();
        kucult.Click += (_, _) =>
        {
            if (FindForm() is { } form) form.WindowState = FormWindowState.Minimized;
        };
        buyut.Click += (_, _) => BoyutDegistir();
        kapat.Click += (_, _) => FindForm()?.Close();
        foreach (Control alan in new Control[] { this, harfler, simge, marka, sayfa })
        {
            alan.DoubleClick += (_, _) => BoyutDegistir();
            alan.MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left && FindForm() is { } form)
                    tutus = form.PointToClient(MousePosition);
            };
            alan.MouseMove += (_, e) =>
            {
                if (e.Button == MouseButtons.Left && tutus is Point fark &&
                    FindForm() is { WindowState: FormWindowState.Normal } form)
                    form.Location = MousePosition - new Size(fark);
            };
            alan.MouseUp += (_, _) => tutus = null;
        }
    }

    internal void Goster(string ad) => sayfa.Text = ad;

    private void BoyutDegistir()
    {
        if (FindForm() is not { } form) return;
        if (form.WindowState == FormWindowState.Maximized)
        {
            form.WindowState = FormWindowState.Normal;
            form.MaximumSize = Size.Empty;
        }
        else
        {
            form.MaximumSize = Screen.FromControl(form).WorkingArea.Size;
            form.WindowState = FormWindowState.Maximized;
        }
    }
}
