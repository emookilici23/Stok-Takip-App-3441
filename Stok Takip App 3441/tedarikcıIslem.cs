using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.IO;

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
        SqlCommand kom;


    }
}
