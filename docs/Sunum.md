# Canlı sunum ve demo akışı

[25 teknik soruyu](Savunma.md) ve [prova kartlarını](Prova.html) önceden indirin. HTML dosyasını bilgisayarda açın. Yanıta bakmadan önce soruyu bir sınıf adı ve somut bir örnekle cevaplayın.

Beş dakikalık prova için [yerel kurulumu](Kurulum.md#yerel-kurulum) önceden tamamlayın. Güncel kaynak kodunu kullanın. MySQL ve Express açık, giriş ekranında **Yerel demo** yazısı görünür olsun. Ayrı bir müşteri ve yönetici hesabı hazırlayın. Ollama kullanacaksanız qwen3.5:4b modelini önceden indirin. Parola, .env dosyası, oturum belirteci ve gerçek kişi bilgilerini ekrandan uzak tutun.

## 1. İlk 45 saniye için giriş ve amaç

“Aynı aracı iki kişi aynı anda seçerse ne olur? Fiyatı nasıl doğrularız? Yardım almak için modele ne kadar bilgi göndermek gerekir?” sorularıyla başlayın. Müşteri hesabıyla giriş yapın. Sunucudan gelen rolün üç ana pencereden hangisine geçileceğini belirlediğini açıklayın. Yerel demo hesaplarının site hesaplarından ayrı olduğunu belirtin.

## 2. Bir dakikada kiralama

İki günlük arama yapın. Örnek filoda Clio ve çocuk koltuğu için **2 × 1.350 + 250 = 2.950 TL** hesabını gösterin. Rezervasyonu onaylayın. Aynı tarihlerde aynı aracın listeden çıktığını gösterin. Müşterinin ikinci bir araçla tarih çakışması ise yalnızca uyarı üretir. **Rezervasyonlarım** ekranında iptal ve hasar seçeneklerini gösterin. Hasar bildirilen bir kayıt iptal edilemez.

## 3. Bir dakikada sınıflar ve veritabanı

[Sınıf diyagramında](diyagramlar/sinif.png) üç panelin IslemPaneli sınıfından aldığı ortak işlem akışını ve Rezervasyon kurucusunun koruduğu toplamı anlatın. [ER şemasında](diyagramlar/er.png) hizmetin satış anındaki bedelini gösterin. Sunucunun araç satırını FOR UPDATE ile kilitleyip tarihleri ve fiyatı tekrar denetlediğini açıklayın. Yerel hesapların iki ek tablosu vardır.

## 4. Bir dakikada asistan

Son aramadan sonra “En pahalı araç hangisi?” sorusunu **Hızlı yanıt** ile çalıştırın. Hesaplanan tutarı ve sıfır token sayacını gösterin. Soruyu değiştirmeden **Qwen ile açıkla** düğmesine basın. Fiyatı C# karşılaştırır, Qwen sonucu açıklar. Ollama’nın bildirdiği giriş ve çıkış tokenlarını ve iki yanıtın sürelerini karşılaştırın. “Kuantum fiziği” sorusuyla gereksiz çağrının nasıl önlendiğini gösterin. Yöneticiye geçin. **Rezervasyonlar** listesindeki kaydı ve **Kazalar** listesinden önceden hazırladığınız bir örnek fotoğrafı açın.

## 5. Son 75 saniyede ölçüm ve sınırlar

Token analizi ekranında kayıtlı deney tarihini gösterin. Aynı 28 soruyu tüm rehber ve seçilen tek kaynakla karşılaştırın. Giriş tüketimi %71,45, toplam tüketim %65,11 azaldı. İlk çağrının model yükleme süresini de içerdiğini belirtin.

Doğruluk grafiğini açın. Model 249 örnekle eğitildi. İlk testte 30/32’den 28/32’ye geriledik. İkinci testte 35/48’den 43/48’e çıktık. Model sabitlendikten sonra yazılan kontrol grubunda 23/40 yerine 28/40 (%70) doğru elde ettik. Kart bu grubu gösteriyor. Konu seçimi ve doğru retler sayıldı. Qwen açıklamaları puanlanmadı.

**PDF kaydet** ile son tamamlanan ölçümü yeni bir dosyaya alın. Yedi satırdaki giriş ve çıkış değerlerini denetleyin. Çalışan bir deney sırasında düğme devre dışı kalır.

Zaman varsa Deneyi tekrarla düğmesiyle 56 yerel çağrıyı başlatın. Ağ veya model sorunu olursa kayıtlı sonucu canlı ölçüm olarak sunmayın. Kapanışta proje için eğitilen TF-IDF sınıflandırıcısını, hazır Qwen ağırlıklarını ve geliştirmede alınan Codex yardımını ayırın.

## Yedek video çekim listesi

Sunumdan önce örnek verilerle 90 saniyelik bir ekran kaydı alın. MySQL ve API önceden açık olsun. İki rol için ayrı pencere hazırlayın veya oturum değiştirme bölümünü kayıttan çıkarın. Bildirimleri kapatın. Yalnızca uygulama penceresini ve son PDF’yi kaydedin.

| Süre | Gösterilecek işlem | Sesli anlatım |
| --- | --- | --- |
| 00:00–00:08 | Giriş ekranındaki yerel demo ibaresi, ardından müşteri ana sayfası | “Hangi panelin açılacağını sunucunun doğruladığı rol belirliyor.” |
| 00:08–00:22 | İki günlük arama, Clio ve çocuk koltuğu seçimi, toplam | “Günlük ücret iki kez, ek hizmet bir kez hesaplanıyor.” |
| 00:22–00:36 | Rezervasyonu onaylama, kaydı açma, aynı günlerde yeniden arama | “Sunucu aracı kilitleyip kontrol ediyor. Onaydan sonra aynı araç bu tarihlerde görünmüyor.” |
| 00:36–00:48 | Asistana en ucuz aracı sorma, hızlı yanıttaki sayaç | “Güncel fiyatı kayıtlar belirliyor. Hızlı yanıt Qwen çağırmıyor.” |
| 00:48–01:02 | Yönetici rezervasyon listesi ve önceden hazırlanmış örnek kaza fotoğrafı | “Fotoğrafı ancak yetkili yönetici istediğinde indiriyorum.” |
| 01:02–01:14 | Kullanılmamış deneme hizmetini ekleme, düzenleme ve silme | “Kullanılan hizmetin silinmesini dış anahtar engelliyor.” |
| 01:14–01:30 | Kayıtlı token grafiği, üç doğruluk serisi ve PDF | “Giriş tüketimi %71,45 azaldı. Kontrolde 40 sorunun 28’i doğru sınıflandırıldı veya reddedildi.” |

Kaydı **SmartCarRental-Demo.mp4** adıyla bilgisayara kaydedin. İnterneti kapatıp videoyu baştan sona oynatın. Yazıların ve toplamın okunabildiğini, gizli bilgi görünmediğini kontrol edin. Video kullanırsanız bunun önceden kaydedilmiş bir gösterim olduğunu söyleyin. Canlı demo için yerel kurulum yine hazır olsun.
