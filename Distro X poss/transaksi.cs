using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Distro_X_poss
{
    public partial class transaksi : Form
    {
        public transaksi()
        {
            InitializeComponent();
        }
        private string connect = "Data Source=LAPTOP-5IT2GKKE\\MSSQLSERVER02;Initial Catalog=\"DB_Distro X\";Integrated Security=True";

        private void transaksi_Load(object sender, EventArgs e)
        {
            LoadAutocomplete();
            SetupKeranjang();
        }
        private void LoadAutocomplete()
        {
            AutoCompleteStringCollection sumbernama = new AutoCompleteStringCollection();
            string quary = "select distinct Name from Tbl_Product";
            try
            {
                using (SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(quary, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                if (reader["Name"] != DBNull.Value)
                                {
                                    sumbernama.Add(reader["Name"].ToString());
                                }
                            }
                        }
                    }
                }
                txtnamaproduct.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtnamaproduct.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtnamaproduct.AutoCompleteCustomSource = sumbernama;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat daftar produk dari database: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
        private DataTable dgKeranjang = new DataTable();
        private void SetupKeranjang()
        {
            dgKeranjang.Columns.Add("NamaProduct", typeof(string));
            dgKeranjang.Columns.Add("CategoryID", typeof(int));
            dgKeranjang.Columns.Add("HargaProduct", typeof(decimal));
            dgKeranjang.Columns.Add("JumlahProduct", typeof(decimal));
            dgKeranjang.Columns.Add("Subtotal", typeof(decimal));
            dgKeranjang.Columns.Add("HargaTotal", typeof(decimal));
            dgKeranjang.Columns.Add("productID", typeof(int));
            dgvKeranjang.DataSource = dgKeranjang;
            dgvKeranjang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btntambahkeranjang_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnamaproduct.Text))
            {
                MessageBox.Show("Silakan masukkan Nama Produk!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtnamaproduct.Focus();
                return;
            }
            decimal jumlah = numjumlahproduct.Value;
            int categoryID = 0;
            int productid = 0;
            decimal HargaProduct = 0;
            string NamaProduct = txtnamaproduct.Text.Trim();
            bool productditemukan = false;

            string quary = "select Id,Price,Category_Id from Tbl_Product Where Name =@Name";
            try
            {
                using (SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(quary, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", NamaProduct);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                categoryID = Convert.ToInt32(reader["Category_Id"]);
                                HargaProduct = Convert.ToInt32(reader["Price"]);
                                productid = Convert.ToInt32(reader["Id"]);
                                productditemukan = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Gagal mengambil data produk dari database: " + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!productditemukan)
            {

                MessageBox.Show($"Produk dengan Kode [{NamaProduct}] tidak ditemukan di database!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtnamaproduct.SelectAll();
                txtnamaproduct.Focus();
                return;
            }
            bool isexsist = false;
            foreach (DataRow row in dgKeranjang.Rows)
            {
                if (Convert.ToString(row["NamaProduct"]) == NamaProduct)
                {
                    decimal hargatotal = 0;
                    decimal jumlahLama = Convert.ToDecimal(row["JumlahProduct"]);
                    decimal jumlahbaru = jumlahLama + jumlah;

                    row["JumlahProduct"] = jumlahbaru;
                    row["Subtotal"] = jumlahbaru * HargaProduct;

                    hargatotal += Convert.ToDecimal(row["Subtotal"]);

                    row["HargaTotal"] = hargatotal;
                    isexsist = true;
                    break;

                }

            }

            if (!isexsist)
            {
                decimal subtotal = jumlah * HargaProduct;
                dgKeranjang.Rows.Add(NamaProduct, categoryID, HargaProduct,jumlah, subtotal, 0,productid);
            }
            foreach (DataRow row in dgKeranjang.Rows)
            {
                decimal hargatotal = 0;
                hargatotal += Convert.ToDecimal(row["Subtotal"]);
                row["HargaTotal"] = hargatotal;

            }

            txtnamaproduct.Clear();
            numjumlahproduct.Value = 1;
            txtnamaproduct.Focus();
            hitungtotal();
        }
        private void hitungtotal()
        {
            foreach (DataRow row in dgKeranjang.Rows)
            {
                decimal hargatotal = 0;
                hargatotal += Convert.ToDecimal(row["Subtotal"]);
                row["HargaTotal"] = hargatotal;

                lblHargatotal.Text = string.Format("Rp {0:N0}", hargatotal);
            }

        }

        private void btnsimpantransaksi_Click(object sender, EventArgs e)
        {
            if (dgKeranjang.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang belanja masih kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal totalbayar = 0;
            foreach (DataRow row in dgKeranjang.Rows)
            {
                totalbayar += Convert.ToDecimal(row["Subtotal"]);
            }
            if (decimal.TryParse(txtuangdibayar.Text, out decimal uangbayar))
            {
                if (uangbayar < totalbayar)
                {
                    MessageBox.Show($"Uang bayar kurang! Total belanja: Rp {totalbayar:N0}", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtuangdibayar.Focus();
                    return;
                }
                decimal uangkembalian = uangbayar - totalbayar;
                using (SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open();
                    SqlTransaction trans = conn.BeginTransaction();
                    string tanggal = DateTime.Now.ToString("yyyyMMdd");
                    string prefix = $"DSRX-{tanggal}-";

                    string sqlUrut = "select count (*) from Tbl_Transaction where invoiceNumber like @Prefix";
                    int nomorUrut = 1;
                    using (SqlCommand cmdUrut = new SqlCommand(sqlUrut, conn, trans))
                    {
                        cmdUrut.Parameters.AddWithValue("@Prefix", prefix + "%");
                        nomorUrut = Convert.ToInt32(cmdUrut.ExecuteScalar()) + 1;
                    }
                    string noResiBaru = $"{prefix}{nomorUrut:D4}";
                    try
                    {
                        foreach (DataRow row in dgKeranjang.Rows)
                        {
                            string namacheck = Convert.ToString(row["NamaProduct"]);
                            decimal jumlah = Convert.ToDecimal(row["JumlahProduct"]);

                            string quary = "select Stock From Tbl_Product where Name =@Name";
                            using(SqlCommand cmdQuary = new SqlCommand(quary, conn, trans))
                            {
                                cmdQuary.Parameters.AddWithValue("@Name", namacheck);
                                object stokDb = cmdQuary.ExecuteScalar();

                                if (stokDb != null && stokDb != DBNull.Value)
                                {
                                    decimal sisaStok = Convert.ToDecimal(stokDb);
                                    if (sisaStok < jumlah)
                                    {
                                        trans.Rollback();
                                        MessageBox.Show($"Stok produk [{row["namaproduct"]}] tidak mencukupi!\nSisa stok di database: {sisaStok}",
                                                        "Stok Tidak Cukup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        return;
                                    }
                                }
                            }
                        }
                        string insert = "insert into Tbl_Transaction (invoiceNumber,Date,Total_Amount) " + " values (@in,@date,@total)";
                        string insertdetail = "insert into Tbl_TransactionDetail (Invoice_Number,Product_Id,Amount,Subtotal)" + " values (@in,@pi,@am,@sb)";
                        string updatestok = " update Tbl_Product set Stock = Stock - @jumlah where Name = @Name";
                        foreach (DataRow row in dgKeranjang.Rows)
                        {
                            string namacheck = Convert.ToString(row["NamaProduct"]);
                            decimal jumlah = Convert.ToDecimal(row["JumlahProduct"]);
                            int profuctid = Convert.ToInt32(row["productID"]);


                            using(SqlCommand cmd = new SqlCommand(insert, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@in", noResiBaru);
                                cmd.Parameters.AddWithValue("@Date", tanggal);
                                cmd.Parameters.AddWithValue("@total", Convert.ToDecimal(row["HargaTotal"]));
                                cmd.ExecuteNonQuery();
                            }
                            using(SqlCommand cmdinsert = new SqlCommand(insertdetail, conn, trans))
                            {
                                cmdinsert.Parameters.AddWithValue("@in", noResiBaru);
                                cmdinsert.Parameters.AddWithValue("@pi", profuctid);
                                cmdinsert.Parameters.AddWithValue("@am", jumlah);
                                cmdinsert.Parameters.AddWithValue("@sb", Convert.ToDecimal(row["Subtotal"]));
                                cmdinsert.ExecuteNonQuery();


                            }

                            using(SqlCommand cmdupdate = new SqlCommand (updatestok,conn, trans))
                            {
                                cmdupdate.Parameters.AddWithValue("@jumlah", jumlah);
                                cmdupdate.Parameters.AddWithValue("@Name", namacheck);
                                cmdupdate.ExecuteNonQuery ();
                            }
                        }
                        trans.Commit();
                        dgKeranjang.Clear();
                        DialogResult result = MessageBox.Show($"Transaksi Berhasil Disimpan!\n\nKembalian: Rp {uangkembalian:N0}\n\nApakah ingin cetak Struk PDF?", "Transaksi Sukses", MessageBoxButtons.YesNo, MessageBoxIcon.Question
                       );
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("Gagal memuat: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }


            }

        }

    }
}

