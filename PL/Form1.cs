using FormDetailPemesanan;
using FormLayoutKursi;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PL
{
    public partial class Form1 : Form
    {
        private int idFilmTerpilih = 0;

        public Form1()
        {
            InitializeComponent();
            MuatDataFilm();
        }

        private void MuatDataFilm()
        {
            dataGridView1.Rows.Clear();
            DataTransaksi.DaftarFilm.Clear();

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "SELECT id_film, judul_film, genre, harga_tiket, gambar_poster FROM film ORDER BY id_film ASC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id_film"]);
                        string judul = reader["judul_film"].ToString();
                        string genre = reader["genre"].ToString();
                        decimal harga = Convert.ToDecimal(reader["harga_tiket"]);
                        string poster = reader["gambar_poster"]?.ToString() ?? "";

                        dataGridView1.Rows.Add(id, judul, genre, harga.ToString("0"), poster);

                        DataTransaksi.DaftarFilm.Add(new FilmItem
                        {
                            Judul = judul,
                            Genre = genre,
                            Harga = harga,
                            PosterPath = poster
                        });
                    }
                }
            }

            BersihkanInput();
        }

        private void BersihkanInput()
        {
            txtJudul.Clear();
            txtGenre.Clear();
            txtHarga.Clear();
            txtGambar.Text = "";
            idFilmTerpilih = 0;
            txtJudul.Focus();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                int.TryParse(row.Cells[0].Value?.ToString(), out idFilmTerpilih);
                txtJudul.Text = row.Cells[1].Value?.ToString() ?? "";
                txtGenre.Text = row.Cells[2].Value?.ToString() ?? "";
                txtHarga.Text = row.Cells[3].Value?.ToString() ?? "";
                if (row.Cells.Count > 4)
                {
                    txtGambar.Text = row.Cells[4].Value?.ToString() ?? "";
                }
            }
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "File Gambar (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                ofd.Title = "Pilih Gambar Poster Film";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtGambar.Text = ofd.FileName;
                }
            }
        }

        private void btnTambahFilm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtJudul.Text) || string.IsNullOrWhiteSpace(txtHarga.Text))
            {
                MessageBox.Show("Judul Film dan Harga Tiket wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtHarga.Text.Replace(".", "").Replace(",", ""), out decimal hargaTiket))
            {
                MessageBox.Show("Harga Tiket harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                // 1. Simpan ke tabel film & ambil id_film yang baru terbentuk
                string queryFilm = @"INSERT INTO film (id_admin, judul_film, genre, harga_tiket, gambar_poster) 
                                     OUTPUT INSERTED.id_film
                                     VALUES (@id_admin, @judul, @genre, @harga, @poster)";
                int idFilmBaru;
                using (SqlCommand cmd = new SqlCommand(queryFilm, conn))
                {
                    cmd.Parameters.AddWithValue("@id_admin", DataTransaksi.IdAdminAktif > 0 ? DataTransaksi.IdAdminAktif : 1);
                    cmd.Parameters.AddWithValue("@judul", txtJudul.Text.Trim());
                    cmd.Parameters.AddWithValue("@genre", txtGenre.Text.Trim());
                    cmd.Parameters.AddWithValue("@harga", hargaTiket);
                    cmd.Parameters.AddWithValue("@poster", txtGambar.Text.Trim());
                    idFilmBaru = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 2. Otomatis buatkan jadwal tayang default di tabel jadwal (sesuai ERD)
                string[] daftarJam = { "13:00 WIB", "16:30 WIB", "19:15 WIB", "21:30 WIB" };
                foreach (string jam in daftarJam)
                {
                    string queryJadwal = @"INSERT INTO jadwal (id_film, studio, tanggal_tayang, jam_tayang) 
                                           VALUES (@id_film, 'Studio 1 (Reguler)', CAST(GETDATE() AS DATE), @jam)";
                    using (SqlCommand cmdJ = new SqlCommand(queryJadwal, conn))
                    {
                        cmdJ.Parameters.AddWithValue("@id_film", idFilmBaru);
                        cmdJ.Parameters.AddWithValue("@jam", jam);
                        cmdJ.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show("Film dan jadwal tayang berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MuatDataFilm();
        }

        private void btnUbahData_Click(object sender, EventArgs e)
        {
            if (idFilmTerpilih <= 0)
            {
                MessageBox.Show("Klik baris film pada tabel di sebelah kanan terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtHarga.Text.Replace(".", "").Replace(",", ""), out decimal hargaBaru))
            {
                MessageBox.Show("Harga Tiket harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "UPDATE film SET judul_film = @judul, genre = @genre, harga_tiket = @harga, gambar_poster = @poster WHERE id_film = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idFilmTerpilih);
                    cmd.Parameters.AddWithValue("@judul", txtJudul.Text.Trim());
                    cmd.Parameters.AddWithValue("@genre", txtGenre.Text.Trim());
                    cmd.Parameters.AddWithValue("@harga", hargaBaru);
                    cmd.Parameters.AddWithValue("@poster", lblGambarPoster.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Data film berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MuatDataFilm();
        }

        private void btnHapusFile_Click(object sender, EventArgs e)
        {
            if (idFilmTerpilih <= 0)
            {
                MessageBox.Show("Pilih film di tabel yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Yakin ingin menghapus film '{txtJudul.Text}'?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM film WHERE id_film = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idFilmTerpilih);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Film berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MuatDataFilm();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Anda yakin mau keluar?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Restart();
            }
        }

        private void btnResetKursi_Click(object sender, EventArgs e)
        {
            DialogResult konfirmasi = MessageBox.Show(
        "Apakah Anda yakin ingin mereset semua kursi yang sudah dipesan?\n\nSemua riwayat transaksi akan dihapus dari database.",
        "Konfirmasi Reset Kursi (Admin)",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);

            if (konfirmasi == DialogResult.Yes)
            {
                try
                {
                    string connString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_bioskop;Integrated Security=True;TrustServerCertificate=True";
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        conn.Open();

                        // Hapus dari tabel anak (detail_kursi) lalu tabel induk (pemesanan)
                        string queryReset = @"
                    DELETE FROM detail_kursi;
                    DELETE FROM pemesanan;
                    DBCC CHECKIDENT ('detail_kursi', RESEED, 0);
                    DBCC CHECKIDENT ('pemesanan', RESEED, 0);";

                        using (SqlCommand cmd = new SqlCommand(queryReset, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Berhasil! Semua kursi kini kembali kosong dan tersedia.", "Sukses",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal mereset data: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}