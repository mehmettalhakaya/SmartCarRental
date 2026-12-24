using Kiralama.Core;

namespace Kiralama.Data;

public sealed partial class SiteHesapServisi
{
    public async Task<Oturum> KaydolAsync(string ad, string eposta, string sifre, CancellationToken iptal = default)
    {
        HesapKurallari.KaydiDogrula(ad.Trim(), eposta.Trim(), sifre);
        var veri = new { username = ad.Trim(), email = eposta.Trim(), password = sifre };
        return OturumAc(await GonderAsync("register", veri, iptal));
    }
}
