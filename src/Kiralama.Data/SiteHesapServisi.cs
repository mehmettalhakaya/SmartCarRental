using System.Net;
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
    }) { Timeout = TimeSpan.FromSeconds(15) };

    private readonly HttpClient istemci;
    public SiteHesapServisi(HttpClient? istemci = null) => this.istemci = istemci ?? Site;

    private sealed record Kullanici(int Id, string Username, string Email, string Role);
    private sealed record Yanit(string? Token, Kullanici? User, string? Message);

    private async Task<Yanit> GonderAsync(string yol, object veri, CancellationToken iptal)
    {
        try
        {
            using var cevap = await istemci.PostAsJsonAsync("https://mtkaya.me/api/" + yol, veri, iptal);
            if (!cevap.IsSuccessStatusCode)
                throw new HesapHatasi(cevap.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => "Kullanıcı adı veya şifre hatalı.",
                    HttpStatusCode.BadRequest => "Girdiğiniz bilgileri kontrol edin.",
                    HttpStatusCode.Conflict => "Bu ad veya e-posta zaten kayıtlı.",
                    HttpStatusCode.TooManyRequests => "Biraz bekleyip yeniden deneyin.",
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
