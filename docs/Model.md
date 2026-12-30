# Kiralama asistanı ve token deneyi

Her iki panelden **Kiralama asistanı** menüsünü açın. Ana sayfadaki arama aralığı ve araç seçimi fiyat hesabını belirler. Asistan serbest metindeki tarihleri ayrıştırmaz. Örneğin üç günlük fiyat için ana sayfada üç günlük arama yapıp “En ucuz araç hangisi?” diye sorun.

“En pahalı araç hangisi?” ve “En ucuz araç hangisi?” gibi açık karşılaştırma sorularını asistan TF-IDF sınıflandırmasından önce tanır. İki düğmede de C# güncel günlük bedelleri karşılaştırır ve eşit fiyatlı modelleri birlikte gösterir. Yönetici tüm filoyu, müşteri son aramasındaki müsait araçları ve ek hizmetler hariç dönem toplamını görür.

**Hızlı yanıt** bu sonucu sıfır tokenla gösterir. **Qwen ile açıkla** aynı hesabı ekrana getirir ve yerel modele yalnızca karşılaştırma özetini ve kısa bir açıklama talimatını gönderir. Ollama yanıt verirse açıklama ile gerçek giriş ve çıkış tokenları görünür. Ollama kapalıysa hesap ekranda kalır ve sayaç alınamadığı belirtilir. Fiyat sorgusu başarısız olursa modelden tahmin istenmez. Aşağıdaki doğruluk ölçümleri yalnızca TF-IDF modeline aittir.

Diğer sorularda düğmeler şöyle çalışır.

- **Hızlı yanıt** veya Enter, yerel konu modelini ve rehberi kullanır. Dil modeli çağrısı yapmaz.
- **Qwen ile açıkla**, soru ve seçilen tek rehber metniyle bilgisayardaki Ollama'ya bir istek gönderir. Soruya şifre veya kişisel bilgi yazmayın. Kaynak, üretilen açıklamanın altında görünür. Qwen hata yapabilir. Ollama yanıt vermezse rehber kullanılır, ölçülemeyen token sayısı sıfır sayılmaz.
- **Durdur** isteği iptal eder. Menü değişince de bekleyen istek durur. Uygulama sohbet geçmişini dosyaya kaydetmez.
- Müşteri kendi aralığındaki fiyatları, seçili hizmetleri ve kendi geçmişinin özetini görebilir. Yönetici filo, hasar ve rezervasyon özetlerini görür. Güncel veriler için site bağlantısı gerekir. Uygulama mevcut rolün okuma API'sini kullanır, sonucu C# ile hesaplar ve yanıta ekler. Ham kayıtlar, hesap bilgileri, rezervasyon geçmişi ve oturum belirteci model isteğine eklenmez. Asistan işlem yapamaz.

![Kullanıcı için hızlı fiyat yanıtı](gorseller/asistan.png)
![Örnek kayıtlar ve yerel Qwen açıklaması](gorseller/qwen.png)

## Modeli nasıl eğittik?

[Kiralama.Ai](../src/Kiralama.Ai) gömülü [eğitim kümesinden](../src/Kiralama.Ai/egitim.tsv) 249 Türkçe örnek okur. Önceki 169 örneğe her sınıftan 10 ifade eklendi. Müsaitlik, ücret, iptal, hasar, ek hizmet, şifre ve geçmiş için birer rehber metni var. Sekizinci sınıf olan `-`, konu dışı soruları tanımaya yarar.

Türkçe küçük harfe dönüştürülen sözcükler, en az dört harfli sözcüklerin ilk dört harfi ve üç karakterli parçalar TF-IDF ile ağırlıklandırılır. “TL” ve “ek” korunur. “Nereden” gibi farklı konularda sık geçen sözcükler elenir. Her sınıftaki birim vektörlerin toplamı yeniden normalleştirilerek sınıf merkezi bulunur.

Her sınıfın puanı, sorunun sınıf merkezine ve o sınıftaki en yakın örneğe kosinüs benzerliklerinin ortalamasıdır. Böylece birkaç örnekte geçen bir ifade de karara katkı sağlar. En yüksek puan 0,21’in altındaysa, ilk iki puanın farkı 0,03’ten küçükse veya konu dışı sınıfı kazanırsa uygulama açıklama ister. Bu durumda Qwen çağrılmaz.

Konu belirlenince `bilgi.tsv` içinden o sınıfın metni alınır. Bu getirme adımıyla sınırlı bağlamdan yanıt üretimi (RAG) yapılır. Eğitim uygulama içinde tekrarlanır. Qwen'in ağırlıkları değişmez.

## Geliştirme ve kontrol

Eşikler 0,21 ve 0,03 olarak korundu. [Geliştirme kümesinde](../src/Kiralama.Ai/sinama.tsv) 32/32 doğru var. İlk iki testin hataları önceden görüldü. [Kontrol kümesi](../src/Kiralama.Ai/kontrol.tsv) ilk 249 örnekli model sabitlendikten sonra hazırlandı. Sonrasında ücretle ilgili birim testi için eğitimde iki ifade düzeltildi. Kontrol puanı değişmedi. Her konu için beş soru içeriyor. [Önceki modeli](https://github.com/mehmettalhakaya/SmartCarRental/tree/e8622fa/src/Kiralama.Ai) de aynı sorularda ölçtük.

| Grup | İlk, 4 soru | İkinci, 6 soru | Kontrol, 5 soru |
| --- | ---: | ---: | ---: |
| Müsaitlik | 2 | 3 | 3 |
| Ücret | 4 | 5 | 3 |
| İptal | 4 | 6 | 4 |
| Hasar | 4 | 6 | 4 |
| Ek hizmet | 4 | 6 | 2 |
| Şifre | 4 | 5 | 5 |
| Geçmiş | 3 | 6 | 4 |
| Konu dışı | 3 | 6 | 3 |
| **Güncel** | **28/32 (%87,50)** | **43/48 (%89,58)** | **28/40 (%70,00)** |
| Önceki | 30/32 (%93,75) | 35/48 (%72,92) | 23/40 (%57,50) |

İlk kümede iki doğru kaybedildi. Kontrolde ek hizmet istekleri en zor gruptu. Konu dışı beş sorunun üçü doğru reddedildi. Bu küçük örnekler gerçek kullanıcı trafiğini temsil etmeyebilir. Qwen'in yanıt kalitesi ayrıca puanlanmadı.

## Tekrarlanabilir deney

Yerel model için Ollama'yı açın, gerekiyorsa `ollama pull qwen3.5:4b` çalıştırın. İstemci yalnızca 127.0.0.1 üzerindeki 11434 numaralı porta bağlanır. Yönetici **Token analizi** bölümünde ilk olarak [kayıtlı deney](../src/Kiralama.Ai/deney.json) görünür. **Deneyi tekrarla** 28 soru için 56 gerçek çağrı yapar. Sonuç o oturumda görünür. İşlem durdurulursa son tamamlanmış deney korunur. Grafik listesinden giriş, çıkış, süre, tasarruf veya doğruluk seçilebilir.

```powershell
dotnet run --project tools/Olcum -c Release -- --ayar
dotnet run --project tools/Olcum -c Release -- --yerel
dotnet run -c Release --project tools/Olcum
```

İlk komut yalnızca geliştirme kümesindeki eşikleri karşılaştırır. İkinci komut üç test sonucunu ve hatalı soruları ayrı gösterir. Üçüncü komut yerel Qwen deneyini de yapar. Sonuca dosya olarak ihtiyaç duyarsanız üçüncü komutun sonuna `-- --json sonuc.json` ekleyin.

Geliştirme kümesindeki yedi konunun dörder sorusu hem tüm rehberle hem de seçilmiş parçayla çalıştırıldı. Soruların yarısında önce tek parça gönderildi. Dört konu dışı soru modele gönderilmedi. Grafik ve PDF her konudaki dört sorunun toplamını verir. Talimat, soru, model ve üretim ayarları aynı kaldı. Sıcaklık 0, bağlam penceresi 2.048, üretim sınırı 112 token. Ollama giriş ve çıkışı sırasıyla `prompt_eval_count` ve `eval_count` ile bildirdi. Süreler uygulamanın yerel HTTP çağrısı için ölçtüğü sürelerdir.

| Ölçüm | Tüm rehber | Seçilen kaynak |
| --- | ---: | ---: |
| Giriş tokenı | 11.773 | 3.361 |
| Çıkış tokenı | 1.165 | 1.153 |
| Toplam token | 12.938 | 4.514 |
| Ortalama süre | 1.406 ms | 918 ms |

**Girişte %71,45, toplamda %65,11 azalma** ölçüldü. Çıkış 12 token azaldı. İlk tam rehber çağrısı modelin yüklenmesini de içerdi. Önbellek, çağrı sırası, donanım ve üretim uzunluğu süreyi etkileyebilir. Bu tek deneme hız artışı veya parasal kazanç göstermez. İlk günkü altı soru ve tek çıkış tokenı sınırıyla ölçülen %73,47 farklı bir deneydir.

Doğruluk kartı kontrol testini gösterir. Karşılaştırma grafiğinde ve [PDF çıktısında](Token-Analizi.pdf) üç küme yer alır. Kayıtlı Qwen ölçümü 28 soruluk deneye aittir.

![Giriş tokenı karşılaştırması](gorseller/analiz0.png)
![Toplam tüketim ve giriş tasarrufu](gorseller/analiz3.png)
