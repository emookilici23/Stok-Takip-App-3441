 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Stok_Takip_App_3441
{
    internal class kategorıIslem
    {
        public int kategorıID3441 { get; set; }
        public string kategorAd3441 { get; set; }


        public  kategorıIslem()
        {
            BŞbaglanti=new VeriTabaniBaglantisi();
            bağlantı = BŞbaglanti.baglan();
            komut = new SqlCommand();
            komut.Connection = bağlantı;
        }


        SqlConnection bağlantı;
        SqlCommand komut;
        VeriTabaniBaglantisi BŞbaglanti;
        public void KisiEkle()
        {
            komut.CommandText = "INSERT INTO kategoriler (kategori_adi) VALUES (@kad)";
            
            komut.Parameters.AddWithValue("@kad",kategorAd3441);
            komut.ExecuteNonQuery();
        }

        public void KisiSil()
        {
            komut.CommandText = "DELETE FROM kategoriler WHERE kategori_id=@kid";
            komut.Parameters.AddWithValue("@kid", kategorıID3441);
            komut.ExecuteNonQuery();
        }

        public void KisiGüncelle()
        {
            komut.CommandText = "UPDATE kategoriler SET kategori_adi=@kadd WHERE kategori_id=@kid";
            komut.Parameters.AddWithValue("@kid", kategorıID3441);
            komut.Parameters.AddWithValue("@kadd", kategorAd3441);
            komut.ExecuteNonQuery();
        }

        public DataTable KisiListele()
        {
            komut.CommandText = "SELECT * FROM kategoriler";
            SqlDataAdapter adaa=new SqlDataAdapter(komut);
            DataTable tablo=new DataTable();
            adaa.Fill(tablo);
            return tablo;

        }





    }
}
