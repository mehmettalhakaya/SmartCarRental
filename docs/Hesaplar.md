# Ortak hesaplar · 2. gün

## Ekranlar

**Giriş** için mtkaya.me kullanıcı adınızı veya e-postanızı ve mevcut şifrenizi yazın. Şifre kutusunun sağındaki göz simgesi şifreyi gösterir veya gizler. Site oturumu doğruladıktan sonra rolünüze uygun panel açılır.

![Giriş](Giris.png)

**Kayıt ol** düğmesi aynı formdaki e-posta ve şifre tekrarı alanlarını açar. Kullanıcı adı 3–50 karakter olabilir. İngilizce harf, rakam ve alt çizgi kullanılır. Şifre en az sekiz karakter olmalıdır. Yeni hesap sitenin kayıt hizmetinde oluşturulur. Sonraki girişte aynı bilgileri iki tarafta da kullanabilirsiniz.

![Ortak kayıt](Kayit.png)

**Şifremi unuttum** seçiliyken sadece kullanıcı adınızı veya e-postanızı girip **Bağlantı al** düğmesine basın. Kayıtlı adreslere mtkaya.me üzerinden tek kullanımlık bağlantı gider. Şifre, e-postadaki bağlantıyla sitenin kendi sayfasında yenilenir. Yeni istek önceki kullanılmamış bağlantıyı kapatır. Bağlantı bir saat geçerlidir.

![Sıfırlama isteği](Sifirlama.png)

**Hesap ayarları** iki panelde aynı DevExpress kullanıcı denetimini kullanır. Kullanıcı adı veya e-posta değişikliği için mevcut şifrenizi girin. Parolayı değiştirmek için **Şifremi değiştir** seçeneğini işaretleyin. Kaydetmeden önce e-posta adresini dikkatle kontrol edin. Bu sürüm yeni adresin mülkiyetini ayrıca doğrulamaz. Kaydetme başarılı olunca site ve uygulamadaki önceki oturumlar kapanır. Yeni bilgilerle tekrar giriş yapın.

![Kullanıcı ayarları, temsili veriler](KullaniciProfili.png)

![Yönetici ayarları, temsili veriler](YoneticiProfili.png)

## Nasıl çalışıyor?

| İşlem | HTTPS yolu | Davranış |
| --- | --- | --- |
| Giriş | POST /api/login | Kullanıcı adı veya e-posta ile oturum alır. |
| Kayıt | POST /api/register | Site hesabını normal kullanıcı rolüyle oluşturur. |
| Sıfırlama | POST /api/forgot-password | Aynı genel yanıtı verir. Gönderici noreply@mtkaya.me olarak ayarlandı. |
| Profil okuma | GET /api/me | Oturumdaki hesabın kimliğini ve rolünü doğrular. |
| Profil düzenleme | PATCH /api/me | Kullanıcı adı, e-posta, mevcut parola ve isteğe bağlı yeni parolayı kabul eder. |

Masaüstü yalnızca sitenin HTTPS hizmetiyle iletişim kurar. Oturum belirteci her isteğin kendi başlığında taşınır. İstemci profil güncelleme isteğinde rol veya kullanıcı kimliği göndermez. Sunucu kimliği oturumdan alır ve mevcut parolayı doğrular. Profil kaydı ve bekleyen sıfırlama bağlantılarının iptali tek veritabanı işleminde yapılır.

Bu davranışları tasarlarken [OWASP kimlik doğrulama](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html) ve [şifre sıfırlama](https://cheatsheetseries.owasp.org/cheatsheets/Forgot_Password_Cheat_Sheet.html) rehberlerindeki yeniden doğrulama, tek kullanımlık bağlantı ve genel yanıt ilkelerinden yararlanıldı.

## Kaynaklar ve tekrar deneme

- `src/Kiralama.Win` altında üç form ve ortak `ProfilAyarlari` kullanıcı denetimi bulunur. DevExpress kontrolleri Visual Studio tasarımcısında düzenlenebilir.
- `src/Kiralama.Core` hesap ve profil sözleşmelerini, `src/Kiralama.Data` sitenin HTTP istemcisini içerir.
- `site/smartcar-profile.cjs` mevcut Express uygulamasında çalışan yeni işlem kodudur. `site/integrate.cjs` beklenen önceki site sürümüne yönelik tek seferlik kaynak dönüşümüdür. Güncel sunucuya tekrar uygulanmaz. Sitenin tamamı ve özel ayarları bu depoda tutulmaz. İleride site sürümü yenilenirken bu değişiklikler de taşınmalıdır.
- Depo kökünden `dotnet test Kiralama.slnx` ve `node --test site/profile.test.cjs` komutlarıyla çevrimdışı testleri çalıştırın. Sunucu testleri Node.js 24 ile denendi. Masaüstünü çalıştırmak için Node.js gerekmez.

## İlk doğrulama

İki geçici kullanıcıyla masaüstü istemcisinden site API’sine ve site API’sinden masaüstü istemcisine giriş test edildi. Profil adı, e-posta ve şifre değiştirildi. Eski oturum reddedildi. İki test kaydı da kaldırıldı. Yönetici görünümü temsili profille doğrulandı. Gerçek yönetici bilgileri kullanılmadı.

Şifre sıfırlama için izinli bir hesaba tek bir istek gönderildi. Site hizmetinin başarılı yanıtı ve geçerli bağlantı kaydı doğrulandı. Alıcının parolası değiştirilmedi. Kişisel adresler, parolalar ve sıfırlama bağlantıları bu belgede yer almaz.

## Sıfırlama e-postası

[Masaüstü önizlemesi](SifreEpostasi.png) · [Telefon önizlemesi](SifreEpostasiMobil.png)

Gönderici ve sıfırlama süresi değişmedi. HTML ve düz metin aynı bağlantıyı taşır. Anahtar çizimi herkese aynı sabit adresten sunulur. Görsel kapalı olsa da işlem düğmesi ve süre bilgisi metin olarak okunabilir.

Site yeniden yayımlanırken `site/smartcar-reset-mail.cjs` dosyasını uygulama köküne, `site/public/mtk-key.png` dosyasını sitenin public klasörüne dahil edin. Önceki hesap entegrasyonunu içeren sunucu kaynağı için `site/integrate-reset-mail.cjs` yalnızca bilinen eski mesaj gövdesini değiştirir. Güncel kaynakta tekrar değişiklik yapmaz. Çevrimdışı testler için depo kökünde `node --test site/profile.test.cjs site/reset-mail.test.cjs` çalıştırın.
