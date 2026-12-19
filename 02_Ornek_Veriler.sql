
USE KuruyemisDB;
GO

INSERT INTO dbo.Kategoriler (KategoriAdi, Aciklama) VALUES
(N'Kuruyemiş',          N'Fıstık, fındık, ceviz, badem vb.'),
(N'Çekirdek & Leblebi', N'Ay çekirdeği, kabak çekirdeği, leblebi'),
(N'Kuru Meyve',         N'Kayısı, incir, üzüm, dut'),
(N'Lokum & Şekerleme',  N'Lokum, pestil, cevizli sucuk'),
(N'Kahve & Baharat',    N'Türk kahvesi ve baharatlar');
GO

INSERT INTO dbo.Urunler (UrunAdi, KategoriID, KgFiyati, MinStokKg) VALUES
(N'Antep Fıstığı',         1, 950.00, 5),
(N'Fındık İçi (Kavrulmuş)',1, 650.00, 5),
(N'Ceviz İçi',             1, 550.00, 5),
(N'Badem İçi',             1, 600.00, 5),
(N'Kaju (Kavrulmuş)',      1, 720.00, 3),
(N'Tuzlu Ay Çekirdeği',    2, 220.00, 10),
(N'Kabak Çekirdeği',       2, 450.00, 5),
(N'Sarı Leblebi',          2, 180.00, 10),
(N'Gün Kurusu Kayısı',     3, 400.00, 5),
(N'Kuru İncir',            3, 380.00, 5),
(N'Çekirdeksiz Kuru Üzüm', 3, 260.00, 5),
(N'Fıstıklı Lokum',        4, 480.00, 3),
(N'Cevizli Sucuk',         4, 520.00, 3),
(N'Türk Kahvesi',          5, 800.00, 3),
(N'Pul Biber',             5, 300.00, 2);
GO

INSERT INTO dbo.StokHareketleri (UrunID, HareketTipi, MiktarKg, Tarih, Aciklama) VALUES
(1,  N'Giriş', 40, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(2,  N'Giriş', 50, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(3,  N'Giriş', 35, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(4,  N'Giriş', 30, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(5,  N'Giriş', 20, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(6,  N'Giriş', 80, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(7,  N'Giriş', 25, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(8,  N'Giriş', 60, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(9,  N'Giriş', 30, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(10, N'Giriş', 25, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(11, N'Giriş', 30, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(12, N'Giriş', 15, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(13, N'Giriş', 3.5, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(14, N'Giriş', 10, DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu'),
(15, N'Giriş', 4,  DATEADD(DAY, -60, GETDATE()), N'Açılış stoğu');
GO

INSERT INTO dbo.Musteriler (Ad, Soyad, Telefon, Adres) VALUES
(N'Ayşe',   N'Yılmaz', N'05321112233', N'Kadıköy / İstanbul'),
(N'Mehmet', N'Kaya',   N'05334445566', N'Çankaya / Ankara'),
(N'Zeynep', N'Demir',  N'05357778899', N'Bornova / İzmir'),
(N'Ali',    N'Çelik',  N'05411234567', N'Nilüfer / Bursa'),
(N'Fatma',  N'Şahin',  N'05429876543', N'Muratpaşa / Antalya');
GO

INSERT INTO dbo.Siparisler (MusteriID, SiparisTarihi, Durum) VALUES
(1, DATEADD(DAY, -40, GETDATE()), N'Teslim Edildi'),
(2, DATEADD(DAY, -35, GETDATE()), N'Teslim Edildi'),
(3, DATEADD(DAY, -20, GETDATE()), N'Teslim Edildi'),
(1, DATEADD(DAY, -10, GETDATE()), N'Teslim Edildi'),
(4, DATEADD(DAY,  -5, GETDATE()), N'Teslim Edildi'),
(5, DATEADD(DAY,  -2, GETDATE()), N'Hazırlanıyor'),
(2, GETDATE(),                    N'Hazırlanıyor');
GO

INSERT INTO dbo.SiparisDetaylari (SiparisID, UrunID, MiktarKg, BirimFiyat)
SELECT v.SiparisID, v.UrunID, v.MiktarKg, u.KgFiyati
  FROM (VALUES
        (1, 1, 1.00), (1, 6, 2.00), (1, 9, 0.50),
        (2, 2, 1.50), (2, 8, 1.00),
        (3, 3, 1.00), (3, 4, 0.50), (3, 12, 0.50),
        (4, 1, 0.50), (4, 5, 1.00), (4, 14, 0.25), (4, 6, 3.00),
        (5, 10, 1.00), (5, 11, 1.00),
        (6, 2, 0.75), (6, 13, 0.50),
        (7, 1, 0.25), (7, 7, 0.50)
       ) AS v (SiparisID, UrunID, MiktarKg)
  JOIN dbo.Urunler u ON u.UrunID = v.UrunID;
GO
