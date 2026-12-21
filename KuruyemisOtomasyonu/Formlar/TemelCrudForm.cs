using System.Data;
using KuruyemisOtomasyonu.Arayuz;

namespace KuruyemisOtomasyonu.Formlar
{
    
    public abstract class TemelCrudForm : Form
    {
        protected readonly DataGridView Grid;
        protected readonly TextBox AramaKutusu = new() { PlaceholderText = "🔍  Aramak için yazın..." };
        protected readonly AlanPaneli Alanlar = new();
        protected readonly Button BtnEkle = Tema.Buton("➕ Ekle", Tema.Yesil);
        protected readonly Button BtnGuncelle = Tema.Buton("✏️ Güncelle", Tema.Vurgu);
        protected readonly Button BtnSil = Tema.Buton("🗑 Sil", Tema.Kirmizi);
        protected readonly Button BtnTemizle = Tema.Buton("Temizle", Tema.Gri);

       
        protected int? SeciliID;

        
        protected abstract string IdKolonu { get; }

        protected abstract DataTable VeriGetir(string arama);
        protected abstract void Ekle();
        protected abstract void Guncelle();
        protected abstract void Sil();
        protected abstract void SatirDoldur(DataGridViewRow satir);
        protected abstract void AlanlariTemizle();

        protected TemelCrudForm(string baslik, bool aramaVar, params string[] gizliKolonlar)
        {
            Tema.FormuHazirla(this, baslik);
            Grid = Tema.GridOlustur(gizliKolonlar);

            
            var sol = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15) };
            var aramaPanel = new Panel { Dock = DockStyle.Top, Height = 42, Visible = aramaVar };
            AramaKutusu.Dock = DockStyle.Top;
            AramaKutusu.Font = new Font("Segoe UI", 11F);
            aramaPanel.Controls.Add(AramaKutusu);
            sol.Controls.Add(Grid);
            sol.Controls.Add(aramaPanel);

            
            var sag = new Panel { Dock = DockStyle.Right, Width = 340, BackColor = Tema.Kart, Padding = new Padding(15) };
            var butonlar = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 100, ColumnCount = 2, RowCount = 2 };
            butonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            butonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            butonlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            butonlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            butonlar.Controls.Add(BtnEkle, 0, 0);
            butonlar.Controls.Add(BtnGuncelle, 1, 0);
            butonlar.Controls.Add(BtnSil, 0, 1);
            butonlar.Controls.Add(BtnTemizle, 1, 1);
            sag.Controls.Add(Alanlar);
            sag.Controls.Add(butonlar);

            
            Controls.Add(sol);
            Controls.Add(sag);
            Controls.Add(Tema.BaslikPaneli(baslik));

            
            AramaKutusu.TextChanged += (s, e) => Tema.Guvenli(Yenile);
            Grid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var satir = Grid.Rows[e.RowIndex];
                SeciliID = Convert.ToInt32(satir.Cells[IdKolonu].Value);
                SatirDoldur(satir);
            };
            BtnEkle.Click += (s, e) => { if (Tema.Guvenli(Ekle)) IslemSonrasi("Kayıt eklendi."); };
            BtnGuncelle.Click += (s, e) =>
            {
                if (!SecimVarMi()) return;
                if (Tema.Guvenli(Guncelle)) IslemSonrasi("Kayıt güncellendi.");
            };
            BtnSil.Click += (s, e) =>
            {
                if (!SecimVarMi()) return;
                if (MessageBox.Show("Seçili kaydı silmek istediğinize emin misiniz?", "Silme Onayı",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                if (Tema.Guvenli(Sil)) IslemSonrasi("Kayıt silindi.");
            };
            BtnTemizle.Click += (s, e) => Temizle();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Tema.Guvenli(Yenile);
        }

        protected void Yenile()
        {
            string arama = string.IsNullOrWhiteSpace(AramaKutusu.Text) ? null : AramaKutusu.Text.Trim();
            Grid.DataSource = VeriGetir(arama);
        }

        protected void Temizle()
        {
            SeciliID = null;
            Grid.ClearSelection();
            AlanlariTemizle();
        }

        private bool SecimVarMi()
        {
            if (SeciliID != null) return true;
            MessageBox.Show("Lütfen önce listeden bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private void IslemSonrasi(string mesaj)
        {
            Tema.Guvenli(Yenile);
            Temizle();
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
        protected static string Zorunlu(TextBox txt, string alanAdi)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Focus();
                throw new UyariException($"\"{alanAdi}\" alanı boş bırakılamaz.");
            }
            return txt.Text.Trim();
        }

        protected static int SecimZorunlu(ComboBox cmb, string alanAdi)
        {
            if (cmb.SelectedValue == null)
                throw new UyariException($"Lütfen bir {alanAdi} seçin.");
            return Convert.ToInt32(cmb.SelectedValue);
        }

        protected static decimal SifirdanBuyuk(NumericUpDown nud, string alanAdi)
        {
            if (nud.Value <= 0)
                throw new UyariException($"\"{alanAdi}\" sıfırdan büyük olmalıdır.");
            return nud.Value;
        }
    }
}
