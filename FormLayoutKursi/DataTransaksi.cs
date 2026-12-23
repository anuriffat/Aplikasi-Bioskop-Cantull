using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormLayoutKursi
{
    // Cetakan objek untuk 1 data film
    public class FilmItem
    {
        public int IdFilm { get; set; }
        public string Judul { get; set; }
        public string Genre { get; set; }
        public decimal Harga { get; set; }
        public string PosterPath { get; set; }
    }

    // Poster disimpan di folder "Poster" di dalam proyek supaya ikut ke GitHub,
    // database cukup menyimpan nama filenya saja
    public static class FolderPoster
    {
        public static string Lokasi
        {
            get
            {
                // Naik dari folder exe (bin\Debug) sampai ketemu folder proyek (tempat PL.sln)
                DirectoryInfo folder = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                while (folder != null && !File.Exists(Path.Combine(folder.FullName, "PL.sln")))
                {
                    folder = folder.Parent;
                }

                string induk = folder != null ? folder.FullName : AppDomain.CurrentDomain.BaseDirectory;
                return Path.Combine(induk, "Poster");
            }
        }

        // Salin gambar yang dipilih ke folder Poster, lalu kembalikan nama filenya
        public static string Simpan(string sumber)
        {
            if (!File.Exists(sumber)) return sumber;

            Directory.CreateDirectory(Lokasi);
            string nama = Path.GetFileNameWithoutExtension(sumber);
            string ekstensi = Path.GetExtension(sumber);
            string namaFile = nama + ekstensi;

            // Kalau sudah ada gambar lain dengan nama sama, beri nomor di belakangnya
            for (int nomor = 2; ; nomor++)
            {
                string tujuan = Path.Combine(Lokasi, namaFile);
                if (!File.Exists(tujuan))
                {
                    File.Copy(sumber, tujuan);
                    return namaFile;
                }
                if (File.ReadAllBytes(tujuan).SequenceEqual(File.ReadAllBytes(sumber)))
                {
                    return namaFile;
                }
                namaFile = nama + " (" + nomor + ")" + ekstensi;
            }
        }

        // Cari file gambar dari isi kolom gambar_poster, hasilnya "" kalau tidak ketemu
        public static string Cari(string isi)
        {
            if (string.IsNullOrWhiteSpace(isi) || isi.IndexOfAny(Path.GetInvalidPathChars()) >= 0) return "";

            // Folder Poster didahulukan, data lama yang berisi alamat lengkap juga dicari di sini
            string diFolder = Path.Combine(Lokasi, Path.GetFileName(isi));
            if (File.Exists(diFolder)) return diFolder;

            return File.Exists(isi) ? isi : "";
        }
    }

    // Wadah bersama untuk membawa data antar-form
    public static class DataTransaksi
    {
        // Daftar film sementara (sebelum tersambung ke SQL Server)
        public static int IdAdminAktif = 1;

        public static List<FilmItem> DaftarFilm { get; set; } = new List<FilmItem>()
        {
            new FilmItem { IdFilm = 1, Judul = "Frozen II", Genre = "Animasi / Keluarga", Harga = 45000, PosterPath = "" },
            new FilmItem { IdFilm = 2, Judul = "Agak Laen", Genre = "Komedi", Harga = 50000, PosterPath = "" },
            new FilmItem { IdFilm = 3, Judul = "Dune: Part Two", Genre = "Sci-Fi / Action", Harga = 55000, PosterPath = "" }
        };

        // Data pesanan yang sedang aktif
        public static FilmItem FilmTerpilih { get; set; }
        public static string NamaPembeli { get; set; }
        public static string Studio { get; set; }
        public static string JamTayang { get; set; }
        public static List<string> KursiDipilih { get; set; } = new List<string>();

        public static List<string> kursiSudahTerjual { get; set; } = new List<string>();
    }
}