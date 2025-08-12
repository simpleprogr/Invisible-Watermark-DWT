using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;
using System.IO;


namespace DWT
{
    public partial class Watermarking : Form
    {
        private Bitmap bmp = null;
        private string extractedText = string.Empty;
        public Watermarking()
        {
            InitializeComponent();
            OriginalImage = (Bitmap)pbOriginal.Image;
        }

        public Bitmap OriginalImage { get; set; }
        public Bitmap TransformedImage { get; set; }

        private const double w0 = 0.5;
        private const double w1 = -0.5;
        private const double s0 = 0.5;
        private const double s1 = 0.5;

        /// <summary>
        ///   Discrete Wavelet ransform
        /// </summary>
        /// 
        public void FWT(double[,] data, int iterations)
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);

            double[] row = new double[cols];
            double[] col = new double[rows];

            for (int k = 0; k < iterations; k++)
            {
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < row.Length; j++)
                        row[j] = data[i, j];

                    for (int j = 0; j < row.Length; j++)
                        data[i, j] = row[j];
                }

                for (int j = 0; j < cols; j++)
                {
                    for (int i = 0; i < col.Length; i++)
                        col[i] = data[i, j];

                    for (int i = 0; i < col.Length; i++)
                        data[i, j] = col[i];
                }
            }
        }

        public double Scale(double fromMin, double fromMax, double toMin, double toMax, double x)
        {
            if (fromMax - fromMin == 0) return 0;
            double value = (toMax - toMin) * (x - fromMin) / (fromMax - fromMin) + toMin;
            if (value > toMax)
            {
                value = toMax;
            }
            if (value < toMin)
            {
                value = toMin;
            }
            return value;
        }

        public void ApplyDWTTransform(bool Forward, bool Safe)
        {
            Bitmap bmp = Forward ? new Bitmap(OriginalImage) : new Bitmap(TransformedImage);

            int Iterations = 1;
            //int.TryParse(sIterations, out Iterations);

            //int maxScale = (int)(Math.Log(bmp.Width < bmp.Height ? bmp.Width : bmp.Height) / Math.Log(2));
            //if (Iterations < 1 || Iterations > maxScale)
            //{
                //MessageBox.Show("Iteration must be Integer from 1 to " + maxScale);
                //return;
            //}

            int time = Environment.TickCount;

            double[,] Red = new double[bmp.Width, bmp.Height];
            double[,] Green = new double[bmp.Width, bmp.Height];
            double[,] Blue = new double[bmp.Width, bmp.Height];

            if (Safe)
            {
                Color c;

                for (int j = 0; j < bmp.Height; j++)
                {
                    for (int i = 0; i < bmp.Width; i++)
                    {
                        c = bmp.GetPixel(i, j);
                        Red[i, j] = (double)Scale(0, 255, -1, 1, c.R);
                        Green[i, j] = (double)Scale(0, 255, -1, 1, c.G);
                        Blue[i, j] = (double)Scale(0, 255, -1, 1, c.B);
                    }
                }
            }

            if (Forward)
            {
                FWT(Red, Iterations);
                FWT(Green, Iterations);
                FWT(Blue, Iterations);
            }

            if (Forward)
            {
                TransformedImage = new Bitmap(bmp);
            }

            pbOriginal.Image = TransformedImage;
        }

        private void btnPilih_Click(object sender, EventArgs e)
        {
            OpenFileDialog open_dialog = new OpenFileDialog();
            open_dialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

            if (open_dialog.ShowDialog() == DialogResult.OK)
            {
                Bitmap tempbitmap = new Bitmap(open_dialog.FileName);
                //pbOriginal.Image = Image.FromFile(open_dialog.FileName);

                OriginalImage = tempbitmap;
                pbOriginal.Image = OriginalImage;
            }
        }

        private void btnProses_Click(object sender, EventArgs e)
        {
            ApplyDWTTransform(true, true);

            bmp = (Bitmap)pbOriginal.Image;

            string text = txtWatermark.Text;

            if (text.Equals(""))
            {
                MessageBox.Show("Silahkan isi teks watermark.", "Warning");

                return;
            }

            bmp = DWT.embedText(text, bmp);

            pbHasil.Image = bmp;

            MessageBox.Show("Watermark anda berhasil di sisipkan pada citra.", "Done");
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            SaveFileDialog save_dialog = new SaveFileDialog();
            save_dialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

            if (save_dialog.ShowDialog() == DialogResult.OK)
            {
                switch (save_dialog.FilterIndex)
                {
                    case 0:
                        {
                            bmp.Save(save_dialog.FileName, ImageFormat.Png);
                        } break;
                    case 1:
                        {
                            bmp.Save(save_dialog.FileName, ImageFormat.Bmp);
                        } break;
                }
            }
        }

        private void kembaliToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var main = new Main();
            main.Show();

            this.Close();
        }
    }
}
