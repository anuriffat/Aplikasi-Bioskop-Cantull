using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.IO;

namespace FormLayoutKursi
{
    public partial class Form1 : Form
    {
        private string connString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_bioskop;Integrated Security=True;TrustServerCertificate=True";

        private Color warnaTersedia = Color.FromArgb(51, 65, 92); // Abu kebiruan (bawaan desain)
        private Color warnaDipilih = Color.Orange;                 // Oranye saat diklik user
        private Color warnaTerisi = Color.Crimson;                 // Merah jika sudah dibeli orang lain

        private List<string> kursiSudahTerjual = new List<string>();

        public Form1()
        {
            InitializeComponent();
            SiapkanHalamanKursi();
        }

        private void SiapkanHalamanKursi()
        {
            DataTransaksi.KursiDipilih.Clear();
            MuatKursiTerjualDariDatabase();

            cmbPembayaran.DropDownStyle = ComboBoxStyle.DropDownList; // hanya bisa dipilih, tidak bisa diketik
            cmbPembayaran.Items.Clear();
            cmbPembayaran.Items.AddRange(new string[] { "QRIS", "Transfer Bank", "Tunai (Cash)", "E-Wallet" });
            cmbPembayaran.SelectedIndex = 0;

            PasangEventKursi(this);
            UpdateRingkasan();
        }

        private void MuatKursiTerjualDariDatabase()
        {
            kursiSudahTerjual.Clear();
            string judul = DataTransaksi.FilmTerpilih != null ? DataTransaksi.FilmTerpilih.Judul : "";

            if (string.IsNullOrEmpty(judul)) return;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = @"SELECT dk.nomor_kursi 
                                 FROM detail_kursi dk
                                 INNER JOIN pemesanan p ON dk.id_pemesanan = p.id_pemesanan
                                 INNER JOIN jadwal j ON p.id_jadwal = j.id_jadwal
                                 INNER JOIN film f ON j.id_film = f.id_film
                                 WHERE f.judul_film = @judul AND j.jam_tayang = @jam AND j.studio = @studio
                                   AND j.tanggal_tayang = CAST(GETDATE() AS DATE)"; // kursi terjual dihitung per hari
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@judul", judul);
                    cmd.Parameters.AddWithValue("@jam", DataTransaksi.JamTayang ?? "13:00 WIB");
                    cmd.Parameters.AddWithValue("@studio", DataTransaksi.Studio ?? "Studio 1 (Reguler)");
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            kursiSudahTerjual.Add(reader["nomor_kursi"].ToString().Trim());
                        }
                    }
                }
            }
        }

        private void PasangEventKursi(Control induk)
        {
            foreach (Control c in induk.Controls)
            {
                if (c is Button btn && (btn.Text.StartsWith("A") || btn.Text.StartsWith("B") ||
                                        btn.Text.StartsWith("C") || btn.Text.StartsWith("D")) && btn.Text.Length <= 3)
                {
                    if (kursiSudahTerjual.Contains(btn.Text))
                    {
                        btn.BackColor = warnaTerisi;
                        btn.Enabled = false;
                    }
                    else
                    {
                        btn.BackColor = DataTransaksi.KursiDipilih.Contains(btn.Text) ? warnaDipilih : warnaTersedia;
                        btn.Click -= btnA1_Click; // supaya event tidak terpasang dua kali
                        btn.Click += btnA1_Click;
                    }
                }

                if (c.HasChildren)
                {
                    PasangEventKursi(c);
                }
            }
        }

        private void btnA1_Click(object sender, EventArgs e)
        {
            Button btnKursi = (Button)sender;
            string nomorKursi = btnKursi.Text;

            if (DataTransaksi.KursiDipilih.Contains(nomorKursi))
            {
                DataTransaksi.KursiDipilih.Remove(nomorKursi);
                btnKursi.BackColor = warnaTersedia;
            }
            else
            {
                DataTransaksi.KursiDipilih.Add(nomorKursi);
                btnKursi.BackColor = warnaDipilih;
            }

            UpdateRingkasan();
        }

        // Harga satu kursi: harga film, ditambah Rp 25.000 kalau studionya VIP
        private decimal HargaPerKursi()
        {
            decimal harga = DataTransaksi.FilmTerpilih != null ? DataTransaksi.FilmTerpilih.Harga : 45000;
            if (DataTransaksi.Studio != null && DataTransaksi.Studio.Contains("VIP")) harga += 25000;
            return harga;
        }

        private void UpdateRingkasan()
        {
            int jumlahTiket = DataTransaksi.KursiDipilih.Count;
            decimal hargaSatuan = HargaPerKursi();
            decimal totalHarga = jumlahTiket * hargaSatuan;

            DataTransaksi.KursiDipilih.Sort();

            lblKursi.Text = "Kursi: " + (jumlahTiket > 0 ? string.Join(", ", DataTransaksi.KursiDipilih) : "-");
            lblJumlahTiket.Text = jumlahTiket + " Tiket";
            lblTotal.Text = "Total: Rp " + totalHarga.ToString("N0");
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (DataTransaksi.KursiDipilih.Count == 0)
            {
                MessageBox.Show("Silakan pilih minimal 1 kursi terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cek sekali lagi ke database, siapa tahu kursinya baru saja dibeli dari komputer lain
            MuatKursiTerjualDariDatabase();
            List<string> bentrok = DataTransaksi.KursiDipilih.FindAll(k => kursiSudahTerjual.Contains(k));
            if (bentrok.Count > 0)
            {
                DataTransaksi.KursiDipilih.RemoveAll(k => bentrok.Contains(k));
                PasangEventKursi(this); // kursi yang bentrok jadi merah
                UpdateRingkasan();
                MessageBox.Show($"Kursi {string.Join(", ", bentrok)} baru saja terjual. Silakan pilih kursi lain.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string judul = DataTransaksi.FilmTerpilih != null ? DataTransaksi.FilmTerpilih.Judul : "-";
            decimal hargaSatuan = HargaPerKursi();
            int jumlahTiket = DataTransaksi.KursiDipilih.Count;
            decimal total = jumlahTiket * hargaSatuan;
            string daftarKursi = string.Join(", ", DataTransaksi.KursiDipilih);
            // Simpan dulu untuk struk, sebelum data dikosongkan dan form ditutup
            string namaPembeli = DataTransaksi.NamaPembeli;
            string metodeBayar = cmbPembayaran.Text;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // 1. Cari id_jadwal yang cocok dengan film, jam tayang & studio pilihan user
                string queryJadwal = @"SELECT TOP 1 j.id_jadwal
                                       FROM jadwal j
                                       INNER JOIN film f ON j.id_film = f.id_film
                                       WHERE f.judul_film = @judul AND j.jam_tayang = @jam AND j.studio = @studio
                                         AND j.tanggal_tayang = CAST(GETDATE() AS DATE)";
                // Kalau jadwalnya belum ada, buatkan dulu (jangan dititipkan ke jadwal film lain)
                string queryBuatJadwal = @"INSERT INTO jadwal (id_film, studio, tanggal_tayang, jam_tayang)
                                           OUTPUT INSERTED.id_jadwal
                                           SELECT TOP 1 id_film, @studio, CAST(GETDATE() AS DATE), @jam
                                           FROM film WHERE judul_film = @judul";
                object resJ;
                using (SqlCommand cmdJ = new SqlCommand(queryJadwal, conn))
                {
                    cmdJ.Parameters.AddWithValue("@judul", judul);
                    cmdJ.Parameters.AddWithValue("@jam", DataTransaksi.JamTayang ?? "13:00 WIB");
                    cmdJ.Parameters.AddWithValue("@studio", DataTransaksi.Studio ?? "Studio 1 (Reguler)");
                    resJ = cmdJ.ExecuteScalar();
                    if (resJ == null)
                    {
                        cmdJ.CommandText = queryBuatJadwal;
                        resJ = cmdJ.ExecuteScalar();
                    }
                }

                if (resJ == null)
                {
                    MessageBox.Show("Film ini sudah tidak ada di database, pesanan dibatalkan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int idJadwal = Convert.ToInt32(resJ);

                // 2. Simpan ke tabel pemesanan & ambil id_pemesanan yang baru dibuat
                string queryPesan = @"INSERT INTO pemesanan (id_jadwal, nama_pembeli, jumlah_tiket, tanggal_pemesanan, metode_bayar, total_harga) 
                                      OUTPUT INSERTED.id_pemesanan
                                      VALUES (@id_jadwal, @nama, @jumlah, GETDATE(), @metode, @total)";
                int idPemesananBaru;
                using (SqlCommand cmdP = new SqlCommand(queryPesan, conn))
                {
                    cmdP.Parameters.AddWithValue("@id_jadwal", idJadwal);
                    cmdP.Parameters.AddWithValue("@nama", DataTransaksi.NamaPembeli ?? "Umum");
                    cmdP.Parameters.AddWithValue("@jumlah", jumlahTiket);
                    cmdP.Parameters.AddWithValue("@metode", cmbPembayaran.Text);
                    cmdP.Parameters.AddWithValue("@total", total);
                    idPemesananBaru = Convert.ToInt32(cmdP.ExecuteScalar());
                }

                // 3. Simpan rincian setiap kursi ke tabel detail_kursi (relasi 1:N sesuai ERD)
                foreach (string nomorKursi in DataTransaksi.KursiDipilih)
                {
                    string queryKursi = "INSERT INTO detail_kursi (id_pemesanan, nomor_kursi) VALUES (@id_pemesanan, @kursi)";
                    using (SqlCommand cmdK = new SqlCommand(queryKursi, conn))

                    {
                        cmdK.Parameters.AddWithValue("@id_pemesanan", idPemesananBaru);
                        cmdK.Parameters.AddWithValue("@kursi", nomorKursi);
                        cmdK.ExecuteNonQuery();
                    }
                }
                string kursiStr = string.Join(", ", DataTransaksi.KursiDipilih);

                CetakTiketPDF(
                    idPemesananBaru,
                    DataTransaksi.NamaPembeli,
                    DataTransaksi.FilmTerpilih.Judul,
                    DataTransaksi.Studio,
                    DataTransaksi.JamTayang,
                    kursiStr,
                    DataTransaksi.KursiDipilih.Count,
                    total

                );
                DataTransaksi.KursiDipilih.Clear();
                DataTransaksi.NamaPembeli = "";

                // 2. Tutup FormDetailPemesanan yang masih sembunyi di background (jika ada)
                Form formDetail = null;
                Form formFilm = null;

                foreach (Form f in Application.OpenForms)
                {
                    if (f.GetType().Namespace == "FormDetailPemesanan")
                        formDetail = f;
                    else if (f.GetType().Namespace == "FormDaftarFilm")
                        formFilm = f;
                }

                if (formDetail != null) formDetail.Close();
                if (formFilm != null) formFilm.Show();

                // 3. Tutup FormLayoutKursi ini
                this.Close();

               
            }
        

        string struk = "=== STRUK PEMESANAN BIOSKOP CANTULL ===\n\n" +
                       $"Nama Pembeli : {namaPembeli}\n" +
                       $"Film         : {judul}\n" +
                       $"Studio & Jam : {DataTransaksi.Studio} | {DataTransaksi.JamTayang}\n" +
                       $"Kursi        : {daftarKursi}\n" +
                       $"Metode Bayar : {metodeBayar}\n" +
                       $"Total Bayar  : Rp {total:N0}\n\n" +
                       "Pembayaran Berhasil, Terima Kasih!";

        MessageBox.Show(struk, "Transaksi Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Kembali ke form utama (yang pertama dibuka) dan tutup form lainnya
            Form formUtama = Application.OpenForms[0];
            for (int i = Application.OpenForms.Count - 1; i > 0; i--)
            {
                Application.OpenForms[i].Close();
            }
            formUtama.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
{

}

private void button2_Click(object sender, EventArgs e)
{
    foreach (Form f in Application.OpenForms)
    {
        if (f.GetType().Namespace == "FormDetailPemesanan")
        {
            f.Show();
            break;
        }
    }
    this.Close();
}

// Tulis di tiket. Kalau teksnya kepanjangan, dilipat ke baris berikutnya. Hasilnya tinggi yang terpakai
private int TulisLipat(Graphics g, string teks, Font font, int x, int y)
{
    int tinggi = (int)Math.Ceiling(g.MeasureString(teks, font, 300).Height);
    g.DrawString(teks, font, Brushes.Black, new RectangleF(x, y, 300, tinggi));
    return tinggi;
}

private void CetakTiketPDF(int idPemesanan, string namaPembeli, string judulFilm, string studio, string jamTayang, string daftarKursi, int jumlahTiket, decimal totalHarga)
{
    try
    {
        PrintDocument pd = new PrintDocument();
        pd.DocumentName = $"Tiket_Bioskop_Cantull_{idPemesanan}";
        pd.DefaultPageSettings.PaperSize = new PaperSize("Tiket", 350, 560);

        pd.PrintPage += (sender, e) =>
        {
            Graphics g = e.Graphics;
            Font fontJudul = new Font("Segoe UI", 14, FontStyle.Bold);
            Font fontSub = new Font("Segoe UI", 9, FontStyle.Bold);
            Font fontIsi = new Font("Consolas", 9, FontStyle.Regular);
            Font fontTotal = new Font("Consolas", 10, FontStyle.Bold);

            Brush brushHitam = Brushes.Black;
            Brush brushAbu = Brushes.Gray;

            int y = 25;
            int left = 25;

            g.DrawString("BIOSKOP CANTULL", fontJudul, brushHitam, left + 55, y); y += 26;
            g.DrawString("Official Movie E-Ticket", fontSub, brushAbu, left + 75, y); y += 25;
            g.DrawString("----------------------------------------", fontIsi, brushHitam, left, y); y += 20;

            g.DrawString($"ID Tiket   : #{idPemesanan}", fontIsi, brushHitam, left, y); y += 18;
            g.DrawString($"Tanggal    : {DateTime.Now:dd/MM/yyyy HH:mm}", fontIsi, brushHitam, left, y); y += 18;
            y += TulisLipat(g, $"Pembeli    : {namaPembeli}", fontIsi, left, y) + 7;

            g.DrawString("----------------------------------------", fontIsi, brushHitam, left, y); y += 20;

            y += TulisLipat(g, $"FILM       : {judulFilm}", fontTotal, left, y) + 3;
            g.DrawString($"Studio     : {studio}", fontIsi, brushHitam, left, y); y += 18;
            g.DrawString($"Jam Tayang : {jamTayang}", fontIsi, brushHitam, left, y); y += 18;
            // Daftar kursi dipecah 6 per baris supaya tidak terpotong di kertas tiket
            string[] kursi = daftarKursi.Split(new[] { ", " }, StringSplitOptions.None);
            for (int i = 0; i < kursi.Length; i += 6)
            {
                string awalan = i == 0 ? "Kursi      : " : "             ";
                string baris = string.Join(", ", kursi, i, Math.Min(6, kursi.Length - i));
                if (i + 6 < kursi.Length) baris += ",";
                g.DrawString(awalan + baris, fontTotal, brushHitam, left, y); y += 18;
            }
            g.DrawString($"Jml Tiket  : {jumlahTiket} Tiket", fontIsi, brushHitam, left, y); y += 22;

            g.DrawString("----------------------------------------", fontIsi, brushHitam, left, y); y += 20;

            g.DrawString($"TOTAL BAYAR: Rp {totalHarga:N0}", fontTotal, brushHitam, left, y); y += 30;

            g.DrawString("Tunjukkan tiket ini kepada petugas", fontIsi, brushAbu, left + 12, y); y += 16;
            g.DrawString("saat memasuki pintu studio.", fontIsi, brushAbu, left + 35, y); y += 22;
            g.DrawString("===== SELAMAT MENONTON =====", fontSub, brushHitam, left + 35, y);
        };

        // Tampilkan jendela Preview Tiket agar user bisa langsung lihat & simpan sebagai PDF
        PrintPreviewDialog preview = new PrintPreviewDialog();
        preview.Document = pd;
        preview.Width = 500;
        preview.Height = 650;
        preview.StartPosition = FormStartPosition.CenterScreen;
        preview.ShowDialog();
    }
    catch (Exception ex)
    {
        MessageBox.Show("Gagal membuka pratinjau tiket: " + ex.Message, "Error PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
    }
    }
    
