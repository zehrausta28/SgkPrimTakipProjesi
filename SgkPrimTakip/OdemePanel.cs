using static SgkPrimTakip.Ortak;

namespace SgkPrimTakip
{
    // Sekme 3: Ödeme girişi
    // Kullanılan veritabanı nesneleri: sp_odeme_kaydet (saklı yordam);
    // dağıtım eklenirken trg_dagitim_1_kontrol, trg_dagitim_2_durum; ödemede trg_odeme_log çalışır.
    public partial class OdemePanel : UserControl
    {
        bool yukleniyor = true;

        public OdemePanel()
        {
            InitializeComponent();
        }

        private void OdemePanel_Load(object sender, EventArgs e)
        {
            if (DesignMode || !Calisiyor) return;
            cmbTur.Items.Clear();
            cmbTur.Items.AddRange(new object[] { "BANKA", "NAKIT" });
            cmbTur.SelectedIndex = 0;
            Yenile();
        }

        // Sekmeye her gelindiğinde çağrılır
        public void Yenile()
        {
            if (!Calisiyor) return;
            yukleniyor = true;
            Guard(() =>
            {
                Fill(cmbIsOde, ISYERI_COMBO_SQL);
                OdemeYukle();
            });
            yukleniyor = false;
        }

        void OdemeYukle()
        {
            int i = Sec(cmbIsOde);
            // Yalnızca borcu kalan bildirgeler listelenir
            Fill(cmbBildOde, @"SELECT bildirge_id,
                                      yil || '-' || lpad(ay::text, 2, '0') || '   (kalan: ' || to_char(kalan, 'FM999G999G990D00') || ' TL)' AS ad
                                 FROM v_bildirge_ozet WHERE isyeri_id = @i AND kalan > 0 ORDER BY yil, ay",
                 ("@i", i));

            // Ödenecek borç kalmadıysa listede "Borç yoktur" yazar, ödeme alanları kapanır
            bool borcVar = cmbBildOde.Items.Count > 0;
            if (!borcVar)
            {
                cmbBildOde.DataSource = null;
                cmbBildOde.DisplayMember = "";
                cmbBildOde.ValueMember = "";
                cmbBildOde.Items.Clear();
                cmbBildOde.Items.Add(i > 0 ? "Borç yoktur" : "-");
                cmbBildOde.SelectedIndex = 0;
                nudTutar.Value = 0;
            }
            cmbBildOde.Enabled = nudTutar.Enabled = cmbTur.Enabled = txtBelge.Enabled = dtpOde.Enabled = borcVar;
            btnOdemeKaydet.Enabled = borcVar;

            var dt = Db.Table(@"SELECT o.odeme_id, o.odeme_tarihi, o.tutar, o.odeme_turu,
                                       COALESCE(b.dekont_no, n.makbuz_no) AS belge_no
                                  FROM odeme o
                                  LEFT JOIN banka_odemesi b ON b.odeme_id = o.odeme_id
                                  LEFT JOIN nakit_odeme  n ON n.odeme_id = o.odeme_id
                                 WHERE o.isyeri_id = @i ORDER BY o.odeme_id DESC",
                              ("@i", i));
            Bind(dgvOdeme, dt);
        }

        private void cmbIsOde_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!yukleniyor) Guard(OdemeYukle);
        }

        // Seçili bildirgenin kalan borcu (kural 25)
        decimal KalanBorc(int bildirge) =>
            Convert.ToDecimal(Db.Scalar("SELECT kalan FROM v_bildirge_ozet WHERE bildirge_id = @b", ("@b", bildirge)));

        // Bildirge seçilince tutar kutusuna kalan borç gelir
        private void cmbBildOde_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor || !Calisiyor) return;
            int b = Sec(cmbBildOde);
            if (b > 0) Guard(() => nudTutar.Value = Math.Min(KalanBorc(b), nudTutar.Maximum));
        }

        // Kural 24: ödeme tablosundaki işlemlerin günlüğü
        private void btnOdemeLog_Click(object sender, EventArgs e) => Guard(() => IslemGunluguGoster("odeme", "Ödeme"));

        private void btnOdemeKaydet_Click(object sender, EventArgs e) => Guard(() =>
        {
            int bildirge = Sec(cmbBildOde);
            if (bildirge < 0) { MessageBox.Show("Ödenecek (borcu kalan) bir bildirge seçin."); return; }
            if (nudTutar.Value <= 0) { MessageBox.Show("Tutar sıfırdan büyük olmalı (kural 21)."); return; }

            // Kural 23: bildirgeye yapılan ödeme borcu aşamaz (veritabanında trg_dagitim_1_kontrol da denetler)
            decimal kalan = KalanBorc(bildirge);
            if (nudTutar.Value > kalan)
            {
                if (MessageBox.Show("Girilen tutar (" + nudTutar.Value.ToString("N2") + " TL) bildirgenin kalan borcunu (" +
                                    kalan.ToString("N2") + " TL) aşıyor (kural 23).\n\nTutar kalan borç kadar yapılsın mı?",
                                    "Tutar borcu aşıyor", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;
                nudTutar.Value = kalan;
            }
            if (txtBelge.Text.Trim() == "") { MessageBox.Show("Belge no (dekont / makbuz) girin."); return; }

            // Saklı yordam çağrısı: odeme + banka_odemesi/nakit_odeme + odeme_dagitim tek işlemde
            Db.Exec("CALL sp_odeme_kaydet(@i::int, @b::int, @t::numeric, @tur::varchar, @belge::varchar, @tarih::date)",
                    ("@i", Sec(cmbIsOde)), ("@b", bildirge), ("@t", nudTutar.Value),
                    ("@tur", cmbTur.Text), ("@belge", txtBelge.Text.Trim()), ("@tarih", Tarih(dtpOde)));
            // Kural 23: dağıtımdan sonra bildirgenin durumu tetikleyiciyle güncellenir
            var durum = Db.Scalar("SELECT durum FROM prim_bildirgesi WHERE bildirge_id = @b", ("@b", bildirge));
            Bilgi("Ödeme kaydedildi.\n\nBildirgenin yeni durumu: " + durum);
            nudTutar.Value = 0;
            txtBelge.Clear();
            OdemeYukle();
        });
    }
}
