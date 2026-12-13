namespace SgkPrimTakip
{
    partial class CalismaPanel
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
            this.grpIsCal = new System.Windows.Forms.GroupBox();
            this.lblIsCal = new System.Windows.Forms.Label();
            this.cmbIsCal = new System.Windows.Forms.ComboBox();
            this.lblAraCal = new System.Windows.Forms.Label();
            this.txtAraCal = new System.Windows.Forms.TextBox();
            this.btnAraCal = new System.Windows.Forms.Button();
            this.btnTumuCal = new System.Windows.Forms.Button();
            this.dgvCalisma = new System.Windows.Forms.DataGridView();
            this.grpKayit = new System.Windows.Forms.GroupBox();
            this.lblSigortali = new System.Windows.Forms.Label();
            this.txtSigortali = new System.Windows.Forms.TextBox();
            this.lblMeslek = new System.Windows.Forms.Label();
            this.txtMeslek = new System.Windows.Forms.TextBox();
            this.lblGiris = new System.Windows.Forms.Label();
            this.dtpGiris = new System.Windows.Forms.DateTimePicker();
            this.chkCikis = new System.Windows.Forms.CheckBox();
            this.dtpCikis = new System.Windows.Forms.DateTimePicker();
            this.lblIsyeriCal = new System.Windows.Forms.Label();
            this.txtIsyeriCal = new System.Windows.Forms.TextBox();
            this.lblKazancCal = new System.Windows.Forms.Label();
            this.nudKazancCal = new System.Windows.Forms.NumericUpDown();
            this.btnCalEkle = new System.Windows.Forms.Button();
            this.btnCalGuncelle = new System.Windows.Forms.Button();
            this.btnCalSil = new System.Windows.Forms.Button();
            this.btnCalTemizle = new System.Windows.Forms.Button();
            this.grpIsCal.SuspendLayout();
            this.grpKayit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalisma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKazancCal)).BeginInit();
            this.SuspendLayout();
            // 
            // grpIsCal
            // 
            this.grpIsCal.Controls.Add(this.lblIsCal);
            this.grpIsCal.Controls.Add(this.cmbIsCal);
            this.grpIsCal.Controls.Add(this.lblAraCal);
            this.grpIsCal.Controls.Add(this.txtAraCal);
            this.grpIsCal.Controls.Add(this.btnAraCal);
            this.grpIsCal.Controls.Add(this.btnTumuCal);
            this.grpIsCal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpIsCal.Location = new System.Drawing.Point(12, 10);
            this.grpIsCal.Size = new System.Drawing.Size(1164, 64);
            this.grpIsCal.Text = "İşyeri seçimi ve arama";
            this.grpIsCal.Name = "grpIsCal";
            this.grpIsCal.TabIndex = 0;
            // 
            // lblIsCal
            // 
            this.lblIsCal.AutoSize = true;
            this.lblIsCal.Location = new System.Drawing.Point(15, 29);
            this.lblIsCal.Text = "İşyeri";
            this.lblIsCal.Name = "lblIsCal";
            this.lblIsCal.TabIndex = 0;
            // 
            // cmbIsCal
            // 
            this.cmbIsCal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIsCal.FormattingEnabled = true;
            this.cmbIsCal.Location = new System.Drawing.Point(70, 26);
            this.cmbIsCal.Size = new System.Drawing.Size(360, 25);
            this.cmbIsCal.Name = "cmbIsCal";
            this.cmbIsCal.TabIndex = 1;
            this.cmbIsCal.SelectedIndexChanged += new System.EventHandler(this.cmbIsCal_SelectedIndexChanged);
            // 
            // lblAraCal
            // 
            this.lblAraCal.AutoSize = true;
            this.lblAraCal.Location = new System.Drawing.Point(450, 29);
            this.lblAraCal.Text = "Ara";
            this.lblAraCal.Name = "lblAraCal";
            this.lblAraCal.TabIndex = 2;
            // 
            // txtAraCal
            // 
            this.txtAraCal.Location = new System.Drawing.Point(485, 26);
            this.txtAraCal.Size = new System.Drawing.Size(250, 25);
            this.txtAraCal.Name = "txtAraCal";
            this.txtAraCal.TabIndex = 3;
            this.txtAraCal.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAraCal_KeyDown);
            // 
            // btnAraCal
            // 
            this.btnAraCal.Location = new System.Drawing.Point(745, 22);
            this.btnAraCal.Size = new System.Drawing.Size(90, 32);
            this.btnAraCal.Text = "Ara";
            this.btnAraCal.UseVisualStyleBackColor = false;
            this.btnAraCal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnAraCal.ForeColor = System.Drawing.Color.White;
            this.btnAraCal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAraCal.FlatAppearance.BorderSize = 0;
            this.btnAraCal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAraCal.Name = "btnAraCal";
            this.btnAraCal.TabIndex = 4;
            this.btnAraCal.Click += new System.EventHandler(this.btnAraCal_Click);
            // 
            // btnTumuCal
            // 
            this.btnTumuCal.Location = new System.Drawing.Point(845, 22);
            this.btnTumuCal.Size = new System.Drawing.Size(90, 32);
            this.btnTumuCal.Text = "Temizle";
            this.btnTumuCal.UseVisualStyleBackColor = true;
            this.btnTumuCal.Name = "btnTumuCal";
            this.btnTumuCal.TabIndex = 5;
            this.btnTumuCal.Click += new System.EventHandler(this.btnTumuCal_Click);
            // 
            // dgvCalisma
            // 
            this.dgvCalisma.AllowUserToAddRows = false;
            this.dgvCalisma.AllowUserToDeleteRows = false;
            this.dgvCalisma.AllowUserToResizeRows = false;
            this.dgvCalisma.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCalisma.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCalisma.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvCalisma.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCalisma.Location = new System.Drawing.Point(12, 84);
            this.dgvCalisma.MultiSelect = false;
            this.dgvCalisma.ReadOnly = true;
            this.dgvCalisma.RowHeadersVisible = false;
            this.dgvCalisma.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCalisma.Size = new System.Drawing.Size(1164, 240);
            this.dgvCalisma.Name = "dgvCalisma";
            this.dgvCalisma.TabIndex = 1;
            this.dgvCalisma.SelectionChanged += new System.EventHandler(this.dgvCalisma_SelectionChanged);
            // 
            // grpKayit
            // 
            this.grpKayit.Controls.Add(this.lblSigortali);
            this.grpKayit.Controls.Add(this.txtSigortali);
            this.grpKayit.Controls.Add(this.lblMeslek);
            this.grpKayit.Controls.Add(this.txtMeslek);
            this.grpKayit.Controls.Add(this.lblGiris);
            this.grpKayit.Controls.Add(this.dtpGiris);
            this.grpKayit.Controls.Add(this.chkCikis);
            this.grpKayit.Controls.Add(this.dtpCikis);
            this.grpKayit.Controls.Add(this.lblIsyeriCal);
            this.grpKayit.Controls.Add(this.txtIsyeriCal);
            this.grpKayit.Controls.Add(this.lblKazancCal);
            this.grpKayit.Controls.Add(this.nudKazancCal);
            this.grpKayit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpKayit.Location = new System.Drawing.Point(12, 334);
            this.grpKayit.Size = new System.Drawing.Size(1164, 160);
            this.grpKayit.Text = "Çalışma kaydı bilgileri";
            this.grpKayit.Name = "grpKayit";
            this.grpKayit.TabIndex = 2;
            // 
            // lblSigortali
            // 
            this.lblSigortali.AutoSize = true;
            this.lblSigortali.Location = new System.Drawing.Point(15, 33);
            this.lblSigortali.Text = "Sigortalı";
            this.lblSigortali.Name = "lblSigortali";
            this.lblSigortali.TabIndex = 0;
            // 
            // txtSigortali
            // 
            this.txtSigortali.Location = new System.Drawing.Point(135, 30);
            this.txtSigortali.Size = new System.Drawing.Size(320, 25);
            this.txtSigortali.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtSigortali.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtSigortali.Name = "txtSigortali";
            this.txtSigortali.TabIndex = 1;
            // 
            // lblMeslek
            // 
            this.lblMeslek.AutoSize = true;
            this.lblMeslek.Location = new System.Drawing.Point(480, 33);
            this.lblMeslek.Text = "Meslek";
            this.lblMeslek.Name = "lblMeslek";
            this.lblMeslek.TabIndex = 2;
            // 
            // txtMeslek
            // 
            this.txtMeslek.Location = new System.Drawing.Point(545, 30);
            this.txtMeslek.Size = new System.Drawing.Size(320, 25);
            this.txtMeslek.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtMeslek.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtMeslek.Name = "txtMeslek";
            this.txtMeslek.TabIndex = 3;
            // 
            // lblGiris
            // 
            this.lblGiris.AutoSize = true;
            this.lblGiris.Location = new System.Drawing.Point(15, 73);
            this.lblGiris.Text = "Giriş tarihi";
            this.lblGiris.Name = "lblGiris";
            this.lblGiris.TabIndex = 4;
            // 
            // dtpGiris
            // 
            this.dtpGiris.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpGiris.Location = new System.Drawing.Point(135, 70);
            this.dtpGiris.Size = new System.Drawing.Size(160, 25);
            this.dtpGiris.Name = "dtpGiris";
            this.dtpGiris.TabIndex = 5;
            // 
            // chkCikis
            // 
            this.chkCikis.AutoSize = true;
            this.chkCikis.Location = new System.Drawing.Point(320, 72);
            this.chkCikis.Text = "Çıkış tarihi";
            this.chkCikis.UseVisualStyleBackColor = true;
            this.chkCikis.Name = "chkCikis";
            this.chkCikis.TabIndex = 6;
            this.chkCikis.CheckedChanged += new System.EventHandler(this.chkCikis_CheckedChanged);
            // 
            // dtpCikis
            // 
            this.dtpCikis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCikis.Location = new System.Drawing.Point(430, 70);
            this.dtpCikis.Size = new System.Drawing.Size(160, 25);
            this.dtpCikis.Enabled = false;
            this.dtpCikis.Name = "dtpCikis";
            this.dtpCikis.TabIndex = 7;
            // 
            // lblIsyeriCal
            // 
            this.lblIsyeriCal.AutoSize = true;
            this.lblIsyeriCal.Location = new System.Drawing.Point(620, 73);
            this.lblIsyeriCal.Text = "İşyeri";
            this.lblIsyeriCal.Name = "lblIsyeriCal";
            this.lblIsyeriCal.TabIndex = 8;
            // 
            // txtIsyeriCal
            // 
            this.txtIsyeriCal.Location = new System.Drawing.Point(680, 70);
            this.txtIsyeriCal.Size = new System.Drawing.Size(465, 25);
            this.txtIsyeriCal.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtIsyeriCal.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtIsyeriCal.Name = "txtIsyeriCal";
            this.txtIsyeriCal.TabIndex = 9;
            // 
            // lblKazancCal
            // 
            this.lblKazancCal.AutoSize = true;
            this.lblKazancCal.Location = new System.Drawing.Point(15, 113);
            this.lblKazancCal.Text = "Aylık brüt kazanç";
            this.lblKazancCal.Name = "lblKazancCal";
            this.lblKazancCal.TabIndex = 10;
            // 
            // nudKazancCal
            // 
            this.nudKazancCal.DecimalPlaces = 2;
            this.nudKazancCal.Location = new System.Drawing.Point(135, 110);
            this.nudKazancCal.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.nudKazancCal.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudKazancCal.Size = new System.Drawing.Size(180, 25);
            this.nudKazancCal.ThousandsSeparator = true;
            this.nudKazancCal.Value = new decimal(new int[] { 40000, 0, 0, 0 });
            this.nudKazancCal.Name = "nudKazancCal";
            this.nudKazancCal.TabIndex = 11;
            // 
            // btnCalEkle
            // 
            this.btnCalEkle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCalEkle.Location = new System.Drawing.Point(12, 504);
            this.btnCalEkle.Size = new System.Drawing.Size(130, 38);
            this.btnCalEkle.Text = "Ekle";
            this.btnCalEkle.UseVisualStyleBackColor = false;
            this.btnCalEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnCalEkle.ForeColor = System.Drawing.Color.White;
            this.btnCalEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalEkle.FlatAppearance.BorderSize = 0;
            this.btnCalEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalEkle.Name = "btnCalEkle";
            this.btnCalEkle.TabIndex = 3;
            this.btnCalEkle.Click += new System.EventHandler(this.btnCalEkle_Click);
            // 
            // btnCalGuncelle
            // 
            this.btnCalGuncelle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCalGuncelle.Location = new System.Drawing.Point(152, 504);
            this.btnCalGuncelle.Size = new System.Drawing.Size(130, 38);
            this.btnCalGuncelle.Text = "Güncelle";
            this.btnCalGuncelle.UseVisualStyleBackColor = false;
            this.btnCalGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(137)))), ((int)(((byte)(16)))));
            this.btnCalGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnCalGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalGuncelle.FlatAppearance.BorderSize = 0;
            this.btnCalGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalGuncelle.Name = "btnCalGuncelle";
            this.btnCalGuncelle.TabIndex = 4;
            this.btnCalGuncelle.Click += new System.EventHandler(this.btnCalGuncelle_Click);
            // 
            // btnCalSil
            // 
            this.btnCalSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCalSil.Location = new System.Drawing.Point(292, 504);
            this.btnCalSil.Size = new System.Drawing.Size(130, 38);
            this.btnCalSil.Text = "Sil";
            this.btnCalSil.UseVisualStyleBackColor = false;
            this.btnCalSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnCalSil.ForeColor = System.Drawing.Color.White;
            this.btnCalSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalSil.FlatAppearance.BorderSize = 0;
            this.btnCalSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalSil.Name = "btnCalSil";
            this.btnCalSil.TabIndex = 5;
            this.btnCalSil.Click += new System.EventHandler(this.btnCalSil_Click);
            // 
            // btnCalTemizle
            // 
            this.btnCalTemizle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCalTemizle.Location = new System.Drawing.Point(432, 504);
            this.btnCalTemizle.Size = new System.Drawing.Size(140, 38);
            this.btnCalTemizle.Text = "Formu temizle";
            this.btnCalTemizle.UseVisualStyleBackColor = true;
            this.btnCalTemizle.Name = "btnCalTemizle";
            this.btnCalTemizle.TabIndex = 6;
            this.btnCalTemizle.Click += new System.EventHandler(this.btnCalTemizle_Click);
            // 
            // CalismaPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grpIsCal);
            this.Controls.Add(this.dgvCalisma);
            this.Controls.Add(this.grpKayit);
            this.Controls.Add(this.btnCalEkle);
            this.Controls.Add(this.btnCalGuncelle);
            this.Controls.Add(this.btnCalSil);
            this.Controls.Add(this.btnCalTemizle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "CalismaPanel";
            this.Size = new System.Drawing.Size(1188, 626);
            this.Load += new System.EventHandler(this.CalismaPanel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCalisma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKazancCal)).EndInit();
            this.grpIsCal.ResumeLayout(false);
            this.grpIsCal.PerformLayout();
            this.grpKayit.ResumeLayout(false);
            this.grpKayit.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpIsCal;
        private System.Windows.Forms.Label lblIsCal;
        private System.Windows.Forms.ComboBox cmbIsCal;
        private System.Windows.Forms.Label lblAraCal;
        private System.Windows.Forms.TextBox txtAraCal;
        private System.Windows.Forms.Button btnAraCal;
        private System.Windows.Forms.Button btnTumuCal;
        private System.Windows.Forms.DataGridView dgvCalisma;
        private System.Windows.Forms.GroupBox grpKayit;
        private System.Windows.Forms.Label lblSigortali;
        private System.Windows.Forms.TextBox txtSigortali;
        private System.Windows.Forms.Label lblMeslek;
        private System.Windows.Forms.TextBox txtMeslek;
        private System.Windows.Forms.Label lblGiris;
        private System.Windows.Forms.DateTimePicker dtpGiris;
        private System.Windows.Forms.CheckBox chkCikis;
        private System.Windows.Forms.DateTimePicker dtpCikis;
        private System.Windows.Forms.Label lblIsyeriCal;
        private System.Windows.Forms.TextBox txtIsyeriCal;
        private System.Windows.Forms.Label lblKazancCal;
        private System.Windows.Forms.NumericUpDown nudKazancCal;
        private System.Windows.Forms.Button btnCalEkle;
        private System.Windows.Forms.Button btnCalGuncelle;
        private System.Windows.Forms.Button btnCalSil;
        private System.Windows.Forms.Button btnCalTemizle;
    }
}
