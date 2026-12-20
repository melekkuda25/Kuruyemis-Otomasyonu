
USE KuruyemisDB;
GO


CREATE OR ALTER PROCEDURE dbo.sp_KategoriListele
AS
BEGIN
    SET NOCOUNT ON;
    SELECT k.KategoriID,
           k.KategoriAdi AS [Kategori Adı],
           k.Aciklama    AS [Açıklama],
           (SELECT COUNT(*) FROM dbo.Urunler u WHERE u.KategoriID = k.KategoriID AND u.AktifMi = 1) AS [Ürün Sayısı]
      FROM dbo.Kategoriler k
     ORDER BY k.KategoriAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriEkle
    @KategoriAdi NVARCHAR(50),
    @Aciklama    NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriAdi = @KategoriAdi)
        THROW 50001, N'Bu isimde bir kategori zaten var.', 1;

    INSERT INTO dbo.Kategoriler (KategoriAdi, Aciklama) VALUES (@KategoriAdi, @Aciklama);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriGuncelle
    @KategoriID  INT,
    @KategoriAdi NVARCHAR(50),
    @Aciklama    NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriAdi = @KategoriAdi AND KategoriID <> @KategoriID)
        THROW 50002, N'Bu isimde başka bir kategori zaten var.', 1;

    UPDATE dbo.Kategoriler
       SET KategoriAdi = @KategoriAdi, Aciklama = @Aciklama
     WHERE KategoriID = @KategoriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriSil
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE KategoriID = @KategoriID)
        THROW 50003, N'Bu kategoriye ait ürünler var. Önce ürünleri silin veya başka kategoriye taşıyın.', 1;

    DELETE FROM dbo.Kategoriler WHERE KategoriID = @KategoriID;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_UrunListele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UrunID,
           u.UrunAdi     AS [Ürün Adı],
           u.KategoriID,
           k.KategoriAdi AS [Kategori],
           u.KgFiyati    AS [Kg Fiyatı (₺)],
           u.StokKg      AS [Stok (kg)],
           u.MinStokKg   AS [Min. Stok (kg)],
           CASE WHEN u.StokKg <= u.MinStokKg THEN N'⚠ Kritik' ELSE N'Yeterli' END AS [Stok Durumu]
      FROM dbo.Urunler u
      JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
     WHERE u.AktifMi = 1
       AND (@Arama IS NULL OR u.UrunAdi LIKE N'%' + @Arama + N'%' OR k.KategoriAdi LIKE N'%' + @Arama + N'%')
     ORDER BY u.UrunAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunEkle
    @UrunAdi        NVARCHAR(100),
    @KategoriID     INT,
    @KgFiyati       DECIMAL(10,2),
    @BaslangicStok  DECIMAL(10,2) = 0,
    @MinStokKg      DECIMAL(10,2) = 5
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;
        INSERT INTO dbo.Urunler (UrunAdi, KategoriID, KgFiyati, StokKg, MinStokKg)
        VALUES (@UrunAdi, @KategoriID, @KgFiyati, 0, @MinStokKg);

        DECLARE @YeniID INT = SCOPE_IDENTITY();

        IF @BaslangicStok > 0
            INSERT INTO dbo.StokHareketleri (UrunID, HareketTipi, MiktarKg, Aciklama)
            VALUES (@YeniID, N'Giriş', @BaslangicStok, N'Başlangıç stoğu');
    COMMIT TRANSACTION;

    SELECT @YeniID AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunGuncelle
    @UrunID     INT,
    @UrunAdi    NVARCHAR(100),
    @KategoriID INT,
    @KgFiyati   DECIMAL(10,2),
    @MinStokKg  DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Urunler
       SET UrunAdi = @UrunAdi, KategoriID = @KategoriID,
           KgFiyati = @KgFiyati, MinStokKg = @MinStokKg
     WHERE UrunID = @UrunID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunSil
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.SiparisDetaylari WHERE UrunID = @UrunID)
       OR EXISTS (SELECT 1 FROM dbo.StokHareketleri WHERE UrunID = @UrunID)
        UPDATE dbo.Urunler SET AktifMi = 0 WHERE UrunID = @UrunID;
    ELSE
        DELETE FROM dbo.Urunler WHERE UrunID = @UrunID;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_MusteriListele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.MusteriID,
           m.Ad,
           m.Soyad,
           m.Telefon,
           m.Adres,
           m.Ad + N' ' + m.Soyad AS AdSoyad,
           m.KayitTarihi AS [Kayıt Tarihi]
      FROM dbo.Musteriler m
     WHERE @Arama IS NULL
        OR m.Ad LIKE N'%' + @Arama + N'%'
        OR m.Soyad LIKE N'%' + @Arama + N'%'
        OR m.Telefon LIKE N'%' + @Arama + N'%'
     ORDER BY m.Ad, m.Soyad;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriEkle
    @Ad      NVARCHAR(50),
    @Soyad   NVARCHAR(50),
    @Telefon NVARCHAR(15)  = NULL,
    @Adres   NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Telefon IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Musteriler WHERE Telefon = @Telefon)
        THROW 50004, N'Bu telefon numarası ile kayıtlı bir müşteri zaten var.', 1;

    INSERT INTO dbo.Musteriler (Ad, Soyad, Telefon, Adres) VALUES (@Ad, @Soyad, @Telefon, @Adres);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriGuncelle
    @MusteriID INT,
    @Ad        NVARCHAR(50),
    @Soyad     NVARCHAR(50),
    @Telefon   NVARCHAR(15)  = NULL,
    @Adres     NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Telefon IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Musteriler WHERE Telefon = @Telefon AND MusteriID <> @MusteriID)
        THROW 50005, N'Bu telefon numarası başka bir müşteriye ait.', 1;

    UPDATE dbo.Musteriler
       SET Ad = @Ad, Soyad = @Soyad, Telefon = @Telefon, Adres = @Adres
     WHERE MusteriID = @MusteriID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriSil
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Siparisler WHERE MusteriID = @MusteriID)
        THROW 50006, N'Bu müşterinin siparişleri var, silinemez.', 1;

    DELETE FROM dbo.Musteriler WHERE MusteriID = @MusteriID;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_SiparisListele
    @MusteriID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT s.SiparisID     AS [Sipariş No],
           s.MusteriID,
           m.Ad + N' ' + m.Soyad AS [Müşteri],
           s.SiparisTarihi AS [Tarih],
           s.ToplamTutar   AS [Toplam (₺)],
           s.Durum
      FROM dbo.Siparisler s
      JOIN dbo.Musteriler m ON m.MusteriID = s.MusteriID
     WHERE @MusteriID IS NULL OR s.MusteriID = @MusteriID
     ORDER BY s.SiparisTarihi DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisEkle
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Siparisler (MusteriID) VALUES (@MusteriID);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisGuncelle
    @SiparisID INT,
    @MusteriID INT,
    @Durum     NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Siparisler WHERE SiparisID = @SiparisID AND Durum = N'İptal')
       AND @Durum <> N'İptal'
        THROW 50007, N'İptal edilmiş bir sipariş tekrar aktif yapılamaz. Yeni sipariş oluşturun.', 1;

    UPDATE dbo.Siparisler
       SET MusteriID = @MusteriID, Durum = @Durum
     WHERE SiparisID = @SiparisID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisSil
    @SiparisID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;
        DELETE FROM dbo.SiparisDetaylari WHERE SiparisID = @SiparisID;
        DELETE FROM dbo.Siparisler       WHERE SiparisID = @SiparisID;
    COMMIT TRANSACTION;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetayListele
    @SiparisID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.DetayID,
           d.UrunID,
           u.UrunAdi    AS [Ürün],
           d.MiktarKg   AS [Miktar (kg)],
           d.BirimFiyat AS [Kg Fiyatı (₺)],
           d.AraToplam  AS [Ara Toplam (₺)]
      FROM dbo.SiparisDetaylari d
      JOIN dbo.Urunler u ON u.UrunID = d.UrunID
     WHERE d.SiparisID = @SiparisID
     ORDER BY d.DetayID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetayEkle
    @SiparisID INT,
    @UrunID    INT,
    @MiktarKg  DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.Siparisler WHERE SiparisID = @SiparisID AND Durum = N'İptal')
        THROW 50008, N'İptal edilmiş siparişe ürün eklenemez.', 1;

    IF EXISTS (SELECT 1 FROM dbo.SiparisDetaylari WHERE SiparisID = @SiparisID AND UrunID = @UrunID)
        UPDATE dbo.SiparisDetaylari
           SET MiktarKg = MiktarKg + @MiktarKg
         WHERE SiparisID = @SiparisID AND UrunID = @UrunID;
    ELSE
        INSERT INTO dbo.SiparisDetaylari (SiparisID, UrunID, MiktarKg, BirimFiyat)
        SELECT @SiparisID, UrunID, @MiktarKg, KgFiyati
          FROM dbo.Urunler
         WHERE UrunID = @UrunID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetayGuncelle
    @DetayID  INT,
    @MiktarKg DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.SiparisDetaylari d
                 JOIN dbo.Siparisler s ON s.SiparisID = d.SiparisID
                WHERE d.DetayID = @DetayID AND s.Durum = N'İptal')
        THROW 50009, N'İptal edilmiş siparişin ürünleri değiştirilemez.', 1;

    UPDATE dbo.SiparisDetaylari SET MiktarKg = @MiktarKg WHERE DetayID = @DetayID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisDetaySil
    @DetayID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.SiparisDetaylari d
                 JOIN dbo.Siparisler s ON s.SiparisID = d.SiparisID
                WHERE d.DetayID = @DetayID AND s.Durum = N'İptal')
        THROW 50009, N'İptal edilmiş siparişin ürünleri değiştirilemez.', 1;

    DELETE FROM dbo.SiparisDetaylari WHERE DetayID = @DetayID;
END
GO


CREATE OR ALTER PROCEDURE dbo.sp_StokHareketListele
    @UrunID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT h.HareketID   AS [No],
           u.UrunAdi     AS [Ürün],
           h.HareketTipi AS [Hareket],
           h.MiktarKg    AS [Miktar (kg)],
           h.Tarih,
           h.Aciklama    AS [Açıklama]
      FROM dbo.StokHareketleri h
      JOIN dbo.Urunler u ON u.UrunID = h.UrunID
     WHERE @UrunID IS NULL OR h.UrunID = @UrunID
     ORDER BY h.Tarih DESC, h.HareketID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_StokGirisi
    @UrunID   INT,
    @MiktarKg DECIMAL(10,2),
    @Aciklama NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.StokHareketleri (UrunID, HareketTipi, MiktarKg, Aciklama)
    VALUES (@UrunID, N'Giriş', @MiktarKg, ISNULL(@Aciklama, N'Stok girişi'));
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_StokHareketSil
    @HareketID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @UrunID INT, @Miktar DECIMAL(10,2), @Tip NVARCHAR(10);
    SELECT @UrunID = UrunID, @Miktar = MiktarKg, @Tip = HareketTipi
      FROM dbo.StokHareketleri WHERE HareketID = @HareketID;

    IF @Tip IS NULL RETURN;

    IF @Tip <> N'Giriş'
        THROW 50012, N'Sadece "Giriş" hareketleri silinebilir. Çıkış/İade hareketleri siparişlerden otomatik oluşur.', 1;

    IF (SELECT StokKg FROM dbo.Urunler WHERE UrunID = @UrunID) < @Miktar
        THROW 50013, N'Bu giriş silinirse stok eksiye düşer. Silinemez.', 1;

    BEGIN TRANSACTION;
        UPDATE dbo.Urunler SET StokKg = StokKg - @Miktar WHERE UrunID = @UrunID;
        DELETE FROM dbo.StokHareketleri WHERE HareketID = @HareketID;
    COMMIT TRANSACTION;
END
GO
