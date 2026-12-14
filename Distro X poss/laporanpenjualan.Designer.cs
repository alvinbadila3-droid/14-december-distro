namespace Distro_X_poss
{
    partial class laporanpenjualan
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.dgvLaporan = new System.Windows.Forms.DataGridView();
            this.chartPenjualan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaporan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPenjualan)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbKategori
            // 
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(625, 393);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(121, 24);
            this.cmbKategori.TabIndex = 0;
            // 
            // dgvLaporan
            // 
            this.dgvLaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLaporan.Location = new System.Drawing.Point(281, 199);
            this.dgvLaporan.Name = "dgvLaporan";
            this.dgvLaporan.RowHeadersWidth = 51;
            this.dgvLaporan.RowTemplate.Height = 24;
            this.dgvLaporan.Size = new System.Drawing.Size(465, 150);
            this.dgvLaporan.TabIndex = 1;
            // 
            // chartPenjualan
            // 
            chartArea1.Name = "ChartArea1";
            this.chartPenjualan.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartPenjualan.Legends.Add(legend1);
            this.chartPenjualan.Location = new System.Drawing.Point(281, 18);
            this.chartPenjualan.Name = "chartPenjualan";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartPenjualan.Series.Add(series1);
            this.chartPenjualan.Size = new System.Drawing.Size(465, 175);
            this.chartPenjualan.TabIndex = 2;
            this.chartPenjualan.Text = "chart1";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(67, 47);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(143, 81);
            this.button1.TabIndex = 3;
            this.button1.Text = "kembali";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // laporanpenjualan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.chartPenjualan);
            this.Controls.Add(this.dgvLaporan);
            this.Controls.Add(this.cmbKategori);
            this.Name = "laporanpenjualan";
            this.Text = "laporanpenjualan";
            this.Load += new System.EventHandler(this.laporanpenjualan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaporan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPenjualan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.DataGridView dgvLaporan;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPenjualan;
        private System.Windows.Forms.Button button1;
    }
}