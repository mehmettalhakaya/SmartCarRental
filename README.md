# Akıllı Araç Kiralama ve Token Optimizasyon Sistemi

C# ve DevExpress WinForms ile geliştirilen bireysel nesne tabanlı programlama projesi. Hedef, aynı site hesabıyla kiralama işlemlerini yürütmek ve Türkçe soruları yanıtlarken dil modeline taşınan metni azaltmak.

**[Windows x64 için indir](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest/download/SmartCarRental-Setup.exe)** · [Sürüm notları](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest)

Kurulum dosyasını bir kez çalıştırın. Sonraki açılışlarda Başlat menüsünden **SmartCarRental** uygulamasını seçin ve mtkaya.me hesabınızla giriş yapın.

[Altı günlük plan](docs/Plan.md) · [Veritabanı ve ER şeması](docs/Veritabani.md) · [Model ve deney](docs/Model.md)

[Giriş](docs/Giris.png) · [Kiralama](docs/gorseller/arama.png) · [Araç yönetimi](docs/gorseller/yonetim.png) · [Hesap ayarları](docs/YoneticiProfili.png) · [Token analizi](docs/gorseller/analiz0.png)

## 6. gün sürümü

[Windows kurulumu](docs/Kurulum.md) · [25 teknik soru](docs/Savunma.md) · [İndirip tarayıcıda açılabilen prova kartları](docs/Prova.html)

[Proje raporu](docs/Rapor.md) ve [canlı sunum akışı](docs/Sunum.md) teslim ve prova için hazırdır. Raporda kişisel alanlar boş bırakılmıştır.

[Kiralama asistanı ve token analizi](docs/Model.md) iki paneldeki asistanı, yönetici grafiklerini ve deneyin nasıl tekrarlanacağını anlatır.

[Kullanıcı paneli ve kiralama rehberi](docs/Kiralama.md) tarih seçimi, ek hizmet, ücret, iptal ve fotoğraflı hasar işlemlerini gösterir.

[Yönetici paneli ve araç işlemleri](docs/Yonetim.md) mtkaya.me üzerindeki kiralama API’sine bağlanır.

[Giriş, kayıt, şifre kurtarma ve profil ayarları](docs/Hesaplar.md) mtkaya.me hesabını kullanır. Kayıt ve profil değişiklikleri ortak hesapta gerçekleşir. Gerçek e-posta gönderilebildiği için yalnızca kendi bilgilerinizle deneyin.

| Alan | Hazır | Doğrulama |
| --- | --- | --- |
| Hesap | Ortak giriş ve kayıt, şifre kurtarma isteği, iki rolde profil düzenleme ve çıkış. | [Hesap akışları](docs/Hesaplar.md) ve yerel testler. |
| Paneller | Ortak profil, yönetici listeleri, kullanıcı ana sayfası, rezervasyonlar, hasar, iki panelde asistan ve yönetici analiz merkezi. | [İki panelin örnek verilerle provası](docs/Sunum.md). |
| Veri | MySQL 8 üzerinde yedi tablo ve altı yabancı anahtar. Yönetici ve müşteri API modülleri. | [ER diyagramı](docs/diyagramlar/er.png). |
| İş kuralları | Tarih denetimi, eşzamanlı rezervasyon engeli, fiyat doğrulama, iptal ve hasar kaydı. | [Çakışma ve iptal denemeleri](docs/Kiralama.md). |
| Yapay zekâ | 69 örnekle öğrenen TF-IDF, yerel Qwen, 32 soruda 27 doğru sınıflandırma ve beş grafik. | Gerçek Qwen deneyi ve [PDF çıktısı](docs/gorseller/pdf.png). |

## Çalıştırma

Windows, Visual Studio 2026, .NET masaüstü geliştirme araçları, .NET 10 SDK ve DevExpress WinForms 26.1.5 kullanıldı. Kurulu DevExpress NuGet kaynağının erişilebilir olduğunu ve lisans veya deneme süresini kontrol edin. Lisans dosyaları ve yerel ayarlar repoya eklenmez.

1. `Kiralama.slnx` dosyasını Visual Studio'da açın.
2. `Kiralama.Win` projesini başlangıç projesi seçin. F5 ile çalıştırın.
3. Tasarım görünümü için `GirisFormu.cs`, `KullaniciFormu.cs` veya `YoneticiFormu.cs` seçiliyken Shift+F7 tuşlarına basın. Her formun tasarımcı ve kaynak dosyaları aynı düğüm altında gruplanır.
4. Asistan ve grafiklerin tasarımı için `AsistanPaneli.cs` veya `AnalizPaneli.cs` dosyasını seçip Shift+F7 tuşlarına basın.
5. Profil tasarımı için `ProfilAyarlari.cs` dosyasını açın. İlk ekranı çevrimdışı kontrol etmek için alanları boş bırakıp giriş yapmayı deneyin. Şifremi unuttum bağlantısıyla yalnızca kimlik alanının kaldığını doğrulayın. Üst çubuk `PencereBasligi.cs`, yönetim listesi `YonetimListesi.cs`, müşteri işlemleri `KiralamaPaneli.cs` içindedir.

Komut satırında proje kökünden şu komutları çalıştırabilirsiniz.

```powershell
dotnet restore Kiralama.slnx
dotnet build Kiralama.slnx -c Release --no-restore
dotnet test Kiralama.slnx -c Release --no-build
dotnet run --project src/Kiralama.Win -c Release --no-build
```

Hızlı yanıt Ollama gerektirmez. Qwen ile açıklama veya yeni deney için Ollama'yı açın ve `ollama pull qwen3.5:4b` çalıştırın. Yedi soruluk karşılaştırmada giriş tokenları 2.941'den 838'e, toplam tüketim 3.230'dan 1.156'ya düştü. Ayrıntılar ve sınırlamalar [deney belgesinde](docs/Model.md) bulunuyor.

## Mimari

- `Kiralama.Core` tarih aralığı, rezervasyon, hesap sözleşmesi ve girdi doğrulama kurallarını kapsar.
- `Kiralama.Data` ortak sitenin HTTPS hesap ve yönetim istemcisini içerir. Oturum belirteci yalnızca bellekte tutulur.
- `Kiralama.Ai` eğitim ve bilgi metinlerini yerel olarak okur. Sınıf merkezlerini eğitim örneklerinden hesaplar.
- `Kiralama.Win` üç DevExpress formundan oluşur. Üçü de `XtraForm` sınıfından türetilir. Ortak başlık, profil, kiralama, asistan ve analiz görünümleri `XtraUserControl` kullanır.
- `tests/Kiralama.Tests` ağ veya gerçek kullanıcı gerektirmeyen testleri içerir. `tests/sql` ayrı bir veritabanı denemesidir. Site modülünün testleri için Node.js 24 ile `node --test site/*.test.cjs` çalıştırın.

Bu projede kod geliştirme, deney düzeni, testler ve belgeleme için OpenAI Codex desteği kullanıldı. Uygulamada eğitilen konu modeli ve ölçüm için kullanılan hazır Qwen modeli ayrı bileşenlerdir.
