using System.Data;
using KuruyemisOtomasyonu.Arayuz;
using KuruyemisOtomasyonu.Veri;
using static KuruyemisOtomasyonu.Veri.Veritabani;

namespace KuruyemisOtomasyonu.Formlar
{
    /// <summary>
    /// Stok girişleri ve tüm stok hareketleri.
    /// Siparişlerden kaynaklanan Çıkış / İade hareketleri triggerlar tarafından otomatik yazılır.
    /// </summary>
    public class StokForm : TemelCrudForm
    {
        private readonly ComboBox cmbUrun;
        private readonly NumericUpDown nudMiktar;
        private readonly TextBox txtAciklama;

        protected override string IdKolonu => "No";

        public StokForm() : base("Stok İşlemleri", false)
        {
            cmbUrun = Alanlar.Secim("Ürün *");
            nudMiktar = Alanlar.Sayi("Giriş Miktarı (kg) *", 100000, 2, 1);
            txtAciklama = Alanlar.Metin("Açıklama (ör. tedarikçi, fatura no)", 200);
            Alanlar.Bilgi("ℹ Sadece \"Giriş\" hareketleri silinebilir.\nÇıkış/İade kayıtları siparişlerden gelir.", Tema.Gri);

            BtnEkle.Text = "➕ Stok Girişi";
            BtnSil.Text = "🗑 Girişi Sil";
            BtnGuncelle.Visible = false; // Stok hareketleri güncellenmez, silinip yeniden girilir

            Grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || Grid.Columns[e.ColumnIndex].Name != "Hareket") return;
                e.CellStyle.ForeColor = e.Value?.ToString() switch
                {
                    "Giriş" => Tema.Yesil,
                    "Çıkış" => Tema.Kirmizi,
                    _ => Tema.Vurgu
                };
                e.CellStyle.Font = Tema.KalinYazi;
            };
        }

        protected override void OnLoad(EventArgs e)
        {
            Tema.Guvenli(() => Tema.ComboDoldur(cmbUrun,
                Veritabani.TabloGetir("sp_UrunListele"), "Ürün Adı", "UrunID"));
            base.OnLoad(e);
        }

        protected override DataTable VeriGetir(string arama) =>
            Veritabani.TabloGetir("sp_StokHareketListele");

        protected override void Ekle() =>
            Veritabani.Calistir("sp_StokGirisi",
                P("@UrunID", SecimZorunlu(cmbUrun, "ürün")),
                P("@MiktarKg", SifirdanBuyuk(nudMiktar, "Giriş Miktarı")),
                P("@Aciklama", txtAciklama.Text.Trim()));

        protected override void Guncelle() { }

        protected override void Sil() =>
            Veritabani.Calistir("sp_StokHareketSil", P("@HareketID", SeciliID));

        protected override void SatirDoldur(DataGridViewRow satir) { }

        protected override void AlanlariTemizle()
        {
            cmbUrun.SelectedIndex = -1;
            nudMiktar.Value = 0;
            txtAciklama.Clear();
        }
    }
}
