using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

    }
}
