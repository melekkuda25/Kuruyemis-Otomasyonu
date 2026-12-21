
USE KuruyemisDB;
GO


CREATE OR ALTER TRIGGER dbo.trg_StokHareketi_Giris
ON dbo.StokHareketleri
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE u
       SET u.StokKg = u.StokKg + g.Toplam
      FROM dbo.Urunler u
      JOIN (SELECT UrunID, SUM(MiktarKg) AS Toplam
              FROM inserted
             WHERE HareketTipi = N'Giriş'
             GROUP BY UrunID) g ON g.UrunID = u.UrunID;
END
GO


CREATE OR ALTER TRIGGER dbo.trg_SiparisDetay_Ekle
ON dbo.SiparisDetaylari
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1
                 FROM dbo.Urunler u
                 JOIN (SELECT UrunID, SUM(MiktarKg) AS Toplam
                         FROM inserted GROUP BY UrunID) i ON i.UrunID = u.UrunID
                WHERE u.StokKg < i.Toplam)
    BEGIN
        THROW 50010, N'Yetersiz stok! Siparişe eklenmek istenen miktar stoktaki miktardan fazla.', 1;
    END

    UPDATE u
       SET u.StokKg = u.StokKg - i.Toplam
      FROM dbo.Urunler u
      JOIN (SELECT UrunID, SUM(MiktarKg) AS Toplam
              FROM inserted GROUP BY UrunID) i ON i.UrunID = u.UrunID;

    INSERT INTO dbo.StokHareketleri (UrunID, HareketTipi, MiktarKg, Aciklama)
    SELECT UrunID, N'Çıkış', MiktarKg, CONCAT(N'Sipariş #', SiparisID)
      FROM inserted;

    UPDATE s
       SET s.ToplamTutar = ISNULL((SELECT SUM(d.AraToplam)
                                     FROM dbo.SiparisDetaylari d
                                    WHERE d.SiparisID = s.SiparisID), 0)
      FROM dbo.Siparisler s
     WHERE s.SiparisID IN (SELECT SiparisID FROM inserted);
END
GO


CREATE OR ALTER TRIGGER dbo.trg_SiparisDetay_Guncelle
ON dbo.SiparisDetaylari
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT UPDATE(MiktarKg) RETURN;

    DECLARE @Fark TABLE (UrunID INT PRIMARY KEY, Fark DECIMAL(10,2));

    INSERT INTO @Fark (UrunID, Fark)
    SELECT i.UrunID, SUM(i.MiktarKg - d.MiktarKg)
      FROM inserted i
      JOIN deleted  d ON d.DetayID = i.DetayID
     GROUP BY i.UrunID;

    IF EXISTS (SELECT 1 FROM dbo.Urunler u JOIN @Fark f ON f.UrunID = u.UrunID
                WHERE f.Fark > 0 AND u.StokKg < f.Fark)
    BEGIN
        THROW 50011, N'Yetersiz stok! Yeni miktar için stokta yeterli ürün yok.', 1;
    END

    UPDATE u
       SET u.StokKg = u.StokKg - f.Fark
      FROM dbo.Urunler u
      JOIN @Fark f ON f.UrunID = u.UrunID;

    INSERT INTO dbo.StokHareketleri (UrunID, HareketTipi, MiktarKg, Aciklama)
    SELECT i.UrunID,
           CASE WHEN i.MiktarKg > d.MiktarKg THEN N'Çıkış' ELSE N'İade' END,
           ABS(i.MiktarKg - d.MiktarKg),
           CONCAT(N'Sipariş #', i.SiparisID, N' miktar güncelleme')
      FROM inserted i
      JOIN deleted  d ON d.DetayID = i.DetayID
     WHERE i.MiktarKg <> d.MiktarKg;

    UPDATE s
       SET s.ToplamTutar = ISNULL((SELECT SUM(x.AraToplam)
                                     FROM dbo.SiparisDetaylari x
                                    WHERE x.SiparisID = s.SiparisID), 0)
      FROM dbo.Siparisler s
     WHERE s.SiparisID IN (SELECT SiparisID FROM inserted);
END
GO


CREATE OR ALTER TRIGGER dbo.trg_SiparisDetay_Sil
ON dbo.SiparisDetaylari
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE u
       SET u.StokKg = u.StokKg + x.Toplam
      FROM dbo.Urunler u
      JOIN (SELECT d.UrunID, SUM(d.MiktarKg) AS Toplam
              FROM deleted d
              JOIN dbo.Siparisler s ON s.SiparisID = d.SiparisID
             WHERE s.Durum <> N'İptal'
             GROUP BY d.UrunID) x ON x.UrunID = u.UrunID;

    INSERT INTO dbo.StokHareketleri (UrunID, HareketTipi, MiktarKg, Aciklama)
    SELECT d.UrunID, N'İade', d.MiktarKg, CONCAT(N'Sipariş #', d.SiparisID, N' ürün çıkarıldı')
      FROM deleted d
      JOIN dbo.Siparisler s ON s.SiparisID = d.SiparisID
     WHERE s.Durum <> N'İptal';

    UPDATE s
       SET s.ToplamTutar = ISNULL((SELECT SUM(x.AraToplam)
                                     FROM dbo.SiparisDetaylari x
                                    WHERE x.SiparisID = s.SiparisID), 0)
      FROM dbo.Siparisler s
     WHERE s.SiparisID IN (SELECT SiparisID FROM deleted);
END
GO


CREATE OR ALTER TRIGGER dbo.trg_Siparis_Iptal
ON dbo.Siparisler
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT UPDATE(Durum) RETURN;

    DECLARE @Iptaller TABLE (SiparisID INT PRIMARY KEY);

    INSERT INTO @Iptaller (SiparisID)
    SELECT i.SiparisID
      FROM inserted i
      JOIN deleted  d ON d.SiparisID = i.SiparisID
     WHERE i.Durum = N'İptal' AND d.Durum <> N'İptal';

    IF NOT EXISTS (SELECT 1 FROM @Iptaller) RETURN;

    UPDATE u
       SET u.StokKg = u.StokKg + x.Toplam
      FROM dbo.Urunler u
      JOIN (SELECT sd.UrunID, SUM(sd.MiktarKg) AS Toplam
              FROM dbo.SiparisDetaylari sd
              JOIN @Iptaller ip ON ip.SiparisID = sd.SiparisID
             GROUP BY sd.UrunID) x ON x.UrunID = u.UrunID;

    INSERT INTO dbo.StokHareketleri (UrunID, HareketTipi, MiktarKg, Aciklama)
    SELECT sd.UrunID, N'İade', sd.MiktarKg, CONCAT(N'Sipariş #', sd.SiparisID, N' iptal edildi')
      FROM dbo.SiparisDetaylari sd
      JOIN @Iptaller ip ON ip.SiparisID = sd.SiparisID;
END
GO
