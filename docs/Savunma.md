# Teknik savunma provası

Soruyu okuyun, yanıtı açmadan önce kendi cümlelerinizle açıklayın. Her soruda koddaki karşılığını gösterin. İlk tur için 4, 8, 14, 19, 21 ve 25. soruları seçebilirsiniz.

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

KullaniciFormu bir XtraForm türüdür. İçerdiği KiralamaPaneli ise formun parçasıdır. Formun yaşam döngüsü denetimi de yönetir.

[KullaniciFormu.Designer.cs](../src/Kiralama.Win/KullaniciFormu.Designer.cs)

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

GridControl ilişkili verileri listeler. DateEdit tarihler, CheckedComboBoxEdit hizmet seçimi, ChartControl deneyler, PrintingSystem ise PDF içindir. Form tasarımları Visual Studio tasarımcısında açılır.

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

Rezervasyon iptal edildiğinde geçmiş kaybolmasın diye iptal zamanı yazılır. CRUD gösterimi için ilişkisiz bir deneme aracı ekler, okur, düzenler ve silerim. Geçmiş kaydı olan aracın silinmesini dış anahtar engeller.

[Yonetim.md](../docs/Yonetim.md)

</details>

<details>
<summary>12. Başka müşterinin kayıtları neden görünmüyor?</summary>

Sunucu oturumdan kullanıcı kimliğini bulur ve kaydı bu kimlikle sınırlar. Menü gizlemek tek başına yeterli değildir. Masaüstü MySQL parolasını bilmez. API ile HTTPS üzerinden konuşur.

[index.cjs](../site/rental/index.cjs)

</details>

<details>
<summary>13. Fotoğraf neden ayrı tutuluyor?</summary>

Kaza ile fotoğraf arasında bire çok ilişki var. Listeye her fotoğrafın ikili içeriğini taşımak gerekmiyor. Sunucuda dosya doğrulanıyor ve boyut sınırı uygulanıyor.

[008_fotograflar.sql](../database/008_fotograflar.sql)

</details>

## Yapay zekâ ve ölçüm

<details>
<summary>14. Kendi eğittiğin model hangisi?</summary>

TF-IDF sınıflandırıcısını 169 Türkçe örnekle eğittim. Yedi kiralama konusu ve bir konu dışı sınıfı var. Her sınıf için merkeze ve en yakın örneğe kosinüs benzerliklerinin ortalamasını alıyorum. Qwen 3.5 4B hazır model, ağırlıklarını değiştirmedim.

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

Konu belirlendikten sonra rehberden o konuya ait tek metin seçilir. Qwen seçeneğinde soru ve bu metin yerel modele gider. Kullanıcının kayıtlarını uygulama ayrıca alır. Fiyatı dil modeli hesaplamaz.

[AsistanYaniti.cs](../src/Kiralama.Ai/AsistanYaniti.cs)

</details>

<details>
<summary>18. Token nedir? Hızlı yanıt gerçekten ücretsiz mi?</summary>

Token modelin metni işlediği birimdir. Her sözcük bir token olmak zorunda değildir. Hızlı yanıt üretken model çağırmaz. Yine de işlemci kullanır ve güncel özet için siteye istek yapabilir.

[Ollama.cs](../src/Kiralama.Ai/Ollama.cs)

</details>

<details>
<summary>19. Tasarruf oranını tahtada hesapla.</summary>

Giriş için (2.941 − 838) / 2.941 = %71,51. Çıkış 289’dan 318’e yükseldi. Giriş ve çıkış birlikte (3.230 − 1.156) / 3.230 = %64,21 azaldı. Yedi sorudaki toplamları kullandım.

[TokenDeneyi.cs](../src/Kiralama.Ai/TokenDeneyi.cs)

</details>

<details>
<summary>20. Her yanıtta iki model çağrısı yapmıyor musun?</summary>

Hayır. Hızlı yanıt sıfır, konu eşleşen Qwen seçeneği bir çağrı yapar. Sadece Deneyi tekrarla, yedi sabit soru için ikişer çağrı yapar. Kayıtlı sonuçlar canlı sonuçlardan ayrı etiketlenir.

[TokenDeneyi.cs](../src/Kiralama.Ai/TokenDeneyi.cs)

</details>

<details>
<summary>21. Konu seçimini nasıl ölçtün ve iki testte ne sonuç aldın?</summary>

İlk testte 27/32’den (%84,38) 30/32’ye (%93,75) çıktım. Modeli sabitledikten sonra hazırlanan yeni testte önceki model 25/48 (%52,08), güncel model 35/48 (%72,92) aldı. 10 gereksiz ret ve 3 yanlış konu seçimi kaldı. Doğru konu seçimlerini ve doğru retleri saydım. Qwen yanıtlarını puanlamadım.

[İlk test](../src/Kiralama.Ai/test.tsv) ve [yeni test](../src/Kiralama.Ai/yeni.tsv)

</details>

<details>
<summary>22. Token azalınca neden hızlanmadı?</summary>

Seçili bağlamda çıktı biraz uzadı. Kayıtlı deneyde ortalama süre 1.522 ms’den 1.528 ms’ye çıktı. Sıra, donanım ve önbellek etkili olabilir. Hız iddiası için daha çok tekrara ve dengeli sıraya ihtiyaç var.

[Model.md](../docs/Model.md)

</details>

<details>
<summary>23. İnternet veya Ollama kesilirse ne çalışır?</summary>

Giriş ve güncel veriler siteye bağlıdır. Ollama çalışmıyorsa oturumdaki kullanıcı rehber yanıtı alabilir. Önceki deney görülebilir ve PDF olarak kaydedilebilir. Yeni ölçüm için yerel model gerekir.

[AsistanPaneli.cs](../src/Kiralama.Win/AsistanPaneli.cs)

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
