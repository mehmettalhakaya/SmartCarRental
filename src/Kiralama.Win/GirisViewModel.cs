using Kiralama.Core;
using Kiralama.Data;

namespace Kiralama.Win;

public class GirisViewModel
{
    private readonly SiteHesapServisi site = new();
    public IHesapServisi Hesaplar => site;
    public IProfilServisi Profiller => site;
    public IYonetimServisi Yonetim => site;
    public IKiralamaServisi Kiralama => site;
}
