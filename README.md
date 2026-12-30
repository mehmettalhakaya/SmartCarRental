<div align="center">

# SmartCarRental

**Akıllı Araç Kiralama ve Token Optimizasyon Sistemi**

[**Windows x64 · Setup indir**](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest/download/SmartCarRental-Setup.exe)　·　[**Kurulumsuz ZIP indir**](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest/download/SmartCarRental-Windows-x64.zip)　·　[**Proje raporu**](docs/SmartCarRental-Rapor.pdf)

</div>

SmartCarRental, seçtiğiniz tarihlerde müsait araçları listeler ve ek hizmetler dahil ne kadar ödeyeceğinizi gösterir. Kiralama asistanına **“En pahalı araç hangisi?”** veya **“En ucuz araç hangisi?”** diye sorabilirsiniz. Asistan müşteriler için son aramadaki müsait araçları, yöneticiler için tüm filoyu karşılaştırır. Yönetici panelinde filoyu düzenleyebilir ve asistanın token tüketimini ölçebilirsiniz.

![Araç seçimi, çocuk koltuğu ekleme, hızlı fiyat yanıtı, yönetici araması ve token grafikleri](docs/gorseller/kullanim.gif)

*v1.2.0 · 19 saniyelik demo. Yerel örnek hesaplarla araç seçimi, ek hizmet, hızlı yanıt, filo araması ve token analizi.*

## İndir ve çalıştır

| Windows x64 | Nasıl açılır? |
| --- | --- |
| [**Kurulum yardımcısı**](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest/download/SmartCarRental-Setup.exe) | `SmartCarRental-Setup.exe` dosyasını çalıştırın. Kurulum sırasında masaüstü kısayolunu seçebilir veya uygulamayı Başlat menüsünden açabilirsiniz. |
| [**Taşınabilir ZIP**](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest/download/SmartCarRental-Windows-x64.zip) | Arşivin tamamını bir klasöre çıkarın. **`Kiralama.Win.exe`** dosyasını açın. İsteğe bağlı [masaüstü kısayolu](docs/Kurulum.md#kurulumsuz-zip) için `KisayolOlustur.ps1` dosyasını PowerShell ile çalıştırın. |

Her iki pakette de .NET 10 çalışma zamanı bulunur. [Sürüm sayfasındaki](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest) **Source code** arşivleri geliştiriciler içindir. Kurulum dosyası imzasızdır. SHA-256 değerleri sürüm notlarında yer alır.

[mtkaya.me](https://mtkaya.me) hesabınızla giriş yapın veya **Kayıt ol** ile müşteri hesabı açın. Ortak hesapla kullanım internet gerektirir. Sunucuyu kendiniz yönetiyorsanız önce [veritabanı ve API geçişini](docs/Veritabani.md#v120-yükseltmesi) tamamlayın. Yönetici paneli yetkili hesaplarda otomatik açılır.

## Uygulamadan görüntüler

| [Ortak hesapla giriş](docs/Hesaplar.md) | [Araç ve ek hizmet seçimi](docs/Kiralama.md) |
| :---: | :---: |
| [![Giriş formu](docs/Giris.png)](docs/Giris.png) | [![Tarih seçimi ve toplam fiyat](docs/gorseller/arama.png)](docs/gorseller/arama.png) |
| **[Filo yönetimi](docs/Yonetim.md)** | **[Token analizi](docs/Model.md)** |
| [![Araç tablosu ve işlem düğmeleri](docs/gorseller/yonetim.png)](docs/gorseller/yonetim.png) | [![Token karşılaştırma grafiği](docs/gorseller/analiz0.png)](docs/gorseller/analiz0.png) |

- **Müşteri** tarih aralığına göre araç bulur, hizmetleri seçer, rezervasyon yapar ve geçmişini inceler. Uygun kayıtlarda iptal veya [fotoğraflı hasar bildirimi](docs/gorseller/hasar.png) yapabilir.
- **Yönetici** araç ekler, arar ve düzenler. Rezervasyon geçmişi bulunmayan aracı silebilir. Müşterileri, hizmetleri, rezervasyonları ve kazaları ayrı listelerde görür. [Ek hizmetleri yönetebilir](docs/Yonetim.md#ek-hizmet-işlemleri) ve [hasar fotoğrafını açabilir](docs/Yonetim.md#hasar-fotoğrafı). Bu iki özellik için sunucuda güncel yönetim API’si gerekir.
- **Her iki rol** [profil ayarlarını](docs/YoneticiProfili.png) değiştirebilir ve [kiralama asistanını](docs/gorseller/asistan.png) kullanabilir.

## Asistan ne kadar token kullanıyor?

**Hızlı yanıt** dil modeli çağırmaz. “En pahalı araç hangisi?” sorusunu önce bu düğmeyle, sonra **Qwen ile açıkla** ile deneyin. İki durumda da günlük fiyatları C# karşılaştırır. İkinci düğme, hesaplanan özeti yerel Qwen modeline açıklatır ve Ollama’nın bildirdiği giriş ve çıkış tokenlarını gösterir.

Diğer sorularda 249 Türkçe örnekle eğitilen TF-IDF sınıflandırıcısı yedi kiralama konusundan birini seçer veya soruyu reddeder. Qwen açıklaması istendiğinde soru ve ilgili rehber bölümü yerel modele gönderilir. Hesap bilgileri ve rezervasyon geçmişi model isteğine eklenmez.

Her biri yedi konudan birine ait 28 soruyu aynı model ve ayarlarla iki kez sorduk. Birinde tüm rehberi, diğerinde yalnızca seçilen bölümü gönderdik. 14 soruda önce kısa bölümü kullandık.

| Ölçüm | Tüm rehber | Seçilen bölüm |
| --- | ---: | ---: |
| Giriş tokenı | 11.773 | 3.361 |
| Çıkış tokenı | 1.165 | 1.153 |
| **Toplam token** | **12.938** | **4.514** |
| Ortalama süre | 1.406 ms | 918 ms |

Kayıtlı deneyde giriş tüketimi **%71,45**, toplam tüketim **%65,11** azaldı. İlk çağrı modelin yüklenmesini de içerdiğinden süreler doğrudan hız kazancı göstermez.

### Konu seçimi ne kadar doğru?

| Soru kümesi | Önceki model | Güncel model |
| --- | ---: | ---: |
| İlk test, 32 soru | 30/32 (%93,75) | 28/32 (%87,50) |
| İkinci test, 48 soru | 35/48 (%72,92) | 43/48 (%89,58) |
| Kontrol, 40 soru | 23/40 (%57,50) | **28/40 (%70,00)** |

İlk iki kümenin hataları daha önce görüldü. Ayrı yazılan 40 kontrol sorusunda doğru sayısı beş arttı. İlk testte iki doğru kaybedildi. Ölçüm, doğru konu seçimlerini ve konu dışı soruların doğru reddini sayar. Qwen açıklamaları puanlanmadı. [Doğruluk grafiğinde](docs/gorseller/analiz4.png) üç kümenin sonuçlarını konu bazında karşılaştırabilirsiniz.

Yeni deney veya Qwen açıklaması için Ollama’yı çalıştırıp `ollama pull qwen3.5:4b` komutunu kullanın. Kayıtlı sonuçları görüntülemek ve PDF almak için model indirmeniz gerekmez.

[Deney yöntemi](docs/Model.md) · [Ölçüm verileri](src/Kiralama.Ai/deney.json) · [Uygulamanın PDF çıktısı](docs/Token-Analizi.pdf)

## Kaynak koddan çalıştırma

**İnternetsiz demo** için [yerel kurulum adımlarını](docs/Kurulum.md#yerel-kurulum) izleyin. v1.2.0 ve sonraki sürümler yerel Express ve MySQL 8.4 ile çalışabilir. Yerel sunucuyu kaynak kodundan ayrı olarak kurun. İlk indirme için internet gerekir.

1. Windows’ta Visual Studio 2026, **.NET masaüstü geliştirme** iş yükü ve .NET 10 SDK’yı kurun. DevExpress WinForms **26.1.5** paketlerine erişimi ve lisansınızı kontrol edin.
2. Depoyu klonlayıp `Kiralama.slnx` çözümünü açın. Başlangıç projesini **Kiralama.Win** seçin ve **F5** tuşuna basın.
3. Tasarım için bir form veya panelin `.cs` dosyasını seçip **Shift+F7** tuşlarına basın. Paket üretimi için [kurulum rehberini](docs/Kurulum.md) izleyin.

```powershell
dotnet restore Kiralama.slnx
dotnet build Kiralama.slnx -c Release --no-restore
dotnet test Kiralama.slnx -c Release --no-build
dotnet run --project src/Kiralama.Win -c Release --no-build
```

| Katman | Sorumluluk |
| --- | --- |
| [Kiralama.Win](src/Kiralama.Win) | C# WinForms, DevExpress XtraForm, GridControl ve ChartControl |
| [Kiralama.Core](src/Kiralama.Core) | Tarih aralığı, ücret hesaplama, doğrulama ve servis arayüzleri |
| [Kiralama.Data](src/Kiralama.Data) | API adresi seçimi, HTTP istemcisi ve oturum yönetimi |
| [Kiralama.Ai](src/Kiralama.Ai) | TF-IDF, rehber seçimi, Ollama ve token karşılaştırması |
| [Site modülleri](site) ve [SQL](database) | Node.js, Express ve MySQL 8 üzerinde kiralama işlemleri |

Varsayılan API adresi `https://mtkaya.me/api/` olarak kalır. `SMARTCAR_API` ile adres değiştirilebilir. [Yerel sunucu](site/yerel) aynı profil, yönetim ve kiralama modüllerini kullanır. Node.js 24 ile depo kökünde önce `npm ci --ignore-scripts`, ardından `node --test site/*.test.cjs` çalıştırın.

## Doğrulama

v1.2.3 Release derlemesinde 143 .NET ve 32 site testi geçti. [Yerel MySQL testleri](docs/Kiralama.md) rezervasyon çakışmasını, ücret hesabını ve fotoğraf erişimini denetler. [Önceki canlı API kontrollerinde](docs/Yonetim.md#canlı-api-kontrolleri) geçici hesaplar kullanıldı.

## Proje dosyaları

[PDF raporu](docs/SmartCarRental-Rapor.pdf) · [Word raporu](docs/SmartCarRental-Rapor.docx) · [Raporun sayfa dizini](docs/Rapor.md) · [Dönem planı](docs/Plan.md) · [UML ve ER diyagramları](docs/diyagramlar) · [Veritabanı](docs/Veritabani.md)

[Beş dakikalık demo](docs/Sunum.md) · [Video çekim listesi](docs/Sunum.md#yedek-video-çekim-listesi) · [OOP örnekleri ve 25 teknik soru](docs/Savunma.md) · [Prova kartları](docs/Prova.html)

**Mehmet Talha Kaya** · Fırat Üniversitesi, Yazılım Mühendisliği · YMH219

Kod, görsel, test ve belgeleme çalışmalarında yapay zekâ desteği kullanıldı. Ayrıntılar [raporun 24. sayfasında](docs/SmartCarRental-Rapor.pdf#page=24) yer alır.
