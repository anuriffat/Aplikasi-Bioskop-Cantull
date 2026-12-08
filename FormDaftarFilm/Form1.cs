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
            TampilkanDaftarFilm();
        }

        // Event saat FormDaftarFilm pertama kali terbuka
        private void Form1_Load(object sender, EventArgs e)
        {
            TampilkanDaftarFilm();
        }

        private void TampilkanDaftarFilm()
        {
            // Ganti 'flowLayoutPanel1' sesuai nama panel besar di desain kalian
            flowLayoutPanelFilm.Controls.Clear();

            foreach (var film in DataTransaksi.DaftarFilm)
            {
                // 1. Buat kartu pembungkus untuk tiap film
                Panel kartu = new Panel
                {
                    Width = 180,
                    Height = 290,
                    BackColor = Color.FromArgb(24, 32, 48),
                    Margin = new Padding(15),
                    Cursor = Cursors.Hand
                };

                // 2. Buat kotak gambar poster
                PictureBox picPoster = new PictureBox
                {
                    Width = 160,
                    Height = 200,
                    Location = new Point(10, 10),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.DimGray,
                    Cursor = Cursors.Hand
                };

                // Jika file gambar poster ada, muat gambarnya
                if (!string.IsNullOrEmpty(film.PosterPath) && System.IO.File.Exists(film.PosterPath))
                {
                    picPoster.Image = Image.FromFile(film.PosterPath);
                }

                // 3. Buat label judul & harga film
                Label lblJudul = new Label
                {
                    Text = $"{film.Judul}\nRp {film.Harga:N0}",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Location = new Point(10, 220),
                    Size = new Size(160, 55),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                // 4. Logika saat kartu, poster, atau judul diklik
                EventHandler aksiPilihFilm = (s, ev) =>
                {
                    // Simpan film yang diklik ke wadah bersama
                    DataTransaksi.FilmTerpilih = film;

                    // Pindah ke Form Detail Pemesanan
                    FormDetailPemesanan.Form1 formDetail = new FormDetailPemesanan.Form1();
                    formDetail.Show();
                    this.Hide();
                };

                kartu.Click += aksiPilihFilm;
                picPoster.Click += aksiPilihFilm;
                lblJudul.Click += aksiPilihFilm;

                // Gabungkan poster dan label ke dalam kartu, lalu masukkan ke layar utama
                kartu.Controls.Add(picPoster);
                kartu.Controls.Add(lblJudul);
                flowLayoutPanelFilm.Controls.Add(kartu);
            }
        }

        private void lblGambarPoster_Click(object sender, EventArgs e)
        {

        }
    }
}
