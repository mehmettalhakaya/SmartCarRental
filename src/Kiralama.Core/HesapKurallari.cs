using System.Text;
using System.Text.RegularExpressions;

namespace Kiralama.Core;

public static class HesapKurallari
{
    public static void KimligiDogrula(string ad, string eposta)
    {
        if (!Regex.IsMatch(ad, @"\A[a-zA-Z0-9_]{3,50}\z"))
            throw new HesapHatasi("Kullanıcı adı 3–50 karakter olmalı. İngilizce harf, rakam ve alt çizgi kullanın.");
        if (eposta.Length > 255 || !Regex.IsMatch(eposta, @"\A[^\s@]+@[^\s@]+\.[^\s@]+\z", RegexOptions.NonBacktracking))
            throw new HesapHatasi("Geçerli bir e-posta girin.");
    }

    public static void YeniSifreyiDogrula(string sifre)
    {
        if (sifre.Length < 8 || string.IsNullOrWhiteSpace(sifre))
            throw new HesapHatasi("Şifre en az 8 karakter olmalı ve yalnızca boşluk içermemeli.");
        if (Encoding.UTF8.GetByteCount(sifre) > 72)
            throw new HesapHatasi("Şifre çok uzun. En fazla 72 UTF-8 baytı kullanın.");
    }

    public static void KaydiDogrula(string ad, string eposta, string sifre)
    {
        KimligiDogrula(ad, eposta);
        YeniSifreyiDogrula(sifre);
    }
}
