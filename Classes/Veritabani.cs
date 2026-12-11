using System.Data.SqlClient;

namespace İnsankaynaklarıotomasyon.Classes
{
    public class Veritabani
    {
        public static SqlConnection Baglanti = new SqlConnection(
            @"Data Source=.\SQLEXPRESS;Initial Catalog=InsanKaynaklariDb;Integrated Security=True;TrustServerCertificate=True"
        );
    }
}