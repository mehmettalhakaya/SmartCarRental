namespace Kiralama.Core;

public sealed record Profil(int Id, string KullaniciAdi, string Eposta, Rol Rol);

public interface IProfilServisi
{
    Task<Profil> OkuAsync(Oturum oturum, CancellationToken iptal = default);
    Task GuncelleAsync(Oturum oturum, string ad, string eposta, string mevcutSifre,
        string? yeniSifre = null, CancellationToken iptal = default);
}

public sealed class OturumGecersiz() : Exception("Oturumunuz sona erdi. Yeniden giriş yapın.");
