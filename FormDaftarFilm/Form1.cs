using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FormDetailPemesanan;

namespace FormDaftarFilm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            PictureBox picDipilih = sender as PictureBox;

            if (picDipilih != null && picDipilih.Tag != null)


            {
                string judulFilm = picDipilih.Tag.ToString();
                FormDetailPemesanan.Form1 formBeli = new FormDetailPemesanan.Form1(judulFilm);
                formBeli.Show();
                this.Hide();

                {
                    // Langsung buka form layout kursi / pemesanan
                    FormLayoutKursi.Form1 formKursi = new FormLayoutKursi.Form1();
                    formKursi.Show();
                    this.Hide();
                }
            }
        }

    }
}
