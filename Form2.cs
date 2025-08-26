using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void sumbtn_Click(object sender, EventArgs e)
        {
            int a = Convert.ToInt32(numlbl1Text.Text);
            int b = Convert.ToInt32(numlbl2.Text);

            MessageBox.Show("The sum is: " + (a + b));
        }


    }
}
