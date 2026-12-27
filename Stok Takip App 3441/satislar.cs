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
    public partial class satislar : Form
    {
        public satislar()
        {
            InitializeComponent();
        }

        private void button13441_Click(object sender, EventArgs e)
        {


          if(   textBox3.Text==""|| textBox4.Text==""|| textBox5.Text == "" || maskedTextBox1.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }




            else if (textBox5.Text.Length >= 100 || textBox2.Text.Length >= 100)
            {
                MessageBox.Show("Adres alanı ve not alanı en fazla 100 karakterli olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            else
            {

            }




        }

        private void button23441_Click(object sender, EventArgs e)
        {

            if ( textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || maskedTextBox1.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (textBox5.Text.Length >= 100 || textBox2.Text.Length>=100)
            {
                MessageBox.Show("Adres alanı ve not alanı en fazla 100 karakterli olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            else
            {

            }

        }

        private void button3441_Click(object sender, EventArgs e)
        {

            if (textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || maskedTextBox1.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            else if (textBox5.Text.Length >= 100 || textBox2.Text.Length >= 100)
            {
                MessageBox.Show("Adres alanı ve not alanı en fazla 100 karakterli olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

            }

        }
    }
}
