using System.Text.RegularExpressions;

namespace Kiralama.Core;

public static class HesapKurallari
{
    public static void KaydiDogrula(string ad, string eposta, string sifre)
    {
        if (!Regex.IsMatch(ad, @"\A[a-zA-Z0-9_]{3,50}\z"))
            throw new HesapHatasi("Kullanıcı adı 3–50 karakter olmalı. İngilizce harf, rakam ve alt çizgi kullanın.");
        if (eposta.Length > 255 || !Regex.IsMatch(eposta, @"\A[^\s@]+@[^\s@]+\.[^\s@]+\z", RegexOptions.NonBacktracking))
            throw new HesapHatasi("Geçerli bir e-posta girin.");
        if (sifre.Length < 8)
            throw new HesapHatasi("Şifre en az 8 karakter olmalı.");
    }
}
