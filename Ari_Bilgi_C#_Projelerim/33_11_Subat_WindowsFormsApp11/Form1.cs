using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _33_11_Subat_WindowsFormsApp11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double sayi, sayi2, toplam;
            sayi = Convert.ToInt16(txtSoru.Text);
            sayi2 = Convert.ToInt16(txtSoru2.Text);
            toplam = sayi + sayi2;
            listBox1.Items.Add(toplam);
            MessageBox.Show("İşlem Yapılmıştır");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1925; i <= 2025; i++)
            {
                comboBox1.Items.Add(i);
            }

            string[] araba = { "Mercedes", "Ford", "Volkswagen", "Toyota" };
            int adet = araba.Length;
            foreach (string z in araba)
            {
                comboBox2.Items.Add(z);
            }
        }
    }
}
