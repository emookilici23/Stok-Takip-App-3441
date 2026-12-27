using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stok_Takip_App_3441
{
    internal class MusterıIslem
    { 


        public int MusterıID3441 {  get; set; }
        public string AdSoyad3441 {  get; set; }
        public string firmaAdi3441 {  get; set; }
        public string telefon3441 {  get; set; }
        public string mail3441 {  get; set; }
        public string adres3441 { get; set; }


        SqlConnection bağlan;
        SqlCommand komut;
        VeriTabaniBaglantisi BŞbaglanti;


        public MusterıIslem()
        {
            BŞbaglanti = new VeriTabaniBaglantisi();
            bağlan = BŞbaglanti.baglan();
            komut = new SqlCommand();
            komut.Connection = bağlan;
        }


        public void MüsteriEkle()
        {
            komut.CommandText = "INSERT INTO musteriler (ad_soyad,firma_adi,telefon,mail,adres) VALUES (@ad_soyad,@firma_adi,@telefon,@mail,@adres)";
            komut.Parameters.AddWithValue("@ad_soyad", AdSoyad3441);
            komut.Parameters.AddWithValue("@firma_adi", firmaAdi3441);
            komut.Parameters.AddWithValue("@telefon", telefon3441);
            komut.Parameters.AddWithValue("@mail", mail3441);
            komut.Parameters.AddWithValue("@adres", adres3441);
            komut.ExecuteNonQuery();
        }

        public void MüsteriSil()
        {
            komut.CommandText = "DELETE FROM musteriler WHERE id=@idd";
            komut.Parameters.AddWithValue("@idd", MusterıID3441);
            komut.ExecuteNonQuery();
        }

        public void MüsteriGüncelle()
        {
            komut.CommandText = "UPDATE musteriler SET ad_soyad=@adsad,firma_adi=@firma_adi,telefon=@telefon,mail=@mail,adres=@adres WHERE id=@id";
            komut.Parameters.AddWithValue("@id", MusterıID3441);
            komut.Parameters.AddWithValue("@adsad", AdSoyad3441);
            komut.Parameters.AddWithValue("@firma_adi", firmaAdi3441);
            komut.Parameters.AddWithValue("@telefon", telefon3441);
            komut.Parameters.AddWithValue("@mail", mail3441);
            komut.Parameters.AddWithValue("@adres", adres3441);
            komut.ExecuteNonQuery();


        }

        public DataTable MusteriListele()
        {
            komut.CommandText = "SELECT * FROM musteriler";
            SqlDataAdapter ada = new SqlDataAdapter(komut);
            DataTable dtb = new DataTable();
            ada.Fill(dtb);
            return dtb;
        }




    }
}
