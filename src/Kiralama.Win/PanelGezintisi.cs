using DevExpress.XtraEditors;

namespace Kiralama.Win;

internal static class PanelGezintisi
{
    internal static Action<SimpleButton> Bagla(PanelControl menu, SimpleButton daralt, SimpleButton ilk, PencereBasligi baslik)
    {
        var ogeler = menu.Controls.OfType<SimpleButton>().ToArray();
        var genislik = menu.Width;
        var adlar = ogeler.ToDictionary(x => x, x => x.Text);

        void Sec(SimpleButton secim)
        {
            foreach (var oge in ogeler)
            {
                bool etkin = secim == oge;
                oge.Appearance.BackColor = etkin ? oge.AppearancePressed.BackColor : menu.Appearance.BackColor;
                oge.AppearanceHovered.BackColor = etkin ? oge.AppearancePressed.BackColor : daralt.AppearanceHovered.BackColor;
            }
            baslik.Goster(adlar[secim]);
        }

        foreach (var oge in ogeler)
        {
            oge.AccessibleName = adlar[oge];
            if (oge != daralt) oge.Click += (_, _) => Sec(oge);
        }

        daralt.Click += (_, _) =>
        {
            bool kucuk = menu.Width == genislik;
            menu.Width = kucuk ? daralt.Padding.Left * 2 + daralt.ImageOptions.Image.Width : genislik;
            foreach (var oge in ogeler)
            {
                oge.Text = kucuk ? "" : adlar[oge];
                oge.ToolTip = kucuk ? adlar[oge] : "";
            }
        };
        Sec(ilk);
        return Sec;
    }
}
