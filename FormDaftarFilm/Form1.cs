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
                    Width = 200,
                    Height = 325,
                    BackColor = Color.FromArgb(26, 34, 52),
                    Margin = new Padding(12),
                    Cursor = Cursors.Hand
                };

                PictureBox picPoster = new PictureBox
                {
                    Width = 180,
                    Height = 230,
                    Location = new Point(10, 10),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.DimGray,
                    Cursor = Cursors.Hand
                };

                string filePoster = FolderPoster.Cari(film.PosterPath);
                if (filePoster != "")
                {
                    // Kalau file gambarnya rusak, kotaknya dibiarkan abu-abu dan aplikasi tetap jalan
                    try { picPoster.Image = Image.FromFile(filePoster); }
                    catch (Exception) { picPoster.Image = null; }
                }

                Label lblJudul = new Label
                {
                    Text = film.Judul,
                    UseMnemonic = false, // supaya tanda & di judul tetap tampil
                    AutoEllipsis = true, // judul yang lebih dari dua baris diberi "..."
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Location = new Point(10, 246),
                    Size = new Size(180, 44),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                // Harga punya label sendiri supaya tidak terdorong hilang oleh judul yang panjang
                Label lblHarga = new Label
                {
                    Text = $"Rp {film.Harga:N0}",
                    ForeColor = Color.White,
                    Font = lblJudul.Font,
                    Location = new Point(10, 294),
                    Size = new Size(180, 24),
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
                lblHarga.Click += aksiPilihFilm;

                kartu.Controls.Add(picPoster);
                kartu.Controls.Add(lblJudul);
                kartu.Controls.Add(lblHarga);
                flowLayoutPanelFilm.Controls.Add(kartu);
            }
        }

        private void lblGambarPoster_Click(object sender, EventArgs e)
        {

        }
    }
}