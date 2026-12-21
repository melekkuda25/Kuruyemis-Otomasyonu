<div align="center">

# 🥜 Kuruyemiş Otomasyonu

**Bir kuruyemiş dükkanının ürün, müşteri, sipariş ve stok takibini yapan masaüstü uygulaması**

![C#](https://img.shields.io/badge/C%23-.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/Windows%20Forms-Masaüstü-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Veritabanı-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Stored Procedure](https://img.shields.io/badge/Erişim-Sadece%20Stored%20Procedure-8D5A33?style=for-the-badge)

</div>

---

## 📖 Proje Hakkında

Bu proje **Veritabanı Yönetim Sistemleri** dersi final projesi olarak hazırlanmıştır.
Uygulama, bir kuruyemişçinin günlük işlerini dijital ortamda yönetmesini sağlar:

- 🥜 **Ürünler** – kg fiyatı, kategori, stok ve minimum stok takibi
- 👥 **Müşteriler** – müşteri kayıtları ve arama
- 🛒 **Siparişler** – sipariş oluşturma, ürün ekleme/çıkarma, durum takibi (Hazırlanıyor / Teslim Edildi / İptal)
- 📦 **Stok** – stok girişleri ve tüm stok hareketlerinin geçmişi
- 📊 **Raporlar** – en pahalı ürün, en çok ürün alan müşteri, en çok satanlar ve daha fazlası

> ⚠️ Uygulamada **hiçbir SQL sorgusu yazılmamıştır.** Tüm veritabanı işlemleri
> `CommandType.StoredProcedure` kullanılarak stored procedure'ler üzerinden yapılır.

---

## ✅ Proje Şartları ve Karşılıkları

| # | Şart | Projedeki Karşılığı |
|---|------|---------------------|
| 1 | En az 3 tablo | **6 tablo:** Kategoriler, Urunler, Musteriler, Siparisler, SiparisDetaylari, StokHareketleri |
| 2 | Tüm tablolar ilişkili | Tüm tablolar foreign key ile birbirine bağlı (aşağıdaki diyagram) |
| 3 | İlişki diyagramı | [`docs/ER_Diyagrami.png`](docs/ER_Diyagrami.png) ve aşağıdaki Mermaid diyagramı |
| 4 | CRUD işlemleri stored procedure ile | [`04_CRUD_StoredProcedureler.sql`](Database/04_CRUD_StoredProcedureler.sql) – her tablo için Listele / Ekle / Güncelle / Sil |
| 5 | Trigger ve index | **5 trigger** ([`03_Triggerlar.sql`](Database/03_Triggerlar.sql)), **9 index** ([`02_Indexler.sql`](Database/02_Indexler.sql)) |
| 6 | Özel sorgular | **7 rapor** ([`05_Ozel_Sorgular.sql`](Database/05_Ozel_Sorgular.sql)) – en pahalı ürün, en çok ürün alan müşteri vb. |
| 7 | Görsel programlama | C# Windows Forms arayüzü |
| 8 | GitHub + README | Bu dosya 🙂 |

---

## 🗂️ Veritabanı İlişki Diyagramı

![ER Diyagramı](docs/ER_Diyagrami.png)

<details>
<summary><b>Mermaid sürümü (GitHub üzerinde otomatik çizilir)</b></summary>

```mermaid
erDiagram
    Kategoriler ||--o{ Urunler : "içerir"
    Musteriler  ||--o{ Siparisler : "verir"
    Siparisler  ||--|{ SiparisDetaylari : "kalemleri"
    Urunler     ||--o{ SiparisDetaylari : "satılır"
    Urunler     ||--o{ StokHareketleri : "hareket görür"

    Kategoriler {
        int KategoriID PK
        nvarchar KategoriAdi UK
        nvarchar Aciklama
    }
    Urunler {
        int UrunID PK
        nvarchar UrunAdi
        int KategoriID FK
        decimal KgFiyati
        decimal StokKg
        decimal MinStokKg
        bit AktifMi
        datetime EklenmeTarihi
    }
    Musteriler {
        int MusteriID PK
        nvarchar Ad
        nvarchar Soyad
        nvarchar Telefon UK
        nvarchar Adres
        datetime KayitTarihi
    }
    Siparisler {
        int SiparisID PK
        int MusteriID FK
        datetime SiparisTarihi
        decimal ToplamTutar
        nvarchar Durum
    }
    SiparisDetaylari {
        int DetayID PK
        int SiparisID FK
        int UrunID FK
        decimal MiktarKg
        decimal BirimFiyat
        decimal AraToplam "hesaplanan"
    }
    StokHareketleri {
        int HareketID PK
        int UrunID FK
        nvarchar HareketTipi "Giriş / Çıkış / İade"
        decimal MiktarKg
        datetime Tarih
        nvarchar Aciklama
    }
```

</details>

---

## ⚙️ Triggerlar

| Trigger | Tablo | Ne yapar? |
|---------|-------|-----------|
| `trg_StokHareketi_Giris` | StokHareketleri | Stok girişi yapılınca ürünün stoğunu artırır |
| `trg_SiparisDetay_Ekle` | SiparisDetaylari | Stok yeterli mi kontrol eder, stoktan düşer, "Çıkış" hareketi yazar, sipariş toplamını hesaplar |
| `trg_SiparisDetay_Guncelle` | SiparisDetaylari | Miktar değişince farkı stoğa yansıtır, toplamı yeniden hesaplar |
| `trg_SiparisDetay_Sil` | SiparisDetaylari | Siparişten çıkarılan ürünü stoğa iade eder |
| `trg_Siparis_Iptal` | Siparisler | Sipariş "İptal" olunca tüm ürünleri stoğa geri ekler |

```mermaid
flowchart LR
    A[Siparişe ürün eklendi] --> B{Stok yeterli mi?}
    B -- Hayır --> C[❌ Hata: Yetersiz stok]
    B -- Evet --> D[Stoktan düş]
    D --> E[Stok hareketine 'Çıkış' yaz]
    E --> F[Sipariş toplamını güncelle]
```

## 🚀 Indexler

| Index | Amaç |
|-------|------|
| `IX_Urunler_UrunAdi` | Ürün adına göre hızlı arama |
| `IX_Urunler_KategoriID` | Ürün–kategori JOIN'leri |
| `IX_Musteriler_AdSoyad` | Müşteri arama |
| `UX_Musteriler_Telefon` | Aynı telefonun iki kez kaydedilmesini engeller (filtered unique) |
| `IX_Siparisler_MusteriID` | Müşterinin siparişleri |
| `IX_Siparisler_SiparisTarihi` | Tarih bazlı raporlar (aylık ciro, günlük özet) |
| `IX_SiparisDetaylari_SiparisID` | Sipariş detay listesi |
| `IX_SiparisDetaylari_UrunID` | Ürün bazlı satış raporları |
| `IX_StokHareketleri_UrunID_Tarih` | Ürünün stok geçmişi |

## 📊 Özel Sorgular (Raporlar)

| Procedure | Rapor |
|-----------|-------|
| `sp_RaporEnPahaliUrun` | 💎 En pahalı ürün |
| `sp_RaporEnCokUrunAlanMusteri` | 🏆 En çok ürün satın alan müşteri |
| `sp_RaporEnCokSatanUrunler` | 🔥 En çok satan 5 ürün |
| `sp_RaporHicSatilmayanUrunler` | 😴 Hiç satılmamış ürünler |
| `sp_RaporKategoriSatislari` | 📦 Kategori bazlı satış ve ciro |
| `sp_RaporAylikCiro` | 📅 Aylık ciro ve ortalama sepet |
| `sp_RaporKritikStok` | ⚠ Kritik stoktaki ürünler |

---

## 🖼️ Ekran Görüntüleri

> Uygulamayı çalıştırdıktan sonra ekran görüntülerini `docs/ekran-goruntuleri/` klasörüne koyup aşağıdaki satırları güncelleyin.

| Ana Ekran | Siparişler |
|:---:|:---:|
| ![Ana Ekran](docs/ekran-goruntuleri/ana-ekran.png) | ![Siparişler](docs/ekran-goruntuleri/siparisler.png) |
| **Ürünler** | **Raporlar** |
| ![Ürünler](docs/ekran-goruntuleri/urunler.png) | ![Raporlar](docs/ekran-goruntuleri/raporlar.png) |

---

## 🛠️ Kurulum

### Gereksinimler
- Windows 10 / 11
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (".NET masaüstü geliştirme" iş yükü ile)
- [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) (Express sürümü yeterli) ve SQL Server Management Studio (SSMS)

### 1) Veritabanını oluşturun
1. SSMS'i açıp SQL Server'a bağlanın.
2. `Database/00_Tum_Kurulum.sql` dosyasını açın ve **F5** ile çalıştırın.
   (İsterseniz `01` → `06` arasındaki dosyaları sırayla da çalıştırabilirsiniz.)
3. `KuruyemisDB` veritabanı; tablolar, indexler, triggerlar, procedure'ler ve örnek verilerle oluşur.

### 2) Bağlantı cümlesini ayarlayın
`KuruyemisOtomasyonu/Veri/Veritabani.cs` dosyasındaki `Server=` kısmını kendi SQL Server adınıza göre değiştirin:

```csharp
public static string BaglantiCumlesi =
    @"Server=.\SQLEXPRESS;Database=KuruyemisDB;Trusted_Connection=True;TrustServerCertificate=True;";
```

| Kurulum | Server değeri |
|---------|---------------|
| SQL Server Express | `.\SQLEXPRESS` |
| LocalDB (Visual Studio ile gelir) | `(localdb)\MSSQLLocalDB` |
| Tam sürüm (Developer vb.) | `.` veya `localhost` |

### 3) Uygulamayı çalıştırın
`KuruyemisOtomasyonu.sln` dosyasını Visual Studio ile açıp **F5**'e basın.

---

## 🧱 Proje Yapısı

```
KuruyemisOtomasyonu/
├── Database/                         # SQL scriptleri
│   ├── 00_Tum_Kurulum.sql            # Hepsi bir arada
│   ├── 01_Veritabani_ve_Tablolar.sql
│   ├── 02_Indexler.sql
│   ├── 03_Triggerlar.sql
│   ├── 04_CRUD_StoredProcedureler.sql
│   ├── 05_Ozel_Sorgular.sql
│   └── 06_Ornek_Veriler.sql
├── docs/
│   ├── ER_Diyagrami.png              # İlişki diyagramı
│   └── ER_Diyagrami.dot              # Diyagramın Graphviz kaynağı
├── KuruyemisOtomasyonu/              # C# WinForms uygulaması
│   ├── Veri/Veritabani.cs            # Stored procedure çağıran veri katmanı
│   ├── Arayuz/                       # Tema ve ortak arayüz bileşenleri
│   └── Formlar/                      # Ana ekran, CRUD formları, sipariş ve rapor ekranları
└── KuruyemisOtomasyonu.sln
```

## 🔌 Stored Procedure Kullanımı (Örnek)

```csharp
var komut = new SqlCommand("sp_UrunEkle", baglanti)
{
    CommandType = CommandType.StoredProcedure   // Query değil!
};
komut.Parameters.AddWithValue("@UrunAdi", "Antep Fıstığı");
```

Uygulamadaki tüm çağrılar `Veri/Veritabani.cs` içindeki `TabloGetir`, `Calistir` ve `DegerGetir` metotlarıyla bu şekilde yapılır.
