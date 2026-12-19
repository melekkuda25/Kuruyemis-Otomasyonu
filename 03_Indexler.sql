
USE KuruyemisDB;
GO

CREATE NONCLUSTERED INDEX IX_Urunler_UrunAdi
    ON dbo.Urunler (UrunAdi);

CREATE NONCLUSTERED INDEX IX_Urunler_KategoriID
    ON dbo.Urunler (KategoriID)
    INCLUDE (UrunAdi, KgFiyati, StokKg);

CREATE NONCLUSTERED INDEX IX_Musteriler_AdSoyad
    ON dbo.Musteriler (Ad, Soyad);

CREATE UNIQUE NONCLUSTERED INDEX UX_Musteriler_Telefon
    ON dbo.Musteriler (Telefon)
    WHERE Telefon IS NOT NULL;

CREATE NONCLUSTERED INDEX IX_Siparisler_MusteriID
    ON dbo.Siparisler (MusteriID);

CREATE NONCLUSTERED INDEX IX_Siparisler_SiparisTarihi
    ON dbo.Siparisler (SiparisTarihi)
    INCLUDE (ToplamTutar, Durum);

CREATE NONCLUSTERED INDEX IX_SiparisDetaylari_SiparisID
    ON dbo.SiparisDetaylari (SiparisID);

CREATE NONCLUSTERED INDEX IX_SiparisDetaylari_UrunID
    ON dbo.SiparisDetaylari (UrunID)
    INCLUDE (MiktarKg, AraToplam);

CREATE NONCLUSTERED INDEX IX_StokHareketleri_UrunID_Tarih
    ON dbo.StokHareketleri (UrunID, Tarih DESC);
GO
