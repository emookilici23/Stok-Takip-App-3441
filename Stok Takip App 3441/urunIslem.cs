 using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stok_Takip_App_3441
{
    internal class urunIslem
    {
        public int urunKodu3441 {  get; set; }
        public string urunAdi3441 {  get; set; }
        public int KategorıID3441{  get; set; }
        public int tedarikciID3441 {  get; set; }
        public  int stokAdeti3441 {  get; set; }
        public  string aciklamaa3441 {  get; set; } 
        public decimal fiyat3441 { get; set; }

        SqlConnection bağlantı;
        SqlCommand komut;
        VeriTabaniBaglantisi BŞbaglanti;


         public urunIslem()
        {
            BŞbaglanti = new VeriTabaniBaglantisi();
            bağlantı = BŞbaglanti.baglan();
            komut = new SqlCommand();
            komut.Connection = bağlantı;
        }




        public void UrunEkle()
        {
            komut.CommandText = "INSERT INTO urunler (urun_adi,kategori_id,tedarikci_id,stok_adedi,fiyat, aciklama) VALUES (@urun_adi,@kategori_id,@tedarikci_id,@stok_adedi,@fiyat, @aciklama)";

            komut.Parameters.AddWithValue("@urun_adi", urunAdi3441);
            komut.Parameters.AddWithValue("@kategori_id", KategorıID3441);
            komut.Parameters.AddWithValue("@tedarikci_id", tedarikciID3441);
            komut.Parameters.AddWithValue("@stok_adedi", stokAdeti3441);
            komut.Parameters.AddWithValue("@fiyat", fiyat3441);
            komut.Parameters.AddWithValue("@aciklama", aciklamaa3441);
            komut.ExecuteNonQuery();
          
        }

        public void UrunSil()
        {
            komut.CommandText = "DELETE FROM urunler WHERE urun_kodu=@urun_kodu";
            komut.Parameters.AddWithValue("@urun_kodu", urunKodu3441);
            komut.ExecuteNonQuery();
            
        }

        public void UrunGuncelle()
        {
            komut.CommandText = "UPDATE urunler SET urun_adi=@urun_adi,kategori_id=@kategori_id,tedarikci_id=@tedarikci_id, stok_adedi=@stok_adedi, fiyat=@fiyat, aciklama=@aciklama WHERE urun_kodu=@urun_kodu";
            komut.Parameters.Clear();
            komut.Parameters.AddWithValue("@urun_kodu", urunKodu3441);
            komut.Parameters.AddWithValue("@urun_adi", urunAdi3441);
            komut.Parameters.AddWithValue("@kategori_id", KategorıID3441);
            komut.Parameters.AddWithValue("@tedarikci_id", tedarikciID3441);
            komut.Parameters.AddWithValue("@stok_adedi", stokAdeti3441);
            komut.Parameters.AddWithValue("@fiyat", fiyat3441);
            komut.Parameters.AddWithValue("@aciklama", aciklamaa3441);
            komut.ExecuteNonQuery();
       
        }

        public DataTable UrunListele()
        {
            komut.CommandText = "SELECT * FROM urunler";
            SqlDataAdapter b = new SqlDataAdapter(komut);
            DataTable ş = new DataTable();
            b.Fill(ş);
            return ş;
        }





    }
}
