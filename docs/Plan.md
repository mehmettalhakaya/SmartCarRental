# Dönem planı

Aşağıdaki tarihler 2026 güz dönemi için hedeflenen çalışma aralıklarıdır. [GitHub geçmişi](https://github.com/mehmettalhakaya/SmartCarRental/commits/main/) fiilî kod değişikliklerini gösterir. Depodaki ilk commit 24 Aralık 2026 tarihindedir.

| İş paketi | Planlanan aralık | Çıktı |
| --- | --- | --- |
| Kapsam ve veri modeli | 20 Ekim – 16 Kasım | [Sınıflar ve hizmet sözleşmeleri](diyagramlar/sinif.png), [tablo ilişkileri](Veritabani.md) |
| Ortak hesap | 3 – 16 Kasım | [Giriş, kayıt, şifre kurtarma ve profil](Hesaplar.md) |
| Filo yönetimi | 17 Kasım – 14 Aralık | [Araç işlemleri ve yönetim listeleri](Yonetim.md) |
| Kiralama ve hasar | 1 – 25 Aralık | [Tarih çakışması, fiyat hesabı, iptal ve hasar](Kiralama.md) |
| Asistan ve ölçüm | 15 – 25 Aralık | [Konu testi ve karşılaştırmalı deney](Model.md) |
| Test ve teslim | 26 – 28 Aralık | [Windows paketleri](Kurulum.md), [canlı demo](Sunum.md) ve [proje raporu](SmartCarRental-Rapor.pdf) |

## İncelenen kiralama örnekleri

- [Avis](https://www.avis.com.tr/nasil-rezervasyon-yaparsin) üzerinden tarih aralığıyla araç arama ve ek hizmet seçimi incelendi.
- [Enterprise](https://www.enterprise.com.tr/sikca-sorulan-sorular) iptal ve güvence seçenekleri için örnek alındı.
- [SIXT](https://www.sixt.com/help-center/articles/how-do-i-report-damage-that-was-already-there-at-pickup/) fotoğraflı hasar kaydının tasarımında referans oldu.

Projedeki ücret ve iptal kuralları [kiralama rehberinde](Kiralama.md) açıklanır.
