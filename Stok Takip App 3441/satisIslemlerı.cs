using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stok_Takip_App_3441
{
    internal class satisIslemlerı
    {
        public int satisID3441 { get; set; }   
        public int MüsterıID3441 {  get; set; }
        public int PersonelID3441 {  get; set; }
        public string adres3441 {  get; set; }
        public string satisTarih3441 {  get; set; }
        public string not3441 { get; set; }


        SqlConnection bağ;
        SqlCommand kom;

    }
}
