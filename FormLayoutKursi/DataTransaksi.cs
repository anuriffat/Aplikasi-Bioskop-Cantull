using System;
using System.Collections.Generic;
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