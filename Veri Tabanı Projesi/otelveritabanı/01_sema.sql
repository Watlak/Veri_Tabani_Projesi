SET NAMES utf8mb4;
DROP DATABASE IF EXISTS otel_db;
CREATE DATABASE otel_db CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE otel_db;

CREATE TABLE Rol (
  RolID   INT AUTO_INCREMENT PRIMARY KEY,
  RolAdi  VARCHAR(30) NOT NULL UNIQUE
);

CREATE TABLE Misafir (
  MisafirID    INT AUTO_INCREMENT PRIMARY KEY,
  TCKimlikNo   CHAR(11) NULL UNIQUE,
  PasaportNo   VARCHAR(20) NULL UNIQUE,
  Ad           VARCHAR(50) NOT NULL,
  Soyad        VARCHAR(50) NOT NULL,
  Telefon      VARCHAR(20) NOT NULL,
  Eposta       VARCHAR(100) NOT NULL UNIQUE,      
  DogumTarihi  DATE NOT NULL,
  CONSTRAINT ck_misafir_kimlik CHECK (TCKimlikNo IS NOT NULL OR PasaportNo IS NOT NULL)
);

CREATE TABLE Kullanici (
  KullaniciID   INT AUTO_INCREMENT PRIMARY KEY,
  RolID         INT NOT NULL,
  MisafirID     INT NULL UNIQUE,                  
  KullaniciAdi  VARCHAR(50) NOT NULL UNIQUE,
  Eposta        VARCHAR(100) NOT NULL UNIQUE,
  SifreHash     VARCHAR(100) NOT NULL,            
  Aktif         BOOLEAN NOT NULL DEFAULT TRUE,
  CONSTRAINT fk_kullanici_rol     FOREIGN KEY (RolID) REFERENCES Rol(RolID),
  CONSTRAINT fk_kullanici_misafir FOREIGN KEY (MisafirID) REFERENCES Misafir(MisafirID)
);

CREATE TABLE Personel (
  PersonelID      INT AUTO_INCREMENT PRIMARY KEY,
  KullaniciID     INT NULL UNIQUE,                
  TCKimlikNo      CHAR(11) NOT NULL UNIQUE,
  Ad              VARCHAR(50) NOT NULL,
  Soyad           VARCHAR(50) NOT NULL,
  Departman       VARCHAR(50) NOT NULL,
  Gorev           ENUM('resepsiyon','kat_gorevlisi','yonetici') NOT NULL,
  IseGirisTarihi  DATE NOT NULL,
  Maas            DECIMAL(10,2) NOT NULL CHECK (Maas > 0),
  CONSTRAINT fk_personel_kullanici FOREIGN KEY (KullaniciID) REFERENCES Kullanici(KullaniciID)
);

CREATE TABLE OdaTipi (
  OdaTipiID   INT AUTO_INCREMENT PRIMARY KEY,
  TipAdi      VARCHAR(30) NOT NULL UNIQUE,
  Kapasite    TINYINT NOT NULL CHECK (Kapasite > 0),
  Aciklama    VARCHAR(255),
  TabanFiyat  DECIMAL(10,2) NOT NULL CHECK (TabanFiyat > 0)
);

CREATE TABLE Oda (
  OdaID      INT AUTO_INCREMENT PRIMARY KEY,
  OdaTipiID  INT NOT NULL,
  OdaNo      VARCHAR(10) NOT NULL UNIQUE,
  Kat        TINYINT NOT NULL,
  Durum      ENUM('bos','dolu','temizlikte','bakimda') NOT NULL DEFAULT 'bos',
  CONSTRAINT fk_oda_tipi FOREIGN KEY (OdaTipiID) REFERENCES OdaTipi(OdaTipiID)
);

CREATE TABLE SezonFiyati (
  SezonFiyatiID    INT AUTO_INCREMENT PRIMARY KEY,
  OdaTipiID        INT NOT NULL,
  BaslangicTarihi  DATE NOT NULL,
  BitisTarihi      DATE NOT NULL,                 
  GecelikFiyat     DECIMAL(10,2) NOT NULL CHECK (GecelikFiyat > 0),
  CONSTRAINT fk_sezon_tipi FOREIGN KEY (OdaTipiID) REFERENCES OdaTipi(OdaTipiID),
  CONSTRAINT ck_sezon_tarih CHECK (BitisTarihi >= BaslangicTarihi),
  INDEX ix_sezon_tip_tarih (OdaTipiID, BaslangicTarihi, BitisTarihi)
);

CREATE TABLE Rezervasyon (
  RezervasyonID     INT AUTO_INCREMENT PRIMARY KEY,
  RezervasyonKodu   VARCHAR(20) NOT NULL UNIQUE,
  MisafirID         INT NOT NULL,
  OdaID             INT NOT NULL,
  KullaniciID       INT NOT NULL,                 
  GirisTarihi       DATE NOT NULL,
  CikisTarihi       DATE NOT NULL,
  KisiSayisi        TINYINT NOT NULL CHECK (KisiSayisi > 0),
  Durum             ENUM('beklemede','onayli','iptal','tamamlandi') NOT NULL DEFAULT 'beklemede',
  OlusturmaTarihi   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT fk_rez_misafir   FOREIGN KEY (MisafirID) REFERENCES Misafir(MisafirID),
  CONSTRAINT fk_rez_oda       FOREIGN KEY (OdaID) REFERENCES Oda(OdaID),
  CONSTRAINT fk_rez_kullanici FOREIGN KEY (KullaniciID) REFERENCES Kullanici(KullaniciID),
  CONSTRAINT ck_rez_tarih CHECK (CikisTarihi > GirisTarihi),
  INDEX ix_rez_oda_tarih (OdaID, GirisTarihi, CikisTarihi),
  INDEX ix_rez_giris (GirisTarihi),
  INDEX ix_rez_cikis (CikisTarihi)
);

CREATE TABLE Konaklama (
  KonaklamaID          INT AUTO_INCREMENT PRIMARY KEY,
  RezervasyonID        INT NOT NULL UNIQUE,       
  CheckInZamani        DATETIME NOT NULL,
  CheckOutZamani       DATETIME NULL,
  CheckInPersonelID    INT NOT NULL,
  CheckOutPersonelID   INT NULL,
  CONSTRAINT fk_kon_rez FOREIGN KEY (RezervasyonID) REFERENCES Rezervasyon(RezervasyonID),
  CONSTRAINT fk_kon_in  FOREIGN KEY (CheckInPersonelID) REFERENCES Personel(PersonelID),
  CONSTRAINT fk_kon_out FOREIGN KEY (CheckOutPersonelID) REFERENCES Personel(PersonelID),
  CONSTRAINT ck_kon_zaman CHECK (CheckOutZamani IS NULL OR CheckOutZamani >= CheckInZamani)
);

CREATE TABLE EkHizmet (
  EkHizmetID  INT AUTO_INCREMENT PRIMARY KEY,
  HizmetAdi   VARCHAR(60) NOT NULL UNIQUE,
  Kategori    VARCHAR(30) NOT NULL,
  BirimFiyat  DECIMAL(10,2) NOT NULL CHECK (BirimFiyat >= 0)
);

CREATE TABLE KonaklamaHizmeti (
  KonaklamaHizmetiID   INT AUTO_INCREMENT PRIMARY KEY,
  KonaklamaID          INT NOT NULL,
  EkHizmetID           INT NOT NULL,
  Adet                 INT NOT NULL CHECK (Adet > 0),
  UygulananBirimFiyat  DECIMAL(10,2) NOT NULL CHECK (UygulananBirimFiyat >= 0),
  Tarih                DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT fk_kh_kon    FOREIGN KEY (KonaklamaID) REFERENCES Konaklama(KonaklamaID),
  CONSTRAINT fk_kh_hizmet FOREIGN KEY (EkHizmetID) REFERENCES EkHizmet(EkHizmetID)
);

CREATE TABLE Odeme (
  OdemeID           INT AUTO_INCREMENT PRIMARY KEY,
  KonaklamaID       INT NOT NULL,
  AlanKullaniciID   INT NULL,
  Tutar             DECIMAL(10,2) NOT NULL CHECK (Tutar > 0),
  OdemeYontemi      ENUM('nakit','kart') NOT NULL,
  OdemeTarihi       DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT fk_odeme_kon       FOREIGN KEY (KonaklamaID) REFERENCES Konaklama(KonaklamaID),
  CONSTRAINT fk_odeme_kullanici FOREIGN KEY (AlanKullaniciID) REFERENCES Kullanici(KullaniciID),
  INDEX ix_odeme_tarih (OdemeTarihi)
);

CREATE TABLE TemizlikKaydi (
  TemizlikKaydiID  INT AUTO_INCREMENT PRIMARY KEY,
  OdaID            INT NOT NULL,
  PersonelID       INT NOT NULL,
  TemizlikTarihi   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  Durum            ENUM('bekliyor','devam_ediyor','tamamlandi') NOT NULL DEFAULT 'bekliyor',
  CONSTRAINT fk_tem_oda      FOREIGN KEY (OdaID) REFERENCES Oda(OdaID),
  CONSTRAINT fk_tem_personel FOREIGN KEY (PersonelID) REFERENCES Personel(PersonelID),
  INDEX ix_tem_oda_tarih (OdaID, TemizlikTarihi)
);

CREATE TABLE IslemLog (
  LogID         BIGINT AUTO_INCREMENT PRIMARY KEY,
  KullaniciID   INT NULL,
  TabloAdi      VARCHAR(50) NOT NULL,
  KayitID       INT NOT NULL,
  IslemTipi     ENUM('INSERT','UPDATE','DELETE') NOT NULL,
  EskiDeger     JSON NULL,
  YeniDeger     JSON NULL,
  IslemZamani   DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT fk_log_kullanici FOREIGN KEY (KullaniciID) REFERENCES Kullanici(KullaniciID)
);
