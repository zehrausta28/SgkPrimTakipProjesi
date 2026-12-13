using System.Data;

namespace SgkPrimTakip
{
    // Çalışanlar ekranında kayıtlı olmayan bir işyeri yazıldığında açılan pencere.
    // İşyeri için zorunlu bilgiler: sicil no (tekil, kural 6), il/ilçe (kural 7), tehlike sınıfı (kural 8),
    // işveren (kural 5) ve açılış tarihi. Kayıtlı olmayan il/ilçe eklenebilir; kayıtlı olmayan işveren için
    // "Yeni işveren ekle" penceresi açılır. Kayıt trg_isyeri_log ile işlem günlüğüne yazılır (kural 24).
    public class YeniIsyeriForm : Form
    {
        static readonly System.Globalization.CultureInfo Tr = new("tr-TR");

        readonly TextBox txtSicil = new() { MaxLength = 20 };
        readonly TextBox txtUnvan = new() { MaxLength = 120 };
        readonly TextBox txtAdres = new() { MaxLength = 200 };
        readonly TextBox txtIl = Oneri();
        readonly TextBox txtIlce = Oneri();
        readonly ComboBox cmbTehlike = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        readonly TextBox txtIsveren = Oneri();
        readonly DateTimePicker dtpAcilis = new() { Format = DateTimePickerFormat.Short };

        readonly Dictionary<string, int> iller = new(StringComparer.Create(Tr, true));
        readonly Dictionary<string, int> ilceler = new(StringComparer.Create(Tr, true));
        readonly Dictionary<string, int> isverenler = new(StringComparer.Create(Tr, true));

        public int IsyeriId { get; private set; } = -1;
        public string Gosterim => txtUnvan.Text.Trim() + " (" + txtSicil.Text.Trim() + ")";

        static TextBox Oneri() => new()
        {
            AutoCompleteMode = AutoCompleteMode.SuggestAppend,
            AutoCompleteSource = AutoCompleteSource.CustomSource
        };

        static string Duzgun(string s) => Tr.TextInfo.ToTitleCase(s.Trim().ToLower(Tr));

        public YeniIsyeriForm(string yazilan)
        {
            Text = "Yeni işyeri ekle";
            Font = new Font("Segoe UI", 9.75F);
            ClientSize = new Size(470, 440);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            Controls.Add(new Label
            {
                Text = "Bu işyeri kayıtlı değil. Bilgilerini girerek ekleyebilirsiniz.",
                Left = 15, Top = 12, Width = 440, Height = 22, ForeColor = Color.DimGray
            });

            // Yazılan sicil no'ya benziyorsa sicil kutusuna, değilse unvana
            string y = (yazilan ?? "").Trim();
            if (System.Text.RegularExpressions.Regex.IsMatch(y, @"^\d[\d-]*$")) txtSicil.Text = y; else txtUnvan.Text = y;
            dtpAcilis.Value = DateTime.Today;

            int top = 48;
            void Satir(string etiket, Control c)
            {
                Controls.Add(new Label { Text = etiket, Left = 15, Top = top + 3, AutoSize = true });
                c.Left = 150; c.Top = top; c.Width = 300;
                Controls.Add(c);
                top += 38;
            }
            Satir("SGK sicil no", txtSicil);
            Satir("Unvan", txtUnvan);
            Satir("Adres", txtAdres);
            Satir("İl", txtIl);
            Satir("İlçe", txtIlce);
            Satir("Tehlike sınıfı", cmbTehlike);
            Satir("İşveren", txtIsveren);
            Satir("Açılış tarihi", dtpAcilis);

            var btnKaydet = new Button { Text = "Kaydet", Left = 150, Top = top + 10, Width = 120, Height = 34 };
            var btnIptal = new Button { Text = "İptal", Left = 280, Top = top + 10, Width = 100, Height = 34, DialogResult = DialogResult.Cancel };
            btnKaydet.Click += (s, e) => Kaydet();
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
            AcceptButton = btnKaydet;
            CancelButton = btnIptal;

            txtIl.TextChanged += (s, e) => Ortak.Guard(IlceOnerileri);
            Load += (s, e) => Ortak.Guard(Listeler);
            Shown += (s, e) => (txtSicil.Text == "" ? txtSicil : txtUnvan).Focus();
        }

        void Listeler()
        {
            var o = new AutoCompleteStringCollection();
            foreach (DataRow r in Db.Table("SELECT il_id, il_adi FROM il ORDER BY il_adi").Rows)
            { iller[r["il_adi"].ToString()] = Convert.ToInt32(r["il_id"]); o.Add(r["il_adi"].ToString()); }
            txtIl.AutoCompleteCustomSource = o;

            var dt = Db.Table("SELECT sinif_id, sinif_adi FROM tehlike_sinifi ORDER BY sinif_id");
            cmbTehlike.DisplayMember = "sinif_adi";
            cmbTehlike.ValueMember = "sinif_id";
            cmbTehlike.DataSource = dt;

            IsverenOnerileri();
        }

        void IsverenOnerileri()
        {
            isverenler.Clear();
            var o = new AutoCompleteStringCollection();
            foreach (DataRow r in Db.Table("SELECT v.kisi_id, k.ad || ' ' || k.soyad AS ad FROM isveren v JOIN kisi k ON k.kisi_id = v.kisi_id ORDER BY 2").Rows)
            { isverenler[r["ad"].ToString()] = Convert.ToInt32(r["kisi_id"]); o.Add(r["ad"].ToString()); }
            txtIsveren.AutoCompleteCustomSource = o;
        }

        void IlceOnerileri()
        {
            ilceler.Clear();
            var o = new AutoCompleteStringCollection();
            if (iller.TryGetValue(txtIl.Text.Trim(), out var ilId))
                foreach (DataRow r in Db.Table("SELECT ilce_id, ilce_adi FROM ilce WHERE il_id = @il ORDER BY ilce_adi", ("@il", ilId)).Rows)
                { ilceler[r["ilce_adi"].ToString()] = Convert.ToInt32(r["ilce_id"]); o.Add(r["ilce_adi"].ToString()); }
            txtIlce.AutoCompleteCustomSource = o;
        }

        void Kaydet() => Ortak.Guard(() =>
        {
            string sicil = txtSicil.Text.Trim(), unvan = txtUnvan.Text.Trim();
            if (sicil == "" || unvan == "") throw new Exception("SGK sicil no ve unvan boş bırakılamaz.");
            if (txtIl.Text.Trim() == "" || txtIlce.Text.Trim() == "") throw new Exception("İl ve ilçe boş bırakılamaz (kural 7).");
            if (txtIsveren.Text.Trim() == "") throw new Exception("İşveren adını yazın (kural 5).");
            if (dtpAcilis.Value.Date > DateTime.Today) throw new Exception("Açılış tarihi bugünden ileri bir tarih olamaz.");
            if (Convert.ToInt64(Db.Scalar("SELECT COUNT(*) FROM isyeri WHERE sicil_no = @s", ("@s", sicil))) > 0)
                throw new Exception("\"" + sicil + "\" sicil numarası başka bir işyerine ait (kural 6).");

            // İşveren (kayıtlı değilse "Yeni işveren ekle" penceresi)
            if (!isverenler.TryGetValue(txtIsveren.Text.Trim(), out var isverenId))
            {
                if (MessageBox.Show("\"" + txtIsveren.Text.Trim() + "\" adlı işveren kayıtlı değil.\n\nYeni işveren olarak eklensin mi?",
                                    "İşveren bulunamadı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                using var f = new YeniIsverenForm(txtIsveren.Text.Trim());
                if (f.ShowDialog(this) != DialogResult.OK) return;
                IsverenOnerileri();
                txtIsveren.Text = f.AdSoyad;
                isverenId = f.IsverenId;
            }

            // İl (kayıtlı değilse eklenir)
            if (!iller.TryGetValue(txtIl.Text.Trim(), out var ilId))
            {
                string il = Duzgun(txtIl.Text);
                if (MessageBox.Show("\"" + il + "\" adlı il kayıtlı değil.\n\nYeni il olarak eklensin mi?", "İl bulunamadı",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                ilId = Convert.ToInt32(Db.Scalar("INSERT INTO il (il_adi) VALUES (@a) RETURNING il_id", ("@a", il)));
                iller[il] = ilId;
                txtIl.Text = il;
            }

            // İlçe (seçili ilde kayıtlı değilse eklenir)
            IlceOnerileri();
            if (!ilceler.TryGetValue(txtIlce.Text.Trim(), out var ilceId))
            {
                string ilce = Duzgun(txtIlce.Text);
                if (MessageBox.Show("\"" + ilce + "\" adlı ilçe " + txtIl.Text.Trim() + " ilinde kayıtlı değil.\n\nYeni ilçe olarak eklensin mi?",
                                    "İlçe bulunamadı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                ilceId = Convert.ToInt32(Db.Scalar("INSERT INTO ilce (il_id, ilce_adi) VALUES (@il, @a) RETURNING ilce_id",
                                                   ("@il", ilId), ("@a", ilce)));
                txtIlce.Text = ilce;
            }

            IsyeriId = Convert.ToInt32(Db.Scalar(@"
                INSERT INTO isyeri (sicil_no, unvan, adres, ilce_id, tehlike_sinifi_id, isveren_id, acilis_tarihi)
                VALUES (@s, @u, @a, @ilce, @th, @iv, @ac::date) RETURNING isyeri_id",
                ("@s", sicil), ("@u", unvan), ("@a", txtAdres.Text.Trim()), ("@ilce", ilceId),
                ("@th", Convert.ToInt32(cmbTehlike.SelectedValue)), ("@iv", isverenId),
                ("@ac", DateOnly.FromDateTime(dtpAcilis.Value))));
            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
