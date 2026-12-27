using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Stok_Takip_App_3441
{
    internal class VeriTabaniBaglantisi
    {
        private static readonly string connectionString = @"Server=.\SQLEXPRESS01;Database=stok_takip;Trusted_Connection=True;TrustServerCertificate=True;";



        public SqlConnection baglan()
        {
            SqlConnection baglanti = new SqlConnection(connectionString);


            if (baglanti.State == System.Data.ConnectionState.Closed)
            {
                baglanti.Open();
            }
                    return
                baglanti;
        
        
        }
    }
}
