using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hours_worked
{
    public partial class Form1 : Form
    {
        double hours, rate, pay;
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Text = "";
            label3.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                hours = double.Parse(textBox1.Text);
                rate = double.Parse(textBox2.Text);
                pay = hours * rate;
                label3.Text = hours.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                {

                }

            }
        }
    }
}
