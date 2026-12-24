namespace Kiralama.Core;

public enum Rol { Kullanici, Yonetici }

public sealed class Oturum(int id, string kullaniciAdi, string eposta, Rol rol, string erisimBelirteci)
{
    public int Id { get; } = id;
    public string KullaniciAdi { get; } = kullaniciAdi;
    public string Eposta { get; } = eposta;
    public Rol Rol { get; } = rol;
    public string ErisimBelirteci { get; } = erisimBelirteci;
}
