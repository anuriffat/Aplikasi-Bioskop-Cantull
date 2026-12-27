using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using FormLayoutKursi;

namespace FormLogin
{
    public partial class Form1 : Form
    {
        private string connString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_bioskop;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkSelect.Checked;
        }

        private void btnLOGINADMIN_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Username dan Password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                // COLLATE ..._CS_AS membuat password membedakan huruf besar dan kecil
                string query = "SELECT id_admin FROM admin WHERE username = @user AND password = @pass COLLATE Latin1_General_CS_AS";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@pass", pass);
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        DataTransaksi.IdAdminAktif = Convert.ToInt32(result);
                        MessageBox.Show("Login Admin Berhasil!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        PL.Form1 formAdmin = new PL.Form1();
                        this.Hide();
                        formAdmin.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Username atau Password salah!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnMasukTnpaLogin_Click(object sender, EventArgs e)
        {
            FormDaftarFilm.Form1 halamanFilm = new FormDaftarFilm.Form1();
            halamanFilm.Show();
            this.Hide();
        }
    }
}