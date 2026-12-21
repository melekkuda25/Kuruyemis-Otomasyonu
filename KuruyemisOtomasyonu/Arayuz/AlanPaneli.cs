namespace KuruyemisOtomasyonu.Arayuz
{
    /// <summary>
    /// Formların sağ tarafındaki giriş alanlarını alt alta dizen panel.
    /// Her alan "etiket + kontrol" şeklinde eklenir.
    /// </summary>
    public class AlanPaneli : TableLayoutPanel
    {
        public AlanPaneli()
        {
            Dock = DockStyle.Fill;
            ColumnCount = 1;
            GrowStyle = TableLayoutPanelGrowStyle.AddRows;
            AutoScroll = true;
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        }

        private void Ekle(Control kontrol)
        {
            RowStyles.Add(new RowStyle(SizeType.AutoSize));
            kontrol.Dock = DockStyle.Top;
            Controls.Add(kontrol);
        }

        private void EtiketEkle(string etiket)
        {
            Ekle(new Label
            {
                Text = etiket,
                AutoSize = false,
                Height = 24,
                Font = Tema.KalinYazi,
                ForeColor = Tema.Koyu,
                TextAlign = ContentAlignment.BottomLeft,
                Margin = new Padding(3, 8, 3, 0)
            });
        }

        public TextBox Metin(string etiket, int maksUzunluk = 100, bool cokSatirli = false)
        {
            EtiketEkle(etiket);
            var txt = new TextBox { MaxLength = maksUzunluk, Multiline = cokSatirli };
            if (cokSatirli) txt.Height = 60;
            Ekle(txt);
            return txt;
        }

        public NumericUpDown Sayi(string etiket, decimal maks, int ondalik = 2, decimal artis = 1)
        {
            EtiketEkle(etiket);
            var nud = new NumericUpDown
            {
                Maximum = maks,
                Minimum = 0,
                DecimalPlaces = ondalik,
                Increment = artis,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right
            };
            Ekle(nud);
            return nud;
        }

        public ComboBox Secim(string etiket)
        {
            EtiketEkle(etiket);
            var cmb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            Ekle(cmb);
            return cmb;
        }

        public Label Bilgi(string metin, Color renk)
        {
            var lbl = new Label
            {
                Text = metin,
                AutoSize = false,
                Height = 44,
                ForeColor = renk,
                Font = Tema.KalinYazi,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(3, 10, 3, 0)
            };
            Ekle(lbl);
            return lbl;
        }

        /// <summary>İkili buton satırı ekler.</summary>
        public void ButonSatiri(params Button[] butonlar)
        {
            var satir = new TableLayoutPanel
            {
                ColumnCount = butonlar.Length,
                RowCount = 1,
                Height = 50,
                Margin = new Padding(0, 6, 0, 0)
            };
            satir.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            foreach (var _ in butonlar)
                satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / butonlar.Length));
            for (int i = 0; i < butonlar.Length; i++)
                satir.Controls.Add(butonlar[i], i, 0);
            Ekle(satir);
        }
    }
}
