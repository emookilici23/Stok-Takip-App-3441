using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stok_Takip_App_3441
{
    internal class tedarikcıIslem
    {

        public int ID3441 {  get; set; }
        public string firmaadı3441 { get; set; }
        public string yetkiliadsad3441 { get; set; }
        public string adsad3441 { get; set; }
        public int  telefon3441 { get; set; }
        public string mail {  get; set; }
        public string adres {  get; set; }


        SqlConnection bağğ;
        SqlCommand komut;
        VeriTabaniBaglantisi BŞbaglanti;

        public tedarikcıIslem()
        {
            BŞbaglanti = new VeriTabaniBaglantisi();
            bağğ = BŞbaglanti.baglan();
            komut = new SqlCommand();
            komut.Connection = bağğ;
        }




        public void TedarıkcıEkle()
        {
            komut.CommandText = "INSERT INTO tedarikciler (firma_adi,yetkili_adsoyad,telefon,mail,adres) VALUES (@firma_adi,@yetkili_adsoyad,@telefon,@mail,@adres)";
            komut.Parameters.AddWithValue("@firma_adi", firmaadı3441);
            komut.Parameters.AddWithValue("@yetkili_adsoyad",yetkiliadsad3441);
            komut.Parameters.AddWithValue("@telefon", telefon3441);
            komut.Parameters.AddWithValue("@mail", mail);
            komut.Parameters.AddWithValue("@adres", adres);
            komut.ExecuteNonQuery();
        }

        public void TedarıkcıSil()
        {
            komut.CommandText = "DELETE FROM tedarikciler WHERE id=@idd";
            komut.Parameters.AddWithValue("@idd",ID3441);
            komut.ExecuteNonQuery();
        }

        public void TedarıkcıGüncelle()
        {
            komut.CommandText = "UPDATE tedarikciler SET firma_adi=@firma_adi,yetkili_adsoyad=@yetkili_adsoyad,telefon=@telefon,mail=@mail,adres=@adres WHERE id=@id";
             komut.Parameters.AddWithValue("@id",ID3441);
            komut.Parameters.AddWithValue("@firma_adi", firmaadı3441);
            komut.Parameters.AddWithValue("@yetkili_adsoyad", yetkiliadsad3441);
            komut.Parameters.AddWithValue("@telefon", telefon3441);
            komut.Parameters.AddWithValue("@mail", mail);
            komut.Parameters.AddWithValue("@adres", adres);
            komut.ExecuteNonQuery();


        }

        public DataTable TedarıkcıListele()
        {
            komut.CommandText = "SELECT * FROM tedarikciler";
            SqlDataAdapter ada = new SqlDataAdapter(komut);
            DataTable dtb = new DataTable();
            ada.Fill(dtb);
            return dtb;
        }




    }
}
