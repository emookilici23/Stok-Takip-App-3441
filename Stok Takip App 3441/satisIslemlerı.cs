using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stok_Takip_App_3441
{
    internal class satisIslemlerı
    {
        public int satisID3441 { get; set; }
        public int MüsterıID3441 { get; set; }
        public int PersonelID3441 { get; set; }
        public string adres3441 { get; set; }
        public string satisTarih3441 { get; set; }
        public string not3441 { get; set; }


        SqlConnection bağ;
        SqlCommand kom;
        VeriTabaniBaglantisi BŞbaglanti;

        public satisIslemlerı()
        {
            BŞbaglanti = new VeriTabaniBaglantisi();
            bağ = BŞbaglanti.baglan();
            kom = new SqlCommand();
            kom.Connection = bağ;
        }


        public void SatisEkle()
        {
            object notParam = string.IsNullOrWhiteSpace(not3441) ? (object)DBNull.Value : not3441.Trim();

            kom.CommandText = "INSERT INTO satislar (musteri_id,personel_id,satis_tarihi,[not]) VALUES (@musteri_id,@personel_id,@satis_tarihi,@not)";
            kom.Parameters.AddWithValue("@musteri_id", MüsterıID3441);
            kom.Parameters.AddWithValue("@personel_id", PersonelID3441);
            kom.Parameters.AddWithValue("@satis_tarihi",satisTarih3441);
            kom.Parameters.AddWithValue("@not", notParam);
            kom.ExecuteNonQuery();
        }

        public void SatisSil()
        {
            kom.CommandText = "DELETE FROM satislar WHERE satis_id=@satis_id";
            
            kom.Parameters.AddWithValue("@satis_id", satisID3441);
            kom.ExecuteNonQuery();
        }

        public void SatisGuncelle()
        {
            object notParam = string.IsNullOrWhiteSpace(not3441) ? (object)DBNull.Value : not3441.Trim();

            kom.CommandText = "UPDATE satislar SET musteri_id=@musteri_id,personel_id=@personel_id,satis_tarihi=@satis_tarihi,[not]=@not WHERE satis_id=@satis_id";
            kom.Parameters.AddWithValue("@satis_id", satisID3441);
            kom.Parameters.AddWithValue("@musteri_id", MüsterıID3441);
            kom.Parameters.AddWithValue("@personel_id", PersonelID3441);
            kom.Parameters.AddWithValue("@satis_tarihi", satisTarih3441);
            kom.Parameters.AddWithValue("@not", notParam);
            kom.ExecuteNonQuery();

        }
    
         public DataTable SatisLıstele()
        {
            kom.CommandText = "SELECT * FROM satislar";
            DataTable mt = new DataTable();
            SqlDataAdapter brş = new SqlDataAdapter(kom);
            brş.Fill(mt);
            return mt;
        }
    
    
    }

}
