using System.Data;
using KuruyemisOtomasyonu.Arayuz;
using KuruyemisOtomasyonu.Veri;
using static KuruyemisOtomasyonu.Veri.Veritabani;

namespace KuruyemisOtomasyonu.Formlar
{
    
    public class SiparisForm : Form
    {
        private readonly DataGridView gridSiparis = Tema.GridOlustur("MusteriID");
        private readonly DataGridView gridDetay = Tema.GridOlustur("DetayID", "UrunID");

        private readonly AlanPaneli siparisAlanlari = new();
        private readonly AlanPaneli detayAlanlari = new();

        private readonly ComboBox cmbMusteri;
        private readonly ComboBox cmbDurum;
        private readonly ComboBox cmbUrun;
        private readonly NumericUpDown nudMiktar;
        private readonly Label lblSecili;
        private readonly Label lblToplam;

        private readonly SplitContainer bolme = new()
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            BackColor = Tema.Arkaplan,
            SplitterWidth = 8
        };

        private int? seciliSiparisID;
        private int? seciliDetayID;

        public SiparisForm()
        {
            Tema.FormuHazirla(this, "Siparişler", 1200, 760);

            
            cmbMusteri = siparisAlanlari.Secim("Müşteri *");
            cmbDurum = siparisAlanlari.Secim("Durum");
            cmbDurum.Items.AddRange(new object[] { "Hazırlanıyor", "Teslim Edildi", "İptal" });
            var btnYeni = Tema.Buton("➕ Yeni Sipariş", Tema.Yesil);
            var btnGuncelle = Tema.Buton("✏️ Güncelle", Tema.Vurgu);
            var btnSil = Tema.Buton("🗑 Siparişi Sil", Tema.Kirmizi);
            var btnTemizle = Tema.Buton("Temizle", Tema.Gri);
            siparisAlanlari.ButonSatiri(btnYeni, btnGuncelle);
            siparisAlanlari.ButonSatiri(btnSil, btnTemizle);
            lblSecili = siparisAlanlari.Bilgi("Seçili sipariş yok", Tema.Gri);

            bolme.Panel1.Controls.Add(Bolum("📋 Siparişler", gridSiparis, siparisAlanlari));

            
            cmbUrun = detayAlanlari.Secim("Ürün *");
            nudMiktar = detayAlanlari.Sayi("Miktar (kg) *", 1000, 2, 0.25m);
            var btnUrunEkle = Tema.Buton("➕ Ürün Ekle", Tema.Yesil);
            var btnMiktar = Tema.Buton("✏️ Miktarı Değiştir", Tema.Vurgu);
            var btnUrunCikar = Tema.Buton("🗑 Ürünü Çıkar", Tema.Kirmizi);
            detayAlanlari.ButonSatiri(btnUrunEkle, btnMiktar);
            detayAlanlari.ButonSatiri(btnUrunCikar);
            lblToplam = detayAlanlari.Bilgi("Toplam: 0,00 ₺", Tema.Koyu);
            lblToplam.Font = new Font("Segoe UI Semibold", 15F);

            bolme.Panel2.Controls.Add(Bolum("🛒 Siparişin Ürünleri", gridDetay, detayAlanlari));

            Controls.Add(bolme);
            Controls.Add(Tema.BaslikPaneli("Siparişler", ""));

            
            gridSiparis.CellClick += (s, e) => { if (e.RowIndex >= 0) SiparisSec(gridSiparis.Rows[e.RowIndex]); };
            gridDetay.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var satir = gridDetay.Rows[e.RowIndex];
                seciliDetayID = Convert.ToInt32(satir.Cells["DetayID"].Value);
                cmbUrun.SelectedValue = satir.Cells["UrunID"].Value;
                nudMiktar.Value = Convert.ToDecimal(satir.Cells["Miktar (kg)"].Value);
            };
            gridSiparis.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || gridSiparis.Columns[e.ColumnIndex].Name != "Durum") return;
                e.CellStyle.ForeColor = e.Value?.ToString() switch
                {
                    "Teslim Edildi" => Tema.Yesil,
                    "İptal" => Tema.Kirmizi,
                    _ => Tema.Vurgu
                };
                e.CellStyle.Font = Tema.KalinYazi;
            };

            btnYeni.Click += (s, e) => YeniSiparis();
            btnGuncelle.Click += (s, e) => SiparisGuncelle();
            btnSil.Click += (s, e) => SiparisSil();
            btnTemizle.Click += (s, e) => SiparisSecimTemizle();
            btnUrunEkle.Click += (s, e) => UrunEkle();
            btnMiktar.Click += (s, e) => MiktarDegistir();
            btnUrunCikar.Click += (s, e) => UrunCikar();
        }

        
        private static Control Bolum(string baslik, DataGridView grid, AlanPaneli alanlar)
        {
            var kap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 8, 15, 8) };
            var sol = new Panel { Dock = DockStyle.Fill };
            var lbl = new Label
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 30,
                Font = Tema.KalinYazi,
                ForeColor = Tema.Koyu,
                TextAlign = ContentAlignment.MiddleLeft
            };
            sol.Controls.Add(grid);
            sol.Controls.Add(lbl);

            var sag = new Panel { Dock = DockStyle.Right, Width = 340, BackColor = Tema.Kart, Padding = new Padding(12, 4, 12, 4) };
            sag.Controls.Add(alanlar);

            var bosluk = new Panel { Dock = DockStyle.Right, Width = 12 };

            kap.Controls.Add(sol);
            kap.Controls.Add(bosluk);
            kap.Controls.Add(sag);
            return kap;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            bolme.SplitterDistance = (bolme.Height - bolme.SplitterWidth) / 2;
            Tema.Guvenli(() =>
            {
                Tema.ComboDoldur(cmbMusteri, Veritabani.TabloGetir("sp_MusteriListele"), "AdSoyad", "MusteriID");
                Tema.ComboDoldur(cmbUrun, Veritabani.TabloGetir("sp_UrunListele"), "Ürün Adı", "UrunID");
                SiparisleriYenile();
            });
            DetayAlaniAktif(false);
        }

        

        private void SiparisleriYenile()
        {
            gridSiparis.DataSource = Veritabani.TabloGetir("sp_SiparisListele");
        }

        private void SiparisSec(DataGridViewRow satir)
        {
            seciliSiparisID = Convert.ToInt32(satir.Cells["Sipariş No"].Value);
            cmbMusteri.SelectedValue = satir.Cells["MusteriID"].Value;
            cmbDurum.SelectedItem = satir.Cells["Durum"].Value?.ToString();
            lblSecili.Text = $"Seçili: Sipariş #{seciliSiparisID}";
            lblSecili.ForeColor = Tema.Ana;
            DetayAlaniAktif(cmbDurum.SelectedItem?.ToString() != "İptal");
            Tema.Guvenli(DetaylariYenile);
        }

        private void YeniSiparis()
        {
            Tema.Guvenli(() =>
            {
                if (cmbMusteri.SelectedValue == null)
                    throw new UyariException("Yeni sipariş için önce müşteri seçin.");

                int yeniID = Convert.ToInt32(Veritabani.DegerGetir("sp_SiparisEkle",
                    P("@MusteriID", cmbMusteri.SelectedValue)));

                SiparisleriYenile();
                SatiriSec(yeniID);
                MessageBox.Show($"Sipariş #{yeniID} oluşturuldu.\nŞimdi alttaki bölümden ürün ekleyebilirsiniz.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void SiparisGuncelle()
        {
            if (!SiparisSeciliMi()) return;
            Tema.Guvenli(() =>
            {
                if (cmbMusteri.SelectedValue == null || cmbDurum.SelectedItem == null)
                    throw new UyariException("Müşteri ve durum seçilmelidir.");

                string durum = cmbDurum.SelectedItem.ToString();
                if (durum == "İptal" &&
                    MessageBox.Show("Sipariş iptal edilecek ve ürünler stoğa geri eklenecek. Emin misiniz?",
                        "İptal Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                int id = seciliSiparisID.Value;
                Veritabani.Calistir("sp_SiparisGuncelle",
                    P("@SiparisID", id),
                    P("@MusteriID", cmbMusteri.SelectedValue),
                    P("@Durum", durum));

                SiparisleriYenile();
                SatiriSec(id);
            });
        }

        private void SiparisSil()
        {
            if (!SiparisSeciliMi()) return;
            if (MessageBox.Show($"Sipariş #{seciliSiparisID} silinecek. Ürünler stoğa geri eklenecek. Emin misiniz?",
                    "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (Tema.Guvenli(() => Veritabani.Calistir("sp_SiparisSil", P("@SiparisID", seciliSiparisID))))
            {
                Tema.Guvenli(SiparisleriYenile);
                SiparisSecimTemizle();
            }
        }

        private void SiparisSecimTemizle()
        {
            seciliSiparisID = null;
            seciliDetayID = null;
            gridSiparis.ClearSelection();
            gridDetay.DataSource = null;
            cmbMusteri.SelectedIndex = -1;
            cmbDurum.SelectedIndex = -1;
            lblSecili.Text = "Seçili sipariş yok";
            lblSecili.ForeColor = Tema.Gri;
            lblToplam.Text = "Toplam: 0,00 ₺";
            DetayAlaniAktif(false);
        }

        
        private void SatiriSec(int siparisID)
        {
            foreach (DataGridViewRow satir in gridSiparis.Rows)
            {
                if (Convert.ToInt32(satir.Cells["Sipariş No"].Value) != siparisID) continue;
                satir.Selected = true;
                gridSiparis.FirstDisplayedScrollingRowIndex = satir.Index;
                SiparisSec(satir);
                return;
            }
        }

        

        private void DetaylariYenile()
        {
            if (seciliSiparisID == null) return;
            seciliDetayID = null;
            var tablo = Veritabani.TabloGetir("sp_SiparisDetayListele", P("@SiparisID", seciliSiparisID));
            gridDetay.DataSource = tablo;

            decimal toplam = tablo.AsEnumerable().Sum(r => r.Field<decimal>("Ara Toplam (₺)"));
            lblToplam.Text = $"Toplam: {toplam:N2} ₺";
        }

        private void UrunEkle()
        {
            if (!SiparisSeciliMi()) return;
            Tema.Guvenli(() =>
            {
                if (cmbUrun.SelectedValue == null) throw new UyariException("Lütfen bir ürün seçin.");
                if (nudMiktar.Value <= 0) throw new UyariException("Miktar sıfırdan büyük olmalıdır.");

                Veritabani.Calistir("sp_SiparisDetayEkle",
                    P("@SiparisID", seciliSiparisID),
                    P("@UrunID", cmbUrun.SelectedValue),
                    P("@MiktarKg", nudMiktar.Value));
                SonrakiIslem();
            });
        }

        private void MiktarDegistir()
        {
            if (!DetaySeciliMi()) return;
            Tema.Guvenli(() =>
            {
                if (nudMiktar.Value <= 0) throw new UyariException("Miktar sıfırdan büyük olmalıdır.");
                Veritabani.Calistir("sp_SiparisDetayGuncelle",
                    P("@DetayID", seciliDetayID),
                    P("@MiktarKg", nudMiktar.Value));
                SonrakiIslem();
            });
        }

        private void UrunCikar()
        {
            if (!DetaySeciliMi()) return;
            if (MessageBox.Show("Seçili ürün siparişten çıkarılsın mı?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            Tema.Guvenli(() =>
            {
                Veritabani.Calistir("sp_SiparisDetaySil", P("@DetayID", seciliDetayID));
                SonrakiIslem();
            });
        }

        
        private void SonrakiIslem()
        {
            int id = seciliSiparisID.Value;
            cmbUrun.SelectedIndex = -1;
            nudMiktar.Value = 0;
            SiparisleriYenile();
            SatiriSec(id);
        }

        

        private void DetayAlaniAktif(bool aktif) => detayAlanlari.Enabled = aktif;

        private bool SiparisSeciliMi()
        {
            if (seciliSiparisID != null) return true;
            MessageBox.Show("Lütfen önce listeden bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private bool DetaySeciliMi()
        {
            if (seciliDetayID != null) return true;
            MessageBox.Show("Lütfen önce siparişin ürünlerinden birini seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }
    }
}
