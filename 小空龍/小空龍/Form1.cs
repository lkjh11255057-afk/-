using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 小空龍
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
       
        }

        int num = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (pictureBox3.Bounds.IntersectsWith(pictureBox4.Bounds))
            { 
             
            
            }
           pictureBox3.Image = imageList1.Images[num];
            if (num == 1)
            {
                num = 0;
            }
            else
            { 
                num ++;
            }

        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            timer1.Interval = 200;
            timer2.Enabled = true;
            timer2.Interval = 5;
            button1.Visible = false; 
            timer3.Enabled = true;
            timer3.Interval = 5;
        }


        private void timer2_Tick(object sender, EventArgs e)
        {
           
           
                pictureBox1.Left -= 5;
                pictureBox2.Left -= 5;
                if (pictureBox1.Location.X < -1000) 
                {
                    pictureBox1.Left = 1000;
                }
                if (pictureBox2.Location.X < -1000) 
                {
                    pictureBox2.Left = 1000;
                }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
           pictureBox4.Left -= 5;
            if(pictureBox4.Location.X < -1000)
            {
                pictureBox4.Left = 1000;
            }
        }
        bool isjimp = false;
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) 
            {
                pictureBox3.Top -= 55;  
            }
        }
    }
}
