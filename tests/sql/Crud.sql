USE arac_kiralama;
START TRANSACTION;
INSERT INTO musteriler(site_kullanici_id) VALUES(2147483647);
SET @m=LAST_INSERT_ID();
INSERT INTO araclar(plaka, marka, model, gunluk_bedel) VALUES('TEST01','Test','Ornek',900.00);
SET @a=LAST_INSERT_ID();
UPDATE araclar SET gunluk_bedel=1000 WHERE id=@a;
INSERT INTO rezervasyonlar(musteri_id,arac_id,baslangic,bitis,gunluk_bedel)
SELECT @m,id,'2030-01-01','2030-01-04',gunluk_bedel FROM araclar WHERE id=@a;
SET @r=LAST_INSERT_ID();
INSERT INTO ek_hizmetler(ad,bedel) VALUES('Test hizmeti',250);
SET @h=LAST_INSERT_ID();
INSERT INTO rezervasyon_hizmetleri (rezervasyon_id,hizmet_id,bedel,hizmet_adi) VALUES(@r,@h,250,'Test hizmeti');
INSERT INTO kazalar(rezervasyon_id,olay_zamani_utc,aciklama) VALUES(@r,'2030-01-02 12:00:00','Test');
SET @k=LAST_INSERT_ID();
INSERT INTO hasar_fotograflari(kaza_id,tur,icerik) VALUES(@k,'image/jpeg',X'FFD8FFD9');
SELECT DATEDIFF(r.bitis,r.baslangic)*r.gunluk_bedel+h.bedel AS toplam
FROM rezervasyonlar r JOIN rezervasyon_hizmetleri h ON r.id=h.rezervasyon_id WHERE r.id=@r;
DELETE FROM hasar_fotograflari WHERE kaza_id=@k;
SELECT ROW_COUNT() AS silinen;
ROLLBACK;
SELECT (SELECT COUNT(*) FROM araclar WHERE id=@a)+(SELECT COUNT(*) FROM musteriler WHERE id=@m)
 + (SELECT COUNT(*) FROM rezervasyonlar WHERE id=@r)+(SELECT COUNT(*) FROM ek_hizmetler WHERE id=@h)
 + (SELECT COUNT(*) FROM rezervasyon_hizmetleri WHERE rezervasyon_id=@r)
 + (SELECT COUNT(*) FROM kazalar WHERE id=@k)+(SELECT COUNT(*) FROM hasar_fotograflari WHERE kaza_id=@k) AS kalan;
