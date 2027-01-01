using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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

        private void button2_Click(object sender, EventArgs e)
        {
            if (siftetxt3441.UseSystemPasswordChar == true)
            {
                siftetxt3441.UseSystemPasswordChar = false;
                button2.Text = "GİZLE";
            }

            else
            {
                siftetxt3441.UseSystemPasswordChar = true;
                button2.Text = "GÖSTER";
            }
        }
    }
}
