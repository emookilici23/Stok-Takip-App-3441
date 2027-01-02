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
    public partial class kategoriler : Form
    {
        public kategoriler()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }
        int SeciliID = -1;
        private void kategoriler_Load(object sender, EventArgs e)
        {
             kategorıIslem kategorı = new kategorıIslem();
            dataGridView1.DataSource = kategorı.KisiListele();
        
        }

        private void button13441_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (textBox2.Text.Length >= 45)
            {
                MessageBox.Show("Kategori adı en fazla 45 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else 
             {
                kategorıIslem kt = new kategorıIslem();
                kt.kategorAd3441=textBox2.Text;
                kt.KisiEkle();
                dataGridView1.DataSource = kt.KisiListele();
            }
        
        }

        private void button23441_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (textBox2.Text.Length >= 45)
            {
                MessageBox.Show("Kategori adı en fazla 45 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {
                kategorıIslem kt = new kategorıIslem();
                kt.kategorıID3441 = SeciliID;
                kt.KisiSil();
                dataGridView1.DataSource= kt.KisiListele();
            }
        }

        private void button3441_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (textBox2.Text.Length >= 45)
            {
                MessageBox.Show("Kategori adı en fazla 45 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                kategorıIslem kt = new kategorıIslem();
                kt.kategorıID3441 = SeciliID;
                kt.kategorAd3441=textBox2.Text;
                kt.KisiGüncelle();
                dataGridView1.DataSource = kt.KisiListele();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SeciliID = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
        }
    }
}
