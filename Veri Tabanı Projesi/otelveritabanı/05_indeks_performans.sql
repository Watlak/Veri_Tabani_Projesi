-- =====================================================================
-- İNDEKSLİ / İNDEKSSİZ KARŞILAŞTIRMA
-- 200 kayıtta fark ölçülemeyeceği için 200.000 satırlık geçici test
-- tabloları kullanılır; asıl tablolar değişmez.
-- Sonuçlardaki "actual time" (ms) ve "rows" değerlerini rapora yazın.
-- =====================================================================
USE otel_db;
DROP TABLE IF EXISTS perf_rez, perf_oda, perf_misafir;
SET SESSION cte_max_recursion_depth = 200001;

CREATE TABLE perf_rez (ID INT PRIMARY KEY, OdaID INT, GirisTarihi DATE, CikisTarihi DATE);
CREATE TABLE perf_oda (ID INT PRIMARY KEY, OdaNo VARCHAR(10));
CREATE TABLE perf_misafir (ID INT PRIMARY KEY, Eposta VARCHAR(100));

INSERT INTO perf_rez
WITH RECURSIVE s(n) AS (SELECT 1 UNION ALL SELECT n + 1 FROM s WHERE n < 200000)
SELECT n, 1 + n % 500, '2000-01-01' + INTERVAL (n % 10000) DAY,
       '2000-01-01' + INTERVAL (n % 10000 + 3) DAY FROM s;
INSERT INTO perf_oda     SELECT ID, CONCAT('O', ID) FROM perf_rez;
INSERT INTO perf_misafir SELECT ID, CONCAT('misafir', ID, '@example.com') FROM perf_rez;
ANALYZE TABLE perf_rez, perf_oda, perf_misafir;

SELECT '--- INDEKSSIZ ---' AS bilgi;
EXPLAIN ANALYZE SELECT COUNT(*) FROM perf_rez
 WHERE OdaID = 42 AND GirisTarihi < '2015-01-10' AND CikisTarihi > '2015-01-01';
EXPLAIN ANALYZE SELECT * FROM perf_rez WHERE GirisTarihi = '2015-01-01';
EXPLAIN ANALYZE SELECT * FROM perf_oda WHERE OdaNo = 'O150000';
EXPLAIN ANALYZE SELECT * FROM perf_misafir WHERE Eposta = 'misafir150000@example.com';

CREATE INDEX ix_p_oda_tarih ON perf_rez (OdaID, GirisTarihi, CikisTarihi);
CREATE INDEX ix_p_giris     ON perf_rez (GirisTarihi);
CREATE UNIQUE INDEX ix_p_odano  ON perf_oda (OdaNo);
CREATE UNIQUE INDEX ix_p_eposta ON perf_misafir (Eposta);
ANALYZE TABLE perf_rez, perf_oda, perf_misafir;

SELECT '--- INDEKSLI ---' AS bilgi;
EXPLAIN ANALYZE SELECT COUNT(*) FROM perf_rez
 WHERE OdaID = 42 AND GirisTarihi < '2015-01-10' AND CikisTarihi > '2015-01-01';
EXPLAIN ANALYZE SELECT * FROM perf_rez WHERE GirisTarihi = '2015-01-01';
EXPLAIN ANALYZE SELECT * FROM perf_oda WHERE OdaNo = 'O150000';
EXPLAIN ANALYZE SELECT * FROM perf_misafir WHERE Eposta = 'misafir150000@example.com';

DROP TABLE perf_rez, perf_oda, perf_misafir;
