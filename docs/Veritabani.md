# Kiralama verileri

MySQL 8 üzerinde ayrı bir `arac_kiralama` şeması kullanılır. Mevcut site parolaları ve rol kayıtları burada tutulmaz. Doğrulanmış hesap kimliği için müşteriler tablosunda tekil bir alan vardır. Ortak hesapla bağlantı mantıksaldır. Site tablolarını değiştiren bir dış anahtar yoktur.

```mermaid
erDiagram
    musteriler ||--o{ rezervasyonlar : yapar
    araclar ||--o{ rezervasyonlar : atanir
    rezervasyonlar ||--o{ rezervasyon_hizmetleri : icerir
    ek_hizmetler ||--o{ rezervasyon_hizmetleri : secilir
    rezervasyonlar ||--o{ kazalar : kaydedilir
    kazalar ||--o{ hasar_fotograflari : belgelenir
```

## Yerel demo

[Yerel kurulumda](Kurulum.md#yerel-kurulum) aynı yedi tabloya ek olarak [hesap şeması](../site/yerel/hesaplar.sql) uygulanır. Yerel API, giriş ve profil işlemlerinde `users` tablosunu kullanır. Profil değişince `token_version` artar ve `password_resets` tablosundaki bekleyen kayıtlar geçersiz olur. Yerel sunucu sıfırlama e-postası göndermez. Bu iki tabloyu canlı siteye eklemeyin.

## İlk kurulum ve doğrulama

Yeni bir geliştirme veritabanında `database` dizinindeki SQL dosyalarını numara sırasıyla çalıştırın. Bu betikler boş şema için tasarlandı. İlk gün sunucudaki şema oluşturuldu. Uygulamaya sunucu parolası veya veritabanı bağlantı dizesi gömülmez.

`tests/sql/Crud.sql` yalnızca yeni test verileriyle bir işlem açar. Üç günlük kiralamanın ek hizmet dahil bedeli 3.250,00 TL, silinen satır sayısı 1, geri alma sonrasındaki örnek kayıt sayısı 0 olmalıdır. Otomatik artan kimlikler geri alınmayabilir. Fotoğraf alanı için kullanılan birkaç bayt yalnızca sütun ilişkisini sınar. Gerçek dosya biçimi doğrulaması sonraki aşamadadır.

## v1.2.0 yükseltmesi

Mevcut 001–008 şeması için yedek alın ve rezervasyon yazma işlemlerine ara verin. [009_hizmet_adi.sql](../database/009_hizmet_adi.sql) betiğini çalıştırın, ardından güncel `site/rental/index.cjs` ve yönetim modülünü birlikte yayımlayın. Yeni sütun zorunlu olduğundan eski API ile rezervasyon açmayın. Yerel kurulumda `npm run kur` bu adımı otomatik uygular.

Eski satırlar o anda katalogda bulunan adla doldurulur. Daha önce değiştirilmiş bir adın eski hâli veritabanında yoksa geri getirilemez. Betiği tekrar çalıştırmak kaydedilmiş adları değiştirmez. Yeni rezervasyonlar hizmetin adını ve bedelini aynı işlemde saklar.

## Kiralama kuralları

- Kiralama aralığı alış günü dahil, iade günü hariç kabul edildi. Ek hizmet başına bir defa ücret alınır. Ücretler rezervasyon anındaki değerlerle saklanır.
- İptal kaydı korur ve aracı o tarihlerde serbest bırakır. Uygulama ve sunucu iptal koşullarını denetler.
- Fotoğraf başına başlangıç sınırı 5 MiB. API sunucusu dosyayı açarak JPEG veya PNG olarak doğrular ve ilgili kiralamanın sahibini kontrol eder.
- API, uygulamadan gelen role, fiyata veya müşteri kimliğine güvenmez. Oturumdaki hesabı doğrulayıp izinleri ve fiyatı sunucuda belirler.
- Aynı araca eşzamanlı iki istek için API bir işlem başlatır. İlgili araç satırını `SELECT ... FOR UPDATE` ile kilitler. Ardından aynı araçta `iptal_zamani IS NULL AND baslangic < yeni_bitis AND bitis > yeni_baslangic` koşulunu güncel veride kontrol eder. Boşsa rezervasyonu ve ek hizmetleri birlikte yazıp işlemi tamamlar. İki eşzamanlı istekle canlıda doğrulandı.
- Ortak hesap hizmetinde giriş, kayıt, şifre sıfırlama, profil okuma ve hesap sahibine özel güncelleme çalışıyor. [Hesap işlemleri](Hesaplar.md) kimlik ve yetki denetimlerini açıklar. [Kiralama API’si](Kiralama.md) her işlemde yetkiyi ayrıca doğrular.
