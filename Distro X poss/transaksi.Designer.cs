namespace Distro_X_poss
{
    partial class transaksi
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
            this.txtnamaproduct = new System.Windows.Forms.TextBox();
            this.btntambahkeranjang = new System.Windows.Forms.Button();
            this.dgvKeranjang = new System.Windows.Forms.DataGridView();
            this.lblHargatotal = new System.Windows.Forms.Label();
            this.txtuangdibayar = new System.Windows.Forms.TextBox();
            this.lblkembalian = new System.Windows.Forms.Label();
            this.btnsimpantransaksi = new System.Windows.Forms.Button();
            this.numjumlahproduct = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numjumlahproduct)).BeginInit();
            this.SuspendLayout();
            // 
            // txtnamaproduct
            // 
            this.txtnamaproduct.Location = new System.Drawing.Point(118, 95);
            this.txtnamaproduct.Name = "txtnamaproduct";
            this.txtnamaproduct.Size = new System.Drawing.Size(141, 22);
            this.txtnamaproduct.TabIndex = 0;
            // 
            // btntambahkeranjang
            // 
            this.btntambahkeranjang.Location = new System.Drawing.Point(118, 189);
            this.btntambahkeranjang.Name = "btntambahkeranjang";
            this.btntambahkeranjang.Size = new System.Drawing.Size(75, 23);
            this.btntambahkeranjang.TabIndex = 1;
            this.btntambahkeranjang.Text = "Tambahkan";
            this.btntambahkeranjang.UseVisualStyleBackColor = true;
            this.btntambahkeranjang.Click += new System.EventHandler(this.btntambahkeranjang_Click);
            // 
            // dgvKeranjang
            // 
            this.dgvKeranjang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKeranjang.Location = new System.Drawing.Point(280, 37);
            this.dgvKeranjang.Name = "dgvKeranjang";
            this.dgvKeranjang.RowHeadersWidth = 51;
            this.dgvKeranjang.RowTemplate.Height = 24;
            this.dgvKeranjang.Size = new System.Drawing.Size(508, 214);
            this.dgvKeranjang.TabIndex = 2;
            // 
            // lblHargatotal
            // 
            this.lblHargatotal.AutoSize = true;
            this.lblHargatotal.Location = new System.Drawing.Point(280, 264);
            this.lblHargatotal.Name = "lblHargatotal";
            this.lblHargatotal.Size = new System.Drawing.Size(25, 16);
            this.lblHargatotal.TabIndex = 3;
            this.lblHargatotal.Text = "Rp";
            // 
            // txtuangdibayar
            // 
            this.txtuangdibayar.Location = new System.Drawing.Point(280, 318);
            this.txtuangdibayar.Name = "txtuangdibayar";
            this.txtuangdibayar.Size = new System.Drawing.Size(163, 22);
            this.txtuangdibayar.TabIndex = 4;
            // 
            // lblkembalian
            // 
            this.lblkembalian.AutoSize = true;
            this.lblkembalian.Location = new System.Drawing.Point(280, 343);
            this.lblkembalian.Name = "lblkembalian";
            this.lblkembalian.Size = new System.Drawing.Size(0, 16);
            this.lblkembalian.TabIndex = 5;
            // 
            // btnsimpantransaksi
            // 
            this.btnsimpantransaksi.Location = new System.Drawing.Point(513, 343);
            this.btnsimpantransaksi.Name = "btnsimpantransaksi";
            this.btnsimpantransaksi.Size = new System.Drawing.Size(96, 38);
            this.btnsimpantransaksi.TabIndex = 6;
            this.btnsimpantransaksi.Text = "Bayar";
            this.btnsimpantransaksi.UseVisualStyleBackColor = true;
            this.btnsimpantransaksi.Click += new System.EventHandler(this.btnsimpantransaksi_Click);
            // 
            // numjumlahproduct
            // 
            this.numjumlahproduct.Location = new System.Drawing.Point(118, 135);
            this.numjumlahproduct.Name = "numjumlahproduct";
            this.numjumlahproduct.Size = new System.Drawing.Size(120, 22);
            this.numjumlahproduct.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(118, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "Nama Product";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(280, 299);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "uang di terima";
            // 
            // transaksi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numjumlahproduct);
            this.Controls.Add(this.btnsimpantransaksi);
            this.Controls.Add(this.lblkembalian);
            this.Controls.Add(this.txtuangdibayar);
            this.Controls.Add(this.lblHargatotal);
            this.Controls.Add(this.dgvKeranjang);
            this.Controls.Add(this.btntambahkeranjang);
            this.Controls.Add(this.txtnamaproduct);
            this.Name = "transaksi";
            this.Text = "transaksi";
            this.Load += new System.EventHandler(this.transaksi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKeranjang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numjumlahproduct)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtnamaproduct;
        private System.Windows.Forms.Button btntambahkeranjang;
        private System.Windows.Forms.DataGridView dgvKeranjang;
        private System.Windows.Forms.Label lblHargatotal;
        private System.Windows.Forms.TextBox txtuangdibayar;
        private System.Windows.Forms.Label lblkembalian;
        private System.Windows.Forms.Button btnsimpantransaksi;
        private System.Windows.Forms.NumericUpDown numjumlahproduct;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}