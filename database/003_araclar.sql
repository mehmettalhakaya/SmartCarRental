USE arac_kiralama;
CREATE TABLE IF NOT EXISTS araclar (
  id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
  plaka VARCHAR(15) NOT NULL UNIQUE,
  marka VARCHAR(50) NOT NULL,
  model VARCHAR(80) NOT NULL,
  gunluk_bedel DECIMAL(12,2) NOT NULL,
  CHECK (gunluk_bedel > 0),
  CHECK (TRIM(plaka) <> '' AND TRIM(marka) <> '' AND TRIM(model) <> '')
) ENGINE=InnoDB;
