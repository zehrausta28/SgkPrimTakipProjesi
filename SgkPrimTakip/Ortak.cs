using System.Data;
using Npgsql;

namespace SgkPrimTakip
{
    // Tüm ekranların ortak kullandığı yardımcılar.
    public static class Ortak
    {
        public const string ISYERI_COMBO_SQL =
            "SELECT isyeri_id, sicil_no || ' - ' || unvan AS ad FROM isyeri ORDER BY isyeri_id";

        // Uygulama Visual Studio tasarımcısında değil, gerçekten çalışıyor mu?
        // (Tasarımcıda veritabanına bağlanmaya çalışmasın diye kullanılır.)
        public static bool Calisiyor => !string.IsNullOrEmpty(Db.ConnStr);

        // DataGridView sütun başlıklarının Türkçe karşılıkları
        static readonly Dictionary<string, string> Basliklar = new()
        {
            ["isyeri_id"] = "No", ["sicil_no"] = "Sicil no", ["unvan"] = "Unvan", ["adres"] = "Adres",
            ["ilce"] = "İl / İlçe", ["tehlike"] = "Tehlike sınıfı", ["isveren"] = "İşveren",
            ["acilis_tarihi"] = "Açılış", ["kapanis_tarihi"] = "Kapanış",
            ["bildirge_id"] = "Bildirge no", ["yil"] = "Yıl", ["ay"] = "Ay",
            ["son_odeme_tarihi"] = "Son ödeme", ["durum"] = "Durum",
            ["toplam_borc"] = "Toplam borç", ["odenen"] = "Ödenen", ["kalan"] = "Kalan",
            ["sigortali"] = "Sigortalı", ["gun_sayisi"] = "Gün", ["prime_esas_kazanc"] = "Prime esas kazanç",
            ["prim_tutari"] = "Prim tutarı", ["odeme_id"] = "Ödeme no", ["odeme_tarihi"] = "Tarih",
            ["tutar"] = "Tutar", ["odeme_turu"] = "Tür", ["belge_no"] = "Belge no"
        };

        // ComboBox'u sorgu sonucuyla doldurur: 1. sütun = değer (id), 2. sütun = görünen metin.
        // Önceden seçili olan değer listede hâlâ varsa seçili kalır.
        public static void Fill(ComboBox cb, string sql, params (string, object)[] p)
        {
            object eski = cb.SelectedValue is DataRowView ? null : cb.SelectedValue;
            var dt = Db.Table(sql, p);
            cb.DataSource = null;
            cb.Items.Clear();            // önceden elle eklenmiş bir yazı ("Borç yoktur" gibi) varsa temizle
            cb.DisplayMember = dt.Columns[1].ColumnName;
            cb.ValueMember = dt.Columns[0].ColumnName;
            cb.DataSource = dt;
            if (eski != null) cb.SelectedValue = eski;
            if (cb.SelectedIndex < 0 && cb.Items.Count > 0) cb.SelectedIndex = 0;
        }

        // ComboBox'ta seçili kaydın id'si (seçim yoksa -1)
        public static int Sec(ComboBox cb)
        {
            if (cb.SelectedValue == null || cb.SelectedValue is DataRowView) return -1;
            return Convert.ToInt32(cb.SelectedValue);
        }

        public static object Tarih(DateTimePicker d) => DateOnly.FromDateTime(d.Value);

        // Tabloyu DataGridView'e bağlar; başlıkları Türkçeleştirir, para ve tarih biçimini ayarlar
        public static void Bind(DataGridView g, DataTable dt)
        {
            g.DataSource = dt;
            foreach (DataGridViewColumn c in g.Columns)
            {
                if (Basliklar.TryGetValue(c.Name, out var baslik)) c.HeaderText = baslik;
                if (c.ValueType == typeof(decimal)) c.DefaultCellStyle.Format = "N2";
                else if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }

        // Kural 24: işlem günlüğünü (islem_log) ayrı bir pencerede gösterir.
        // Kayıtları trg_isyeri_log ve trg_odeme_log tetikleyicileri yazar.
        public static void IslemGunluguGoster(string tablo, string baslik)
        {
            var dt = Db.Table(@"SELECT log_id, islem_zamani, islem_turu, kayit_id, aciklama
                                  FROM islem_log WHERE tablo_adi = @t
                                 ORDER BY log_id DESC LIMIT 300", ("@t", tablo));
            using var f = new Form
            {
                Text = baslik + " - işlem günlüğü (kural 24)",
                Size = new Size(900, 520),
                StartPosition = FormStartPosition.CenterParent,
                Font = new Font("Segoe UI", 9.75F),
                MinimizeBox = false
            };
            var g = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = SystemColors.Window,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            var bilgi = new Label
            {
                Dock = DockStyle.Top, Height = 40, Padding = new Padding(8), ForeColor = Color.DimGray,
                Text = "Bu tablodaki her ekleme, güncelleme ve silme işlemi tetikleyici tarafından otomatik olarak kaydedilir. " +
                       "Toplam " + dt.Rows.Count + " kayıt (en yeni üstte)."
            };
            f.Controls.Add(g);
            f.Controls.Add(bilgi);
            f.Shown += (s, e) =>
            {
                g.DataSource = dt;
                g.Columns["log_id"].HeaderText = "Log no";
                g.Columns["islem_zamani"].HeaderText = "Zaman";
                g.Columns["islem_zamani"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
                g.Columns["islem_turu"].HeaderText = "İşlem";
                g.Columns["kayit_id"].HeaderText = "Kayıt no";
                g.Columns["aciklama"].HeaderText = "Açıklama";
                g.Columns["aciklama"].FillWeight = 220;
            };
            f.ShowDialog();
        }

        public static void Bilgi(string mesaj) =>
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Veritabanı kuralı (tetikleyici / CHECK / FK) hatalarını kullanıcıya anlaşılır gösterir.
        // Tetikleyicideki RAISE EXCEPTION mesajı burada PostgresException olarak yakalanır.
        public static void Guard(Action a)
        {
            try { a(); }
            catch (OperationCanceledException) { /* kullanıcı vazgeçti */ }
            catch (PostgresException ex)
            {
                string mesaj = ex.SqlState switch
                {
                    "23503" => "Bu kayda bağlı başka kayıtlar olduğu için işlem yapılamaz.\n\n(" + ex.MessageText + ")",
                    "23505" => "Bu değer zaten kayıtlı (tekil olmalı).\n\n(" + ex.MessageText + ")",
                    "23514" => "Girilen değer bir veritabanı kuralına (CHECK) uymuyor.\n\n(" + ex.MessageText + ")",
                    _ => ex.MessageText
                };
                MessageBox.Show(mesaj, "Veritabanı kuralı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
