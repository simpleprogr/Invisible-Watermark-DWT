namespace DWT
{
    partial class Evaluasi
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnPilih = new System.Windows.Forms.Button();
            this.pbOriginal = new System.Windows.Forms.PictureBox();
            this.btnStego = new System.Windows.Forms.Button();
            this.btnEvaluasi = new System.Windows.Forms.Button();
            this.pbStego = new System.Windows.Forms.PictureBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblPSNR = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblMSE = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbStego)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.GrayText;
            this.groupBox1.Controls.Add(this.btnStego);
            this.groupBox1.Controls.Add(this.btnPilih);
            this.groupBox1.Controls.Add(this.pbOriginal);
            this.groupBox1.Controls.Add(this.pbStego);
            this.groupBox1.Font = new System.Drawing.Font("Javanese Text", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(4, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(418, 272);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CITRA";
            // 
            // btnPilih
            // 
            this.btnPilih.BackColor = System.Drawing.Color.White;
            this.btnPilih.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPilih.ForeColor = System.Drawing.Color.Black;
            this.btnPilih.Location = new System.Drawing.Point(5, 226);
            this.btnPilih.Name = "btnPilih";
            this.btnPilih.Size = new System.Drawing.Size(199, 40);
            this.btnPilih.TabIndex = 1;
            this.btnPilih.Text = "PILIH CITRA ASLI";
            this.btnPilih.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPilih.UseVisualStyleBackColor = false;
            this.btnPilih.Click += new System.EventHandler(this.BtnPilih_Click);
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
            // btnStego
            // 
            this.btnStego.BackColor = System.Drawing.Color.White;
            this.btnStego.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStego.ForeColor = System.Drawing.Color.Black;
            this.btnStego.Location = new System.Drawing.Point(211, 226);
            this.btnStego.Name = "btnStego";
            this.btnStego.Size = new System.Drawing.Size(199, 40);
            this.btnStego.TabIndex = 4;
            this.btnStego.Text = "PILIH CITRA STEGO";
            this.btnStego.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnStego.UseVisualStyleBackColor = false;
            this.btnStego.Click += new System.EventHandler(this.BtnStego_Click);
            // 
            // btnEvaluasi
            // 
            this.btnEvaluasi.BackColor = System.Drawing.Color.White;
            this.btnEvaluasi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEvaluasi.Font = new System.Drawing.Font("Javanese Text", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEvaluasi.ForeColor = System.Drawing.Color.Black;
            this.btnEvaluasi.Location = new System.Drawing.Point(9, 290);
            this.btnEvaluasi.Name = "btnEvaluasi";
            this.btnEvaluasi.Size = new System.Drawing.Size(405, 40);
            this.btnEvaluasi.TabIndex = 3;
            this.btnEvaluasi.Text = "PROSES EVALUASI";
            this.btnEvaluasi.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEvaluasi.UseVisualStyleBackColor = false;
            this.btnEvaluasi.Click += new System.EventHandler(this.BtnEvaluasi_Click);
            // 
            // pbStego
            // 
            this.pbStego.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.pbStego.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbStego.Location = new System.Drawing.Point(211, 20);
            this.pbStego.Name = "pbStego";
            this.pbStego.Size = new System.Drawing.Size(200, 200);
            this.pbStego.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbStego.TabIndex = 0;
            this.pbStego.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblPSNR);
            this.groupBox2.Font = new System.Drawing.Font("Javanese Text", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(9, 336);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(413, 71);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "PSNR";
            // 
            // lblPSNR
            // 
            this.lblPSNR.AutoSize = true;
            this.lblPSNR.Location = new System.Drawing.Point(7, 32);
            this.lblPSNR.Name = "lblPSNR";
            this.lblPSNR.Size = new System.Drawing.Size(75, 25);
            this.lblPSNR.TabIndex = 0;
            this.lblPSNR.Text = "Nilai PSNR";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblMSE);
            this.groupBox3.Font = new System.Drawing.Font("Javanese Text", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.Color.White;
            this.groupBox3.Location = new System.Drawing.Point(9, 413);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(413, 71);
            this.groupBox3.TabIndex = 5;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "MSE";
            // 
            // lblMSE
            // 
            this.lblMSE.AutoSize = true;
            this.lblMSE.Location = new System.Drawing.Point(7, 32);
            this.lblMSE.Name = "lblMSE";
            this.lblMSE.Size = new System.Drawing.Size(69, 25);
            this.lblMSE.TabIndex = 0;
            this.lblMSE.Text = "Nilai MSE";
            // 
            // Evaluasi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GrayText;
            this.ClientSize = new System.Drawing.Size(434, 492);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnEvaluasi);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Evaluasi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EVALUASI";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbStego)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnPilih;
        private System.Windows.Forms.PictureBox pbOriginal;
        private System.Windows.Forms.Button btnStego;
        private System.Windows.Forms.PictureBox pbStego;
        private System.Windows.Forms.Button btnEvaluasi;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblPSNR;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblMSE;
    }
}