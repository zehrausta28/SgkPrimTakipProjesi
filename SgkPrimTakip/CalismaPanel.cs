using System.Data;
using static SgkPrimTakip.Ortak;

namespace SgkPrimTakip
{
    // Sekme: Çalışanlar (calisma_kaydi tablosu)  —  ARAMA (TC, ad soyad...), EKLEME, GÜNCELLEME, SİLME
    // Sigortalı ile işyeri arasındaki N-M ilişkinin ara tablosu.
    // Ekleme/güncellemede trg_calisma_kontrol tetikleyicisi çalışır:
    //   - kapanmış işyerine, kapanıştan sonra başlayan kayıt eklenemez
    //   - aynı sigortalının aynı işyerinde tarihleri çakışan iki kaydı olamaz
    public partial class CalismaPanel : UserControl
    {
        bool yukleniyor = true;

        public CalismaPanel()
        {
            InitializeComponent();
        }

        private void CalismaPanel_Load(object sender, EventArgs e)
        {
            if (DesignMode || !Calisiyor) return;
            Guard(() =>
            {
                OneriListeleriYukle();
            });
            Yenile();
        }

        // Sekmeye her gelindiğinde çağrılır
        public void Yenile()
        {
            if (!Calisiyor) return;
            yukleniyor = true;
            Guard(() =>
            {
                // Listenin başında "(Tüm işyerleri)" seçeneği (değeri 0)
                Fill(cmbIsCal, @"SELECT 0 AS isyeri_id, '(Tüm işyerleri)' AS ad
                                 UNION ALL
                                 SELECT isyeri_id, sicil_no || ' - ' || unvan FROM isyeri
                                 ORDER BY 1");
                KayitYukle();
            });
            yukleniyor = false;
        }

        // ARAMA: seçili işyerinde (veya tüm işyerlerinde) TC no, ad soyad, meslek ya da işyeri adına göre
        void KayitYukle()
        {
            var dt = Db.Table(@"
                SELECT c.kayit_id, k.tc_no, k.ad || ' ' || k.soyad AS sigortali, s.sigortali_turu AS tur,
                       i.unvan AS isyeri, m.meslek_adi AS meslek,
                       c.giris_tarihi, c.cikis_tarihi, c.aylik_brut_kazanc,
                       c.sigortali_id, c.meslek_id, c.isyeri_id
                  FROM calisma_kaydi c
                  JOIN kisi k        ON k.kisi_id   = c.sigortali_id
                  JOIN sigortali s   ON s.kisi_id   = c.sigortali_id
                  JOIN meslek_kodu m ON m.meslek_id = c.meslek_id
                  JOIN isyeri i      ON i.isyeri_id = c.isyeri_id
                 WHERE (@i = 0 OR c.isyeri_id = @i)
                   AND (k.tc_no ILIKE @q OR (k.ad || ' ' || k.soyad) ILIKE @q
                        OR m.meslek_adi ILIKE @q OR i.unvan ILIKE @q)
                 ORDER BY i.unvan, c.giris_tarihi",
                ("@i", Math.Max(Sec(cmbIsCal), 0)), ("@q", "%" + txtAraCal.Text.Trim() + "%"));
            Bind(dgvCalisma, dt);
            dgvCalisma.Columns["kayit_id"].HeaderText = "Kayıt no";
            dgvCalisma.Columns["tc_no"].HeaderText = "TC kimlik no";
            dgvCalisma.Columns["tur"].HeaderText = "Tür";          // kural 3: 4A / 4B
            dgvCalisma.Columns["tur"].FillWeight = 35;
            dgvCalisma.Columns["isyeri"].HeaderText = "İşyeri";
            dgvCalisma.Columns["meslek"].HeaderText = "Meslek";
            dgvCalisma.Columns["giris_tarihi"].HeaderText = "Giriş";
            dgvCalisma.Columns["cikis_tarihi"].HeaderText = "Çıkış";
            dgvCalisma.Columns["aylik_brut_kazanc"].HeaderText = "Aylık brüt kazanç";
            foreach (var n in new[] { "sigortali_id", "meslek_id", "isyeri_id" })
                dgvCalisma.Columns[n].Visible = false;
            // Tek işyeri seçiliyken işyeri sütunu gereksiz
            dgvCalisma.Columns["isyeri"].Visible = Sec(cmbIsCal) <= 0;
            FormaDoldur();
        }

        void FormaDoldur()
        {
            if (dgvCalisma.CurrentRow?.DataBoundItem is not DataRowView v) return;
            var r = v.Row;
            txtSigortali.Text = sigortaliAd.TryGetValue(Convert.ToInt32(r["sigortali_id"]), out var sa) ? sa : "";
            txtMeslek.Text = meslekAd.TryGetValue(Convert.ToInt32(r["meslek_id"]), out var ma) ? ma : "";
            txtIsyeriCal.Text = isyeriAd.TryGetValue(Convert.ToInt32(r["isyeri_id"]), out var ia) ? ia : "";
            dtpGiris.Value = Convert.ToDateTime(r["giris_tarihi"]);
            if (r["cikis_tarihi"] != DBNull.Value)
            {
                chkCikis.Checked = true;
                dtpCikis.Value = Convert.ToDateTime(r["cikis_tarihi"]);
            }
            else chkCikis.Checked = false;
            nudKazancCal.Value = Convert.ToDecimal(r["aylik_brut_kazanc"]);
        }

        (string, object)[] Parametreler()
        {
            int isyeri = IsyeriId();     // formdaki İşyeri kutusundan
            if (nudKazancCal.Value <= 0) throw new Exception("Aylık brüt kazanç sıfırdan büyük olmalı (kural 11).");
            TurKontrol(SigortaliId()); MeslekId();   // yazılanlar tanınmazsa burada anlaşılır bir hata verir
            KuralKontrol();
            return new (string, object)[]
            {
                ("@s", SigortaliId()),
                ("@i", isyeri),
                ("@m", MeslekId()),
                ("@g", Tarih(dtpGiris)),
                ("@c", chkCikis.Checked ? Tarih(dtpCikis) : DBNull.Value),
                ("@k", nudKazancCal.Value)
            };
        }

        // ---------------- Sigortalı ve meslek (yazılabilir kutular) ----------------
        // Sigortalı: "Ad Soyad – TC" ya da yalnızca TC no / ad soyad yazılabilir.
        // Meslek: "Meslek adı (kod)" ya da yalnızca meslek adı / kodu yazılabilir.
        readonly Dictionary<int, string> sigortaliAd = new();
        readonly Dictionary<string, int> sigortaliTc = new();
        readonly Dictionary<int, string> meslekAd = new();
        readonly List<(int Id, string Ad, string Kod)> meslekler = new();
        readonly Dictionary<int, string> isyeriAd = new();
        readonly List<(int Id, string Unvan, string Sicil)> isyerleri = new();

        void OneriListeleriYukle()
        {
            sigortaliAd.Clear(); sigortaliTc.Clear(); meslekAd.Clear(); meslekler.Clear();

            var sOneri = new AutoCompleteStringCollection();
            foreach (DataRow r in Db.Table(@"SELECT s.kisi_id, k.ad || ' ' || k.soyad AS ad, k.tc_no
                                               FROM sigortali s JOIN kisi k ON k.kisi_id = s.kisi_id ORDER BY 2").Rows)
            {
                int id = Convert.ToInt32(r["kisi_id"]);
                string ad = r["ad"].ToString(), tc = r["tc_no"].ToString();
                sigortaliAd[id] = ad + " – " + tc;
                sigortaliTc[tc] = id;
                sOneri.Add(ad + " – " + tc);      // ada göre yazınca öneri
                sOneri.Add(tc + " – " + ad);      // TC'ye göre yazınca öneri
            }
            txtSigortali.AutoCompleteCustomSource = sOneri;

            var mOneri = new AutoCompleteStringCollection();
            foreach (DataRow r in Db.Table("SELECT meslek_id, meslek_adi, kod FROM meslek_kodu ORDER BY meslek_adi").Rows)
            {
                int id = Convert.ToInt32(r["meslek_id"]);
                string ad = r["meslek_adi"].ToString(), kod = r["kod"].ToString();
                meslekAd[id] = ad + " (" + kod + ")";
                meslekler.Add((id, ad, kod));
                mOneri.Add(ad + " (" + kod + ")");
                mOneri.Add(kod + " - " + ad);
            }
            txtMeslek.AutoCompleteCustomSource = mOneri;

            isyeriAd.Clear(); isyerleri.Clear();
            var iOneri = new AutoCompleteStringCollection();
            foreach (DataRow r in Db.Table("SELECT isyeri_id, unvan, sicil_no FROM isyeri ORDER BY unvan").Rows)
            {
                int id = Convert.ToInt32(r["isyeri_id"]);
                string unvan = r["unvan"].ToString(), sicil = r["sicil_no"].ToString();
                isyeriAd[id] = unvan + " (" + sicil + ")";
                isyerleri.Add((id, unvan, sicil));
                iOneri.Add(unvan + " (" + sicil + ")");   // unvana göre yazınca öneri
                iOneri.Add(sicil + " - " + unvan);         // sicil no'ya göre yazınca öneri
            }
            txtIsyeriCal.AutoCompleteCustomSource = iOneri;
        }

        // Formdaki İşyeri kutusuna yazılan unvan veya sicil no'dan işyerini bulur
        int IsyeriId()
        {
            string y = txtIsyeriCal.Text.Trim();
            if (y == "") throw new Exception("İşyeri için unvan veya SGK sicil no yazın.");
            foreach (var i in isyerleri)
            {
                if (string.Equals(y, i.Unvan + " (" + i.Sicil + ")", StringComparison.CurrentCultureIgnoreCase) ||
                    string.Equals(y, i.Sicil + " - " + i.Unvan, StringComparison.CurrentCultureIgnoreCase) ||
                    string.Equals(y, i.Unvan, StringComparison.CurrentCultureIgnoreCase) ||
                    string.Equals(y, i.Sicil, StringComparison.CurrentCultureIgnoreCase))
                    return i.Id;
            }
            // Kayıtlı değilse: "Yeni işyeri ekle" penceresi (vazgeçilirse işlem iptal edilir)
            if (MessageBox.Show("\"" + y + "\" adlı bir işyeri kayıtlı değil.\n\nYeni işyeri olarak eklensin mi?",
                                "İşyeri bulunamadı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                throw new OperationCanceledException();
            using var f = new YeniIsyeriForm(y);
            if (f.ShowDialog(this) != DialogResult.OK) throw new OperationCanceledException();
            OneriListeleriYukle();           // öneri listelerini yenile
            txtIsyeriCal.Text = f.Gosterim;  // eklenen işyerini kutuya yaz
            yukleniyor = true;               // üstteki işyeri listesine de ekle (seçimi değiştirmeden)
            int secili = Sec(cmbIsCal);
            Fill(cmbIsCal, @"SELECT 0 AS isyeri_id, '(Tüm işyerleri)' AS ad
                             UNION ALL
                             SELECT isyeri_id, sicil_no || ' - ' || unvan FROM isyeri
                             ORDER BY 1");
            if (secili >= 0) cmbIsCal.SelectedValue = secili;
            yukleniyor = false;
            return f.IsyeriId;
        }

        // Yazılan metinden sigortalıyı bulur; bulamazsa anlaşılır bir hata verir
        int SigortaliId()
        {
            string y = txtSigortali.Text.Trim();
            if (y == "") throw new Exception("Sigortalı için ad soyad veya TC kimlik no yazın.");

            // Metinde 11 haneli bir sayı varsa TC kimlik no olarak ara
            var tc = System.Text.RegularExpressions.Regex.Match(y, @"\d{11}");
            if (tc.Success)
            {
                if (sigortaliTc.TryGetValue(tc.Value, out var idTc)) return idTc;
                return YeniSigortaliSor(tc.Value + " TC kimlik numaralı bir sigortalı kayıtlı değil.");
            }

            // Ada göre ara ("Ad Soyad – TC" biçimindeyse yalnızca ad kısmı alınır)
            string ad = y.Split('–')[0].Trim();
            var bulunan = sigortaliAd.Where(x => string.Equals(x.Value.Split('–')[0].Trim(), ad,
                                                     StringComparison.CurrentCultureIgnoreCase)).ToList();
            if (bulunan.Count == 1) return bulunan[0].Key;
            if (bulunan.Count > 1) throw new Exception("\"" + ad + "\" adında birden fazla sigortalı var. Lütfen TC kimlik no ile yazın.");
            return YeniSigortaliSor("\"" + y + "\" adlı bir sigortalı kayıtlı değil.");
        }

        // Sigortalı bulunamadıysa: yeni sigortalı ekleme penceresini açar (vazgeçilirse işlem iptal edilir)
        int YeniSigortaliSor(string mesaj)
        {
            if (MessageBox.Show(mesaj + "\n\nYeni sigortalı olarak eklensin mi?", "Sigortalı bulunamadı",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                throw new OperationCanceledException();
            using var f = new YeniSigortaliForm(txtSigortali.Text);
            if (f.ShowDialog(this) != DialogResult.OK) throw new OperationCanceledException();
            OneriListeleriYukle();            // öneri listelerini yenile
            txtSigortali.Text = f.Gosterim;   // eklenen sigortalıyı kutuya yaz
            return f.SigortaliId;
        }

        // Meslek bulunamadıysa: yeni meslek ekleme penceresini açar (vazgeçilirse işlem iptal edilir)
        int YeniMeslekSor(string yazilan)
        {
            if (MessageBox.Show("\"" + yazilan + "\" adlı bir meslek kayıtlı değil.\n\nYeni meslek olarak eklensin mi?",
                                "Meslek bulunamadı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                throw new OperationCanceledException();
            using var f = new YeniMeslekForm(yazilan);
            if (f.ShowDialog(this) != DialogResult.OK) throw new OperationCanceledException();
            OneriListeleriYukle();
            txtMeslek.Text = f.Gosterim;
            return f.MeslekId;
        }

        // Yazılan metinden mesleği bulur (meslek adı veya kodu); bulamazsa hata verir
        int MeslekId()
        {
            string y = txtMeslek.Text.Trim();
            if (y == "") throw new Exception("Meslek adı veya kodu yazın.");
            foreach (var m in meslekler)
            {
                if (string.Equals(y, m.Ad + " (" + m.Kod + ")", StringComparison.CurrentCultureIgnoreCase) ||
                    string.Equals(y, m.Kod + " - " + m.Ad, StringComparison.CurrentCultureIgnoreCase) ||
                    string.Equals(y, m.Ad, StringComparison.CurrentCultureIgnoreCase) ||
                    string.Equals(y, m.Kod, StringComparison.CurrentCultureIgnoreCase))
                    return m.Id;
            }
            return YeniMeslekSor(y);
        }

        // Kural 3: çalışma kaydı (işverene bağlı çalışma) yalnızca 4/a sigortalı için açılır.
        // 4/b sigortalı seçildiyse 4/a'ya çevirmeyi önerir (veritabanında trg_calisma_kontrol da denetler).
        void TurKontrol(int sigortaliId)
        {
            string tur = Db.Scalar("SELECT sigortali_turu FROM sigortali WHERE kisi_id = @id", ("@id", sigortaliId))?.ToString();
            if (tur != "4B") return;

            string ad = txtSigortali.Text.Split('–')[0].Trim();
            if (MessageBox.Show(ad + " 4/b (kendi nam ve hesabına çalışan) sigortalı.\n\n" +
                                "Bir işverene bağlı çalışma kaydı yalnızca 4/a (hizmet akdiyle çalışan) sigortalı için açılabilir (kural 3). " +
                                "4/b sigortalı primini işyeri bildirgesiyle değil kendisi öder.\n\n" +
                                "Bu kişi 4/a'ya çevrilsin mi? (4/b bilgileri silinir, sözleşme türü \"Belirsiz süreli\" olur)",
                                "Sigortalı türü uygun değil", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                throw new OperationCanceledException();

            // Ayrık kalıtım: 4/b alt tipi silinir, üst tipte tür değişir, 4/a alt tipi eklenir (tek ifade, tek işlem)
            Db.Exec(@"WITH sil AS (DELETE FROM sigortali_4b WHERE kisi_id = @id),
                           tur AS (UPDATE sigortali SET sigortali_turu = '4A' WHERE kisi_id = @id)
                      INSERT INTO sigortali_4a (kisi_id, sozlesme_turu) VALUES (@id, 'Belirsiz süreli')
                      ON CONFLICT (kisi_id) DO NOTHING", ("@id", sigortaliId));
            OneriListeleriYukle();
        }

        // Kural 12 ve 18 için kaydetmeden önce yapılan kontroller
        void KuralKontrol()
        {
            // Kural 12: çıkış tarihi giriş tarihinden önce olamaz
            if (chkCikis.Checked && dtpCikis.Value.Date < dtpGiris.Value.Date)
                throw new Exception("Çıkış tarihi (" + dtpCikis.Value.ToString("dd.MM.yyyy") + ") giriş tarihinden (" +
                                    dtpGiris.Value.ToString("dd.MM.yyyy") + ") önce olamaz (kural 12).");

            // Kural 18: kazanç, giriş tarihinde geçerli asgari / tavan sınırları dışındaysa bilgi ver
            var o = Db.Table("SELECT asgari_kazanc, tavan_kazanc FROM fn_prim_orani_getir(@t::date)", ("@t", Tarih(dtpGiris)));
            if (o.Rows.Count == 0 || o.Rows[0][0] == DBNull.Value) return;
            decimal asgari = Convert.ToDecimal(o.Rows[0][0]), tavan = Convert.ToDecimal(o.Rows[0][1]);
            decimal k = nudKazancCal.Value;
            string mesaj = null;
            if (k < asgari)
                mesaj = "Aylık kazanç (" + k.ToString("N2") + " TL) asgari kazancın (" + asgari.ToString("N2") +
                        " TL) altında.\nBildirgede prime esas kazanç asgari kazanca çekilecek (kural 18).";
            else if (k > tavan)
                mesaj = "Aylık kazanç (" + k.ToString("N2") + " TL) tavan kazancın (" + tavan.ToString("N2") +
                        " TL) üstünde.\nBildirgede prime esas kazanç tavan kazanca çekilecek (kural 18).";
            if (mesaj != null &&
                MessageBox.Show(mesaj + "\n\nYine de kaydedilsin mi?", "Kazanç sınırı", MessageBoxButtons.YesNo,
                                MessageBoxIcon.Information) != DialogResult.Yes)
                throw new OperationCanceledException();
        }

        int? SeciliId()
        {
            if (dgvCalisma.CurrentRow?.DataBoundItem is DataRowView v)
                return Convert.ToInt32(v.Row["kayit_id"]);
            return null;
        }

        private void cmbIsCal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor) return;
            Guard(KayitYukle);
            UsttekiIsyeriniFormaYaz();
        }

        // Yukarıda belirli bir işyeri seçiliyse formdaki İşyeri kutusuna da yazılır
        void UsttekiIsyeriniFormaYaz()
        {
            int i = Sec(cmbIsCal);
            if (i > 0 && isyeriAd.TryGetValue(i, out var ad)) txtIsyeriCal.Text = ad;
        }

        private void btnAraCal_Click(object sender, EventArgs e) => Guard(KayitYukle);

        private void btnTumuCal_Click(object sender, EventArgs e) => Guard(() => { txtAraCal.Clear(); KayitYukle(); });

        private void txtAraCal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Guard(KayitYukle);
            }
        }

        private void dgvCalisma_SelectionChanged(object sender, EventArgs e) => FormaDoldur();

        private void chkCikis_CheckedChanged(object sender, EventArgs e) => dtpCikis.Enabled = chkCikis.Checked;

        // EKLEME (tetikleyici: trg_calisma_kontrol)
        private void btnCalEkle_Click(object sender, EventArgs e) => Guard(() =>
        {
            var p = Parametreler();                          // kontroller + parametreler
            var id = Db.Scalar(@"INSERT INTO calisma_kaydi (sigortali_id, isyeri_id, meslek_id, giris_tarihi, cikis_tarihi, aylik_brut_kazanc)
                                 VALUES (@s, @i, @m, @g::date, @c::date, @k::numeric) RETURNING kayit_id",
                               p);
            KayitYukle();
            Bilgi("Çalışma kaydı eklendi. Kayıt no: " + id);
        });

        // GÜNCELLEME (ör. çıkış tarihi girme)
        private void btnCalGuncelle_Click(object sender, EventArgs e) => Guard(() =>
        {
            var id = SeciliId();
            if (id == null) { MessageBox.Show("Önce listeden bir kayıt seçin."); return; }
            if (nudKazancCal.Value <= 0) throw new Exception("Aylık brüt kazanç sıfırdan büyük olmalı.");
            int sigortali = SigortaliId(), meslek = MeslekId(), isyeri = IsyeriId();
            TurKontrol(sigortali);
            KuralKontrol();
            Db.Exec(@"UPDATE calisma_kaydi SET sigortali_id=@s, isyeri_id=@i, meslek_id=@m, giris_tarihi=@g::date,
                             cikis_tarihi=@c::date, aylik_brut_kazanc=@k::numeric
                       WHERE kayit_id=@id",
                    ("@s", sigortali), ("@i", isyeri), ("@m", meslek), ("@g", Tarih(dtpGiris)),
                    ("@c", chkCikis.Checked ? Tarih(dtpCikis) : DBNull.Value),
                    ("@k", nudKazancCal.Value), ("@id", id.Value));
            KayitYukle();
            Bilgi("Çalışma kaydı güncellendi.");
        });

        // SİLME
        private void btnCalSil_Click(object sender, EventArgs e) => Guard(() =>
        {
            var id = SeciliId();
            if (id == null) { MessageBox.Show("Önce listeden bir kayıt seçin."); return; }
            if (MessageBox.Show("Seçili çalışma kaydı silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            Db.Exec("DELETE FROM calisma_kaydi WHERE kayit_id=@id", ("@id", id.Value));
            KayitYukle();
            Bilgi("Çalışma kaydı silindi.");
        });

        private void btnCalTemizle_Click(object sender, EventArgs e)
        {
            // CurrentCell boşaltılmazsa seçili satır formu tekrar doldurur
            dgvCalisma.CurrentCell = null;
            dgvCalisma.ClearSelection();
            txtSigortali.Clear();
            txtMeslek.Clear();
            txtIsyeriCal.Clear();
            UsttekiIsyeriniFormaYaz();   // yukarıda işyeri seçiliyse o kalır
            chkCikis.Checked = false;
            dtpGiris.Value = DateTime.Today;
            dtpCikis.Value = DateTime.Today;
            nudKazancCal.Value = 40000;
            txtSigortali.Focus();
        }
    }
}
