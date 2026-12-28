# Windows x64 üzerinde çalıştırma

İki paket de uygulamayı ve .NET 10 çalışma zamanını içerir. Yalnızca birini indirin. Hesap ve kiralama işlemleri için internet bağlantısı gerekir.

## Kurulumsuz ZIP

1. [SmartCarRental-Windows-x64.zip](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest/download/SmartCarRental-Windows-x64.zip) dosyasını indirin. GitHub’ın eklediği **Source code** arşivlerinde çalıştırılabilir uygulama bulunmaz.
2. ZIP’e sağ tıklayıp **Tümünü ayıkla** seçeneğini kullanın. Yazma izniniz olan boş bir klasör seçin.
3. Çıkardığınız klasörde **Kiralama.Win.exe** dosyasını açın. DLL dosyalarını ve alt klasörleri birlikte tutun.
4. Güncellemek için uygulamayı kapatıp yeni sürümü ayrı bir klasöre çıkarın. Kaldırmak için taşınabilir klasörü silebilirsiniz.

## Kurulum yardımcısı

1. [SmartCarRental-Setup.exe](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest/download/SmartCarRental-Setup.exe) dosyasını çalıştırın. Paket imzasızdır. Dosyanın SHA-256 değerini [sürüm sayfasındaki](https://github.com/mehmettalhakaya/SmartCarRental/releases/latest) değerle karşılaştırabilirsiniz.
2. **Sonraki** ile ilerleyin. Varsayılan dizin `%LOCALAPPDATA%\Programs\SmartCarRental` olup yaklaşık 350 MB boş alan gerekir.
3. **Kur** ve **Bitti** adımlarından sonra Başlat menüsünde **SmartCarRental** arayın.
4. Kaldırmak için Windows **Ayarlar → Uygulamalar → Yüklü uygulamalar** ekranını kullanın.

| Başlangıç | Tamamlama |
| --- | --- |
| ![Kurulum ekranı](gorseller/screen6.png) | ![Kurulumun son adımı](gorseller/screen20.png) |

## İlk kullanım

[mtkaya.me](https://mtkaya.me) hesabınızla giriş yapın veya **Kayıt ol** seçeneğini kullanın. Yeni hesap müşteri olarak açılır. Yönetici paneline yalnızca sunucuda yönetici yetkisi bulunan hesaplar erişir.

Hızlı yanıt için ek model gerekmez. **Qwen ile açıkla** ve **Deneyi tekrarla** için Ollama’yı çalıştırın ve `ollama pull qwen3.5:4b` komutuyla modeli indirin. Yönetici **Token analizi → PDF kaydet** ile yeni model çağrısı yapmadan [örnek PDF](Token-Analizi.pdf) üretebilir.

## Kaynak kodundan paket oluşturma

Visual Studio 2026, .NET 10 SDK, DevExpress WinForms 26.1.5, PowerShell 7 ve Türkçe dil dosyasını içeren Inno Setup 6.7.3 kullanıldı. Depo kökünde kurulu derleyicinin yolunu verin.

```powershell
pwsh -File ./setup/Paketle.ps1 -Iscc 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'
```

Betik her derlemede ayrı bir yayın klasörü açar. Aynı klasörden `artifacts/SmartCarRental-Setup.exe` ve `artifacts/SmartCarRental-Windows-x64.zip` üretir, iki dosyanın SHA-256 değerini gösterir.
