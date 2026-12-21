using System.Data;
using Microsoft.Data.SqlClient;

namespace KuruyemisOtomasyonu.Arayuz
{
    
    public static class Tema
    {
        
        public static readonly Color Koyu       = Color.FromArgb(78, 52, 46);    
        public static readonly Color Ana        = Color.FromArgb(141, 90, 51);   
        public static readonly Color Vurgu      = Color.FromArgb(205, 150, 60);  
        public static readonly Color Yesil      = Color.FromArgb(104, 140, 60);  
        public static readonly Color Kirmizi    = Color.FromArgb(178, 64, 50);
        public static readonly Color Gri        = Color.FromArgb(120, 113, 108);
        public static readonly Color Arkaplan   = Color.FromArgb(250, 245, 238); 
        public static readonly Color Kart       = Color.White;

        public static readonly Font Yazi        = new("Segoe UI", 10F);
        public static readonly Font KalinYazi   = new("Segoe UI Semibold", 10F);
        public static readonly Font BaslikYazi  = new("Segoe UI Semibold", 16F);

        public static void FormuHazirla(Form form, string baslik, int genislik = 1150, int yukseklik = 680)
        {
            form.Text = baslik + " - Kuruyemiş Otomasyonu";
            form.Size = new Size(genislik, yukseklik);
            form.MinimumSize = new Size(900, 550);
            form.StartPosition = FormStartPosition.CenterParent;
            form.BackColor = Arkaplan;
            form.Font = Yazi;
        }

        public static Panel BaslikPaneli(string baslik, string altBaslik = null)
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Koyu, Padding = new Padding(20, 0, 20, 0) };
            var lbl = new Label
            {
                Text = "🥜  " + baslik,
                ForeColor = Color.White,
                Font = BaslikYazi,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(lbl);
            if (!string.IsNullOrEmpty(altBaslik))
            {
                var alt = new Label
                {
                    Text = altBaslik,
                    ForeColor = Color.FromArgb(230, 210, 180),
                    AutoSize = false,
                    Dock = DockStyle.Right,
                    Width = 420,
                    TextAlign = ContentAlignment.MiddleRight
                };
                panel.Controls.Add(alt);
            }
            return panel;
        }

        public static Button Buton(string metin, Color renk)
        {
            var btn = new Button
            {
                Text = metin,
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = KalinYazi,
                Height = 40,
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(renk, 0.15f);
            return btn;
        }

       
        public static DataGridView GridOlustur(params string[] gizliKolonlar)
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Kart,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 38,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                GridColor = Color.FromArgb(235, 225, 212),
                Tag = gizliKolonlar
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Ana;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = KalinYazi;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Ana;
            grid.DefaultCellStyle.SelectionBackColor = Vurgu;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 249, 243);
            grid.RowTemplate.Height = 32;

            grid.DataBindingComplete += (s, e) =>
            {
                var gizli = grid.Tag as string[] ?? Array.Empty<string>();
                foreach (DataGridViewColumn kolon in grid.Columns)
                {
                    if (gizli.Contains(kolon.Name)) kolon.Visible = false;
                    if (kolon.ValueType == typeof(decimal)) kolon.DefaultCellStyle.Format = "N2";
                    if (kolon.ValueType == typeof(DateTime)) kolon.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
                grid.ClearSelection();
            };
            return grid;
        }

        
        public static void ComboDoldur(ComboBox combo, DataTable tablo, string gosterilen, string deger)
        {
            combo.DataSource = null;
            combo.DisplayMember = gosterilen;
            combo.ValueMember = deger;
            combo.DataSource = tablo;
            combo.SelectedIndex = -1;
        }

        
        public static bool Guvenli(Action islem)
        {
            try
            {
                islem();
                return true;
            }
            catch (UyariException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                
                string mesaj = ex.Number == 2 || ex.Number == 53 || ex.Number == -1
                    ? "Veritabanına bağlanılamadı.\nVeri\\Veritabani.cs dosyasındaki bağlantı cümlesini kontrol edin.\n\n" + ex.Message
                    : ex.Errors.Count > 0 ? ex.Errors[0].Message : ex.Message;
                MessageBox.Show(mesaj, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }
    }

    
    public class UyariException : Exception
    {
        public UyariException(string mesaj) : base(mesaj) { }
    }
}
