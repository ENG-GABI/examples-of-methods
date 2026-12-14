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
    public partial class birthday : Form
    {
        public birthday()
        {
            InitializeComponent();
        }

        // Leave empty so typing doesn't crash the program
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

      
        private void button1_Click(object sender, EventArgs e)
        {
            
        }

      
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            label6.Text = "";
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            string dayoftheweek;
            string month;
            int dayofthemont;
            int year;

            dayoftheweek = textBox1.Text;
            month = textBox2.Text;
            dayofthemont = int.Parse(textBox3.Text);
            year = int.Parse(textBox4.Text);


            label6.Text = dayoftheweek + ", " + month + " " + dayofthemont + ", " + year;
        }
    }
}