using Kiralama.Core;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Kiralama.Data;

public sealed partial class SiteHesapServisi
{
    private sealed record Sorun(string? Code);

    private async Task<T> KiralamaAsync<T>(Oturum oturum, string yol, CancellationToken iptal,
        HttpContent? veri = null)
    {
        using var istek = new HttpRequestMessage(veri == null ? HttpMethod.Get : HttpMethod.Post,
            "https://mtkaya.me/api/rental/me/" + yol) { Content = veri };
        if (oturum.Rol != Rol.Kullanici) throw new OturumGecersiz();
        istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", oturum.ErisimBelirteci);
        try
        {
            using var cevap = await istemci.SendAsync(istek, iptal);
            if (cevap.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                throw new OturumGecersiz();
            if (cevap.StatusCode == HttpStatusCode.RequestEntityTooLarge)
                throw new HesapHatasi("Fotoğraf çok büyük. Daha küçük bir fotoğraf seçin.");
            if (!cevap.IsSuccessStatusCode)
            {
                var hata = await cevap.Content.ReadFromJsonAsync<Sorun>(iptal);
                throw new HesapHatasi(hata?.Code switch
                {
                    "dates" => "Alış bugünden önce olamaz. İade alıştan sonra olmalı.",
                    "busy" => "Araç bu tarihlerde doldu. Yeniden arayın.",
                    "missing" or "cancelled" => "Kayıt bulunamadı veya iptal edildi. Listeyi yenileyin.",
                    "price" => "Fiyat değişti. Yeniden arayıp toplamı kontrol edin.",
                    "time" => "Olay zamanı kiralama aralığında olmalı ve gelecekte olmamalı.",
                    "photo" => "En fazla 5 MB boyutunda geçerli bir JPEG veya PNG seçin.",
                    "cancel" => "Alış günü geçmiş veya hasarlı rezervasyon iptal edilemez.",
                    _ => "İşlem tamamlanamadı. Listeyi yenileyin."
                });
            }
            return await cevap.Content.ReadFromJsonAsync<T>(iptal)
                ?? throw new HesapHatasi("Site boş yanıt verdi.");
        }
        catch (JsonException) { throw new HesapHatasi("Yanıt okunamadı. Listeyi yenileyin."); }
        catch (HttpRequestException) { throw new HesapHatasi("Bağlantı kesildi. Listeyi yenileyin."); }
        catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new HesapHatasi("Zaman aşımı. İşlemi tekrarlamadan önce listeyi yenileyin.");
        }
    }

    public Task<Musaitlik> AraAsync(Oturum oturum, KiralamaAraligi aralik, CancellationToken iptal) =>
        KiralamaAsync<Musaitlik>(oturum,
            $"available?alis={aralik.Alis:yyyy-MM-dd}&iade={aralik.Iade:yyyy-MM-dd}", iptal);

    public Task<Kiralamam[]> GecmisAsync(Oturum oturum, CancellationToken iptal) =>
        KiralamaAsync<Kiralamam[]>(oturum, "bookings", iptal);

    public async Task<long> KiralaAsync(Oturum oturum, KiralamaTalebi talep, CancellationToken iptal)
    {
        var cevap = await KiralamaAsync<IslemSonucu>(oturum, "bookings", iptal, JsonContent.Create(talep));
        if (cevap.Id <= 0) throw new HesapHatasi("Kayıt doğrulanamadı. Rezervasyonları yenileyin.");
        return cevap.Id;
    }

    public async Task IptalAsync(Oturum oturum, long id, CancellationToken iptal)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        var cevap = await KiralamaAsync<IslemSonucu>(oturum, $"bookings/{id}/cancel", iptal, JsonContent.Create(new { }));
        if (cevap.Id != id) throw new HesapHatasi("İptal doğrulanamadı. Listeyi yenileyin.");
    }
}
