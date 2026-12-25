using Kiralama.Core;

namespace Kiralama.Data;

public sealed partial class SiteHesapServisi : IProfilServisi
{
    public async Task<Profil> OkuAsync(Oturum oturum, CancellationToken iptal = default)
    {
        var yanit = await IstekAsync(HttpMethod.Get, "me", null, oturum, iptal);
        var kullanici = yanit.User;
        string rol = oturum.Rol == Rol.Yonetici ? "admin" : "user";
        if (kullanici == null || kullanici.Id != oturum.Id || kullanici.Role != rol ||
            string.IsNullOrWhiteSpace(kullanici.Username) || string.IsNullOrWhiteSpace(kullanici.Email))
            throw new OturumGecersiz();
        return new Profil(kullanici.Id, kullanici.Username, kullanici.Email, oturum.Rol);
    }

    public async Task GuncelleAsync(Oturum oturum, string ad, string eposta, string mevcutSifre,
        string? yeniSifre = null, CancellationToken iptal = default)
    {
        HesapKurallari.KimligiDogrula(ad.Trim(), eposta.Trim());
        if (string.IsNullOrEmpty(mevcutSifre)) throw new HesapHatasi("Mevcut şifrenizi girin.");
        var veri = new Dictionary<string, string>
        {
            ["username"] = ad.Trim(), ["email"] = eposta.Trim(), ["currentPassword"] = mevcutSifre
        };
        if (yeniSifre != null)
        {
            HesapKurallari.YeniSifreyiDogrula(yeniSifre);
            if (mevcutSifre == yeniSifre) throw new HesapHatasi("Yeni şifreniz eskisinden farklı olmalı.");
            veri.Add("newPassword", yeniSifre);
        }
        var yanit = await IstekAsync(HttpMethod.Patch, "me", veri, oturum, iptal);
        if (!yanit.Updated) throw new HesapHatasi("Güncelleme doğrulanamadı. Hesabınızı yeniden kontrol edin.");
    }
}
