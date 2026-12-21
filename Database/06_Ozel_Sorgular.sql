
USE KuruyemisDB;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporEnPahaliUrun
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1) WITH TIES
           u.UrunAdi     AS [Ürün],
           k.KategoriAdi AS [Kategori],
           u.KgFiyati    AS [Kg Fiyatı (₺)],
           u.StokKg      AS [Stok (kg)]
      FROM dbo.Urunler u
      JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
     WHERE u.AktifMi = 1
     ORDER BY u.KgFiyati DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporEnCokUrunAlanMusteri
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1) WITH TIES
           m.Ad + N' ' + m.Soyad         AS [Müşteri],
           m.Telefon,
           COUNT(DISTINCT s.SiparisID)  AS [Sipariş Sayısı],
           SUM(d.MiktarKg)              AS [Toplam Alınan (kg)],
           SUM(d.AraToplam)             AS [Toplam Harcama (₺)]
      FROM dbo.Musteriler m
      JOIN dbo.Siparisler s       ON s.MusteriID = m.MusteriID
      JOIN dbo.SiparisDetaylari d ON d.SiparisID = s.SiparisID
     WHERE s.Durum <> N'İptal'
     GROUP BY m.MusteriID, m.Ad, m.Soyad, m.Telefon
     ORDER BY SUM(d.MiktarKg) DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporEnCokSatanUrunler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (5)
           u.UrunAdi        AS [Ürün],
           SUM(d.MiktarKg)  AS [Satılan (kg)],
           SUM(d.AraToplam) AS [Ciro (₺)]
      FROM dbo.SiparisDetaylari d
      JOIN dbo.Siparisler s ON s.SiparisID = d.SiparisID
      JOIN dbo.Urunler u    ON u.UrunID    = d.UrunID
     WHERE s.Durum <> N'İptal'
     GROUP BY u.UrunID, u.UrunAdi
     ORDER BY SUM(d.MiktarKg) DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporHicSatilmayanUrunler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UrunAdi     AS [Ürün],
           k.KategoriAdi AS [Kategori],
           u.StokKg      AS [Stok (kg)]
      FROM dbo.Urunler u
      JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
     WHERE u.AktifMi = 1
       AND NOT EXISTS (SELECT 1
                         FROM dbo.SiparisDetaylari d
                         JOIN dbo.Siparisler s ON s.SiparisID = d.SiparisID
                        WHERE d.UrunID = u.UrunID AND s.Durum <> N'İptal')
     ORDER BY u.UrunAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporKategoriSatislari
AS
BEGIN
    SET NOCOUNT ON;
    SELECT k.KategoriAdi                    AS [Kategori],
           ISNULL(SUM(x.MiktarKg), 0)        AS [Satılan (kg)],
           ISNULL(SUM(x.AraToplam), 0)       AS [Ciro (₺)]
      FROM dbo.Kategoriler k
      LEFT JOIN (SELECT u.KategoriID, d.MiktarKg, d.AraToplam
                   FROM dbo.SiparisDetaylari d
                   JOIN dbo.Siparisler s ON s.SiparisID = d.SiparisID
                   JOIN dbo.Urunler u    ON u.UrunID    = d.UrunID
                  WHERE s.Durum <> N'İptal') x ON x.KategoriID = k.KategoriID
     GROUP BY k.KategoriAdi
     ORDER BY [Ciro (₺)] DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporAylikCiro
AS
BEGIN
    SET NOCOUNT ON;
    SELECT FORMAT(s.SiparisTarihi, 'yyyy-MM') AS [Ay],
           COUNT(*)                           AS [Sipariş Sayısı],
           SUM(s.ToplamTutar)                 AS [Ciro (₺)],
           CAST(AVG(s.ToplamTutar) AS DECIMAL(12,2)) AS [Ortalama Sepet (₺)]
      FROM dbo.Siparisler s
     WHERE s.Durum <> N'İptal'
     GROUP BY FORMAT(s.SiparisTarihi, 'yyyy-MM')
     ORDER BY [Ay] DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporKritikStok
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UrunAdi   AS [Ürün],
           u.StokKg    AS [Stok (kg)],
           u.MinStokKg AS [Min. Stok (kg)],
           u.MinStokKg - u.StokKg AS [Eksik (kg)]
      FROM dbo.Urunler u
     WHERE u.AktifMi = 1 AND u.StokKg <= u.MinStokKg
     ORDER BY u.StokKg;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_PanelOzet
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        (SELECT COUNT(*) FROM dbo.Urunler WHERE AktifMi = 1)                         AS UrunSayisi,
        (SELECT COUNT(*) FROM dbo.Musteriler)                                        AS MusteriSayisi,
        (SELECT COUNT(*) FROM dbo.Siparisler
          WHERE CAST(SiparisTarihi AS DATE) = CAST(GETDATE() AS DATE)
            AND Durum <> N'İptal')                                                   AS BugunSiparis,
        (SELECT ISNULL(SUM(ToplamTutar), 0) FROM dbo.Siparisler
          WHERE CAST(SiparisTarihi AS DATE) = CAST(GETDATE() AS DATE)
            AND Durum <> N'İptal')                                                   AS BugunCiro,
        (SELECT COUNT(*) FROM dbo.Urunler WHERE AktifMi = 1 AND StokKg <= MinStokKg) AS KritikStok;
END
GO
