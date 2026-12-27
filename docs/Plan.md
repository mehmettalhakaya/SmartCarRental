# Altı günlük çalışma planı

İlk beş günde teslim edilebilir sürüm hazırlanacak. Altıncı gün yeni bir zorunlu özellik eklenmeden prova yapılacak. İlk gün 24 Aralık kabul edilirse beşinci gün 28 Aralık, altıncı gün 29 Aralık olur. Bunlar çalışma hedefleridir.

| Gün | Ana görev | Tamamlandığını nasıl anlarız? |
| --- | --- | --- |
| 1 · 24 Aralık | Çözüm, GitHub, üç DevExpress şablonu, MySQL ve ilk model | Release derlenir. Giriş ve iki panel oluşturulabilir. İlişkiler, örnek hesap yanıtları ve model test edilir. |
| 2 · 25 Aralık | Ortak hesap ve ayarlar | Kayıt kontrolü eklenir. İki yönde oturum ve sıfırlama e-postası izinli test hesabıyla doğrulanır. Her iki rol kendi adını, e-postasını ve şifresini günceller. |
| 3 · 26 Aralık | Kiralama API’si ve yönetim paneli | Yönetici müşteri, araç, ek hizmet, rezervasyon ve kaza listelerini görür. DevExpress GridControl ile araç ekleme, okuma, düzenleme ve silme çalışır. Yetkisiz API erişimi reddedilir. |
| 4 · 27 Aralık | Kullanıcı paneli ve kiralama akışı | Ana sayfa, profil, uygunluk, ücret, ek hizmet, iptal ve fotoğraflı hasar uçtan uca çalışır. Eşzamanlı iki talep aynı aracı çifte kiralayamaz. |
| 5 · 28 Aralık | Asistanı panellere bağlama ve teslim | Asistan iki panelde aynı sınıfı kullanır. Yönetici analiz merkezinde önceki ve sonraki token sayıları, tasarruf, doğruluk ve ortalama yanıt süresi DevExpress grafikleriyle gösterilir. Rapor, ekran görüntüleri, kaynaklar, sunum ve demo hazırdır. Öğretmen erişimi kontrol edilir. |
| 6 · 29 Aralık | Prova ve son kontrol | Temiz kopyadan kurulum ve canlı anlatım tekrarlanır. Varsa teslimden önce giderilebilecek hatalar ayrı commitlerde düzeltilir. |

## Onaylanan işlevler

- [Avis rezervasyon adımları](https://www.avis.com.tr/nasil-rezervasyon-yaparsin) tarih aralığına göre uygun araç ve ek hizmet seçimine örnektir.
- [Enterprise sık sorulan sorular](https://www.enterprise.com.tr/sikca-sorulan-sorular) iptal ve güvence seçimi için incelendi. Ticari ücret politikaları kopyalanmadı.
- [SIXT hasar bildirimi](https://www.sixt.com/help-center/articles/how-do-i-report-damage-that-was-already-there-at-pickup/) fotoğraflı hasar kaydı için örnek alındı.

Tarihe göre müsaitlik, çakışma engeli, toplam fiyat, iptal, fotoğraflı hasar ve ek hizmet seçimi onaylandı. Bunların dışındaki ek ürün özellikleri önce proje sahibine sunulur.

## Teslim kontrolü

Föyde proje bireyseldir. Aynı konu için sınıf sınırı üç kişidir. Sınıf listesi ayrıca kontrol edilmeli.
Depo özel tutuluyorsa öğretmenin okuma erişimi olmalı. Güncel README ve gerçek geliştirme geçmişi korunmalı.

| Rubrik | Puan | Kanıt |
| --- | ---: | --- |
| İşlevsellik | 25 | İki rolle baştan sona örnek kiralama |
| OOP ve kod | 20 | Sınıf ilişkileri, kapsülleme, arayüz, hata yönetimi ve testler |
| Veritabanı | 15 | ER şeması, ilişki ve CRUD gösterimi |
| DevExpress | 10 | Üç tasarımcı formu ve işlevsel denetimler |
| GitHub | 10 | README, kaynak ve küçük, tarihli değişiklikler |
| Yazılı rapor | 10 | Aşağıdaki sekiz başlık |
| Sunum ve demo | 10 | Kullanıcı senaryosu ve teknik anlatım |
| Zorunlu yapay zekâ | +10 | Eğitim, soru yönlendirme, token karşılaştırması ve sınırlar |

Raporun bölümleri sırasıyla kapak (ad, soyad, öğrenci numarası ve proje adı), özet ve amaç, teknolojiler, veritabanı ve ER şeması, sınıflar ve OOP, ekran görüntüleri, zorluklar ve çözümler, sonuç ve kaynaklar olmalı. GitHub bağlantısı ve geliştirmede kullanılan yapay zekâ yardımı açıkça yazılmalı. Demoda mimari, veritabanı ve model kararı öğrencinin kendi anlatımıyla açıklanmalı.
