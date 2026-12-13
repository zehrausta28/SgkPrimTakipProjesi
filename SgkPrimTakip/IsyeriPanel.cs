using System.Data;
using static SgkPrimTakip.Ortak;

namespace SgkPrimTakip
{
    // Sekme 1: İşyeri  —  ARAMA, EKLEME, SİLME, GÜNCELLEME
    // Kullanılan veritabanı nesneleri: isyeri tablosu, trg_isyeri_log, trg_calisma_kontrol
    public partial class IsyeriPanel : UserControl
    {
        public IsyeriPanel()
        {
            InitializeComponent();
        }

        private void IsyeriPanel_Load(object sender, EventArgs e)
        {
            if (DesignMode || !Calisiyor) return;
            Guard(() =>
            {
                IlListesiYukle();
                Fill(cmbTehlike, "SELECT sinif_id, sinif_adi AS ad FROM tehlike_sinifi ORDER BY 1");
                IsverenListesiYukle();
                IsyeriYukle();
            });
        }

        // Sekmeye her gelindiğinde çağrılır
        public void Yenile()
        {
            if (!Calisiyor) return;
            Guard(IsyeriYukle);
        }

        // ARAMA: unvan veya sicil no içinde arar (boşsa tümünü listeler)
        void IsyeriYukle()
        {
            // ARAMA: unvan, sicil no, adres, il, ilçe, işveren ve tehlike sınıfında arar
            var dt = Db.Table(@"
                SELECT ROW_NUMBER() OVER (ORDER BY i.isyeri_id) AS sira,
                       i.isyeri_id, i.sicil_no, i.unvan, i.adres,
                       il.il_adi AS il, ic.ilce_adi AS ilce_adi,
                       t.sinif_adi AS tehlike,
                       k.ad || ' ' || k.soyad AS isveren,
                       i.acilis_tarihi, i.kapanis_tarihi,
                       il.il_id, i.ilce_id, i.tehlike_sinifi_id, i.isveren_id
                  FROM isyeri i
                  JOIN ilce ic          ON ic.ilce_id = i.ilce_id
                  JOIN il               ON il.il_id   = ic.il_id
                  JOIN tehlike_sinifi t ON t.sinif_id = i.tehlike_sinifi_id
                  JOIN kisi k           ON k.kisi_id  = i.isveren_id
                 WHERE i.unvan      ILIKE @q OR i.sicil_no  ILIKE @q
                    OR COALESCE(i.adres, '') ILIKE @q
                    OR il.il_adi    ILIKE @q OR ic.ilce_adi ILIKE @q
                    OR (k.ad || ' ' || k.soyad) ILIKE @q
                    OR t.sinif_adi  ILIKE @q
                 ORDER BY i.isyeri_id",
                ("@q", "%" + txtAra.Text.Trim() + "%"));
            Bind(dgvIsyeri, dt);
            // Kimlik (id) sütunları gizlenir; kullanıcı sıra numarası ve sicil no görür
            foreach (var n in new[] { "isyeri_id", "il_id", "ilce_id", "tehlike_sinifi_id", "isveren_id" })
                dgvIsyeri.Columns[n].Visible = false;
            dgvIsyeri.Columns["sira"].HeaderText = "Sıra";
            dgvIsyeri.Columns["sira"].FillWeight = 35;
            dgvIsyeri.Columns["il"].HeaderText = "İl";
            dgvIsyeri.Columns["ilce_adi"].HeaderText = "İlçe";
            FormaDoldur();
        }

        // Listede seçili işyerinin bilgilerini forma aktarır
        void FormaDoldur()
        {
            if (dgvIsyeri.CurrentRow?.DataBoundItem is not DataRowView v) return;
            var r = v.Row;
            txtSicil.Text = r["sicil_no"].ToString();
            txtUnvan.Text = r["unvan"].ToString();
            txtAdres.Text = r["adres"] == DBNull.Value ? "" : r["adres"].ToString();
            txtIl.Text = r["il"].ToString();         // il değişince ilçe önerileri yenilenir
            txtIlce.Text = r["ilce_adi"].ToString();
            cmbTehlike.SelectedValue = r["tehlike_sinifi_id"];
            txtIsveren.Text = r["isveren"].ToString();
            dtpAcilis.Value = Convert.ToDateTime(r["acilis_tarihi"]);
            if (r["kapanis_tarihi"] != DBNull.Value)
            {
                chkKapanis.Checked = true;
                dtpKapanis.Value = Convert.ToDateTime(r["kapanis_tarihi"]);
            }
            else chkKapanis.Checked = false;
        }

        // Ekleme için 0, güncelleme için seçili işyerinin numarası (kontrollerde kullanılır)
        int seciliIdIcin;

        (string, object)[] Parametreler()
        {
            if (txtSicil.Text.Trim() == "" || txtUnvan.Text.Trim() == "")
                throw new Exception("Sicil no ve unvan boş bırakılamaz.");
            if (Sec(cmbTehlike) < 0)
                throw new Exception("Lütfen tehlike sınıfı seçin.");
            if (txtIsveren.Text.Trim() == "")
                throw new Exception("İşveren adını yazın.");
            if (IsverenId() < 0)
                YeniIsverenSor();   // kayıtlı değilse yeni işveren olarak eklemeyi önerir

            // Kural 6: SGK sicil numarası tekildir (veritabanında UNIQUE kısıtı da vardır)
            long ayniSicil = Convert.ToInt64(Db.Scalar(
                "SELECT COUNT(*) FROM isyeri WHERE sicil_no = @s AND isyeri_id <> @id",
                ("@s", txtSicil.Text.Trim()), ("@id", seciliIdIcin)));
            if (ayniSicil > 0)
                throw new Exception("\"" + txtSicil.Text.Trim() + "\" sicil numarası başka bir işyerine ait. " +
                                    "Her işyerinin tekil bir SGK sicil numarası olmalıdır (kural 6).");

            // Tarih kontrolleri (veritabanında da CHECK kısıtı vardır)
            if (dtpAcilis.Value.Date > DateTime.Today)
                throw new Exception("Açılış tarihi bugünden ileri bir tarih olamaz.");
            if (chkKapanis.Checked && dtpKapanis.Value.Date < dtpAcilis.Value.Date)
                throw new Exception("Kapanış tarihi (" + dtpKapanis.Value.ToString("dd.MM.yyyy") +
                                    ") açılış tarihinden (" + dtpAcilis.Value.ToString("dd.MM.yyyy") + ") önce olamaz.");

            // Kural 9: kapanış tarihi girilirse, kapanıştan sonra başlayan çalışma kaydı varsa uyar
            if (chkKapanis.Checked && seciliIdIcin > 0)
            {
                long sonraBaslayan = Convert.ToInt64(Db.Scalar(
                    "SELECT COUNT(*) FROM calisma_kaydi WHERE isyeri_id = @id AND giris_tarihi >= @k::date",
                    ("@id", seciliIdIcin), ("@k", Tarih(dtpKapanis))));
                if (sonraBaslayan > 0)
                    throw new Exception("Bu işyerinde kapanış tarihinde veya sonrasında başlayan " + sonraBaslayan +
                                        " çalışma kaydı var. Kapanış tarihi bu kayıtlardan sonra olmalıdır (kural 9).");
            }
            // Kural 7: işyeri bir ilçede, ilçe bir ilde bulunur. Kayıtlı değilse eklemeyi önerir.
            // (Diğer kontrollerden sonra yapılır ki hatalı formda boşuna il/ilçe eklenmesin.)
            int ilceId = IlceIdBul();

            return new (string, object)[]
            {
                ("@s", txtSicil.Text.Trim()),
                ("@u", txtUnvan.Text.Trim()),
                ("@a", txtAdres.Text.Trim()),
                ("@ilce", ilceId),
                ("@th", Sec(cmbTehlike)),
                ("@iv", IsverenId()),
                ("@ac", Tarih(dtpAcilis)),
                ("@kp", chkKapanis.Checked ? Tarih(dtpKapanis) : DBNull.Value)
            };
        }

        int? SeciliId()
        {
            if (dgvIsyeri.CurrentRow?.DataBoundItem is DataRowView v)
                return Convert.ToInt32(v.Row["isyeri_id"]);
            return null;
        }

        // ---------------- İşveren (yazılabilir kutu) ----------------
        // Kutuya yazdıkça işveren adları önerilir; kaydederken yazılan ad veritabanındaki işverenle eşleştirilir.
        readonly Dictionary<string, int> isverenler = new(StringComparer.CurrentCultureIgnoreCase);

        void IsverenListesiYukle()
        {
            isverenler.Clear();
            var oneri = new AutoCompleteStringCollection();
            var dt = Db.Table("SELECT v.kisi_id, k.ad || ' ' || k.soyad AS ad FROM isveren v JOIN kisi k ON k.kisi_id = v.kisi_id ORDER BY 2");
            foreach (DataRow r in dt.Rows)
            {
                string ad = r["ad"].ToString();
                isverenler[ad] = Convert.ToInt32(r["kisi_id"]);
                oneri.Add(ad);
            }
            txtIsveren.AutoCompleteCustomSource = oneri;
        }

        // Yazılan işveren kayıtlı değilse: yeni işveren ekleme penceresini açar.
        // Vazgeçilirse işlem iptal edilir (OperationCanceledException, Guard sessizce yakalar).
        void YeniIsverenSor()
        {
            string yazilan = txtIsveren.Text.Trim();
            if (MessageBox.Show("\"" + yazilan + "\" adlı işveren kayıtlı değil.\n\nYeni işveren olarak eklensin mi?",
                                "İşveren bulunamadı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                throw new OperationCanceledException();

            using var f = new YeniIsverenForm(yazilan);
            if (f.ShowDialog(this) != DialogResult.OK) throw new OperationCanceledException();

            IsverenListesiYukle();           // öneri listesini yenile
            txtIsveren.Text = f.AdSoyad;     // eklenen işvereni kutuya yaz
            isverenler[f.AdSoyad] = f.IsverenId;
        }

        // Yazılan işveren adının kişi numarası (bulunamazsa -1)
        int IsverenId() =>
            isverenler.TryGetValue(txtIsveren.Text.Trim(), out var id) ? id : -1;

        // ---------------- İl ve ilçe (yazılabilir kutular) ----------------
        // Yazdıkça öneri gelir. Kayıtlı olmayan il veya ilçe yazılırsa eklemeyi önerir (kural 7).
        static readonly System.Globalization.CultureInfo Tr = new("tr-TR");
        readonly Dictionary<string, int> iller = new(StringComparer.Create(Tr, true));
        readonly Dictionary<string, int> ilceler = new(StringComparer.Create(Tr, true));   // seçili ilin ilçeleri

        // "aDaPAzarı" -> "Adapazarı" (Türkçe büyük/küçük harf kurallarıyla)
        static string Duzgun(string s) => Tr.TextInfo.ToTitleCase(s.Trim().ToLower(Tr));

        void IlListesiYukle()
        {
            iller.Clear();
            var oneri = new AutoCompleteStringCollection();
            foreach (DataRow r in Db.Table("SELECT il_id, il_adi FROM il ORDER BY il_adi").Rows)
            {
                iller[r["il_adi"].ToString()] = Convert.ToInt32(r["il_id"]);
                oneri.Add(r["il_adi"].ToString());
            }
            txtIl.AutoCompleteCustomSource = oneri;
            IlceOnerileriYukle();
        }

        // Yazılan ilin ilçelerini öneri listesine yükler
        void IlceOnerileriYukle()
        {
            ilceler.Clear();
            var oneri = new AutoCompleteStringCollection();
            if (iller.TryGetValue(txtIl.Text.Trim(), out var ilId))
            {
                foreach (DataRow r in Db.Table("SELECT ilce_id, ilce_adi FROM ilce WHERE il_id = @il ORDER BY ilce_adi",
                                               ("@il", ilId)).Rows)
                {
                    ilceler[r["ilce_adi"].ToString()] = Convert.ToInt32(r["ilce_id"]);
                    oneri.Add(r["ilce_adi"].ToString());
                }
            }
            txtIlce.AutoCompleteCustomSource = oneri;
        }

        private void txtIl_TextChanged(object sender, EventArgs e)
        {
            if (Calisiyor) Guard(IlceOnerileriYukle);
        }

        // Yazılan il ve ilçenin ilçe numarasını bulur; kayıtlı değilse eklemeyi önerir
        int IlceIdBul()
        {
            string il = txtIl.Text.Trim(), ilce = txtIlce.Text.Trim();
            if (il == "" || ilce == "") throw new Exception("İl ve ilçe boş bırakılamaz.");

            // İl
            if (!iller.TryGetValue(il, out var ilId))
            {
                il = Duzgun(il);
                if (MessageBox.Show("\"" + il + "\" adlı il kayıtlı değil.\n\nYeni il olarak eklensin mi?", "İl bulunamadı",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    throw new OperationCanceledException();
                ilId = Convert.ToInt32(Db.Scalar("INSERT INTO il (il_adi) VALUES (@a) RETURNING il_id", ("@a", il)));
                IlListesiYukle();
                txtIl.Text = il;
            }

            // İlçe (seçili ilin içinde aranır; aynı adlı ilçe farklı illerde olabilir)
            if (!ilceler.TryGetValue(ilce, out var ilceId))
            {
                ilce = Duzgun(ilce);
                if (MessageBox.Show("\"" + ilce + "\" adlı ilçe " + il + " ilinde kayıtlı değil.\n\nYeni ilçe olarak eklensin mi?",
                                    "İlçe bulunamadı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    throw new OperationCanceledException();
                ilceId = Convert.ToInt32(Db.Scalar("INSERT INTO ilce (il_id, ilce_adi) VALUES (@il, @a) RETURNING ilce_id",
                                                   ("@il", ilId), ("@a", ilce)));
                IlceOnerileriYukle();
                txtIlce.Text = ilce;
            }
            return ilceId;
        }

        private void btnAra_Click(object sender, EventArgs e) => Guard(IsyeriYukle);

        private void btnTumu_Click(object sender, EventArgs e) => Guard(() => { txtAra.Clear(); IsyeriYukle(); });

        private void txtAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Guard(IsyeriYukle);
            }
        }

        private void dgvIsyeri_SelectionChanged(object sender, EventArgs e) => FormaDoldur();

        private void chkKapanis_CheckedChanged(object sender, EventArgs e) => dtpKapanis.Enabled = chkKapanis.Checked;

        // EKLEME
        private void btnEkle_Click(object sender, EventArgs e) => Guard(() =>
        {
            seciliIdIcin = 0;
            var id = Db.Scalar(@"INSERT INTO isyeri (sicil_no, unvan, adres, ilce_id, tehlike_sinifi_id, isveren_id, acilis_tarihi, kapanis_tarihi)
                                 VALUES (@s, @u, @a, @ilce, @th, @iv, @ac::date, @kp::date) RETURNING isyeri_id",
                               Parametreler());
            Bilgi("İşyeri eklendi.");
            IsyeriYukle();
        });

        // GÜNCELLEME
        private void btnGuncelle_Click(object sender, EventArgs e) => Guard(() =>
        {
            var id = SeciliId();
            if (id == null) { MessageBox.Show("Önce listeden bir işyeri seçin."); return; }
            seciliIdIcin = id.Value;
            var p = Parametreler().Append(("@id", (object)id.Value)).ToArray();
            Db.Exec(@"UPDATE isyeri SET sicil_no=@s, unvan=@u, adres=@a, ilce_id=@ilce, tehlike_sinifi_id=@th,
                             isveren_id=@iv, acilis_tarihi=@ac::date, kapanis_tarihi=@kp::date
                       WHERE isyeri_id=@id", p);
            Bilgi("İşyeri güncellendi.");
            IsyeriYukle();
        });

        // SİLME
        private void btnSil_Click(object sender, EventArgs e) => Guard(() =>
        {
            var id = SeciliId();
            if (id == null) { MessageBox.Show("Önce listeden bir işyeri seçin."); return; }
            if (MessageBox.Show("Seçili işyeri silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            Db.Exec("DELETE FROM isyeri WHERE isyeri_id=@id", ("@id", id.Value));
            Bilgi("İşyeri silindi.");
            IsyeriYukle();
        });

        // Kural 24: işyeri tablosundaki işlemlerin günlüğü
        private void btnIsyeriLog_Click(object sender, EventArgs e) => Guard(() => IslemGunluguGoster("isyeri", "İşyeri"));

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            // CurrentCell boşaltılmazsa seçili satır formu tekrar doldurur
            dgvIsyeri.CurrentCell = null;
            dgvIsyeri.ClearSelection();
            txtSicil.Clear(); txtUnvan.Clear(); txtAdres.Clear(); txtIsveren.Clear();
            txtIl.Clear(); txtIlce.Clear();
            chkKapanis.Checked = false;
            dtpAcilis.Value = DateTime.Today;
            txtSicil.Focus();
        }
    }
}
