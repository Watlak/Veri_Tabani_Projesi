-- =====================================================================
-- TEST SENARYOLARI (video için). Workbench'te bölüm bölüm çalıştırın.
-- "HATA BEKLENİR" satırları bilerek hata verir.
-- Komut satırı:  mysql --force -t --default-character-set=utf8mb4 < 04_testler.sql
-- Veriyi sıfırlamak için 01, 02, 03'ü yeniden çalıştırın.
-- =====================================================================
USE otel_db;
SET NAMES utf8mb4;

SELECT '1) Boş oda arama' AS test;
CALL sp_BosOdalariListele(CURDATE() + INTERVAL 400 DAY, CURDATE() + INTERVAL 403 DAY, 3);

SELECT '2) Çakışan rezervasyon' AS test;
CALL sp_RezervasyonOlustur(1, 1, 5, CURDATE() + INTERVAL 400 DAY, CURDATE() + INTERVAL 405 DAY, 2);
-- HATA BEKLENİR:
CALL sp_RezervasyonOlustur(2, 1, 6, CURDATE() + INTERVAL 402 DAY, CURDATE() + INTERVAL 407 DAY, 2);
-- Çıkış günü yeni giriş serbest:
CALL sp_RezervasyonOlustur(2, 1, 6, CURDATE() + INTERVAL 405 DAY, CURDATE() + INTERVAL 407 DAY, 2);
-- HATA BEKLENİR (prosedür atlanıp doğrudan INSERT yapılsa da trigger engeller):
INSERT INTO Rezervasyon (RezervasyonKodu, MisafirID, OdaID, KullaniciID, GirisTarihi, CikisTarihi, KisiSayisi)
VALUES ('TEST-1', 3, 1, 7, CURDATE() + INTERVAL 401 DAY, CURDATE() + INTERVAL 402 DAY, 1);

SELECT '3) Check-in: oda dolu olur (oda 105)' AS test;
SET @rez = (SELECT RezervasyonID FROM Rezervasyon WHERE OdaID = 5 AND GirisTarihi = CURDATE() AND Durum = 'onayli');
CALL sp_CheckIn(@rez, 2);
SELECT OdaNo, Durum FROM Oda WHERE OdaID = 5;

SELECT '4) Başarısız check-out -> ROLLBACK (oda 101)' AS test;
SET @kon = (SELECT k.KonaklamaID FROM Konaklama k JOIN Rezervasyon r USING (RezervasyonID)
             WHERE r.OdaID = 1 AND k.CheckOutZamani IS NULL);
CALL sp_HizmetEkle(@kon, 1, 2);
CALL sp_KonaklamaTutariHesapla(@kon);
-- HATA BEKLENİR (geçersiz ödeme türü; bu noktada konaklama kapatılmıştı):
CALL sp_CheckOut(@kon, 2, 'bitcoin');
SELECT k.CheckOutZamani, o.Durum AS OdaDurumu, r.Durum AS RezDurumu,
       (SELECT COUNT(*) FROM Odeme WHERE KonaklamaID = @kon) AS OdemeSayisi
  FROM Konaklama k JOIN Rezervasyon r USING (RezervasyonID) JOIN Oda o USING (OdaID)
 WHERE k.KonaklamaID = @kon;          -- NULL | dolu | onayli | 0

SELECT '5) Başarılı check-out' AS test;
CALL sp_CheckOut(@kon, 2, 'kart');
SELECT OdaNo, Durum FROM Oda WHERE OdaID = 1;     -- temizlikte

SELECT '6) Temizlik tamamlanınca oda boş' AS test;
INSERT INTO TemizlikKaydi (OdaID, PersonelID, Durum) VALUES (1, 5, 'tamamlandi');

SELECT '7) Views' AS test;
SELECT * FROM vw_BugunGirisCikis ORDER BY IslemTipi, OdaNo;
SELECT * FROM vw_OdaDurumu ORDER BY OdaNo;

SELECT '8) Aylık rapor' AS test;
CALL sp_AylikDolulukGelirRaporu(YEAR(CURDATE()), MONTH(CURDATE()));

SELECT '9) İşlem logu' AS test;
SELECT LogID, KullaniciID, TabloAdi, KayitID, IslemTipi, YeniDeger, IslemZamani
  FROM IslemLog ORDER BY LogID DESC LIMIT 8;
