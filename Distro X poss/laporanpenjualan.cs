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
using System.Windows.Forms.DataVisualization.Charting;

namespace Distro_X_poss
{
    public partial class laporanpenjualan : Form
    {
        public laporanpenjualan()
        {
            InitializeComponent();
        }
        private string connect = "Data Source=LAPTOP-5IT2GKKE\\MSSQLSERVER02;Initial Catalog=\"DB_Distro X\";Integrated Security=True";

        private void laporanpenjualan_Load(object sender, EventArgs e)
        {
            LoadKategori();
        }
        private void LoadKategori()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open();
                    
                    string query = "select id, name from tbl_category order by name asc";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DataRow rowSemua = dt.NewRow();
                    rowSemua["id"] = 0;
                    rowSemua["name"] = "-- Semua Kategori --";
                    dt.Rows.InsertAt(rowSemua, 0);

                    cmbKategori.SelectedIndexChanged -= cmbKategori_SelectedIndexChanged;

                    cmbKategori.DataSource = dt;
                    cmbKategori.DisplayMember = "name";
                    cmbKategori.ValueMember = "id";
                    cmbKategori.SelectedIndex = 0;

                    cmbKategori.SelectedIndexChanged += cmbKategori_SelectedIndexChanged;

                    TampilkanLaporan(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data kategori: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbKategori.SelectedValue != null && int.TryParse(cmbKategori.SelectedValue.ToString(), out int categoryId))
            {
                TampilkanLaporan(categoryId);
            }
        }

        private void TampilkanLaporan(int categoryId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connect))
                {
                    conn.Open();
                    string query = "";

                    if (categoryId == 0)
                    {
                        
                        query = "select c.name as [nama kategori], isnull(sum(td.amount), 0) as [total terjual (pcs)], isnull(sum(td.subtotal), 0) as [total pendapatan (rp)] from tbl_category c left join tbl_product p on c.id = p.category_id left join tbl_transactiondetail td on p.id = td.product_id group by c.name order by [total pendapatan (rp)] desc";
                    }
                    else
                    {
                        
                        query = "select p.name as [nama produk], isnull(sum(td.amount), 0) as [total terjual (pcs)], isnull(sum(td.subtotal), 0) as [total pendapatan (rp)] from tbl_product p left join tbl_transactiondetail td on p.id = td.product_id where p.category_id = @categoryid group by p.name order by [total pendapatan (rp)] desc";
                    }

                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (categoryId != 0)
                    {
                        cmd.Parameters.AddWithValue("@categoryid", categoryId);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dtLaporan = new DataTable();
                    da.Fill(dtLaporan);

                    dgvLaporan.DataSource = dtLaporan;
                    FormatDataGridView();

                    TampilkanGrafik(dtLaporan, categoryId == 0 ? "nama kategori" : "nama produk");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat laporan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView()
        {
            dgvLaporan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLaporan.ReadOnly = true;
            dgvLaporan.AllowUserToAddRows = false;
            dgvLaporan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (dgvLaporan.Columns["total terjual (pcs)"] != null)
            {
                dgvLaporan.Columns["total terjual (pcs)"].DefaultCellStyle.Format = "N0";
                dgvLaporan.Columns["total terjual (pcs)"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvLaporan.Columns["total pendapatan (rp)"] != null)
            {
                dgvLaporan.Columns["total pendapatan (rp)"].DefaultCellStyle.Format = "N2";
                dgvLaporan.Columns["total pendapatan (rp)"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void TampilkanGrafik(DataTable dt, string kolomLabelX)
        {
            chartPenjualan.Series.Clear();
            chartPenjualan.Titles.Clear();

            string judulGrafik = (kolomLabelX == "nama kategori")
                ? "Grafik Pendapatan Penjualan Semua Kategori"
                : $"Grafik Pendapatan Kategori: {cmbKategori.Text}";

            Title title = chartPenjualan.Titles.Add(judulGrafik);
            title.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            Series series = new Series("Pendapatan (Rp)");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "N0";
            series.Color = Color.SteelBlue;

            foreach (DataRow row in dt.Rows)
            {
                string labelX = row[kolomLabelX].ToString();
                decimal nilaiY = Convert.ToDecimal(row["total pendapatan (rp)"]);
                series.Points.AddXY(labelX, nilaiY);
            }

            chartPenjualan.Series.Add(series);

            var chartArea = chartPenjualan.ChartAreas[0];
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisY.LabelStyle.Format = "N0";
        }
    }
}

