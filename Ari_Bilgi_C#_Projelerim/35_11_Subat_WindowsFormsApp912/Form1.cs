using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _35_11_Subat_WindowsFormsApp912
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 yeni = new Form2();
            //form2 class'ını türettik
            //yeni form2 tüm özelliklerine sahip
            yeni.Show();
            this.Hide();
            //form1 gizle
        }
    }
}
