# Kiralama asistanı ve token deneyi

Her iki panelden **Kiralama asistanı** menüsünü açın. Ana sayfadaki arama aralığı ve araç seçimi fiyat hesabını belirler. Asistan serbest metindeki tarihleri ayrıştırmaz. Örneğin üç günlük fiyat için ana sayfada üç günlük arama yapıp “En ucuz araç hangisi?” diye sorun.

- **Hızlı yanıt** veya Enter, yerel konu modelini ve rehberi kullanır. Dil modeli çağrısı yapmaz.
- **Qwen ile açıkla**, soru ve seçilen tek rehber metniyle bilgisayardaki Ollama'ya bir istek gönderir. Soruya şifre veya kişisel bilgi yazmayın. Kaynak, üretilen açıklamanın altında görünür. Qwen hata yapabilir. Ollama yanıt vermezse rehber kullanılır, ölçülemeyen token sayısı sıfır sayılmaz.
- **Durdur** isteği iptal eder. Menü değişince de bekleyen istek durur. Uygulama sohbet geçmişini dosyaya kaydetmez.
- Müşteri kendi aralığındaki fiyatları, seçili hizmetleri ve kendi geçmişinin özetini görebilir. Yönetici filo, hasar ve rezervasyon özetlerini görür. Güncel veriler için site bağlantısı gerekir. Uygulama mevcut rolün okuma API'sini kullanır, sonucu C# ile hesaplar ve yanıta ekler. Bu kayıtlar ve oturum belirteci model isteğine eklenmez. Asistan işlem yapamaz.

![Kullanıcı için hızlı fiyat yanıtı](gorseller/asistan.png)
![Örnek kayıtlar ve yerel Qwen açıklaması](gorseller/qwen.png)

## Modeli nasıl eğittik?

[Kiralama.Ai](../src/Kiralama.Ai) gömülü [eğitim kümesinden](../src/Kiralama.Ai/egitim.tsv) 169 Türkçe örnek okur. İlk 69 örneğe 84 kiralama ifadesi ve 16 konu dışı ifade eklendi. Müsaitlik, ücret, iptal, hasar, ek hizmet, şifre ve geçmiş için birer rehber metni var. Sekizinci sınıf olan `-`, konu dışı soruları tanımaya yarar.

Türkçe küçük harfe dönüştürülen sözcükler ve üç karakterli parçalar TF-IDF ile ağırlıklandırılır. “TL” ve “ek” korunur. “Nereden” gibi farklı konularda sık geçen sözcükler elenir. Her sınıftaki birim vektörlerin toplamı yeniden normalleştirilerek sınıf merkezi bulunur.

Her sınıfın puanı, sorunun sınıf merkezine ve o sınıftaki en yakın örneğe kosinüs benzerliklerinin ortalamasıdır. Böylece birkaç örnekte geçen bir ifade de karara katkı sağlar. En yüksek puan 0,21’in altındaysa, ilk iki puanın farkı 0,03’ten küçükse veya konu dışı sınıfı kazanırsa uygulama açıklama ister. Bu durumda Qwen çağrılmaz.

Konu belirlenince `bilgi.tsv` içinden o sınıfın metni alınır. Bu getirme adımıyla sınırlı bağlamdan yanıt üretimi (RAG) yapılır. Eğitim uygulama içinde tekrarlanır. Qwen'in ağırlıkları değişmez.

## Geliştirme ve iki ayrı test

Eşikler yalnızca [sinama.tsv](../src/Kiralama.Ai/sinama.tsv) üzerinde karşılaştırıldı. Denenen 20 çiftin birkaçı 32/32 verdi. Seçilen 0,21 ve 0,03 çifti, ara denemede de en yüksek sonucu veren çiftlerden biriydi. Bu küme geliştirme ve token kıyası içindir.

İlk testin beş hatası önceden biliniyordu. Model ve eşikler sabitlendikten sonra 48 yeni soru yazıldı. [Önceki model](https://github.com/mehmettalhakaya/SmartCarRental/tree/dd541cd/src/Kiralama.Ai) de aynı iki kümede çalıştırıldı. Her grupta ilk testte dört, yeni testte altı soru var. Tablodaki sayılar doğru tahmin veya doğru ret sayılarıdır.

| Grup | İlk test, önceki | İlk test, güncel | Yeni test, önceki | Yeni test, güncel |
| --- | ---: | ---: | ---: | ---: |
| Müsaitlik | 3 | 3 | 2 | 3 |
| Ücret | 3 | 4 | 2 | 4 |
| İptal | 4 | 4 | 5 | 5 |
| Hasar | 3 | 4 | 3 | 3 |
| Ek hizmet | 4 | 4 | 1 | 4 |
| Şifre | 4 | 4 | 5 | 5 |
| Geçmiş | 3 | 4 | 2 | 5 |
| Konu dışı | 3 | 3 | 5 | 6 |
| **Toplam** | **27/32 (%84,38)** | **30/32 (%93,75)** | **25/48 (%52,08)** | **35/48 (%72,92)** |

[İlk testte](../src/Kiralama.Ai/test.tsv) ücret, çizik ve aktif rezervasyon soruları düzeldi. “İki kiralama aynı gün başlayabilir mi?” reddedildi. “Otobüs biletinin fiyatı ne kadar?” ücret sınıfına gitti.

[Yeni testte](../src/Kiralama.Ai/yeni.tsv) güncel model 10 kiralama sorusunu reddetti, 3 soruya yanlış konu seçti. Örneğin “Arka farı kırdım, uygulamada bunu kime ileteceğim?” sorusu reddedildi. Altı konu dışı sorunun tamamı doğru reddedildi. Bu küçük, proje için hazırlanmış kümeler gerçek kullanıcı trafiğini temsil etmeyebilir. Ölçüm Qwen’in yanıt kalitesini değerlendirmez.

## Tekrarlanabilir deney

Yerel model için Ollama'yı açın, gerekiyorsa `ollama pull qwen3.5:4b` çalıştırın. İstemci yalnızca 127.0.0.1 üzerindeki 11434 numaralı porta bağlanır. Yönetici **Token analizi** bölümünde ilk olarak [kayıtlı deney](../src/Kiralama.Ai/deney.json) görünür. **Deneyi tekrarla** yedi soru için 14 gerçek çağrı yapar. Sonuç o oturumda görünür. İşlem durdurulursa son tamamlanmış deney korunur. Grafik listesinden giriş, çıkış, süre, tasarruf veya doğruluk seçilebilir.

```powershell
dotnet run --project tools/Olcum -c Release -- --ayar
dotnet run --project tools/Olcum -c Release -- --yerel
dotnet run -c Release --project tools/Olcum
```

İlk komut yalnızca geliştirme kümesindeki eşikleri karşılaştırır. İkinci komut iki test sonucunu ve hatalı soruları ayrı gösterir. Üçüncü komut yerel Qwen deneyini de yapar. Sonuca dosya olarak ihtiyaç duyarsanız üçüncü komutun sonuna `-- --json sonuc.json` ekleyin.

Her konunun geliştirme kümesindeki ilk sorusu önce tüm rehberle, ardından yalnızca doğru seçilmiş rehber parçasıyla çalıştırıldı. Talimat, soru, model ve üretim ayarları aynı kaldı. Sıcaklık 0, bağlam penceresi 2.048, üretim sınırı 112 token. Ollama giriş ve çıkışı sırasıyla `prompt_eval_count` ve `eval_count` ile bildirdi. Süreler uygulamanın yerel HTTP çağrısı için ölçtüğü sürelerdir.

| Ölçüm | Tüm rehber | Seçilen kaynak |
| --- | ---: | ---: |
| Giriş tokenı | 2.941 | 838 |
| Çıkış tokenı | 289 | 318 |
| Toplam token | 3.230 | 1.156 |
| Ortalama süre | 1.522 ms | 1.528 ms |

**Girişte %71,51, toplamda %64,21 azalma** ölçüldü. Çıkış 29 token arttı. Süre yaklaşık aynı kaldı. Önbellek, çağrı sırası, donanım ve üretim uzunluğu süreyi etkileyebilir. Bu tek deneme hız artışı veya parasal kazanç göstermez. İlk günkü altı soru ve tek çıkış tokenı sınırıyla ölçülen %73,47 farklı bir deneydir.

Görseller önceki sürümden alınmıştır. Güncel doğruluk kartı yeni testi gösterir. Karşılaştırma grafiğinde ve [PDF çıktısında](Token-Analizi.pdf) her iki küme yer alır. Kayıtlı Qwen ölçümü korunmuştur.

![Giriş tokenı karşılaştırması](gorseller/analiz0.png)
![Toplam tüketim ve giriş tasarrufu](gorseller/analiz3.png)
