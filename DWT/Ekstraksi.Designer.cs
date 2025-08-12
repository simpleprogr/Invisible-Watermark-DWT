namespace DWT
{
    partial class Ekstraksi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.kembaliToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.label1 = new System.Windows.Forms.Label();
			this.btnProses = new System.Windows.Forms.Button();
			this.txtWatermark = new System.Windows.Forms.TextBox();
			this.btnPilih = new System.Windows.Forms.Button();
			this.pbOriginal = new System.Windows.Forms.PictureBox();
			this.menuStrip1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).BeginInit();
			this.SuspendLayout();
			// 
			// menuStrip1
			// 
			this.menuStrip1.BackColor = System.Drawing.SystemColors.MenuHighlight;
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kembaliToolStripMenuItem});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(584, 33);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			// 
			// kembaliToolStripMenuItem
			// 
			this.kembaliToolStripMenuItem.Font = new System.Drawing.Font("Javanese Text", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.kembaliToolStripMenuItem.Name = "kembaliToolStripMenuItem";
			this.kembaliToolStripMenuItem.Size = new System.Drawing.Size(82, 29);
			this.kembaliToolStripMenuItem.Text = "KEMBALI";
			this.kembaliToolStripMenuItem.Click += new System.EventHandler(this.kembaliToolStripMenuItem_Click);
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.SystemColors.GrayText;
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.btnProses);
			this.groupBox1.Controls.Add(this.txtWatermark);
			this.groupBox1.Controls.Add(this.btnPilih);
			this.groupBox1.Controls.Add(this.pbOriginal);
			this.groupBox1.Font = new System.Drawing.Font("Javanese Text", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.groupBox1.ForeColor = System.Drawing.Color.White;
			this.groupBox1.Location = new System.Drawing.Point(12, 42);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(560, 231);
			this.groupBox1.TabIndex = 1;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "EKSTRAKSI WATERMARK";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(214, 113);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(208, 25);
			this.label1.TabIndex = 4;
			this.label1.Text = "TEKS WATERMARK PADA CITRA";
			// 
			// btnProses
			// 
			this.btnProses.BackColor = System.Drawing.Color.White;
			this.btnProses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnProses.ForeColor = System.Drawing.Color.Black;
			this.btnProses.Location = new System.Drawing.Point(211, 66);
			this.btnProses.Name = "btnProses";
			this.btnProses.Size = new System.Drawing.Size(340, 40);
			this.btnProses.TabIndex = 3;
			this.btnProses.Text = "PROSES EKSTRAKSI";
			this.btnProses.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnProses.UseVisualStyleBackColor = false;
			this.btnProses.Click += new System.EventHandler(this.btnProses_Click);
			// 
			// txtWatermark
			// 
			this.txtWatermark.Location = new System.Drawing.Point(211, 140);
			this.txtWatermark.Multiline = true;
			this.txtWatermark.Name = "txtWatermark";
			this.txtWatermark.Size = new System.Drawing.Size(340, 80);
			this.txtWatermark.TabIndex = 2;
			// 
			// btnPilih
			// 
			this.btnPilih.BackColor = System.Drawing.Color.White;
			this.btnPilih.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnPilih.ForeColor = System.Drawing.Color.Black;
			this.btnPilih.Location = new System.Drawing.Point(212, 20);
			this.btnPilih.Name = "btnPilih";
			this.btnPilih.Size = new System.Drawing.Size(340, 40);
			this.btnPilih.TabIndex = 1;
			this.btnPilih.Text = "PILIH CITRA";
			this.btnPilih.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnPilih.UseVisualStyleBackColor = false;
			this.btnPilih.Click += new System.EventHandler(this.btnPilih_Click);
			// 
			// pbOriginal
			// 
			this.pbOriginal.BackColor = System.Drawing.SystemColors.ButtonShadow;
			this.pbOriginal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.pbOriginal.Location = new System.Drawing.Point(5, 20);
			this.pbOriginal.Name = "pbOriginal";
			this.pbOriginal.Size = new System.Drawing.Size(200, 200);
			this.pbOriginal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pbOriginal.TabIndex = 0;
			this.pbOriginal.TabStop = false;
			// 
			// Ekstraksi
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.GrayText;
			this.ClientSize = new System.Drawing.Size(584, 281);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.menuStrip1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.MainMenuStrip = this.menuStrip1;
			this.Name = "Ekstraksi";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "EKSTRAKSI";
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem kembaliToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnProses;
        private System.Windows.Forms.TextBox txtWatermark;
        private System.Windows.Forms.Button btnPilih;
        private System.Windows.Forms.PictureBox pbOriginal;
    }
}