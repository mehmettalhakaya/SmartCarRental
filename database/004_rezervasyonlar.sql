USE arac_kiralama;
CREATE TABLE IF NOT EXISTS rezervasyonlar (
  id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  musteri_id BIGINT UNSIGNED NOT NULL,
  arac_id BIGINT UNSIGNED NOT NULL,
  baslangic DATE NOT NULL,
  bitis DATE NOT NULL,
  gunluk_bedel DECIMAL(12,2) NOT NULL,
  iptal_zamani TIMESTAMP NULL DEFAULT NULL,
  FOREIGN KEY (musteri_id) REFERENCES musteriler(id),
  FOREIGN KEY (arac_id) REFERENCES araclar(id),
  INDEX ix_aralik (arac_id, iptal_zamani, baslangic, bitis),
  CHECK (bitis > baslangic AND gunluk_bedel > 0)
) ENGINE=InnoDB;
