using System.Data;
using KuruyemisOtomasyonu.Arayuz;
using KuruyemisOtomasyonu.Veri;
using static KuruyemisOtomasyonu.Veri.Veritabani;

namespace KuruyemisOtomasyonu.Formlar
{
    public class UrunForm : TemelCrudForm
    {
        private readonly TextBox txtAd;
        private readonly ComboBox cmbKategori;
        private readonly NumericUpDown nudFiyat;
        private readonly NumericUpDown nudBaslangicStok;
        private readonly NumericUpDown nudMinStok;

        protected override string IdKolonu => "UrunID";

        public UrunForm() : base("Ürünler", true, "UrunID", "KategoriID")
        {
            txtAd = Alanlar.Metin("Ürün Adı *", 100);
            cmbKategori = Alanlar.Secim("Kategori *");
            nudFiyat = Alanlar.Sayi("Kg Fiyatı (₺) *", 100000, 2, 10);
            nudBaslangicStok = Alanlar.Sayi("Başlangıç Stoğu (kg) - sadece eklerken", 100000, 2, 1);
            nudMinStok = Alanlar.Sayi("Minimum Stok (kg)", 100000, 2, 1);
            nudMinStok.Value = 5;
            Alanlar.Bilgi("ℹ Stok miktarı \"Stok İşlemleri\" ekranından\nveya siparişlerle otomatik değişir.", Tema.Gri);

            Grid.CellFormatting += (s, e) =>
            {
                // Kritik stoktaki ürünleri kırmızı göster
                if (e.RowIndex >= 0 && Grid.Columns[e.ColumnIndex].Name == "Stok Durumu"
                    && e.Value?.ToString()?.Contains("Kritik") == true)
                {
                    e.CellStyle.ForeColor = Tema.Kirmizi;
                    e.CellStyle.Font = Tema.KalinYazi;
                }
            };
        }

        protected override void OnLoad(EventArgs e)
        {
            Tema.Guvenli(() => Tema.ComboDoldur(cmbKategori,
                Veritabani.TabloGetir("sp_KategoriListele"), "Kategori Adı", "KategoriID"));
            base.OnLoad(e);
        }

        protected override DataTable VeriGetir(string arama) =>
            Veritabani.TabloGetir("sp_UrunListele", P("@Arama", arama));

        protected override void Ekle() =>
            Veritabani.DegerGetir("sp_UrunEkle",
                P("@UrunAdi", Zorunlu(txtAd, "Ürün Adı")),
                P("@KategoriID", SecimZorunlu(cmbKategori, "kategori")),
                P("@KgFiyati", SifirdanBuyuk(nudFiyat, "Kg Fiyatı")),
                P("@BaslangicStok", nudBaslangicStok.Value),
                P("@MinStokKg", nudMinStok.Value));

        protected override void Guncelle() =>
            Veritabani.Calistir("sp_UrunGuncelle",
                P("@UrunID", SeciliID),
                P("@UrunAdi", Zorunlu(txtAd, "Ürün Adı")),
                P("@KategoriID", SecimZorunlu(cmbKategori, "kategori")),
                P("@KgFiyati", SifirdanBuyuk(nudFiyat, "Kg Fiyatı")),
                P("@MinStokKg", nudMinStok.Value));

        protected override void Sil() =>
            Veritabani.Calistir("sp_UrunSil", P("@UrunID", SeciliID));

        protected override void SatirDoldur(DataGridViewRow satir)
        {
            txtAd.Text = satir.Cells["Ürün Adı"].Value?.ToString();
            cmbKategori.SelectedValue = satir.Cells["KategoriID"].Value;
            nudFiyat.Value = Convert.ToDecimal(satir.Cells["Kg Fiyatı (₺)"].Value);
            nudMinStok.Value = Convert.ToDecimal(satir.Cells["Min. Stok (kg)"].Value);
            nudBaslangicStok.Value = 0;
            nudBaslangicStok.Enabled = false;
        }

        protected override void AlanlariTemizle()
        {
            txtAd.Clear();
            cmbKategori.SelectedIndex = -1;
            nudFiyat.Value = 0;
            nudBaslangicStok.Value = 0;
            nudBaslangicStok.Enabled = true;
            nudMinStok.Value = 5;
        }
    }
}
