# Akıllı Araç Kiralama ve Token Optimizasyon Sistemi

YMH219 • Nesne Tabanlı Programlama. Bu sürümde öğrenci bilgileri yayımlanmaz. Resimli Word ve PDF raporları teslim paketindedir.

## Giriş

### Projenin tanıtılması

Akıllı Araç Kiralama ve Token Optimizasyon Sistemi, araç seçimi ile rezervasyon sonrası işlemleri aynı masaüstü uygulamasında toplar. Müşteri bir tarih aralığında hangi araçların uygun olduğunu, ek hizmetlerin tutarı nasıl değiştirdiğini ve rezervasyonunu hangi koşullarda iptal edebileceğini görebilir.

### Projenin amacı

İlk amaç, iki müşterinin aynı aracı çakışan tarihlerde kiralamasını önlemek ve geçerli fiyatı kayıt anında doğrulamaktır. İkinci amaç, müşterinin sorusuna yanıt verirken üretken dil modeline taşınan metni azaltmaktır. Bu nedenle hızlı yanıtta doğrudan rehber kullanılır. Açıklama istenirse yalnızca seçilen kaynak yerel modele gönderilir.

### Projenin kapsamı

Uygulamada giriş, kullanıcı ve yönetici olmak üzere üç form bulunur. Kayıt, parola sıfırlama ve profil işlemleri mtkaya.me hesabıyla ortaktır. Kiralama, ek hizmet, iptal, fotoğraflı hasar bildirimi ve filo yönetimi aynı sistemde yürütülür. Ödeme tahsilatı ve resmi fatura düzenleme bu sürümün kapsamı dışındadır.

### Kullanılan teknolojiler

Visual Studio 2026, C# ve .NET 10 ile geliştirilen Windows Forms istemcisi DevExpress 26.1.5 bileşenlerini kullanır. HTTPS üzerinden erişilen Node.js ve Express servisi, MySQL 8 veritabanına bağlanır. C# ile eğitilen TF-IDF konu modeli, Ollama üzerinde çalışan Qwen 3.5 4B için kaynak seçer. Inno Setup 6 Windows kurulum paketini üretir.

## Proje planı

### Sistemin kullanıcıları

Müşteri kendi rezervasyonlarını ve profilini yönetir. Yönetici araç ekleyebilir, düzenleyebilir ve ilişkisi olmayan aracı silebilir. Müşterileri, hizmetleri, rezervasyonları ve kazaları listeleyebilir. İki rol aynı asistanı kullanır. Deney grafikleri ve PDF kaydı yalnızca yönetici ekranında bulunur.

### Gantt iş akış diyagramı

Altı aşamayı ayrı günler için planladım. Son aşamayı 28 Aralık’ta, beşinci aşamanın ardından tamamladım. Aşağıdaki çizelge ilk planı, GitHub geçmişi ise fiilî çalışma tarihlerini gösterir.

| Aralık 2026 | 24 | 25 | 26 | 27 | 28 | 29 |
|---|---|---|---|---|---|---|
| Altyapı | ■ |   |   |   |   |   |
| Hesap |   | ■ |   |   |   |   |
| Yönetim |   |   | ■ |   |   |   |
| Rezervasyon |   |   |   | ■ |   |   |
| Asistan |   |   |   |   | ■ |   |
| Teslim |   |   |   |   |   | ■ |

### İşlevsel ihtiyaçlar

Ortak hesapla giriş, role göre ekran açma, uygun araçları bulma, toplamı hesaplama ve rezervasyon oluşturma temel akıştır. İptal ve hasar yalnızca ilgili kaydın sahibine açıktır. Yönetici, yardım sisteminin ölçümlerini görüntüler ve PDF çıktısı alır.

### İşlevsel olmayan ihtiyaçlar ve ilave özellikler

Uygulama veritabanı parolası taşımaz. Sunucu, yetki ve tutarı istemciden bağımsız doğrular. Ağ işlemlerinde pencerenin yanıt vermesi ve kullanıcının model isteğini durdurabilmesi gerekir. Ollama kapalıyken yerel rehber çalışır. Oturum açma ve güncel kayıt özeti için site bağlantısı gerekir.

### UML diyagramları

#### Sınıf diyagramı

KullaniciFormu, KiralamaPaneli bileşenini içerir. Panel, somut veri kaynağını bilmeden IKiralamaServisi arayüzünü kullanır. KiralamaTalebi.Hazirla, Rezervasyon nesnesi üzerinden geçerli toplamı hesaplar. Tutarın dışarıdan atanamaması kapsüllemeye örnektir.

![Kiralama işleminin sınıfları ve hizmet sözleşmesi.](diyagramlar/sinif.png)

IKiralamaServisi uygulama ile veri kaynağını ayırır. IDilModeli ise başka bir çok biçimlilik örneğidir. Üretimde Ollama, birim testlerinde istekleri sayan bir test nesnesi aynı arayüzü uygular. Böylece bir sorunun kaç model çağrısı ürettiği, ağ bağlantısı olmadan sınanabilir.

#### Etkinlik diyagramı

İade tarihi alıştan sonra gelmelidir. Kullanıcının arama sırasında gördüğü fiyat ve müsaitlik kayıt anına kadar değişebileceği için sunucu son bir denetim yapar.

![Tarih denetiminden rezervasyonun onaylanmasına kadar kararlar.](diyagramlar/aktivite.png)

#### Kullanım durumu diyagramı

İki rol hesap ve yardım bileşenlerini paylaşır. Bir müşterinin başka bir hesaba ait rezervasyona erişememesi sunucudaki sahiplik denetimiyle sağlanır.

![Müşterinin ve yöneticinin erişebildiği işlevler.](diyagramlar/kullanim.png)

#### Sıra diyagramı

İki istek aynı araca yöneldiğinde ilk işlem araç satırını kilitler. İkinci işlem kilit açılınca çakışmayı yeniden denetler. Önceki canlı denemede çakışan iki talepten biri 201, diğeri 409 yanıtı aldı.

![Aynı rezervasyon isteğinin başarılı ve çakışan yolları.](diyagramlar/sira.png)

#### Etkileşim ve iletişim diyagramı

Asistan önce konuyu tahmin eder. Kullanıcı açıklama isterse yerel model yalnızca soruyu ve rehberden seçilen parçayı alır. Uygulama, erişim yetkisine göre hesapladığı özeti modelden bağımsız olarak yanıta ekler.

![Numaralar, asistan bileşenlerinin çağrı sırasını gösterir.](diyagramlar/iletisim.png)

## Proje gerçekleştirilmesi

### Modüllerin ve formların tasarımı

Kiralama.Core alan kurallarını, Kiralama.Data HTTPS istemcisini, Kiralama.Ai sınıflandırma ve ölçümü, Kiralama.Win kullanıcı arayüzünü içerir. Giriş, kullanıcı ve yönetici formları DevExpress XtraForm sınıfından türetilmiştir. AsistanPaneli ve ProfilAyarlari iki formda da kullanılan DevExpress denetimleridir.

#### Giriş formu

Program GirisFormu ile açılır. Hesabı olmayan müşteri kayıt olabilir. Şifremi unuttum seçeneği, sitenin e-posta ile sıfırlama akışını başlatır. Panel seçimi sunucunun doğruladığı role dayanır.

![Kullanıcı adı veya e-posta ile ortak hesaba giriş.](Giris.png)

İki paneldeki Hesap ayarları bölümü kullanıcı adı, e-posta ve parola değişikliğine izin verir. Kullanıcı mevcut parolasını doğrular. Değişiklik başarılı olursa önceki oturum sonlandırılır ve yeni bilgilerle giriş yapılır.

Örnek ekranlar deneme kayıtlarıyla alınmıştır. Uygulama, site hesabının parolasını kiralama veritabanına kopyalamaz. Oturum belirteci yalnızca bellekte tutulur.

#### Kullanıcı formu

Ana sayfada alış ve iade tarihleri seçilir. Uygun araçlar GridControl içinde gösterilir. Örneğin üç gün için günlük 1.350 TL olan bir araç ve tek seferlik 250 TL ek hizmet, 4.300 TL tutar. İade günü ücrete dahil edilmez.

![Kullanıcı panelinde örnek araçlar, tarih aralığı ve asistan menüsü.](gorseller/kullanici.png)

Rezervasyonlarım bölümünde kayıtlar saklanır. Alış günü dahil, uygun durumdaki ve hasarı bulunmayan bir rezervasyon iptal edilebilir. Hasar bildirimi için olay zamanı, açıklama ve en fazla 5 MiB büyüklüğünde JPEG veya PNG fotoğraf gerekir.

![Hasar bildiriminin ilgili rezervasyona bağlanması.](gorseller/hasar.png)

#### Yönetici formu

Yönetici araç ekler, kayıtlı aracı düzenler ve kullanılmayan aracı silebilir. Rezervasyona bağlanmış araçların geçmişini dış anahtarlar korur. Müşteri, hizmet, rezervasyon ve kaza listeleri ayrı menülerden açılır.

![Yönetici araç listesi ve yönetime özel Token analizi menüsü.](gorseller/yonetim.png)

#### Ortak kiralama asistanı

Model 69 etiketli Türkçe cümledeki sözcükleri ve üç karakterli parçaları TF-IDF ile ağırlıklandırır. Yedi sınıfın normalize edilmiş merkezlerini öğrenir. En yüksek kosinüs benzerliği 0,21’in altında ya da en iyi iki puanın farkı 0,06’dan küçükse daha açık bir soru ister.

![Hızlı yanıtta son aramadan hesaplanan ücretler ve sıfır model tokenı.](gorseller/asistan.png)

Qwen ile açıkla seçeneğinde ilgili rehber parçası bulunur ve modele bağlam olarak verilir. Getirme destekli üretim (RAG) bu adımda kullanılır. Fiyatları C# ve sunucu hesaplar. Qwen’in ağırlıkları değiştirilmemiştir.

### Veritabanı tasarımı ve ER diyagramı

MySQL şemasında yedi tablo ve altı dış anahtar bulunur. Bir müşteri birden çok rezervasyon yapabilir. Her kayıt bir araca bağlıdır. Rezervasyon ile ek hizmet arasındaki çoktan çoğa ilişki, iki kimliği birincil anahtar yapan rezervasyon_hizmetleri tablosuyla kurulur.

![Anahtarlar ve ilişkiler. PK birincil, FK dış, UQ benzersiz anahtarı gösterir.](diyagramlar/er.png)

Rezervasyon günündeki araç ve hizmet bedelleri ayrı ayrı saklanır. Böylece fiyat listesi değişse bile geçmiş tutar korunur. İptal zamanı bilgisi geçmişi silmeden aracı serbest bırakır. Bir kazanın fotoğrafları ayrı tabloda tutulur.

Çakışma denetimi alış günü dahil, iade günü hariç aralığı kullanır. 10–12 Aralık için kayıtlı bir araç 12–14 Aralık için yeniden kiralanabilir. 11–14 Aralık aralığı ise ilk kayıtla çakışır.

### Çıktılar ve raporlar

Yönetici, Token analizi ekranında giriş ve çıkış tokenlarını, süreyi, tasarrufu ve konu doğruluğunu inceleyebilir. Kayıtlı deney ile o oturumda yenilenen deney ayrı etiketlenir. Deneyi tekrarla düğmesi yedi sabit soruyu önce tüm rehberle, ardından seçilen tek kaynakla çalıştırır.

![DevExpress ChartControl ile karşılaştırma ve PDF kaydet düğmesi.](gorseller/analiz0.png)

Giriş 2.941’den 838’e düştü. Çıkış ise 289’dan 318’e yükseldi. Girişteki düşüş %71,51 iken toplam tüketim 3.230’dan 1.156’ya indi. Toplam tasarruf (3.230 − 1.156) / 3.230 = %64,21 oldu. Ortalama süre 1.522 ms’den 1.528 ms’ye çıktı. Bu deney hız artışı göstermedi.

Ollama, giriş ve çıkış için ayrı sayaçlar döndürür. Soru metni ve üretim ayarları her çiftte aynıdır. Bu sayede bağlamın etkisi görülebilir. Sonuç tek çalıştırmadaki yedi soruyu kapsar. Daha uzun bir sorgu veya farklı bir modelde aynı oranın elde edilmesi garanti edilmez.

PDF kaydet, tamamlanan son ölçümden tek sayfalık bir belge üretir. İşlem için yeniden model çağrısı yapılmaz. Deney sürerken bu düğme devre dışıdır. İptal edilirse son tamamlanmış ölçüm korunur.

#### Örnek PDF çıktısı

![Uygulamanın ürettiği örnek token analizi PDF’si.](gorseller/pdf.png)

Tablodaki her ok, aynı sorunun tam rehberle ve seçili kaynakla ölçülen değerlerini karşılaştırır. Örneğin hasar sorusuna ait giriş 419 tokendan 116’ya inerken çıkış 33’ten 49’a yükseldi. Yanıtın uzaması girişteki kazancın bir bölümünü geri aldı.

## Projede öngörülen eksiklikler

### Planlanan işlevlerin durumu

Üç form, ortak hesap, kiralama, iptal, hasar, filo yönetimi, asistan ve analiz işlevleri hazırdır. Kurulum paketi ve PDF çıktısı son kontrolde eklendi. Yeni bir Windows bilgisayarında sınıf ağıyla uçtan uca kullanım ayrıca denenmelidir. Bu provada masaüstü ekranları örnek kayıtlarla, Qwen ise gerçek yerel modelle çalıştırıldı.

Temiz GitHub kopyasından alınan Release derlemesi uyarısız tamamlandı. 72 .NET testi ve 23 site testi geçti. Geçici kurulumdaki 610 dosya, yayın klasöründeki karşılıklarıyla doğrulandı.

### Sınırlamalar ve olası geliştirmeler

İlk geliştirme kümesinde 32 örneğin 23’ü doğru yönlendirildi. Ortak soru kalıplarını ayıklayıp eğitim örneklerini genişlettim. Ayrı test kümesindeki 28 alan sorusu ve 4 konu dışı sorunun 27’si doğru sınıflandırıldı veya reddedildi. %84,38 konu doğruluğu, üretilen yanıtların doğruluğunu ölçmez.

Örneğin otobüs bileti fiyatı bir kiralama sorusuyla karıştırılabilir. Kullanıcının serbest metinde belirttiği tarih yerine ana sayfadaki son arama esas alınır. İleride doğal dilde tarih çözümleme ve daha geniş bağımsız soru kümeleri değerlendirilebilir.

#### Karşılaşılan zorluklar ve çözümler

Bir aracın arama sonucu ile rezervasyon onayı arasında kiralanabilmesi, yalnızca ekranda yapılan çakışma kontrolünün yetersiz kaldığını gösterdi. MySQL işleminde aynı araca ait satırı kilitleyip tarih aralığını yeniden sorgulamak bu durumu önledi.

Model deneyi iptal edildikten sonra yinelenen bazı istekler gecikti. Yerel üretim bağlantılarını birbirinden ayırdım ve ölçüm döngüsünün arayüzü beklemesini önledim. Durdurma ve yeniden çalıştırma provasında yedi karşılaştırma da tamamlandı.

## Proje teslim

### Kaynak kodu ve Windows kurulumu

Teslim paketinde kaynak kodu, SmartCarRental-Setup.exe, rapor ve örnek PDF bulunur. Windows x64 sürümünde .NET 10 çalışma zamanı uygulamaya dahildir. Kaynak kodu derlemek için Visual Studio 2026, .NET 10 SDK ve DevExpress 26.1.5 gerekir.

#### 1. Kurulum yardımcısını açın

SmartCarRental-Setup.exe dosyasını çalıştırın. Karşılama ekranında Sonraki düğmesine basın.

![Türkçe kurulum yardımcısının başlangıç ekranı.](gorseller/screen6.png)

#### 2. Kurulum klasörünü seçin

Varsayılan klasör geçerli kullanıcının yerel uygulama dizinindedir. Başka bir klasör gerekiyorsa Göz at düğmesini kullanın. Sonraki ile ilerleyin.

#### 3. Seçimi kontrol edin

Hedefi doğrulayın ve Kur düğmesine basın. Dosyaların kopyalanmasını bekleyin.

#### 4. Uygulamayı açın

Başlatma seçeneğini işaretleyip Bitti düğmesine basın veya Başlat menüsünden SmartCarRental’ı açın. Giriş için mtkaya.me hesabınızı kullanın.

![Kurulumun tamamlanması ve uygulamanın başlatılması.](gorseller/screen20.png)

#### 5. İsteğe bağlı yerel model

Yeni Qwen açıklaması veya yeni token deneyi için Ollama’yı açın. Model yoksa terminalde ollama pull qwen3.5:4b komutunu çalıştırın. Hızlı yanıt, kayıtlı grafik ve PDF için model indirmek gerekmez. Kaldırma işlemi Windows Ayarlar içindeki Yüklü uygulamalar bölümünden yapılır.

## Sonuç

### Genel değerlendirme

En önemli kazanım, güncel fiyat ve müsaitlik gibi kesin sonuçları iş kurallarına bırakırken dil modelini yalnızca açıklama amacıyla kullanabilmek oldu. Bu ayrım yanlış bir açıklamanın rezervasyonu değiştirmesini engeller. Sitenin erişilebilirliği ve yerel modelin donanım gereksinimi kullanım sınırlarıdır.

### Projenin öğrenme sürecine katkısı

Arayüzlerle somut servisleri ayırmanın faydasını, aynı asistanı gerçek Ollama ve test modeliyle çalıştırırken gördüm. Ayrıca kullanıcı ekranında uygun görünen bir aracın kayıt anında yeniden doğrulanması gerektiğini ve daha az giriş tokenının her zaman daha kısa yanıt süresi sağlamadığını öğrendim.

#### Yapay zekâ kullanım beyanı

Kod geliştirme, test, deney düzeni ve rapor hazırlığında OpenAI Codex desteği kullandım. Projede eğitilen bileşen Türkçe konu sınıflandırıcısıdır. Üretken açıklamaları yerel ve hazır Qwen 3.5 4B modeli sağlar.

## Kaynaklar

### Ders belgeleri, proje ve başvuru kaynakları

Fırat Üniversitesi, YMH219 Nesne Tabanlı Programlama. Dönem Projesi Föyü ve NTP-Rapor Dosyası, Aralık 2026.

- [SmartCarRental kaynak kodu, kurulum ve testler](https://github.com/mehmettalhakaya/SmartCarRental)

- [Deney yöntemi, soru kümeleri ve token sayıları](https://github.com/mehmettalhakaya/SmartCarRental/blob/main/docs/Model.md)

- [Proje planı ve incelenen araç kiralama örnekleri](https://github.com/mehmettalhakaya/SmartCarRental/blob/main/docs/Plan.md)

- [Avis, rezervasyon adımları](https://www.avis.com.tr/nasil-rezervasyon-yaparsin)

- [Enterprise, sık sorulan sorular](https://www.enterprise.com.tr/sikca-sorulan-sorular)

- [SIXT, araç hasarının bildirilmesi](https://www.sixt.com/help-center/articles/how-do-i-report-damage-that-was-already-there-at-pickup/)

- [PlantUML ile hazırlanan diyagramların kaynakları](https://github.com/mehmettalhakaya/SmartCarRental/tree/main/docs/diyagramlar)

Uygulama görüntüleri, kurulum adımları ve deney çıktıları proje üzerinde yapılan denemelerden alınmıştır.
