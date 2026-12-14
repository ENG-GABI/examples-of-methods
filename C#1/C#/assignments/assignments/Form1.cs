using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace assignments
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            int birthyear = int.Parse(textBox1.Text);
            int age=int.Parse(textBox2.Text);
            textBox2.Text = " your age is " + age;

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
