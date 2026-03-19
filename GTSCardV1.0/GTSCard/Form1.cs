using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using gts;
using static gts.mc;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using System.Threading.Tasks;

namespace GTSCard
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool command; //指令是否正确
        GTSCardHelper card0;//定义卡
        short cardNo;//卡号
        short axisNum;//轴数                
        //DataGridViewHelper dgvHelp = new DataGridViewHelper();
        private void Form1_Load(object sender, EventArgs e)
        {
            //初始化
            //           zedGraphPanel1.RegisterCurve("XY", Color.Red, ZedGraph.SymbolType.Circle, 0, 10000);
            cardNo = Convert.ToInt16(txt_CardNo.Text);
            axisNum = 8;//8轴或4轴卡
            card0 = new GTSCardHelper(cardNo, axisNum);     //cardNo = 0 axisNum = 8；卡号为0，8轴卡
            //初始化使能状态灯
            for (int i = 0; i < 8; i++)
            {
                pictrueServoStatus = "picS" + (i).ToString();
                picS[i] = (PictureBox)(this.Controls.Find(pictrueServoStatus, true)[0]);
            }
            //初始化Textbox
            for (int i = 0; i < 8; i++)
            {
                prfPostionStr = "txt_prf" + (i + 1).ToString();
                txt_prf[i] = (TextBox)(this.Controls.Find(prfPostionStr, true)[0]);
                encPostionStr = "txt_enc" + (i + 1).ToString();
                txt_enc[i] = (TextBox)(this.Controls.Find(encPostionStr, true)[0]);
            }

            lbl_ComparePortIndex.Visible = false;
            txt_2dIOIndex.Visible = false;


            //定时器开
            timer1.Interval = 10;
            timer1.Enabled = true;
            timer2.Interval = 10;
            timer2.Enabled = true;
            command = card0.CardInit("GTS800123.cfg");                   //初始化控制卡
            commandHandlerMessageBox("控制卡初始化失败", command);
        }

        void commandHandlerMessageBox(string message, bool error)  //listbox窗口提示
        {
            // 如果指令执行返回值为false，说明指令执行错误，向屏幕输出错误结果
            if (error == false)
            {
                message = DateTime.Now.ToString() + " " + message;
                lst_Message.Items.Add(message);
            }
            this.lst_Message.SelectedIndex = this.lst_Message.Items.Count - 1;

        }

        void commandHandlerMessageBoxGT(string message, short sRtn)  //listbox窗口提示
        {
            // 如果指令执行返回值为非0，说明指令执行错误，向屏幕输出错误结果
            if (sRtn != 0)
            {
                message = DateTime.Now.ToString() + " " + message + sRtn;
                lst_Message.Items.Add(message);
            }
            this.lst_Message.SelectedIndex = this.lst_Message.Items.Count - 1;
        }

        //使能控制
        private void btn_manuServoOn_Click(object sender, EventArgs e)//单轴使能
        {
            short axis = Convert.ToInt16(cmb_AxisNo.SelectedIndex + 1); //轴号
            command = card0.AxisServoOn(axis);
            commandHandlerMessageBox("使能失败", command);
        }

        private void btn_manuServoOff_Click(object sender, EventArgs e)//单轴下使能
        {
            short axis = Convert.ToInt16(cmb_AxisNo.SelectedIndex + 1); //轴号
            command = card0.AxisServoOff(axis);
            commandHandlerMessageBox("下使能失败", command);
        }

        private void btn_manuServoOnAll_Click(object sender, EventArgs e)
        {
            command = card0.AnyAxisServoOn();//所有轴使能
            commandHandlerMessageBox("所有轴使能失败", command);
        }

        private void btn_manuServoOffAll_Click(object sender, EventArgs e)
        {
            command = card0.AnyAxisServoOff();//所有轴下使能
            commandHandlerMessageBox("所有轴下使能失败", command);
        }

        //打开轴状态监视窗口
        private void btn_monitorAxis_Click(object sender, EventArgs e)
        {
            Monitor monitorAxis = new Monitor();
            monitorAxis.Show();
        }

        private void btn_clearStatus_Click(object sender, EventArgs e)
        {
            short axis = Convert.ToInt16(cmb_AxisNo.SelectedIndex + 1); //轴号
            command = card0.ClearStatus(axis);//清除标志位状态
            commandHandlerMessageBox("清除状态失败", command);
        }

        private void ClearAlarmOff(object sender, MouseEventArgs e)
        {
            short axis = Convert.ToInt16(cmb_AxisNo.SelectedIndex + 1); //轴号
            command = card0.ClearAlarmOff(axis);//关闭清除报警信号
            commandHandlerMessageBox("关闭清除驱动器报警信号失败", command);
        }

        private void ClearAlarmOn(object sender, MouseEventArgs e)
        {
            short axis = Convert.ToInt16(cmb_AxisNo.SelectedIndex + 1); //轴号
            command = card0.ClearAlarmOn(axis);//清除驱动器报警
            commandHandlerMessageBox("开启清除驱动器报警信号失败", command);
        }

        private void btn_zeroPos1_Click(object sender, EventArgs e)
        {
            command = card0.ClearPosition(1);
            commandHandlerMessageBox("清除位置失败", command);
        }

        private void btn_zeroPos2_Click(object sender, EventArgs e)
        {
            command = card0.ClearPosition(2);
            commandHandlerMessageBox("清除位置失败", command);
        }

        private void btn_zeroPos3_Click(object sender, EventArgs e)
        {
            command = card0.ClearPosition(2);
            commandHandlerMessageBox("清除位置失败", command);
        }

        private void btn_zeroPos4_Click(object sender, EventArgs e)
        {
            command = card0.ClearPosition(4);
            commandHandlerMessageBox("清除位置失败", command);
        }

        private void btn_zeroPos5_Click(object sender, EventArgs e)
        {
            command = card0.ClearPosition(5);
            commandHandlerMessageBox("清除位置失败", command);
        }

        private void btn_zeroPos6_Click(object sender, EventArgs e)
        {
            command = card0.ClearPosition(6);
            commandHandlerMessageBox("清除位置失败", command);
        }

        private void btn_zeroPos7_Click(object sender, EventArgs e)
        {
            command = card0.ClearPosition(7);
            commandHandlerMessageBox("清除位置失败", command);
        }

        private void btn_zeroPos8_Click(object sender, EventArgs e)
        {
            command = card0.ClearPosition(8);
            commandHandlerMessageBox("清除位置失败", command);
        }

        //定时扫描位置信息、使能状态
        short sRtn = 0;
        uint pClock = 0;                                                    //时钟信号
        //double pEnc1, pEnc2, pEnc3, pEnc4, pEnc5, pEnc6, pEnc7, pEnc8;  //编码器
        //double pPrf1, pPrf2, pPrf3, pPrf4, pPrf5, pPrf6, pPrf7, pPrf8;  //规划器

        int servoValue;     //使能信号状态值
        PictureBox[] picS = new PictureBox[8];  //使能状态灯
        TextBox[] txt_prf = new TextBox[8];     //位置显示TextBox
        TextBox[] txt_enc = new TextBox[8];     //位置显示TextBox
        string pictrueServoStatus;
        string prfPostionStr;                   //位置TextBox变量名
        string encPostionStr;                   //位置TextBox变量名

        short chn;      //比较通道
        short pStatus;  //0:正在比较 1：比较完成
        int pCount;     //位置比较以输出次数
        short pFifo;    //当前空闲fifo
        short pFifoCount;   //当前空闲剩余空间
        short pBufCount;    //FPGA 中 FIFO 剩余空间

        short[] compareStatus1 = new short[2];
        int[] compareCount1 = new int[2];
        short axis;
        private void timer1_Tick(object sender, EventArgs e)
        {
            cardNo = Convert.ToInt16(txt_CardNo.Text);
            axis = Convert.ToInt16(cmb_AxisNo.SelectedIndex + 1);

            card0.GetPrfPosition();//位置读取
            card0.GetEncPosition();
            card0.GetHomeStatus(axis);
            card0.GetCaptureStatus();
            for (int i = 0; i < 8; i++)
            {
                txt_prf[i].Text = Convert.ToString(card0.PrfPosition[i]);
                txt_enc[i].Text = Convert.ToString(card0.EncPosition[i]);

            }
            try
            {
                //zedGraphPanel1.AddPoint("XY", card0.PrfPosition[0], card0.PrfPosition[1]);
            }
            catch { }
            for (short i = 0; i < 8; i++)
            {
                sRtn = gts.mc.GT_GetDo(0, gts.mc.MC_ENABLE, out servoValue);//读取使能状态
                if (((1 << i) & servoValue) == 0)
                {
                    picS[i].BackColor = Color.Red;
                }
                else
                {
                    picS[i].BackColor = Color.Green;
                }
            }
            txt_CaptureValuePos.Text = card0.CapturePositionValue[axis - 1].ToString();
            txt_CaptureStatus.Text = card0.CaptureStatus[axis - 1].ToString();
            txt_homeRun.Text = card0.HomeRunning[axis - 1].ToString();
            txt_homeStage.Text = card0.HomeStage[axis - 1].ToString();
            txt_homeError.Text = card0.HomeError[axis - 1].ToString();
            txt_capturePos.Text = card0.HomeCapturePos[axis - 1].ToString();
            txt_targetPos.Text = card0.HomeTargetPos[axis - 1].ToString();

            chn = Convert.ToInt16(txt_2DChannel.Text);        //0:HSIO0 1:HSIO1通道 
            sRtn = mc.GT_2DCompareStatus(cardNo, chn, out pStatus, out pCount, out pFifo, out pFifoCount, out pBufCount);
            txt_2dCompareStatusRun.Text = pStatus.ToString();
            txt_2dCompareStatusPcount.Text = pCount.ToString();
            txt_2dCompareStatusFreeFifo.Text = pFifo.ToString();
            txt_2dCompareStatusSpace.Text = pFifoCount.ToString();
            txt_2dCompareStatusFPGASpace.Text = pBufCount.ToString();

            sRtn = mc.GT_CompareStatus(cardNo, out compareStatus1[0], out compareCount1[0]);
            txt_1dCompareStatusRun.Text = compareStatus1[0].ToString();
            txt_1dCompareStatusPcount.Text = compareCount1[0].ToString();
            txt_1dCompareStatusRun2.Text = compareStatus1[1].ToString();
            txt_1dCompareStatusPcount2.Text = compareCount1[1].ToString();
        }

        short diType, doType;//输入输出信号类型
        short diIndex, doIndex;//输入输出索引
        int[] diValueEx = new int[3];//输入值
        int[] doValueEx = new int[2];//输入值
        int diValue, doValue;   //输入输出值
        int diStatus, doStatus;  //输入输出状态
        short diReverse, doReverse;//输入输出是否取反
        mc_cfg.TDiConfig tDiConfig;//输入取反判断
        mc_cfg.TDoConfig tDoConfig;//输出取反判断
        private void timer2_Tick(object sender, EventArgs e)
        {
            switch (cmb_diMode.SelectedIndex + 1)
            {
                case 1: diType = mc.MC_GPI; break;
                case 2: diType = mc.MC_HOME; break;
                case 3: diType = mc.MC_LIMIT_POSITIVE; break;
                case 4: diType = mc.MC_LIMIT_NEGATIVE; break;
                case 5: diType = mc.MC_ALARM; break;
                case 6: diType = mc.MC_ARRIVE; break;
            }
            diIndex = Convert.ToInt16(cmb_diIndex.SelectedIndex);//从0开始，单核最大15
            sRtn = mc_cfg.GT_GetDiConfig(cardNo, diType, diIndex, out tDiConfig);
            sRtn = mc.GT_GetDi(cardNo, diType, out diValue);    //本地io16路输入
            if ((1 << diIndex & diValue) == 0)
            {
                txt_diStatus.Text = "0";
            }
            else
            {
                txt_diStatus.Text = "1";
            }
            if (tDiConfig.reverse == 0)
            {
                txt_diReverse.Text = "正常";
            }
            else
            {
                txt_diReverse.Text = "取反";
            }
            /*本地io输出检测*/
            switch (cmb_doMode.SelectedIndex + 1)
            {
                case 1: doType = mc.MC_GPO; break;
                case 2: doType = mc.MC_ENABLE; break;
                case 3: doType = mc.MC_CLEAR; break;
            }

            doIndex = Convert.ToInt16(cmb_doIndex.SelectedIndex);

            sRtn = mc.GT_GetDo(cardNo, doType, out doValue);//本地io16路输出
            sRtn = mc_cfg.GT_GetDoConfig(cardNo, doType, doIndex, out tDoConfig);
            if (tDoConfig.reverse == 0)
            {
                txt_doReverse.Text = "正常";
            }
            else
            {
                txt_doReverse.Text = "取反";
            }
            if ((1 << doIndex & doValue) == 0)
            {
                txt_doStatus.Text = "0";
            }
            else
            {
                txt_doStatus.Text = "1";
            }

        }


        //tabControl 回零
        Thread threadHome;
        private void btn_homeStart_Click(object sender, EventArgs e)
        {
            /*设置回零参数*/
            short homeDir = 1;  //回零方向
            short indexDir = 1; //搜索index方向
            short homeEdge = 0; //回零home index 信号触发边沿
            double velHigh = 10;//寻找限位速度
            double velLow = 5;  //寻找home、index速度
            double acc = 1;  //加速度
            double dec = 1;  //减速度
            short smoothTime = 10;//平滑时间，运动加减速平滑
            int homeOffset = 0;//零点偏移设置
            int searchHomeDistance = 0;     //搜索零点距离，0表示最大距离搜索
            int searchIndexDistance = 0;    //搜索index距离，0表示最大距离搜索
            int escapeStep = 20000;//限位回零时找到限位后
            short mode = 11;//
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1); //回零轴
            mc.THomeStatus tHomeStatus = new mc.THomeStatus(); //回零状态
            cmb_moveDir.Invoke(new Action(() =>
            {
                switch (Convert.ToInt16(cmb_moveDir.SelectedIndex + 1))   //回零搜索方向
                {
                    case 1:
                        homeDir = 1;//1为正方向，-1 为负方向
                        break;
                    case 2:
                        homeDir = -1;
                        break;
                }
            }));
            cmb_indexDir.Invoke(new Action(() =>
            {
                switch (Convert.ToInt16(cmb_indexDir.SelectedIndex + 1))   //index搜索方向
                {
                    case 1:
                        indexDir = 1;//1为正方向，-1 为负方向
                        break;
                    case 2:
                        indexDir = -1;
                        break;
                }
            }));
            homeEdge = 0;
            velHigh = (double)nud_velH.Value;
            velLow = (double)nud_velL.Value;
            acc = 1;
            dec = 1;
            smoothTime = 10;
            homeOffset = 0;
            searchHomeDistance = 0;
            searchIndexDistance = 0;
            escapeStep = 20000;
            cmb_home.Invoke(new Action(() =>
            {
                switch (Convert.ToInt16(cmb_home.SelectedIndex + 1))   //mode
                {
                    case 1:
                        mode = mc.HOME_MODE_LIMIT;
                        break;
                    case 2:
                        mode = mc.HOME_MODE_LIMIT_HOME;
                        break;
                    case 3:
                        mode = mc.HOME_MODE_LIMIT_INDEX;
                        break;
                    case 4:
                        mode = mc.HOME_MODE_LIMIT_HOME_INDEX;
                        break;
                    case 5:
                        mode = mc.HOME_MODE_HOME;
                        break;
                    case 6:
                        mode = mc.HOME_MODE_HOME_INDEX;
                        break;
                    case 7:
                        mode = mc.HOME_MODE_INDEX;
                        break;
                }
            }));

            //回零线程
            if (threadHome == null)
            {
                threadHome = new Thread(() =>
                {
                    card0.SetHomeMode(axis, mode, velHigh, velLow, homeDir, indexDir);
                })
                { IsBackground = true };
                threadHome.Start();
            }
            else
            {
                threadHome.Abort();
                threadHome = new Thread(() =>
                {
                    card0.SetHomeMode(axis, mode, velHigh, velLow, homeDir, indexDir);
                })
                { IsBackground = true };
                threadHome.Start();
            }

        }

        private void btn_homeStop_Click(object sender, EventArgs e)
        {
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1); //停止轴
            card0.AxisStopSoomth(axis);
        }

        private void btn_setTrigger_Click(object sender, EventArgs e)
        {
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1);
            short captureMode = 1;
            short captureEdge = 0;
            switch (cmb_triggerMode.SelectedIndex)
            {
                case 0: captureMode = 1; break;//home捕获
                case 1: captureMode = 2; break;//index捕获
                case 2: captureMode = 3; break;//probe捕获
            }
            switch (cmb_CaptureEdge.SelectedIndex)
            {
                case 0: captureEdge = 0; break;
                case 1: captureEdge = 1; break;
            }
            bool command = card0.SetCaptureMode(axis, captureMode, captureEdge);
        }

        private void btn_clearTriggerStatus_Click(object sender, EventArgs e)
        {
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1);
            card0.ClearCaptureStatus(axis);
        }

        /// <summary>
        /// 基本运动
        /// </summary>
        //JOG运动
        //jog运动需要注意，由于一般通过事件MouseUp作为停止的条件
        //调用GT_Stop指令的平滑方式实现停止，GT_Stop指令减速度可通过配置文件profile选项中平滑停止减速度配置
        //也可调用指令GT_SetStopDec设置，急停减速度同理
        //但是在GT_SetJogPrm中的结构体中设置的加减速只用于JOG运动变速过程中。

        //正向JOG
        private void JOGPDown(object sender, MouseEventArgs e)
        {
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1);
            double velJ = (double)nud_vel1.Value;//jog运动通过vel的符号来改变方向
            double accJ = Convert.ToDouble(txt_jogAcc.Text.Trim());
            double decJ = Convert.ToDouble(txt_jogDec.Text.Trim());
            short smoothTimeJ = Convert.ToInt16(txt_jogSmoothtime.Text.Trim());//平滑系数 取值范围： [0, 1)
            card0.JOG(axis, velJ, accJ, decJ, smoothTimeJ);
        }

        private void JOGPUp(object sender, MouseEventArgs e)
        {
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1);
            card0.AxisStopSoomth(axis);
        }
        //负向JOG
        private void JOGNDown(object sender, MouseEventArgs e)
        {
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1);
            double velJ = -(double)nud_vel1.Value;//jog运动通过vel的符号来改变方向
            double accJ = Convert.ToDouble(txt_jogAcc.Text.Trim());
            double decJ = Convert.ToDouble(txt_jogDec.Text.Trim());
            short smoothTimeJ = Convert.ToInt16(txt_jogSmoothtime.Text.Trim());//平滑系数 取值范围： [0, 1)
            card0.JOG(axis, velJ, accJ, decJ, smoothTimeJ);
        }

        private void JOGNUp(object sender, MouseEventArgs e)
        {
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1);
            card0.AxisStopSoomth(axis);
        }

        //回零后，增量运动
        //通过prfPos规划位置的操作来控制增量位移命令，若是使用encPos实际位置，在加入螺距误差补偿功能会使运动出现累计误差。
        //平滑时间设置影响速度曲线的加速度段，smothTime值越大，加速段越平滑，加速时间对应增加。可以通过调试软件观察PrfVel（规划速度）波形效果。
        private void btn_moveInc_Click(object sender, EventArgs e)
        {

            double velI = (double)nud_velMoveInc.Value;
            double accI = Convert.ToDouble(txt_accInc.Text.Trim());
            double decI = Convert.ToDouble(txt_accInc.Text.Trim());
            short smoothTimeI = Convert.ToInt16(txt_smoothtimeInc.Text.Trim()); //平滑时间 取值范围：0-50ms
            int pos = Convert.ToInt32(txt_posInc.Text.Trim());
            card0.P2PInc(axis, velI, accI, smoothTimeI, pos);
        }

        private void btn_stopMoveInc_Click(object sender, EventArgs e)
        {
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1);
            card0.AxisStopSoomth(axis);
        }

        //回零后，绝对位置运动
        private void btn_moveAbs_Click(object sender, EventArgs e)
        {
            double velA = (double)nud_velMoveAbs.Value;
            double accA = Convert.ToDouble(txt_accAbs.Text.Trim());
            double decA = Convert.ToDouble(txt_accAbs.Text.Trim());
            short smoothTimeA = Convert.ToInt16(txt_smoothtimeAbs.Text.Trim()); //平滑时间 取值范围：0-50ms
            int pos = Convert.ToInt32(txt_posAbs.Text.Trim());
            card0.P2PAbs(axis, velA, accA, smoothTimeA, pos);
        }

        private void btn_stopMoveAbs_Click(object sender, EventArgs e)
        {
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1);
            card0.AxisStopSoomth(axis);
        }

        //等间距运动，也是操作prfPos（规划目标位置）
        Thread threadMoveInterval;
        private void btn_moveInterval_Click(object sender, EventArgs e)
        {
            int startPos = Convert.ToInt32(txt_moveIntervalStartPos.Text);
            int interval = Convert.ToInt32(txt_posInterval.Text);
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1);
            double vel = (double)nud_vel3.Value;
            int delayTime = Convert.ToInt32(txt_posIntervalDelayTime.Text);
            int time = Convert.ToInt32(txt_posIntervalTime.Text);
            threadMoveInterval = new Thread(() =>
            {
                card0.P2PInterval(axis, vel, interval, time, delayTime, startPos);
            });
            threadMoveInterval.IsBackground = true;
            threadMoveInterval.Start();

        }

        private void btn_moveIntervalStop_Click(object sender, EventArgs e)
        {
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1); //停止轴
            if (threadMoveInterval.IsAlive == true)
            {
                threadMoveInterval.Abort();
            }
            card0.AxisStopSoomth(axis);
        }

        //电子齿轮Gear运动，需要设置主从轴跟随参数
        //
        private void chk_gear_CheckedChanged(object sender, EventArgs e)
        {
            short axis = (short)(cmb_AxisNo.SelectedIndex + 1);
            short filter = Convert.ToInt16(txt_filter1.Text);   //滤波设置时间 单位 /250us
            short gear = (short)(cmb_gearMode.SelectedIndex + 1);   //跟随方式 1:编码器 2：规划器 3：轴输出
            short axisM = axis;   //主轴
            short axisF = Convert.ToInt16(this.cmb_gearAxis.SelectedIndex + 1); //从轴
            int slope = Convert.ToInt32(txt_gearSlope.Text);    //离合区
            int even = Convert.ToInt32(txt_gearEven.Text);   //齿轮比  从/主
            if (chk_gear.Checked == true)
            {
                chk_follow.Checked = false;
                if (axisM == axisF)
                {
                    MessageBox.Show("GEAR模式主轴与从轴轴号不能相同！");
                    chk_gear.Checked = false;
                }
                else
                {
                    switch (this.cmb_gearMode.SelectedIndex + 1)
                    {
                        case 1:
                            gear = mc.GEAR_MASTER_PROFILE;
                            break;
                        case 2:
                            gear = mc.GEAR_MASTER_ENCODER;
                            break;
                        case 3:
                            gear = mc.GEAR_MASTER_AXIS;
                            break;
                        default: break;
                    }
                    card0.Gear(axisM, axisF, 0, gear, even, slope, filter);
                }
            }
            else if (chk_gear.Checked == false)
            {
                axisF = Convert.ToInt16(this.cmb_gearAxis.SelectedIndex + 1); //从轴
                card0.SetPrfTrap(axisF);
            }
        }
        //电子凸轮
        private void chk_follow_CheckedChanged(object sender, EventArgs e)
        {
            short fifo = 0;
            short follow = (short)(cmb_followMode.SelectedIndex + 1);   //跟随方式
            short filter = Convert.ToInt16(txt_filter2.Text);
            short axisM = Convert.ToInt16(this.cmb_AxisNo.SelectedIndex + 1);   //主轴
            short axisF = Convert.ToInt16(this.cmb_followAxis.SelectedIndex + 1); //从轴
            int masterPostion = Convert.ToInt32(txt_masterPostion.Text);    //主轴位移
            double followPostion = Convert.ToDouble(txt_followPostion.Text);   //从轴位移  从/主
            if (chk_follow.Checked == true)
            {
                chk_gear.Checked = false;
                if (axisM == axisF)
                {
                    MessageBox.Show("FOLLOW模式主轴与从轴轴号不能相同！");
                    chk_follow.Checked = false;
                }
                else
                {
                    switch (this.cmb_followMode.SelectedIndex + 1)
                    {
                        case 1:
                            follow = mc.FOLLOW_MASTER_ENCODER;
                            break;
                        case 2:
                            follow = mc.FOLLOW_MASTER_PROFILE;

                            break;
                        case 3:
                            follow = mc.FOLLOW_MASTER_AXIS;
                            break;
                        default: break;
                    }
                    card0.Follow(axisM, axisF, follow, 0, masterPostion, followPostion, filter);// 0表示跟随方向：双向跟随 
                }
            }
            else if (chk_follow.Checked == false)
            {
                card0.SetPrfTrap(axisF);
            }
        }






        /// <summary>
        /// 插补运动
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        short crd = 1;//坐标系号：1-2，   单核支持2个插补坐标系，单卡支持4个插补坐标系。
        short fifo = 0; //fifo缓存区：0-1
        short coordinate_X;
        short coordinate_Y;
        short coordinate_Z;
        double pEncPos0, pEncPos1;
        private void btn_setCoordinate_Click(object sender, EventArgs e)
        {
            sRtn = mc.GT_GetPrfPos(cardNo, 1, out pEncPos0, 1, out pClock);
            sRtn = mc.GT_GetPrfPos(cardNo, 2, out pEncPos1, 1, out pClock);
            for (double i = 0; i < 50 * Math.PI;)
            {
                double r = 0.005 * i;
                double x = pEncPos0 + Math.Cos(i);
                double y = pEncPos1 + Math.Sin(i);
                i = i + 0.01 * Math.PI;
            }
            sRtn = mc.GT_GetPrfPos(cardNo, 1, out pEncPos0, 1, out pClock);
            sRtn = mc.GT_GetPrfPos(cardNo, 2, out pEncPos1, 1, out pClock);
            for (double i = 0; i < 50 * Math.PI;)
            {
                double r = 11.7 * i;
                double x = pEncPos0 + Math.Cos(i);
                double y = pEncPos1 + Math.Sin(i);
                i = i + 0.01 * Math.PI;
                lx.Add(x);
                ly.Add(y);
            }
            //建立坐标系
            crd = Convert.ToInt16(cmb_cbCrd.SelectedIndex + 1);
            fifo = Convert.ToInt16(cmb_cbFIFO.SelectedIndex);
            short dimension = Convert.ToInt16(txt_coordinateDimension.Text);
            coordinate_X = Convert.ToInt16(txt_X.Text);
            coordinate_Y = Convert.ToInt16(txt_Y.Text);
            coordinate_Z = Convert.ToInt16(txt_Z.Text);
            double synVel = Convert.ToDouble(txt_coordinateSynVel.Text);
            double synAcc = Convert.ToDouble(txt_coordinateSynAcc.Text);
            short[] coordinateAxis = new short[8];
            coordinateAxis[coordinate_X - 1] = 1;//x轴
            coordinateAxis[coordinate_Y - 1] = 2;//y轴
            coordinateAxis[coordinate_Z - 1] = 3;//z轴

            mc.TCrdPrm tCrdPrm = new mc.TCrdPrm();//坐标系结构体
            mc.TCrdData[] pLookAheadBuf = new mc.TCrdData[200];//前瞻结构体
            tCrdPrm.dimension = dimension;
            tCrdPrm.profile1 = coordinateAxis[0];//profile1-8表示轴号；  1，2，3表示对应X、Y、Z。
            tCrdPrm.profile2 = coordinateAxis[1];//如果XYZ对应456轴，则参数profile4 = 1，profile5 = 2，profile6 = 3；
            tCrdPrm.profile3 = coordinateAxis[2];
            tCrdPrm.profile4 = coordinateAxis[3];
            tCrdPrm.profile5 = coordinateAxis[4];
            tCrdPrm.profile6 = coordinateAxis[5];
            tCrdPrm.profile7 = coordinateAxis[6];
            tCrdPrm.profile8 = coordinateAxis[7];
            tCrdPrm.setOriginFlag = 1;  //是否设置坐标系原点偏移 1：设置 0：不设置
            tCrdPrm.originPos1 = 0;     //偏移
            tCrdPrm.originPos2 = 0;
            tCrdPrm.originPos3 = 0;
            tCrdPrm.originPos4 = 0;
            tCrdPrm.originPos5 = 0;
            tCrdPrm.originPos6 = 0;
            tCrdPrm.originPos7 = 0;
            tCrdPrm.originPos8 = 0;
            tCrdPrm.evenTime = 0;// 插补段最小匀速时间：0-32767
            tCrdPrm.synVelMax = synVel; //pulse/ms
            tCrdPrm.synAccMax = synAcc; //pulse/ms2
            sRtn = mc.GT_SetCrdPrm(cardNo, crd, ref tCrdPrm);//默认使用坐标系1，fifo0
            if (chk_Lookaheard.Checked == true)
            {
                sRtn = mc.GT_InitLookAhead(cardNo,
                                        crd,
                                        fifo,
                                        10, //t拐弯时间，越大越平滑，轨迹会有变化，选择合适值
                                        5,  //最大加速度限制
                                        200,//前瞻数据段，一般100-200
                                        ref pLookAheadBuf[0]);
            }
        }

        List<double> lx;
        List<double> ly;
        private void btn_addData_Click(object sender, EventArgs e)
        {
            short sRtn;
            //建立坐标系
            crd = Convert.ToInt16(cmb_cbCrd.SelectedIndex + 1);
            fifo = Convert.ToInt16(cmb_cbFIFO.SelectedIndex);
            sRtn = mc.GT_CrdClear(cardNo, crd, fifo);


        }

        private void btn_clearData_Click(object sender, EventArgs e)
        {
            sRtn = mc.GT_CrdClear(cardNo, crd, fifo);
        }

        Thread threadCrdStatus;
        private void btn_cbStart_Click(object sender, EventArgs e)
        {
            int pSpace; //插补缓存区剩余空间
            short pRun; //插补运动状态
            int pSegment, pUnSegment; //插补剩余段数
            double decSmoothStop;
            double decAbruptStop;
            double synVel; //插补合成速度
            sRtn = mc.GT_CrdData(cardNo, crd, System.IntPtr.Zero, fifo);//使用前瞻功能时，需要调用指令将前瞻缓存区指令压入运动缓存区
            short mask = 1;
            short option = 1;
            mask = 1;                           //bit0对应坐标系1，bit1对应坐标系2。
            //0：不启动该坐标系，1：启动该坐标系。
            option = 0;                         //bit0对应坐标系 1，bit1对应坐标系2。
            //0：启动坐标系中FIFO0的运动，1：启动坐标系中FIFO1的运动。                                       
            sRtn = mc.GT_CrdStart(cardNo, mask, option);
            System.Diagnostics.Stopwatch sp = new System.Diagnostics.Stopwatch();
            sp.Restart();
            if (threadCrdStatus == null)
            {
                threadCrdStatus = new Thread(() =>
                {
                    while (true)
                    {
                        sRtn = mc.GT_CrdSpace(cardNo, crd, out pSpace, fifo);
                        sRtn = mc.GT_CrdStatus(cardNo, crd, out pRun, out pSegment, fifo);
                        sRtn = mc.GT_GetCrdStopDec(cardNo, crd, out decSmoothStop, out decAbruptStop);
                        sRtn = mc.GT_GetCrdVel(cardNo, crd, out synVel);
                        sRtn = mc.GT_GetRemainderSegNum(cardNo, crd, out pUnSegment, fifo);
                        txt_cbSpace.Invoke(new Action(() =>
                        {
                            txt_cbSpace.Text = pSpace.ToString();
                            txt_cbRun.Text = pRun.ToString();
                            txt_cbSegment.Text = pSegment.ToString();
                            txt_cbUnSegment.Text = pUnSegment.ToString();
                            txt_cbSmoothStop.Text = decSmoothStop.ToString();
                            txt_cbAbruptStop.Text = decAbruptStop.ToString();
                            txt_cbSynVel.Text = synVel.ToString();
                        }));

                        if (pRun == 0)
                        {
                            sp.Stop();
                            MessageBox.Show(sp.Elapsed.TotalMilliseconds.ToString());
                        }
                    }
                });
                threadCrdStatus.Start();
                threadCrdStatus.IsBackground = true;
            }
        }

        private void btn_cbStop_Click(object sender, EventArgs e)
        {
            //也可以直接停止坐标系运动，在第9，10BIT
            sRtn = mc.GT_Stop(cardNo, 1 << (coordinate_X - 1), 0);
            sRtn = mc.GT_Stop(cardNo, 1 << (coordinate_Y - 1), 0);
            sRtn = mc.GT_Stop(cardNo, 1 << (coordinate_Z - 1), 0);
        }

        private void btn_addWatch_Click(object sender, EventArgs e)
        {
            //添加watch变量
            ushort type = Convert.ToUInt16(txt_WatchVar.Text);  //mc_cfg.WATCH_VAR_PRF_RUN = 6200 规划运动状态
            ushort index = Convert.ToUInt16(txt_WatchVar.Text); //1 表示轴1
            card0.AddWatchVar(type, index);
        }

        private void btn_addWatchEvent_Click(object sender, EventArgs e)
        {
            //添加watch事件
            mc_cfg.TWatchEvent tWatchEvent = new mc_cfg.TWatchEvent();
            mc_cfg.TWatchVar tWatchVar = new mc_cfg.TWatchVar();
            tWatchVar.type = Convert.ToUInt16(txt_WatchVar.Text); ;    //对照说明填写
            tWatchVar.index = Convert.ToUInt16(txt_WatchVar.Text);    //变量索引

            tWatchEvent.type = (ushort)mc_cfg.WATCH_EVENT_START;    //满足条件时开启
            tWatchEvent.var = tWatchVar;                            //变量作为条件
            tWatchEvent.loop = 0;//循环次数 0：无限
            tWatchEvent.condition = (ushort)mc_cfg.WATCH_CONDITION_EQ;//条件等于
            tWatchEvent.watchCount = 10000;//watch数据次数
            tWatchEvent.value = 1;//WATCH_VAR_PRF_RUN值 = 1 开始watch数据，即1轴规划运动中开始watch功能
            sRtn = mc_cfg.GT_AddWatchEvent(cardNo, ref tWatchEvent);
        }

        private void btn_startWatch_Click(object sender, EventArgs e)
        {
            //开启watch
            sRtn = mc_cfg.GT_WatchOn(0,
                                  0,//采用间隔
                                  0,// 0：静态模式，1：循环模式，2：动态模式
                                  0);//数据次数，0：不限次
        }

        private void btn_closeWatch_Click(object sender, EventArgs e)
        {
            //运动完成后关闭watch
            sRtn = mc_cfg.GT_WatchOff(0);
        }

        double[] pBuf1 = new double[10000];
        double[] pBuf2 = new double[10000];
        double[] pBuf3 = new double[10000];
        uint pReadCount;
        private void btn_printWatchData_Click(object sender, EventArgs e)
        {
            //数据读取
            sRtn = mc_cfg.GT_ReadWatch(cardNo, 1, out pBuf1[0], 10000, out pReadCount);//x轴位置
            sRtn = mc_cfg.GT_ReadWatch(cardNo, 2, out pBuf2[0], 10000, out pReadCount);//y轴位置
            sRtn = mc_cfg.GT_ReadWatch(cardNo, 3, out pBuf3[0], 10000, out pReadCount);//模拟量值
            sRtn = mc_cfg.GT_PrintWatch(cardNo, "watchData", 0, 10000);
        }

        private void btn_clearWatch_Click(object sender, EventArgs e)
        {
            sRtn = mc_cfg.GT_ClearWatch(0, 0);//0：清除所有
            //1：只清除变量
            //2：只清除事件
        }

        //new watch例子
        private void btn_Example_Click(object sender, EventArgs e)
        {
            int pSts;
            sRtn = mc_cfg.GT_ClearWatch(cardNo, 0);
            //添加watch变量
            //1轴规划运动状态
            mc_cfg.TWatchVar tWatchVar0 = new mc_cfg.TWatchVar();
            tWatchVar0.type = 6200; //宏定义mc_cfg.WATCH_VAR_PRF_RUN;6200
            tWatchVar0.index = 1;    //x轴轴号
            sRtn = mc_cfg.GT_AddWatchVar(cardNo, ref tWatchVar0);
            //1轴编码器位置
            mc_cfg.TWatchVar tWatchVar1 = new mc_cfg.TWatchVar();
            tWatchVar1.type = 30000; //mc_cfg.WATCH_VAR_ENC_POS;30000
            tWatchVar1.index = 1;    //x轴轴号
            sRtn = mc_cfg.GT_AddWatchVar(cardNo, ref tWatchVar1);
            //模拟量输入值
            mc_cfg.TWatchVar tWatchVar2 = new mc_cfg.TWatchVar();
            tWatchVar2.type = 33000; //mc_cfg.WATCH_VAR_AI; 33000模拟量输入
            tWatchVar2.index = 1;    //x轴轴号
            sRtn = mc_cfg.GT_AddWatchVar(cardNo, ref tWatchVar2);

            //设置启动watch条件
            mc_cfg.TWatchEvent tWatchEvent = new mc_cfg.TWatchEvent();
            tWatchEvent.type = (ushort)mc_cfg.WATCH_EVENT_START;//满足条件时开启
            tWatchEvent.var = tWatchVar0;//变量1 WATCH_VAR_PRF_RUN
            tWatchEvent.loop = 0;//循环次数 0：无限
            tWatchEvent.condition = (ushort)mc_cfg.WATCH_CONDITION_EQ;//条件等于
            tWatchEvent.watchCount = 10000;//watch数据次数
            tWatchEvent.value = 1;//WATCH_VAR_PRF_RUN值 = 1 开始watch数据，即1轴规划运动中开始watch功能
            sRtn = mc_cfg.GT_AddWatchEvent(cardNo, ref tWatchEvent);

            //开启watch
            sRtn = mc_cfg.GT_WatchOn(cardNo,
                                  0,//采用间隔
                                  0,// 0：静态模式，1：循环模式，2：动态模式
                                  0);//数据次数，0：不限次
            //开启点位运动
            gts.mc.TTrapPrm trap;
            sRtn = gts.mc.GT_PrfTrap(cardNo, 1);     //设置为点位运动，模式切换需要停止轴运动。
            //若返回值为 1：若当前轴在规划运动，请调用GT_Stop停止运动再调用该指令。
            sRtn = gts.mc.GT_GetTrapPrm(cardNo, 1, out trap);       /*读取点位运动参数（不一定需要）。若返回值为 1：请检查当前轴是否为 Trap 模式
                                                                    若不是，请先调用 GT_PrfTrap 将当前轴设置为 Trap 模式。*/
            trap.acc = 10;              //单位pulse/ms2
            trap.dec = 10;              //单位pulse/ms2
            trap.velStart = 0;           //起跳速度，默认为0。
            trap.smoothTime = 0;         //平滑时间，使加减速更为平滑。范围[0,50]单位ms。

            sRtn = gts.mc.GT_SetTrapPrm(cardNo, 1, ref trap);//设置点位运动参数。

            sRtn = gts.mc.GT_SetVel(cardNo, 1, 200);        //设置目标速度
            sRtn = gts.mc.GT_SetPos(cardNo, 1, 100000);        //设置目标位置
            sRtn = gts.mc.GT_Update(cardNo, 1 << (1 - 1));   //更新轴运动
            do
            {
                sRtn = gts.mc.GT_GetSts(cardNo, 1, out pSts, 1, out pClock);
            }
            while ((pSts & 0x0400) != 0);

            //运动完成后关闭watch
            sRtn = mc_cfg.GT_WatchOff(cardNo);

            //数据读取
            sRtn = mc_cfg.GT_ReadWatch(cardNo, 1, out pBuf1[0], 10000, out pReadCount);//x轴位置
            sRtn = mc_cfg.GT_ReadWatch(cardNo, 2, out pBuf2[0], 10000, out pReadCount);//y轴位置
            sRtn = mc_cfg.GT_ReadWatch(cardNo, 3, out pBuf3[0], 10000, out pReadCount);//模拟量值
            sRtn = mc_cfg.GT_PrintWatch(cardNo, "watchData", 0, 10000);
            sRtn = mc_cfg.GT_ClearWatch(cardNo, 0);

            //bin->debug目录下dataWatch.txt
        }

        #region 位置比较

        private void btn_HSOPulse_Click(object sender, EventArgs e)
        {
            short sRtn = 0;
            short channel = Convert.ToInt16(cmb_HSOChannel.SelectedIndex);        //0:HSIO0 1:HSIO1通道 二维比较模式下可以同时挂接两个通道，也可分开
            short outputType = Convert.ToInt16(cmb_HSOOutputType.SelectedIndex);     //0:脉冲 1：电平
            short level = Convert.ToInt16(cmb_HSOLevel.SelectedIndex);//0:引脚电平复位/不输出脉冲 1：引脚电平取反/输出脉冲
            short pulseWidth = Convert.ToInt16(txt_HSOPulseWith.Text);
            short index = Convert.ToInt16(cmb_HSOIndex.SelectedIndex);

            //sRtn += mc.GT_ComparePulse(cardNo,level,outputType,pulseWidth);
            sRtn += mc.GT_2DCompareStop(cardNo, channel);               //先停止比较输出
            sRtn += mc.GT_2DCompareMode(cardNo, channel, mc.COMPARE2D_MODE_2D);//设置为二维位置比较
            sRtn += mc.GT_2DComparePulse(cardNo, channel, level, outputType, pulseWidth);
            if (channel == 0)
            {
                sRtn = mc.GT_SetComparePort(cardNo, mc.COMPARE_PORT_HSIO, index, 0);
            }
            else if (channel == 1)
            {
                sRtn = mc.GT_SetComparePort(cardNo, mc.COMPARE_PORT_HSIO, 0, index);
            }

        }



        //二维位置比较
        //二维位置比较模块有两级FIFO，第一级包含1个FIFO，大小为512，也称为FPGA的FIFO；
        //第二级包含2个FIFO（分别为FIFO0和FIFO1），每个大小为2048，称为用户级FIFO;

        //设置比较模式
        private void btn_2DModeSet_Click(object sender, EventArgs e)
        {
            short sRtn = 0;
            short channel = Convert.ToInt16(txt_2DChannel.Text);        //0:HSIO0 1:HSIO1通道 二维比较模式下可以同时挂接两个通道，也可分开
            short mode = Convert.ToInt16(cmb_2dMode.SelectedIndex);     //COMPARE2D_MODE_2D = 1;COMPARE2D_MODE_1D = 0;
            sRtn += mc.GT_2DCompareStop(cardNo, channel);               //先停止比较输出

            sRtn += mc.GT_2DCompareMode(cardNo, channel, mode);         //设置位置比较输出模式
            mc.T2DComparePrm tComparePrm = new mc.T2DComparePrm();
            tComparePrm.encx = Convert.ToInt16(txt_2dCompareX.Text); // X 轴为轴
            tComparePrm.ency = Convert.ToInt16(txt_2dCompareY.Text); // Y 轴为轴
            tComparePrm.source = Convert.ToInt16(cmb_2dCompareSource.SelectedIndex);   //0:规划器  1:编码器 需要与配置文件encoder中的计数器类型一致
            tComparePrm.maxerr = Convert.ToInt16(txt_2dErrorBand.Text); // 最大误差Pulse
            tComparePrm.outputType = Convert.ToInt16(cmb_2dOutputType.SelectedIndex); // 输出类型脉冲
            tComparePrm.startLevel = 0;     // 无效参数
            tComparePrm.time = Convert.ToInt16(txt_2dPulseWidth.Text);         // 脉冲宽度 us
            tComparePrm.threshold = 0;      // 取默认值0,最优点计算阈值
            sRtn += mc.GT_2DCompareSetPrm(cardNo, channel, ref tComparePrm);

            if (chk_2dIOOutput.Checked == true)
            {
                sRtn = mc.GT_SetComparePort(cardNo, mc.MC_GPO, Convert.ToInt16(txt_2dIOIndex.Text), 0);
            }

            sRtn += mc.GT_2DCompareClear(cardNo, channel);
        }

        Thread threadData;//压数据线程
        private void btn_2DData_Click(object sender, EventArgs e)
        {
            short pStatus1;
            int pCount1;
            short pFifo1;
            short pFifoCount1;
            short pBufCount1;
            short sRtn1;
            //step1:启动位置比较
            short sRtn = 0;
            short channel = Convert.ToInt16(txt_2DChannel.Text);        //0:HSIO0 1:HSIO1通道 二维比较模式下可以同时挂接两个通道，也可分开

            sRtn += mc.GT_2DCompareStart(cardNo, channel);
            //step2:向fifo1中压入数据20000条
            mc.T2DCompareData[] compareData = new mc.T2DCompareData[2000];
            threadData = new Thread(() =>
            {
                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < 2000; j++)
                    {
                        compareData[j].px = i * 100000 + j * 50;
                        compareData[j].py = 0;
                    }

                    do
                    {
                        sRtn1 = mc.GT_2DCompareStatus(0, 0, out pStatus1, out pCount1, out pFifo1, out pFifoCount1, out pBufCount1);
                    } while (pFifoCount1 < 2000);
                    sRtn1 = mc.GT_2DCompareData(0, 0, 2000, ref compareData[0], pFifo1);//压入数据 
                }
            });
            threadData.IsBackground = true;
            threadData.Start();

        }

        private void btn_2DStart_Click(object sender, EventArgs e)
        {
            short channel = Convert.ToInt16(txt_2DChannel.Text);
            sRtn += mc.GT_2DCompareClear(cardNo, channel);
        }

        private void chk_2dIOOutput_CheckedChanged(object sender, EventArgs e)
        {
            short channel = Convert.ToInt16(txt_2DChannel.Text);        //0:HSIO0 1:HSIO1通道
            short index = Convert.ToInt16(txt_2dIOIndex.Text);
            if (chk_2dIOOutput.Checked == true)
            {
                lbl_ComparePortIndex.Visible = true;
                txt_2dIOIndex.Visible = true;
                if (channel == 0)
                {
                    sRtn = mc.GT_SetComparePort(cardNo, mc.COMPARE_PORT_GPO, index, 0);
                }
                else if (channel == 1)
                {
                    sRtn = mc.GT_SetComparePort(cardNo, mc.COMPARE_PORT_GPO, 0, index);
                }
            }
            else
            {
                lbl_ComparePortIndex.Visible = false;
                txt_2dIOIndex.Visible = false;
            }
        }
        #endregion

        private void btn_1DCompareFifoMode_Click(object sender, EventArgs e)
        {
            short sRtn = 0;
            short compareAxis = Convert.ToInt16(txt_1dCompareX.Text);                  //比较源
            short compareSource = Convert.ToInt16(cmb_1dCompareSource.SelectedIndex); //0：脉冲计数器 1：编码器
            short outputType = Convert.ToInt16(cmb_1dOutputType.SelectedIndex);    //0:脉冲 1：电平
            short level = Convert.ToInt16(cmb_1DLevel.SelectedIndex);//0:引脚电平复位/不输出脉冲 1：引脚电平取反/输出脉冲
            short pulseWidth = Convert.ToInt16(txt_1dPulseWidth.Text);
            short index = Convert.ToInt16(cmb_HSOIndex.SelectedIndex);

            sRtn += mc.GT_CompareStop(cardNo);               //先停止比较输出
            int[] buf1 = new int[11];//HSIO0输出点位
            for (int i = 0; i < 11; i++)
            {
                buf1[i] = 100 + i * 10000;
            }
            int[] buf2 = new int[1];//HSIO1i输出点位
            buf2[0] = 100;
            //for (int i = 0; i < 10; i++)
            //{
            //    buf2[i] = 100 + i * 10000;
            //}
            mc.GT_EncOff(cardNo, compareAxis);
            sRtn = mc.GT_SetComparePort(0, mc.COMPARE_PORT_GPO, 0, 1);//输出到GPO0；
            sRtn = gts.mc.GT_CompareData(cardNo,
                                         compareAxis, //编码器轴号
                                         compareSource, //比较源 0：脉冲计数器 1：编码器
                                         outputType, //hsio输出方式 0：脉冲 1：电平反转
                                         level, //HSIO 输出的初始电平
                                                //0：表示位置比较输出引脚初始电平为复位状态（恢复到初始化后的电平状态）；
                                                //1：表示位置比较输出引脚初始电平为取反状态（与初始化后的电平状态相反）。
                                         pulseWidth, //输出为脉冲时设置脉冲宽度：范围1-32767us
                                         ref buf1[0],//HSIO0 的比较位置缓冲区， 位置值为相对于调用该指令时的当前位置的偏移，必须是单调上升的正数序列或单调下降的负数序列
                                         Convert.ToInt16(buf1.Length), //pBuf1 的长度，最大值为 4096
                                         ref buf2[0], //HSIO1 的比较位置缓冲区， 位置值为相对于调用该指令时的当前位置的偏移，必须是单调上升的正数序列或单调下降的负数序列。且 pBuf1 和 pBuf2 的单调性必须相同
                                         Convert.ToInt16(buf2.Length));//pBuf2 的长度，最大值为 4096
        }


        private void btn_1DComparelinearMode_Click(object sender, EventArgs e)
        {

        }

        private void btn_SetDo_Click(object sender, EventArgs e)
        {
            switch (cmb_doMode.SelectedIndex + 1)
            {
                case 1: doType = mc.MC_GPO; break;
                case 2: doType = mc.MC_ENABLE; break;
                case 3: doType = mc.MC_CLEAR; break;
            }

            doIndex = Convert.ToInt16(cmb_doIndex.SelectedIndex + 1);
            sRtn = mc.GT_SetDoBit(cardNo, doType, doIndex, Convert.ToInt16(txt_doValueWrite.Text));
        }


        #region 本地模拟量操作
        //若端子板型号后缀带 -A 则支持本地模拟量输入 CN19-AIN接口带有8路精度12bit的模拟量输入和4路12bit非轴模拟量输出
        //PV型号控制卡和-V端子板，轴通道中带有精度16bit模拟量输出，如果不用模拟量控制轴（闭环控制），可作为模拟量输出使用
        private void btn_GetAI_Click(object sender, EventArgs e)
        {
            double[] adcVoltageValue = new double[8];//   adc电压采集值
            short[] adcValue = new short[8];//   adc电压采集值
            short adcChannel = Convert.ToInt16(cmb_AIChannel.SelectedIndex + 1);     //取值范围1-8
            sRtn = mc.GT_GetAdc(cardNo, 1, out adcVoltageValue[0], 8, out pClock); //读取模拟量电压值,一次读取8路
            sRtn = mc.GT_GetAdcValue(cardNo, 1, out adcValue[0], 8, out pClock);//读取模拟量电压转换值,一次读取8路
                                                                                //取值范围：[-26214, 26214]，对应的电压值为[-10,10]伏特
            txt_AIVoltage.Text = adcVoltageValue[adcChannel].ToString();
            txt_AIValue.Text = adcValue[adcChannel].ToString();
        }

        private void btn_SetAO_Click(object sender, EventArgs e)
        {
            short dacChannel = Convert.ToInt16(cmb_AOChannel.SelectedIndex + 1);     //取值范围1-12，1-8轴模拟量，9-12非轴模拟量
            short dacValue = Convert.ToInt16(txt_AOWrite.Text);//电压转换值
            sRtn = mc.GT_SetDac(cardNo, dacChannel, ref dacValue, 1);//一次读取1路，8路轴控接口-32768对应-10V，32767对应+10V。4路非轴接口0对应0V，32767对应+10V。
        }

        private void btn_GetAO_Click(object sender, EventArgs e)
        {
            short dacValue;   //读取电压转换值，范围参考设置
            short dacChannel = Convert.ToInt16(cmb_AOChannel.SelectedIndex + 1);     //取值范围1-12，1-8轴模拟量，9-12非轴模拟量
            sRtn = mc.GT_GetDac(cardNo, dacChannel, out dacValue, 1, out pClock);    //读取电压转换值
            txt_AOValue.Text = dacValue.ToString();                             //对应范围也可得到电压值
        }
        #endregion

        #region 拓展模块
        private void btn_extInital_Click(object sender, EventArgs e)
        {
            sRtn = gts.mc.GT_OpenExtMdl(cardNo, "gts.dll");  //拓展模块与gts卡函数都在gts.dll其中
            sRtn = gts.mc.GT_ResetExtMdl(cardNo);            //复位拓展模块
            sRtn = gts.mc.GT_LoadExtConfig(cardNo, "ExtModule.cfg");//加载拓展模块配置文件
            sRtn = gts.mc.GT_ClrSts(cardNo, 1, 8);
        }

        ushort pExtDi;
        private void btn_readDI_Click(object sender, EventArgs e)
        {
            short moduleNo = Convert.ToInt16(txt_ExtModuleNo.Text); //0-15
            short index = Convert.ToInt16(txt_diInputIndex.Text);   //0-15
            sRtn = mc.GT_GetExtIoBit(cardNo, moduleNo, index, out pExtDi);
            if (pExtDi == 0)
            {
                txt_readDI.Text = "0";
            }
            else
            {
                txt_readDO.Text = "1";
            }
        }

        ushort doValueRead;//读取ExtDo值
        private void btn_readDO_Click(object sender, EventArgs e)
        {
            short moduleNo = Convert.ToInt16(txt_ExtModuleNo.Text); //0-15
            short index = Convert.ToInt16(txt_diInputIndex.Text);   //0-15
            sRtn = mc.GT_GetExtDoValue(cardNo, moduleNo, out doValueRead);
            if ((1 << index & doValueRead) == 0)
            {
                txt_readDO.Text = "0";
            }
            else
            {
                txt_readDO.Text = "1";
            }
        }

        private void btn_writeDO_Click(object sender, EventArgs e)
        {
            short moduleNo = Convert.ToInt16(txt_ExtModuleNo.Text); //0-15
            short index = Convert.ToInt16(txt_diInputIndex.Text);   //0-15
            ushort doValue = Convert.ToUInt16(txt_writeDO.Text);
            sRtn = mc.GT_SetExtIoBit(cardNo, moduleNo, index, doValue);
            //sRtn = mc.GT_SetExtIoBit(cardNo, 0, 0, 0);
        }

        double extVoltage;//读取电压值
        ushort extValue;//读取电压转换值
        private void btn_readAI_Click(object sender, EventArgs e)
        {
            short moduleNo = Convert.ToInt16(txt_ExtModuleNo.Text); //0-15
            short channel = Convert.ToInt16(txt_aiInputIndex.Text); //0-5
            sRtn = mc.GT_GetExtAdVoltage(cardNo, moduleNo, channel, out extVoltage);
            sRtn = mc.GT_GetExtAdValue(cardNo, moduleNo, channel, out extValue);//vol = volMin+(value/65535)*(volMax-volMin)(配置文件中最大电压值和最小电压值)
            txt_readAI.Text = extVoltage.ToString();
            txt_readAIValue.Text = extValue.ToString();
        }

        double AOVoltage;
        ushort AOValue;
        private void btn_writeAO_Click(object sender, EventArgs e)
        {
            short moduleNo = Convert.ToInt16(txt_ExtModuleNo.Text); //0-15
            short channel = Convert.ToInt16(txt_aiInputIndex.Text); //0-3
            sRtn = mc.GT_SetExtDaVoltage(cardNo, moduleNo, channel, AOVoltage);
        }

        private void btn_writeAOValue_Click(object sender, EventArgs e)
        {
            short moduleNo = Convert.ToInt16(txt_ExtModuleNo.Text); //0-15
            short channel = Convert.ToInt16(txt_aiInputIndex.Text); //0-3
            sRtn = mc.GT_SetExtDaValue(cardNo, moduleNo, channel, AOValue);
        }
        #endregion


        #region datagridview设置
        //数据存入集合中
        List<string> interpolationNumber = new List<string>();
        List<string> interpolationMode = new List<string>();
        List<string> interpolationVelocity = new List<string>();
        List<string> interpolationAcc = new List<string>();
        List<string> endX = new List<string>();
        List<string> endY = new List<string>();
        List<string> endZ = new List<string>();
        List<string> centerX = new List<string>();
        List<string> centerY = new List<string>();
        List<string> centerZ = new List<string>();
        List<string> pointX = new List<string>();
        List<string> pointY = new List<string>();
        List<string> pointZ = new List<string>();
        List<string> dir = new List<string>();
        //绑定数据源表
        DataTable dt;
        public void DisplayTableHeader()
        {
            dt = new DataTable("插补数据");
            dt.Columns.Add(new DataColumn("编号", typeof(string)));//添加数据列
            dt.Columns.Add(new DataColumn("类型", typeof(string)));
            dt.Columns.Add(new DataColumn("终点X", typeof(string)));
            dt.Columns.Add(new DataColumn("终点Y", typeof(string)));
            dt.Columns.Add(new DataColumn("终点Z", typeof(string)));
            dt.Columns.Add(new DataColumn("圆心X", typeof(string)));
            dt.Columns.Add(new DataColumn("圆心Y", typeof(string)));
            dt.Columns.Add(new DataColumn("圆心Z", typeof(string)));
            dt.Columns.Add(new DataColumn("圆弧点X", typeof(string)));
            dt.Columns.Add(new DataColumn("圆弧点Y", typeof(string)));
            dt.Columns.Add(new DataColumn("圆弧点Z", typeof(string)));
            dt.Columns.Add(new DataColumn("圆弧方向", typeof(string)));
            dt.Columns.Add(new DataColumn("速度", typeof(string)));
            dt.Columns.Add(new DataColumn("加速度", typeof(string)));

            for (int i = 0; i < interpolationNumber.Count; i++)
            {
                DataRow dr = dt.NewRow();
                dr["编号"] = interpolationNumber[i].ToString();
                dr["类型"] = interpolationMode[i].ToString();
                dr["终点X"] = endX[i].ToString();
                dr["终点Y"] = endY[i].ToString();
                dr["终点Z"] = endZ[i].ToString();
                dr["圆心X"] = centerX[i].ToString();
                dr["圆心Y"] = centerY[i].ToString();
                dr["圆心Z"] = centerZ[i].ToString();
                dr["圆弧点X"] = pointX[i].ToString();
                dr["圆弧点Y"] = pointY[i].ToString();
                dr["圆弧点Z"] = pointZ[i].ToString();
                dr["圆弧方向"] = dir[i].ToString();
                dr["速度"] = interpolationVelocity[i].ToString();
                dr["加速度"] = interpolationAcc[i].ToString();
                dt.Rows.Add(dr);
            }
            dgv_InterpolationData.DataSource = dt;
        }
        #endregion

        //只是显示数据和将数据存入集合中                     
        short interpolationCrd = 1;  //坐标系号；
        short crdFifo = 0; //缓存区号；
        int num = 0;
        short circleDir;
        int mode;
        int xEnd;
        int yEnd;
        int zEnd;
        int xCenter;
        int yCenter;
        int zCenter;

        int xPoint;
        int yPoint;
        int zPoint;

        double synVel;
        double synAcc;
        double endVel;
        private void btn_AddInterpolationData_Click(object sender, EventArgs e)
        {
            mode = cmb_InterpolationMode.SelectedIndex;                 //插补数据类型

            xEnd = Convert.ToInt32(txt_InterpolationEndX.Text);         //插补终点X
            yEnd = Convert.ToInt32(txt_InterpolationEndY.Text);         //插补终点Y
            zEnd = Convert.ToInt32(txt_InterpolationEndZ.Text);         //插补终点Z
            xCenter = Convert.ToInt32(txt_InterpolationCenterX.Text);   //圆心坐标X
            yCenter = Convert.ToInt32(txt_InterpolationCenterY.Text);   //圆心坐标Y
            zCenter = Convert.ToInt32(txt_InterpolationCenterZ.Text);   //圆心坐标Z
            xPoint = Convert.ToInt32(txt_InterpolationPointX.Text);     //圆弧上坐标X
            yPoint = Convert.ToInt32(txt_InterpolationPointY.Text);     //圆弧上坐标Y
            zPoint = Convert.ToInt32(txt_InterpolationPointZ.Text);     //圆弧上坐标Z
            circleDir = Convert.ToInt16(cmb_InterpolationDir.SelectedIndex);//0：是顺时针，1：是逆时针

            synVel = Convert.ToDouble(txt_InterpolationVel.Text);       //插补速度
            synAcc = Convert.ToDouble(txt_InterpolationAcc.Text);       //插补加速度
            endVel = 0;                                                 //插补终点速度
            num++;
            string noneFlag = "none";
            switch (mode)            //判断插补模式        
            {
                case 0:
                    interpolationNumber.Add(num.ToString());
                    interpolationMode.Add("二维直线");
                    endX.Add(xEnd.ToString());
                    endY.Add(yEnd.ToString());
                    endZ.Add("none");    //未使用
                    centerX.Add(noneFlag);
                    centerY.Add(noneFlag);
                    centerZ.Add(noneFlag); //未使用
                    pointX.Add(noneFlag);
                    pointY.Add(noneFlag);
                    pointZ.Add(noneFlag); //未使用
                    dir.Add(noneFlag);
                    interpolationVelocity.Add(synVel.ToString());
                    interpolationAcc.Add(synAcc.ToString());
                    break;
                case 1: //二维圆弧插补
                    interpolationNumber.Add(num.ToString());
                    interpolationMode.Add("二维圆弧");
                    endX.Add(xEnd.ToString());
                    endY.Add(yEnd.ToString());
                    endZ.Add(noneFlag);    //未使用
                    centerX.Add(xCenter.ToString());
                    centerY.Add(yCenter.ToString());
                    centerZ.Add(noneFlag); //未使用
                    pointX.Add(noneFlag);
                    pointY.Add(noneFlag);
                    pointZ.Add(noneFlag);
                    dir.Add(circleDir.ToString());
                    interpolationVelocity.Add(synVel.ToString());
                    interpolationAcc.Add(synAcc.ToString());
                    break;
                case 2:
                    interpolationNumber.Add(num.ToString());
                    interpolationMode.Add("三维直线");
                    endX.Add(xEnd.ToString());
                    endY.Add(yEnd.ToString());
                    endZ.Add(zEnd.ToString());    //未使用
                    centerX.Add(noneFlag);
                    centerY.Add(noneFlag);
                    centerZ.Add(noneFlag); //未使用
                    pointX.Add(noneFlag);
                    pointY.Add(noneFlag);
                    pointZ.Add(noneFlag);
                    dir.Add(noneFlag);
                    interpolationVelocity.Add(synVel.ToString());
                    interpolationAcc.Add(synAcc.ToString());
                    break;
                case 3:
                    interpolationNumber.Add(num.ToString());
                    interpolationMode.Add("三维圆弧");
                    endX.Add(xEnd.ToString());
                    endY.Add(yEnd.ToString());
                    endZ.Add(zEnd.ToString());    //未使用
                    centerX.Add(xCenter.ToString());
                    centerY.Add(yCenter.ToString());
                    centerZ.Add(zCenter.ToString()); //未使用
                    pointX.Add(xPoint.ToString());
                    pointY.Add(yPoint.ToString());
                    pointZ.Add(zPoint.ToString());
                    dir.Add(circleDir.ToString());
                    interpolationVelocity.Add(synVel.ToString());
                    interpolationAcc.Add(synAcc.ToString());
                    break;
            }

            DisplayTableHeader();
            //DataGridViewRow row = new DataGridViewRow();
            //int rowIndex = this.dgv_InterpolationData.Rows.Add();
            //dgv_InterpolationData.Rows[rowIndex].Cells[0].Value = interpolationNumber[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[1].Value = interpolationMode[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[2].Value = endX[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[3].Value = endY[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[4].Value = endZ[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[5].Value = centerX[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[6].Value = centerY[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[7].Value = centerZ[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[8].Value = pointX[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[9].Value = pointY[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[10].Value = pointZ[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[11].Value = interpolationVelocity[rowIndex];
            //dgv_InterpolationData.Rows[rowIndex].Cells[12].Value = interpolationAcc[rowIndex];
        }

        //删除选中数据和集合中的数据
        private void btn_DeleteInterpolationData_Click(object sender, EventArgs e)
        {
            if (dgv_InterpolationData.SelectedRows.Count > 0)
            {
                dgv_InterpolationData.Rows.RemoveAt(dgv_InterpolationData.SelectedRows[0].Index);
                //dt.Rows.RemoveAt();

            }

        }


        private void button12_Click(object sender, EventArgs e)
        {
            sRtn = mc.GT_AxisOn(cardNo, gantryMaster);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            sRtn = mc.GT_AxisOff(cardNo, gantryMaster);
        }

        //GTS龙门模式
        short gantryMaster;
        short gantrySlave;
        int gantryErrLmt;   //误差保护
        private void btn_GantryMode_Click(object sender, EventArgs e)
        {
            //开环龙门初始化
            gantryMaster = Convert.ToInt16(cmb_GantryMaster.SelectedIndex + 1);   //主轴
            gantrySlave = Convert.ToInt16(cmb_GantrySlave.SelectedIndex + 1);     //从轴

            mc_cfg.TAxisConfig tAxisConfig = new mc_cfg.TAxisConfig();                  //从轴配置
            mc_cfg.TDoConfig tDoConfig = new mc_cfg.TDoConfig();
            mc_cfg.TStepConfig tStepConfig = new mc_cfg.TStepConfig();

            sRtn += mc_cfg.GT_GetAxisConfig(cardNo, gantrySlave, out tAxisConfig);
            tAxisConfig.prfMap = 4;//规划器挂接到主轴  prfMap按位设置
            sRtn += mc_cfg.GT_SetAxisConfig(cardNo, gantrySlave, ref tAxisConfig);

            sRtn += mc_cfg.GT_GetDoConfig(cardNo, mc.MC_ENABLE, gantrySlave, out tDoConfig);
            tDoConfig.axis = gantryMaster;
            sRtn += mc_cfg.GT_SetDoConfig(cardNo, mc.MC_ENABLE, gantrySlave, ref tDoConfig);//将从轴的使能信号挂接到主轴上

            sRtn += mc_cfg.GT_GetStepConfig(cardNo, gantrySlave, out tStepConfig);
            tStepConfig.active = 1;
            tStepConfig.axis = gantryMaster;
            sRtn += mc_cfg.GT_GetStepConfig(cardNo, gantrySlave, out tStepConfig);           //将从轴脉冲挂接到主轴上

            sRtn += mc.GT_ClrSts(cardNo, gantryMaster, 1);
            sRtn += mc.GT_ClrSts(cardNo, gantrySlave, 1);

            gantryErrLmt = Convert.ToInt16(txt_ErrLmt.Text);
            sRtn = mc.GT_SetGantryErrLmt(cardNo, gantryErrLmt);
            sRtn = mc.GT_EnableGantry(cardNo, gantryMaster, gantrySlave, 0, 0);
        }

        private void btn_DisGantryMode_Click(object sender, EventArgs e)
        {
            //关闭龙门
            gantryMaster = Convert.ToInt16(cmb_GantryMaster.SelectedIndex + 1);   //主轴
            gantrySlave = Convert.ToInt16(cmb_GantrySlave.SelectedIndex + 1);     //从轴

            mc_cfg.TAxisConfig tAxisConfig = new mc_cfg.TAxisConfig();            //从轴配置
            mc_cfg.TDoConfig tDoConfig = new mc_cfg.TDoConfig();
            mc_cfg.TStepConfig tStepConfig = new mc_cfg.TStepConfig();

            sRtn += mc_cfg.GT_GetStepConfig(cardNo, gantrySlave, out tStepConfig);
            tStepConfig.active = 1;
            tStepConfig.axis = gantrySlave;
            sRtn += mc_cfg.GT_GetStepConfig(cardNo, gantrySlave, out tStepConfig);

            sRtn += mc_cfg.GT_GetDoConfig(cardNo, mc.MC_ENABLE, gantrySlave, out tDoConfig);
            tDoConfig.axis = gantrySlave;
            sRtn += mc_cfg.GT_SetDoConfig(cardNo, mc.MC_ENABLE, gantrySlave, ref tDoConfig);

            sRtn += mc_cfg.GT_GetAxisConfig(cardNo, gantrySlave, out tAxisConfig);
            tAxisConfig.prfMap = gantrySlave;
            sRtn += mc_cfg.GT_SetAxisConfig(cardNo, gantrySlave, ref tAxisConfig);



            sRtn += mc.GT_ClrSts(cardNo, gantryMaster, 1);
            sRtn += mc.GT_ClrSts(cardNo, gantrySlave, 1);

            sRtn = mc.GT_DisableGantry(cardNo);     //龙门无效
        }

        private void btn_config1_Click(object sender, EventArgs e)
        {
            //此处通过修改配置文件修改
            mc_cfg.TAxisConfig tAxisConfig = new mc_cfg.TAxisConfig();
            mc_cfg.TDiConfig tDiConfig = new mc_cfg.TDiConfig();
            sRtn = mc_cfg.GT_GetAxisConfig(cardNo, axis, out tAxisConfig);
            sRtn = mc_cfg.GT_GetDiConfig(cardNo, mc.MC_ALARM, axis, out tDiConfig);
            if (cmb_configAlarm.SelectedIndex == 0)
            {
                tAxisConfig.alarmIndex = axis;  //默认将配置文件的报警信号为报警输入，报警索引对应轴号的索引
            }
            else
            {
                tAxisConfig.alarmIndex = -1;    //无效
            }
            if (cmb_configAlarmReverse.SelectedIndex == 0)
            {
                tDiConfig.reverse = 0;          //正常
            }
            else
            {
                tDiConfig.reverse = 1;          //取反
            }

            sRtn = mc_cfg.GT_SetDiConfig(cardNo, mc.MC_ALARM, axis, ref tDiConfig);
            commandHandlerMessageBoxGT("GT_SetDiConfig", sRtn);
            sRtn = mc_cfg.GT_SetAxisConfig(cardNo, axis, ref tAxisConfig);
            commandHandlerMessageBoxGT("GT_SetAxisConfig", sRtn);
        }

        private void btn_config2_Click(object sender, EventArgs e)
        {
            mc_cfg.TAxisConfig tAxisConfig = new mc_cfg.TAxisConfig();
            mc_cfg.TDiConfig tDiConfig = new mc_cfg.TDiConfig();
            sRtn = mc_cfg.GT_GetAxisConfig(cardNo, axis, out tAxisConfig);
            sRtn = mc_cfg.GT_GetDiConfig(cardNo, mc.MC_LIMIT_POSITIVE, axis, out tDiConfig);
            if (cmb_configPositive.SelectedIndex == 0)
            {
                tAxisConfig.limitPositiveIndex = axis;  //默认将配置文件的限位信号为限位输入，限位索引对应轴号的索引
            }
            else
            {
                tAxisConfig.limitPositiveIndex = -1;    //无效
            }
            if (cmb_configPositiveReverse.SelectedIndex == 0)
            {
                tDiConfig.reverse = 0;          //正常
            }
            else
            {
                tDiConfig.reverse = 1;          //取反
            }

            sRtn = mc_cfg.GT_SetDiConfig(cardNo, mc.MC_LIMIT_POSITIVE, axis, ref tDiConfig);
            commandHandlerMessageBoxGT("GT_SetDiConfig", sRtn);
            sRtn = mc_cfg.GT_SetAxisConfig(cardNo, axis, ref tAxisConfig);
            commandHandlerMessageBoxGT("GT_SetAxisConfig", sRtn);
        }

        private void btn_config3_Click(object sender, EventArgs e)
        {
            mc_cfg.TAxisConfig tAxisConfig = new mc_cfg.TAxisConfig();
            mc_cfg.TDiConfig tDiConfig = new mc_cfg.TDiConfig();
            sRtn = mc_cfg.GT_GetAxisConfig(cardNo, axis, out tAxisConfig);
            sRtn = mc_cfg.GT_GetDiConfig(cardNo, mc.MC_LIMIT_NEGATIVE, axis, out tDiConfig);
            if (cmb_configNegative.SelectedIndex == 0)
            {
                tAxisConfig.limitNegativeIndex = axis;  //默认将配置文件的限位信号为限位输入，限位索引对应轴号的索引
            }
            else
            {
                tAxisConfig.limitNegativeIndex = -1;    //无效
            }
            if (cmb_configNegativeReverse.SelectedIndex == 0)
            {
                tDiConfig.reverse = 0;          //正常
            }
            else
            {
                tDiConfig.reverse = 1;          //取反
            }

            sRtn = mc_cfg.GT_SetDiConfig(cardNo, mc.MC_LIMIT_NEGATIVE, axis, ref tDiConfig);
            commandHandlerMessageBoxGT("GT_SetDiConfig", sRtn);
            sRtn = mc_cfg.GT_SetAxisConfig(cardNo, axis, ref tAxisConfig);
            commandHandlerMessageBoxGT("GT_SetAxisConfig", sRtn);
        }

        private void btn_config4_Click(object sender, EventArgs e)
        {
            mc_cfg.TCountConfig tCountConfig = new mc_cfg.TCountConfig();
            sRtn = mc_cfg.GT_GetCountConfig(cardNo, mc.MC_ENCODER, axis, out tCountConfig);
            if (cmb_configEncDir.SelectedIndex == 0)
            {
                tCountConfig.reverse = 0;//正常
            }
            else
            {
                tCountConfig.reverse = 1;//取反
            }
            sRtn = mc_cfg.GT_SetCountConfig(cardNo, mc.MC_ENCODER, axis, ref tCountConfig);
            commandHandlerMessageBoxGT("GT_SetCountConfig", sRtn);
        }

        private void btn_config5_Click(object sender, EventArgs e)
        {
            mc_cfg.TCountConfig tCountConfig = new mc_cfg.TCountConfig();
            sRtn = mc_cfg.GT_GetCountConfig(cardNo, mc.MC_ENCODER, axis, out tCountConfig);
            if (cmb_configEncMode.SelectedIndex == 0)
            {
                tCountConfig.captureSource = 0;//外部编码器
            }
            else
            {
                tCountConfig.captureSource = 1;//脉冲计数器
            }
            sRtn = mc_cfg.GT_SetCountConfig(cardNo, mc.MC_ENCODER, axis, ref tCountConfig);
            commandHandlerMessageBoxGT("GT_SetCountConfig", sRtn);
        }

        private void btn_config6_Click(object sender, EventArgs e)
        {
            ////可以修改输入脉冲方向？
            //mc_cfg.TStepConfig tStepConfig = new mc_cfg.TStepConfig();
            //sRtn = mc_cfg.GT_GetStepConfig(cardNo, axis, out tStepConfig);
            //if (cmb_configEncDir.SelectedIndex == 0)
            //{
            //    tStepConfig.reverse = 0;  //不反转
            //}
            //else
            //{
            //    tStepConfig.reverse = 1;    //反转
            //}
            //sRtn = mc_cfg.GT_SetStepConfig(cardNo, axis, ref tStepConfig);
            mc_cfg.TStepConfig tStepConfig = new mc_cfg.TStepConfig();
            sRtn = mc_cfg.GT_GetStepConfig(cardNo, axis, out tStepConfig);
            if (cmb_configEncMode.SelectedIndex == 0)
            {
                tStepConfig.mode = 0;  //p+d
            }
            else
            {
                tStepConfig.mode = 1;  //CW/CCW
            }
            sRtn = mc_cfg.GT_SetStepConfig(cardNo, axis, ref tStepConfig);
            commandHandlerMessageBoxGT("GT_SetStepConfig", sRtn);
        }

        private void btn_config7_Click(object sender, EventArgs e)
        {
            mc_cfg.TProfileConfig tProfileConfig = new mc_cfg.TProfileConfig();
            sRtn = mc_cfg.GT_GetProfileConfig(cardNo, axis, out tProfileConfig);
            tProfileConfig.decSmoothStop = Convert.ToDouble(txt_smoothStopDec.Text);
            sRtn = mc_cfg.GT_SetProfileConfig(cardNo, axis, ref tProfileConfig);
            commandHandlerMessageBoxGT("GT_SetProfileConfig", sRtn);
        }

        private void btn_config8_Click(object sender, EventArgs e)
        {
            mc_cfg.TProfileConfig tProfileConfig = new mc_cfg.TProfileConfig();
            sRtn = mc_cfg.GT_GetProfileConfig(cardNo, axis, out tProfileConfig);
            tProfileConfig.decAbruptStop = Convert.ToDouble(txt_abruptStopDec.Text);
            sRtn = mc_cfg.GT_SetProfileConfig(cardNo, axis, ref tProfileConfig);
            commandHandlerMessageBoxGT("GT_SetProfileConfig", sRtn);
        }

        private void btn_config9_Click(object sender, EventArgs e)
        {
            mc_cfg.TAxisConfig tAxisConfig = new mc_cfg.TAxisConfig();
            sRtn = mc_cfg.GT_GetAxisConfig(cardNo, axis, out tAxisConfig);
            if (cmb_StopType.SelectedIndex == 0)
            {
                tAxisConfig.abruptStopIndex = Convert.ToInt16(txt_StopIO.Text);
                tAxisConfig.smoothStopIndex = -1;
            }
            else
            {
                tAxisConfig.abruptStopIndex = -1;
                tAxisConfig.smoothStopIndex = Convert.ToInt16(txt_StopIO.Text);
            }
            sRtn = mc_cfg.GT_SetAxisConfig(cardNo, axis, ref tAxisConfig);
            commandHandlerMessageBoxGT("GT_SetAxisConfig", sRtn);
        }

        //follow运动
        short axisFollowMaster;
        short axisSlave1, axisSlave2, axisSlave3;
        private void btn_prfFollow_Click(object sender, EventArgs e)
        {
            axisFollowMaster = Convert.ToInt16(cmb_FollowMaster.SelectedIndex + 1);//主轴
            axisSlave1 = Convert.ToInt16(cmb_FollowSlave1.SelectedIndex + 1);   //从轴1
            axisSlave2 = Convert.ToInt16(cmb_FollowSlave2.SelectedIndex + 1);   //从轴2
            axisSlave3 = Convert.ToInt16(cmb_FollowSlave3.SelectedIndex + 1);   //从轴3

            short dir1 = Convert.ToInt16(cmb_FollowDir1.SelectedIndex - 1); //跟随方向 -1：负向 0：双向 1：正向
            short dir2 = Convert.ToInt16(cmb_FollowDir2.SelectedIndex - 1);
            short dir3 = Convert.ToInt16(cmb_FollowDir3.SelectedIndex - 1);

            short type1 = Convert.ToInt16(cmb_FollowType1.SelectedIndex + 1);//跟随类型 1：编码器 2：规划器
            short type2 = Convert.ToInt16(cmb_FollowType2.SelectedIndex + 1);
            short type3 = Convert.ToInt16(cmb_FollowType3.SelectedIndex + 1);

            //3个轴跟随主轴
            sRtn = mc.GT_PrfFollow(cardNo, axisSlave1, dir1);//从轴1
            sRtn = mc.GT_SetFollowMaster(cardNo, axisSlave1, axisFollowMaster, type1, 0);
            sRtn = mc.GT_SetFollowEvent(cardNo, axisSlave1, mc.FOLLOW_EVENT_START, 1, 0);
            sRtn = mc.GT_SetFollowLoop(cardNo, axisSlave1, 0);// 设置循环次数为无限循环

            //3个轴跟随主轴
            sRtn = mc.GT_PrfFollow(cardNo, axisSlave2, dir2);//从轴1
            sRtn = mc.GT_SetFollowMaster(cardNo, axisSlave2, axisFollowMaster, type2, 0);
            sRtn = mc.GT_SetFollowEvent(cardNo, axisSlave2, mc.FOLLOW_EVENT_START, 1, 0);
            sRtn = mc.GT_SetFollowLoop(cardNo, axisSlave2, 0);// 设置循环次数为无限循环

            //3个轴跟随主轴
            sRtn = mc.GT_PrfFollow(cardNo, axisSlave3, dir3);//从轴1
            sRtn = mc.GT_SetFollowMaster(cardNo, axisSlave3, axisFollowMaster, type3, 0);
            sRtn = mc.GT_SetFollowEvent(cardNo, axisSlave3, mc.FOLLOW_EVENT_START, 1, 0);
            sRtn = mc.GT_SetFollowLoop(cardNo, axisSlave3, 0);// 设置循环次数为无限循环
        }

        Thread PressFollowData1;
        Thread PressFollowData2;
        Thread PressFollowData3;

        double[] dataFifo0 = new double[4096];
        int[] dataFifoM = new int[4096];
        private void btn_FollowData_Click(object sender, EventArgs e)
        {
            double prfVel;//规划速度
            short fifoSpace;
            short fifo;
            sRtn = mc.GT_FollowClear(cardNo, axisSlave1, 0);//清空FIFO1
            sRtn = mc.GT_FollowClear(cardNo, axisSlave2, 0);
            sRtn = mc.GT_FollowClear(cardNo, axisSlave3, 0);

            sRtn = mc.GT_FollowClear(cardNo, axisSlave1, 1);//清空FIFO2
            sRtn = mc.GT_FollowClear(cardNo, axisSlave2, 1);
            sRtn = mc.GT_FollowClear(cardNo, axisSlave3, 1);

            PressFollowData1 = new Thread(() =>
            {
                for (int i = 0; i < 256; i++)
                {
                    dataFifo0[i] = 200 + i * 200;
                    dataFifoM[i] = 200 + i * 200;
                } //数据应该提前处理好，此处举例 

                fifo = 0;
                for (int i = 0; i < 16; i++)
                {
                    if (i == 0)
                    {
                        sRtn = mc.GT_FollowData(cardNo, axisSlave1, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_NORMAL, fifo);
                    }
                    sRtn = mc.GT_FollowData(cardNo, axisSlave1, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_NORMAL, fifo);
                    sRtn = mc.GT_FollowSpace(cardNo, axisSlave1, out fifoSpace, fifo);

                }

                fifo = 1;
                for (int i = 16; i < 32; i++)
                {
                    if (i == 16)
                    {
                        sRtn = mc.GT_FollowData(cardNo, axisSlave1, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_CONTINUE, fifo);//第一段应该是continue段
                    }
                    sRtn = mc.GT_FollowData(cardNo, axisSlave1, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_EVEN, fifo);//第一段应该是continue段
                    sRtn = mc.GT_FollowSpace(cardNo, axisSlave1, out fifoSpace, fifo);
                }

                sRtn = mc.GT_FollowStart(cardNo, 1 << (axisSlave1 - 1), 0);//启动fifo1
                do
                {
                    sRtn = mc.GT_GetPrfVel(cardNo, axisSlave1, out prfVel, 1, out pClock);//规划速度不为0时切换
                } while (prfVel == 0);
                sRtn = mc.GT_FollowSwitch(cardNo, 1 << (axisSlave1 - 1));//fifo1执行完切换fifo2

                for (int i = 0; i < 127; i++)
                {
                    fifo = 0;
                    do
                    {
                        sRtn = mc.GT_FollowSpace(cardNo, axisSlave1, out fifoSpace, fifo);
                    } while (fifoSpace != 16);

                    for (int j = 32 + i * 32; j < 48 + i * 32; j++)
                    {
                        if (j == 32 + i * 32)
                        {
                            sRtn = mc.GT_FollowData(cardNo, axisSlave1, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_CONTINUE, fifo);//第一段应该是continue段
                            //sRtn = mc.GT_FollowSpace(cardNo, axisSlave1, out fifoSpace, fifo);
                        }
                        sRtn = mc.GT_FollowData(cardNo, axisSlave1, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_NORMAL, fifo);
                        //sRtn = mc.GT_FollowSpace(cardNo, axisSlave1, out fifoSpace, fifo);
                    }
                    sRtn = mc.GT_FollowSwitch(cardNo, 1 << (axisSlave1 - 1));

                    fifo = 1;
                    do
                    {
                        sRtn = mc.GT_FollowSpace(cardNo, axisSlave1, out fifoSpace, fifo);
                    } while (fifoSpace != 16);
                    for (int j = 48 + i * 32; j < 64 + i * 32; j++)
                    {
                        if (j == 48 + i * 32)
                        {
                            //sRtn = mc.GT_FollowSpace(cardNo, axisSlave1, out fifoSpace, fifo);
                            sRtn = mc.GT_FollowData(cardNo, axisSlave1, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_CONTINUE, fifo);//第一段应该是continue段
                        }
                        //sRtn = mc.GT_FollowSpace(cardNo, axisSlave1, out fifoSpace, fifo);
                        sRtn = mc.GT_FollowData(cardNo, axisSlave1, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_NORMAL, fifo);
                    }
                    sRtn = mc.GT_FollowSwitch(cardNo, 1 << (axisSlave1 - 1));
                }
            });
            PressFollowData1.IsBackground = true;
            PressFollowData1.Start();


            PressFollowData2 = new Thread(() =>
            {
                for (int i = 0; i < 256; i++)
                {
                    dataFifo0[i] = 200 + i * 200;
                    dataFifoM[i] = 200 + i * 200;
                } //数据应该提前处理好，此处举例 

                fifo = 0;
                for (int i = 0; i < 16; i++)
                {
                    if (i == 0)
                    {
                        sRtn = mc.GT_FollowData(cardNo, axisSlave2, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_NORMAL, fifo);
                    }
                    sRtn = mc.GT_FollowData(cardNo, axisSlave2, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_EVEN, fifo);
                    sRtn = mc.GT_FollowSpace(cardNo, axisSlave2, out fifoSpace, fifo);

                }

                fifo = 1;
                for (int i = 16; i < 32; i++)
                {
                    if (i == 16)
                    {
                        sRtn = mc.GT_FollowData(cardNo, axisSlave2, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_CONTINUE, fifo);//第一段应该是continue段
                    }
                    sRtn = mc.GT_FollowData(cardNo, axisSlave2, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_EVEN, fifo);//第一段应该是continue段
                    sRtn = mc.GT_FollowSpace(cardNo, axisSlave2, out fifoSpace, fifo);
                }

                sRtn = mc.GT_FollowStart(cardNo, 1 << (axisSlave2 - 1), 0);//启动fifo1
                do
                {
                    sRtn = mc.GT_GetPrfVel(cardNo, axisSlave2, out prfVel, 1, out pClock);//规划速度不为0时切换
                } while (prfVel == 0);
                sRtn = mc.GT_FollowSwitch(cardNo, 1 << (axisSlave2 - 1));//fifo1执行完切换fifo2

                for (int i = 0; i < 127; i++)
                {
                    fifo = 0;
                    do
                    {
                        sRtn = mc.GT_FollowSpace(cardNo, axisSlave2, out fifoSpace, fifo);
                    } while (fifoSpace != 16);

                    for (int j = 32 + i * 32; j < 48 + i * 32; j++)
                    {
                        if (j == 32 + i * 32)
                        {
                            sRtn = mc.GT_FollowData(cardNo, axisSlave2, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_CONTINUE, fifo);//第一段应该是continue段
                            //sRtn = mc.GT_FollowSpace(cardNo, axisSlave2, out fifoSpace, fifo);
                        }
                        sRtn = mc.GT_FollowData(cardNo, axisSlave2, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_NORMAL, fifo);
                        //sRtn = mc.GT_FollowSpace(cardNo, axisSlave2, out fifoSpace, fifo);
                    }
                    sRtn = mc.GT_FollowSwitch(cardNo, 1 << (axisSlave2 - 1));

                    fifo = 1;
                    do
                    {
                        sRtn = mc.GT_FollowSpace(cardNo, axisSlave2, out fifoSpace, fifo);
                    } while (fifoSpace != 16);
                    for (int j = 48 + i * 32; j < 64 + i * 32; j++)
                    {
                        if (j == 48 + i * 32)
                        {
                            //sRtn = mc.GT_FollowSpace(cardNo, axisSlave2, out fifoSpace, fifo);
                            sRtn = mc.GT_FollowData(cardNo, axisSlave2, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_CONTINUE, fifo);//第一段应该是continue段
                        }
                        //sRtn = mc.GT_FollowSpace(cardNo, axisSlave2, out fifoSpace, fifo);
                        sRtn = mc.GT_FollowData(cardNo, axisSlave2, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_NORMAL, fifo);
                    }
                    sRtn = mc.GT_FollowSwitch(cardNo, 1 << (axisSlave2 - 1));
                }
            });
            PressFollowData2.IsBackground = true;
            PressFollowData2.Start();


            PressFollowData3 = new Thread(() =>
            {
                for (int i = 0; i < 256; i++)
                {
                    dataFifo0[i] = 200 + i * 200;
                    dataFifoM[i] = 200 + i * 200;
                } //数据应该提前处理好，此处举例 

                fifo = 0;
                for (int i = 0; i < 16; i++)
                {
                    if (i == 0)
                    {
                        sRtn = mc.GT_FollowData(cardNo, axisSlave3, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_NORMAL, fifo);
                    }
                    sRtn = mc.GT_FollowData(cardNo, axisSlave3, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_EVEN, fifo);
                    sRtn = mc.GT_FollowSpace(cardNo, axisSlave3, out fifoSpace, fifo);

                }

                fifo = 1;
                for (int i = 16; i < 32; i++)
                {
                    if (i == 16)
                    {
                        sRtn = mc.GT_FollowData(cardNo, axisSlave3, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_CONTINUE, fifo);//第一段应该是continue段
                    }
                    sRtn = mc.GT_FollowData(cardNo, axisSlave3, dataFifoM[i], dataFifo0[i], mc.FOLLOW_SEGMENT_EVEN, fifo);//第一段应该是continue段
                    sRtn = mc.GT_FollowSpace(cardNo, axisSlave3, out fifoSpace, fifo);
                }

                sRtn = mc.GT_FollowStart(cardNo, 1 << (axisSlave3 - 1), 0);//启动fifo1
                do
                {
                    sRtn = mc.GT_GetPrfVel(cardNo, axisSlave3, out prfVel, 1, out pClock);//规划速度不为0时切换
                } while (prfVel == 0);
                sRtn = mc.GT_FollowSwitch(cardNo, 1 << (axisSlave3 - 1));//fifo1执行完切换fifo2

                for (int i = 0; i < 127; i++)
                {
                    fifo = 0;
                    do
                    {
                        sRtn = mc.GT_FollowSpace(cardNo, axisSlave3, out fifoSpace, fifo);
                    } while (fifoSpace != 16);

                    for (int j = 32 + i * 32; j < 48 + i * 32; j++)
                    {
                        if (j == 32 + i * 32)
                        {
                            sRtn = mc.GT_FollowData(cardNo, axisSlave3, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_CONTINUE, fifo);//第一段应该是continue段
                            //sRtn = mc.GT_FollowSpace(cardNo, axisSlave3, out fifoSpace, fifo);
                        }
                        sRtn = mc.GT_FollowData(cardNo, axisSlave3, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_NORMAL, fifo);
                        //sRtn = mc.GT_FollowSpace(cardNo, axisSlave3, out fifoSpace, fifo);
                    }
                    sRtn = mc.GT_FollowSwitch(cardNo, 1 << (axisSlave3 - 1));

                    fifo = 1;
                    do
                    {
                        sRtn = mc.GT_FollowSpace(cardNo, axisSlave3, out fifoSpace, fifo);
                    } while (fifoSpace != 16);
                    for (int j = 48 + i * 32; j < 64 + i * 32; j++)
                    {
                        if (j == 48 + i * 32)
                        {
                            //sRtn = mc.GT_FollowSpace(cardNo, axisSlave3, out fifoSpace, fifo);
                            sRtn = mc.GT_FollowData(cardNo, axisSlave3, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_CONTINUE, fifo);//第一段应该是continue段
                        }
                        //sRtn = mc.GT_FollowSpace(cardNo, axisSlave3, out fifoSpace, fifo);
                        sRtn = mc.GT_FollowData(cardNo, axisSlave3, dataFifoM[j], dataFifo0[j], mc.FOLLOW_SEGMENT_NORMAL, fifo);
                    }
                    sRtn = mc.GT_FollowSwitch(cardNo, 1 << (axisSlave3 - 1));
                }
            });
            PressFollowData3.IsBackground = true;
            PressFollowData3.Start();


        }

        private void btn_FollowStart_Click(object sender, EventArgs e)
        {

        }

        private void btn_FollowReset_Click(object sender, EventArgs e)
        {
            sRtn = mc.GT_Stop(cardNo, 1 << (axisFollowMaster), 0);
            sRtn = mc.GT_Stop(cardNo, 1 << (axisSlave1), 0);
            sRtn = mc.GT_FollowClear(cardNo, axisSlave1, 0);//清空FIFO1
            sRtn = mc.GT_FollowClear(cardNo, axisSlave2, 0);
            sRtn = mc.GT_FollowClear(cardNo, axisSlave3, 0);

            sRtn = mc.GT_FollowClear(cardNo, axisSlave1, 1);//清空FIFO2
            sRtn = mc.GT_FollowClear(cardNo, axisSlave2, 1);
            sRtn = mc.GT_FollowClear(cardNo, axisSlave3, 1);
            sRtn = gts.mc.GT_PrfTrap(cardNo, axisFollowMaster);
            sRtn = gts.mc.GT_PrfTrap(cardNo, axisSlave1);
            sRtn = mc.GT_ClrSts(cardNo, axisFollowMaster, 1);
            sRtn = mc.GT_ClrSts(cardNo, axisSlave1, 1);
        }

        private void groupBox25_Enter(object sender, EventArgs e)
        {

        }

        private void cmb_HSOChannel_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int P;
            sRtn = mc.GT_GetDi(0, mc.MC_ARRIVE, out P);
            textBox3.Text = P.ToString();
        }

        private void cmb_AxisNo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            short axis = Convert.ToInt16(cmb_AxisNo.SelectedIndex + 1); //轴号
            sRtn = mc.GT_PrfPt(cardNo, axis, 0);
            sRtn = mc.GT_PtData(cardNo, axis, 100, 10, 0, 0);
            sRtn = mc.GT_PtData(cardNo, axis, 300, 20, 1, 0);
            sRtn = mc.GT_PtData(cardNo, axis, 400, 30, 2, 0);
            sRtn = mc.GT_PtStart(cardNo, 1 << (axis - 1), 0);
        }

        private void btn_manuLeft_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            int pi, ai;
            pi = 0;
            ai = 0;
            sRtn = mc.GT_SetSoftLimit(0, 1, 100000, -100000);
            sRtn = mc.GT_GetSoftLimit(0, 1, out pi, out ai);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            int value;
            int currentValue;
            sRtn = mc.GT_GetDi(cardNo, mc.MC_GPI, out value);
            currentValue= value;
            Console.WriteLine(value);
            Task.Run(() =>
            {
                while (true)
                {
                    sRtn = mc.GT_GetDi(cardNo, mc.MC_GPI, out value);
                    
                    if(sRtn!=0)
                    {
                        break;
                    }
                    if (value != currentValue)
                    {
                        Console.WriteLine(value);
                    }
                    Thread.Sleep(1);
                }
            });
        }

        private void btn_CtrlGantryMode_Click(object sender, EventArgs e)
        {
            gantryMaster = Convert.ToInt16(cmb_GantryMaster.SelectedIndex + 1);   //主轴
            gantrySlave = Convert.ToInt16(cmb_GantrySlave.SelectedIndex + 1);     //从轴
            gantryErrLmt = Convert.ToInt16(txt_ErrLmt.Text); //跟随误差极限
            //将主轴配置成闭环模式
            mc_cfg.TControlConfig tControlConfig = new mc_cfg.TControlConfig();
            sRtn = mc_cfg.GT_GetControlConfig(cardNo, gantryMaster, out tControlConfig);

            tControlConfig.active = 1;
            tControlConfig.axis = gantryMaster;
            tControlConfig.encoder1 = gantryMaster;
            sRtn = mc_cfg.GT_SetControlConfig(cardNo, gantryMaster, ref tControlConfig);

            //将从轴配置成闭环模式，并且规划位置挂接到主轴
            mc_cfg.TControlConfig tControlConfig1 = new mc_cfg.TControlConfig();
            sRtn = mc_cfg.GT_GetControlConfig(cardNo, gantryMaster, out tControlConfig1);

            tControlConfig.active = 1;
            tControlConfig.axis = gantryMaster;
            tControlConfig.encoder1 = gantrySlave;
            sRtn = mc_cfg.GT_SetControlConfig(cardNo, gantrySlave, ref tControlConfig1);

            // 设置主轴的 DAC
            mc_cfg.TDacConfig tDacConfig = new mc_cfg.TDacConfig();
            sRtn = mc_cfg.GT_GetDacConfig(cardNo, gantryMaster, out tDacConfig);
            tDacConfig.active = 1;
            tDacConfig.control = gantryMaster;
            sRtn = mc_cfg.GT_SetDacConfig(cardNo, gantryMaster, ref tDacConfig);

            // 设置从轴的 DAC
            mc_cfg.TDacConfig tDacConfig1 = new mc_cfg.TDacConfig();
            sRtn = mc_cfg.GT_GetDacConfig(cardNo, gantrySlave, out tDacConfig1);
            tDacConfig.active = 1;
            tDacConfig.control = gantrySlave;
            sRtn = mc_cfg.GT_SetDacConfig(cardNo, gantrySlave, ref tDacConfig1);

            //获取主轴与从轴PID参数 
            mc.TPid tPid = new mc.TPid();
            sRtn = mc.GT_GetPid(cardNo, gantryMaster, 1, out tPid);
            tPid.kp = Convert.ToDouble(txt_MasterKp.Text);
            tPid.ki = Convert.ToDouble(txt_MasterKi.Text);
            tPid.kd = Convert.ToDouble(txt_MasterKd.Text);
            tPid.kvff = Convert.ToDouble(txt_MasterKvff.Text);
            tPid.kaff = Convert.ToDouble(txt_MasterKaff.Text);
            sRtn = mc.GT_SetPid(cardNo, gantryMaster, 1, ref tPid);

            mc.TPid tPid1 = new mc.TPid();
            sRtn = mc.GT_GetPid(cardNo, gantrySlave, 1, out tPid1);
            tPid.kp = Convert.ToDouble(txt_SlaveKp.Text);
            tPid.ki = Convert.ToDouble(txt_SlaveKi.Text);
            tPid.kd = Convert.ToDouble(txt_SlaveKd.Text);
            tPid.kvff = Convert.ToDouble(txt_SlaveKvff.Text);
            tPid.kaff = Convert.ToDouble(txt_SlaveKaff.Text);
            sRtn = mc.GT_SetPid(cardNo, gantrySlave, 1, ref tPid1);

            //在伺服使能之前应该先添加跟随误差保护，再确认是否飞车，随意保护龙门同步
            //伺服使能后若出现飞车，则需要通过调用GT_EncSns/dac指令来修改编码器计数方向 

            sRtn = mc.GT_SetGantryErrLmt(cardNo, gantryErrLmt);
            sRtn = mc.GT_EnableGantry(cardNo, gantryMaster, gantrySlave, -0.5, 0.5); //启动龙门同步，并配置两轴不同步补偿系数为-0.5 和 0.5

        }

        private void btn_wheelhandle_Click(object sender, EventArgs e)
        {
            short master = Convert.ToInt16(cmb_WheelMaster.SelectedIndex + 1);
            short slave = Convert.ToInt16(cmb_WheelSlave.SelectedIndex + 1);
            short masterEven = Convert.ToInt16(txt_WheelM.Text.Trim());
            short slaveEven = Convert.ToInt16(txt_WheelS.Text.Trim());
            sRtn = mc.GT_HandwheelInit(cardNo);
            sRtn = mc.GT_SetHandwheelStopDec(cardNo, slave, 1, 1);
            sRtn = mc.GT_StartHandwheel(cardNo, slave, master, masterEven, slaveEven, 1, 1, 1, 100, 1);
        }

        private void btn_CloseWheel_Click(object sender, EventArgs e)
        {
            short slave = Convert.ToInt16(cmb_WheelSlave.SelectedIndex + 1);
            sRtn = mc.GT_EndHandwheel(cardNo, slave);
        }

        private void btn_GantryStart_Click(object sender, EventArgs e)
        {
            short master = Convert.ToInt16(cmb_WheelMaster.SelectedIndex + 1);
            double velA = (double)nud_GantryVel.Value;
            double accA = Convert.ToDouble(txt_GantryAcc.Text.Trim());
            double decA = Convert.ToDouble(txt_GantryAcc.Text.Trim());
            short smoothTimeA = Convert.ToInt16(txt_GantrySmoothtime.Text.Trim()); //平滑时间 取值范围：0-50ms
            int pos = Convert.ToInt32(txt_GantryPos.Text.Trim());
            card0.P2PAbs(master, velA, accA, smoothTimeA, pos);
        }

        private void btn_GantryStop_Click(object sender, EventArgs e)
        {
            short master = Convert.ToInt16(cmb_WheelMaster.SelectedIndex + 1);
            card0.AxisStopSoomth(master);
        }
        Thread threadGantryHome;
        private void btn_GantryHome_Click(object sender, EventArgs e)
        {
            short axis = Convert.ToInt16(cmb_GantryMaster.SelectedIndex + 1);   //主轴
            short slave = Convert.ToInt16(cmb_GantrySlave.SelectedIndex + 1);     //从轴
            /*设置回零参数*/
            gts.mc.THomePrm tHomePrm;
            mc.THomeStatus pHomeStatus;
            short homeDir = 1;  //回零方向1为正方向，-1 为负方向
            short indexDir = 1; //搜索index方向1为正方向，-1 为负方向
            short homeEdge = 0; //回零home index 信号触发边沿
            double velHigh = 10;//寻找限位速度
            double velLow = 5;  //寻找home、index速度
            double acc = 1;  //加速度
            double dec = 1;  //减速度
            short smoothTime = 10;//平滑时间，运动加减速平滑
            int homeOffset = 0;//零点偏移设置
            int searchHomeDistance = 0;     //搜索零点距离，0表示最大距离搜索
            int searchIndexDistance = 0;    //搜索index距离，0表示最大距离搜索
            int escapeStep = 20000;//限位回零时找到限位后
            short mode = 30;//

            if (threadGantryHome != null)
            {
                threadGantryHome.Abort();
            }
            threadGantryHome = new Thread(() =>
            {
                //使用home回零或home+index回零，若轴停止在home点则需要先移开home点在开启回零。由实际情况确认。
                sRtn += gts.mc.GT_ClrSts(cardNo, 1, 8);
                sRtn += gts.mc.GT_ZeroGantryPos(cardNo, axis, slave);
                sRtn += gts.mc.GT_GetHomePrm(cardNo, axis, out tHomePrm);
                tHomePrm.mode = mode;           //回零方式
                tHomePrm.searchHomeDistance = 0;    //搜索限位距离，0为无限大
                tHomePrm.searchIndexDistance = 0;   //搜索index距离，0为无限大
                tHomePrm.moveDir = homeDir;       //回零方向
                tHomePrm.indexDir = indexDir;           //index搜索方向
                tHomePrm.velHigh = velHigh;            //搜索限位的速度
                tHomePrm.velLow = velLow;             //搜索原点、index的速度
                tHomePrm.smoothTime = 10;
                tHomePrm.acc = velHigh / 100;    //经验值
                tHomePrm.dec = velHigh / 100;
                tHomePrm.escapeStep = 10000;//限位回零后方式时第一次找到限位反向移动距离
                tHomePrm.homeOffset = 0;    //原点偏移 = 0
                sRtn += gts.mc.GT_GoHome(cardNo, axis, ref tHomePrm);//启动SmartHome回原点
                do
                {
                    sRtn += mc.GT_GetHomeStatus(cardNo, axis, out pHomeStatus);//获取回原点状态
                } while (pHomeStatus.run == 1 || pHomeStatus.stage != 100); // 等待搜索原点停止
                Thread.Sleep(1000);     //等待电机完全停止，时间由电机调试效果确定
                sRtn += gts.mc.GT_ZeroGantryPos(cardNo, axis, slave);
                Thread.Sleep(1000);     //等待电机完全停止，时间由电机调试效果确定
            })
            { IsBackground = true };
            threadGantryHome.Start();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            gantryMaster = Convert.ToInt16(cmb_GantryMaster.SelectedIndex + 1);   //主轴
            gantrySlave = Convert.ToInt16(cmb_GantrySlave.SelectedIndex + 1);     //从轴

            mc_cfg.TAxisConfig tAxisConfig = new mc_cfg.TAxisConfig();            //从轴配置
            mc_cfg.TDoConfig tDoConfig = new mc_cfg.TDoConfig();
            mc_cfg.TStepConfig tStepConfig = new mc_cfg.TStepConfig();

            sRtn += mc_cfg.GT_GetStepConfig(cardNo, gantrySlave, out tStepConfig);

            sRtn += mc_cfg.GT_GetDoConfig(cardNo, mc.MC_ENABLE, gantrySlave, out tDoConfig);

            sRtn += mc_cfg.GT_GetAxisConfig(cardNo, gantrySlave, out tAxisConfig);
        }



    }
}
