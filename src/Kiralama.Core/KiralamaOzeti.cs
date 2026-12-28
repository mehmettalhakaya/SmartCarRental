namespace Kiralama.Core;

public static partial class KiralamaOzeti
{
    public static async Task<string> KullaniciAsync(Oturum oturum, IKiralamaServisi servis,
        KiralamaAraligi? aralik, KiralamaTalebi? secim, string konu, CancellationToken iptal)
    {
        if (oturum.Rol != Rol.Kullanici) throw new HesapHatasi("Kullanıcı oturumu gerekiyor.");
        if (konu is "kayit" or "iptal" or "hasar")
        {
            var liste = await servis.GecmisAsync(oturum, iptal);
            if (konu == "iptal") return $"İptal edebileceğiniz {liste.Count(x => x.IptalEdilebilir)} kayıt var.";
            if (konu == "hasar") return $"Hasar bildirebileceğiniz {liste.Count(x => x.Bildirilebilir)} kayıt var.";
            return $"Toplam {liste.Length} rezervasyon" + string.Concat(liste.OrderByDescending(x => x.Id).Take(3)
                .Select(x => $"\r\n{x.Arac}  ·  {x.Alis:dd.MM.yyyy} – {x.Iade:dd.MM.yyyy}  ·  {x.Toplam:N2} TL  ·  {x.Durum}"));
        }
        if (konu is not ("musaitlik" or "ucret" or "hizmet")) return "";
        if (aralik == null || aralik.Alis < Turkiye.Bugun)
            return "Güncel fiyat ve müsaitlik için ana sayfada tarih seçip Araç bul düğmesine basın.";
        var sonuc = await servis.AraAsync(oturum, aralik, iptal);
        if (konu == "hizmet") return Hizmetler(sonuc.Hizmetler);
        var enUcuz = sonuc.Araclar.MinBy(x => x.GunlukBedel);
        string tarih = $"{aralik.Alis:dd.MM.yyyy} – {aralik.Iade:dd.MM.yyyy}  ·  {aralik.GunSayisi} gün";
        if (enUcuz == null) return $"{tarih}  ·  Müsait araç yok.";
        string ozet = $"{tarih}  ·  {sonuc.Araclar.Length} araç müsait.\r\n" +
            $"En düşük kira bedeli {enUcuz.Marka} {enUcuz.Model} için {enUcuz.GunlukBedel * aralik.GunSayisi:N2} TL (ek hizmet hariç).";
        if (konu != "ucret" || secim == null) return ozet;
        var arac = sonuc.Araclar.SingleOrDefault(x => x.Id == secim.AracId);
        var ekler = sonuc.Hizmetler.Where(x => secim.Hizmetler.Contains(x.Id)).ToArray();
        if (arac == null || ekler.Length != secim.Hizmetler.Length)
            return ozet + "\r\nSeçiminiz değişmiş. Lütfen yeniden arayın.";
        var yeni = KiralamaTalebi.Hazirla(arac, aralik, ekler);
        return ozet + $"\r\nSeçiminiz {arac.Marka} {arac.Model}  ·  {ekler.Length} ek hizmet dahil {yeni.Toplam:N2} TL.";
    }

    private static string Hizmetler(HizmetSatiri[] liste) => liste.Length == 0 ? "Ek hizmet yok."
        : string.Join("   ·   ", liste.Select(x => $"{x.Ad} {x.Bedel:N2} TL"));
}
