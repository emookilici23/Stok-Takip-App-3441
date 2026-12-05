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
    }
}
