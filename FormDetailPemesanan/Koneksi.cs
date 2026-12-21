using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormDetailPemesanan
{
    public class Koneksi
    {
        private static string connString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_bioskop;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connString);
        }
        }
}
