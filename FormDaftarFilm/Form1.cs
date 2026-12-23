using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using FormDetailPemesanan;
using FormLayoutKursi;

namespace FormDaftarFilm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            TampilkanDaftarFilm();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TampilkanDaftarFilm();
        }

        private void MuatFilmDariDatabase()
        {
            DataTransaksi.DaftarFilm.Clear();

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                // Sudah disesuaikan ke tabel 'film' dan kolom 'gambar_poster'
                string query = "SELECT judul_film, genre, harga_tiket, gambar_poster FROM film ORDER BY id_film ASC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DataTransaksi.DaftarFilm.Add(new FilmItem
                        {
                            Judul = reader["judul_film"].ToString(),
                            Genre = reader["genre"].ToString(),
                            Harga = Convert.ToDecimal(reader["harga_tiket"]),
                            PosterPath = reader["gambar_poster"]?.ToString() ?? ""
                        });
                    }
                }
            }
        }

        private void TampilkanDaftarFilm()
        {
            MuatFilmDariDatabase();
            flowLayoutPanelFilm.Controls.Clear();

            foreach (var film in DataTransaksi.DaftarFilm)
            {
                Panel kartu = new Panel
                {
                    Width = 180,
                    Height = 290,
                    BackColor = Color.FromArgb(24, 32, 48),
                    Margin = new Padding(15),
                    Cursor = Cursors.Hand
                };

                PictureBox picPoster = new PictureBox
                {
                    Width = 160,
                    Height = 200,
                    Location = new Point(10, 10),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.DimGray,
                    Cursor = Cursors.Hand
                };

                string filePoster = FolderPoster.Cari(film.PosterPath);
                if (filePoster != "")
                {
                    picPoster.Image = Image.FromFile(filePoster);
                }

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

                EventHandler aksiPilihFilm = (s, ev) =>
                {
                    DataTransaksi.FilmTerpilih = film;
                    FormDetailPemesanan.Form1 formDetail = new FormDetailPemesanan.Form1();
                    formDetail.Show();
                    this.Hide();
                };

                kartu.Click += aksiPilihFilm;
                picPoster.Click += aksiPilihFilm;
                lblJudul.Click += aksiPilihFilm;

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