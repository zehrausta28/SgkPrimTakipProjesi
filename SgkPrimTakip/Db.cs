using System.Data;
using Npgsql;

namespace SgkPrimTakip
{
    // Veritabanı erişim yardımcısı: tüm sorgular, fonksiyon ve yordam çağrıları buradan geçer.
    // Parametreli sorgu kullanılır (SQL injection'a karşı güvenli).
    public static class Db
    {
        public static string ConnStr = "";

        // Durum çubuğunda gösterilecek kısa bağlantı bilgisi (şifresiz)
        public static string Ozet = "";

        // SELECT sorgusu: sonucu DataTable olarak döndürür
        public static DataTable Table(string sql, params (string, object)[] p)
        {
            using var conn = new NpgsqlConnection(ConnStr);
            conn.Open();
            using var cmd = Komut(conn, sql, p);
            using var rd = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(rd);
            return dt;
        }

        // INSERT/UPDATE/DELETE ve CALL (saklı yordam) için
        public static int Exec(string sql, params (string, object)[] p)
        {
            using var conn = new NpgsqlConnection(ConnStr);
            conn.Open();
            using var cmd = Komut(conn, sql, p);
            return cmd.ExecuteNonQuery();
        }

        // Tek değer döndüren sorgu / fonksiyon çağrısı
        public static object Scalar(string sql, params (string, object)[] p)
        {
            using var conn = new NpgsqlConnection(ConnStr);
            conn.Open();
            using var cmd = Komut(conn, sql, p);
            return cmd.ExecuteScalar();
        }

        static NpgsqlCommand Komut(NpgsqlConnection conn, string sql, (string, object)[] p)
        {
            var cmd = new NpgsqlCommand(sql, conn);
            foreach (var (ad, deger) in p)
                cmd.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
            return cmd;
        }
    }
}
