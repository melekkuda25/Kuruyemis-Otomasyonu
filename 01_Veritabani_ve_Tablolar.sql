

IF DB_ID(N'KuruyemisDB') IS NULL
    CREATE DATABASE KuruyemisDB COLLATE Turkish_CI_AS;
GO

USE KuruyemisDB;
GO


IF OBJECT_ID(N'dbo.StokHareketleri',  N'U') IS NOT NULL DROP TABLE dbo.StokHareketleri;
IF OBJECT_ID(N'dbo.SiparisDetaylari', N'U') IS NOT NULL DROP TABLE dbo.SiparisDetaylari;
IF OBJECT_ID(N'dbo.Siparisler',       N'U') IS NOT NULL DROP TABLE dbo.Siparisler;
IF OBJECT_ID(N'dbo.Musteriler',       N'U') IS NOT NULL DROP TABLE dbo.Musteriler;
IF OBJECT_ID(N'dbo.Urunler',          N'U') IS NOT NULL DROP TABLE dbo.Urunler;
IF OBJECT_ID(N'dbo.Kategoriler',      N'U') IS NOT NULL DROP TABLE dbo.Kategoriler;
GO


CREATE TABLE dbo.Kategoriler
(
    KategoriID   INT IDENTITY(1,1) CONSTRAINT PK_Kategoriler PRIMARY KEY,
    KategoriAdi  NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Kategoriler_Adi UNIQUE,
    Aciklama     NVARCHAR(200) NULL
);
GO


CREATE TABLE dbo.Urunler
(
    UrunID        INT IDENTITY(1,1) CONSTRAINT PK_Urunler PRIMARY KEY,
    UrunAdi       NVARCHAR(100) NOT NULL,
    KategoriID    INT NOT NULL
                  CONSTRAINT FK_Urunler_Kategoriler REFERENCES dbo.Kategoriler(KategoriID),
    KgFiyati      DECIMAL(10,2) NOT NULL CONSTRAINT CK_Urunler_Fiyat CHECK (KgFiyati > 0),
    StokKg        DECIMAL(10,2) NOT NULL CONSTRAINT DF_Urunler_Stok DEFAULT (0)
                                         CONSTRAINT CK_Urunler_Stok CHECK (StokKg >= 0),
    MinStokKg     DECIMAL(10,2) NOT NULL CONSTRAINT DF_Urunler_MinStok DEFAULT (5),
    AktifMi       BIT NOT NULL CONSTRAINT DF_Urunler_Aktif DEFAULT (1),
    EklenmeTarihi DATETIME NOT NULL CONSTRAINT DF_Urunler_Tarih DEFAULT (GETDATE())
);
GO


CREATE TABLE dbo.Musteriler
(
    MusteriID   INT IDENTITY(1,1) CONSTRAINT PK_Musteriler PRIMARY KEY,
    Ad          NVARCHAR(50)  NOT NULL,
    Soyad       NVARCHAR(50)  NOT NULL,
    Telefon     NVARCHAR(15)  NULL,
    Adres       NVARCHAR(250) NULL,
    KayitTarihi DATETIME NOT NULL CONSTRAINT DF_Musteriler_Tarih DEFAULT (GETDATE())
);
GO


CREATE TABLE dbo.Siparisler
(
    SiparisID     INT IDENTITY(1,1) CONSTRAINT PK_Siparisler PRIMARY KEY,
    MusteriID     INT NOT NULL
                  CONSTRAINT FK_Siparisler_Musteriler REFERENCES dbo.Musteriler(MusteriID),
    SiparisTarihi DATETIME NOT NULL CONSTRAINT DF_Siparisler_Tarih DEFAULT (GETDATE()),
    ToplamTutar   DECIMAL(12,2) NOT NULL CONSTRAINT DF_Siparisler_Toplam DEFAULT (0),
    Durum         NVARCHAR(20) NOT NULL CONSTRAINT DF_Siparisler_Durum DEFAULT (N'Hazırlanıyor')
                  CONSTRAINT CK_Siparisler_Durum CHECK (Durum IN (N'Hazırlanıyor', N'Teslim Edildi', N'İptal'))
);
GO

CREATE TABLE dbo.SiparisDetaylari
(
    DetayID    INT IDENTITY(1,1) CONSTRAINT PK_SiparisDetaylari PRIMARY KEY,
    SiparisID  INT NOT NULL
               CONSTRAINT FK_SiparisDetaylari_Siparisler REFERENCES dbo.Siparisler(SiparisID),
    UrunID     INT NOT NULL
               CONSTRAINT FK_SiparisDetaylari_Urunler REFERENCES dbo.Urunler(UrunID),
    MiktarKg   DECIMAL(10,2) NOT NULL CONSTRAINT CK_SiparisDetaylari_Miktar CHECK (MiktarKg > 0),
    BirimFiyat DECIMAL(10,2) NOT NULL,
    AraToplam  AS CAST(MiktarKg * BirimFiyat AS DECIMAL(12,2)) PERSISTED
);
GO

CREATE TABLE dbo.StokHareketleri
(
    HareketID   INT IDENTITY(1,1) CONSTRAINT PK_StokHareketleri PRIMARY KEY,
    UrunID      INT NOT NULL
                CONSTRAINT FK_StokHareketleri_Urunler REFERENCES dbo.Urunler(UrunID),
    HareketTipi NVARCHAR(10) NOT NULL
                CONSTRAINT CK_StokHareketleri_Tip CHECK (HareketTipi IN (N'Giriş', N'Çıkış', N'İade')),
    MiktarKg    DECIMAL(10,2) NOT NULL CONSTRAINT CK_StokHareketleri_Miktar CHECK (MiktarKg > 0),
    Tarih       DATETIME NOT NULL CONSTRAINT DF_StokHareketleri_Tarih DEFAULT (GETDATE()),
    Aciklama    NVARCHAR(200) NULL
);
GO
