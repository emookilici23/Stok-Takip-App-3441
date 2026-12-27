using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Stok_Takip_App_3441
{
    internal class satisDetaylarıİslem
    {
        public int satısDetayID3441 {  get; set; }
        public int satısID3441 {  get; set; }
        public int urunKoduID3441 {  get; set; }
        public int miktar3441 {  get; set; }
        public decimal Fiyat3441 {  get; set; }

        SqlConnection bağ;
        SqlCommand kom;
        VeriTabaniBaglantisi BŞbaglanti;

        public satisDetaylarıİslem()
        {
            BŞbaglanti = new VeriTabaniBaglantisi();
            bağ = BŞbaglanti.baglan();
            kom = new SqlCommand();
            kom.Connection = bağ;
        }


        public void SatisDetayEkle()
        {
            kom.CommandText = "INSERT INTO satis_detaylari (satis_id,urun_kodu,miktar,fiyat) VALUES (@satis_id,@urun_kodu,@miktar,@fiyat)";
            kom.Parameters.AddWithValue("@satis_id", satısID3441);
            kom.Parameters.AddWithValue("@urun_kodu", urunKoduID3441);
            kom.Parameters.AddWithValue("@miktar", miktar3441);
            kom.Parameters.AddWithValue("@fiyat", Fiyat3441);
            kom.ExecuteNonQuery();
        }

        public void SatisDetaySil()
        {
            kom.CommandText = "DELETE FROM satis_detaylari WHERE satis_detay_id=@satis_detay_id";
            kom.Parameters.AddWithValue("@satis_detay_id", satısDetayID3441);
            kom.ExecuteNonQuery();
        }

        public void SatisDetayGuncelle()
        {
            kom.CommandText = "UPDATE satis_detaylari SET satis_id=@satis_id,urun_kodu=@urun_kodu,miktar=@miktar,fiyat=@fiyat WHERE satis_detay_id=@satis_detay_id";
            kom.Parameters.AddWithValue("@satis_detay_id", satısDetayID3441);
            kom.Parameters.AddWithValue("@satis_id", satısID3441);
            kom.Parameters.AddWithValue("@urun_kodu", urunKoduID3441);
            kom.Parameters.AddWithValue("@miktar", miktar3441);
            kom.Parameters.AddWithValue("@fiyat", Fiyat3441);
            kom.ExecuteNonQuery();
        }

        public DataTable SatısDetayListele()
            
        {
            kom.CommandText = "SELECT * FROM satis_detaylari";
            DataTable dt = new DataTable();
            SqlDataAdapter bş = new SqlDataAdapter(kom);
            bş.Fill(dt);
            return dt;
        }


    }
}
