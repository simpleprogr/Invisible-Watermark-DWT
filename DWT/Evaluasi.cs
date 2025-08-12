using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DWT
{
    public partial class Evaluasi : Form
    {
        public Evaluasi()
        {
            InitializeComponent();
        }

        private void BtnPilih_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Pilih Gambar untuk pbOriginal";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Menampilkan gambar yang dipilih ke dalam PictureBox pbOriginal
                        pbOriginal.Image = new Bitmap(openFileDialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error saat memuat gambar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnStego_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Pilih Gambar untuk pbOriginal";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Menampilkan gambar yang dipilih ke dalam PictureBox pbOriginal
                        pbStego.Image = new Bitmap(openFileDialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error saat memuat gambar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnEvaluasi_Click(object sender, EventArgs e)
        {
            if (pbOriginal.Image == null || pbStego.Image == null)
            {
                MessageBox.Show("Mohon masukkan kedua gambar pada widget pbOriginal dan pbStego.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Konversi gambar dari PictureBox menjadi Bitmap
                Bitmap image1 = new Bitmap(pbOriginal.Image);
                Bitmap image2 = new Bitmap(pbStego.Image);

                // Menghitung nilai MSE
                double mse = CalculateMSE(image1, image2);
                string mseMessage = "MSE: " + mse;
                lblMSE.Text = "MSE : " + mse;
                //MessageBox.Show("MSE: " + mse, "Hasil MSE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Menghitung nilai PSNR
                double psnr = CalculatePSNR(image1, image2);
                string psnrMessage = "PSNR: " + psnr + " dB";
                lblPSNR.Text = "PSNR: " + psnr + " dB";
                //MessageBox.Show("PSNR: " + psnr + " dB", "Hasil PSNR", MessageBoxButtons.OK, MessageBoxIcon.Information);
                WriteLog($"Hasil Evaluasi:\n{mseMessage}\n{psnrMessage}\n---");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Fungsi untuk menghitung MSE
        public static double CalculateMSE(Bitmap image1, Bitmap image2)
        {
            if (image1.Width != image2.Width || image1.Height != image2.Height)
                throw new ArgumentException("Ukuran gambar harus sama.");

            double mse = 0;
            int width = image1.Width;
            int height = image1.Height;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color pixel1 = image1.GetPixel(x, y);
                    Color pixel2 = image2.GetPixel(x, y);

                    int diffR = pixel1.R - pixel2.R;
                    int diffG = pixel1.G - pixel2.G;
                    int diffB = pixel1.B - pixel2.B;

                    mse += (diffR * diffR + diffG * diffG + diffB * diffB) / 3.0;
                }
            }

            mse /= (width * height);
            return mse;
        }

        // Fungsi untuk menghitung PSNR
        public static double CalculatePSNR(Bitmap image1, Bitmap image2)
        {
            double mse = CalculateMSE(image1, image2);
            if (mse == 0) return double.PositiveInfinity;

            double maxPixelValue = 255.0;
            double psnr = 10.0 * Math.Log10((maxPixelValue * maxPixelValue) / mse);
            return psnr;
        }

        // Event handler untuk memilih gambar ke pbOriginal
        private void btnPilih_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Pilih Gambar untuk pbOriginal";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Menampilkan gambar yang dipilih ke dalam PictureBox pbOriginal
                        pbOriginal.Image = new Bitmap(openFileDialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error saat memuat gambar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public void WriteLog(string message)
        {
            // Output ke konsol
            Console.WriteLine(message);

            // Output ke file log
            using (StreamWriter sw = new StreamWriter("output_log.txt", true))
            {
                sw.WriteLine(message);
            }
        }
    }    
}
