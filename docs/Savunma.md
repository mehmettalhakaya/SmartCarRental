# Teknik savunma provası

Soruyu okuyun, yanıtı açmadan önce kendi cümlelerinizle açıklayın. Her soruda koddaki karşılığını gösterin. İlk tur için 4, 8, 14, 19, 21 ve 25. soruları seçebilirsiniz.

## Hangi OOP kavramı nerede kullanıldı?

| Kavram | Kodda göster | Açıklama |
| --- | --- | --- |
| Kapsülleme | [Rezervasyon.cs](../src/Kiralama.Core/Rezervasyon.cs) | Kurucu ücretleri doğrular ve toplamı hesaplar. Arayüz toplamı sonradan değiştiremez. |
| Kalıtım | [IslemPaneli.cs](../src/Kiralama.Win/IslemPaneli.cs) | KiralamaPaneli, YonetimListesi ve ProfilAyarlari ortak işlem akışını devralır. |
| Soyutlama | [IKiralamaServisi.cs](../src/Kiralama.Core/IKiralamaServisi.cs) | Panel arama ve kiralama işlemlerini arayüzden çağırır. SQL ayrıntılarını bilmez. |
| Çok biçimlilik | [Ollama.cs](../src/Kiralama.Ai/Ollama.cs) ve [AsistanTestleri.cs](../tests/Kiralama.Tests/AsistanTestleri.cs) | Aynı IDilModeli çağrısını uygulamada Ollama, testte istekleri sayan Model karşılar. |
| Bileşim | [KullaniciFormu.Designer.cs](../src/Kiralama.Win/KullaniciFormu.Designer.cs) | Form kendi KiralamaPaneli nesnesini oluşturur ve yönetir. |

[Panel sınıfları](diyagramlar/sinif.png) ve [servis arayüzleri](diyagramlar/servisler.png) üzerinden iki örnek seçip koddaki karşılıklarını gösterin.

## OOP kararları ve arayüz

<details>
<summary>1. Neden üç form var?</summary>

Giriş ekranı oturumu doğrular. Kullanıcı ve yönetici ekranları yetkiye göre ayrılır. Asistan ve profil gibi ortak alanlar XtraUserControl olduğu için aynı işi iki formda tekrar kodlamadım.

[GirisFormu.cs](../src/Kiralama.Win/GirisFormu.cs)

</details>

<details>
<summary>2. Kapsüllemeyi nerede kullandın?</summary>

Rezervasyon kurucusu araç kimliğini ve ücretleri doğrular. AracId, Aralik ve Toplam yalnızca okunur. Arayüz hesaplanan tutarı sonradan değiştiremez.

[Rezervasyon.cs](../src/Kiralama.Core/Rezervasyon.cs)

</details>

<details>
<summary>3. Kalıtım ile bileşim arasındaki farkı bu projede gösterebilir misin?</summary>

KiralamaPaneli, ProfilAyarlari ve YonetimListesi, IslemPaneli sınıfından ortak işlem akışını devralır. Bu kalıtımdır. KullaniciFormu kendi KiralamaPaneli nesnesini oluşturur ve yönetir. Bu da bileşimdir.

[IslemPaneli.cs](../src/Kiralama.Win/IslemPaneli.cs)

</details>

<details>
<summary>4. Arayüz kullanmanın somut faydası nedir?</summary>

KiralamaAsistani, IDilModeli üzerinden çağrı yapar. Üretimde Ollama, testte istekleri sayan bir taklit nesne kullanılır. Asistanın kodu değişmez. Bu, çok biçimliliğin uygulamadaki örneğidir.

[AsistanTestleri.cs](../tests/Kiralama.Tests/AsistanTestleri.cs)

</details>

<details>
<summary>5. Asenkron işlem ve iptal neden gerekli?</summary>

Model veya site yanıtını beklerken pencere kullanılabilir kalır. Durdur düğmesi CancellationToken üzerinden işlemi iptal eder. Eksik deney, tamamlanan son ölçümün yerine geçmez.

[AnalizPaneli.cs](../src/Kiralama.Win/AnalizPaneli.cs)

</details>

<details>
<summary>6. DevExpress hangi işi görüyor?</summary>

GridControl kayıtları listeler. DateEdit ile tarih, CheckedComboBoxEdit ile hizmet seçilir. PictureEdit hasar fotoğrafını, ChartControl ölçümleri gösterir. PrintingSystem PDF üretir.

[AnalizRaporu.cs](../src/Kiralama.Win/AnalizRaporu.cs)

</details>

## Veri ve iş kuralları

<details>
<summary>7. Üç günlük ücret nasıl bulunur?</summary>

28 Aralık alış, 31 Aralık iade üç gündür. Günlük 1.350 TL ve bir kez alınan 250 TL hizmet ile toplam 4.300 TL olur. C# decimal, sunucu ise kuruş üzerinden hesap yapar.

[KiralamaTalebi.cs](../src/Kiralama.Core/KiralamaTalebi.cs)

</details>

<details>
<summary>8. Aynı aracı iki kişi aynı anda seçerse ne olur?</summary>

Liste anlık görüntüdür. Sunucu aynı araca ait satırı işlem içinde FOR UPDATE ile kilitler, çakışmayı ve fiyatı yeniden denetler. İkinci talep çakışıyorsa 409 döner. Başka araçlar için ayrı kilitler kullanılabilir.

[index.cjs](../site/rental/index.cjs)

</details>

<details>
<summary>9. İade günü yeni kiralama neden mümkün?</summary>

Alış günü dahildir, iade günü hariçtir. 10–12 ile 12–14 kesişmez. 10–12 ile 11–14 kesişir. Cakisir, müşterinin aktif veya yaklaşan kiralamasıyla kesişme varsa onay ekranında uyarı verilmesini sağlar. Müşteri devam edebilir. Sunucu aynı aracın çifte kiralanmasını ayrıca engeller.

[KiralamaAraligi.cs](../src/Kiralama.Core/KiralamaAraligi.cs)

</details>

<details>
<summary>10. Ara tablo niçin var?</summary>

Bir rezervasyon birden fazla hizmet içerir, bir hizmet farklı rezervasyonlara eklenebilir. Bileşik anahtar aynı hizmeti aynı rezervasyonda iki kez engeller. O günkü hizmet bedeli saklanır.

[006_secimler.sql](../database/006_secimler.sql)

</details>

<details>
<summary>11. İptal, silme ve CRUD farkı nedir?</summary>

Araç ve ek hizmetlerde ekleme, okuma, güncelleme ve silme işlemlerini gösterebilirim. Rezervasyonda kullanılan hizmet silinemez. İptal edilen rezervasyonun geçmişi korunur ve iptal zamanı yazılır.

[smartcar-admin.cjs](../site/smartcar-admin.cjs)

</details>

<details>
<summary>12. Başka müşterinin kayıtları neden görünmüyor?</summary>

Sunucu kullanıcı kimliğini oturumdan alır ve kaydın sahibini kontrol eder. Masaüstü MySQL parolasını bilmez. API’ye canlıda HTTPS ile, yerel gösterimde yalnızca aynı bilgisayardaki adrese bağlanır.

[index.cjs](../site/rental/index.cjs)

</details>

<details>
<summary>13. Fotoğraf neden ayrı tutuluyor?</summary>

Kaza ile fotoğraf arasında bire çok ilişki var. Listede yalnızca sayı gösterilir. Yönetici düğmeye bastığında sunucu yetkiyi yeniden denetler ve ilk JPEG’i gönderir. İstemci 5 MiB sınırını uygular.

[SiteHesapServisi.Yonetim.cs](../src/Kiralama.Data/SiteHesapServisi.Yonetim.cs)

</details>

## Yapay zekâ ve ölçüm

<details>
<summary>14. Kendi eğittiğin model hangisi?</summary>

TF-IDF sınıflandırıcısını 249 Türkçe örnekle eğittim. Yedi kiralama konusu ve bir konu dışı sınıfı var. Her sınıf için merkeze ve en yakın örneğe kosinüs benzerliklerinin ortalamasını alıyorum. Qwen 3.5 4B hazır model, ağırlıklarını değiştirmedim.

[KonuModeli.cs](../src/Kiralama.Ai/KonuModeli.cs)

</details>

<details>
<summary>15. TF-IDF ve kosinüs benzerliğini açıklayabilir misin?</summary>

Bir sözcük veya üç karakterli parça örnekte sık, diğer örneklerde seyrek geçiyorsa ağırlığı artar. Normalleştirilmiş iki vektörün skaler çarpımı kosinüs benzerliğini verir. Türkçe eklerde ortak parçalar eşleşmeye yardım eder.

[TfIdf.cs](../src/Kiralama.Ai/TfIdf.cs)

</details>

<details>
<summary>16. Bir soru belirsizse ne yapıyorsun?</summary>

En yüksek puan 0,21’in altındaysa, ilk iki puanın farkı 0,03’ten küçükse veya konu dışı sınıf kazanırsa açıklama isterim. Eşikleri yalnızca sinama.tsv ile seçtim. Bu durumda Qwen çağrılmaz.

[KonuModeli.cs](../src/Kiralama.Ai/KonuModeli.cs)

</details>

<details>
<summary>17. RAG burada nasıl işliyor?</summary>

Genel sorularda konu belirlendikten sonra rehberden o konuya ait tek metin seçilir. Qwen seçeneğinde soru ve bu metin yerel modele gider. En ucuz veya en pahalı araç sorulduğunda günlük ücretleri C# karşılaştırır. Hızlı yanıt sonucu doğrudan gösterir. Qwen seçeneği ise karşılaştırma özetini yerel modele açıklatır. Hesap bilgileri ve rezervasyon geçmişi modele gönderilmez.

[AsistanYaniti.cs](../src/Kiralama.Ai/AsistanYaniti.cs)

</details>

<details>
<summary>18. Token nedir? Hızlı yanıt gerçekten ücretsiz mi?</summary>

Token modelin metni işlediği birimdir. Her sözcük bir token olmak zorunda değildir. Hızlı yanıt üretken model çağırmaz. Yine de işlemci kullanır ve güncel özet için siteye istek yapabilir.

[Ollama.cs](../src/Kiralama.Ai/Ollama.cs)

</details>

<details>
<summary>19. Tasarruf oranını tahtada hesapla.</summary>

Giriş için (11.773 − 3.361) / 11.773 = %71,45. Çıkış 1.165’ten 1.153’e düştü. Giriş ve çıkış birlikte (12.938 − 4.514) / 12.938 = %65,11 azaldı. 28 sorudaki toplamları kullandım.

[TokenDeneyi.cs](../src/Kiralama.Ai/TokenDeneyi.cs)

</details>

<details>
<summary>20. Her yanıtta iki model çağrısı yapmıyor musun?</summary>

Hayır. Hızlı yanıt sıfır, konu eşleşen Qwen seçeneği bir çağrı yapar. Sadece Deneyi tekrarla, 28 sabit soru için ikişer çağrı yapar. Kayıtlı sonuçlar canlı sonuçlardan ayrı etiketlenir.

[TokenDeneyi.cs](../src/Kiralama.Ai/TokenDeneyi.cs)

</details>

<details>
<summary>21. Konu seçimini nasıl ölçtün ve üç testte ne sonuç aldın?</summary>

İlk testte 30/32’den 28/32’ye geriledik. İkinci testte 35/48’den 43/48’e çıktık. Model sabitlendikten sonra yazılan kontrol grubunda 23/40 yerine 28/40 (%70) doğru elde ettik. Kart bu grubu gösteriyor. Konu seçimi ve doğru retler sayıldı. Qwen açıklamaları puanlanmadı.

[İlk test](../src/Kiralama.Ai/test.tsv) ve [yeni test](../src/Kiralama.Ai/yeni.tsv)

</details>

<details>
<summary>22. Token azalınca neden hızlanmadı?</summary>

Ortalama süre 1.406 ms’den 918 ms’ye indi. Çağrı sırasını dönüşümlü kullandım. İlk tam rehber isteği model yükleme süresini de içeriyor. Hız kıyası için model ısındıktan sonra birden çok tekrar gerekir.

[Model.md](../docs/Model.md)

</details>

<details>
<summary>23. İnternet veya Ollama kesilirse ne çalışır?</summary>

İnternet kesildiğinde önceden kurduğum yerel API ve MySQL ile ayrı demo hesaplarını kullanabilirim. Yerel mod e-posta göndermez. Ollama kapalıysa hızlı yanıt, kayıtlı deney ve PDF çalışır. Yeni token deneyi için Ollama gerekir.

[Kurulum.md](../docs/Kurulum.md)

</details>

<details>
<summary>24. Sonraki çalışmada neyi değiştirirdin?</summary>

Konu dışı ve çok anlamlı örnekleri artırır, yeni bir test kümesi ayırırdım. Aynı soruyu farklı sırada tekrarlayıp süre dağılımını ve üretilen cevapların kaynakla tutarlılığını ayrıca ölçerdim.

[Model.md](../docs/Model.md)

</details>

<details>
<summary>25. Kod yazarken yapay zekâ kullandın mı?</summary>

Evet. Kod, test, deney düzeni ve belgeleri hazırlarken OpenAI Codex desteği aldım. Bu geliştirme yardımını, uygulamanın içindeki TF-IDF sınıflandırıcısından ve Qwen modelinden ayrı açıklıyorum.

[README.md](../README.md)

</details>
