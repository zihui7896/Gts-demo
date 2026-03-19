using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using gts;

namespace GTSCard
{
    public partial class Monitor : Form
    {
        public Monitor()
        {
            InitializeComponent();
        }

        #region 界面
        bool flag;//标志
        Point mouseA;
        private void label16_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Down(object sender, MouseEventArgs e)
        {
            flag = true;
            mouseA = new Point(e.X, e.Y);
        }

        private void Up(object sender, MouseEventArgs e)
        {
            flag = false;
        }

        private void ThisMouseDown(object sender, MouseEventArgs e)
        {
            if (flag == true)
            {
                Point mouseOffset = Control.MousePosition;
                mouseOffset.Offset(-mouseA.X, -mouseA.Y);
                Location = mouseOffset;
            }
        }
        #endregion

        private void Monitor_Load(object sender, EventArgs e)
        {
            timer1.Interval = 10;
            timer1.Enabled = true;
        }

        short sRtn,axis,cardNo;
        uint pClock;
        int prfMode = 7;
        int status,
            alarm,
            error,
            positive,
            negetive,
            st,//平滑停止
            et,//急停
            en,//使能
            run,
            compare;
        private void StatusConvert(int status)    //轴状态状态字解析
        {
            if ((status & 0x0002) == 0) alarm = 0;
            else alarm = 1;
            if ((status & 0x0010) == 0) error = 0;
            else error = 1;
            if ((status & 0x0020) == 0) positive = 0;
            else positive = 1;
            if ((status & 0x0040) == 0) negetive = 0;
            else negetive = 1;
            if ((status & 0x0080) == 0) st = 0;
            else st = 1;
            if ((status & 0x0100) == 0) et = 0;
            else et = 1;
            if ((status & 0x0200) == 0) en = 0;
            else en = 1;
            if ((status & 0x0400) == 0) run = 0;
            else run = 1;
            if ((status & 0x0800) == 0) compare = 0;
            else compare = 1;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            axis = Convert.ToInt16(cmb_axisStatus.SelectedIndex + 1);
            cardNo = Convert.ToInt16(txt_CardNoStatus.Text.Trim());
            //状态字查询
            sRtn = mc.GT_GetSts(cardNo ,axis, out status, 1, out pClock);
            StatusConvert(status);
            txt_Bit1.Text = Convert.ToString(alarm);
            txt_Bit4.Text = Convert.ToString(error);
            txt_Bit5.Text = Convert.ToString(positive);
            txt_Bit6.Text = Convert.ToString(negetive);
            txt_Bit7.Text = Convert.ToString(st);
            txt_Bit8.Text = Convert.ToString(et);
            txt_Bit9.Text = Convert.ToString(en);
            txt_Bit10.Text = Convert.ToString(run);
            txt_Bit11.Text = Convert.ToString(compare);

            sRtn = mc.GT_GetPrfMode(0, axis, out prfMode, 1, out pClock);
            txt_runMode.Text = prfMode.ToString();
            switch (prfMode)
            {
                case 0: txt_runMode.Text = "点位运动";
                    break;
                case 1: txt_runMode.Text = "JOG运动";
                    break;
                case 2: txt_runMode.Text = "PT运动";
                    break;
                case 3: txt_runMode.Text = "GEAR运动";
                    break;
                case 4: txt_runMode.Text = "FOLLOW运动";
                    break;
                case 5: txt_runMode.Text = "插补运动";
                    break;
                case 6: txt_runMode.Text = "PVT运动";
                    break;
                default: txt_runMode.Text = "无运动";
                    break;
            }
        }



    }
}
