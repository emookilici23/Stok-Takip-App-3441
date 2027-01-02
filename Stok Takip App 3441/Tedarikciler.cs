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
    public partial class Tedarikciler : Form
    {
        public Tedarikciler()
        {
            InitializeComponent();
        }
        int secilenID = -1;
        private void button13441_Click(object sender, EventArgs e)
        {
            if( textBox2.Text==""|| textBox3.Text==""|| textBox4.Text==""|| textBox5.Text==""|| maskedTextBox1.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
             else if(textBox2.Text.Length>=45|| textBox3.Text.Length>=45|| textBox4.Text.Length>=45|| textBox5.Text.Length >= 45)
            {
                MessageBox.Show(" Hepsi en fazla 45 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);
           
            
            }

            else
            {
                tedarikcıIslem tk =new tedarikcıIslem();
                tk.firmaadı3441=textBox2.Text;
                tk.yetkiliadsad3441=textBox3.Text;
                string rakam = new string(maskedTextBox1.Text.Where(char.IsDigit).ToArray());
                if(long.TryParse(rakam,out long tel))
                {
                    tk.telefon3441=(int)tel;
                }
                tk.mail = textBox4.Text;
                tk.adres=textBox5.Text;
                tk.TedarıkcıEkle();
                dataGridView1.DataSource = tk.TedarıkcıListele();
            }
        
        }

        private void button23441_Click(object sender, EventArgs e)
        {
            if ( textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || maskedTextBox1.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (textBox2.Text.Length >= 45 || textBox3.Text.Length >= 45 || textBox4.Text.Length >= 45 || textBox5.Text.Length >= 45)
            {
                MessageBox.Show(" Hepsi en fazla 45 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }

            else
            {    
                if (secilenID==-1) return;
                tedarikcıIslem tk = new tedarikcıIslem();
                tk.ID3441 = secilenID;
                tk.TedarıkcıSil();
                dataGridView1.DataSource = tk.TedarıkcıListele();
            }

        }

        private void button3441_Click(object sender, EventArgs e)
        {
            if (  textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || textBox5.Text == "" || maskedTextBox1.Text == "")
            {
                MessageBox.Show("Lütfen boş bırakmayın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (textBox2.Text.Length >= 45 || textBox3.Text.Length >= 45 || textBox4.Text.Length >= 45 || textBox5.Text.Length >= 45)
            {
                MessageBox.Show(" Hepsi en fazla 45 karakter olmalıdır.", "Sınır", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }

            else
            {
                 if (secilenID==-1) return;
                tedarikcıIslem tk = new tedarikcıIslem();
                tk.ID3441= secilenID;
                tk.firmaadı3441=textBox2.Text;
                tk.yetkiliadsad3441=textBox3.Text;
                string rakam = new string(maskedTextBox1.Text.Where(char.IsDigit).ToArray());
                if (long.TryParse(rakam, out long tel))
                {
                    tk.telefon3441 = (int)tel;
                }
                tk.mail=textBox4.Text;
                tk.adres=textBox5.Text;
                tk.TedarıkcıGüncelle();
                dataGridView1.DataSource = tk.TedarıkcıListele();

            }
        }

        private void Tedarikciler_Load(object sender, EventArgs e)
        {
            tedarikcıIslem tk = new tedarikcıIslem();
            dataGridView1.DataSource = tk.TedarıkcıListele();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            secilenID = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            textBox2.Text=dataGridView1.CurrentRow.Cells[1].Value.ToString();
            textBox3.Text=dataGridView1.CurrentRow.Cells[2].Value.ToString();
            maskedTextBox1.Text=dataGridView1.CurrentRow.Cells[3].Value.ToString();
            textBox4.Text=dataGridView1.CurrentRow.Cells[4].Value.ToString();
            textBox5.Text=dataGridView1.CurrentRow.Cells[5].Value.ToString();
        }
    }
}
