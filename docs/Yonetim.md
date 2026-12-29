# Yönetici paneli

Yönetici hesabıyla giriş yapıldığında **Araçlar** açılır. Soldaki menüde beş liste, kiralama asistanı, token analizi ve hesap ayarları bulunur. Yönetim düğmesine tıklayarak menüyü daraltıp genişletebilirsiniz. Sağ üstteki arama alanı açık listedeki kayıtları süzer. Aramayı temizlemek için metni silin. Görsellerdeki kayıtlar yerel test verileridir. Uygulama ilk çalıştırmada veritabanına örnek veri yazmaz.

![Örnek araç listesi](gorseller/yonetim.png)

## Araç işlemleri

1. **Araç ekle** ile açılan satıra plaka, marka, model ve günlük ücret girin. Türkçe bölge ayarlarında kuruş için virgül kullanın.
2. **Kaydet** ile kaydı gönderin. **Vazgeç** ile sunucudaki listeye dönün. Kaydedene veya vazgeçene kadar menü kilitlenir.
3. Mevcut satırı seçip **Düzenle** ile değiştirin. Plakadaki boşluklar kaldırılır. Aynı plaka ikinci kez kaydedilemez. Günlük ücret sıfırdan büyük olmalı ve en fazla iki ondalık basamak içermelidir.
4. **Sil** ile seçilen plakayı onaylayın. İptal edilmiş olsa bile rezervasyon geçmişi bulunan araç silinemez.
5. Bağlantı kesilirse kaydı tekrar göndermeden önce listeyi yenileyin. İşlem sonuçları ve uyarılar alt çubuktadır.

## Ek hizmet işlemleri

1. **Ek hizmetler → Hizmet ekle** ile yeni satır açın. Adı ve ücreti girip **Kaydet** düğmesine basın. Ücretsiz hizmet için ücreti sıfır bırakabilirsiniz.
2. Bir satırı seçip **Düzenle** düğmesine basın. Ad veya ücret değişikliğini **Kaydet** ile onaylayın. **Vazgeç** sunucudaki listeyi yeniden yükler.
3. **Sil** düğmesine bastığınızda hizmet adını kontrol edin. Rezervasyonda kullanılmış bir hizmeti silmeye çalışırsanız kayıt korunur ve alt çubukta nedeni görünür.

Hizmet adı benzersiz olmalıdır. Baştaki ve sondaki boşluklar temizlendikten sonra ad 1–100 karakter olmalıdır. Kontrol karakterleri kabul edilmez. Ücret 0 ile 9.999.999.999,99 TL arasında olabilir ve en fazla iki ondalık basamak içerebilir.

Ad ve fiyat değişiklikleri sonraki kiralamalara uygulanır. Eski hizmet adını `rezervasyon_hizmetleri.hizmet_adi` saklar. Mevcut rezervasyonların toplamı, kayıt sırasında `rezervasyon_hizmetleri.bedel` alanına yazılan tutarla hesaplanır.

## Diğer listeler

| Liste | Kapsam |
| --- | --- |
| Müşteriler | Ortak sitedeki kullanıcı rolüne sahip tüm hesaplar, e-posta, aktiflik ve iptal edilenler dahil rezervasyon sayısı. Yönetici hesapları hariçtir. |
| Rezervasyonlar | Müşteri, plaka, alış ve dönüş tarihi, durum ve toplam ücret. Dönüş günü ücretlendirilmez. Kayıt anındaki günlük ücret ve ek hizmet bedelleri kullanılır. |
| Kazalar | Rezervasyon, müşteri, plaka, açıklama, Türkiye saati ve fotoğraf sayısı. Listeye fotoğraf içeriği indirilmez. |

![Örnek rezervasyon listesi](gorseller/rezervasyonlar.png)

## Hasar fotoğrafı

**Kazalar** listesinden fotoğrafı bulunan bir kaydı seçip **Fotoğrafı göster** düğmesine basın. Pencere başlığındaki plaka ve kaza numarası seçtiğiniz kaydı gösterir. Fotoğraf yoksa veya liste boşsa düğme devre dışı kalır.

Uygulama yalnızca düğmeye bastığınızda seçilen kazanın ilk fotoğrafını indirir. Sunucu yönetici yetkisini yeniden kontrol eder ve JPEG yanıtını `Cache-Control: no-store` ile gönderir. Masaüstü uygulaması indirmeyi 5 MiB ile sınırlar ve fotoğrafı diske kaydetmeden DevExpress `PictureEdit` içinde açar.

## Tasarım ve bağlantı

Visual Studio’da `YoneticiFormu.cs` tasarımında menü ve panel, `YonetimListesi.cs` tasarımında DevExpress SimpleButton düğmeleri, arama alanı, GridControl ve durum satırı düzenlenir. Sütunlar seçilen listenin veri modelinden gelir. Profil düzeni `ProfilAyarlari.cs` içindedir. `HasarFotografi.cs` kullanıcı denetimi bir `XtraDialog` penceresinde açılır.

`IYonetimServisi` sözleşmesini `SiteHesapServisi` uygular. İstekler siteye HTTPS üzerinden oturum belirteci ile gider. Veritabanı bağlantısı sunucudadır. `site/integrate-admin.cjs` mevcut Express kaynağında yönetim modülünü bağlar. `site/smartcar-admin.cjs` her istek için önce site oturumunu, ardından yönetici yetkisini kontrol eder.

| Yöntem | Yol |
| --- | --- |
| GET | `/api/rental/admin/vehicles`, `/customers`, `/services`, `/reservations`, `/accidents` aynı yönetim önekiyle |
| GET | `/api/rental/admin/accidents/:id/photo` yolunda `:id` kaza numarasıdır. |
| POST | `/api/rental/admin/vehicles`, `/api/rental/admin/services` |
| PUT, DELETE | `/api/rental/admin/vehicles/:id`, `/api/rental/admin/services/:id` |

### Yerel örnekler

[Müşteriler](gorseller/musteriler.png) · [Ek hizmetler](gorseller/hizmetler.png) · [Kazalar](gorseller/kazalar.png) · [Örnek dosya görüntüleme](gorseller/fotograf.png) · [Müşteri çakışma uyarısı](gorseller/cakisma.png)

### Yayımlama sırası

v1.2.0 için önce [009 şema geçişini](Veritabani.md#v120-yükseltmesi) uygulayın. [Kiralama](../site/rental/index.cjs) ve [yönetim](../site/smartcar-admin.cjs) modüllerini birlikte güncelleyip uygulamayı yeniden başlatın. Modüller zaten bağlıysa bağlantı betiğini tekrar çalıştırmayın. Masaüstü paketleri sunucuyu güncellemez.

## Doğrulama

- Proje kökünde `dotnet test Kiralama.slnx -c Release` ve `node --test site/*.test.cjs` komutlarıyla çevrimdışı testler çalışır.
- Geçici MySQL 8.4 örneğinde aynı kazaya iki fotoğraf eklendi. Yönetici ilk JPEG’i aldı (200). Bildirimi yapan normal kullanıcıya erişim reddedildi (403). Geçersiz kaza numarası 400, bulunmayan fotoğraf 404 döndürdü. Yerel arayüzde örnek JPEG açıldı.
- [Yerel MySQL testi](Kiralama.md) hizmet ekleme, güncelleme, silme ve fiyat geçmişini de sınar. Geçici MySQL 8.4 örneğinde hizmet bedeli 250 TL’den 260 TL’ye çıkarıldığında mevcut rezervasyonun toplamı 4.700 TL kaldı.
- Canlıda beş liste oturumsuz isteğe 401, geçici normal kullanıcıya 403 döndürdü. Geçici hesap kaldırıldı.
- Yönetim modülü gerçek MySQL bağlantısıyla işlem içinde sınandı. Ekleme, mükerrer plaka, güncelleme, okuma, silme ve olmayan kaydı silme denendi. Testler kalıcı kiralama verisi bırakmadı.
- İlişkili testte üç gün × 750,50 TL + 199,25 TL = 2.450,75 TL sonucu alındı. Bir fotoğraf sayıldı ve yabancı anahtar araç silmeyi engelledi.
- Masaüstü ekranları yerel örnek hesaplarla kontrol edildi.

## Canlı API kontrolleri

v1.2.0 yayımlandıktan sonra geçici müşteri ve yönetici hesaplarıyla HTTPS üzerinden şu işlemler doğrulandı.

| Senaryo | Gözlenen sonuç |
| --- | --- |
| Araç ve ek hizmet yönetimi | Ekleme, düzenleme ve kullanılmayan kayıtları silme başarılı oldu. Tekrarlanan hizmet adı ve kullanılan kaydın silinmesi 409 döndürdü. |
| Aynı araç ve tarihler için iki eş zamanlı istek | Biri 201 ile kabul edildi, diğeri 409 ile reddedildi. İptal edilen araç yeniden müsait oldu. |
| Hizmet adını ve bedelini değiştirme | Önceki rezervasyonun hizmet adı ve 2.651 TL tutarı korundu. |
| Fotoğraflı hasar | Yönetici ilk fotoğrafı JPEG olarak aldı (200). Müşteri aynı yönetim yoluna erişemedi (403). Kayıt kaldırıldığında 404 döndü. |

Tüm geçici hesaplar ve test kayıtları kaldırıldı. Bu kontroller API üzerinden yapıldı. Son kontrolde şifre sıfırlama e-postasının teslimi sınanmadı.
