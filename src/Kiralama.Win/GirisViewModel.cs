using Kiralama.Core;
using Kiralama.Data;

namespace Kiralama.Win;

public class GirisViewModel
{
    public IHesapServisi Hesaplar { get; } = new SiteHesapServisi();
}
