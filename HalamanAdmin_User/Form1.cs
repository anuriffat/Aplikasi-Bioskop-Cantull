using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HalamanAdmin_User
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            Application.Idle += TampilkanLagiKalauSemuaDitutup;
        }

        // Kalau halaman lain ditutup pakai X sampai tidak ada jendela yang tampil,
        // tutup sisa halaman yang tersembunyi lalu tampilkan lagi halaman awal
        private void TampilkanLagiKalauSemuaDitutup(object sender, EventArgs e)
        {
            if (this.IsDisposed || Application.OpenForms.Cast<Form>().Any(f => f.Visible))
            {
                return;
            }

            foreach (Form f in Application.OpenForms.Cast<Form>().Where(f => f != this).ToList())
            {
                f.Close();
            }
            this.Show();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            FormDaftarFilm.Form1 formUser = new FormDaftarFilm.Form1();
            formUser.Show();
            this.Hide();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            FormLogin.Form1 login = new FormLogin.Form1();
            login.ShowDialog();

            // Sembunyikan halaman awal hanya kalau ada halaman lain yang masih tampil,
            // supaya aplikasi tidak "hilang" saat jendela login/admin ditutup pakai X
            if (Application.OpenForms.Cast<Form>().Any(f => f != this && f.Visible))
            {
                this.Hide();
            }
        }
    }
}
