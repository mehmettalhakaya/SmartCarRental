USE arac_kiralama;
-- Eski kurulumlarda daha önce kaydedilmeyen ad için mevcut katalog değerini kullan.
SET @ekle = IF(EXISTS(
  SELECT 1 FROM information_schema.columns
  WHERE table_schema = DATABASE() AND table_name = 'rezervasyon_hizmetleri'
    AND column_name = 'hizmet_adi'
), 'DO 0', 'ALTER TABLE rezervasyon_hizmetleri ADD hizmet_adi VARCHAR(100) NULL');
PREPARE komut FROM @ekle;
EXECUTE komut;
DEALLOCATE PREPARE komut;

UPDATE rezervasyon_hizmetleri rh JOIN ek_hizmetler e ON e.id = rh.hizmet_id
SET rh.hizmet_adi = e.ad WHERE rh.hizmet_adi IS NULL;

SET @zorunlu = IF(EXISTS(
  SELECT 1 FROM information_schema.columns
  WHERE table_schema = DATABASE() AND table_name = 'rezervasyon_hizmetleri'
    AND column_name = 'hizmet_adi' AND is_nullable = 'YES'
), 'ALTER TABLE rezervasyon_hizmetleri MODIFY hizmet_adi VARCHAR(100) NOT NULL', 'DO 0');
PREPARE komut FROM @zorunlu;
EXECUTE komut;
DEALLOCATE PREPARE komut;
