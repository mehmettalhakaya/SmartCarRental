namespace Kiralama.Core;

public static partial class KiralamaOzeti
{
    public static async Task<string> YoneticiAsync(Oturum oturum, IYonetimServisi servis,
        string konu, CancellationToken iptal, FiyatTercihi tercih = FiyatTercihi.Yok)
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
                if (filo.Length == 0) return "Filoda araç yok.";
                if (tercih != FiyatTercihi.Yok)
                    return $"Filo toplamı {filo.Length} araç\r\n" + FiyatKarsilastir(filo, tercih);
                return $"Filo toplamı {filo.Length} araç  ·  Günlük ücret {FiyatAraligi(filo)}. " +
                    "Tarihe göre müsaitlik kullanıcı panelinde sorgulanır.";
            default: return "";
        }
    }
}
