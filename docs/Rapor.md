# Akıllı Araç Kiralama ve Token Optimizasyon Sistemi

Nesne Tabanlı Programlama

Dönem projesi raporu

Ad soyad ______________________________

Öğrenci numarası _______________________

## 1. Özet ve amaç

Bir müşteri iki günlüğüne araç seçtiğinde boş araçları, ek hizmetlerin toplamı nasıl değiştirdiğini ve rezervasyonun hangi koşullarda iptal edilebildiğini aynı uygulamadan öğrenebilir. Yönetici araçları düzenler ve kiralamalarla ilişkilendirilmiş hasar kayıtlarını inceler.

Projenin ikinci amacı, yardım sorularını yanıtlarken dil modeline gönderilen metni azaltmaktır. Yedi soruluk deneyde yalnızca ilgili kaynağın seçilmesi toplam token tüketimini 3.230’dan 1.156’ya düşürdü. Hızlı yanıt seçeneği dil modeli çağrısı yapmadan çalışır.

## 2. Kullanılan teknolojiler

Visual Studio 2026 içinde C# ve .NET 10 ile geliştirilen Windows Forms uygulaması, DevExpress 26.1.5 bileşenlerini kullanır. Node.js ve Express üzerinde çalışan HTTPS API, mtkaya.me hesabını doğrular ve MySQL 8 verilerine erişir. Türkçe konu modeli C# ile eğitilir. İsteğe bağlı açıklamalar için Ollama üzerinden yerel Qwen 3.5 4B çalışır.

## 3. Veritabanı tasarımı

Bir müşteri birden çok rezervasyon yapabilir. Her rezervasyon tek araca bağlıdır. Rezervasyon ile ek hizmet arasındaki çoktan çoğa ilişkiyi rezervasyon_hizmetleri tablosu kurar. Rezervasyon anındaki bedellerin saklanması, sonradan yapılan fiyat değişikliklerinin eski tutarları etkilemesini önler.

| Ana tablo | İlişki | Bağlı tablo |
| --- | --- | --- |
| musteriler | 1 → 0..n | rezervasyonlar |
| araclar | 1 → 0..n | rezervasyonlar |
| rezervasyonlar | 1 → 0..n | rezervasyon_hizmetleri |
| ek_hizmetler | 1 → 0..n | rezervasyon_hizmetleri |
| rezervasyonlar | 1 → 0..n | kazalar |
| kazalar | 1 → 0..n | hasar_fotograflari |

Bir kaza kaydı tek rezervasyona bağlıdır. Şemada fotoğraflar ayrı tutulur. Site hesabı, müşteri tablosundaki tekil hesap kimliğiyle eşleştirilir. Kiralama şemasında site parolası saklanmaz. [ER şemasını aç](Veritabani.md)

## 4. Sınıf yapısı ve nesne tabanlı tasarım

### Kapsülleme ve bileşim

KiralamaAraligi geçersiz tarih sırasını oluşturma anında reddeder. Rezervasyon, KiralamaAraligi nesnesini içerir. Toplam tutarı sınıf hesaplar. İptalEdildi özelliği dışarıdan değiştirilemez. İptalEt işlemi durum geçişini sınıf içinde tutar.

### Soyutlama ve çok biçimlilik

Kullanıcı paneli IKiralamaServisi, yönetici paneli IYonetimServisi üzerinden veri ister. SiteHesapServisi bu sözleşmeleri HTTPS ile uygular. KiralamaAsistani ise IDilModeli arayüzüyle çalışır. Aynı çağrı uygulamada Ollama'ya, testte ağ gerektirmeyen bir örnek modele gider.

### Kalıtım ve ortak bileşenler

KullaniciFormu ve YoneticiFormu, DevExpress FluentDesignForm sınıfından türetilir. Giriş ekranıyla birlikte üç form vardır. AsistanPaneli her iki formda da aynı kullanıcı denetimidir. AnalizPaneli yalnızca yönetici formunda yer alır.

![Yöneticinin araç listesinde seçili aracı düzenleme ve kayıt işlemleri](gorseller/araclar.png)

## 5. Ekran görüntüleriyle kullanım

Site hesabıyla giriş yapıldığında uygulama, sunucudan gelen role göre paneli açar. Kullanıcı alış ve iade tarihlerini seçer. Arama sonucu üzerinden bir araç seçip ek hizmetleri işaretler. Alt çubuk toplamı günceller. Görsellerde örnek veriler kullanılmıştır.

![Kullanıcı panelinde tarih aralığı, araç seçimi ve ek hizmetler](gorseller/arama.png)

Kullanıcı kendi kayıtlarından birini seçerek koşulları uygunsa iptal eder. Hasar bildiriminde olay zamanı, açıklama ve JPEG veya PNG fotoğraf gerekir. Dosya boyutu 5 MiB ile sınırlıdır.

![Hasar bildiriminin kiralama kaydına bağlanması](gorseller/hasar.png)

## 6. Kiralama asistanı

Konu modeli 69 etiketli Türkçe cümleden sözcük ve üç karakterli parçalar çıkarır. TF-IDF ağırlıklarıyla oluşturulan vektörlerden yedi konu merkezi öğrenir. En yüksek kosinüs benzerliği 0,21’den küçükse veya ilk iki puanın farkı 0,06’dan azsa daha açık bir soru ister.

![Son arama aralığında en düşük bedel ve seçilen aracın toplamı](gorseller/asistan.png)

Qwen ile açıkla seçilirse sistem ilgili rehber parçasını bulup soruyla birlikte yerel modele gönderir. Bu yöntem getirme destekli üretim (RAG) olarak adlandırılır. Uygulama güncel hesap ve filo özetini ayrı hesaplar. Bu bilgiler model isteğine eklenmez.

![Yönetici panelinde örnek hasar bilgisi, Qwen açıklaması ve rehber](gorseller/qwen.png)

## 7. Token deneyi ve doğruluk

Yedi konunun her biri için aynı soru önce tüm kaynaklarla, sonra tek kaynakla çalıştırıldı. Model ve üretim ayarları sabit tutuldu. Giriş ve çıkış sayıları Ollama yanıtlarından alındı. Bu 14 çağrı yalnızca karşılaştırma sırasında yapılır.

![Yönetici ekranında tüm rehber ve seçilen kaynak için giriş tokenları](gorseller/analiz0.png)

| Ölçüt | Tüm rehber | Seçilen kaynak |
| --- | --- | --- |
| Giriş tokenı | 2.941 | 838 |
| Çıkış tokenı | 289 | 318 |
| Toplam token | 3.230 | 1.156 |
| Ortalama süre | 1.522 ms | 1.528 ms |

Girişte 2.103 token (%71,51) tasarruf edildi. Çıkış 29 token arttığı için toplam düşüş 2.074 token (%64,21) oldu. Bu çalıştırmada süre kısalmadı. Donanım, önbellek ve yanıt uzunluğu süreyi etkileyebilir.

Ayrı test kümesindeki 28 alan sorusu ve dört konu dışı sorunun 27’si doğru sınıflandırıldı veya reddedildi (%84,38). Bu oran yalnızca konu seçimini ölçer. Üretilen açıklamaların doğruluğu ayrıca değerlendirilmelidir.

## 8. Karşılaşılan zorluklar ve çözümler

### Aynı araca eşzamanlı talep

İki müşteri aynı aracı aynı anda uygun görebilir. Sunucu rezervasyon işlemi sırasında araç kaydını kilitleyip tarihleri yeniden kontrol eder. İki geçici hesapla yapılan önceki canlı testte bir istek kabul edildi, diğeri çakışma yanıtı aldı. İade günü yeni kiralamanın başlangıcı olabilir.

### Yanlış yönlendirme ve model kesintisi

İlk geliştirme denemesinde 32 sorudan 23’ü doğru yönlendirildi. Sık kullanılan soru kalıpları ayıklandı, maliyet ve geçmiş örnekleri genişletildi. Son ölçüm için farklı 32 soru ayrıldı. Model hâlâ otobüs bileti fiyatını kiralama ücretiyle karıştırabiliyor. Ollama yanıt vermediğinde kullanıcı rehber metnine erişebilir.

## 9. Sonuç ve kaynaklar

Kiralama, fiyat doğrulama ve hasar süreçleri ortak site hesabıyla çalışır. Yerel sınıflandırıcı uygun sorularda aktarılan metni azalttı. Daha geniş ve gerçek kullanımı temsil eden bir soru kümesiyle sınama yapılmadan bu oranlar tüm kullanıcılara genellenemez.

### Yapay zekâ kullanım beyanı

Kod geliştirme, deney düzeni, testler ve belgelemede OpenAI Codex desteği kullanıldı. Uygulamada eğitilen model TF-IDF tabanlı Türkçe konu sınıflandırıcısıdır. Hazır Qwen modelinin ağırlıkları değiştirilmedi.

[GitHub deposu ve kurulum](https://github.com/mehmettalhakaya/SmartCarRental)

[Deney yöntemi ve ölçümler](Model.md)

[Altı günlük plan ve iş akışı kaynakları](Plan.md)

Nesne Tabanlı Programlama Dönem Projesi Föyü, bölümler 5–8. Araç arama, ek hizmet ve hasar örnekleri için Avis, Enterprise ve SIXT sayfaları proje planında listelenmiştir.
