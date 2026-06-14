using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _28_7_Subat_windowsform2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Buton 3'e tıklandı.");
        }

        private void girisBtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Giriş'e tıklandı.");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string a = textBox1.Text; //sadece string değerler alır
            int b = Convert.ToInt32(textBox2.Text);
            label1.Text = a;
        }
    }
}
