# Windows x64 üzerinde çalıştırma

İki paket de uygulamayı ve .NET 10 çalışma zamanını içerir. Yalnızca birini indirin. Ortak hesap için internet gerekir. Çevrimdışı demo için [yerel sunucuyu](#yerel-kurulum) ayrıca kurun.

## Kurulumsuz ZIP

1. [SmartCarRental-Windows-x64.zip](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest/download/SmartCarRental-Windows-x64.zip) dosyasını indirin. GitHub’ın eklediği **Source code** arşivlerinde çalıştırılabilir uygulama bulunmaz.
2. ZIP’e sağ tıklayıp **Tümünü ayıkla** seçeneğini kullanın. Yazma izniniz olan boş bir klasör seçin.
3. Çıkardığınız klasörde **Kiralama.Win.exe** dosyasını açın. DLL dosyalarını ve alt klasörleri birlikte tutun.
4. Masaüstü kısayolu isterseniz `KisayolOlustur.ps1` dosyasına sağ tıklayıp **PowerShell ile çalıştır** seçeneğini kullanın. Windows 11’de önce **Daha fazla seçenek göster** gerekebilir. Kısayol, MTK Sedan simgesini doğrudan uygulamadan alır.
5. Yeni sürümü ayrı bir klasöre çıkarırsanız veya mevcut klasörü taşırsanız betiği yeni konumda tekrar çalıştırın. Kaldırmak için taşınabilir klasörü ve oluşturduğunuz kısayolu silebilirsiniz.

## Kurulum yardımcısı

1. [SmartCarRental-Setup.exe](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest/download/SmartCarRental-Setup.exe) dosyasını çalıştırın. Paket imzasızdır. Dosyanın SHA-256 değerini [sürüm sayfasındaki](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest) değerle karşılaştırabilirsiniz.
2. **Sonraki** ile ilerleyin. Varsayılan dizin `%LOCALAPPDATA%\Programs\SmartCarRental` olup yaklaşık 350 MB boş alan gerekir. İsterseniz **Masaüstü simgesi oluşturulsun** kutusunu işaretleyin.
3. **Kur** ve **Bitti** adımlarından sonra Başlat menüsünde **SmartCarRental** arayın.
4. Kaldırmak için Windows **Ayarlar → Uygulamalar → Yüklü uygulamalar** ekranını kullanın.

| Başlangıç | Tamamlama |
| --- | --- |
| ![Kurulum ekranı](gorseller/screen6.png) | ![Kurulumun son adımı](gorseller/screen20.png) |

## İlk kullanım

[mtkaya.me](https://mtkaya.me) hesabınızla giriş yapın veya **Kayıt ol** seçeneğini kullanın. Yeni hesap müşteri olarak açılır. Yönetici paneline yalnızca sunucuda yönetici yetkisi bulunan hesaplar erişir.

Hızlı yanıt için ek model gerekmez. **Qwen ile açıkla** ve **Deneyi tekrarla** için Ollama’yı çalıştırın ve `ollama pull qwen3.5:4b` komutuyla modeli indirin. Yönetici **Token analizi → PDF kaydet** ile yeni model çağrısı yapmadan [örnek PDF](Token-Analizi.pdf) üretebilir.

## Yerel kurulum

v1.2.0 ve sonraki sürümlerin Setup ve ZIP paketleri yerel API seçimini destekler. Express sunucusu ve veritabanı pakete dahil değildir. Yerel hesaplar ve araçlar yalnızca bu bilgisayardaki veritabanında tutulur. Gerçek site parolanızı kullanmayın. **Yerel sunucu e-posta göndermez.** Şifre sıfırlama bağlantısı gizlenir ve API bu isteğe 503 döndürür.

### 1. Kaynakları ve bağımlılıkları hazırlayın

Windows x64 üzerinde Git, PowerShell 7 ve Node.js 24 gerekir. Masaüstünü kaynaktan derlemek için ayrıca .NET 10 SDK ve lisanslı DevExpress WinForms 26.1.5 paketlerine erişim gerekir. MySQL için aşağıdaki iki yoldan birini seçin. İlk indirme ve derleme internet gerektirebilir. Sonraki gösterimlerde yerel hesap ve kiralama işlemleri internet olmadan çalışır.

```powershell
git clone https://github.com/mehmettalhakaya/SmartCarRental.git
Set-Location SmartCarRental
npm ci --ignore-scripts
npm run ayar
# Yalnızca masaüstü uygulamasını kaynaktan derleyecekseniz
dotnet build Kiralama.slnx -c Release
```

Komutları depo kökünde çalıştırın. `npm run ayar`, [boş örnekteki](../yerel.env.ornek) üç parolayı rastgele üretir ve `.env` dosyasına yazar. Bu adımı ilk kurulumda bir kez yapın. Dosya varsa komut üzerine yazmaz. Dosyayı paylaşmayın ve Git’e eklemeyin.

### 2. MySQL 8.4’ü başlatın

**A · Docker Desktop** kullanıyorsanız Linux kapsayıcılarını çalıştırın ve şu komutu verin.

```powershell
docker compose up -d --wait
```

MySQL yalnızca `127.0.0.1:33078` üzerinden yayımlanır. Veriler Compose biriminde kalır. Sanallaştırma kullanılamıyorsa B yolunu seçin.

**B · Windows için MySQL Server 8.4** varsayılan `C:\Program Files\MySQL\MySQL Server 8.4` dizininde kuruluysa şu komutu çalıştırın.

```powershell
npm run mysql:windows
```

`ready for connections` mesajını bekleyin ve pencereyi açık bırakın. Betik, sistemdeki MySQL hizmetinden bağımsız bir örneği `.mysql-yerel` altında açar. İlk başlatmada parolaları MySQL bağlantı kabul etmeden önce atar. Bu klasörü paylaşmayın. A ve B aynı portu kullandığı için ikisini aynı anda çalıştırmayın.

### 3. Şemayı kurun ve API’yi çalıştırın

Windows MySQL kullanıyorsanız depo kökünde yeni bir PowerShell penceresi açın.

```powershell
npm run kur
npm start
```

`npm run kur` yedi kiralama tablosunu, yerel `users` ve `password_resets` tablolarını, altı aracı, üç ek hizmeti ve ilk yöneticiyi oluşturur. Tekrar çalıştırmak mevcut yöneticinin parolasını değiştirmez. API, `smartcar` MySQL hesabıyla bağlanır ve yalnızca `127.0.0.1:5138` üzerinde dinler. Hazır mesajından sonra bu pencereyi açık bırakın.

### 4. Masaüstünü başlatın

Depo kökünde ayrı bir PowerShell penceresinde çalıştırın.

```powershell
$env:SMARTCAR_API = 'http://127.0.0.1:5138/api/'
dotnet run --project src/Kiralama.Win -c Release --no-build
```

Hazır paketi kullanıyorsanız yukarıdaki ilk satırla adresi ayarlayın. İkinci satır yerine aynı PowerShell oturumunda ZIP’i çıkardığınız klasörden `.\Kiralama.Win.exe` çalıştırın. Varsayılan konuma kurulan Setup için `& "$env:LOCALAPPDATA\Programs\SmartCarRental\Kiralama.Win.exe"` kullanın.

Giriş ekranında **Yerel demo** yazısını kontrol edin. Bu ayar yalnızca o PowerShell penceresinden açılan uygulamaya geçer. Visual Studio zaten açıksa onun yerine yukarıdaki komutu kullanın.

1. **Yönetici** olarak `yonetici` kullanıcı adını ve kendi `.env` dosyanızdaki `SCR_ADMIN_PASSWORD` değerini kullanın. **Araçlar → Araç ekle** ile plaka, marka, model ve günlük ücret girin. Kaydedip **Hesap ayarları → Çıkış yap** seçeneğini kullanın.
2. **Kayıt ol** ile yerel müşteri oluşturun. Çıkış yapıp kullanıcı adı veya e-posta ile tekrar girin. Alış ve iade tarihlerini belirleyin, **Araç bul** ile eklediğiniz aracı seçin ve toplamı onaylayın.
3. **Rezervasyonlarım** listesini açın. Yönetici hesabına dönerek aynı kaydı **Rezervasyonlar** altında kontrol edin.

Oturumlar bir saat geçerlidir. Profil güncellemesinde veya API yeniden başladığında tekrar giriş yapın. Hızlı yanıt yerel çalışır. Qwen için Ollama ve önceden indirilmiş model gerekir.

### 5. Kapatma ve yeniden başlatma

Uygulamayı kapatın. API penceresinde **Ctrl+C** kullanın. Docker için `docker compose down` çalıştırın veya Windows MySQL penceresinde **Ctrl+C** kullanın. Yeniden başlatırken 2. adımı, `npm start` komutunu ve 4. adımı tekrarlayın.

Varsayılan siteye dönmek için masaüstü uygulamasını kapatıp aynı pencerede `Remove-Item Env:SMARTCAR_API` çalıştırın. Değişken tanımlı değilken hedef `https://mtkaya.me/api/` olur. Özel adresler HTTPS olmalıdır. HTTP yalnızca `localhost` ve `127.0.0.1` için kabul edilir. Geçersiz adres girilirse uygulama uyarı gösterip kapanır.

### Testler

Birim testleri kendi API adreslerini ve taklit HTTP istemcilerini kullanır. Aynı terminalde `SMARTCAR_API` tanımlıyken de çalışır ve canlı siteye bağlanmaz.

```powershell
dotnet build Kiralama.slnx -c Release
dotnet test Kiralama.slnx -c Release --no-build
node --test site/*.test.cjs
```

**MySQL bütünleşme testi yalnızca geçici bir kurulum içindir.** Yeni ve boş bir veri dizini veya Compose birimiyle 1–3. adımları `npm run kur` sonuna kadar uygulayın. API’yi başlatmadan ve rezervasyon yapmadan önce `npm run test:mysql` çalıştırın. [Test](../tests/rental.mysql.cjs) kendi HTTP sunucusunu açar, örnek araç ve hizmetleri kullanır ve veri yazar. Günlük kullandığınız veritabanında çalıştırmayın.

## Kaynak kodundan paket oluşturma

Visual Studio 2026, .NET 10 SDK, DevExpress WinForms 26.1.5, PowerShell 7 ve Türkçe dil dosyasını içeren Inno Setup 6.7.3 kullanıldı. Depo kökünde kurulu derleyicinin yolunu verin.

```powershell
pwsh -File ./setup/Paketle.ps1 -Iscc 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'
```

Betik her derlemede ayrı bir yayın klasörü açar. Aynı klasörden `artifacts/SmartCarRental-Setup.exe` ve `artifacts/SmartCarRental-Windows-x64.zip` üretir, iki dosyanın SHA-256 değerini gösterir. ZIP paketine ayrıca [kısayol betiğini](../setup/KisayolOlustur.ps1) ekler. Betik kısayolu kullanıcının bilgisayarında oluşturur.
