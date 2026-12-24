USE arac_kiralama;
CREATE TABLE IF NOT EXISTS kazalar (
  id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  rezervasyon_id BIGINT UNSIGNED NOT NULL,
  olay_zamani_utc DATETIME NOT NULL,
  aciklama VARCHAR(2000) NOT NULL,
  FOREIGN KEY (rezervasyon_id) REFERENCES rezervasyonlar(id),
  CHECK (TRIM(aciklama) <> '')
) ENGINE=InnoDB;
