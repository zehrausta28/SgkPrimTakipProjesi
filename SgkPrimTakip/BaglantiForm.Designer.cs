namespace SgkPrimTakip
{
    partial class BaglantiForm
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
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblUst = new System.Windows.Forms.Label();
            this.lblHost = new System.Windows.Forms.Label();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblDb = new System.Windows.Forms.Label();
            this.txtDb = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.chkSsl = new System.Windows.Forms.CheckBox();
            this.btnBaglan = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.pnlUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.Controls.Add(this.lblUst);
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Size = new System.Drawing.Size(440, 56);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.TabIndex = 0;
            // 
            // lblUst
            // 
            this.lblUst.AutoSize = true;
            this.lblUst.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUst.ForeColor = System.Drawing.Color.White;
            this.lblUst.Location = new System.Drawing.Point(14, 15);
            this.lblUst.Text = "Veritabanı bağlantısı";
            this.lblUst.Name = "lblUst";
            this.lblUst.TabIndex = 0;
            // 
            // lblHost
            // 
            this.lblHost.AutoSize = true;
            this.lblHost.Location = new System.Drawing.Point(18, 78);
            this.lblHost.Text = "Sunucu";
            this.lblHost.Name = "lblHost";
            this.lblHost.TabIndex = 1;
            // 
            // txtHost
            // 
            this.txtHost.Location = new System.Drawing.Point(110, 75);
            this.txtHost.Size = new System.Drawing.Size(310, 25);
            this.txtHost.Name = "txtHost";
            this.txtHost.TabIndex = 2;
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(18, 116);
            this.lblPort.Text = "Port";
            this.lblPort.Name = "lblPort";
            this.lblPort.TabIndex = 3;
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(110, 113);
            this.txtPort.Size = new System.Drawing.Size(310, 25);
            this.txtPort.Name = "txtPort";
            this.txtPort.TabIndex = 4;
            // 
            // lblDb
            // 
            this.lblDb.AutoSize = true;
            this.lblDb.Location = new System.Drawing.Point(18, 154);
            this.lblDb.Text = "Veritabanı";
            this.lblDb.Name = "lblDb";
            this.lblDb.TabIndex = 5;
            // 
            // txtDb
            // 
            this.txtDb.Location = new System.Drawing.Point(110, 151);
            this.txtDb.Size = new System.Drawing.Size(310, 25);
            this.txtDb.Name = "txtDb";
            this.txtDb.TabIndex = 6;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(18, 192);
            this.lblUser.Text = "Kullanıcı";
            this.lblUser.Name = "lblUser";
            this.lblUser.TabIndex = 7;
            // 
            // txtUser
            // 
            this.txtUser.Location = new System.Drawing.Point(110, 189);
            this.txtUser.Size = new System.Drawing.Size(310, 25);
            this.txtUser.Name = "txtUser";
            this.txtUser.TabIndex = 8;
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Location = new System.Drawing.Point(18, 230);
            this.lblPass.Text = "Şifre";
            this.lblPass.Name = "lblPass";
            this.lblPass.TabIndex = 9;
            // 
            // txtPass
            // 
            this.txtPass.Location = new System.Drawing.Point(110, 227);
            this.txtPass.Size = new System.Drawing.Size(310, 25);
            this.txtPass.UseSystemPasswordChar = true;
            this.txtPass.Name = "txtPass";
            this.txtPass.TabIndex = 10;
            // 
            // chkSsl
            // 
            this.chkSsl.AutoSize = true;
            this.chkSsl.Checked = true;
            this.chkSsl.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSsl.Location = new System.Drawing.Point(110, 265);
            this.chkSsl.Text = "SSL kullan (Neon için gerekli)";
            this.chkSsl.UseVisualStyleBackColor = true;
            this.chkSsl.Name = "chkSsl";
            this.chkSsl.TabIndex = 11;
            // 
            // btnBaglan
            // 
            this.btnBaglan.Location = new System.Drawing.Point(110, 305);
            this.btnBaglan.Size = new System.Drawing.Size(140, 36);
            this.btnBaglan.Text = "Bağlan";
            this.btnBaglan.UseVisualStyleBackColor = false;
            this.btnBaglan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.btnBaglan.ForeColor = System.Drawing.Color.White;
            this.btnBaglan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaglan.FlatAppearance.BorderSize = 0;
            this.btnBaglan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBaglan.Name = "btnBaglan";
            this.btnBaglan.TabIndex = 12;
            this.btnBaglan.Click += new System.EventHandler(this.btnBaglan_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.Location = new System.Drawing.Point(260, 305);
            this.btnIptal.Size = new System.Drawing.Size(100, 36);
            this.btnIptal.Text = "Çıkış";
            this.btnIptal.UseVisualStyleBackColor = true;
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.TabIndex = 13;
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // BaglantiForm
            // 
            this.AcceptButton = this.btnBaglan;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(440, 361);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.lblHost);
            this.Controls.Add(this.txtHost);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.lblDb);
            this.Controls.Add(this.txtDb);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.txtUser);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.txtPass);
            this.Controls.Add(this.chkSsl);
            this.Controls.Add(this.btnBaglan);
            this.Controls.Add(this.btnIptal);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BaglantiForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SGK Prim Takip - Bağlantı";
            this.Load += new System.EventHandler(this.BaglantiForm_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblUst;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblDb;
        private System.Windows.Forms.TextBox txtDb;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.CheckBox chkSsl;
        private System.Windows.Forms.Button btnBaglan;
        private System.Windows.Forms.Button btnIptal;
    }
}
