# Kullanıcı paneli

`KullaniciFormu.cs` menüyü ve profil alanını, `KiralamaPaneli.cs` arama ve rezervasyon bileşenlerini içerir. Visual Studio'da dosyayı seçip Shift+F7 ile tasarım görünümünü açabilirsiniz. Tablo sütunları yüklenen modele göre oluşur. Uygulama giriş, kullanıcı ve yönetici olmak üzere üç form içerir. Ekran görüntüleri örnek verilerle alınmıştır.

## Araç kiralama

1. Normal kullanıcıyla giriş yapın. Ana sayfa, Türkiye saatine göre bugünden yarına müsait araçları gösterir.
2. Alış ve iade tarihlerini seçip **Araç bul** düğmesine basın. Tarihler değiştiğinde önceki sonuçlar temizlenir. İade günü ücretlendirilmez ve yeni bir kiralamanın başlangıcı olabilir.
3. Araç satırını seçin. Ek hizmetler listesinden birden çok hizmet seçebilirsiniz. Her hizmet bir kez ücretlendirilir. Alt çubukta gün sayısı ve toplam görünür.
4. **Rezervasyon yap** düğmesine basıp plakayı, tarihleri ve ücreti doğrulayın. Aktif veya yaklaşan başka bir kiralamanızla tarihler çakışıyorsa onay penceresinde uyarı görürsünüz. Geçmişinize erişilemiyorsa pencere tarihlerin karşılaştırılamadığını belirtir. Her iki durumda da seçim sizindir.
5. **Evet** derseniz sunucu seçilen aracın müsaitliğini ve fiyatı yeniden kontrol eder. Araç dolmuşsa veya fiyat değişmişse yeniden arama gerekir. **Hayır** derseniz rezervasyon isteği gönderilmez.

Örneğin günlük 1.350 TL olan bir aracı bir gün kiralayıp 250 TL'lik çocuk koltuğu seçtiğinizde toplam 1.600 TL olur.

![Araç ve hizmet seçimi](gorseller/arama.png)

## Rezervasyonlarım

Bu ekran yalnızca oturum açan müşterinin kayıtlarını getirir. Güncel durum, ek hizmetler, işlem anındaki toplam ve hasar sayısı listelenir. İptal için kaydı seçip **İptal et** düğmesine basın. İptal edilen rezervasyon geçmişte kalır ve aracı artık engellemez. Uygulamada teslim alma işlemi bulunmadığı için iptal sınırı alış gününün sonu olarak belirlendi. Hasar kaydı olan kiralamalar iptal edilemez.

![Rezervasyon özeti](gorseller/gecmis.png)

## Fotoğraflı hasar

Aktif veya tamamlanmış bir kiralamayı seçin. **Hasar bildir** ile olayın Türkiye saatini ve açıklamasını girin. Olay zamanı kiralama aralığında olmalı ve gelecekte olmamalıdır. **Fotoğraf seç ve gönder** ile JPEG veya PNG seçip gönderimi onaylayın. Vazgeçmek için **Vazgeç** düğmesini kullanın.

Her bildirim tek fotoğraf alır. Uygulama 5 MiB, sunucu ayrıca 25 megapiksel sınırı uygular. Sunucu görüntüyü açar, yönünü düzeltir, uzun kenarını en çok 2.048 piksele indirir ve konum bilgisi taşımayan JPEG olarak saklar. Kaza ve fotoğraf aynı veritabanı işleminde kaydedilir. Yönetici listesinde fotoğraf sayısı görünür. Yönetici, [Kazalar listesinden fotoğrafı açabilir](Yonetim.md#hasar-fotoğrafı).

![Hasar bildirimi](gorseller/hasar.png)

## Siteye bağlantı

Tüm yollar `/api/rental/me` altında site oturumu ve kullanıcı rolü gerektirir. Müşteri kimliği oturumdan gelir. Veritabanı erişimi yalnızca sunucudadır.

| Yöntem | Yol | Görevi |
| --- | --- | --- |
| GET | `/available?alis=YYYY-MM-DD&iade=YYYY-MM-DD` | Müsait araçlar ve ek hizmetler |
| GET | `/bookings` | Hesabın kendi rezervasyonları |
| POST | `/bookings` | Araç kilidi, çakışma denetimi, fiyat doğrulama ve kayıt |
| POST | `/bookings/:id/cancel` | Sahiplik ve iptal kuralları |
| POST | `/bookings/:id/damage` | UTF-8 JSON satırı ve fotoğraf baytları |

`site/integrate-rental.cjs` mevcut Express uygulamasının yönetim modülü yanına kiralama modülünü bağlar. Express ve mysql2 ana siteye aittir. Fotoğraf bağımlılığı için `site/rental` dizininde `npm ci --omit=dev --ignore-scripts` kullanılır. Site kaynak dosyası ve oturum sırları depoda bulunmaz.

## Doğrulama

- Canlıdaki iki ayrı geçici hesap aynı araç ve tarihlere eşzamanlı istek gönderdi. Bir istek 201, diğeri 409 aldı. Üç gün ve iki ek hizmet için toplam 4.700 TL oldu.
- Başka hesaba ait kaydı iptal etme ve o kayda hasar ekleme istekleri 404 aldı. Bitişik tarih aralığı kabul edildi. İptalle araç tekrar müsait oldu.
- Gerçek .NET istemcisiyle ayrı bir geçici hesap üzerinden rezervasyon, iptal, tekrar kiralama ve fotoğraflı hasar işlemleri canlıda doğrulandı. Tüm test hesapları ve ilgili kayıtlar temizlendi.
- Masaüstü ekranları yerel örnek yanıtlarla kontrol edildi. Gerçek dosya seçme ve onay pencereleri canlı testte elle tıklanmadı.

`tests/rental.mysql.cjs` yerel MySQL bütünleşme testidir. Yalnızca tek kullanımlık boş bir MySQL 8 örneğinde çalıştırın. Test veri yazar. Önce numaralı şemaları ve `database/ornek/filo.sql` dosyasını uygulayın. Yerel örneğin portu ve geçici parolası için `SCR_TEST_PORT` ve `SCR_TEST_PASSWORD` ortam değişkenlerini ayarlayın. Node.js 24, Express 4, mysql2 ve sharp paketlerinin Node tarafından bulunabilir olması gerekir. Proje kökünde `node tests/rental.mysql.cjs` çalıştırın.
