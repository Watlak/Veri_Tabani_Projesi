
USE otel_db;
SET NAMES utf8mb4;
SET SESSION sql_mode = 'STRICT_TRANS_TABLES,ONLY_FULL_GROUP_BY,NO_ENGINE_SUBSTITUTION,ERROR_FOR_DIVISION_BY_ZERO';

DELIMITER $$

CREATE FUNCTION fn_OdaUcreti(p_OdaTipiID INT, p_Giris DATE, p_Cikis DATE)
RETURNS DECIMAL(10,2) READS SQL DATA
BEGIN
  DECLARE v_gun DATE DEFAULT p_Giris;
  DECLARE v_toplam DECIMAL(10,2) DEFAULT 0;
  WHILE v_gun < p_Cikis DO
    SET v_toplam = v_toplam + COALESCE(
      (SELECT GecelikFiyat FROM SezonFiyati
        WHERE OdaTipiID = p_OdaTipiID AND v_gun BETWEEN BaslangicTarihi AND BitisTarihi),
      (SELECT TabanFiyat FROM OdaTipi WHERE OdaTipiID = p_OdaTipiID));
    SET v_gun = v_gun + INTERVAL 1 DAY;
  END WHILE;
  RETURN v_toplam;
END$$

CREATE FUNCTION fn_KonaklamaToplam(p_KonaklamaID INT)
RETURNS DECIMAL(10,2) READS SQL DATA
BEGIN
  RETURN
    (SELECT fn_OdaUcreti(o.OdaTipiID, r.GirisTarihi, r.CikisTarihi)
       FROM Konaklama k
       JOIN Rezervasyon r ON r.RezervasyonID = k.RezervasyonID
       JOIN Oda o ON o.OdaID = r.OdaID
      WHERE k.KonaklamaID = p_KonaklamaID)
    + (SELECT COALESCE(SUM(Adet * UygulananBirimFiyat), 0)
         FROM KonaklamaHizmeti WHERE KonaklamaID = p_KonaklamaID);
END$$

CREATE TRIGGER trg_rez_cakisma_bi BEFORE INSERT ON Rezervasyon
FOR EACH ROW
BEGIN
  DECLARE v_kapasite TINYINT;
  DECLARE v_cakisan INT;
  IF NEW.Durum <> 'iptal' THEN
    SELECT t.Kapasite INTO v_kapasite
      FROM Oda o JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
     WHERE o.OdaID = NEW.OdaID FOR UPDATE;
    IF NEW.KisiSayisi > v_kapasite THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Kisi sayisi oda kapasitesini asiyor';
    END IF;
    SELECT COUNT(*) INTO v_cakisan
      FROM Rezervasyon r
     WHERE r.OdaID = NEW.OdaID AND r.Durum <> 'iptal'
       AND NEW.GirisTarihi < r.CikisTarihi AND NEW.CikisTarihi > r.GirisTarihi
       FOR SHARE;
    IF v_cakisan > 0 THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Bu oda secilen tarihlerde zaten rezerve edilmis';
    END IF;
  END IF;
END$$

CREATE TRIGGER trg_rez_cakisma_bu BEFORE UPDATE ON Rezervasyon
FOR EACH ROW
BEGIN
  DECLARE v_kapasite TINYINT;
  DECLARE v_cakisan INT;
  IF NEW.Durum <> 'iptal' THEN
    SELECT t.Kapasite INTO v_kapasite
      FROM Oda o JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
     WHERE o.OdaID = NEW.OdaID FOR UPDATE;
    IF NEW.KisiSayisi > v_kapasite THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Kisi sayisi oda kapasitesini asiyor';
    END IF;
    SELECT COUNT(*) INTO v_cakisan
      FROM Rezervasyon r
     WHERE r.OdaID = NEW.OdaID AND r.Durum <> 'iptal'
       AND NEW.GirisTarihi < r.CikisTarihi AND NEW.CikisTarihi > r.GirisTarihi
                   AND r.RezervasyonID <> OLD.RezervasyonID
       FOR SHARE;
    IF v_cakisan > 0 THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Bu oda secilen tarihlerde zaten rezerve edilmis';
    END IF;
  END IF;
END$$

CREATE TRIGGER trg_sezon_cakisma_bi BEFORE INSERT ON SezonFiyati
FOR EACH ROW
BEGIN
  IF EXISTS (SELECT 1 FROM SezonFiyati
              WHERE OdaTipiID = NEW.OdaTipiID
                AND NEW.BaslangicTarihi <= BitisTarihi AND NEW.BitisTarihi >= BaslangicTarihi) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Bu oda tipi icin sezon tarihleri cakisiyor';
  END IF;
END$$

CREATE TRIGGER trg_sezon_cakisma_bu BEFORE UPDATE ON SezonFiyati
FOR EACH ROW
BEGIN
  IF EXISTS (SELECT 1 FROM SezonFiyati
              WHERE OdaTipiID = NEW.OdaTipiID AND SezonFiyatiID <> OLD.SezonFiyatiID
                AND NEW.BaslangicTarihi <= BitisTarihi AND NEW.BitisTarihi >= BaslangicTarihi) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Bu oda tipi icin sezon tarihleri cakisiyor';
  END IF;
END$$

CREATE TRIGGER trg_checkin_oda_dolu AFTER INSERT ON Konaklama
FOR EACH ROW
BEGIN
  IF NEW.CheckOutZamani IS NULL THEN
    UPDATE Oda SET Durum = 'dolu'
     WHERE OdaID = (SELECT OdaID FROM Rezervasyon WHERE RezervasyonID = NEW.RezervasyonID);
  END IF;
END$$

CREATE TRIGGER trg_checkout_oda_temizlikte AFTER UPDATE ON Konaklama
FOR EACH ROW
BEGIN
  IF OLD.CheckOutZamani IS NULL AND NEW.CheckOutZamani IS NOT NULL THEN
    UPDATE Oda SET Durum = 'temizlikte'
     WHERE OdaID = (SELECT OdaID FROM Rezervasyon WHERE RezervasyonID = NEW.RezervasyonID);
  END IF;
END$$

CREATE TRIGGER trg_temizlik_ekle AFTER INSERT ON TemizlikKaydi
FOR EACH ROW
BEGIN
  IF NEW.Durum = 'tamamlandi' THEN
    UPDATE Oda SET Durum = 'bos' WHERE OdaID = NEW.OdaID AND Durum = 'temizlikte';
  END IF;
END$$

CREATE TRIGGER trg_temizlik_guncelle AFTER UPDATE ON TemizlikKaydi
FOR EACH ROW
BEGIN
  IF NEW.Durum = 'tamamlandi' AND OLD.Durum <> 'tamamlandi' THEN
    UPDATE Oda SET Durum = 'bos' WHERE OdaID = NEW.OdaID AND Durum = 'temizlikte';
  END IF;
END$$

CREATE TRIGGER trg_rez_log_ai AFTER INSERT ON Rezervasyon
FOR EACH ROW
  INSERT INTO IslemLog (KullaniciID, TabloAdi, KayitID, IslemTipi, EskiDeger, YeniDeger)
  VALUES (@app_kullanici_id, 'Rezervasyon', NEW.RezervasyonID, 'INSERT',
          NULL,
          JSON_OBJECT('MisafirID', NEW.MisafirID, 'OdaID', NEW.OdaID, 'GirisTarihi', NEW.GirisTarihi, 'CikisTarihi', NEW.CikisTarihi, 'KisiSayisi', NEW.KisiSayisi, 'Durum', NEW.Durum))$$

CREATE TRIGGER trg_rez_log_au AFTER UPDATE ON Rezervasyon
FOR EACH ROW
  INSERT INTO IslemLog (KullaniciID, TabloAdi, KayitID, IslemTipi, EskiDeger, YeniDeger)
  VALUES (@app_kullanici_id, 'Rezervasyon', NEW.RezervasyonID, 'UPDATE',
          JSON_OBJECT('MisafirID', OLD.MisafirID, 'OdaID', OLD.OdaID, 'GirisTarihi', OLD.GirisTarihi, 'CikisTarihi', OLD.CikisTarihi, 'KisiSayisi', OLD.KisiSayisi, 'Durum', OLD.Durum),
          JSON_OBJECT('MisafirID', NEW.MisafirID, 'OdaID', NEW.OdaID, 'GirisTarihi', NEW.GirisTarihi, 'CikisTarihi', NEW.CikisTarihi, 'KisiSayisi', NEW.KisiSayisi, 'Durum', NEW.Durum))$$

CREATE TRIGGER trg_rez_log_ad AFTER DELETE ON Rezervasyon
FOR EACH ROW
  INSERT INTO IslemLog (KullaniciID, TabloAdi, KayitID, IslemTipi, EskiDeger, YeniDeger)
  VALUES (@app_kullanici_id, 'Rezervasyon', OLD.RezervasyonID, 'DELETE',
          JSON_OBJECT('MisafirID', OLD.MisafirID, 'OdaID', OLD.OdaID, 'GirisTarihi', OLD.GirisTarihi, 'CikisTarihi', OLD.CikisTarihi, 'KisiSayisi', OLD.KisiSayisi, 'Durum', OLD.Durum),
          NULL)$$

CREATE TRIGGER trg_odeme_log_ai AFTER INSERT ON Odeme
FOR EACH ROW
  INSERT INTO IslemLog (KullaniciID, TabloAdi, KayitID, IslemTipi, EskiDeger, YeniDeger)
  VALUES (@app_kullanici_id, 'Odeme', NEW.OdemeID, 'INSERT',
          NULL,
          JSON_OBJECT('KonaklamaID', NEW.KonaklamaID, 'AlanKullaniciID', NEW.AlanKullaniciID, 'Tutar', NEW.Tutar, 'OdemeYontemi', NEW.OdemeYontemi, 'OdemeTarihi', NEW.OdemeTarihi))$$

CREATE TRIGGER trg_odeme_log_au AFTER UPDATE ON Odeme
FOR EACH ROW
  INSERT INTO IslemLog (KullaniciID, TabloAdi, KayitID, IslemTipi, EskiDeger, YeniDeger)
  VALUES (@app_kullanici_id, 'Odeme', NEW.OdemeID, 'UPDATE',
          JSON_OBJECT('KonaklamaID', OLD.KonaklamaID, 'AlanKullaniciID', OLD.AlanKullaniciID, 'Tutar', OLD.Tutar, 'OdemeYontemi', OLD.OdemeYontemi, 'OdemeTarihi', OLD.OdemeTarihi),
          JSON_OBJECT('KonaklamaID', NEW.KonaklamaID, 'AlanKullaniciID', NEW.AlanKullaniciID, 'Tutar', NEW.Tutar, 'OdemeYontemi', NEW.OdemeYontemi, 'OdemeTarihi', NEW.OdemeTarihi))$$

CREATE TRIGGER trg_odeme_log_ad AFTER DELETE ON Odeme
FOR EACH ROW
  INSERT INTO IslemLog (KullaniciID, TabloAdi, KayitID, IslemTipi, EskiDeger, YeniDeger)
  VALUES (@app_kullanici_id, 'Odeme', OLD.OdemeID, 'DELETE',
          JSON_OBJECT('KonaklamaID', OLD.KonaklamaID, 'AlanKullaniciID', OLD.AlanKullaniciID, 'Tutar', OLD.Tutar, 'OdemeYontemi', OLD.OdemeYontemi, 'OdemeTarihi', OLD.OdemeTarihi),
          NULL)$$

CREATE PROCEDURE sp_BosOdalariListele(IN p_Giris DATE, IN p_Cikis DATE, IN p_OdaTipiID INT)
BEGIN
  IF p_Giris IS NULL OR p_Cikis IS NULL OR p_Cikis <= p_Giris THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Gecersiz tarih araligi';
  END IF;
  SELECT o.OdaID, o.OdaNo, o.Kat, t.TipAdi, t.Kapasite,
         fn_OdaUcreti(t.OdaTipiID, p_Giris, p_Cikis) AS ToplamUcret
    FROM Oda o
    JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
   WHERE (p_OdaTipiID IS NULL OR o.OdaTipiID = p_OdaTipiID)
     AND o.Durum <> 'bakimda'
     AND NOT EXISTS (SELECT 1 FROM Rezervasyon r
                      WHERE r.OdaID = o.OdaID AND r.Durum <> 'iptal'
                        AND p_Giris < r.CikisTarihi AND p_Cikis > r.GirisTarihi)
   ORDER BY o.OdaNo;
END$$

CREATE PROCEDURE sp_KonaklamaTutariHesapla(IN p_KonaklamaID INT)
BEGIN
  DECLARE v_toplam, v_hizmet, v_odenen DECIMAL(10,2);
  IF NOT EXISTS (SELECT 1 FROM Konaklama WHERE KonaklamaID = p_KonaklamaID) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Konaklama bulunamadi';
  END IF;
  SET v_toplam = fn_KonaklamaToplam(p_KonaklamaID);
  SELECT COALESCE(SUM(Adet * UygulananBirimFiyat), 0) INTO v_hizmet
    FROM KonaklamaHizmeti WHERE KonaklamaID = p_KonaklamaID;
  SELECT COALESCE(SUM(Tutar), 0) INTO v_odenen FROM Odeme WHERE KonaklamaID = p_KonaklamaID;
  SELECT p_KonaklamaID AS KonaklamaID, v_toplam - v_hizmet AS OdaUcreti, v_hizmet AS HizmetUcreti,
         v_toplam AS ToplamTutar, v_odenen AS Odenen, v_toplam - v_odenen AS KalanTutar;
END$$

CREATE PROCEDURE sp_AylikDolulukGelirRaporu(IN p_Yil INT, IN p_Ay INT)
BEGIN
  DECLARE v_bas, v_son DATE;
  IF p_Ay NOT BETWEEN 1 AND 12 THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Ay 1-12 arasinda olmali';
  END IF;
  SET v_bas = STR_TO_DATE(CONCAT(p_Yil, '-', p_Ay, '-01'), '%Y-%m-%d');
  SET v_son = v_bas + INTERVAL 1 MONTH;           -- hariç

  WITH oda_ozet AS (
    SELECT o.OdaTipiID, o.OdaID,
      (SELECT COALESCE(SUM(DATEDIFF(LEAST(r.CikisTarihi, v_son), GREATEST(r.GirisTarihi, v_bas))), 0)
         FROM Rezervasyon r
        WHERE r.OdaID = o.OdaID AND r.Durum IN ('onayli','tamamlandi')
          AND r.GirisTarihi < v_son AND r.CikisTarihi > v_bas) AS Gece,
      (SELECT COALESCE(SUM(p.Tutar), 0)
         FROM Odeme p
         JOIN Konaklama k ON k.KonaklamaID = p.KonaklamaID
         JOIN Rezervasyon r ON r.RezervasyonID = k.RezervasyonID
        WHERE r.OdaID = o.OdaID AND p.OdemeTarihi >= v_bas AND p.OdemeTarihi < v_son) AS Gelir
    FROM Oda o
  )
  SELECT IF(GROUPING(t.TipAdi), 'GENEL TOPLAM', t.TipAdi) AS OdaTipi,
         COUNT(*) AS OdaSayisi,
         SUM(z.Gece) AS SatilanGece,
         ROUND(100 * SUM(z.Gece) / (COUNT(*) * DATEDIFF(v_son, v_bas)), 2) AS DolulukOrani,
         SUM(z.Gelir) AS Gelir
    FROM oda_ozet z
    JOIN OdaTipi t ON t.OdaTipiID = z.OdaTipiID
   GROUP BY t.TipAdi WITH ROLLUP;
END$$

CREATE PROCEDURE sp_RezervasyonOlustur(
  IN p_MisafirID INT, IN p_OdaID INT, IN p_KullaniciID INT,
  IN p_Giris DATE, IN p_Cikis DATE, IN p_KisiSayisi INT)
BEGIN
  DECLARE v_kod VARCHAR(20);
  DECLARE EXIT HANDLER FOR SQLEXCEPTION, SQLWARNING BEGIN ROLLBACK; RESIGNAL; END;
  IF p_Giris < CURDATE() THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Gecmis tarihe rezervasyon yapilamaz';
  END IF;
  SET v_kod = CONCAT('RZV-', HEX(RANDOM_BYTES(5)));
  SET @app_kullanici_id = p_KullaniciID;
  START TRANSACTION;
    INSERT INTO Rezervasyon (RezervasyonKodu, MisafirID, OdaID, KullaniciID, GirisTarihi, CikisTarihi, KisiSayisi)
    VALUES (v_kod, p_MisafirID, p_OdaID, p_KullaniciID, p_Giris, p_Cikis, p_KisiSayisi);
  COMMIT;
  SELECT * FROM Rezervasyon WHERE RezervasyonKodu = v_kod;
END$$

CREATE PROCEDURE sp_RezervasyonOnayla(IN p_RezervasyonID INT, IN p_KullaniciID INT)
BEGIN
  SET @app_kullanici_id = p_KullaniciID;
  UPDATE Rezervasyon SET Durum = 'onayli'
   WHERE RezervasyonID = p_RezervasyonID AND Durum = 'beklemede';
  IF ROW_COUNT() = 0 THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Onaylanacak rezervasyon bulunamadi';
  END IF;
END$$

CREATE PROCEDURE sp_RezervasyonIptal(IN p_RezervasyonID INT, IN p_KullaniciID INT)
BEGIN
  SET @app_kullanici_id = p_KullaniciID;
  UPDATE Rezervasyon r SET r.Durum = 'iptal'
   WHERE r.RezervasyonID = p_RezervasyonID AND r.Durum IN ('beklemede','onayli')
     AND NOT EXISTS (SELECT 1 FROM Konaklama k WHERE k.RezervasyonID = r.RezervasyonID);
  IF ROW_COUNT() = 0 THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Bu rezervasyon iptal edilemez';
  END IF;
END$$

CREATE PROCEDURE sp_CheckIn(IN p_RezervasyonID INT, IN p_PersonelID INT)
BEGIN
  DECLARE v_durum, v_odaDurum VARCHAR(20);
  DECLARE v_giris, v_cikis DATE;
  DECLARE EXIT HANDLER FOR SQLEXCEPTION, SQLWARNING BEGIN ROLLBACK; RESIGNAL; END;
  START TRANSACTION;
    SELECT r.Durum, r.GirisTarihi, r.CikisTarihi, o.Durum
      INTO v_durum, v_giris, v_cikis, v_odaDurum
      FROM Rezervasyon r JOIN Oda o ON o.OdaID = r.OdaID
     WHERE r.RezervasyonID = p_RezervasyonID FOR UPDATE;
    IF v_durum IS NULL OR v_durum <> 'onayli' THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Yalnizca onayli rezervasyona check-in yapilir';
    END IF;
    IF CURDATE() < v_giris OR CURDATE() >= v_cikis THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Check-in tarihi rezervasyon araliginda degil';
    END IF;
    IF v_odaDurum <> 'bos' THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Oda check-in icin hazir degil';
    END IF;
    INSERT INTO Konaklama (RezervasyonID, CheckInZamani, CheckInPersonelID)
    VALUES (p_RezervasyonID, NOW(), p_PersonelID);       -- trigger odayı 'dolu' yapar
  COMMIT;
  SELECT * FROM Konaklama WHERE RezervasyonID = p_RezervasyonID;
END$$

CREATE PROCEDURE sp_HizmetEkle(IN p_KonaklamaID INT, IN p_EkHizmetID INT, IN p_Adet INT)
BEGIN
  INSERT INTO KonaklamaHizmeti (KonaklamaID, EkHizmetID, Adet, UygulananBirimFiyat)
  SELECT k.KonaklamaID, h.EkHizmetID, p_Adet, h.BirimFiyat      -- o anki fiyat saklanır
    FROM Konaklama k JOIN EkHizmet h ON h.EkHizmetID = p_EkHizmetID
   WHERE k.KonaklamaID = p_KonaklamaID AND k.CheckOutZamani IS NULL;
  IF ROW_COUNT() = 0 THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Acik konaklama veya hizmet bulunamadi';
  END IF;
END$$

CREATE PROCEDURE sp_CheckOut(IN p_KonaklamaID INT, IN p_PersonelID INT, IN p_OdemeYontemi VARCHAR(20))
BEGIN
  DECLARE v_rezID INT;
  DECLARE v_kullaniciID INT;
  DECLARE v_cikisZamani DATETIME;
  DECLARE v_toplam, v_odenen DECIMAL(10,2);
  DECLARE EXIT HANDLER FOR SQLEXCEPTION, SQLWARNING BEGIN ROLLBACK; RESIGNAL; END;

  START TRANSACTION;
    SELECT RezervasyonID, CheckOutZamani INTO v_rezID, v_cikisZamani
      FROM Konaklama WHERE KonaklamaID = p_KonaklamaID FOR UPDATE;
    IF v_rezID IS NULL THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Konaklama bulunamadi';
    END IF;
    IF v_cikisZamani IS NOT NULL THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Check-out zaten yapilmis';
    END IF;
    SET v_kullaniciID = (SELECT KullaniciID FROM Personel WHERE PersonelID = p_PersonelID);
    SET @app_kullanici_id = v_kullaniciID;
    
    UPDATE Rezervasyon
       SET CikisTarihi = GREATEST(CURDATE(), GirisTarihi + INTERVAL 1 DAY)
     WHERE RezervasyonID = v_rezID AND CikisTarihi > GREATEST(CURDATE(), GirisTarihi + INTERVAL 1 DAY);

    UPDATE Konaklama SET CheckOutZamani = NOW(), CheckOutPersonelID = p_PersonelID
     WHERE KonaklamaID = p_KonaklamaID;

    SET v_toplam = fn_KonaklamaToplam(p_KonaklamaID);
    SELECT COALESCE(SUM(Tutar), 0) INTO v_odenen FROM Odeme WHERE KonaklamaID = p_KonaklamaID;
    IF p_OdemeYontemi IS NULL OR p_OdemeYontemi NOT IN ('nakit','kart') THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Gecersiz odeme turu - check-out geri alindi';
    END IF;
    IF v_toplam > v_odenen THEN
      INSERT INTO Odeme (KonaklamaID, AlanKullaniciID, Tutar, OdemeYontemi)
      VALUES (p_KonaklamaID, v_kullaniciID, v_toplam - v_odenen, p_OdemeYontemi);
    END IF;

    UPDATE Rezervasyon SET Durum = 'tamamlandi' WHERE RezervasyonID = v_rezID;
  COMMIT;

  CALL sp_KonaklamaTutariHesapla(p_KonaklamaID);
END$$

DELIMITER ;

CREATE VIEW vw_BugunGirisCikis AS
SELECT IF(r.GirisTarihi = CURDATE(), 'GIRIS', 'CIKIS') AS IslemTipi,
       r.RezervasyonID, r.RezervasyonKodu, k.KonaklamaID,
       CONCAT(m.Ad, ' ', m.Soyad) AS Misafir, m.Telefon,
       o.OdaNo, t.TipAdi, r.GirisTarihi, r.CikisTarihi, r.KisiSayisi,
       CASE WHEN k.KonaklamaID IS NULL THEN 'Bekliyor'
            WHEN k.CheckOutZamani IS NULL THEN 'Otelde'
            ELSE 'Cikti' END AS KonaklamaDurumu
  FROM Rezervasyon r
  JOIN Misafir m ON m.MisafirID = r.MisafirID
  JOIN Oda o ON o.OdaID = r.OdaID
  JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
  LEFT JOIN Konaklama k ON k.RezervasyonID = r.RezervasyonID
 WHERE r.Durum IN ('onayli','tamamlandi')
   AND (r.GirisTarihi = CURDATE() OR r.CikisTarihi = CURDATE());

CREATE VIEW vw_OdaDurumu AS
SELECT o.OdaID, o.OdaNo, o.Kat, t.TipAdi, o.Durum,
       MAX(tk.TemizlikTarihi) AS SonTemizlikTarihi
  FROM Oda o
  JOIN OdaTipi t ON t.OdaTipiID = o.OdaTipiID
  LEFT JOIN TemizlikKaydi tk ON tk.OdaID = o.OdaID AND tk.Durum = 'tamamlandi'
 GROUP BY o.OdaID, o.OdaNo, o.Kat, t.TipAdi, o.Durum;
