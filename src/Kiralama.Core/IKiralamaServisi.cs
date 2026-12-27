namespace Kiralama.Core;

public interface IKiralamaServisi
{
    Task<Musaitlik> AraAsync(Oturum oturum, KiralamaAraligi aralik, CancellationToken iptal);
    Task<Kiralamam[]> GecmisAsync(Oturum oturum, CancellationToken iptal);
    Task<long> KiralaAsync(Oturum oturum, KiralamaTalebi talep, CancellationToken iptal);
    Task IptalAsync(Oturum oturum, long id, CancellationToken iptal);
    Task<long> HasarAsync(Oturum oturum, long id, DateTime olay, string aciklama, byte[] fotograf, CancellationToken iptal);
}
