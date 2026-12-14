using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Distro_X_poss
{
    public partial class Manajemen_Produk : Form
    {
        public Manajemen_Produk()
        {
            InitializeComponent();
        }
        private string connect = "Data Source=LAPTOP-5IT2GKKE\\MSSQLSERVER02;Initial Catalog=\"DB_Distro X\";Integrated Security=True";

        private int Selectedproductid = 0 ;
        private void Manajemen_Produk_Load(object sender, EventArgs e)
        {
            loaddata();
            Loancmbkategori();
        }
        private void Loancmbkategori()
        {
            using(SqlConnection conn  = new SqlConnection(connect))
            {
                string quary = "select Id,Name from Tbl_Category";
                SqlDataAdapter da = new SqlDataAdapter(quary, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbkategori.DisplayMember = "Name";
                cmbkategori.ValueMember = "Id";
                cmbkategori.DataSource = dt;
            }
        }
        private void loaddata()
        {
            using (SqlConnection conn = new SqlConnection(connect))
            {
                string quary = "select Id ,Name as [Nama product],Price as [Harga product],Stock as [Stok product],Category_Id as [Category ID] from Tbl_Product";
                SqlDataAdapter da = new SqlDataAdapter(quary, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvproduct.DataSource = dt;
                if (dgvproduct.Columns["Id"] != null) dgvproduct.Columns["Id"].Visible = false;
            }

        }
        private void resetfrom()
        {
            txtnamaproduct.Clear();
            numHarga.Value=0;
            numStok.Value=0;
            Selectedproductid = 0;
        }

        private void dgvproduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvproduct.Rows[e.RowIndex];
                Selectedproductid = Convert.ToInt32(row.Cells["Id"].Value);
                txtnamaproduct.Text = row.Cells["Nama product"].Value.ToString();
                numHarga.Value = Convert.ToDecimal(row.Cells["Harga product"].Value);
                numStok.Value = Convert.ToDecimal(row.Cells["Stok product"].Value);
                

            }
        }

        private void btnsimpan_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtnamaproduct.Text) || numHarga.Value <= 0 || numStok.Value <= 0 || cmbkategori.SelectedValue == null)
            {
                MessageBox.Show("ada data yang belum di isi tolong isi terlebih dahulu semua data yang di perlukan","eror message",MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
            using(SqlConnection conn =  new SqlConnection(connect))
            {
                conn.Open();
                try
                {
                    string quary = "insert into Tbl_Product (Name,Price,Stock,Category_Id)" + "values (@Name,@Price,@Stock,@CategoryID)";
                    using(SqlCommand cmd = new SqlCommand(quary, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtnamaproduct.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price",numHarga.Value);
                        cmd.Parameters.AddWithValue("@Stock",numStok.Value);
                        cmd.Parameters.AddWithValue("@CategoryID",cmbkategori.SelectedValue);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("dataBerhasil disimpan", "information message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loaddata();
                    resetfrom();

                }
                catch (Exception ex)
                {

                    MessageBox.Show("Gagal memuat: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (Selectedproductid == 0)
            {
                MessageBox.Show("Belum ada data yang di pilih tolong pilih terlebih dahulu data yang ingin di ubah", "Eror message", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            try
            {
                using(SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open();
                    string quary = "update Tbl_Product set Name =@Name, Price =@Price,Stock =@Stock, Category_Id =@CategoryID where Id =@id";
                    using (SqlCommand cmd = new SqlCommand(quary, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtnamaproduct.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price", numHarga.Value);
                        cmd.Parameters.AddWithValue("@Stock", numStok.Value);
                        cmd.Parameters.AddWithValue("@CategoryID", cmbkategori.SelectedValue);
                        cmd.Parameters.AddWithValue("@Id", Selectedproductid);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("dataBerhasil update", "information message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loaddata();
                    resetfrom() ;
                }
            }
            catch (Exception ex )
            {

                MessageBox.Show("Gagal memuat: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }

        private void btnhapus_Click(object sender, EventArgs e)
        {
            if (Selectedproductid == 0)
            {
                MessageBox.Show("Belum ada data yang di pilih tolong pilih terlebih dahulu data yang ingin di hapus", "Eror message", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            if (MessageBox.Show("Yakin ingin menghapus data Kurir ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("delete from Tbl_Product Where Id =@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", Selectedproductid);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("dataBerhasil hapus", "information message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loaddata();
                    resetfrom();

                }

            }
        }
    }
}
