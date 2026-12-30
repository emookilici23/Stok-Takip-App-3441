using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Stok_Takip_App_3441
{
    internal class giris
    { 
        public string kullanıcıadı3441 { get; set; }
        public string sife3441 { get; set; }

        VeriTabaniBaglantisi BŞbaglantı;
        SqlCommand komut;
        SqlConnection bağlan;


        public giris()
        {
            BŞbaglantı = new VeriTabaniBaglantisi();
            bağlan = BŞbaglantı.baglan();
            komut = new SqlCommand();
            komut.Connection = bağlan;
        }

    
            public int GirişKontrol()
        {
                 int yetki = 0;
                komut.CommandText = "SELECT * FROM personeller WHERE kullanici_adi=@kad AND sifre=@sifre";
                komut.Parameters.AddWithValue("@kad", kullanıcıadı3441);
                komut.Parameters.AddWithValue("@sifre", sife3441);
                  SqlDataReader read=komut.ExecuteReader();


            if (read.Read())
            {
                yetki = Convert.ToInt32(read["yetki_id"]);
                MessageBox.Show(read["ad"].ToString());
            }   
             return yetki;  
            
        
        }
    
    }
}
