namespace Stok_Takip_App_3441
{
    partial class kategoriler
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.button3441 = new System.Windows.Forms.Button();
            this.button23441 = new System.Windows.Forms.Button();
            this.button13441 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(107, 118);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(223, 20);
            this.textBox2.TabIndex = 4;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Kategori Adı";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(40, 280);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(413, 107);
            this.dataGridView1.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(379, 121);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(74, 20);
            this.button1.TabIndex = 8;
            this.button1.Text = "Göster";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button3441
            // 
            this.button3441.Image = global::Stok_Takip_App_3441.Properties.Resources.blue;
            this.button3441.Location = new System.Drawing.Point(259, 195);
            this.button3441.Name = "button3441";
            this.button3441.Size = new System.Drawing.Size(98, 47);
            this.button3441.TabIndex = 10;
            this.button3441.Text = "GÜNCELLE";
            this.button3441.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.button3441.UseVisualStyleBackColor = true;
            // 
            // button23441
            // 
            this.button23441.Image = global::Stok_Takip_App_3441.Properties.Resources.delete;
            this.button23441.Location = new System.Drawing.Point(150, 195);
            this.button23441.Name = "button23441";
            this.button23441.Size = new System.Drawing.Size(83, 47);
            this.button23441.TabIndex = 9;
            this.button23441.Text = "SİL";
            this.button23441.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.button23441.UseVisualStyleBackColor = true;
            // 
            // button13441
            // 
            this.button13441.Image = global::Stok_Takip_App_3441.Properties.Resources.circle1;
            this.button13441.Location = new System.Drawing.Point(40, 195);
            this.button13441.Name = "button13441";
            this.button13441.Size = new System.Drawing.Size(83, 47);
            this.button13441.TabIndex = 0;
            this.button13441.Text = "EKLE";
            this.button13441.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.button13441.UseVisualStyleBackColor = true;
            // 
            // kategoriler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(629, 399);
            this.Controls.Add(this.button3441);
            this.Controls.Add(this.button23441);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.button13441);
            this.Name = "kategoriler";
            this.Text = "kategoriler";
            this.Load += new System.EventHandler(this.kategoriler_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button13441;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button23441;
        private System.Windows.Forms.Button button3441;
    }
}