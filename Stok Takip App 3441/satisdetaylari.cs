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
    public partial class satisdetaylari : Form
    {
        public satisdetaylari()
        {
            InitializeComponent();
        }

        private void button13441_Click(object sender, EventArgs e)
        {

            if (textBox2.Text == "" || textBox3.Text == "" || comboBox1.Text == ""|| comboBox2.Text=="")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (textBox2.Text.Length>=11 || textBox3.Text.Length==10)
            {
                MessageBox.Show("Miktar en fazla 11, fiyat 10 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

            }

        }

        private void button23441_Click(object sender, EventArgs e)
        {
            if(textBox2.Text==""|| textBox3.Text=="" || comboBox1.Text == "" || comboBox2.Text == "")
            {

                MessageBox.Show("Satış  boş bırakmayın", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                  
            }

            else if (textBox2.Text.Length >= 11 || textBox3.Text.Length >= 10)
            {
                MessageBox.Show("Miktar en fazla 11, fiyat 10 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {

            }




        }

        private void button3441_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "" || textBox3.Text == "" || comboBox1.Text == "" || comboBox2.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            else if (textBox2.Text.Length >= 11 || textBox3.Text.Length >= 10)
            {
                MessageBox.Show("Miktar en fazla 11, fiyat 10 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            else
            {

            }
        }
    }
}
