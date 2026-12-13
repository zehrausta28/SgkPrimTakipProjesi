namespace SgkPrimTakip
{
    // Ana pencere: yalnızca başlık, sekmeler ve durum çubuğu.
    // Her sekmenin içeriği ayrı bir dosyadadır:
    //   IsyeriPanel.cs   -> İşyeri: arama, ekleme, silme, güncelleme
    //   CalismaPanel.cs  -> Çalışanlar (çalışma kayıtları)
    //   BildirgePanel.cs -> Prim bildirgesi, borç durumu ve fonksiyonlar
    //   OdemePanel.cs    -> Ödeme girişi
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblDurum.Text = "Bağlı: " + Db.Ozet;
        }

        // Sekme değişince o sekmenin listeleri yenilenir
        // (ör. İşyeri sekmesinde yeni işyeri eklendiyse Ödeme sekmesinde de görünsün).
        private void tabAna_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabAna.SelectedTab == tabIsyeri) ucIsyeri.Yenile();
            else if (tabAna.SelectedTab == tabCalisma) ucCalisma.Yenile();
            else if (tabAna.SelectedTab == tabBildirge) ucBildirge.Yenile();
            else if (tabAna.SelectedTab == tabOdeme) ucOdeme.Yenile();
        }
    }
}
