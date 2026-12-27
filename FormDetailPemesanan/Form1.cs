using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FormLayoutKursi;

namespace FormDetailPemesanan
{ 
public partial class Form1 : Form
{
    private string judulFilmDipilih;
    public Form1()
    {
        InitializeComponent();
        IsiPilihanAwal();
    }

    public Form1(string judulFilm)
    {
        InitializeComponent();
        this.judulFilmDipilih = judulFilm;
        IsiPilihanAwal();
    }

    private void IsiPilihanAwal()
    {
        // Pilihan hanya bisa dipilih, tidak bisa diketik. Nama dibatasi sesuai kolom database
        comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox1.FlatStyle = comboBox2.FlatStyle = comboBox3.FlatStyle = FlatStyle.Flat; // supaya warna gelapnya tetap
        textBox1.MaxLength = 100;

        // 1. Masukkan semua judul film dari DataTransaksi ke ComboBox Film
        comboBox1.Items.Clear();
        foreach (var film in DataTransaksi.DaftarFilm)
        {
            comboBox1.Items.Add(film.Judul);
        }

        // Otomatis pilih judul film yang tadi diklik user di halaman sebelumnya
        if (DataTransaksi.FilmTerpilih != null)
        {
            comboBox1.SelectedItem = DataTransaksi.FilmTerpilih.Judul;
        }
        else if (!string.IsNullOrEmpty(judulFilmDipilih))
        {
            comboBox1.SelectedItem = judulFilmDipilih;
        }

        // 2. Isi pilihan Studio sementara
        comboBox2.Items.Clear();
        comboBox2.Items.AddRange(new string[] { "Studio 1 (Reguler)", "Studio 2 (Reguler)", "Studio 3 (VIP)" });
        comboBox2.SelectedIndex = 0;

        // 3. Isi pilihan Jam Tayang sementara
        comboBox3.Items.Clear();
        comboBox3.Items.AddRange(new string[] { "13:00 WIB", "16:30 WIB", "19:15 WIB", "21:30 WIB" });
        comboBox3.SelectedIndex = 0;
    }

    private void Form1_Load(object sender, EventArgs e)
    {
    }


        private void btnSimpan_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Nama Pembeli wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null || comboBox3.SelectedItem == null)
            {
                MessageBox.Show("Pastikan Film, Studio, dan Jam sudah dipilih!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Simpan pilihan user ke wadah DataTransaksi agar terbawa ke Form Layout Kursi
            DataTransaksi.NamaPembeli = textBox1.Text.Trim();
            DataTransaksi.Studio = comboBox2.SelectedItem.ToString();
            DataTransaksi.JamTayang = comboBox3.SelectedItem.ToString();

            // Pastikan FilmTerpilih sesuai dengan pilihan terakhir di ComboBox Film
            string judulDipilih = comboBox1.SelectedItem.ToString();
            DataTransaksi.FilmTerpilih = DataTransaksi.DaftarFilm.Find(f => f.Judul == judulDipilih);

            // Pindah ke Form Layout Kursi
            FormLayoutKursi.Form1 formKursi = new FormLayoutKursi.Form1();
            formKursi.Show();
            this.Hide();
        }

        private void btnkembali_Click(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f.GetType().Namespace == "FormDaftarFilm")
                {
                    f.Show();
                    break;
                }
            }
            this.Close();
        }
    }
}

