using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Kiralama.Core;

namespace Kiralama.Data;

public sealed partial class SiteHesapServisi : IYonetimServisi
{
    private sealed record IslemSonucu(long Id);

    private async Task<T> YonetimAsync<T>(Oturum oturum, HttpMethod metot, string yol,
        CancellationToken iptal, object? veri = null)
    {
        if (oturum.Rol != Rol.Yonetici) throw new OturumGecersiz();
        using var istek = new HttpRequestMessage(metot, "https://mtkaya.me/api/rental/admin/" + yol);
        istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", oturum.ErisimBelirteci);
        if (veri != null) istek.Content = JsonContent.Create(veri);
        try
        {
            using var cevap = await istemci.SendAsync(istek, iptal);
            if (cevap.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                throw new OturumGecersiz();
            if (!cevap.IsSuccessStatusCode)
                throw new HesapHatasi(cevap.StatusCode switch
                {
                    HttpStatusCode.BadRequest => "Araç bilgilerini kontrol edin.",
                    HttpStatusCode.Conflict when metot == HttpMethod.Delete =>
                        "Rezervasyonu bulunan araç silinemez.",
                    HttpStatusCode.Conflict => "Bu plaka zaten kayıtlı.",
                    HttpStatusCode.NotFound => "Kayıt bulunamadı. Listeyi yenileyin.",
                    HttpStatusCode.TooManyRequests => "Bir süre bekleyip yeniden deneyin.",
                    _ => "Yönetim hizmetine erişilemiyor."
                });
            return await cevap.Content.ReadFromJsonAsync<T>(iptal)
                ?? throw new HesapHatasi("Site boş yanıt verdi.");
        }
        catch (JsonException) { throw new HesapHatasi("Liste yanıtı okunamadı."); }
        catch (HttpRequestException) { throw new HesapHatasi("Siteye bağlanılamadı."); }
        catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new HesapHatasi("İstek zaman aşımına uğradı. Listeyi yenileyin.");
        }
    }

    public Task<AracSatiri[]> AraclarAsync(Oturum oturum, CancellationToken iptal) =>
        YonetimAsync<AracSatiri[]>(oturum, HttpMethod.Get, "vehicles", iptal);

    public Task<MusteriSatiri[]> MusterilerAsync(Oturum oturum, CancellationToken iptal) =>
        YonetimAsync<MusteriSatiri[]>(oturum, HttpMethod.Get, "customers", iptal);

    public Task<HizmetSatiri[]> HizmetlerAsync(Oturum oturum, CancellationToken iptal) =>
        YonetimAsync<HizmetSatiri[]>(oturum, HttpMethod.Get, "services", iptal);

    public Task<RezervasyonSatiri[]> RezervasyonlarAsync(Oturum oturum, CancellationToken iptal) =>
        YonetimAsync<RezervasyonSatiri[]>(oturum, HttpMethod.Get, "reservations", iptal);

    public Task<KazaSatiri[]> KazalarAsync(Oturum oturum, CancellationToken iptal) =>
        YonetimAsync<KazaSatiri[]>(oturum, HttpMethod.Get, "accidents", iptal);

    public async Task<long> KaydetAsync(Oturum oturum, AracSatiri arac, CancellationToken iptal)
    {
        var a = arac.Dogrula();
        ArgumentOutOfRangeException.ThrowIfNegative(a.Id);
        var sonuc = await YonetimAsync<IslemSonucu>(oturum, a.Id == 0 ? HttpMethod.Post : HttpMethod.Put,
            a.Id == 0 ? "vehicles" : $"vehicles/{a.Id}", iptal, new { a.Plaka, a.Marka, a.Model, a.GunlukBedel });
        if (sonuc.Id <= 0 || (a.Id != 0 && a.Id != sonuc.Id))
            throw new HesapHatasi("Araç kaydı doğrulanamadı. Listeyi yenileyin.");
        return sonuc.Id;
    }

    public async Task SilAsync(Oturum oturum, long id, CancellationToken iptal)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        var sonuc = await YonetimAsync<IslemSonucu>(oturum, HttpMethod.Delete, $"vehicles/{id}", iptal);
        if (sonuc.Id != id) throw new HesapHatasi("Silme doğrulanamadı. Listeyi yenileyin.");
    }
}
