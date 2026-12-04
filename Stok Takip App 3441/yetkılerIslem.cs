using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Stok_Takip_App_3441
{
    internal class yetkılerIslem
    { 
        public int yetkiID3441 {  get; set; }
        public string yetkiAdi3441 {  get; set; }
        public string aciklamaa3441 {  get; set; }


        SqlConnection bağlantı;
        SqlCommand komut;
    }

}
