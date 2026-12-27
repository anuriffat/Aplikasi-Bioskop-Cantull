using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HalamanAdmin_User
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Kalau ada error tak terduga (misalnya SQL Server belum menyala), tampilkan pesan saja
            Application.ThreadException += (sender, e) =>
                MessageBox.Show("Terjadi kesalahan:\n" + e.Exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.Run(new Form1());
        }
    }
}
