  using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Stok_Takip_App_3441
{
    internal class personelIslem
    {

        public int ıd3441 {  get; set; }
        public string ad3441 {  get; set; }
         public string soyad3441 { get; set; }
        public int telefon3441 {  get; set; }
        public string kullanıcıadı3441 {  get; set; }
        public string mail3441 {  get; set; }
        public string sifre3441 {  get; set; }
        public int yetkiid3441 {  get; set; }
        public string adres {  get; set; }



        SqlConnection bağlantı; 
        SqlCommand komut;
        VeriTabaniBaglantisi BŞbaglanti;


        public personelIslem()
        {
            BŞbaglanti = new VeriTabaniBaglantisi();
            bağlantı = BŞbaglanti.baglan();
            komut = new SqlCommand();
            komut.Connection = bağlantı;
        }


        public void PersonelEkle()
        {
            komut.CommandText = "INSERT INTO personeller (ad,soyad,telefon,mail,adres,kullanici_adi,sifre,yetki_id)  VALUES (@ad,@soyad,@telefon,@mail,@adres,@kullanici_adi,@sifre,@yetki_id)";
            komut.Parameters.AddWithValue("@ad", ad3441);
            komut.Parameters.AddWithValue("@soyad", soyad3441);
            komut.Parameters.AddWithValue("@telefon", telefon3441);
            komut.Parameters.AddWithValue("@mail", mail3441);
            komut.Parameters.AddWithValue("@adres", adres);
            komut.Parameters.AddWithValue("@kullanici_adi", kullanıcıadı3441);
            komut.Parameters.AddWithValue("@sifre", sifre3441);
            komut.Parameters.AddWithValue("d@yetki_id", yetkiid3441);
            komut.ExecuteNonQuery();
        }

        public void PersonelSil()
        {
            komut.CommandText = "DELETE FROM personeller WHERE id=@id";
            komut.Parameters.AddWithValue("@id", ıd3441);
            komut.ExecuteNonQuery();
        }

        public void PersonelGüncelle()
        {
            komut.CommandText = "UPDATE personeller SET ad=@ad, soyad=@soyad, telefon=@telefon, mail=@mail, adres=@adres, kullanici_adi=@kullanici_adi, sifre=@sifre, yetki_id=@yetki_id WHERE id=@id";
            komut.Parameters.AddWithValue("@id",ıd3441);
            komut.Parameters.AddWithValue("@ad", ad3441);
            komut.Parameters.AddWithValue("@soyad", soyad3441);
            komut.Parameters.AddWithValue("@telefon", telefon3441);
            komut.Parameters.AddWithValue("@mail", mail3441);
            komut.Parameters.AddWithValue("@adres", adres);
            komut.Parameters.AddWithValue("@kullanici_adi", kullanıcıadı3441);
            komut.Parameters.AddWithValue("@sifre", sifre3441);
            komut.Parameters.AddWithValue("@yetki_id", yetkiid3441);
            komut.ExecuteNonQuery() ;

        }

        public DataTable PersonelListele()
        {
            komut.CommandText = "SELECT * FROM personeller";
            SqlDataAdapter be = new SqlDataAdapter(komut);
            DataTable rşe= new DataTable();
            be.Fill(rşe);
            return rşe;
        }

   


       
       


    }
}
