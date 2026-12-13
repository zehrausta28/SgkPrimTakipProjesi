namespace SgkPrimTakip
{
    partial class MainForm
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
            this.tabAna = new System.Windows.Forms.TabControl();
            this.pnlBaslik = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.statusAna = new System.Windows.Forms.StatusStrip();
            this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabIsyeri = new System.Windows.Forms.TabPage();
            this.ucIsyeri = new SgkPrimTakip.IsyeriPanel();
            this.tabCalisma = new System.Windows.Forms.TabPage();
            this.ucCalisma = new SgkPrimTakip.CalismaPanel();
            this.tabBildirge = new System.Windows.Forms.TabPage();
            this.ucBildirge = new SgkPrimTakip.BildirgePanel();
            this.tabOdeme = new System.Windows.Forms.TabPage();
            this.ucOdeme = new SgkPrimTakip.OdemePanel();
            this.tabAna.SuspendLayout();
            this.pnlBaslik.SuspendLayout();
            this.statusAna.SuspendLayout();
            this.tabIsyeri.SuspendLayout();
            this.tabCalisma.SuspendLayout();
            this.tabBildirge.SuspendLayout();
            this.tabOdeme.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabAna
            // 
            this.tabAna.Controls.Add(this.tabIsyeri);
            this.tabAna.Controls.Add(this.tabCalisma);
            this.tabAna.Controls.Add(this.tabBildirge);
            this.tabAna.Controls.Add(this.tabOdeme);
            this.tabAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabAna.Location = new System.Drawing.Point(0, 64);
            this.tabAna.Padding = new System.Drawing.Point(12, 6);
            this.tabAna.SelectedIndex = 0;
            this.tabAna.Size = new System.Drawing.Size(1200, 664);
            this.tabAna.Name = "tabAna";
            this.tabAna.TabIndex = 0;
            this.tabAna.SelectedIndexChanged += new System.EventHandler(this.tabAna_SelectedIndexChanged);
            // 
            // pnlBaslik
            // 
            this.pnlBaslik.Controls.Add(this.lblBaslik);
            this.pnlBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.pnlBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlBaslik.Size = new System.Drawing.Size(1200, 56);
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.TabIndex = 1;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(16, 12);
            this.lblBaslik.Text = "SGK Sigortalı İşyeri Prim Takip Sistemi";
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.TabIndex = 0;
            // 
            // statusAna
            // 
            this.statusAna.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblDurum });
            this.statusAna.Location = new System.Drawing.Point(0, 728);
            this.statusAna.Size = new System.Drawing.Size(1200, 22);
            this.statusAna.Name = "statusAna";
            this.statusAna.TabIndex = 2;
            // 
            // lblDurum
            // 
            this.lblDurum.Size = new System.Drawing.Size(100, 17);
            this.lblDurum.Text = "Hazır";
            this.lblDurum.Name = "lblDurum";
            // 
            // tabIsyeri
            // 
            this.tabIsyeri.Controls.Add(this.ucIsyeri);
            this.tabIsyeri.Location = new System.Drawing.Point(4, 30);
            this.tabIsyeri.Padding = new System.Windows.Forms.Padding(3);
            this.tabIsyeri.Size = new System.Drawing.Size(1192, 630);
            this.tabIsyeri.Text = "  İşyeri İşlemleri  ";
            this.tabIsyeri.UseVisualStyleBackColor = true;
            this.tabIsyeri.Name = "tabIsyeri";
            this.tabIsyeri.TabIndex = 0;
            // 
            // ucIsyeri
            // 
            this.ucIsyeri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucIsyeri.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ucIsyeri.Location = new System.Drawing.Point(3, 3);
            this.ucIsyeri.Size = new System.Drawing.Size(1186, 624);
            this.ucIsyeri.Name = "ucIsyeri";
            this.ucIsyeri.TabIndex = 0;
            // 
            // tabCalisma
            // 
            this.tabCalisma.Controls.Add(this.ucCalisma);
            this.tabCalisma.Location = new System.Drawing.Point(4, 30);
            this.tabCalisma.Padding = new System.Windows.Forms.Padding(3);
            this.tabCalisma.Size = new System.Drawing.Size(1192, 630);
            this.tabCalisma.Text = "  Çalışanlar  ";
            this.tabCalisma.UseVisualStyleBackColor = true;
            this.tabCalisma.Name = "tabCalisma";
            this.tabCalisma.TabIndex = 1;
            // 
            // ucCalisma
            // 
            this.ucCalisma.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucCalisma.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ucCalisma.Location = new System.Drawing.Point(3, 3);
            this.ucCalisma.Size = new System.Drawing.Size(1186, 624);
            this.ucCalisma.Name = "ucCalisma";
            this.ucCalisma.TabIndex = 0;
            // 
            // tabBildirge
            // 
            this.tabBildirge.Controls.Add(this.ucBildirge);
            this.tabBildirge.Location = new System.Drawing.Point(4, 30);
            this.tabBildirge.Padding = new System.Windows.Forms.Padding(3);
            this.tabBildirge.Size = new System.Drawing.Size(1192, 630);
            this.tabBildirge.Text = "  Prim Bildirgesi ve Borç  ";
            this.tabBildirge.UseVisualStyleBackColor = true;
            this.tabBildirge.Name = "tabBildirge";
            this.tabBildirge.TabIndex = 2;
            // 
            // ucBildirge
            // 
            this.ucBildirge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucBildirge.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ucBildirge.Location = new System.Drawing.Point(3, 3);
            this.ucBildirge.Size = new System.Drawing.Size(1186, 624);
            this.ucBildirge.Name = "ucBildirge";
            this.ucBildirge.TabIndex = 0;
            // 
            // tabOdeme
            // 
            this.tabOdeme.Controls.Add(this.ucOdeme);
            this.tabOdeme.Location = new System.Drawing.Point(4, 30);
            this.tabOdeme.Padding = new System.Windows.Forms.Padding(3);
            this.tabOdeme.Size = new System.Drawing.Size(1192, 630);
            this.tabOdeme.Text = "  Ödeme Girişi  ";
            this.tabOdeme.UseVisualStyleBackColor = true;
            this.tabOdeme.Name = "tabOdeme";
            this.tabOdeme.TabIndex = 3;
            // 
            // ucOdeme
            // 
            this.ucOdeme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucOdeme.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ucOdeme.Location = new System.Drawing.Point(3, 3);
            this.ucOdeme.Size = new System.Drawing.Size(1186, 624);
            this.ucOdeme.Name = "ucOdeme";
            this.ucOdeme.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.tabAna);
            this.Controls.Add(this.pnlBaslik);
            this.Controls.Add(this.statusAna);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(1100, 720);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SGK Sigortalı İşyeri Prim Takip Sistemi";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabAna.ResumeLayout(false);
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            this.statusAna.ResumeLayout(false);
            this.statusAna.PerformLayout();
            this.tabIsyeri.ResumeLayout(false);
            this.tabIsyeri.PerformLayout();
            this.tabCalisma.ResumeLayout(false);
            this.tabCalisma.PerformLayout();
            this.tabBildirge.ResumeLayout(false);
            this.tabBildirge.PerformLayout();
            this.tabOdeme.ResumeLayout(false);
            this.tabOdeme.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabAna;
        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.StatusStrip statusAna;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
        private System.Windows.Forms.TabPage tabIsyeri;
        private SgkPrimTakip.IsyeriPanel ucIsyeri;
        private System.Windows.Forms.TabPage tabCalisma;
        private SgkPrimTakip.CalismaPanel ucCalisma;
        private System.Windows.Forms.TabPage tabBildirge;
        private SgkPrimTakip.BildirgePanel ucBildirge;
        private System.Windows.Forms.TabPage tabOdeme;
        private SgkPrimTakip.OdemePanel ucOdeme;
    }
}
