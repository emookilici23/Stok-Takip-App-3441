using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Stok_Takip_App_3441
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            giris girikkontrol=new giris();
            girikkontrol.kullanıcıadı3441 = kullanıcıadtxt3441.Text;
            girikkontrol.sife3441 = siftetxt3441.Text;


            int yetki = girikkontrol.GirişKontrol();

            if (yetki == 1)
            { 
                 MessageBox.Show("Yetkili Giriş Yapıldı.","Giriş Başarılı",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else if (yetki == 2) 
            {
                       kategoriler ktg=new kategoriler();
                this.Hide();
                ktg.Show();

            }
            else
            {
                MessageBox.Show("Hatalı Giriş","hata",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

        }
    }
}
