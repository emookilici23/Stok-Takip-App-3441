using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Stok_Takip_App_3441
{
    internal class Musterılerrr
    { 


        public int MusterıID3441 {  get; set; }
        public string AdSoyad3441 {  get; set; }
        public string firmaAdi3441 {  get; set; }
        public string telefon3441 {  get; set; }
        public string mail3441 {  get; set; }
        public string adres3441 { get; set; }


        SqlConnection bağlan;
        SqlCommand komut;
    }
}
