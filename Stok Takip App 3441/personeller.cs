using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Stok_Takip_App_3441
{
    public partial class personeller : Form
    {
        public personeller()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox6.UseSystemPasswordChar == true)
            {
                textBox6.UseSystemPasswordChar = false;
                button1.Text = "GİZLE";
            }

            else
            {
                textBox6.UseSystemPasswordChar = true;
                button1.Text = "GÖSTER";
            }
        }

        private void button13441_Click(object sender, EventArgs e)
        {
            if( textBox2.Text==""|| textBox3.Text==""|| textBox4.Text==""|| textBox5.Text==""|| textBox6.Text==""|| textBox7.Text==""|| textBox8.Text==""||maskedTextBox1.Text=="" ||textBox1.Text=="")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           else if(textBox2.Text.Length>=45 || textBox3.Text.Length >= 45 || textBox4.Text.Length >= 45 || textBox5.Text.Length >= 45 || textBox6.Text.Length >= 45 || textBox7.Text.Length >= 45 || textBox8.Text.Length >= 45 || textBox1.Text.Length>=45)
            {
                MessageBox.Show(" Hepsi en fazla 45 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {

            }
        }

        private void button23441_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "" || textBox7.Text == "" || textBox8.Text == "" || maskedTextBox1.Text == "" || textBox1.Text == "")
            {
                MessageBox.Show("Lütfen boş  bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (textBox2.Text.Length >= 45 || textBox3.Text.Length >= 45 || textBox4.Text.Length >= 45 || textBox5.Text.Length >= 45 || textBox6.Text.Length >= 45 || textBox7.Text.Length >= 45 || textBox8.Text.Length >= 45 || textBox1.Text.Length>=45)
            {
                MessageBox.Show(" Hepsi en fazla 45 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {

            }

        }

        private void button3441_Click(object sender, EventArgs e)
        {
            if ( textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "" || textBox7.Text == "" || textBox8.Text == "" || maskedTextBox1.Text == "" || textBox1.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (textBox2.Text.Length >= 45 || textBox3.Text.Length >= 45 || textBox4.Text.Length >= 45 || textBox5.Text.Length >= 45 || textBox6.Text.Length >= 45 || textBox7.Text.Length >= 45 || textBox8.Text.Length >= 45 || textBox1.Text.Length >=45)
            {
                MessageBox.Show(" Hepsi en fazla 45 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {

            }
        }
    }
}
