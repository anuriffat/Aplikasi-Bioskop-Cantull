using FormDetailPemesanan;
using FormLayoutKursi;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PL
{
    public partial class Form1 : Form
    {
        private int idFilmTerpilih = 0;
        private string judulTerpilih = ""; // judul asli film yang diklik, untuk konfirmasi hapus

        public Form1()
        {
            InitializeComponent();
            txtJudul.MaxLength = 100; // sesuai panjang kolom di database
            txtGenre.MaxLength = 50;
            txtGambar.ReadOnly = true; // gambar dipilih lewat tombol Cari File
            dataGridView1.ReadOnly = true; // tabel hanya untuk dilihat dan diklik
            dataGridView1.AllowUserToDeleteRows = false;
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

                        // Harga dimasukkan sebagai angka supaya urutannya benar saat kolom diklik
                        dataGridView1.Rows.Add(id, judul, genre, (long)harga, poster);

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
            judulTerpilih = "";
            txtJudul.Focus();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                int.TryParse(row.Cells[0].Value?.ToString(), out idFilmTerpilih);
                txtJudul.Text = row.Cells[1].Value?.ToString() ?? "";
                judulTerpilih = txtJudul.Text;
                txtGenre.Text = row.Cells[2].Value?.ToString() ?? "";
                txtHarga.Text = row.Cells[3].Value?.ToString() ?? "";
                // Kosongkan kotak gambar supaya gambar film sebelumnya tidak ikut terbawa
                txtGambar.Text = "";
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
                    if (!GambarBisaDibaca(ofd.FileName))
                    {
                        MessageBox.Show("File ini tidak bisa dibaca sebagai gambar JPG/PNG. Pilih gambar lain.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    txtGambar.Text = ofd.FileName;
                }
            }
        }

        // Memastikan isinya benar-benar gambar (kadang file WebP diberi nama .jpg)
        private bool GambarBisaDibaca(string file)
        {
            try
            {
                using (Image.FromFile(file)) { return true; }
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Judul harus huruf Latin (huruf lain berubah jadi "?" di database) dan tidak boleh kembar,
        // karena jadwal dan kursi dicari berdasarkan judul
        private bool JudulBisaDipakai(string judul, int kecualiId)
        {
            Encoding latin = Encoding.GetEncoding(1252);
            if (latin.GetString(latin.GetBytes(judul)) != judul)
            {
                MessageBox.Show("Judul hanya boleh memakai huruf Latin.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM film WHERE judul_film = @judul AND id_film <> @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@judul", judul);
                    cmd.Parameters.AddWithValue("@id", kecualiId);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Film dengan judul itu sudah ada.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }
            return true;
        }

        // Terima 45000, 45.000 atau 45.000,00 dan tolak minus, nol, serta format lain
        private bool BacaHarga(string teks, out decimal harga)
        {
            harga = 0;
            Match cocok = Regex.Match(teks.Trim(), @"^(\d{1,3}([.,]\d{3})+|\d+)([.,]00)?$");
            if (!cocok.Success) return false;

            string angka = cocok.Groups[1].Value.Replace(".", "").Replace(",", "");
            // Dibatasi 1.000.000 supaya total banyak kursi tetap muat di database
            return decimal.TryParse(angka, out harga) && harga > 0 && harga <= 1000000;
        }

        private void btnTambahFilm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtJudul.Text) || string.IsNullOrWhiteSpace(txtHarga.Text))
            {
                MessageBox.Show("Judul Film dan Harga Tiket wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!BacaHarga(txtHarga.Text, out decimal hargaTiket))
            {
                MessageBox.Show("Harga Tiket harus angka 1 sampai 1.000.000, contoh: 45000 atau 45.000", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!JudulBisaDipakai(txtJudul.Text.Trim(), 0)) return;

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
                    cmd.Parameters.AddWithValue("@poster", FolderPoster.Simpan(txtGambar.Text.Trim()));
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

            if (string.IsNullOrWhiteSpace(txtJudul.Text))
            {
                MessageBox.Show("Judul Film tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!BacaHarga(txtHarga.Text, out decimal hargaBaru))
            {
                MessageBox.Show("Harga Tiket harus angka 1 sampai 1.000.000, contoh: 45000 atau 45.000", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Dicek hanya kalau judulnya diganti
            if (txtJudul.Text.Trim() != judulTerpilih && !JudulBisaDipakai(txtJudul.Text.Trim(), idFilmTerpilih)) return;

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                // Poster hanya diganti kalau memilih gambar baru, kalau kosong poster lama dipertahankan
                string query = "UPDATE film SET judul_film = @judul, genre = @genre, harga_tiket = @harga, gambar_poster = CASE WHEN @poster = '' THEN gambar_poster ELSE @poster END WHERE id_film = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idFilmTerpilih);
                    cmd.Parameters.AddWithValue("@judul", txtJudul.Text.Trim());
                    cmd.Parameters.AddWithValue("@genre", txtGenre.Text.Trim());
                    cmd.Parameters.AddWithValue("@harga", hargaBaru);
                    cmd.Parameters.AddWithValue("@poster", FolderPoster.Simpan(txtGambar.Text.Trim()));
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

            // Hitung dulu pesanan film ini supaya admin tahu apa saja yang ikut terhapus
            int jumlahPesanan;
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM pemesanan p INNER JOIN jadwal j ON p.id_jadwal = j.id_jadwal WHERE j.id_film = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idFilmTerpilih);
                    jumlahPesanan = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            string pesan = $"Yakin ingin menghapus film '{judulTerpilih}'?";
            if (jumlahPesanan > 0)
            {
                pesan += $"\n\n{jumlahPesanan} pesanan tiket film ini juga akan ikut terhapus.";
            }

            if (MessageBox.Show(pesan, "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
                    -- nomor diulang dari 1, hanya kalau tabelnya sudah pernah diisi
                    IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('detail_kursi') AND last_value IS NOT NULL)
                        DBCC CHECKIDENT ('detail_kursi', RESEED, 0);
                    IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('pemesanan') AND last_value IS NOT NULL)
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