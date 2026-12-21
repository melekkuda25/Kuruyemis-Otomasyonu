using System.Data;
using KuruyemisOtomasyonu.Veri;
using static KuruyemisOtomasyonu.Veri.Veritabani;

namespace KuruyemisOtomasyonu.Formlar
{
    public class KategoriForm : TemelCrudForm
    {
        private readonly TextBox txtAd;
        private readonly TextBox txtAciklama;

        protected override string IdKolonu => "KategoriID";

        public KategoriForm() : base("Kategoriler", false, "KategoriID")
        {
            txtAd = Alanlar.Metin("Kategori Adı *", 50);
            txtAciklama = Alanlar.Metin("Açıklama", 200, cokSatirli: true);
        }

        protected override DataTable VeriGetir(string arama) =>
            Veritabani.TabloGetir("sp_KategoriListele");

        protected override void Ekle() =>
            Veritabani.DegerGetir("sp_KategoriEkle",
                P("@KategoriAdi", Zorunlu(txtAd, "Kategori Adı")),
                P("@Aciklama", txtAciklama.Text.Trim()));

        protected override void Guncelle() =>
            Veritabani.Calistir("sp_KategoriGuncelle",
                P("@KategoriID", SeciliID),
                P("@KategoriAdi", Zorunlu(txtAd, "Kategori Adı")),
                P("@Aciklama", txtAciklama.Text.Trim()));

        protected override void Sil() =>
            Veritabani.Calistir("sp_KategoriSil", P("@KategoriID", SeciliID));

        protected override void SatirDoldur(DataGridViewRow satir)
        {
            txtAd.Text = satir.Cells["Kategori Adı"].Value?.ToString();
            txtAciklama.Text = satir.Cells["Açıklama"].Value?.ToString();
        }

        protected override void AlanlariTemizle()
        {
            txtAd.Clear();
            txtAciklama.Clear();
        }
    }
}
