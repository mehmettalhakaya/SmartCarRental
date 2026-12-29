using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Kiralama.Core;

namespace Kiralama.Data;

public sealed partial class SiteHesapServisi : IYonetimServisi
{
    private sealed record IslemSonucu(long Id);

    private static HttpRequestMessage YonetimIstegi(Oturum oturum, HttpMethod metot, string yol)
    {
        if (oturum.Rol != Rol.Yonetici) throw new OturumGecersiz();
        var istek = new HttpRequestMessage(metot, "https://mtkaya.me/api/rental/admin/" + yol);
        istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", oturum.ErisimBelirteci);
        return istek;
    }

    private async Task<T> YonetimAsync<T>(Oturum oturum, HttpMethod metot, string yol,
        CancellationToken iptal, object? veri = null)
    {
        using var istek = YonetimIstegi(oturum, metot, yol);
        if (veri != null) istek.Content = JsonContent.Create(veri);
        try
        {
            using var cevap = await istemci.SendAsync(istek, iptal);
            if (cevap.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                throw new OturumGecersiz();
            if (!cevap.IsSuccessStatusCode)
            {
                bool hizmet = yol == "services" || yol.StartsWith("services/", StringComparison.Ordinal);
                throw new HesapHatasi(cevap.StatusCode switch
                {
                    HttpStatusCode.BadRequest when hizmet => "Ek hizmet adını ve ücretini kontrol edin.",
                    HttpStatusCode.BadRequest => "Araç bilgilerini kontrol edin.",
                    HttpStatusCode.Conflict when hizmet && metot == HttpMethod.Delete =>
                        "Rezervasyonda kullanılan ek hizmet silinemez.",
                    HttpStatusCode.Conflict when hizmet => "Bu hizmet adı zaten kayıtlı.",
                    HttpStatusCode.Conflict when metot == HttpMethod.Delete =>
                        "Rezervasyonu bulunan araç silinemez.",
                    HttpStatusCode.Conflict => "Bu plaka zaten kayıtlı.",
                    HttpStatusCode.NotFound => "Kayıt bulunamadı. Listeyi yenileyin.",
                    HttpStatusCode.TooManyRequests => "Bir süre bekleyip yeniden deneyin.",
                    _ => "Yönetim hizmetine erişilemiyor."
                });
            }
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

    public async Task<byte[]> FotografAsync(Oturum oturum, long kazaId, CancellationToken iptal)
    {
        const int sinir = 5 * 1024 * 1024;
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kazaId);
        using var istek = YonetimIstegi(oturum, HttpMethod.Get, $"accidents/{kazaId}/photo");
        using var sure = CancellationTokenSource.CreateLinkedTokenSource(iptal);
        sure.CancelAfter(istemci.Timeout);
        try
        {
            using var cevap = await istemci.SendAsync(istek, HttpCompletionOption.ResponseHeadersRead, sure.Token);
            if (cevap.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                throw new OturumGecersiz();
            if (cevap.StatusCode == HttpStatusCode.NotFound)
                throw new HesapHatasi("Fotoğraf bulunamadı. Listeyi yenileyin.");
            if (cevap.StatusCode != HttpStatusCode.OK)
                throw new HesapHatasi("Hasar fotoğrafı alınamadı.");
            var icerik = cevap.Content;
            if (!string.Equals(icerik.Headers.ContentType?.MediaType, "image/jpeg", StringComparison.OrdinalIgnoreCase))
                throw new HesapHatasi("Site JPEG fotoğraf göndermedi.");

            // Boyut başlığı olmasa da indirme sırasında sınırı uygula.
            await icerik.LoadIntoBufferAsync(sinir, sure.Token);
            var veri = await icerik.ReadAsByteArrayAsync(sure.Token);
            if (veri is not [0xff, 0xd8, 0xff, ..])
                throw new HesapHatasi("Fotoğraf verisi geçersiz.");
            return veri;
        }
        catch (HttpRequestException hata) when (hata.HttpRequestError == HttpRequestError.ConfigurationLimitExceeded)
        {
            throw new HesapHatasi("Fotoğraf 5 MiB sınırını aşıyor.");
        }
        catch (HttpRequestException) { throw new HesapHatasi("Fotoğraf indirilemedi."); }
        catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new HesapHatasi("Fotoğraf indirme süresi doldu.");
        }
    }

    public Task<long> KaydetAsync(Oturum oturum, AracSatiri arac, CancellationToken iptal)
    {
        var a = arac.Dogrula();
        return SatirKaydetAsync(oturum, "vehicles", a.Id, new { a.Plaka, a.Marka, a.Model, a.GunlukBedel }, iptal);
    }

    public Task<long> HizmetKaydetAsync(Oturum oturum, HizmetSatiri hizmet, CancellationToken iptal)
    {
        var h = hizmet.Dogrula();
        return SatirKaydetAsync(oturum, "services", h.Id, new { h.Ad, h.Bedel }, iptal);
    }

    private async Task<long> SatirKaydetAsync(Oturum oturum, string yol, long id, object veri, CancellationToken iptal)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(id);
        var sonuc = await YonetimAsync<IslemSonucu>(oturum, id == 0 ? HttpMethod.Post : HttpMethod.Put,
            id == 0 ? yol : $"{yol}/{id}", iptal, veri);
        if (sonuc.Id <= 0 || (id != 0 && id != sonuc.Id))
            throw new HesapHatasi("Kayıt doğrulanamadı. Listeyi yenileyin.");
        return sonuc.Id;
    }

    public Task SilAsync(Oturum oturum, long id, CancellationToken iptal) =>
        SatirSilAsync(oturum, "vehicles", id, iptal);

    public Task HizmetSilAsync(Oturum oturum, long id, CancellationToken iptal) =>
        SatirSilAsync(oturum, "services", id, iptal);

    private async Task SatirSilAsync(Oturum oturum, string yol, long id, CancellationToken iptal)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        var sonuc = await YonetimAsync<IslemSonucu>(oturum, HttpMethod.Delete, $"{yol}/{id}", iptal);
        if (sonuc.Id != id) throw new HesapHatasi("Silme doğrulanamadı. Listeyi yenileyin.");
    }
}
