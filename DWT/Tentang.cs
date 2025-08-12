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
    public partial class Tentang : Form
    {
        public Tentang()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void kEMBALIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var main = new Main();
            main.Show();

            this.Close();
        }
    }
}
