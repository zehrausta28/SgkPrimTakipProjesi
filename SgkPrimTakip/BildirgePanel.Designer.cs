namespace SgkPrimTakip
{
    partial class BildirgePanel
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpBildirgeIslem = new System.Windows.Forms.GroupBox();
            this.lblIsBil = new System.Windows.Forms.Label();
            this.cmbIsBil = new System.Windows.Forms.ComboBox();
            this.lblDonem = new System.Windows.Forms.Label();
            this.cmbDonem = new System.Windows.Forms.ComboBox();
            this.btnBildirgeOlustur = new System.Windows.Forms.Button();
            this.lblZamTarihi = new System.Windows.Forms.Label();
            this.dtpZam = new System.Windows.Forms.DateTimePicker();
            this.btnZamIsle = new System.Windows.Forms.Button();
            this.lblBildirgeler = new System.Windows.Forms.Label();
            this.dgvBildirge = new System.Windows.Forms.DataGridView();
            this.lblDetay = new System.Windows.Forms.Label();
            this.dgvDetay = new System.Windows.Forms.DataGridView();
            this.btnEksikEkle = new System.Windows.Forms.Button();
            this.grpBorc = new System.Windows.Forms.GroupBox();
            this.lblBaslikToplamBorc = new System.Windows.Forms.Label();
            this.lblToplamBorc = new System.Windows.Forms.Label();
            this.lblBaslikOdenen = new System.Windows.Forms.Label();
            this.lblOdenen = new System.Windows.Forms.Label();
            this.lblBaslikKalan = new System.Windows.Forms.Label();
            this.lblKalan = new System.Windows.Forms.Label();
            this.grpPrim = new System.Windows.Forms.GroupBox();
            this.lblSeciliPrim = new System.Windows.Forms.Label();
            this.lblKazanc = new System.Windows.Forms.Label();
            this.nudKazanc = new System.Windows.Forms.NumericUpDown();
            this.btnPrimHesapla = new System.Windows.Forms.Button();
            this.lblPrimSonuc = new System.Windows.Forms.Label();
            this.lblPrimKayitli = new System.Windows.Forms.Label();
            this.lblPrimKarsilastir = new System.Windows.Forms.Label();
            this.grpZam = new System.Windows.Forms.GroupBox();
            this.lblSeciliZam = new System.Windows.Forms.Label();
            this.lblZamHesapTarih = new System.Windows.Forms.Label();
            this.dtpZamHesap = new System.Windows.Forms.DateTimePicker();
            this.btnZamHesapla = new System.Windows.Forms.Button();
            this.lblZamSonuc = new System.Windows.Forms.Label();
            this.grpBildirgeIslem.SuspendLayout();
            this.grpBorc.SuspendLayout();
            this.grpPrim.SuspendLayout();
            this.grpZam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBildirge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKazanc)).BeginInit();
            this.SuspendLayout();
            // 
            // grpBildirgeIslem
            // 
            this.grpBildirgeIslem.Controls.Add(this.lblIsBil);
            this.grpBildirgeIslem.Controls.Add(this.cmbIsBil);
            this.grpBildirgeIslem.Controls.Add(this.lblDonem);
            this.grpBildirgeIslem.Controls.Add(this.cmbDonem);
            this.grpBildirgeIslem.Controls.Add(this.btnBildirgeOlustur);
            this.grpBildirgeIslem.Controls.Add(this.lblZamTarihi);
            this.grpBildirgeIslem.Controls.Add(this.dtpZam);
            this.grpBildirgeIslem.Controls.Add(this.btnZamIsle);
            this.grpBildirgeIslem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBildirgeIslem.Location = new System.Drawing.Point(12, 10);
            this.grpBildirgeIslem.Size = new System.Drawing.Size(1164, 68);
            this.grpBildirgeIslem.Text = "Bildirge işlemleri";
            this.grpBildirgeIslem.Name = "grpBildirgeIslem";
            this.grpBildirgeIslem.TabIndex = 0;
            // 
            // lblIsBil
            // 
            this.lblIsBil.AutoSize = true;
            this.lblIsBil.Location = new System.Drawing.Point(15, 31);
            this.lblIsBil.Text = "İşyeri";
            this.lblIsBil.Name = "lblIsBil";
            this.lblIsBil.TabIndex = 0;
            // 
            // cmbIsBil
            // 
            this.cmbIsBil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIsBil.FormattingEnabled = true;
            this.cmbIsBil.Location = new System.Drawing.Point(70, 28);
            this.cmbIsBil.Size = new System.Drawing.Size(330, 25);
            this.cmbIsBil.Name = "cmbIsBil";
            this.cmbIsBil.TabIndex = 1;
            this.cmbIsBil.SelectedIndexChanged += new System.EventHandler(this.cmbIsBil_SelectedIndexChanged);
            // 
            // lblDonem
            // 
            this.lblDonem.AutoSize = true;
            this.lblDonem.Location = new System.Drawing.Point(415, 31);
            this.lblDonem.Text = "Dönem";
            this.lblDonem.Name = "lblDonem";
            this.lblDonem.TabIndex = 2;
            // 
            // cmbDonem
            // 
            this.cmbDonem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDonem.FormattingEnabled = true;
            this.cmbDonem.Location = new System.Drawing.Point(470, 28);
            this.cmbDonem.Size = new System.Drawing.Size(110, 25);
            this.cmbDonem.Name = "cmbDonem";
            this.cmbDonem.TabIndex = 3;
            // 
            // btnBildirgeOlustur
            // 
            this.btnBildirgeOlustur.Location = new System.Drawing.Point(595, 24);
            this.btnBildirgeOlustur.Size = new System.Drawing.Size(150, 32);
            this.btnBildirgeOlustur.Text = "Bildirge oluştur";
            this.btnBildirgeOlustur.UseVisualStyleBackColor = false;
            this.btnBildirgeOlustur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnBildirgeOlustur.ForeColor = System.Drawing.Color.White;
            this.btnBildirgeOlustur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBildirgeOlustur.FlatAppearance.BorderSize = 0;
            this.btnBildirgeOlustur.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBildirgeOlustur.Name = "btnBildirgeOlustur";
            this.btnBildirgeOlustur.TabIndex = 4;
            this.btnBildirgeOlustur.Click += new System.EventHandler(this.btnBildirgeOlustur_Click);
            // 
            // lblZamTarihi
            // 
            this.lblZamTarihi.AutoSize = true;
            this.lblZamTarihi.Location = new System.Drawing.Point(770, 31);
            this.lblZamTarihi.Text = "Zam tarihi";
            this.lblZamTarihi.Name = "lblZamTarihi";
            this.lblZamTarihi.TabIndex = 5;
            // 
            // dtpZam
            // 
            this.dtpZam.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpZam.Location = new System.Drawing.Point(845, 28);
            this.dtpZam.Size = new System.Drawing.Size(120, 25);
            this.dtpZam.Name = "dtpZam";
            this.dtpZam.TabIndex = 6;
            // 
            // btnZamIsle
            // 
            this.btnZamIsle.Location = new System.Drawing.Point(975, 24);
            this.btnZamIsle.Size = new System.Drawing.Size(175, 32);
            this.btnZamIsle.Text = "Gecikme zammını işle";
            this.btnZamIsle.UseVisualStyleBackColor = false;
            this.btnZamIsle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(137)))), ((int)(((byte)(16)))));
            this.btnZamIsle.ForeColor = System.Drawing.Color.White;
            this.btnZamIsle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZamIsle.FlatAppearance.BorderSize = 0;
            this.btnZamIsle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZamIsle.Name = "btnZamIsle";
            this.btnZamIsle.TabIndex = 7;
            this.btnZamIsle.Click += new System.EventHandler(this.btnZamIsle_Click);
            // 
            // lblBildirgeler
            // 
            this.lblBildirgeler.AutoSize = true;
            this.lblBildirgeler.Location = new System.Drawing.Point(12, 88);
            this.lblBildirgeler.Text = "Bildirgeler (bir satır seçin)";
            this.lblBildirgeler.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblBildirgeler.Name = "lblBildirgeler";
            this.lblBildirgeler.TabIndex = 1;
            // 
            // dgvBildirge
            // 
            this.dgvBildirge.AllowUserToAddRows = false;
            this.dgvBildirge.AllowUserToDeleteRows = false;
            this.dgvBildirge.AllowUserToResizeRows = false;
            this.dgvBildirge.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBildirge.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBildirge.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvBildirge.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBildirge.Location = new System.Drawing.Point(12, 112);
            this.dgvBildirge.MultiSelect = false;
            this.dgvBildirge.ReadOnly = true;
            this.dgvBildirge.RowHeadersVisible = false;
            this.dgvBildirge.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBildirge.Size = new System.Drawing.Size(766, 230);
            this.dgvBildirge.Name = "dgvBildirge";
            this.dgvBildirge.TabIndex = 2;
            this.dgvBildirge.SelectionChanged += new System.EventHandler(this.dgvBildirge_SelectionChanged);
            // 
            // lblDetay
            // 
            this.lblDetay.AutoSize = true;
            this.lblDetay.Location = new System.Drawing.Point(12, 352);
            this.lblDetay.Text = "Seçili bildirgenin detayı";
            this.lblDetay.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDetay.Name = "lblDetay";
            this.lblDetay.TabIndex = 3;
            // 
            // dgvDetay
            // 
            this.dgvDetay.AllowUserToAddRows = false;
            this.dgvDetay.AllowUserToDeleteRows = false;
            this.dgvDetay.AllowUserToResizeRows = false;
            this.dgvDetay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDetay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetay.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvDetay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetay.Location = new System.Drawing.Point(12, 376);
            this.dgvDetay.MultiSelect = false;
            this.dgvDetay.ReadOnly = true;
            this.dgvDetay.RowHeadersVisible = false;
            this.dgvDetay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetay.Size = new System.Drawing.Size(766, 236);
            this.dgvDetay.Name = "dgvDetay";
            this.dgvDetay.TabIndex = 4;
            this.dgvDetay.SelectionChanged += new System.EventHandler(this.dgvDetay_SelectionChanged);
            // 
            // btnEksikEkle
            // 
            this.btnEksikEkle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEksikEkle.Location = new System.Drawing.Point(568, 342);
            this.btnEksikEkle.Size = new System.Drawing.Size(210, 30);
            this.btnEksikEkle.Text = "Eksik çalışanları ekle";
            this.btnEksikEkle.UseVisualStyleBackColor = false;
            this.btnEksikEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnEksikEkle.ForeColor = System.Drawing.Color.White;
            this.btnEksikEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEksikEkle.FlatAppearance.BorderSize = 0;
            this.btnEksikEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEksikEkle.Name = "btnEksikEkle";
            this.btnEksikEkle.TabIndex = 5;
            this.btnEksikEkle.Click += new System.EventHandler(this.btnEksikEkle_Click);
            // 
            // grpBorc
            // 
            this.grpBorc.Controls.Add(this.lblBaslikToplamBorc);
            this.grpBorc.Controls.Add(this.lblToplamBorc);
            this.grpBorc.Controls.Add(this.lblBaslikOdenen);
            this.grpBorc.Controls.Add(this.lblOdenen);
            this.grpBorc.Controls.Add(this.lblBaslikKalan);
            this.grpBorc.Controls.Add(this.lblKalan);
            this.grpBorc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBorc.Location = new System.Drawing.Point(790, 84);
            this.grpBorc.Size = new System.Drawing.Size(386, 128);
            this.grpBorc.Text = "İşyeri borç durumu  —  fn_isyeri_borc_durumu";
            this.grpBorc.Name = "grpBorc";
            this.grpBorc.TabIndex = 6;
            // 
            // lblBaslikToplamBorc
            // 
            this.lblBaslikToplamBorc.AutoSize = true;
            this.lblBaslikToplamBorc.Location = new System.Drawing.Point(15, 30);
            this.lblBaslikToplamBorc.Text = "Toplam borç";
            this.lblBaslikToplamBorc.Name = "lblBaslikToplamBorc";
            this.lblBaslikToplamBorc.TabIndex = 0;
            // 
            // lblToplamBorc
            // 
            this.lblToplamBorc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblToplamBorc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.lblToplamBorc.Location = new System.Drawing.Point(150, 30);
            this.lblToplamBorc.Size = new System.Drawing.Size(220, 22);
            this.lblToplamBorc.Text = "-";
            this.lblToplamBorc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblToplamBorc.Name = "lblToplamBorc";
            this.lblToplamBorc.TabIndex = 1;
            // 
            // lblBaslikOdenen
            // 
            this.lblBaslikOdenen.AutoSize = true;
            this.lblBaslikOdenen.Location = new System.Drawing.Point(15, 60);
            this.lblBaslikOdenen.Text = "Ödenen";
            this.lblBaslikOdenen.Name = "lblBaslikOdenen";
            this.lblBaslikOdenen.TabIndex = 2;
            // 
            // lblOdenen
            // 
            this.lblOdenen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblOdenen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.lblOdenen.Location = new System.Drawing.Point(150, 60);
            this.lblOdenen.Size = new System.Drawing.Size(220, 22);
            this.lblOdenen.Text = "-";
            this.lblOdenen.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblOdenen.Name = "lblOdenen";
            this.lblOdenen.TabIndex = 3;
            // 
            // lblBaslikKalan
            // 
            this.lblBaslikKalan.AutoSize = true;
            this.lblBaslikKalan.Location = new System.Drawing.Point(15, 90);
            this.lblBaslikKalan.Text = "Kalan";
            this.lblBaslikKalan.Name = "lblBaslikKalan";
            this.lblBaslikKalan.TabIndex = 4;
            // 
            // lblKalan
            // 
            this.lblKalan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblKalan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblKalan.Location = new System.Drawing.Point(150, 90);
            this.lblKalan.Size = new System.Drawing.Size(220, 22);
            this.lblKalan.Text = "-";
            this.lblKalan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblKalan.Name = "lblKalan";
            this.lblKalan.TabIndex = 5;
            // 
            // grpPrim
            // 
            this.grpPrim.Controls.Add(this.lblSeciliPrim);
            this.grpPrim.Controls.Add(this.lblKazanc);
            this.grpPrim.Controls.Add(this.nudKazanc);
            this.grpPrim.Controls.Add(this.btnPrimHesapla);
            this.grpPrim.Controls.Add(this.lblPrimSonuc);
            this.grpPrim.Controls.Add(this.lblPrimKayitli);
            this.grpPrim.Controls.Add(this.lblPrimKarsilastir);
            this.grpPrim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPrim.Location = new System.Drawing.Point(790, 220);
            this.grpPrim.Size = new System.Drawing.Size(386, 212);
            this.grpPrim.Text = "Prim kontrolü  —  fn_prim_hesapla";
            this.grpPrim.Name = "grpPrim";
            this.grpPrim.TabIndex = 7;
            // 
            // lblSeciliPrim
            // 
            this.lblSeciliPrim.ForeColor = System.Drawing.Color.DimGray;
            this.lblSeciliPrim.Location = new System.Drawing.Point(15, 26);
            this.lblSeciliPrim.Size = new System.Drawing.Size(360, 22);
            this.lblSeciliPrim.Text = "Alttaki detaydan bir sigortalı seçin";
            this.lblSeciliPrim.Name = "lblSeciliPrim";
            this.lblSeciliPrim.TabIndex = 0;
            // 
            // lblKazanc
            // 
            this.lblKazanc.AutoSize = true;
            this.lblKazanc.Location = new System.Drawing.Point(15, 61);
            this.lblKazanc.Text = "Prime esas kazanç";
            this.lblKazanc.Name = "lblKazanc";
            this.lblKazanc.TabIndex = 1;
            // 
            // nudKazanc
            // 
            this.nudKazanc.DecimalPlaces = 2;
            this.nudKazanc.Location = new System.Drawing.Point(150, 58);
            this.nudKazanc.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.nudKazanc.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudKazanc.Size = new System.Drawing.Size(170, 25);
            this.nudKazanc.ThousandsSeparator = true;
            this.nudKazanc.Value = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudKazanc.Name = "nudKazanc";
            this.nudKazanc.TabIndex = 2;
            // 
            // btnPrimHesapla
            // 
            this.btnPrimHesapla.Location = new System.Drawing.Point(150, 94);
            this.btnPrimHesapla.Size = new System.Drawing.Size(200, 32);
            this.btnPrimHesapla.Text = "Hesapla ve karşılaştır";
            this.btnPrimHesapla.UseVisualStyleBackColor = false;
            this.btnPrimHesapla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnPrimHesapla.ForeColor = System.Drawing.Color.White;
            this.btnPrimHesapla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrimHesapla.FlatAppearance.BorderSize = 0;
            this.btnPrimHesapla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrimHesapla.Name = "btnPrimHesapla";
            this.btnPrimHesapla.TabIndex = 3;
            this.btnPrimHesapla.Click += new System.EventHandler(this.btnPrimHesapla_Click);
            // 
            // lblPrimSonuc
            // 
            this.lblPrimSonuc.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblPrimSonuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.lblPrimSonuc.Location = new System.Drawing.Point(15, 136);
            this.lblPrimSonuc.Size = new System.Drawing.Size(360, 22);
            this.lblPrimSonuc.Text = "Fonksiyon sonucu: -";
            this.lblPrimSonuc.Name = "lblPrimSonuc";
            this.lblPrimSonuc.TabIndex = 4;
            // 
            // lblPrimKayitli
            // 
            this.lblPrimKayitli.Location = new System.Drawing.Point(15, 160);
            this.lblPrimKayitli.Size = new System.Drawing.Size(360, 22);
            this.lblPrimKayitli.Text = "Kayıtlı prim (tetikleyici): -";
            this.lblPrimKayitli.Name = "lblPrimKayitli";
            this.lblPrimKayitli.TabIndex = 5;
            // 
            // lblPrimKarsilastir
            // 
            this.lblPrimKarsilastir.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblPrimKarsilastir.Location = new System.Drawing.Point(15, 184);
            this.lblPrimKarsilastir.Size = new System.Drawing.Size(360, 22);
            this.lblPrimKarsilastir.Text = "";
            this.lblPrimKarsilastir.Name = "lblPrimKarsilastir";
            this.lblPrimKarsilastir.TabIndex = 6;
            // 
            // grpZam
            // 
            this.grpZam.Controls.Add(this.lblSeciliZam);
            this.grpZam.Controls.Add(this.lblZamHesapTarih);
            this.grpZam.Controls.Add(this.dtpZamHesap);
            this.grpZam.Controls.Add(this.btnZamHesapla);
            this.grpZam.Controls.Add(this.lblZamSonuc);
            this.grpZam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpZam.Location = new System.Drawing.Point(790, 440);
            this.grpZam.Size = new System.Drawing.Size(386, 172);
            this.grpZam.Text = "Gecikme zammı  —  fn_gecikme_zammi_hesapla";
            this.grpZam.Name = "grpZam";
            this.grpZam.TabIndex = 8;
            // 
            // lblSeciliZam
            // 
            this.lblSeciliZam.AutoSize = true;
            this.lblSeciliZam.Location = new System.Drawing.Point(15, 26);
            this.lblSeciliZam.Text = "Seçili bildirge: -";
            this.lblSeciliZam.ForeColor = System.Drawing.Color.DimGray;
            this.lblSeciliZam.Name = "lblSeciliZam";
            this.lblSeciliZam.TabIndex = 0;
            // 
            // lblZamHesapTarih
            // 
            this.lblZamHesapTarih.AutoSize = true;
            this.lblZamHesapTarih.Location = new System.Drawing.Point(15, 61);
            this.lblZamHesapTarih.Text = "Hesap tarihi";
            this.lblZamHesapTarih.Name = "lblZamHesapTarih";
            this.lblZamHesapTarih.TabIndex = 1;
            // 
            // dtpZamHesap
            // 
            this.dtpZamHesap.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpZamHesap.Location = new System.Drawing.Point(150, 58);
            this.dtpZamHesap.Size = new System.Drawing.Size(170, 25);
            this.dtpZamHesap.Name = "dtpZamHesap";
            this.dtpZamHesap.TabIndex = 2;
            // 
            // btnZamHesapla
            // 
            this.btnZamHesapla.Location = new System.Drawing.Point(150, 94);
            this.btnZamHesapla.Size = new System.Drawing.Size(170, 32);
            this.btnZamHesapla.Text = "Hesapla";
            this.btnZamHesapla.UseVisualStyleBackColor = false;
            this.btnZamHesapla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnZamHesapla.ForeColor = System.Drawing.Color.White;
            this.btnZamHesapla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZamHesapla.FlatAppearance.BorderSize = 0;
            this.btnZamHesapla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZamHesapla.Name = "btnZamHesapla";
            this.btnZamHesapla.TabIndex = 3;
            this.btnZamHesapla.Click += new System.EventHandler(this.btnZamHesapla_Click);
            // 
            // lblZamSonuc
            // 
            this.lblZamSonuc.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblZamSonuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.lblZamSonuc.Location = new System.Drawing.Point(15, 134);
            this.lblZamSonuc.Size = new System.Drawing.Size(360, 28);
            this.lblZamSonuc.Text = "Gecikme zammı: -";
            this.lblZamSonuc.Name = "lblZamSonuc";
            this.lblZamSonuc.TabIndex = 4;
            // 
            // BildirgePanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grpBildirgeIslem);
            this.Controls.Add(this.lblBildirgeler);
            this.Controls.Add(this.dgvBildirge);
            this.Controls.Add(this.lblDetay);
            this.Controls.Add(this.dgvDetay);
            this.Controls.Add(this.btnEksikEkle);
            this.Controls.Add(this.grpBorc);
            this.Controls.Add(this.grpPrim);
            this.Controls.Add(this.grpZam);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "BildirgePanel";
            this.Size = new System.Drawing.Size(1188, 626);
            this.Load += new System.EventHandler(this.BildirgePanel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBildirge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKazanc)).EndInit();
            this.grpBildirgeIslem.ResumeLayout(false);
            this.grpBildirgeIslem.PerformLayout();
            this.grpBorc.ResumeLayout(false);
            this.grpBorc.PerformLayout();
            this.grpPrim.ResumeLayout(false);
            this.grpPrim.PerformLayout();
            this.grpZam.ResumeLayout(false);
            this.grpZam.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpBildirgeIslem;
        private System.Windows.Forms.Label lblIsBil;
        private System.Windows.Forms.ComboBox cmbIsBil;
        private System.Windows.Forms.Label lblDonem;
        private System.Windows.Forms.ComboBox cmbDonem;
        private System.Windows.Forms.Button btnBildirgeOlustur;
        private System.Windows.Forms.Label lblZamTarihi;
        private System.Windows.Forms.DateTimePicker dtpZam;
        private System.Windows.Forms.Button btnZamIsle;
        private System.Windows.Forms.Label lblBildirgeler;
        private System.Windows.Forms.DataGridView dgvBildirge;
        private System.Windows.Forms.Label lblDetay;
        private System.Windows.Forms.DataGridView dgvDetay;
        private System.Windows.Forms.Button btnEksikEkle;
        private System.Windows.Forms.GroupBox grpBorc;
        private System.Windows.Forms.Label lblBaslikToplamBorc;
        private System.Windows.Forms.Label lblToplamBorc;
        private System.Windows.Forms.Label lblBaslikOdenen;
        private System.Windows.Forms.Label lblOdenen;
        private System.Windows.Forms.Label lblBaslikKalan;
        private System.Windows.Forms.Label lblKalan;
        private System.Windows.Forms.GroupBox grpPrim;
        private System.Windows.Forms.Label lblSeciliPrim;
        private System.Windows.Forms.Label lblKazanc;
        private System.Windows.Forms.NumericUpDown nudKazanc;
        private System.Windows.Forms.Button btnPrimHesapla;
        private System.Windows.Forms.Label lblPrimSonuc;
        private System.Windows.Forms.Label lblPrimKayitli;
        private System.Windows.Forms.Label lblPrimKarsilastir;
        private System.Windows.Forms.GroupBox grpZam;
        private System.Windows.Forms.Label lblSeciliZam;
        private System.Windows.Forms.Label lblZamHesapTarih;
        private System.Windows.Forms.DateTimePicker dtpZamHesap;
        private System.Windows.Forms.Button btnZamHesapla;
        private System.Windows.Forms.Label lblZamSonuc;
    }
}
