# Kiralama asistanı ve token deneyi

Her iki panelden **Kiralama asistanı** menüsünü açın. Ana sayfadaki arama aralığı ve araç seçimi fiyat hesabını belirler. Asistan serbest metindeki tarihleri ayrıştırmaz. Örneğin üç günlük fiyat için ana sayfada üç günlük arama yapıp “En ucuz araç hangisi?” diye sorun.

- **Hızlı yanıt** veya Enter, yerel konu modelini ve rehberi kullanır. Dil modeli çağrısı yapmaz.
- **Qwen ile açıkla**, soru ve seçilen tek rehber metniyle bilgisayardaki Ollama'ya bir istek gönderir. Soruya şifre veya kişisel bilgi yazmayın. Kaynak, üretilen açıklamanın altında görünür. Qwen hata yapabilir. Ollama yanıt vermezse rehber kullanılır, ölçülemeyen token sayısı sıfır sayılmaz.
- **Durdur** isteği iptal eder. Menü değişince de bekleyen istek durur. Uygulama sohbet geçmişini dosyaya kaydetmez.
- Müşteri kendi aralığındaki fiyatları, seçili hizmetleri ve kendi geçmişinin özetini görebilir. Yönetici filo, hasar ve rezervasyon özetlerini görür. Güncel veriler için site bağlantısı gerekir. Uygulama mevcut rolün okuma API'sini kullanır, sonucu C# ile hesaplar ve yanıta ekler. Bu kayıtlar ve oturum belirteci model isteğine eklenmez. Asistan işlem yapamaz.

![Kullanıcı için hızlı fiyat yanıtı](gorseller/asistan.png)
![Örnek kayıtlar ve yerel Qwen açıklaması](gorseller/qwen.png)

## Modeli nasıl eğittik?

[Kiralama.Ai](../src/Kiralama.Ai) gömülü `egitim.tsv` dosyasından 69 Türkçe cümle okur. Etiketler müsaitlik, ücret, iptal, hasar, ek hizmet, şifre ve geçmiştir. Türkçe küçük harfe dönüştürülen sözcükler ve üç karakterlik parçalar TF-IDF ile ağırlıklandırılır. Birim vektörlerin sınıf içindeki toplamı yeniden normalleştirilerek yedi merkez öğrenilir. Yeni sorunun bu merkezlere kosinüs benzerliği hesaplanır. En iyi puan 0,21'in altında veya ilk iki puanın farkı 0,06'nın altındaysa daha açık bir soru istenir. Bu durumda Qwen çağrılmaz.

Konu belirlenince `bilgi.tsv` içinden o sınıfın metni alınır. Bu getirme adımıyla sınırlı bağlamdan yanıt üretimi (RAG) yapılır. Eğitim uygulama içinde tekrarlanır. Qwen'in ağırlıkları değişmez.

İlk geliştirme denemesinde `sinama.tsv` içindeki 32 örnekte 23 doğru sonuç alındı. Soru kalıpları ve eğitim örnekleri bu sonuçlardan yararlanılarak değiştirildi. Bu küme artık yalnızca geliştirme ve token kıyası içindir.

Ayrı `test.tsv` kümesinde yedi konunun her birinden dörder soru ve konu dışı dört örnek bulunur. Doğru sınıflandırma veya doğru ret sayısı **27/32 (%84,38)** oldu. Bu küçük, proje için yazılmış küme kullanıcı trafiğini temsil etmeyebilir. Ölçüm, Qwen'in yanıt kalitesini değerlendirmez. “Aracı park ederken çizdim” ve “Otobüs biletinin fiyatı ne kadar?” başarısız örneklerdendir.

![Konu sınıflandırma başarısı](gorseller/analiz4.png)

## Tekrarlanabilir deney

Yerel model için Ollama'yı açın, gerekiyorsa `ollama pull qwen3.5:4b` çalıştırın. İstemci yalnızca 127.0.0.1 üzerindeki 11434 numaralı porta bağlanır. Yönetici **Token analizi** bölümünde ilk olarak [kayıtlı deney](../src/Kiralama.Ai/deney.json) görünür. **Deneyi tekrarla** yedi soru için 14 gerçek çağrı yapar. Sonuç o oturumda görünür. İşlem durdurulursa son tamamlanmış deney korunur. Grafik listesinden giriş, çıkış, süre, tasarruf veya doğruluk seçilebilir.

```powershell
dotnet run --project tools/Olcum -- --yerel
dotnet run -c Release --project tools/Olcum
```

İlk komut yalnızca konu testini çalıştırır. İkinci komut yerel Qwen deneyi de yapar. Sonuca dosya olarak ihtiyaç duyarsanız komutun sonuna `-- --json sonuc.json` ekleyin.

Her konunun geliştirme kümesindeki ilk sorusu önce tüm rehberle, ardından yalnızca doğru seçilmiş rehber parçasıyla çalıştırıldı. Talimat, soru, model ve üretim ayarları aynı kaldı. Sıcaklık 0, bağlam penceresi 2.048, üretim sınırı 112 token. Ollama giriş ve çıkışı sırasıyla `prompt_eval_count` ve `eval_count` ile bildirdi. Süreler uygulamanın yerel HTTP çağrısı için ölçtüğü sürelerdir.

| Ölçüm | Tüm rehber | Seçilen kaynak |
| --- | ---: | ---: |
| Giriş tokenı | 2.941 | 838 |
| Çıkış tokenı | 289 | 318 |
| Toplam token | 3.230 | 1.156 |
| Ortalama süre | 1.522 ms | 1.528 ms |

**Girişte %71,51, toplamda %64,21 azalma** ölçüldü. Çıkış 29 token arttı. Süre yaklaşık aynı kaldı. Önbellek, çağrı sırası, donanım ve üretim uzunluğu süreyi etkileyebilir. Bu tek deneme hız artışı veya parasal kazanç göstermez. İlk günkü altı soru ve tek çıkış tokenı sınırıyla ölçülen %73,47 farklı bir deneydir.

![Giriş tokenı karşılaştırması](gorseller/analiz0.png)
![Toplam tüketim ve giriş tasarrufu](gorseller/analiz3.png)
