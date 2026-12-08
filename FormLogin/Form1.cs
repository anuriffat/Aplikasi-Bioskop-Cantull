using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace FormLogin
{
    public partial class Form1 : Form
    {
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

            if (user == "admin" && pass == "12345")
                
                {
                MessageBox.Show("Login Admin Berhasil!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Form1 formAdmin = new Form1();
                formAdmin.Show();
                this.Hide();
            }

            else
            {
                MessageBox.Show("Username atau Password salah!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
