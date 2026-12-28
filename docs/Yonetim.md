# 3. gün • Yönetici paneli

Yönetici hesabıyla giriş yapıldığında **Araçlar** açılır. Soldaki menüde beş liste, kiralama asistanı, token analizi ve hesap ayarları bulunur. Yönetim düğmesine tıklayarak menüyü daraltıp genişletebilirsiniz. Sağ üstteki arama alanı açık listedeki kayıtları süzer. Aramayı temizlemek için metni silin. Görsellerdeki kayıtlar yerel test verileridir. Uygulama ilk çalıştırmada veritabanına örnek veri yazmaz.

![Örnek araç listesi](gorseller/araclar.png)

## Araç işlemleri

1. **Araç ekle** ile açılan satıra plaka, marka, model ve günlük ücret girin. Türkçe bölge ayarlarında kuruş için virgül kullanın.
2. **Kaydet** ile kaydı gönderin. **Vazgeç** ile sunucudaki listeye dönün. Kaydedene veya vazgeçene kadar menü kilitlenir.
3. Mevcut satırı seçip **Düzenle** ile değiştirin. Plakadaki boşluklar kaldırılır. Aynı plaka ikinci kez kaydedilemez. Günlük ücret sıfırdan büyük olmalı ve en fazla iki ondalık basamak içermelidir.
4. **Sil** ile seçilen plakayı onaylayın. İptal edilmiş olsa bile rezervasyon geçmişi bulunan araç silinemez.
5. Bağlantı kesilirse kaydı tekrar göndermeden önce listeyi yenileyin. İşlem sonuçları ve uyarılar alt çubuktadır.

## Diğer listeler

| Liste | Kapsam |
| --- | --- |
| Müşteriler | Ortak sitedeki kullanıcı rolüne sahip tüm hesaplar, e-posta, aktiflik ve iptal edilenler dahil rezervasyon sayısı. Yönetici hesapları hariçtir. |
| Ek hizmetler | Hizmet adı ve güncel ücret. |
| Rezervasyonlar | Müşteri, plaka, alış ve dönüş tarihi, durum ve toplam ücret. Dönüş günü ücretlendirilmez. Kayıt anındaki günlük ücret ve ek hizmet bedelleri kullanılır. |
| Kazalar | Rezervasyon, müşteri, plaka, açıklama, Türkiye saati ve fotoğraf sayısı. Listeye fotoğraf içeriği indirilmez. |

![Örnek rezervasyon listesi](gorseller/rezervasyonlar.png)

## Tasarım ve bağlantı

Visual Studio’da `YoneticiFormu.cs` tasarımında menü ve panel, `YonetimListesi.cs` tasarımında DevExpress SimpleButton düğmeleri, arama alanı, GridControl ve durum satırı düzenlenir. Sütunlar seçilen listenin veri modelinden gelir. Profil düzeni `ProfilAyarlari.cs` içindedir. İki kullanıcı denetimi mevcut formda çalışır.

`IYonetimServisi` sözleşmesini `SiteHesapServisi` uygular. İstekler siteye HTTPS üzerinden oturum belirteci ile gider. Veritabanı bağlantısı sunucudadır. `site/integrate-admin.cjs` mevcut Express kaynağında yönetim modülünü bağlar. `site/smartcar-admin.cjs` her istek için önce site oturumunu, ardından yönetici yetkisini kontrol eder.

| Yöntem | Yol |
| --- | --- |
| GET | `/api/rental/admin/vehicles`, `/customers`, `/services`, `/reservations`, `/accidents` aynı yönetim önekiyle |
| POST | `/api/rental/admin/vehicles` |
| PUT, DELETE | `/api/rental/admin/vehicles/:id` |

## Doğrulama

- Proje kökünde `dotnet test Kiralama.slnx -c Release` ve `node --test site/*.test.cjs` komutlarıyla çevrimdışı testler çalışır.
- Canlıda beş liste oturumsuz isteğe 401, geçici normal kullanıcıya 403 döndürdü. Geçici hesap kaldırıldı.
- Yönetim modülü gerçek MySQL bağlantısıyla işlem içinde sınandı. Ekleme, mükerrer plaka, güncelleme, okuma, silme ve olmayan kaydı silme denendi. Testler kalıcı kiralama verisi bırakmadı.
- İlişkili testte üç gün × 750,50 TL + 199,25 TL = 2.450,75 TL sonucu alındı. Bir fotoğraf sayıldı ve yabancı anahtar araç silmeyi engelledi.
- Panel, yerel örnek hizmetle çalıştırıldı. Gerçek yönetici hesabı ile masaüstünden canlıya uçtan uca kayıt yapılmadı.
