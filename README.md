# Akıllı Araç Kiralama ve Token Optimizasyon Sistemi

C# ve DevExpress WinForms ile geliştirilen bireysel nesne tabanlı programlama projesi. Hedef, aynı site hesabıyla kiralama işlemlerini yürütmek ve Türkçe soruları yanıtlarken dil modeline taşınan metni azaltmak.

[Altı günlük plan](docs/Plan.md) · [Veritabanı ve ER şeması](docs/Veritabani.md) · [Model ve deney](docs/Model.md)

## 1. gün sürümü

Giriş ekranı kullanıcı adı veya e-posta ve şifre alır. Giriş doğrulanırsa sitenin bildirdiği role göre kullanıcı veya yönetici paneli açılır. Şifremi unuttum seçeneği sitenin mevcut e-posta akışını çağırır. Bu ekrandaki dolu gönderimler gerçek siteye gider. Yalnızca kendi hesabınızı kullanın.

| Alan | Hazır | Kalan |
| --- | --- | --- |
| Hesap | Giriş, kayıt ve sıfırlama istemcisi. Giriş ve sıfırlama form olayları. Sahte HTTP yanıtlarıyla testler. | Kayıt ekranının aynı forma eklenmesi, profil düzenleme ve izinli hesapla uçtan uca doğrulama. |
| Paneller | İki DevExpress FluentDesignForm ve menü başlangıçları. | Listeleme, düzenleme, ana sayfa, profil ve asistan içerikleri. |
| Veri | MySQL 8 üzerinde yedi tablo ve altı yabancı anahtar. İşlem içinde CRUD deneyi. | Masaüstü ile kiralama tabloları arasındaki yetkili API ve eşzamanlılık testi. |
| İş kuralları | Tarih çakışması, ücret ve iptal hesabı için C# sınıfları. | Panel ve API düzeyinde iş akışı. |
| Yapay zekâ | Türkçe TF-IDF sınıflandırıcısı, bağlam seçimi ve yerel token ölçümü. | Panellere entegrasyon, bağımsız doğruluk testi ve yanıt üretimi. |

## Çalıştırma

Windows, Visual Studio 2026, .NET masaüstü geliştirme araçları, .NET 10 SDK ve DevExpress WinForms 26.1.5 kullanıldı. Kurulu DevExpress NuGet kaynağının erişilebilir olduğunu ve lisans veya deneme süresini kontrol edin. Lisans dosyaları ve yerel ayarlar repoya eklenmez.

1. `Kiralama.slnx` dosyasını Visual Studio'da açın.
2. `Kiralama.Win` projesini başlangıç projesi seçin. F5 ile çalıştırın.
3. Tasarım görünümü için `GirisFormu.cs`, `KullaniciFormu.cs` veya `YoneticiFormu.cs` seçiliyken Shift+F7 tuşlarına basın. Her formun tasarımcı ve kaynak dosyaları aynı düğüm altında gruplanır.
4. İlk ekranı çevrimdışı kontrol etmek için alanları boş bırakıp giriş yapmayı deneyin. Şifre sıfırlamayı seçtiğinizde parola alanının devre dışı kaldığını doğrulayın.

Komut satırında proje kökünden şu komutları çalıştırabilirsiniz.

```powershell
dotnet restore Kiralama.slnx
dotnet build Kiralama.slnx -c Release --no-restore
dotnet test Kiralama.slnx -c Release --no-build
dotnet run --project src/Kiralama.Win -c Release --no-build
```

Ollama yalnızca token ölçümü için gereklidir. Altı soruluk deneyde giriş sayısı 1.994 tokendan 529'a düştü. Ayrıntılar ve sınırlamalar [deney belgesinde](docs/Model.md) bulunuyor.

## Mimari

- `Kiralama.Core` tarih aralığı, rezervasyon, hesap sözleşmesi ve girdi doğrulama kurallarını kapsar.
- `Kiralama.Data` ortak sitenin HTTPS hesap istemcisini içerir. Oturum belirteci yalnızca bellekte tutulur.
- `Kiralama.Ai` eğitim ve bilgi metinlerini yerel olarak okur. Sınıf merkezlerini eğitim örneklerinden hesaplar.
- `Kiralama.Win` üç DevExpress formundan oluşur. Formlar DevExpress WinForms Form, Fluent Design Form ve LoginView tasarımcı şablonlarına dayanır.
- `tests/Kiralama.Tests` ağ veya gerçek kullanıcı gerektirmeyen testleri içerir. `tests/sql` ayrı bir veritabanı denemesidir.

Bu projede kod geliştirme, deney düzeni, testler ve belgeleme için OpenAI Codex desteği kullanıldı. Uygulamada eğitilen konu modeli ve ölçüm için kullanılan hazır Qwen modeli ayrı bileşenlerdir.
