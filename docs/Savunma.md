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
