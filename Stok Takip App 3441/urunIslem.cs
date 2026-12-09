using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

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

    }
}
