using System.Data;
using KuruyemisOtomasyonu.Arayuz;
using KuruyemisOtomasyonu.Veri;

namespace KuruyemisOtomasyonu.Formlar
{
    
    public class AnaForm : Form
    {
        private readonly Label lblUrun = new();
        private readonly Label lblMusteri = new();
        private readonly Label lblBugunSiparis = new();
        private readonly Label lblBugunCiro = new();
        private readonly Label lblKritik = new();

        public AnaForm()
        {
            Text = "Kuruyemiş Otomasyonu";
            Size = new Size(1100, 700);
            MinimumSize = new Size(950, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.Arkaplan;
            Font = Tema.Yazi;

            
            var kartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 130,
                ColumnCount = 5,
                Padding = new Padding(20, 20, 20, 0)
            };
            for (int i = 0; i < 5; i++) kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            kartlar.Controls.Add(Kart("Aktif Ürün", lblUrun, Tema.Ana), 0, 0);
            kartlar.Controls.Add(Kart("Müşteri", lblMusteri, Tema.Koyu), 1, 0);
            kartlar.Controls.Add(Kart("Bugünkü Sipariş", lblBugunSiparis, Tema.Vurgu), 2, 0);
            kartlar.Controls.Add(Kart("Bugünkü Ciro", lblBugunCiro, Tema.Yesil), 3, 0);
            kartlar.Controls.Add(Kart("Kritik Stok", lblKritik, Tema.Kirmizi), 4, 0);

            
            var menu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(20)
            };
            for (int i = 0; i < 3; i++) menu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            for (int i = 0; i < 2; i++) menu.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            menu.Controls.Add(MenuButonu("🛒\nSiparişler", Tema.Yesil, () => new SiparisForm()), 0, 0);
            menu.Controls.Add(MenuButonu("🥜\nÜrünler", Tema.Ana, () => new UrunForm()), 1, 0);
            menu.Controls.Add(MenuButonu("👥\nMüşteriler", Tema.Koyu, () => new MusteriForm()), 2, 0);
            menu.Controls.Add(MenuButonu("🗂\nKategoriler", Tema.Gri, () => new KategoriForm()), 0, 1);
            menu.Controls.Add(MenuButonu("📦\nStok İşlemleri", Tema.Vurgu, () => new StokForm()), 1, 1);
            menu.Controls.Add(MenuButonu("📊\nRaporlar", Tema.Kirmizi, () => new RaporForm()), 2, 1);

            var altBilgi = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                Text = "Ayşe Melek Kuda Kuruyemiş Otomasyonu",
                ForeColor = Tema.Gri,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(menu);
            Controls.Add(altBilgi);
            Controls.Add(kartlar);
            Controls.Add(Tema.BaslikPaneli("Kuruyemiş Otomasyonu", DateTime.Now.ToString("dd MMMM yyyy, dddd")));
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            OzetiYenile();
        }

        private static Panel Kart(string baslik, Label deger, Color renk)
        {
            var kart = new Panel { Dock = DockStyle.Fill, BackColor = renk, Margin = new Padding(6), Padding = new Padding(14, 8, 14, 8) };
            deger.Dock = DockStyle.Fill;
            deger.Font = new Font("Segoe UI Semibold", 22F);
            deger.ForeColor = Color.White;
            deger.TextAlign = ContentAlignment.MiddleLeft;
            deger.Text = "-";
            var lbl = new Label
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = Color.FromArgb(240, 230, 215)
            };
            kart.Controls.Add(deger);
            kart.Controls.Add(lbl);
            return kart;
        }

        private Button MenuButonu(string metin, Color renk, Func<Form> formOlustur)
        {
            var btn = Tema.Buton(metin, renk);
            btn.Font = new Font("Segoe UI Semibold", 16F);
            btn.Margin = new Padding(10);
            btn.Click += (s, e) =>
            {
                using var form = formOlustur();
                form.ShowDialog(this);
                OzetiYenile(); 
            };
            return btn;
        }

        private void OzetiYenile()
        {
            Tema.Guvenli(() =>
            {
                DataTable t = Veritabani.TabloGetir("sp_PanelOzet");
                if (t.Rows.Count == 0) return;
                var r = t.Rows[0];
                lblUrun.Text = r["UrunSayisi"].ToString();
                lblMusteri.Text = r["MusteriSayisi"].ToString();
                lblBugunSiparis.Text = r["BugunSiparis"].ToString();
                lblBugunCiro.Text = Convert.ToDecimal(r["BugunCiro"]).ToString("N2") + " ₺";
                lblKritik.Text = r["KritikStok"].ToString();
            });
        }
    }
}
