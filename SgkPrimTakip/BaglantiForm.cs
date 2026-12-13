using Npgsql;

namespace SgkPrimTakip
{
    // Başlangıçta veritabanı bağlantı bilgilerini soran pencere.
    // Şifre kodda saklanmaz; her açılışta kullanıcıdan istenir.
    public partial class BaglantiForm : Form
    {
        public string BaglantiCumlesi { get; private set; } = "";

        public BaglantiForm()
        {
            InitializeComponent();
        }

        private void BaglantiForm_Load(object sender, EventArgs e)
        {
            // Ortak Neon veritabanının bilgileri (şifre hariç)
            txtHost.Text = "ep-silent-rice-bg2aktho.c-9.eu-central-1.aws.neon.tech";
            txtPort.Text = "5432";
            txtDb.Text = "neondb";
            txtUser.Text = "neondb_owner";
            ActiveControl = txtPass;
        }

        private void btnBaglan_Click(object sender, EventArgs e)
        {
            var b = new NpgsqlConnectionStringBuilder
            {
                Host = txtHost.Text.Trim(),
                Port = int.TryParse(txtPort.Text.Trim(), out var port) ? port : 5432,
                Database = txtDb.Text.Trim(),
                Username = txtUser.Text.Trim(),
                Password = txtPass.Text,
                SslMode = chkSsl.Checked ? SslMode.Require : SslMode.Disable,
                Timeout = 30
            };

            Cursor = Cursors.WaitCursor;
            btnBaglan.Enabled = false;
            try
            {
                using var c = new NpgsqlConnection(b.ConnectionString);
                c.Open();   // bağlantıyı dene
                BaglantiCumlesi = b.ConnectionString;
                Db.Ozet = $"{b.Username}@{b.Host}/{b.Database}";
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı:\n\n" + ex.Message, "Bağlantı hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnBaglan.Enabled = true;
            }
        }
    }
}
