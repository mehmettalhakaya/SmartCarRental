USE arac_kiralama;
CREATE TABLE IF NOT EXISTS rezervasyon_hizmetleri (
  rezervasyon_id BIGINT UNSIGNED NOT NULL,
  hizmet_id BIGINT UNSIGNED NOT NULL,
  bedel DECIMAL(12,2) NOT NULL,
  PRIMARY KEY (rezervasyon_id, hizmet_id),
  FOREIGN KEY (rezervasyon_id) REFERENCES rezervasyonlar(id),
  FOREIGN KEY (hizmet_id) REFERENCES ek_hizmetler(id),
  CHECK (bedel >= 0)
) ENGINE=InnoDB;
