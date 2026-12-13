namespace SgkPrimTakip
{
    internal static class Program
    {
        /// <summary>Uygulamanın giriş noktası.</summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1) Bağlantı penceresi: bağlantı başarılı olursa OK döner
            using (var giris = new BaglantiForm())
            {
                if (giris.ShowDialog() != DialogResult.OK) return;
                Db.ConnStr = giris.BaglantiCumlesi;
            }

            // 2) Ana ekran
            Application.Run(new MainForm());
        }
    }
}
