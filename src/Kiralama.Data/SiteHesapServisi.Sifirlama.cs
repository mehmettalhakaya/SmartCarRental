using Kiralama.Core;

namespace Kiralama.Data;

public sealed partial class SiteHesapServisi : IHesapServisi
{
    public async Task SifirlaAsync(string kimlik, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(kimlik))
            throw new HesapHatasi("Kullanıcı adı veya e-posta girin.");
        var yanit = await GonderAsync("forgot-password", new { login = kimlik.Trim() }, iptal);
        if (string.IsNullOrWhiteSpace(yanit.Message))
            throw new HesapHatasi("İstek doğrulanamadı.");
    }
}
