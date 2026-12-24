# Türkçe konu modeli ve token deneyi

## Kendi geliştirdiğimiz model

`Kiralama.Ai` kütüphanesi 6 konuya ayrılmış 48 Türkçe cümleyi gömülü veriden okur. Etiket başına sekiz örnek vardır. Her örnek için Türkçe küçük harfe çevrilmiş sözcüklerden ve üç karakterli parçalardan TF-IDF vektörü üretilir. Etiketli örneklerin normalleştirilmiş toplamı o konunun merkezidir. Yeni sorunun en yakın merkezi kosinüs benzerliği ile bulunur.

En yüksek benzerlik 0,21'in altındaysa veya ilk iki puan arasındaki fark 0,06'dan küçükse sistem açıklama ister. Bu eşikler ilk deney için seçilmiştir. Amaç yanlış bağlamı elemek ve gereksiz bir dil modeli çağrısı yapmamaktır. Eşleşme varsa `bilgi.tsv` içinden yalnızca o konu getirilir. Bu bilgi kümesi hedeflenen ürün kurallarını anlatır. Canlı müsaitlik ve hesap bilgisi üretmez.

İlk çalıştırmada ek hizmet sorusunu yanıtsız bırakan ortak “rezervasyon” sözcüğü ön işlemede ayıklandı. Ardından 12 konu örneği ve 3 bilinmeyen girdi denetimi geçti. Denetimler geliştirme sırasında görüldüğü için bağımsız başarı oranı olarak sunulamaz.

## Giriş tokenı ölçümü

Yerelde Ollama çalışırken ve `qwen3.5:4b` kurulu olduğunda depo kökünde çalıştırın.

```powershell
dotnet run --project tools/Olcum
```

Ölçüm aracı varsayılan yerel portu kullanır. Farklı bir port için sonuna `-- PORT` eklenir. Altı sabit soru için aynı talimat ve aynı model kullanılır. Önce tüm bilgi parçaları, ardından yalnızca tahmin edilen konunun metni gönderilir. Sunucunun `prompt_eval_count` değeri kaydedilir. Çıktı bir tokenla sınırlıdır.

| Konu | Tüm bilgiler | Seçilen bilgi |
| --- | ---: | ---: |
| Müsaitlik | 330 | 88 |
| Ücret | 332 | 91 |
| İptal | 333 | 89 |
| Hasar | 331 | 85 |
| Ek hizmet | 333 | 79 |
| Şifre | 335 | 97 |
| **Toplam** | **1.994** | **529** |

Bu altı soruda **1.465 giriş tokenı** tasarruf edildi. Oran (1.994 − 529) / 1.994 = **%73,47**. Soru kümesi, model veya bilgi metni değişirse sonuç da değişir. Yerel sınıflandırma LLM tokenı kullanmaz. Çalışma süresi, yanıt doğruluğu, toplam üretim maliyeti ve parasal tasarruf ölçülmedi.

Qwen'in ağırlıkları değişmedi. Eğitilen bileşen konu sınıflandırıcısıdır. Deney getirme adımının etkisini ölçer. Sonraki aşamada panel bağlantısı, veriye dayalı yanıt üretimi ve bağımsız sorularda doğruluk karşılaştırması yapılacak.
