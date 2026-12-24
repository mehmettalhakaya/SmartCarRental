using Kiralama.Core;

namespace Kiralama.Data;

public sealed partial class SiteHesapServisi
{
    public async Task<Oturum> GirisAsync(string kimlik, string sifre, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(kimlik) || string.IsNullOrEmpty(sifre))
            throw new HesapHatasi("Kullanıcı adı ve şifre girin.");
        return OturumAc(await GonderAsync("login", new { login = kimlik.Trim(), password = sifre }, iptal));
    }

    private static Oturum OturumAc(Yanit yanit)
    {
        if (yanit.User is not { Id: > 0 } u || string.IsNullOrWhiteSpace(yanit.Token)
            || string.IsNullOrWhiteSpace(u.Username) || string.IsNullOrWhiteSpace(u.Email))
            throw new HesapHatasi("Eksik hesap bilgisi alındı.");
        var rol = u.Role switch
        {
            "admin" => Rol.Yonetici,
            "user" => Rol.Kullanici,
            _ => throw new HesapHatasi("Hesap rolü tanınmadı.")
        };
        return new Oturum(u.Id, u.Username, u.Email, rol, yanit.Token);
    }
}
