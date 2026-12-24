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

## İlk kurulum ve doğrulama

Yeni bir geliştirme veritabanında `database` dizinindeki SQL dosyalarını numara sırasıyla çalıştırın. Bu betikler boş şema için tasarlandı. İlk gün sunucudaki şema oluşturuldu. Uygulamaya sunucu parolası veya veritabanı bağlantı dizesi gömülmez.

`tests/sql/Crud.sql` yalnızca yeni test verileriyle bir işlem açar. Üç günlük kiralamanın ek hizmet dahil bedeli 3.250,00 TL, silinen satır sayısı 1, geri alma sonrasındaki örnek kayıt sayısı 0 olmalıdır. Otomatik artan kimlikler geri alınmayabilir. Fotoğraf alanı için kullanılan birkaç bayt yalnızca sütun ilişkisini sınar. Gerçek dosya biçimi doğrulaması sonraki aşamadadır.

## Kararlar ve kalan işler

- Kiralama aralığı alış günü dahil, iade günü hariç kabul edildi. Ek hizmet başına bir defa ücret alınır. Ücretler rezervasyon anındaki değerlerle saklanır.
- İptal kaydı korur ve aracı o tarihlerde serbest bırakır. Bu kural şimdilik C# sınıfında doğrulanıyor.
- Fotoğraf başına başlangıç sınırı 5 MiB. API sunucusu dosyayı açarak JPEG veya PNG olarak doğrulamalı ve ilgili kiralamanın yetkisini kontrol etmeli.
- API, uygulamadan gelen role, fiyata veya müşteri kimliğine güvenmemeli. Oturumdaki hesabı doğrulayıp izinleri ve fiyatı sunucuda belirlemeli.
- Aynı araca eşzamanlı iki istek için API bir işlem başlatmalı. İlgili araç satırını `SELECT ... FOR UPDATE` ile kilitlemeli. Ardından aynı araçta `iptal_zamani IS NULL AND baslangic < yeni_bitis AND bitis > yeni_baslangic` koşulunu güncel veride kontrol etmeli. Boşsa rezervasyonu ve ek hizmetleri birlikte yazıp işlemi tamamlamalı. Bu adım henüz canlı API’ye eklenmedi.
- Mevcut site giriş, kayıt, şifre sıfırlama ve profil okuma işlemlerini destekliyor. Kullanıcının kendi bilgilerini güncellemesi için hesap sahibine özel, yetki denetimli bir işlem eklenecek. Site yönetim yetkisi otomatik olarak bütün kiralama rolleri için verilmemeli.
