USE arac_kiralama;
SET NAMES utf8mb4;
START TRANSACTION;
INSERT INTO araclar (plaka, marka, model, gunluk_bedel) VALUES
  ('34SCR101','Renault','Clio',1350.00),
  ('06SCR102','Fiat','Egea',1475.00),
  ('35SCR103','Toyota','Corolla',1825.50),
  ('16SCR104','Hyundai','Tucson',2375.00),
  ('07SCR105','Peugeot','3008',2450.00),
  ('34SCR106','Volkswagen','Passat',2700.00)
ON DUPLICATE KEY UPDATE id = id;
INSERT INTO ek_hizmetler (ad, bedel) VALUES
  ('Çocuk koltuğu',250.00),
  ('Ek sürücü',400.00),
  ('Navigasyon cihazı',150.00)
ON DUPLICATE KEY UPDATE id = id;
COMMIT;
