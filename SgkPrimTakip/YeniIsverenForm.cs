using System.Text.RegularExpressions;

namespace SgkPrimTakip
{
    // Kayıtlı olmayan bir işveren yazıldığında açılan küçük pencere.
    // Kalıtım: işveren bir "kişi"dir (kisi tablosu) + işverene özgü vergi no (isveren tablosu).
    // Girilen TC sistemde zaten varsa (ör. bir sigortalı), kişi yeniden eklenmez; yalnızca
    // işveren olarak da eklenir (kural 2: bir kişi hem sigortalı hem işveren olabilir).
    public class YeniIsverenForm : Form
    {
        readonly TextBox txtTc = new() { MaxLength = 11 };
        readonly TextBox txtAd = new() { MaxLength = 50 };
        readonly TextBox txtSoyad = new() { MaxLength = 50 };
        readonly DateTimePicker dtpDogum = new() { Format = DateTimePickerFormat.Short };
        readonly TextBox txtVergi = new() { MaxLength = 10 };

        // Kaydedilen (veya bulunan) işverenin kişi numarası
        public int IsverenId { get; private set; } = -1;
        public string AdSoyad => txtAd.Text.Trim() + " " + txtSoyad.Text.Trim();

        public YeniIsverenForm(string yazilanAd)
        {
            Text = "Yeni işveren ekle";
            Font = new Font("Segoe UI", 9.75F);
            ClientSize = new Size(420, 330);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            Controls.Add(new Label
            {
                Text = "Bu işveren kayıtlı değil. Bilgilerini girerek ekleyebilirsiniz.",
                Left = 15, Top = 12, Width = 390, Height = 22, ForeColor = Color.DimGray
            });

            // Yazılan adı ad / soyad olarak ayır (son kelime soyad)
            var parca = (yazilanAd ?? "").Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parca.Length > 1)
            {
                txtAd.Text = string.Join(" ", parca.Take(parca.Length - 1));
                txtSoyad.Text = parca[^1];
            }
            else if (parca.Length == 1) txtAd.Text = parca[0];
            dtpDogum.Value = new DateTime(1980, 1, 1);

            (string, Control)[] alanlar =
            {
                ("TC kimlik no", txtTc), ("Ad", txtAd), ("Soyad", txtSoyad),
                ("Doğum tarihi", dtpDogum), ("Vergi no", txtVergi)
            };
            for (int i = 0; i < alanlar.Length; i++)
            {
                Controls.Add(new Label { Text = alanlar[i].Item1, Left = 15, Top = 50 + i * 40, AutoSize = true });
                var c = alanlar[i].Item2;
                c.Left = 140; c.Top = 47 + i * 40; c.Width = 260;
                Controls.Add(c);
            }

            var btnKaydet = new Button { Text = "Kaydet", Left = 140, Top = 260, Width = 120, Height = 34 };
            var btnIptal = new Button { Text = "İptal", Left = 270, Top = 260, Width = 100, Height = 34, DialogResult = DialogResult.Cancel };
            btnKaydet.Click += (s, e) => Kaydet();
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
            AcceptButton = btnKaydet;
            CancelButton = btnIptal;
            Shown += (s, e) => txtTc.Focus();
        }

        void Kaydet()
        {
            string tc = txtTc.Text.Trim(), vergi = txtVergi.Text.Trim();
            string hata =
                !Regex.IsMatch(tc, @"^[1-9]\d{10}$") ? "TC kimlik no 11 haneli bir sayı olmalı ve 0 ile başlamamalıdır (kural 1)." :
                txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "" ? "Ad ve soyad boş bırakılamaz." :
                dtpDogum.Value.Date >= DateTime.Today ? "Doğum tarihi bugünden önce olmalıdır." :
                !Regex.IsMatch(vergi, @"^\d{10}$") ? "Vergi no 10 haneli bir sayı olmalıdır." : null;
            if (hata != null)
            {
                MessageBox.Show(hata, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Ortak.Guard(() =>
            {
                // Bu TC ile kayıtlı bir kişi var mı?
                var kisi = Db.Scalar("SELECT kisi_id FROM kisi WHERE tc_no = @tc", ("@tc", tc));
                if (kisi != null && kisi != DBNull.Value)
                {
                    int id = Convert.ToInt32(kisi);
                    bool zatenIsveren = Db.Scalar("SELECT 1 FROM isveren WHERE kisi_id = @id", ("@id", id)) != null;
                    if (!zatenIsveren)
                        Db.Exec("INSERT INTO isveren (kisi_id, vergi_no) VALUES (@id, @v)", ("@id", id), ("@v", vergi));

                    var ad = Db.Scalar("SELECT ad || ' ' || soyad FROM kisi WHERE kisi_id = @id", ("@id", id)).ToString();
                    var p = ad.Split(' ');
                    txtAd.Text = string.Join(" ", p.Take(p.Length - 1));
                    txtSoyad.Text = p[^1];
                    MessageBox.Show(zatenIsveren
                            ? ad + " zaten işveren olarak kayıtlı; o kullanılacak."
                            : ad + " sistemde zaten kişi olarak kayıtlıydı (ör. sigortalı). Yeni kişi oluşturulmadı, " +
                              "aynı kişi işveren olarak da eklendi.\n\n(Kural 2: bir kişi hem sigortalı hem işveren olabilir.)",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    IsverenId = id;
                }
                else
                {
                    // Kalıtım: önce üst tip (kisi), aynı numarayla alt tip (isveren) — tek SQL ifadesi, tek işlem
                    IsverenId = Convert.ToInt32(Db.Scalar(@"
                        WITH yeni AS (
                            INSERT INTO kisi (tc_no, ad, soyad, dogum_tarihi)
                            VALUES (@tc, @ad, @soyad, @dt::date)
                            RETURNING kisi_id)
                        INSERT INTO isveren (kisi_id, vergi_no)
                        SELECT kisi_id, @v FROM yeni
                        RETURNING kisi_id",
                        ("@tc", tc), ("@ad", txtAd.Text.Trim()), ("@soyad", txtSoyad.Text.Trim()),
                        ("@dt", DateOnly.FromDateTime(dtpDogum.Value)), ("@v", vergi)));
                }
                DialogResult = DialogResult.OK;
                Close();
            });
        }
    }
}
