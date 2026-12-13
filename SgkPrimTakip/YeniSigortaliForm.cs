using System.Text.RegularExpressions;

namespace SgkPrimTakip
{
    // Kayıtlı olmayan bir sigortalı yazıldığında açılan pencere.
    // Kalıtım: kisi (üst tip) -> sigortali -> sigortali_4a / sigortali_4b (ayrık alt tipler).
    //   4/a sigortalı: sözleşme türü    4/b sigortalı: vergi no + faaliyet türü   (kural 3, 4)
    // Girilen TC sistemde zaten varsa (ör. bir işveren), kişi yeniden eklenmez; yalnızca
    // sigortalı olarak da eklenir (kural 2: bir kişi hem işveren hem sigortalı olabilir).
    public class YeniSigortaliForm : Form
    {
        readonly TextBox txtTc = new() { MaxLength = 11 };
        readonly TextBox txtAd = new() { MaxLength = 50 };
        readonly TextBox txtSoyad = new() { MaxLength = 50 };
        readonly DateTimePicker dtpDogum = new() { Format = DateTimePickerFormat.Short };
        readonly DateTimePicker dtpIlk = new() { Format = DateTimePickerFormat.Short };
        readonly RadioButton rb4a = new() { Text = "4/a (hizmet akdiyle)", Checked = true, AutoSize = true };
        readonly RadioButton rb4b = new() { Text = "4/b (kendi nam ve hesabına)", AutoSize = true };
        readonly Label lblSoz = new() { Text = "Sözleşme türü", AutoSize = true };
        readonly ComboBox cmbSoz = new() { DropDownStyle = ComboBoxStyle.DropDown };
        readonly Label lblVergi = new() { Text = "Vergi no", AutoSize = true };
        readonly TextBox txtVergi = new() { MaxLength = 10 };
        readonly Label lblFaaliyet = new() { Text = "Faaliyet türü", AutoSize = true };
        readonly TextBox txtFaaliyet = new() { MaxLength = 60 };

        public int SigortaliId { get; private set; } = -1;
        public string Gosterim => txtAd.Text.Trim() + " " + txtSoyad.Text.Trim() + " – " + txtTc.Text.Trim();

        public YeniSigortaliForm(string yazilan)
        {
            Text = "Yeni sigortalı ekle";
            Font = new Font("Segoe UI", 9.75F);
            ClientSize = new Size(440, 470);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            Controls.Add(new Label
            {
                Text = "Bu sigortalı kayıtlı değil. Bilgilerini girerek ekleyebilirsiniz.",
                Left = 15, Top = 12, Width = 410, Height = 22, ForeColor = Color.DimGray
            });

            // Yazılandan TC ve ad soyad çıkar
            var tc = Regex.Match(yazilan ?? "", @"\d{11}");
            if (tc.Success) txtTc.Text = tc.Value;
            string ad = Regex.Replace(yazilan ?? "", @"\d+", "").Replace("–", " ").Trim();
            var parca = ad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parca.Length > 1) { txtAd.Text = string.Join(" ", parca.Take(parca.Length - 1)); txtSoyad.Text = parca[^1]; }
            else if (parca.Length == 1) txtAd.Text = parca[0];
            dtpDogum.Value = new DateTime(1995, 1, 1);
            dtpIlk.Value = DateTime.Today;
            cmbSoz.Items.AddRange(new object[] { "Belirsiz süreli", "Belirli süreli", "Kısmi süreli" });
            cmbSoz.SelectedIndex = 0;

            int y = 50;
            void Satir(string etiket, Control c)
            {
                Controls.Add(new Label { Text = etiket, Left = 15, Top = y + 3, AutoSize = true });
                c.Left = 160; c.Top = y; c.Width = 260;
                Controls.Add(c);
                y += 38;
            }
            Satir("TC kimlik no", txtTc);
            Satir("Ad", txtAd);
            Satir("Soyad", txtSoyad);
            Satir("Doğum tarihi", dtpDogum);
            Satir("İlk sigorta tarihi", dtpIlk);

            Controls.Add(new Label { Text = "Sigortalı türü", Left = 15, Top = y + 3, AutoSize = true });
            rb4a.Left = 160; rb4a.Top = y; Controls.Add(rb4a);
            rb4b.Left = 160; rb4b.Top = y + 26; Controls.Add(rb4b);
            y += 62;

            // Türe özgü alanlar (aynı yerde, türe göre biri görünür)
            int ozelY = y;
            lblSoz.Left = 15; lblSoz.Top = ozelY + 3; cmbSoz.Left = 160; cmbSoz.Top = ozelY; cmbSoz.Width = 260;
            lblVergi.Left = 15; lblVergi.Top = ozelY + 3; txtVergi.Left = 160; txtVergi.Top = ozelY; txtVergi.Width = 260;
            lblFaaliyet.Left = 15; lblFaaliyet.Top = ozelY + 41; txtFaaliyet.Left = 160; txtFaaliyet.Top = ozelY + 38; txtFaaliyet.Width = 260;
            Controls.AddRange(new Control[] { lblSoz, cmbSoz, lblVergi, txtVergi, lblFaaliyet, txtFaaliyet });
            rb4a.CheckedChanged += (s, e) => TurAlanlari();
            TurAlanlari();

            var btnKaydet = new Button { Text = "Kaydet", Left = 160, Top = 410, Width = 120, Height = 34 };
            var btnIptal = new Button { Text = "İptal", Left = 290, Top = 410, Width = 100, Height = 34, DialogResult = DialogResult.Cancel };
            btnKaydet.Click += (s, e) => Kaydet();
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
            AcceptButton = btnKaydet;
            CancelButton = btnIptal;
            Shown += (s, e) => (txtTc.Text == "" ? txtTc : txtAd).Focus();
        }

        // Kural 3-4: 4/a için sözleşme türü, 4/b için vergi no ve faaliyet türü
        void TurAlanlari()
        {
            bool a = rb4a.Checked;
            lblSoz.Visible = cmbSoz.Visible = a;
            lblVergi.Visible = txtVergi.Visible = lblFaaliyet.Visible = txtFaaliyet.Visible = !a;
        }

        void Kaydet()
        {
            string tc = txtTc.Text.Trim();
            string hata =
                !Regex.IsMatch(tc, @"^[1-9]\d{10}$") ? "TC kimlik no 11 haneli bir sayı olmalı ve 0 ile başlamamalıdır (kural 1)." :
                txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "" ? "Ad ve soyad boş bırakılamaz." :
                dtpDogum.Value.Date >= DateTime.Today ? "Doğum tarihi bugünden önce olmalıdır." :
                dtpIlk.Value.Date < dtpDogum.Value.Date ? "İlk sigorta tarihi doğum tarihinden önce olamaz." :
                rb4a.Checked && cmbSoz.Text.Trim() == "" ? "4/a sigortalı için sözleşme türü girin (kural 4)." :
                rb4b.Checked && !Regex.IsMatch(txtVergi.Text.Trim(), @"^\d{10}$") ? "4/b sigortalı için vergi no 10 haneli bir sayı olmalıdır (kural 4)." :
                rb4b.Checked && txtFaaliyet.Text.Trim() == "" ? "4/b sigortalı için faaliyet türü girin (kural 4)." : null;
            if (hata != null)
            {
                MessageBox.Show(hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tur = rb4a.Checked ? "4A" : "4B";
            // Alt tip tablosuna eklenecek satır (4/a veya 4/b)
            string altTipSql = rb4a.Checked
                ? "INSERT INTO sigortali_4a (kisi_id, sozlesme_turu) SELECT kisi_id, @soz FROM s RETURNING kisi_id"
                : "INSERT INTO sigortali_4b (kisi_id, vergi_no, faaliyet_turu) SELECT kisi_id, @vergi, @faal FROM s RETURNING kisi_id";
            // Yalnızca SQL'de geçen parametreler gönderilir (türe göre)
            var ortakParam = new List<(string, object)>
            {
                ("@tur", tur), ("@ilk", DateOnly.FromDateTime(dtpIlk.Value))
            };
            if (rb4a.Checked) ortakParam.Add(("@soz", cmbSoz.Text.Trim()));
            else { ortakParam.Add(("@vergi", txtVergi.Text.Trim())); ortakParam.Add(("@faal", txtFaaliyet.Text.Trim())); }

            Ortak.Guard(() =>
            {
                var kisi = Db.Scalar("SELECT kisi_id FROM kisi WHERE tc_no = @tc", ("@tc", tc));
                if (kisi != null && kisi != DBNull.Value)
                {
                    int id = Convert.ToInt32(kisi);
                    var ad = Db.Scalar("SELECT ad || ' ' || soyad FROM kisi WHERE kisi_id = @id", ("@id", id)).ToString();
                    var p = ad.Split(' ');
                    txtAd.Text = string.Join(" ", p.Take(p.Length - 1));
                    txtSoyad.Text = p[^1];

                    bool zatenSigortali = Db.Scalar("SELECT 1 FROM sigortali WHERE kisi_id = @id", ("@id", id)) != null;
                    if (!zatenSigortali)
                    {
                        // Var olan kişiyi sigortalı + alt tip olarak ekle (tek ifade, tek işlem)
                        Db.Scalar(@"WITH s AS (
                                        INSERT INTO sigortali (kisi_id, sigortali_turu, ilk_sigorta_tarihi)
                                        VALUES (@id, @tur, @ilk::date) RETURNING kisi_id) " + altTipSql,
                                  ortakParam.Append(("@id", (object)id)).ToArray());
                    }
                    MessageBox.Show(zatenSigortali
                            ? ad + " zaten sigortalı olarak kayıtlı; o kullanılacak."
                            : ad + " sistemde zaten kişi olarak kayıtlıydı (ör. işveren). Yeni kişi oluşturulmadı, " +
                              "aynı kişi sigortalı olarak da eklendi.\n\n(Kural 2: bir kişi hem işveren hem sigortalı olabilir.)",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SigortaliId = id;
                }
                else
                {
                    // Kalıtım: kisi -> sigortali -> sigortali_4a / 4b, aynı numarayla, tek SQL ifadesinde
                    SigortaliId = Convert.ToInt32(Db.Scalar(@"
                        WITH k AS (
                            INSERT INTO kisi (tc_no, ad, soyad, dogum_tarihi)
                            VALUES (@tc, @ad, @soyad, @dt::date) RETURNING kisi_id),
                        s AS (
                            INSERT INTO sigortali (kisi_id, sigortali_turu, ilk_sigorta_tarihi)
                            SELECT kisi_id, @tur, @ilk::date FROM k RETURNING kisi_id) " + altTipSql,
                        ortakParam.Concat(new (string, object)[]
                        {
                            ("@tc", tc), ("@ad", txtAd.Text.Trim()), ("@soyad", txtSoyad.Text.Trim()),
                            ("@dt", DateOnly.FromDateTime(dtpDogum.Value))
                        }).ToArray()));
                }
                DialogResult = DialogResult.OK;
                Close();
            });
        }
    }
}
