using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormDetailPemesanan
{
    public partial class Form1 : Form
    {
        private string judulFilmDipilih;
        public Form1()
        {
            InitializeComponent();
        }
        public Form1(string judulFilm)
        {
            InitializeComponent();
            this.judulFilmDipilih = judulFilm;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
