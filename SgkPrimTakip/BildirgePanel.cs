using System.Data;
using static SgkPrimTakip.Ortak;

namespace SgkPrimTakip
{
    // Sekme: Prim bildirgesi ve borç durumu (tek ekran)
    // Sol taraf : işyerinin bildirgeleri ve seçili bildirgenin detayı
    // Sağ taraf : işyerinin borç durumu ve seçili bildirge üzerinde hesaplamalar
    //
    // Kullanılan veritabanı nesneleri:
    //   sp_bildirge_olustur (fonksiyon, SELECT ile)   sp_gecikme_zammi_isle (saklı yordam, CALL ile)
    //   fn_isyeri_borc_durumu, fn_prim_hesapla, fn_gecikme_zammi_hesapla (fonksiyonlar)
    //   v_bildirge_ozet (görünüm)
    //   Detay eklenirken trg_detay_1_kazanc_kontrol ve trg_detay_2_prim_hesapla tetikleyicileri çalışır.
    public partial class BildirgePanel : UserControl
    {
        bool yukleniyor = true;

        public BildirgePanel()
        {
            InitializeComponent();
        }

        private void BildirgePanel_Load(object sender, EventArgs e)
        {
            if (DesignMode || !Calisiyor) return;
            Yenile();
        }

        // Sekmeye her gelindiğinde çağrılır
        public void Yenile()
        {
            if (!Calisiyor) return;
            yukleniyor = true;
            Guard(() =>
            {
                Fill(cmbIsBil, ISYERI_COMBO_SQL);
                Fill(cmbDonem, "SELECT donem_id, yil || '-' || lpad(ay::text, 2, '0') AS ad FROM donem ORDER BY yil, ay");
                BildirgeYukle();
            });
            yukleniyor = false;
        }

        // Seçili işyerinin bildirgeleri + borç durumu
        void BildirgeYukle()
        {
            var dt = Db.Table(@"SELECT bildirge_id, yil, ay, son_odeme_tarihi, durum, toplam_borc, odenen, kalan
                                  FROM v_bildirge_ozet WHERE isyeri_id = @i ORDER BY yil, ay",
                              ("@i", Sec(cmbIsBil)));
            Bind(dgvBildirge, dt);
            BorcGoster();
            SeciliBildirgeDegisti();
        }

        // Fonksiyon çağrısı: fn_isyeri_borc_durumu(isyeri_id) -> toplam_borc, odenen, kalan
        void BorcGoster()
        {
            var dt = Db.Table("SELECT * FROM fn_isyeri_borc_durumu(@i)", ("@i", Sec(cmbIsBil)));
            if (dt.Rows.Count == 0)
            {
                lblToplamBorc.Text = lblOdenen.Text = lblKalan.Text = "-";
                return;
            }
            var r = dt.Rows[0];
            lblToplamBorc.Text = Convert.ToDecimal(r[0]).ToString("N2") + " TL";
            lblOdenen.Text = Convert.ToDecimal(r[1]).ToString("N2") + " TL";
            decimal kalan = Convert.ToDecimal(r[2]);
            if (kalan <= 0)
            {
                lblKalan.Text = "Borç yoktur";
                lblKalan.ForeColor = Color.SeaGreen;
            }
            else
            {
                lblKalan.Text = kalan.ToString("N2") + " TL";
                lblKalan.ForeColor = Color.FromArgb(192, 57, 43);
            }
        }

        // Listede seçili bildirge (yoksa -1)
        int SeciliBildirge()
        {
            if (dgvBildirge.CurrentRow?.DataBoundItem is DataRowView v)
                return Convert.ToInt32(v.Row["bildirge_id"]);
            return -1;
        }

        // Seçili bildirge değişince: detay listesi ve sağdaki "Seçili bildirge" yazıları güncellenir
        void SeciliBildirgeDegisti()
        {
            int b = SeciliBildirge();
            bool secili = b > 0;
            btnZamHesapla.Enabled = secili;
            lblZamSonuc.Text = "Gecikme zammı: -";

            if (!secili)
            {
                dgvDetay.DataSource = null;
                lblSeciliZam.Text = dgvBildirge.Rows.Count == 0 ? "Seçili bildirge: bu işyerinin bildirgesi yok" : "Seçili bildirge: -";
                DetaySecildi();
                return;
            }

            var row = ((DataRowView)dgvBildirge.CurrentRow.DataBoundItem).Row;
            string ad = $"Seçili bildirge: No {b}  ({row["yil"]}-{Convert.ToInt32(row["ay"]):00})";
            lblSeciliZam.Text = ad;

            var dt = Db.Table(@"SELECT k.ad || ' ' || k.soyad AS sigortali, d.gun_sayisi,
                                       d.prime_esas_kazanc, d.prim_tutari
                                  FROM prim_bildirgesi_detay d
                                  JOIN kisi k ON k.kisi_id = d.sigortali_id
                                 WHERE d.bildirge_id = @b ORDER BY k.ad",
                              ("@b", b));
            Bind(dgvDetay, dt);
            DetaySecildi();
        }

        // ---------------- Prim kontrolü ----------------
        // Detayda seçili sigortalının kazancı kutuya gelir. "Hesapla ve karşılaştır" ile
        // fn_prim_hesapla fonksiyonunun sonucu, tetikleyicinin kaydettiği prim tutarıyla karşılaştırılır.

        decimal? seciliKazanc;   // detaydaki kayıtlı prime esas kazanç
        decimal? kayitliPrim;    // detaydaki kayıtlı prim tutarı (trg_detay_2_prim_hesapla yazdı)

        void DetaySecildi()
        {
            lblPrimSonuc.Text = "Fonksiyon sonucu: -";
            lblPrimKarsilastir.Text = "";

            if (dgvDetay.CurrentRow?.DataBoundItem is not DataRowView v)
            {
                seciliKazanc = kayitliPrim = null;
                lblSeciliPrim.Text = "Alttaki detaydan bir sigortalı seçin";
                lblPrimKayitli.Text = "Kayıtlı prim (tetikleyici): -";
                btnPrimHesapla.Enabled = false;
                return;
            }

            var r = v.Row;
            seciliKazanc = Convert.ToDecimal(r["prime_esas_kazanc"]);
            kayitliPrim = Convert.ToDecimal(r["prim_tutari"]);
            lblSeciliPrim.Text = "Seçili sigortalı: " + r["sigortali"] + "  (bildirge No " + SeciliBildirge() + ")";
            nudKazanc.Value = Math.Min(seciliKazanc.Value, nudKazanc.Maximum);
            lblPrimKayitli.Text = "Kayıtlı prim (tetikleyici): " + kayitliPrim.Value.ToString("N2") + " TL";
            btnPrimHesapla.Enabled = true;
        }

        private void dgvDetay_SelectionChanged(object sender, EventArgs e)
        {
            if (!yukleniyor) DetaySecildi();
        }

        private void cmbIsBil_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!yukleniyor) Guard(BildirgeYukle);
        }

        private void dgvBildirge_SelectionChanged(object sender, EventArgs e)
        {
            if (!yukleniyor) Guard(SeciliBildirgeDegisti);
        }

        private void btnBildirgeOlustur_Click(object sender, EventArgs e) => Guard(() =>
        {
            // Kural 15: bir işyeri için bir dönemde en fazla bir bildirge
            var mevcut = Db.Scalar("SELECT bildirge_id FROM prim_bildirgesi WHERE isyeri_id = @i AND donem_id = @d",
                                   ("@i", Sec(cmbIsBil)), ("@d", Sec(cmbDonem)));
            if (mevcut != null && mevcut != DBNull.Value)
            {
                MessageBox.Show("Bu işyeri için " + cmbDonem.Text + " döneminde zaten bir bildirge var (No " + mevcut + ").\n\n" +
                                "Bir işyeri için bir dönemde en fazla bir prim bildirgesi düzenlenir (kural 15).",
                                "Bildirge oluşturulamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Fonksiyon çağrısı (SELECT ile): sp_bildirge_olustur(isyeri_id, donem_id) -> yeni bildirge_id
            var id = Db.Scalar("SELECT sp_bildirge_olustur(@i, @d)", ("@i", Sec(cmbIsBil)), ("@d", Sec(cmbDonem)));
            Bilgi("Bildirge oluşturuldu. Bildirge no: " + id + "\n\n" +
                  "Dönemde çalışan her sigortalı için gün sayısı ve prime esas kazanç eklendi; " +
                  "prim tutarları tetikleyiciyle otomatik hesaplandı (kural 16-19).");
            BildirgeYukle();
        });

        // Bildirge oluşturulduktan sonra eklenen (o dönemde çalışan) sigortalıları seçili bildirgeye ekler.
        // Veritabanı fonksiyonu: fn_bildirge_detay_tamamla(bildirge_id) -> eklenen satır sayısı
        private void btnEksikEkle_Click(object sender, EventArgs e) => Guard(() =>
        {
            int b = SeciliBildirge();
            if (b < 0) { MessageBox.Show("Önce listeden bir bildirge seçin."); return; }

            int adet = Convert.ToInt32(Db.Scalar("SELECT fn_bildirge_detay_tamamla(@b)", ("@b", b)));
            BildirgeYukle();
            BildirgeSec(b);

            if (adet == 0)
                Bilgi("Bu bildirgenin döneminde çalışıp bildirgede olmayan sigortalı yok.\n\n" +
                      "Bildirgede yalnızca o ay içinde bu işyerinde çalışan sigortalılar yer alır (kural 16).");
            else
                Bilgi(adet + " sigortalı bildirgeye eklendi. Prim tutarları tetikleyiciyle hesaplandı (kural 19), " +
                      "bildirge borcu ve durumu güncellendi (kural 23, 25).");
        });

        // Listede verilen numaralı bildirgeyi seçili hâle getirir
        void BildirgeSec(int bildirgeId)
        {
            foreach (DataGridViewRow row in dgvBildirge.Rows)
            {
                if (row.DataBoundItem is DataRowView v && Convert.ToInt32(v.Row["bildirge_id"]) == bildirgeId)
                {
                    dgvBildirge.CurrentCell = row.Cells[0];
                    SeciliBildirgeDegisti();
                    return;
                }
            }
        }

        private void btnZamIsle_Click(object sender, EventArgs e) => Guard(() =>
        {
            DateTime t = dtpZam.Value.Date;
            if (t > DateTime.Today)
            {
                MessageBox.Show("Zam tarihi bugünden ileri bir tarih olamaz.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Bu tarihte son ödeme tarihi geçmiş ve tamamı ödenmemiş bildirge var mı?
            long adet = Convert.ToInt64(Db.Scalar(@"
                SELECT COUNT(*) FROM prim_bildirgesi b
                  JOIN donem d ON d.donem_id = b.donem_id
                 WHERE d.son_odeme_tarihi < @t::date AND b.durum <> 'ODENDI'", ("@t", Tarih(dtpZam))));
            if (adet == 0)
            {
                MessageBox.Show("Seçilen tarihte (" + t.ToString("dd.MM.yyyy") + ") son ödeme tarihi geçmiş ve borcu kalan bildirge yok.\n\n" +
                                "Gecikme zammı tarihi, bildirgelerin son ödeme tarihinden sonra olmalıdır.",
                                "Gecikme zammı işlenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Saklı yordam çağrısı (CALL ile): sp_gecikme_zammi_isle(tarih)
            Db.Exec("CALL sp_gecikme_zammi_isle(@t::date)", ("@t", Tarih(dtpZam)));
            Bilgi(adet + " bildirge için gecikme zammı " + t.ToString("dd.MM.yyyy") + " tarihine göre hesaplanıp işlendi.");
            BildirgeYukle();
        });

        private void btnPrimHesapla_Click(object sender, EventArgs e) => Guard(() =>
        {
            int b = SeciliBildirge();
            if (b < 0) { MessageBox.Show("Önce listeden bir bildirge seçin."); return; }

            // Fonksiyon çağrısı: fn_prim_hesapla(kazanç, bildirge_id)
            // Bildirgenin dönemi -> geçerli genel prim oranı; işyeri -> tehlike sınıfı (iş kazası oranı)
            decimal sonuc = Convert.ToDecimal(Db.Scalar("SELECT fn_prim_hesapla(@k::numeric, @b::int)",
                                                        ("@k", nudKazanc.Value), ("@b", b)));
            lblPrimSonuc.Text = "Fonksiyon sonucu: " + sonuc.ToString("N2") + " TL";

            if (seciliKazanc == null || kayitliPrim == null)
            {
                lblPrimKarsilastir.Text = "";
            }
            else if (nudKazanc.Value != seciliKazanc.Value)
            {
                // Kullanıcı kazancı değiştirdi: "bu kazançla prim ne olurdu?" hesabı
                lblPrimKarsilastir.ForeColor = Color.DimGray;
                lblPrimKarsilastir.Text = "Kazanç değiştirildi; karşılaştırma yapılmadı.";
            }
            else if (sonuc == kayitliPrim.Value)
            {
                lblPrimKarsilastir.ForeColor = Color.SeaGreen;
                lblPrimKarsilastir.Text = "✓ Kayıtlı prim fonksiyon sonucuyla eşleşiyor.";
            }
            else
            {
                lblPrimKarsilastir.ForeColor = Color.Firebrick;
                lblPrimKarsilastir.Text = "✗ Kayıtlı prim fonksiyon sonucundan farklı.";
            }
        });

        private void btnZamHesapla_Click(object sender, EventArgs e) => Guard(() =>
        {
            int b = SeciliBildirge();
            if (b < 0) { MessageBox.Show("Önce listeden bir bildirge seçin."); return; }
            // Seçilen tarih son ödeme tarihinden sonra olmalı
            var row = ((DataRowView)dgvBildirge.CurrentRow.DataBoundItem).Row;
            DateTime sonOdeme = Convert.ToDateTime(row["son_odeme_tarihi"]);
            if (dtpZamHesap.Value.Date <= sonOdeme.Date)
            {
                lblZamSonuc.Text = "Gecikme zammı: 0,00 TL";
                MessageBox.Show("Seçilen tarih bu bildirgenin son ödeme tarihinden (" + sonOdeme.ToString("dd.MM.yyyy") +
                                ") sonra değil; gecikme zammı oluşmaz.\n\nGecikme zammı için son ödeme tarihinden sonraki bir tarih seçin.",
                                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // fn_gecikme_zammi_hesapla(bildirge_id, tarih): yalnızca hesaplar, veritabanına yazmaz
            var r = Db.Scalar("SELECT fn_gecikme_zammi_hesapla(@b::int, @t::date)", ("@b", b), ("@t", Tarih(dtpZamHesap)));
            lblZamSonuc.Text = "Gecikme zammı: " + Convert.ToDecimal(r).ToString("N2") + " TL";
        });
    }
}
