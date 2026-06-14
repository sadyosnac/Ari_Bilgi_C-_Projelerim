using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _34_11_subat_WindowsFormsApp911
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Pizza = " + 150);
            hesapla();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Hamburger = " + 120);
            hesapla();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Çay = " + 75);
            hesapla();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Kahve = " + 100);
            hesapla();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Hot Dog = " + 300);
            hesapla();
        }

        void hesapla()
        {
            int topla = 0;
            int sayi = 0;

            foreach (var item in listBox1.Items)
            {
                string[] yeni = item.ToString().Split('=');
                if (yeni.Length == 2 && int.TryParse(yeni[1], out sayi))
                {
                    topla += sayi;
                }
            }

            label1.Text = topla.ToString();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }
    }
}
