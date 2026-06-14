using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _31_7_Subat_WindowsFormsApp98
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double fiyat, pesin = 0, taksit = 0;
            fiyat = Convert.ToDouble(textBox1.Text);
            if (radioButton1.Checked)
            {
                pesin = fiyat;
                taksit = 0;
            }
            if (radioButton2.Checked)
            {
                taksit = fiyat * 0.3;
                pesin = fiyat + taksit;

            }
            if (radioButton3.Checked)
            {
                taksit = fiyat * 0.6;
                pesin = fiyat + taksit;
            }

            label2.Text = pesin.ToString();
            label4.Text = taksit.ToString();
            MessageBox.Show("Hesaplama Yapıldı");
        }
    }
}
