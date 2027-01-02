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
    public partial class urunler : Form
    {
        public urunler()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
           int seciliID=-1;

        private void button13441_Click(object sender, EventArgs e)
        {
            if ( textBox2.Text == "" || textBox3.Text == "" || textBox4.Text=="" || textBox5.Text=="" || richTextBox1.Text=="" || fiyattxt3441.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if(textBox2.Text.Length>=45 || richTextBox1.Text.Length >= 100)
            {
                MessageBox.Show("Ürün Adı alanı en fazla 45, açıklama 100 karakterli olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

            }

            



        
        
        }

        private void button23441_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || richTextBox1.Text == "" || fiyattxt3441.Text == "")
            {
                MessageBox.Show("Lütfen  boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }

            else if (textBox2.Text.Length >= 45 || richTextBox1.Text.Length >= 100)
            {
                MessageBox.Show("Ürün Adı alanı en fazla 45, açıklama 100 karakterli olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {

            }
        
        
        
        }

        private void button3441_Click(object sender, EventArgs e)
        {

            if (textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || richTextBox1.Text == "" || fiyattxt3441.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (textBox2.Text.Length >= 45 || richTextBox1.Text.Length >= 100)
            {
                MessageBox.Show("Ürün Adı alanı en fazla 45, açıklama 100 karakterli olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

            }



        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            seciliID = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            textBox4.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            textBox5.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            fiyattxt3441.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            richTextBox1.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        
        }

        private void urunler_Load(object sender, EventArgs e)
        {
            urunIslem ürü = new urunIslem();
            dataGridView1.DataSource = ürü.UrunListele();
        }
    }
}
