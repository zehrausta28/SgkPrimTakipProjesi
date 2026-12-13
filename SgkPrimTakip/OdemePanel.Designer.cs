namespace SgkPrimTakip
{
    partial class OdemePanel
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
            this.grpOdeme = new System.Windows.Forms.GroupBox();
            this.lblIsOde = new System.Windows.Forms.Label();
            this.cmbIsOde = new System.Windows.Forms.ComboBox();
            this.lblBildOde = new System.Windows.Forms.Label();
            this.cmbBildOde = new System.Windows.Forms.ComboBox();
            this.lblTutar = new System.Windows.Forms.Label();
            this.nudTutar = new System.Windows.Forms.NumericUpDown();
            this.lblTur = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.lblBelge = new System.Windows.Forms.Label();
            this.txtBelge = new System.Windows.Forms.TextBox();
            this.lblOdeTarih = new System.Windows.Forms.Label();
            this.dtpOde = new System.Windows.Forms.DateTimePicker();
            this.btnOdemeKaydet = new System.Windows.Forms.Button();
            this.btnOdemeLog = new System.Windows.Forms.Button();
            this.lblOdemeler = new System.Windows.Forms.Label();
            this.dgvOdeme = new System.Windows.Forms.DataGridView();
            this.grpOdeme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTutar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdeme)).BeginInit();
            this.SuspendLayout();
            // 
            // grpOdeme
            // 
            this.grpOdeme.Controls.Add(this.lblIsOde);
            this.grpOdeme.Controls.Add(this.cmbIsOde);
            this.grpOdeme.Controls.Add(this.lblBildOde);
            this.grpOdeme.Controls.Add(this.cmbBildOde);
            this.grpOdeme.Controls.Add(this.lblTutar);
            this.grpOdeme.Controls.Add(this.nudTutar);
            this.grpOdeme.Controls.Add(this.lblTur);
            this.grpOdeme.Controls.Add(this.cmbTur);
            this.grpOdeme.Controls.Add(this.lblBelge);
            this.grpOdeme.Controls.Add(this.txtBelge);
            this.grpOdeme.Controls.Add(this.lblOdeTarih);
            this.grpOdeme.Controls.Add(this.dtpOde);
            this.grpOdeme.Controls.Add(this.btnOdemeKaydet);
            this.grpOdeme.Location = new System.Drawing.Point(12, 10);
            this.grpOdeme.Size = new System.Drawing.Size(450, 335);
            this.grpOdeme.Text = "Yeni ödeme";
            this.grpOdeme.Name = "grpOdeme";
            this.grpOdeme.TabIndex = 0;
            // 
            // lblIsOde
            // 
            this.lblIsOde.AutoSize = true;
            this.lblIsOde.Location = new System.Drawing.Point(15, 38);
            this.lblIsOde.Text = "İşyeri";
            this.lblIsOde.Name = "lblIsOde";
            this.lblIsOde.TabIndex = 0;
            // 
            // cmbIsOde
            // 
            this.cmbIsOde.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIsOde.FormattingEnabled = true;
            this.cmbIsOde.Location = new System.Drawing.Point(115, 35);
            this.cmbIsOde.Size = new System.Drawing.Size(315, 25);
            this.cmbIsOde.Name = "cmbIsOde";
            this.cmbIsOde.TabIndex = 1;
            this.cmbIsOde.SelectedIndexChanged += new System.EventHandler(this.cmbIsOde_SelectedIndexChanged);
            // 
            // lblBildOde
            // 
            this.lblBildOde.AutoSize = true;
            this.lblBildOde.Location = new System.Drawing.Point(15, 78);
            this.lblBildOde.Text = "Bildirge";
            this.lblBildOde.Name = "lblBildOde";
            this.lblBildOde.TabIndex = 2;
            // 
            // cmbBildOde
            // 
            this.cmbBildOde.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBildOde.FormattingEnabled = true;
            this.cmbBildOde.Location = new System.Drawing.Point(115, 75);
            this.cmbBildOde.Size = new System.Drawing.Size(315, 25);
            this.cmbBildOde.Name = "cmbBildOde";
            this.cmbBildOde.TabIndex = 3;
            this.cmbBildOde.SelectedIndexChanged += new System.EventHandler(this.cmbBildOde_SelectedIndexChanged);
            // 
            // lblTutar
            // 
            this.lblTutar.AutoSize = true;
            this.lblTutar.Location = new System.Drawing.Point(15, 118);
            this.lblTutar.Text = "Tutar (TL)";
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.TabIndex = 4;
            // 
            // nudTutar
            // 
            this.nudTutar.DecimalPlaces = 2;
            this.nudTutar.Location = new System.Drawing.Point(115, 115);
            this.nudTutar.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.nudTutar.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudTutar.Size = new System.Drawing.Size(170, 25);
            this.nudTutar.ThousandsSeparator = true;
            this.nudTutar.Name = "nudTutar";
            this.nudTutar.TabIndex = 5;
            // 
            // lblTur
            // 
            this.lblTur.AutoSize = true;
            this.lblTur.Location = new System.Drawing.Point(15, 158);
            this.lblTur.Text = "Ödeme türü";
            this.lblTur.Name = "lblTur";
            this.lblTur.TabIndex = 6;
            // 
            // cmbTur
            // 
            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTur.FormattingEnabled = true;
            this.cmbTur.Location = new System.Drawing.Point(115, 155);
            this.cmbTur.Size = new System.Drawing.Size(170, 25);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.TabIndex = 7;
            // 
            // lblBelge
            // 
            this.lblBelge.AutoSize = true;
            this.lblBelge.Location = new System.Drawing.Point(15, 198);
            this.lblBelge.Text = "Belge no";
            this.lblBelge.Name = "lblBelge";
            this.lblBelge.TabIndex = 8;
            // 
            // txtBelge
            // 
            this.txtBelge.Location = new System.Drawing.Point(115, 195);
            this.txtBelge.Size = new System.Drawing.Size(170, 25);
            this.txtBelge.MaxLength = 30;
            this.txtBelge.Name = "txtBelge";
            this.txtBelge.TabIndex = 9;
            // 
            // lblOdeTarih
            // 
            this.lblOdeTarih.AutoSize = true;
            this.lblOdeTarih.Location = new System.Drawing.Point(15, 238);
            this.lblOdeTarih.Text = "Ödeme tarihi";
            this.lblOdeTarih.Name = "lblOdeTarih";
            this.lblOdeTarih.TabIndex = 10;
            // 
            // dtpOde
            // 
            this.dtpOde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOde.Location = new System.Drawing.Point(115, 235);
            this.dtpOde.Size = new System.Drawing.Size(170, 25);
            this.dtpOde.Name = "dtpOde";
            this.dtpOde.TabIndex = 11;
            // 
            // btnOdemeKaydet
            // 
            this.btnOdemeKaydet.Location = new System.Drawing.Point(115, 285);
            this.btnOdemeKaydet.Size = new System.Drawing.Size(200, 40);
            this.btnOdemeKaydet.Text = "Ödemeyi kaydet";
            this.btnOdemeKaydet.UseVisualStyleBackColor = false;
            this.btnOdemeKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));
            this.btnOdemeKaydet.ForeColor = System.Drawing.Color.White;
            this.btnOdemeKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdemeKaydet.FlatAppearance.BorderSize = 0;
            this.btnOdemeKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdemeKaydet.Name = "btnOdemeKaydet";
            this.btnOdemeKaydet.TabIndex = 12;
            this.btnOdemeKaydet.Click += new System.EventHandler(this.btnOdemeKaydet_Click);
            // 
            // btnOdemeLog
            // 
            this.btnOdemeLog.Location = new System.Drawing.Point(12, 355);
            this.btnOdemeLog.Size = new System.Drawing.Size(200, 34);
            this.btnOdemeLog.Text = "İşlem günlüğü (ödemeler)";
            this.btnOdemeLog.UseVisualStyleBackColor = true;
            this.btnOdemeLog.Name = "btnOdemeLog";
            this.btnOdemeLog.TabIndex = 1;
            this.btnOdemeLog.Click += new System.EventHandler(this.btnOdemeLog_Click);
            // 
            // lblOdemeler
            // 
            this.lblOdemeler.AutoSize = true;
            this.lblOdemeler.Location = new System.Drawing.Point(478, 12);
            this.lblOdemeler.Text = "Seçili işyerinin ödemeleri";
            this.lblOdemeler.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblOdemeler.Name = "lblOdemeler";
            this.lblOdemeler.TabIndex = 2;
            // 
            // dgvOdeme
            // 
            this.dgvOdeme.AllowUserToAddRows = false;
            this.dgvOdeme.AllowUserToDeleteRows = false;
            this.dgvOdeme.AllowUserToResizeRows = false;
            this.dgvOdeme.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOdeme.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOdeme.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvOdeme.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOdeme.Location = new System.Drawing.Point(478, 36);
            this.dgvOdeme.MultiSelect = false;
            this.dgvOdeme.ReadOnly = true;
            this.dgvOdeme.RowHeadersVisible = false;
            this.dgvOdeme.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOdeme.Size = new System.Drawing.Size(698, 576);
            this.dgvOdeme.Name = "dgvOdeme";
            this.dgvOdeme.TabIndex = 3;
            // 
            // OdemePanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grpOdeme);
            this.Controls.Add(this.btnOdemeLog);
            this.Controls.Add(this.lblOdemeler);
            this.Controls.Add(this.dgvOdeme);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "OdemePanel";
            this.Size = new System.Drawing.Size(1188, 626);
            this.Load += new System.EventHandler(this.OdemePanel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudTutar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOdeme)).EndInit();
            this.grpOdeme.ResumeLayout(false);
            this.grpOdeme.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpOdeme;
        private System.Windows.Forms.Label lblIsOde;
        private System.Windows.Forms.ComboBox cmbIsOde;
        private System.Windows.Forms.Label lblBildOde;
        private System.Windows.Forms.ComboBox cmbBildOde;
        private System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.NumericUpDown nudTutar;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblBelge;
        private System.Windows.Forms.TextBox txtBelge;
        private System.Windows.Forms.Label lblOdeTarih;
        private System.Windows.Forms.DateTimePicker dtpOde;
        private System.Windows.Forms.Button btnOdemeKaydet;
        private System.Windows.Forms.Button btnOdemeLog;
        private System.Windows.Forms.Label lblOdemeler;
        private System.Windows.Forms.DataGridView dgvOdeme;
    }
}
