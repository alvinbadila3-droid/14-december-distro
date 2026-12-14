using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Distro_X_poss
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Manajemen_Produk from = new Manajemen_Produk();
            from.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            menejemen__Kategori from = new menejemen__Kategori();
            from.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            transaksi from = new transaksi();
            from.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            laporanpenjualan from= new laporanpenjualan();
            from.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 from = new Form1();
            from.Show();
            this.Hide();
        }
    }
 }

