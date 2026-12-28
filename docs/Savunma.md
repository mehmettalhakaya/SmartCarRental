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

Rezervasyon.Toplam dışarıdan atanamaz. İptal durumunun yazıcısı sınıfa özeldir. KiralamaAraligi oluşturulurken iade tarihi alıştan sonra değilse geçersiz nesne oluşturulmaz.

[Rezervasyon.cs](../src/Kiralama.Core/Rezervasyon.cs)

</details>

<details>
<summary>3. Kalıtım ile bileşim arasındaki farkı bu projede gösterebilir misin?</summary>

KullaniciFormu bir FluentDesignForm türüdür. İçerdiği KiralamaPaneli ise formun parçasıdır. Formun yaşam döngüsü denetimi de yönetir.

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

Aralık [alış, iade) biçimindedir. İki kayıt ancak ilk alış ikinci iadeden, ikinci alış ilk iadeden önceyse kesişir. 10–12 ile 12–14 kesişmez. 10–12 ile 11–14 kesişir.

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
