namespace SgkPrimTakip
{
    partial class IsyeriPanel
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
            this.grpAra = new System.Windows.Forms.GroupBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.btnTumu = new System.Windows.Forms.Button();
            this.dgvIsyeri = new System.Windows.Forms.DataGridView();
            this.grpIsyeri = new System.Windows.Forms.GroupBox();
            this.lblSicil = new System.Windows.Forms.Label();
            this.txtSicil = new System.Windows.Forms.TextBox();
            this.lblUnvan = new System.Windows.Forms.Label();
            this.txtUnvan = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.lblIl = new System.Windows.Forms.Label();
            this.txtIl = new System.Windows.Forms.TextBox();
            this.lblIlce = new System.Windows.Forms.Label();
            this.txtIlce = new System.Windows.Forms.TextBox();
            this.lblTehlike = new System.Windows.Forms.Label();
            this.cmbTehlike = new System.Windows.Forms.ComboBox();
            this.lblIsveren = new System.Windows.Forms.Label();
            this.txtIsveren = new System.Windows.Forms.TextBox();
            this.lblAcilis = new System.Windows.Forms.Label();
            this.dtpAcilis = new System.Windows.Forms.DateTimePicker();
            this.chkKapanis = new System.Windows.Forms.CheckBox();
            this.dtpKapanis = new System.Windows.Forms.DateTimePicker();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnIsyeriLog = new System.Windows.Forms.Button();
            this.grpAra.SuspendLayout();
            this.grpIsyeri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIsyeri)).BeginInit();
            this.SuspendLayout();
            // 
            // grpAra
            // 
            this.grpAra.Controls.Add(this.lblAra);
            this.grpAra.Controls.Add(this.txtAra);
            this.grpAra.Controls.Add(this.btnAra);
            this.grpAra.Controls.Add(this.btnTumu);
            this.grpAra.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAra.Location = new System.Drawing.Point(12, 10);
            this.grpAra.Size = new System.Drawing.Size(1164, 64);
            this.grpAra.Text = "Arama";
            this.grpAra.Name = "grpAra";
            this.grpAra.TabIndex = 0;
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(15, 29);
            this.lblAra.Text = "Aranacak metin:";
            this.lblAra.Name = "lblAra";
            this.lblAra.TabIndex = 0;
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(135, 26);
            this.txtAra.Size = new System.Drawing.Size(320, 25);
            this.txtAra.Name = "txtAra";
            this.txtAra.TabIndex = 1;
            this.txtAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAra_KeyDown);
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(470, 22);
            this.btnAra.Size = new System.Drawing.Size(100, 32);
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAra.FlatAppearance.BorderSize = 0;
            this.btnAra.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAra.Name = "btnAra";
            this.btnAra.TabIndex = 2;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnTumu
            // 
            this.btnTumu.Location = new System.Drawing.Point(580, 22);
            this.btnTumu.Size = new System.Drawing.Size(130, 32);
            this.btnTumu.Text = "Tümünü göster";
            this.btnTumu.UseVisualStyleBackColor = true;
            this.btnTumu.Name = "btnTumu";
            this.btnTumu.TabIndex = 3;
            this.btnTumu.Click += new System.EventHandler(this.btnTumu_Click);
            // 
            // dgvIsyeri
            // 
            this.dgvIsyeri.AllowUserToAddRows = false;
            this.dgvIsyeri.AllowUserToDeleteRows = false;
            this.dgvIsyeri.AllowUserToResizeRows = false;
            this.dgvIsyeri.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvIsyeri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIsyeri.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvIsyeri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIsyeri.Location = new System.Drawing.Point(12, 84);
            this.dgvIsyeri.MultiSelect = false;
            this.dgvIsyeri.ReadOnly = true;
            this.dgvIsyeri.RowHeadersVisible = false;
            this.dgvIsyeri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIsyeri.Size = new System.Drawing.Size(1164, 240);
            this.dgvIsyeri.Name = "dgvIsyeri";
            this.dgvIsyeri.TabIndex = 1;
            this.dgvIsyeri.SelectionChanged += new System.EventHandler(this.dgvIsyeri_SelectionChanged);
            // 
            // grpIsyeri
            // 
            this.grpIsyeri.Controls.Add(this.lblSicil);
            this.grpIsyeri.Controls.Add(this.txtSicil);
            this.grpIsyeri.Controls.Add(this.lblUnvan);
            this.grpIsyeri.Controls.Add(this.txtUnvan);
            this.grpIsyeri.Controls.Add(this.lblAdres);
            this.grpIsyeri.Controls.Add(this.txtAdres);
            this.grpIsyeri.Controls.Add(this.lblIl);
            this.grpIsyeri.Controls.Add(this.txtIl);
            this.grpIsyeri.Controls.Add(this.lblIlce);
            this.grpIsyeri.Controls.Add(this.txtIlce);
            this.grpIsyeri.Controls.Add(this.lblTehlike);
            this.grpIsyeri.Controls.Add(this.cmbTehlike);
            this.grpIsyeri.Controls.Add(this.lblIsveren);
            this.grpIsyeri.Controls.Add(this.txtIsveren);
            this.grpIsyeri.Controls.Add(this.lblAcilis);
            this.grpIsyeri.Controls.Add(this.dtpAcilis);
            this.grpIsyeri.Controls.Add(this.chkKapanis);
            this.grpIsyeri.Controls.Add(this.dtpKapanis);
            this.grpIsyeri.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpIsyeri.Location = new System.Drawing.Point(12, 334);
            this.grpIsyeri.Size = new System.Drawing.Size(1164, 160);
            this.grpIsyeri.Text = "İşyeri bilgileri";
            this.grpIsyeri.Name = "grpIsyeri";
            this.grpIsyeri.TabIndex = 2;
            // 
            // lblSicil
            // 
            this.lblSicil.AutoSize = true;
            this.lblSicil.Location = new System.Drawing.Point(15, 33);
            this.lblSicil.Text = "Sicil no";
            this.lblSicil.Name = "lblSicil";
            this.lblSicil.TabIndex = 0;
            // 
            // txtSicil
            // 
            this.txtSicil.Location = new System.Drawing.Point(115, 30);
            this.txtSicil.Size = new System.Drawing.Size(160, 25);
            this.txtSicil.MaxLength = 20;
            this.txtSicil.Name = "txtSicil";
            this.txtSicil.TabIndex = 1;
            // 
            // lblUnvan
            // 
            this.lblUnvan.AutoSize = true;
            this.lblUnvan.Location = new System.Drawing.Point(295, 33);
            this.lblUnvan.Text = "Unvan";
            this.lblUnvan.Name = "lblUnvan";
            this.lblUnvan.TabIndex = 2;
            // 
            // txtUnvan
            // 
            this.txtUnvan.Location = new System.Drawing.Point(355, 30);
            this.txtUnvan.Size = new System.Drawing.Size(330, 25);
            this.txtUnvan.MaxLength = 120;
            this.txtUnvan.Name = "txtUnvan";
            this.txtUnvan.TabIndex = 3;
            // 
            // lblAdres
            // 
            this.lblAdres.AutoSize = true;
            this.lblAdres.Location = new System.Drawing.Point(705, 33);
            this.lblAdres.Text = "Adres";
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.TabIndex = 4;
            // 
            // txtAdres
            // 
            this.txtAdres.Location = new System.Drawing.Point(760, 30);
            this.txtAdres.Size = new System.Drawing.Size(385, 25);
            this.txtAdres.MaxLength = 200;
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.TabIndex = 5;
            // 
            // lblIl
            // 
            this.lblIl.AutoSize = true;
            this.lblIl.Location = new System.Drawing.Point(15, 73);
            this.lblIl.Text = "İl";
            this.lblIl.Name = "lblIl";
            this.lblIl.TabIndex = 6;
            // 
            // txtIl
            // 
            this.txtIl.Location = new System.Drawing.Point(115, 70);
            this.txtIl.Size = new System.Drawing.Size(160, 25);
            this.txtIl.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtIl.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtIl.Name = "txtIl";
            this.txtIl.TabIndex = 7;
            this.txtIl.TextChanged += new System.EventHandler(this.txtIl_TextChanged);
            // 
            // lblIlce
            // 
            this.lblIlce.AutoSize = true;
            this.lblIlce.Location = new System.Drawing.Point(295, 73);
            this.lblIlce.Text = "İlçe";
            this.lblIlce.Name = "lblIlce";
            this.lblIlce.TabIndex = 8;
            // 
            // txtIlce
            // 
            this.txtIlce.Location = new System.Drawing.Point(355, 70);
            this.txtIlce.Size = new System.Drawing.Size(200, 25);
            this.txtIlce.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtIlce.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtIlce.Name = "txtIlce";
            this.txtIlce.TabIndex = 9;
            // 
            // lblTehlike
            // 
            this.lblTehlike.AutoSize = true;
            this.lblTehlike.Location = new System.Drawing.Point(575, 73);
            this.lblTehlike.Text = "Tehlike sınıfı";
            this.lblTehlike.Name = "lblTehlike";
            this.lblTehlike.TabIndex = 10;
            // 
            // cmbTehlike
            // 
            this.cmbTehlike.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTehlike.FormattingEnabled = true;
            this.cmbTehlike.Location = new System.Drawing.Point(675, 70);
            this.cmbTehlike.Size = new System.Drawing.Size(150, 25);
            this.cmbTehlike.Name = "cmbTehlike";
            this.cmbTehlike.TabIndex = 11;
            // 
            // lblIsveren
            // 
            this.lblIsveren.AutoSize = true;
            this.lblIsveren.Location = new System.Drawing.Point(845, 73);
            this.lblIsveren.Text = "İşveren";
            this.lblIsveren.Name = "lblIsveren";
            this.lblIsveren.TabIndex = 12;
            // 
            // txtIsveren
            // 
            this.txtIsveren.Location = new System.Drawing.Point(910, 70);
            this.txtIsveren.Size = new System.Drawing.Size(235, 25);
            this.txtIsveren.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtIsveren.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtIsveren.Name = "txtIsveren";
            this.txtIsveren.TabIndex = 13;
            // 
            // lblAcilis
            // 
            this.lblAcilis.AutoSize = true;
            this.lblAcilis.Location = new System.Drawing.Point(15, 113);
            this.lblAcilis.Text = "Açılış tarihi";
            this.lblAcilis.Name = "lblAcilis";
            this.lblAcilis.TabIndex = 14;
            // 
            // dtpAcilis
            // 
            this.dtpAcilis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAcilis.Location = new System.Drawing.Point(115, 110);
            this.dtpAcilis.Size = new System.Drawing.Size(160, 25);
            this.dtpAcilis.Name = "dtpAcilis";
            this.dtpAcilis.TabIndex = 15;
            // 
            // chkKapanis
            // 
            this.chkKapanis.AutoSize = true;
            this.chkKapanis.Location = new System.Drawing.Point(295, 112);
            this.chkKapanis.Text = "Kapanış tarihi";
            this.chkKapanis.UseVisualStyleBackColor = true;
            this.chkKapanis.Name = "chkKapanis";
            this.chkKapanis.TabIndex = 16;
            this.chkKapanis.CheckedChanged += new System.EventHandler(this.chkKapanis_CheckedChanged);
            // 
            // dtpKapanis
            // 
            this.dtpKapanis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpKapanis.Location = new System.Drawing.Point(420, 110);
            this.dtpKapanis.Size = new System.Drawing.Size(160, 25);
            this.dtpKapanis.Enabled = false;
            this.dtpKapanis.Name = "dtpKapanis";
            this.dtpKapanis.TabIndex = 17;
            // 
            // btnEkle
            // 
            this.btnEkle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEkle.Location = new System.Drawing.Point(12, 504);
            this.btnEkle.Size = new System.Drawing.Size(130, 38);
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.TabIndex = 3;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGuncelle.Location = new System.Drawing.Point(152, 504);
            this.btnGuncelle.Size = new System.Drawing.Size(130, 38);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(137)))), ((int)(((byte)(16)))));
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.TabIndex = 4;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSil.Location = new System.Drawing.Point(292, 504);
            this.btnSil.Size = new System.Drawing.Size(130, 38);
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.Name = "btnSil";
            this.btnSil.TabIndex = 5;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTemizle.Location = new System.Drawing.Point(432, 504);
            this.btnTemizle.Size = new System.Drawing.Size(140, 38);
            this.btnTemizle.Text = "Formu temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.TabIndex = 6;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // btnIsyeriLog
            // 
            this.btnIsyeriLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIsyeriLog.Location = new System.Drawing.Point(1026, 504);
            this.btnIsyeriLog.Size = new System.Drawing.Size(150, 38);
            this.btnIsyeriLog.Text = "İşlem günlüğü";
            this.btnIsyeriLog.UseVisualStyleBackColor = true;
            this.btnIsyeriLog.Name = "btnIsyeriLog";
            this.btnIsyeriLog.TabIndex = 7;
            this.btnIsyeriLog.Click += new System.EventHandler(this.btnIsyeriLog_Click);
            // 
            // IsyeriPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grpAra);
            this.Controls.Add(this.dgvIsyeri);
            this.Controls.Add(this.grpIsyeri);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnIsyeriLog);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "IsyeriPanel";
            this.Size = new System.Drawing.Size(1188, 626);
            this.Load += new System.EventHandler(this.IsyeriPanel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIsyeri)).EndInit();
            this.grpAra.ResumeLayout(false);
            this.grpAra.PerformLayout();
            this.grpIsyeri.ResumeLayout(false);
            this.grpIsyeri.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpAra;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnTumu;
        private System.Windows.Forms.DataGridView dgvIsyeri;
        private System.Windows.Forms.GroupBox grpIsyeri;
        private System.Windows.Forms.Label lblSicil;
        private System.Windows.Forms.TextBox txtSicil;
        private System.Windows.Forms.Label lblUnvan;
        private System.Windows.Forms.TextBox txtUnvan;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Label lblIl;
        private System.Windows.Forms.TextBox txtIl;
        private System.Windows.Forms.Label lblIlce;
        private System.Windows.Forms.TextBox txtIlce;
        private System.Windows.Forms.Label lblTehlike;
        private System.Windows.Forms.ComboBox cmbTehlike;
        private System.Windows.Forms.Label lblIsveren;
        private System.Windows.Forms.TextBox txtIsveren;
        private System.Windows.Forms.Label lblAcilis;
        private System.Windows.Forms.DateTimePicker dtpAcilis;
        private System.Windows.Forms.CheckBox chkKapanis;
        private System.Windows.Forms.DateTimePicker dtpKapanis;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnIsyeriLog;
    }
}
