using System.Data;
using KuruyemisOtomasyonu.Veri;
using static KuruyemisOtomasyonu.Veri.Veritabani;

namespace KuruyemisOtomasyonu.Formlar
{
    public class MusteriForm : TemelCrudForm
    {
        private readonly TextBox txtAd;
        private readonly TextBox txtSoyad;
        private readonly TextBox txtTelefon;
        private readonly TextBox txtAdres;

        protected override string IdKolonu => "MusteriID";

        public MusteriForm() : base("Müşteriler", true, "MusteriID", "AdSoyad")
        {
            txtAd = Alanlar.Metin("Ad *", 50);
            txtSoyad = Alanlar.Metin("Soyad *", 50);
            txtTelefon = Alanlar.Metin("Telefon (05XXXXXXXXX)", 15);
            txtAdres = Alanlar.Metin("Adres", 250, cokSatirli: true);

            // Telefona sadece rakam girilebilsin
            txtTelefon.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
            };
        }

        protected override DataTable VeriGetir(string arama) =>
            Veritabani.TabloGetir("sp_MusteriListele", P("@Arama", arama));

        protected override void Ekle() =>
            Veritabani.DegerGetir("sp_MusteriEkle",
                P("@Ad", Zorunlu(txtAd, "Ad")),
                P("@Soyad", Zorunlu(txtSoyad, "Soyad")),
                P("@Telefon", txtTelefon.Text.Trim()),
                P("@Adres", txtAdres.Text.Trim()));

        protected override void Guncelle() =>
            Veritabani.Calistir("sp_MusteriGuncelle",
                P("@MusteriID", SeciliID),
                P("@Ad", Zorunlu(txtAd, "Ad")),
                P("@Soyad", Zorunlu(txtSoyad, "Soyad")),
                P("@Telefon", txtTelefon.Text.Trim()),
                P("@Adres", txtAdres.Text.Trim()));

        protected override void Sil() =>
            Veritabani.Calistir("sp_MusteriSil", P("@MusteriID", SeciliID));

        protected override void SatirDoldur(DataGridViewRow satir)
        {
            txtAd.Text = satir.Cells["Ad"].Value?.ToString();
            txtSoyad.Text = satir.Cells["Soyad"].Value?.ToString();
            txtTelefon.Text = satir.Cells["Telefon"].Value?.ToString();
            txtAdres.Text = satir.Cells["Adres"].Value?.ToString();
        }

        protected override void AlanlariTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();
        }
    }
}
