# SmartCarRental kurulumu

## Uygulamayı çalıştırma

1. [SmartCarRental-Setup.exe](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest/download/SmartCarRental-Setup.exe) dosyasını indirip Windows x64 üzerinde bir kez çalıştırın. Paket kullanıcı hesabına kurulur. Ek .NET kurulumu gerekmez. Kurulum dosyası dijital olarak imzalanmamıştır.
2. **Sonraki** ile ilerleyip klasörü kontrol edin. Varsayılan yol `%LOCALAPPDATA%\Programs\SmartCarRental`. Yaklaşık 350 MB boş alan gerekir.
3. **Kur** ve **Bitti** adımlarını izleyin. Uygulamaya Başlat menüsünden de erişebilirsiniz. mtkaya.me hesabıyla giriş ve güncel veriler internet gerektirir.
4. Yerel Qwen açıklaması ve yeni deney için Ollama çalışmalı ve `qwen3.5:4b` bilgisayarda kurulu olmalıdır. Gerekirse `ollama pull qwen3.5:4b` ile modeli indirin. Kurulum paketi bu modeli içermez.
5. **Ayarlar → Uygulamalar → Yüklü uygulamalar → SmartCarRental** yolundan kaldırabilirsiniz.

## Hangi dosya açılır?

Kurulumdan sonra Başlat menüsünde **SmartCarRental** arayın. Varsayılan konuma kurduysanız Win+R ile `%LOCALAPPDATA%\Programs\SmartCarRental\Kiralama.Win.exe` yolunu da çalıştırabilirsiniz.

Kod üzerinde çalışırken Visual Studio ile `Kiralama.slnx` dosyasını açın. Çözüm Gezgini içinde `Kiralama.Win` projesine sağ tıklayıp başlangıç projesi olarak ayarlayın ve F5 tuşuna basın. `Olcum` projesi komut satırı deneyleri içindir.

## Kaynak kodundan üretim

Visual Studio 2026, .NET 10 SDK, DevExpress WinForms 26.1.5, PowerShell 7 ve Türkçe dil dosyasıyla Inno Setup 6.7.3 kullanıldı. Derleyici yolunu kurulu ISCC.exe konumuna göre uyarlayın. Proje kökünden çalıştırın.

```powershell
pwsh -File ./setup/Paketle.ps1 -Iscc 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'
```

Betik her derleme için yeni bir yayın klasörü açar. Sonuç `artifacts/SmartCarRental-Setup.exe` altındadır. Çalışma zamanı ve uygulama dosyaları pakette yer alır. Depoda kaynaklar ve kurulum betikleri tutulur.

## Son kontrol

Geçici klasöre kurulan 610 dosyanın SHA-256 değerleri yayın klasöründeki karşılıklarıyla eşleşti. Kurulumdan sonra uygulama işlemi başladı ve kaldırma işlemi tamamlandı. Bu test geliştirme bilgisayarında yapıldı. Başka bir bilgisayarın ağ, sürücü ve güvenlik ayarları farklı olabilir.

Yönetici panelinde **Token analizi → PDF kaydet** düğmesi son tamamlanan deneyi kaydeder. İşlem yeni model çağrısı yapmaz. [Örnek PDF görünümü](gorseller/pdf.png) kişisel kayıt içermez.
