using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Stok_Takip_App_3441
{
    internal class yetkılerIslem
    { 
        public int yetkiID3441 {  get; set; }
        public string yetkiAdi3441 {  get; set; }
        public string aciklamaa3441 {  get; set; }


        SqlConnection bağlantı;
        SqlCommand komut;
        VeriTabaniBaglantisi BŞbaglanti;


        public yetkılerIslem()
        {
            BŞbaglanti = new VeriTabaniBaglantisi();
            bağlantı= BŞbaglanti.baglan();
            komut = new SqlCommand();
            komut.Connection = bağlantı;
        }




        public void YetkiEkle()
        {
            komut.CommandText = "INSERT INTO yetkiler (yetki_adi,aciklama) VALUES (@yetki_adi,@aciklama)";
            komut.Parameters.AddWithValue("@yetki_adi",yetkiAdi3441);
            komut.Parameters.AddWithValue("@aciklama",aciklamaa3441);
            komut.ExecuteNonQuery();
        }

        public void YetkiSil()
        {
            komut.CommandText = "DELETE FROM yetkiler WHERE yetki_id=@yetki_idb";
            komut.Parameters.AddWithValue("@yetki_idb",yetkiID3441);
            komut.ExecuteNonQuery();
        }
        public void YetkiGüncelle()
        {
            komut.CommandText = "UPDATE yetkiler SET yetki_adi=@yetki_adi,aciklama=@aciklama WHERE yetki_id=@yetki_idb";
            komut.Parameters.AddWithValue("@yetki_idb", yetkiID3441);
            komut.Parameters.AddWithValue("@yetki_adi", yetkiAdi3441);
            komut.Parameters.AddWithValue("@aciklama", aciklamaa3441);
        }

        public DataTable YetkiListele()
        {
            komut.CommandText = "SELECT * FROM yetkiler";
            DataTable be =new DataTable();
            SqlDataAdapter r =new SqlDataAdapter(komut);
            r.Fill(be);
            return be;
        }
    
    
    
    
    
    
    
    
    
    
    
    }

}
