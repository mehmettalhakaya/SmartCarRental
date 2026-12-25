using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Kiralama.Core;

namespace Kiralama.Data;

public sealed partial class SiteHesapServisi
{
    private static readonly HttpClient Site = new(new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    }) { Timeout = TimeSpan.FromSeconds(25) };

    private readonly HttpClient istemci;
    public SiteHesapServisi(HttpClient? istemci = null) => this.istemci = istemci ?? Site;

    private sealed record Kullanici(int Id, string Username, string Email, string Role);
    private sealed record Yanit(string? Token, Kullanici? User, string? Message, bool Updated = false);

    private Task<Yanit> GonderAsync(string yol, object veri, CancellationToken iptal) =>
        IstekAsync(HttpMethod.Post, yol, veri, null, iptal);

    private async Task<Yanit> IstekAsync(HttpMethod yontem, string yol, object? veri,
        Oturum? oturum, CancellationToken iptal)
    {
        using var istek = new HttpRequestMessage(yontem, "https://mtkaya.me/api/" + yol);
        if (veri != null) istek.Content = JsonContent.Create(veri);
        if (oturum != null)
            istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", oturum.ErisimBelirteci);

        try
        {
            using var cevap = await istemci.SendAsync(istek, iptal);
            if (oturum != null && (cevap.StatusCode == HttpStatusCode.Forbidden ||
                (yontem == HttpMethod.Get && cevap.StatusCode == HttpStatusCode.Unauthorized)))
                throw new OturumGecersiz();
            if (!cevap.IsSuccessStatusCode)
                throw new HesapHatasi(cevap.StatusCode switch
                {
                    HttpStatusCode.Unauthorized when oturum != null => "Mevcut şifre yanlış.",
                    HttpStatusCode.Unauthorized => "Kullanıcı adı veya şifre hatalı.",
                    HttpStatusCode.BadRequest => "Girdiğiniz bilgileri kontrol edin.",
                    HttpStatusCode.Conflict => "Bu ad veya e-posta zaten kayıtlı.",
                    HttpStatusCode.TooManyRequests => "Çok fazla istek. 15 dakika sonra tekrar deneyin.",
                    HttpStatusCode.ServiceUnavailable when yol == "forgot-password" =>
                        "Sıfırlama e-postası şu anda gönderilemiyor.",
                    _ => "Hesap hizmetine şu an erişilemiyor."
                });
            return await cevap.Content.ReadFromJsonAsync<Yanit>(iptal)
                ?? throw new HesapHatasi("Site boş yanıt verdi.");
        }
        catch (JsonException) { throw new HesapHatasi("Site yanıtı okunamadı."); }
        catch (HttpRequestException) { throw new HesapHatasi("Siteye bağlanılamadı."); }
        catch (OperationCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new HesapHatasi("Bağlantı zaman aşımına uğradı.");
        }
    }
}
