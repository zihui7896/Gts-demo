using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace tuodong
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        bool flag;//标志
        Point mouseA;
        private void down(object sender, MouseEventArgs e)
        {
            flag = true;
            mouseA = new Point(e.X,e.Y);
        }

        private void up(object sender, MouseEventArgs e)
        {
            flag = false;
        }

        private void move(object sender, MouseEventArgs e)
        {
            if(flag == true)
            {
               Point  mouseOffset = Control.MousePosition;
               mouseOffset.Offset(-mouseA.X,-mouseA.Y);
               Location = mouseOffset;
            }
        }
    }
}
