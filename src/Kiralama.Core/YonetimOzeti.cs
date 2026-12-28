namespace Kiralama.Core;

public static partial class KiralamaOzeti
{
    public static async Task<string> YoneticiAsync(Oturum oturum, IYonetimServisi servis,
        string konu, CancellationToken iptal)
    {
        if (oturum.Rol != Rol.Yonetici) throw new HesapHatasi("Yönetici oturumu gerekiyor.");
        switch (konu)
        {
            case "kayit":
            case "iptal":
                var liste = await servis.RezervasyonlarAsync(oturum, iptal);
                return $"Toplam {liste.Length} rezervasyon. " +
                    string.Join("   ·   ", liste.GroupBy(x => x.Durum).Select(g => $"{g.Key} {g.Count()}"));
            case "hasar":
                var kazalar = await servis.KazalarAsync(oturum, iptal);
                return $"{kazalar.Length} hasar kaydı  ·  {kazalar.Sum(x => x.FotografSayisi)} fotoğraf";
            case "hizmet":
                return Hizmetler(await servis.HizmetlerAsync(oturum, iptal));
            case "ucret":
            case "musaitlik":
                var filo = await servis.AraclarAsync(oturum, iptal);
                return filo.Length == 0 ? "Filoda araç yok." :
                    $"Filo toplamı {filo.Length} araç  ·  Günlük ücret {filo.Min(x => x.GunlukBedel):N2} – {filo.Max(x => x.GunlukBedel):N2} TL. " +
                    "Tarihe göre müsaitlik kullanıcı panelinde sorgulanır.";
            default: return "";
        }
    }
}
