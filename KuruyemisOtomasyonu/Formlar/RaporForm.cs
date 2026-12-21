using KuruyemisOtomasyonu.Arayuz;
using KuruyemisOtomasyonu.Veri;

namespace KuruyemisOtomasyonu.Formlar
{
    public class RaporForm : Form
    {
        private readonly DataGridView grid = Tema.GridOlustur();
        private readonly Label lblBaslik = new()
        {
            Dock = DockStyle.Top,
            Height = 50,
            Font = new Font("Segoe UI Semibold", 14F),
            ForeColor = Tema.Koyu,
            TextAlign = ContentAlignment.MiddleLeft,
            Text = "Soldan bir rapor seçin"
        };
        private readonly Label lblAciklama = new()
        {
            Dock = DockStyle.Top,
            Height = 30,
            ForeColor = Tema.Gri,
            TextAlign = ContentAlignment.TopLeft
        };

        private static readonly (string Metin, string Prosedur, string Aciklama)[] Raporlar =
        {
            ("💎 En Pahalı Ürün",            "sp_RaporEnPahaliUrun",         "Kg fiyatı en yüksek olan aktif ürün(ler)."),
            ("🏆 En Çok Ürün Alan Müşteri",  "sp_RaporEnCokUrunAlanMusteri", "Toplamda en fazla kg ürün satın alan müşteri (iptaller hariç)."),
            ("🔥 En Çok Satan 5 Ürün",       "sp_RaporEnCokSatanUrunler",    "Satılan toplam kg'a göre ilk 5 ürün."),
            ("😴 Hiç Satılmayan Ürünler",    "sp_RaporHicSatilmayanUrunler", "Henüz hiçbir siparişte yer almamış ürünler."),
            ("📦 Kategori Bazlı Satış",      "sp_RaporKategoriSatislari",    "Her kategoriden satılan miktar ve ciro."),
            ("📅 Aylık Ciro",                "sp_RaporAylikCiro",            "Aylara göre sipariş sayısı, ciro ve ortalama sepet tutarı."),
            ("⚠ Kritik Stok",                "sp_RaporKritikStok",           "Stoğu minimum seviyenin altına düşmüş ürünler.")
        };

        public RaporForm()
        {
            Tema.FormuHazirla(this, "Raporlar", 1150, 640);

            var menu = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 280,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Tema.Kart,
                Padding = new Padding(12)
            };
            foreach (var r in Raporlar)
            {
                var btn = Tema.Buton(r.Metin, Tema.Ana);
                btn.Dock = DockStyle.None;
                btn.Width = 250;
                btn.Height = 48;
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Click += (s, e) => RaporGoster(r.Metin, r.Prosedur, r.Aciklama);
                menu.Controls.Add(btn);
            }

            var icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20) };
            icerik.Controls.Add(grid);
            icerik.Controls.Add(lblAciklama);
            icerik.Controls.Add(lblBaslik);

            Controls.Add(icerik);
            Controls.Add(menu);
            Controls.Add(Tema.BaslikPaneli("", ""));
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            var ilk = Raporlar[0];
            RaporGoster(ilk.Metin, ilk.Prosedur, ilk.Aciklama);
        }

        private void RaporGoster(string baslik, string prosedur, string aciklama)
        {
            Tema.Guvenli(() =>
            {
                grid.DataSource = Veritabani.TabloGetir(prosedur);
                lblBaslik.Text = baslik;
                lblAciklama.Text = $"{aciklama}   (Procedure: {prosedur})";
            });
        }
    }
}
