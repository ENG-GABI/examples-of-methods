using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace assignment
{
    public partial class fuel : Form
    {
        public fuel()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double miles = double .Parse(textBox1.Text);
            double gallons= double .Parse(textBox2.Text);
            double mpg = miles * gallons;
            textBox3.Text=mpg.ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
