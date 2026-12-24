namespace Kiralama.Core;

public interface IHesapServisi
{
    Task<Oturum> GirisAsync(string kimlik, string sifre, CancellationToken iptal = default);
    Task<Oturum> KaydolAsync(string ad, string eposta, string sifre, CancellationToken iptal = default);
    Task SifirlaAsync(string kimlik, CancellationToken iptal = default);
}

public sealed class HesapHatasi(string mesaj) : Exception(mesaj);
