using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _29_7_Subat_windowsformuygula
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double topla, cikar, carp, bol, sayi1, sayi2;
            if (textBox1.Text.Length <= 0)
            {
                MessageBox.Show("Birinci sayiyi girmediniz");
            }
            else if (textBox2.Text.Length <= 0)
            {
                MessageBox.Show("İkinci sayiyi girmediniz");
            }
            else
            {
                sayi1 = Convert.ToDouble(textBox1.Text);
                sayi2 = Convert.ToDouble(textBox2.Text);
                if (checkBox1.Checked)
                {
                    topla = sayi1 + sayi2;
                    listBox1.Items.Add(topla);
                }
                if (checkBox2.Checked)
                {
                    cikar = sayi1 - sayi2;
                    listBox1.Items.Add(cikar);
                }
                if (checkBox3.Checked)
                {
                    carp = sayi1 * sayi2;
                    listBox1.Items.Add(carp);
                }
                if (checkBox4.Checked)
                {
                    bol = sayi1 / sayi2;
                    listBox1.Items.Add(bol);
                }
                MessageBox.Show("Hesaplama yapıldı");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            listBox1.Items.Clear();
        }
    }
}
