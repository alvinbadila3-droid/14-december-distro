using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Distro_X_poss
{
    public partial class menejemen__Kategori : Form
    {
        public menejemen__Kategori()
        {
            InitializeComponent();
        }
        private string connect = "Data Source=LAPTOP-5IT2GKKE\\MSSQLSERVER02;Initial Catalog=\"DB_Distro X\";Integrated Security=True";
        private int categoryid = 0;
        private void menejemen__Kategori_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            using(SqlConnection conn = new SqlConnection(connect))
            {
                string quary = "select Id,Name as [Nama Kategory] from Tbl_Category";
                SqlDataAdapter da = new SqlDataAdapter(quary,conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }
        private void btnsimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNamaProduct.Text))
            {
                MessageBox.Show("ada data yang belum di isi tolong isi terlebih dahulu semua data yang di perlukan", "eror message", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            try
            {
                using(SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open();
                    string quary = "insert into Tbl_Category (Name)" + "values (@Name)";
                    using(SqlCommand cmd = new SqlCommand(quary, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtNamaProduct.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("dataBerhasil disimpan", "information message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    resetfrom();
                    LoadData();
                }
            }
            catch (Exception ex )
            {

                MessageBox.Show("Gagal memuat: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0) 
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                categoryid = Convert.ToInt32(row.Cells["Id"].Value);
                txtNamaProduct.Text = row.Cells["Nama Kategory"].Value.ToString();
            }
        }

        private void resetfrom()
        {
            txtNamaProduct.Clear();
            categoryid = 0;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(categoryid == 0)
            {
                MessageBox.Show("Belum ada data yang di pilih tolong pilih terlebih dahulu data yang ingin di ubah", "Eror message", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            try
            {
                using(SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open();
                    string quary = " update Tbl_Category set Name =@Name where Id =@id";
                    using(SqlCommand cmd = new SqlCommand(quary,conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtNamaProduct.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", categoryid);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("dataBerhasil update", "information message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    resetfrom();
                }
            }
            catch (Exception ex )
            {

                MessageBox.Show("Gagal memuat: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (categoryid == 0)
            {
                MessageBox.Show("Belum ada data yang di pilih tolong pilih terlebih dahulu data yang ingin di ubah", "Eror message", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            if (MessageBox.Show("Yakin ingin menghapus data Kurir ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using(SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open() ;
                    using (SqlCommand cmd = new SqlCommand("delete from Tbl_Category Where Id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", categoryid);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("dataBerhasil hapus", "information message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData() ;
                    resetfrom();
                }
            }

        }
    }
}
