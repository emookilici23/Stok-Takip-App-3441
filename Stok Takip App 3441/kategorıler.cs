using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Stok_Takip_App_3441
{
    internal class kategorıler
    {
        public int kategorıID3441 { get; set; }
        public string kategorAd3441 { get; set; }


        public void  kategoriler()
        {
            //Yapıcı VT, YOK OLMAZ
        }


        SqlConnection bağlantı;
        SqlCommand komut;
        public void KisiEkle()
        {
            komut.CommandText = "INSERT INTO (kategori_id,kategori_adi) VALUES (@kid,@kad)";
            komut.Parameters.AddWithValue("kid",kategorıID3441);
            komut.Parameters.AddWithValue("kad",kategorAd3441);
            komut.ExecuteNonQuery();
        }

        public void KisiSil()
        {
            komut.CommandText = "DELETE FROM kategorıler WHERE kategori_id=@kid";
            komut.Parameters.AddWithValue("kid", kategorıID3441);
            komut.ExecuteNonQuery();
        }

        public void KisiGüncelle()
        {
            komut.CommandText = "UPDATE kategorıler SET kategori_adi=@kadd WHERE kategori_id=@kid";
            komut.Parameters.AddWithValue("kid", kategorıID3441);


            komut.Parameters.AddWithValue("kadd", kategorAd3441);
            komut.ExecuteNonQuery();
        }

        public DataTable KisiListele()
        {
            komut.CommandText = "SELECT * FROM kategorıler";
            SqlDataAdapter adaa=new SqlDataAdapter(komut);
            DataTable tablo=new DataTable();
            adaa.Fill(tablo);
            return tablo;

        }





    }
}
