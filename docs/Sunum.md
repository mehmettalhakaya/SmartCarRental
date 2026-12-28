# Canlı sunum ve demo akışı

[25 teknik soruyu](Savunma.md) açın. Prova sırasında bir kişi soruyu okusun, diğeri dosyada ilgili kodu göstererek yanıtlasın. Tek başınıza çalışıyorsanız örnek yanıtı kapalı tutun.

Yaklaşık beş dakika ayırın. Sunumdan önce uygulamayı açın, kendi deneme hesaplarınızı kullanın ve Ollama'da qwen3.5:4b modelinin hazır olduğunu kontrol edin. Ekranda parola veya oturum belirteci göstermeyin. Gerçek veriyi etkileyecek işlemleri yalnızca ayrılmış deneme kayıtlarında yapın.

## 1. İlk 45 saniye için giriş ve amaç

“Bir müşteri aracı hangi tarihlerde kiralayabilir, ne kadar öder ve takıldığı yerde nasıl yardım alır?” sorusuyla başlayın. Üç formu ve sitenin ortak hesabını gösterin. Yetkili oturumun hangi panelin açılacağını belirlediğini açıklayın.

## 2. Bir dakikada kiralama

Ana sayfada iki gün seçip araç arayın. Bir ek hizmeti işaretleyin. Günlük bedelin ikiyle çarpıldığını, hizmetin bir kez eklendiğini alt çubuktan gösterin. Uygun bir test kaydında rezervasyon oluşturun. Aynı tarih aralığında aracın artık görünmediğini kontrol edin. Rezervasyonlarım bölümünde iptal koşulunu ve hasar ekranını anlatın. Hasar kaydı iptali engellediği için aynı kayıt üzerinde iki işlemi arka arkaya denemeyin.

## 3. Bir dakikada sınıflar ve veritabanı

[Yedi tabloyu](Veritabani.md) açın. Rezervasyonun bir müşteriye ve bir araca bağlı olduğunu, ek hizmetlerin ara tabloda fiyatlarıyla saklandığını anlatın. İade gününün neden ikinci kiralamanın başlangıcı olabildiğini KiralamaAraligi.Cakisir üzerinden açıklayın. Yönetici oturumunda araç listesini gösterin. KiralamaOzeti ile SiteHesapServisi arasındaki arayüzü ve uygulamanın neden doğrudan MySQL'e bağlanmadığını açıklayın.

## 4. Bir dakikada asistan

Önce kullanıcı panelindeki aramadan sonra “En ucuz araç hangisi?” sorusunu Hızlı yanıt ile çalıştırın. Güncel fiyatların kaynağını ve sıfır token sayacını gösterin. Yönetici panelinde “Kaza fotoğrafı hangi formatta olmalı?” sorusunu Qwen ile açıklatın. Uygulama özetini, model açıklamasını ve rehberi ayırt edin. “Kuantum fiziği” yazarak yetersiz benzerliğin çağrıyı önlediğini gösterin.

## 5. Son 75 saniyede ölçüm ve sınırlar

Token analizi ekranında kayıtlı deney tarihini işaret edin. İki çubuğun aynı soruya gönderilen yedi kaynak ile tek kaynak olduğunu açıklayın. Girişten sonra çıkış ve tasarruf grafiklerini açın. Yedi soruda giriş %71,51, toplam %64,21 azaldı. Ortalama süre kısalmadı. 27/32 sonucu konu seçimini ölçüyor. “Otobüs biletinin fiyatı ne kadar?” sorusunun yanlış yönlendirilmesini bir hata örneği olarak açıklayın.

**PDF kaydet** ile son tamamlanan ölçümü yeni bir dosyaya alın. Yedi satırdaki giriş ve çıkış değerlerini denetleyin. Çalışan bir deney sırasında düğme devre dışı kalır.

Zaman varsa Deneyi tekrarla düğmesiyle 14 yerel çağrıyı başlatın. Ağ veya model sorunu olursa kayıtlı sonucu canlı ölçüm olarak sunmayın. Kapanışta proje için eğitilen TF-IDF sınıflandırıcısını, hazır Qwen ağırlıklarını ve geliştirmede alınan Codex yardımını ayırın.
