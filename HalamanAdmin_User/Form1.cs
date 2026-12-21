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
            this.Hide();
        }
    }
}
