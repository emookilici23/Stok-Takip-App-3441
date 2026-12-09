using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Stok_Takip_App_3441
{
    public partial class yetkiler : Form
    {
        public yetkiler()
        {
            InitializeComponent();
        }

        private void button13441_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "" ||  richTextBox1.Text=="")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (textBox2.Text.Length >= 45 || richTextBox1.Text.Length >= 100)
            {
                MessageBox.Show("Yetki adı en fazla 45, açıklama 100  karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

            }
        
        }

        private void button23441_Click(object sender, EventArgs e)
        {
            if ( textBox2.Text == "" || richTextBox1.Text == "")
            {
                MessageBox.Show("Lütfen silinecek alanı  boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (textBox2.Text.Length >= 45 || richTextBox1.Text.Length >= 100)
            {
                MessageBox.Show("Yetki adı en fazla 45, açıklama 100  karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {

            }
        }

        private void button3441_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "" ||  richTextBox1.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (textBox2.Text.Length >= 45 || richTextBox1.Text.Length>=100)
            {
                MessageBox.Show("Yetki adı en fazla 45, açıklama 100 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else 
            { 
            
             
            }
        }

        private void yetkiler_Load(object sender, EventArgs e)
        {

        }
    }
    }

