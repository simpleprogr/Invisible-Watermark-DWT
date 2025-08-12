using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DWT
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void watermarkingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var watermarking = new Watermarking();
            watermarking.Show();

            this.Hide();
        }

        private void ekstraksiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var ekstraksi = new Ekstraksi();
            ekstraksi.Show();

            this.Hide();
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void keluarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tentangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var evaluasi = new Evaluasi();
            evaluasi.Show();

            this.Hide();
        }

        private void TENTANGToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var tentang = new Tentang();
            tentang.Show();

            this.Hide();
        }
    }
}
