using Kiralama.Core;
using Kiralama.Data;

namespace Kiralama.Win;

public class GirisViewModel
{
    private readonly SiteHesapServisi site = new();
    public bool Yerel => site.Yerel;
    public string SunucuAdi => site.SunucuAdi;
    public IHesapServisi Hesaplar => site;
    public IProfilServisi Profiller => site;
    public IYonetimServisi Yonetim => site;
    public IKiralamaServisi Kiralama => site;
}
