using System.Text.RegularExpressions;

namespace SgkPrimTakip
{
    // Kayıtlı olmayan bir meslek yazıldığında açılan pencere (meslek_kodu tablosu).
    // Meslek kodu tekildir (UNIQUE); aynı kod girilirse veritabanı reddeder.
    public class YeniMeslekForm : Form
    {
        readonly TextBox txtKod = new() { MaxLength = 10 };
        readonly TextBox txtAd = new() { MaxLength = 80 };

        public int MeslekId { get; private set; } = -1;
        public string Gosterim => txtAd.Text.Trim() + " (" + txtKod.Text.Trim() + ")";

        public YeniMeslekForm(string yazilan)
        {
            Text = "Yeni meslek ekle";
            Font = new Font("Segoe UI", 9.75F);
            ClientSize = new Size(420, 200);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            Controls.Add(new Label
            {
                Text = "Bu meslek kayıtlı değil. Kodunu ve adını girerek ekleyebilirsiniz.",
                Left = 15, Top = 12, Width = 395, Height = 22, ForeColor = Color.DimGray
            });

            // Yazılan bir meslek koduna benziyorsa kod, değilse ad kutusuna yerleştir
            string y = (yazilan ?? "").Trim();
            if (Regex.IsMatch(y, @"^\d{4}\.\d{2}$")) txtKod.Text = y; else txtAd.Text = y;

            Controls.Add(new Label { Text = "Meslek kodu", Left = 15, Top = 53, AutoSize = true });
            txtKod.Left = 140; txtKod.Top = 50; txtKod.Width = 260; Controls.Add(txtKod);
            Controls.Add(new Label { Text = "ör. 2512.01", Left = 140, Top = 77, AutoSize = true, ForeColor = Color.DimGray });
            Controls.Add(new Label { Text = "Meslek adı", Left = 15, Top = 105, AutoSize = true });
            txtAd.Left = 140; txtAd.Top = 102; txtAd.Width = 260; Controls.Add(txtAd);

            var btnKaydet = new Button { Text = "Kaydet", Left = 140, Top = 148, Width = 120, Height = 34 };
            var btnIptal = new Button { Text = "İptal", Left = 270, Top = 148, Width = 100, Height = 34, DialogResult = DialogResult.Cancel };
            btnKaydet.Click += (s, e) => Kaydet();
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
            AcceptButton = btnKaydet;
            CancelButton = btnIptal;
            Shown += (s, e) => (txtKod.Text == "" ? txtKod : txtAd).Focus();
        }

        void Kaydet()
        {
            string kod = txtKod.Text.Trim(), ad = txtAd.Text.Trim();
            if (kod == "" || ad == "")
            {
                MessageBox.Show("Meslek kodu ve adı boş bırakılamaz.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Ortak.Guard(() =>
            {
                MeslekId = Convert.ToInt32(Db.Scalar(
                    "INSERT INTO meslek_kodu (kod, meslek_adi) VALUES (@k, @a) RETURNING meslek_id",
                    ("@k", kod), ("@a", ad)));
                DialogResult = DialogResult.OK;
                Close();
            });
        }
    }
}
