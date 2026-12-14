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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
         private string connect = "Data Source=LAPTOP-5IT2GKKE\\MSSQLSERVER02;Initial Catalog=\"DB_Distro X\";Integrated Security=True";

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connect))
            {
                if(string.IsNullOrWhiteSpace(txtUsername.Text)|| string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Isi terlebih dahulu username dan password yang akan di gunakan", "information messahe", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    try
                    {
                        conn.Open();
                        string password = SwcurityHelper.HashPassword(txtPassword.Text.Trim());
                        string selectacount = "select count (*) from Tbl_User where Username =@usern And Passwordhash =@pass";
                        using(SqlCommand cmd = new SqlCommand(selectacount, conn))
                        {
                            cmd.Parameters.AddWithValue("@usern", txtUsername.Text.Trim());
                            cmd.Parameters.AddWithValue("@pass", password);
                            int rowcount = (int)cmd.ExecuteScalar();
                            if (rowcount > 0)
                            {
                                string role = "select Role from Tbl_User Where Username =@usern And Passwordhash =@pass";
                                using (SqlCommand cmdrole = new SqlCommand(role, conn))
                                {
                                    cmdrole.Parameters.AddWithValue("@usern", txtUsername.Text.Trim());
                                    cmdrole.Parameters.AddWithValue("@pass", password);
                                    string userrole = cmdrole.ExecuteScalar() as string;
                                    if (userrole == "admin")
                                    {
                                        Form2 form = new Form2();
                                        form.Show();
                                        this.Hide();
                                    }
                                    else if (userrole == "kasir")
                                    {
                                        dasbord_kasir from = new dasbord_kasir();
                                        from.Show();
                                        this.Hide();
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex )
                    {

                        MessageBox.Show("Gagal memuat: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }



            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
