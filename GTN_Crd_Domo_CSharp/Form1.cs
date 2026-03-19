using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;
using static GTN.mc;
using static System.Collections.Specialized.BitVector32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GTN_Crd_Domo_CSharp
{
    public partial class Form1 : Form
    {
        public short rtn;       //声明返回值
        public short core1 = 1;
        uint PAbort_code1 = 0;
        byte slavenum = 0;      //500扩展模块个数
        byte[] bDoData = new byte[2]{0,0};       //定义500扩展模输出初值
        byte[] bDiData = new byte[4];           //定义500扩展模输入   
        //ushort length = 2;      //500扩展模输入输出长度
        Control[] button_DoEx, SCANIex, SCANI, Alarm, outputdo, label_ExtAI, textBox_ExtAO, button_EcDO, label_EcDI;     //声明按钮控件变量
        uint PdiValue, PdoValue;        //定义EcatAxis输入输出

        //string version = @"D:\zhang.jw-GEN\20230630\GTN_Crd_Domo_CSharp";
        bool aHead, newAhead, oldAhead = false;     //, watchOn, axisFlag

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            //COMBOBOX_AXISNUM.SelectedIndex = 0;
            //comboBox_HMCore.SelectedIndex = 0;
            //comboBox_HMMethod.SelectedIndex = 34;
            BUTTON_INITIAL_COORDINATE.Enabled = false;
            BUTTON_LINEAR_MOTION.Enabled = false;
            button_DoEx = new Control[16] { button_DoEx0, button_DoEx1, button_DoEx2, button_DoEx3, button_DoEx4, button_DoEx5, button_DoEx6,
                button_DoEx7, button_DoEx8, button_DoEx9, button_DoEx10, button_DoEx11, button_DoEx12, button_DoEx13, button_DoEx14, button_DoEx15 };       //扩展模块通用输出
            SCANIex = new Control[16] {SCANIex0, SCANIex1, SCANIex2, SCANIex3, SCANIex4, SCANIex5, SCANIex6,
                SCANIex7, SCANIex8, SCANIex9, SCANIex10, SCANIex11, SCANIex12, SCANIex13, SCANIex14, SCANIex15 };       //扩展模块通用输入
            SCANI = new Control[12] { SANI1, SANI2, SANI3, SANI4, SANI5, SANI6, SANI7, SANI8, SANI9, SANI10, SANI11, SANI12 };      //Ecat轴通用输入
            Alarm = new Control[18] { Alarm0, Alarm1, Alarm2, Alarm3, Alarm4, Alarm5, Alarm6, Alarm7, Alarm8, Alarm9, Alarm10, Alarm11, Alarm12, Alarm13, Alarm14, Alarm15, Alarm16, Alarm17 };//Ecat轴限位原点
            outputdo = new Control[16] { output0, output1, output2, output3, output4, output5, output6, output7, output8, output9, output10, output11, output12, output13, output14, output15 };//Ecat轴通用输出
            label_ExtAI = new Control[6] { label_ExtAI0, label_ExtAI1, label_ExtAI2, label_ExtAI3, label_ExtAI4, label_ExtAI5 };       //扩展模块模拟量输入
            textBox_ExtAO = new Control[6] { textBox_ExtAO0, textBox_ExtAO1, textBox_ExtAO2, textBox_ExtAO3, textBox_ExtAO4, textBox_ExtAO5 };
            button_EcDO = new Control[16] { button_EcDO0, button_EcDO1, button_EcDO2, button_EcDO3, button_EcDO4, button_EcDO5, button_EcDO6, button_EcDO7,
            button_EcDO8,button_EcDO9,button_EcDO10,button_EcDO11,button_EcDO12,button_EcDO13,button_EcDO14,button_EcDO15};
            label_EcDI = new Control[16] { label_EcDI0, label_EcDI1, label_EcDI2, label_EcDI3, label_EcDI4, label_EcDI5, label_EcDI6, label_EcDI7,
            label_EcDI8,label_EcDI9,label_EcDI10,label_EcDI11,label_EcDI12,label_EcDI13,label_EcDI14,label_EcDI15};
            short slaveM; 
            short slaveIO;
            rtn = GTN.mc.GTN_GetEcatSlaves(core1, out slaveM, out slaveIO);     //读取EtherCAT总线上伺服轴的个数和IO从站的信息
            slaveM = 3;     //初始化默认添加三个轴状态
            for (int i = 0; i < slaveM; i++)
            {
                btn_StsAdd_Click(sender, e);
            }
        }
        private void BUTTON_INITIAL_Click(object sender, EventArgs e)
        {
            short axis = Convert.ToInt16(COMBOBOX_AXISNUM.TabIndex + 1);
            rtn = GTN.mc.GTN_Open(5, 1);                //开卡
            if (rtn != 0)
            {
                MessageBox.Show("开卡失败");
            }
            rtn = GTN.mc.GTN_Reset(1);                  //复位核1
            rtn = GTN.mc.GTN_Reset(2);                  //复位核2（仅64轴卡需要调用）
            //总线初始化区域
            #region
            rtn = GTN.mc.GTN_TerminateEcatComm(1);      //通讯前需要将之前的通讯断开
            button_InitEcatComm_Click(sender, e);       // GTN_InitEcatComm: 加载Gecat.xml(Gecat.eni)
            short pStatus;
            short sCnt = 0;
            do
            {
                rtn = GTN.mc.GTN_IsEcatReady(1, out pStatus);
                Thread.Sleep(500);
                sCnt++;
            }
            while ((pStatus != 1 || rtn != 0)&&(sCnt<20));      //通讯在0.5s*20仍未准备好
            button_StartEcat_Click(sender, e);      //GTN_StartEcatComm: 开始启动通讯
            #endregion
            //加载cfg配置文件（Ecat卡一般可不加载）
            /*rtn = GTN.mc.GTN_LoadConfig(1, "gtn_core1.cfg");
            if (rtn != 0)
                MessageBox.Show("加载核1配置文件失败");
            rtn = GTN.mc.GTN_LoadConfig(2, "gtn_core2.cfg");
            if (rtn != 0)
                MessageBox.Show("加载核2配置文件失败");*/
            rtn = GTN.mc.GTN_ClrSts(1, axis, 12);       //之后需要清除状态
            rtn = GTN.mc.GTN_ZeroPos(1, axis, 12);      //最后清零（回零后需同步位置）
        }

        private void sleep(int v)
        {
            throw new NotImplementedException();
        }

        private void btnChangeEniPath_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = true;//该值确定是否可以选择多个文件
            dialog.Title = "请选择文件";
            dialog.Filter = "xml文件(*.xml)|*.xml|eni文件(*.eni)|*.eni";
            //file.Filter = "Excel(*.xlsx)|*.xlsx|Excel(*.xls)|*.xls";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                txtEniName.Text = dialog.FileName;
                if (txtEniName.Text != "")
                {
                    string fileName = txtEniName.Text;
                    string fileSuffix = System.IO.Path.GetExtension(fileName);
                    if (File.Exists(fileName))
                    {
                        if (fileSuffix == "eni")
                        {
                            File.Copy(fileName, System.Windows.Forms.Application.StartupPath + "//Gecat.eni", true);
                        }
                        else
                        {
                            File.Copy(fileName, System.Windows.Forms.Application.StartupPath + "//Gecat.xml", true);
                        }
                    }
                }
            }
        }

        private void BUTTON_INITIAL_COORDINATE_Click(object sender, EventArgs e)
        {
            GTN.mc.TCrdPrm crdprm1;
            crdprm1.dimension = 2;//坐标系的维数为4维
            crdprm1.synVelMax = 500;//最大合成速度为500
            crdprm1.synAccMax = 100;//最大合成加速度为100
            crdprm1.evenTime = 10;//最小匀速时间为50ms
            crdprm1.profile1 = 1;//规划器1对应X轴
            crdprm1.profile2 = 2;//规划器2对应Y轴
            crdprm1.profile3 = 0;//规划器3对应Z轴
            crdprm1.profile4 = 0;//规划器4对应A轴
            crdprm1.profile5 = 0;//规划器1对应X轴
            crdprm1.profile6 = 0;//规划器2对应Y轴
            crdprm1.profile7 = 0;//规划器3对应Z轴
            crdprm1.profile8 = 0;//规划器2对应A轴
            crdprm1.setOriginFlag = 1;//1表示需要用户指定坐标原点的规划位置
            crdprm1.originPos1 = 0;//1轴的规划位置为0
            crdprm1.originPos2 = 0;//2轴的规划位置为0
            crdprm1.originPos3 = 0;//3轴的规划位置为0
            crdprm1.originPos4 = 0;//2轴的规划位置为0
            crdprm1.originPos5 = 0;//1轴的规划位置为0
            crdprm1.originPos6 = 0;//2轴的规划位置为0
            crdprm1.originPos7 = 0;//3轴的规划位置为0
            crdprm1.originPos8 = 0;//2轴的规划位置为0

            rtn = GTN.mc.GTN_SetCrdPrm(1, 1, ref crdprm1);//建立1号坐标系
            if (rtn != 0)
            {
                DialogResult Question = System.Windows.Forms.MessageBox.Show("返回值错误",
                 "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            }
            BUTTON_LINEAR_MOTION.Enabled = true;
        }

        private void BUTTON_LINEAR_MOTION_Click(object sender, EventArgs e)
        {
            short core = 1;
            if (aHead == false)//aHead为假执行老前瞻插补，单位为步长（pulse），速度（pulse/ms），加速度（pulse/ms^2)
            {
                System.IntPtr[] pCrdData = new IntPtr[200];
                rtn = GTN.mc.GTN_LnXY(core, 1, 0, 20000, 10, 0.1, 0, 0);								 //压入第一段位置指令 
                rtn = GTN.mc.GTN_LnXY(core, 1, 20000, 20000, 10, 0.1, 0, 0);                           //压入第二段位置指令 
                rtn = GTN.mc.GTN_LnXY(core, 1, 20000, 0, 10, 0.1, 0, 0);								 //压入第三段位置指令  
                rtn = GTN.mc.GTN_LnXY(core, 1, 0, 0, 10, 0.1, 0, 0);									//压入第四段位置指令
                rtn = GTN.mc.GTN_CrdData(core, 1, pCrdData[0], 0);											//将前瞻缓存区中的数据压入控制器
            } else if (aHead == true)//aHead为真则执行新前瞻插补，单位为步长（mm），速度（mm/s），加速度（mm/s^2)
            {
                System.IntPtr[] pCrdData = new IntPtr[200];
                rtn = GXN.mc_la.GT_LnXYEx(1, 0, 20, 10, 100, 0, 0, 0);								 //压入第一段位置指令 
                rtn = GXN.mc_la.GT_LnXYEx(1, 20, 20, 10, 100, 0, 0, 0);								//压入第二段位置指令 
                rtn = GXN.mc_la.GT_LnXYEx(1, 20, 0, 10, 100, 0, 0, 0);								//压入第三段位置指令  
                rtn = GXN.mc_la.GT_LnXYEx(1, 0, 0, 10, 100, 0, 0, 0);								//压入第四段位置指令
                rtn = GXN.mc_la.GT_CrdDataEx(1, pCrdData[0], 0);									//将前瞻缓存区中的数据压入控制器
            }
            rtn = GTN.mc.GTN_CrdStart(1, 1, 0);														//启动插补运动
        }

        private void BUTTON_CLOSE_Click(object sender, EventArgs e)
        {
            rtn = GTN.mc.GTN_Stop(1, 0xFFF, 0xFFF);
        }

        private void BUTTON_HOME_Click(object sender, EventArgs e)
        {
            timer_EcatHM.Enabled = true;
            //程序演示了对第一个轴进行回原点的操作，用户可以同时完成多个轴的回原点操作。
            short sCore = Convert.ToInt16(comboBox_HMCore.Text);
            short sAxis = Convert.ToInt16(this.COMBOBOX_AXISNUM.Text);
            // 设置回零参数
            short sMethod = Convert.ToInt16(this.comboBox_HMMethod.Text);
            double dSpeed1 = Convert.ToDouble(this.textBox_HMSpeed1.Text);
            double dSpeed2 = Convert.ToDouble(this.textBox_HMSpeed2.Text);
            double dAcc = Convert.ToDouble(this.textBox_HMAcc.Text);
            Int32 i32Offset = Convert.ToInt32(this.textBox_HMOffset.Text);
            ushort probeFunc = 0;

            rtn = GTN.mc.GTN_SetHomingMode(sCore, sAxis, 6);
            if (rtn != 0)
                MessageBox.Show("GTN_SetHomingMode" + rtn.ToString());
            System.IntPtr[] ip = new IntPtr[2];
            rtn = GTN.mc.GTN_SetEcatHomingPrm(sCore, sAxis, sMethod, dSpeed1, dSpeed2, dAcc, i32Offset, probeFunc);
            if (rtn != 0)
            {
                ////将32位的int型写入到byte型数组里
                byte[] data1 = BitConverter.GetBytes(Convert.ToInt32(textBox_HMSpeed1.Text));
                //写6099 索引1
                rtn = GTN.mc.GTN_EcatSDODownload(sCore, (ushort)(sAxis - 1), 0x6099, 1, ref data1[0], 4, out PAbort_code1);
                if (PAbort_code1 != 0)
                {
                    MessageBox.Show("0x6099-1ERROR" + PAbort_code1.ToString());
                }
                data1 = BitConverter.GetBytes(Convert.ToInt32(textBox_HMSpeed2.Text));
                //写6099 索引2
                rtn = GTN.mc.GTN_EcatSDODownload(sCore, (ushort)(sAxis - 1), 0x6099, 2, ref data1[0], 4, out PAbort_code1);
                if (PAbort_code1 != 0)
                {
                    MessageBox.Show("0x6099-2ERROR" + PAbort_code1.ToString());
                }
                data1 = BitConverter.GetBytes(Convert.ToInt32(comboBox_HMMethod.Text));
                //写6098 
                rtn = GTN.mc.GTN_EcatSDODownload(sCore, (ushort)(sAxis - 1), 0x6098, 0, ref data1[0], 1, out PAbort_code1);
                if (PAbort_code1 != 0)
                {
                    MessageBox.Show("0x6098" + PAbort_code1.ToString());
                }
                data1 = BitConverter.GetBytes(Convert.ToInt32(textBox_HMAcc.Text));

                //写609A
                rtn = GTN.mc.GTN_EcatSDODownload(sCore, (ushort)(sAxis - 1), 0x609a, 0, ref data1[0], 4, out PAbort_code1);
                if (PAbort_code1 != 0)
                {
                    MessageBox.Show("acc" + PAbort_code1.ToString());
                }
                data1 = BitConverter.GetBytes(Convert.ToInt32(textBox_HMOffset.Text));

                //写607c
                rtn = GTN.mc.GTN_EcatSDODownload(sCore, (ushort)(sAxis - 1), 0x607c, 0, ref data1[0], 4, out PAbort_code1);
                if (PAbort_code1 != 0)
                {
                    MessageBox.Show("0x607c" + PAbort_code1.ToString());
                }
                Thread.Sleep(1000);
                rtn = GTN.mc.GTN_SetEcatHomingPrmEx(1, 1, ref sMethod, ref dSpeed1, ref dSpeed2, ref dAcc, ip[0], ref probeFunc);
                if (rtn != 0)
                    MessageBox.Show("GTN_SetEcatHomingPrmEx" + rtn.ToString());
            }
            // 启动回零
            rtn = GTN.mc.GTN_StartEcatHoming(sCore, sAxis);
        }
       
        //点位运动例程
        private void PTP(short s_core, short s_axis, int l_pos, double d_vel, double d_acc, double d_dec, short s_smooth)
        {
            GTN.mc.TTrapPrm trap;
            rtn = GTN.mc.GTN_PrfTrap(s_core, s_axis);
            rtn = GTN.mc.GTN_GetTrapPrm(s_core, s_axis, out trap);
            trap.acc = d_acc;
            trap.dec = d_dec;
            trap.smoothTime = s_smooth;
            rtn = GTN.mc.GTN_SetTrapPrm(s_core, s_axis, ref trap);
            rtn = GTN.mc.GTN_SetVel(s_core, s_axis, d_vel);
            rtn = GTN.mc.GTN_SetPos(s_core, s_axis, l_pos);         //默认为绝对运动
            rtn = GTN.mc.GTN_Update(s_core, 1 << (s_axis - 1));
        }
        private void BUTTON_NJOG_MouseUp(object sender, MouseEventArgs e)
        {
            rtn = GTN.mc.GTN_Stop(1, 0xff, 0xff);
        }
      

        private void BUTTON_PJOG_MouseUp(object sender, MouseEventArgs e)
        {
            rtn = GTN.mc.GTN_Stop(1, 0xff, 0xff);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            short run;
            int segment;
            UInt32 pClock;
            int[] sts = new int[32];
            double[] prfPos = new double[32];
            double[] encPos = new double[32];

            int rows = dataGridView_Sts.Rows.Count;//获取datagridview的总行数
            int columns = dataGridView_Sts.Columns.Count;
            for (int i_rows = 0; i_rows < rows; i_rows++)
            {
                rtn = GTN.mc.GTN_GetPrfPos(Convert.ToInt16(dataGridView_Sts.Rows[i_rows].Cells[0].Value.ToString()), Convert.ToInt16(dataGridView_Sts.Rows[i_rows].Cells[1].Value.ToString()), out prfPos[i_rows], 1, out pClock);
                rtn = GTN.mc.GTN_GetEncPos(Convert.ToInt16(dataGridView_Sts.Rows[i_rows].Cells[0].Value.ToString()), Convert.ToInt16(dataGridView_Sts.Rows[i_rows].Cells[1].Value.ToString()), out encPos[i_rows], 1, out pClock);
                rtn = GTN.mc.GTN_GetSts(Convert.ToInt16(dataGridView_Sts.Rows[i_rows].Cells[0].Value.ToString()), Convert.ToInt16(dataGridView_Sts.Rows[i_rows].Cells[1].Value.ToString()), out sts[i_rows], 1, out pClock); 
                // for (int i_columns = 0; i_columns < columns; i_columns++)
                {
                    dataGridView_Sts.Rows[i_rows].Cells[2].Value = prfPos[i_rows];
                    dataGridView_Sts.Rows[i_rows].Cells[3].Value = encPos[i_rows];
                    if ((sts[i_rows] & (1 << 1)) == 0)
                        dataGridView_Sts.Rows[i_rows].Cells[4].Style.BackColor = Color.Green;
                    else
                        dataGridView_Sts.Rows[i_rows].Cells[4].Style.BackColor = Color.Red;
                    if ((sts[i_rows] & (1 << 6)) == 0) 
                        dataGridView_Sts.Rows[i_rows].Cells[5].Style.BackColor = Color.Green;
                    else
                        dataGridView_Sts.Rows[i_rows].Cells[5].Style.BackColor = Color.Red;
                    if ((sts[i_rows] & (1 << 5)) == 0)
                        dataGridView_Sts.Rows[i_rows].Cells[6].Style.BackColor = Color.Green;
                    else
                        dataGridView_Sts.Rows[i_rows].Cells[6].Style.BackColor = Color.Red;
                    if ((sts[i_rows] & (1 << 11)) == 0)
                        dataGridView_Sts.Rows[i_rows].Cells[7].Style.BackColor = Color.Green;
                    else
                        dataGridView_Sts.Rows[i_rows].Cells[7].Style.BackColor = Color.Red;
                    if ((sts[i_rows] & (1 << 9)) == 0)
                        dataGridView_Sts.Rows[i_rows].Cells[10].Value = "上使能";
                    else
                        dataGridView_Sts.Rows[i_rows].Cells[10].Value = "下使能";
                        
                }
            }
            rtn = GTN.mc.GT_CrdStatus(1, out run, out segment, 0);               // 读取坐标系运动状态
            if (run == 0) { this.label_CrdStatus.Text = "静止"; }
            else { this.label_CrdStatus.Text = "运动"; }
            if (checkBox_EcatStatus.Checked == true)
            {
                short status;
                rtn = GTN.mc.GTN_IsEcatReady(core1, out status);
                label_EcatStatus.Text = status.ToString();
            }
            
        }

        private void radOldahead_CheckedChanged(object sender, EventArgs e)
        {
            if (radOldahead.Checked) //当单选框选中
            {
                if (oldAhead == false)  //判断状态，保证只建立一次前瞻
                {
                    GTN.mc.TCrdData[] crdData = new GTN.mc.TCrdData[200];// 定义前瞻缓存区内存区
                    rtn = GTN.mc.GTN_InitLookAhead(1, 1, 0, 5, 1, 200, ref crdData[0]);// 初始化坐标系1的FIFO0的前瞻模块
                    if (rtn == 0)
                    {
                        aHead = false;
                        oldAhead = true;//指令执行成功，标志位置起
                    } else
                    {
                        MessageBox.Show("前瞻初始化错误：" + rtn.ToString());
                        radOldahead.Checked = false;
                    }
                }
            } else if (radOldahead.Checked == false && oldAhead == false)
            {
                MessageBox.Show("前瞻已建立");
            }
        }
                    
        private void IDC_radNewahead_CheckedChanged(object sender, EventArgs e)
        {
            short core = 1;
            short crd = 1;
            short fifo = 0;
            int lookAheadNum = 200;
            //*****************************************************新前瞻标准使用方法*************************************************************
	        //初始化多轴前瞻模块
            if (radNewahead.Checked)
            {
                if (newAhead == false)
                {
                    GXN.mc_la.EMachineMode machineMode; //机床类型
                    GXN.mc_la.EVelSettingDef velDefineMode; //速度定义模式
                    int[] axisLimitMode = new int[8]; //轴限制模式
                    GXN.mc_la.EWorkLimitMode workLimitMode;  //工件坐标系限制模式
                    int[] axisFollowMode = new int[8]; //轴跟随模式
                    GXN.mc_la.TLookAheadParameter lookAheadPara;  //前瞻参数

                    machineMode = GXN.mc_la.EMachineMode.NORMAL_THREE_AXIS; //标准三轴机床
                    velDefineMode = GXN.mc_la.EVelSettingDef.NORMAL_DEF_VEL; //输入速度为三轴合成速度
                    workLimitMode = GXN.mc_la.EWorkLimitMode.WORK_LIMIT_VALID; //工件坐标系限制生效
                    for (int i = 0; i < 8; ++i)
                    {
                        axisLimitMode[i] = GXN.mc_la.AXIS_LIMIT_NONE; //轴限制不生效
                        axisFollowMode[i] = 0; //非跟随轴
                    }

                    lookAheadPara.lookAheadNum = lookAheadNum;
                    lookAheadPara.time = 1;//时间常数
                    lookAheadPara.radiusRatio = 50;//曲率参数
                    lookAheadPara.machineCfgFileName = "";
                    
                    lookAheadPara.vMax1 = 5000;	//轴最大速度限制
                    lookAheadPara.aMax1 = 100;//轴最大加速度限制
                    lookAheadPara.DVMax1 = 500;//轴跳变速度限制
                    lookAheadPara.axisRelation1 = 1;	//坐标系轴与前瞻轴一一映射
                    lookAheadPara.scale1 = 1000;	//脉冲当量

                    lookAheadPara.vMax2 = 5000;	//轴最大速度限制
                    lookAheadPara.aMax2 = 100;//轴最大加速度限制
                    lookAheadPara.DVMax2 = 500;//轴跳变速度限制
                    lookAheadPara.axisRelation2 = 2;	//坐标系轴与前瞻轴一一映射
                    lookAheadPara.scale2 = 1000;	//脉冲当量

                    lookAheadPara.vMax3 = 5000;	//轴最大速度限制
                    lookAheadPara.aMax3= 100;//轴最大加速度限制
                    lookAheadPara.DVMax3 = 500;//轴跳变速度限制
                    lookAheadPara.axisRelation3 = 3;	//坐标系轴与前瞻轴一一映射
                    lookAheadPara.scale3 = 1000;	//脉冲当量

                    lookAheadPara.vMax4 = 5000;	//轴最大速度限制
                    lookAheadPara.aMax4 = 100;//轴最大加速度限制
                    lookAheadPara.DVMax4 = 500;//轴跳变速度限制
                    lookAheadPara.axisRelation4 = 4;	//坐标系轴与前瞻轴一一映射
                    lookAheadPara.scale4 = 1000;	//脉冲当量

                    lookAheadPara.vMax5 = 5000;	//轴最大速度限制
                    lookAheadPara.aMax5 = 100;//轴最大加速度限制
                    lookAheadPara.DVMax5 = 500;//轴跳变速度限制
                    lookAheadPara.axisRelation5 = 5;	//坐标系轴与前瞻轴一一映射
                    lookAheadPara.scale5 = 1000;	//脉冲当量

                    lookAheadPara.vMax6 = 5000;	//轴最大速度限制
                    lookAheadPara.aMax6 = 100;//轴最大加速度限制
                    lookAheadPara.DVMax6 = 500;//轴跳变速度限制
                    lookAheadPara.axisRelation6 = 6;	//坐标系轴与前瞻轴一一映射
                    lookAheadPara.scale6 = 1000;	//脉冲当量

                    lookAheadPara.vMax7 = 5000;	//轴最大速度限制
                    lookAheadPara.aMax7 = 100;//轴最大加速度限制
                    lookAheadPara.DVMax7 = 500;//轴跳变速度限制
                    lookAheadPara.axisRelation7 = 7;	//坐标系轴与前瞻轴一一映射
                    lookAheadPara.scale7 = 1000;	//脉冲当量

                    lookAheadPara.vMax8 = 5000;	//轴最大速度限制
                    lookAheadPara.aMax8 = 100;//轴最大加速度限制
                    lookAheadPara.DVMax8 = 500;//轴跳变速度限制
                    lookAheadPara.axisRelation8 = 8;	//坐标系轴与前瞻轴一一映射
                    lookAheadPara.scale8 = 1000;	//脉冲当量

                    rtn = GXN.mc_la.GTN_SetupLookAheadCrd(core, crd, machineMode);//设置机床模式
                    //rtn += gts.mc_la.GT_SetAxisFollowModeLa(crd, axisFollowMode);//设置跟随模式
                    rtn += GXN.mc_la.GTN_SetAxisLimitModeLa(core, crd, ref axisLimitMode[0]);//设置轴限制模式
                    rtn += GXN.mc_la.GTN_SetAxisVelValidModeLa(core, crd, 0xF);//设置轴速度有效，按位设置，0xF表示前4个轴
                    GXN.mc_la.TPreStartPos pPreStartPos;
                    pPreStartPos.Pos1 = 0;
                    pPreStartPos.Pos2 = 0;
                    pPreStartPos.Pos3 = 0;
                    pPreStartPos.Pos4 = 0;
                    pPreStartPos.Pos5 = 0;
                    pPreStartPos.Pos6 = 0;
                    pPreStartPos.Pos7 = 0;
                    pPreStartPos.Pos8 = 0;
                    rtn += GXN.mc_la.GTN_InitLookAheadEx(core, crd, ref lookAheadPara, fifo, 0, ref pPreStartPos); //设置前瞻参数（需要放在最后设置）
                    if (rtn == 0)
                    {
                        aHead = true;
                        newAhead = true;
                    }
                    else
                    {
                        MessageBox.Show("新前瞻初始化错误：" + rtn.ToString());
                        radNewahead.Checked=false;
                    }
                }
            } else if (radNewahead.Checked == false && newAhead == true)
            {
                MessageBox.Show("新前瞻已建立");
            }
        }

        private void btn_StsAdd_Click(object sender, EventArgs e)
        {
            int iAxis = dataGridView_Sts.Rows.Count + 1;//获取datagridview的总行数
            dataGridView_Sts.Rows.Add("1", iAxis, "0.0", "0.0", "", "", "", "", "位置清零", "清除状态", "轴使能", "停止运动", "屏蔽报警");//添加行值
            for (int i = 4; i < 8; i++)
            {
                dataGridView_Sts.Rows[iAxis - 1].Cells[i].Style.BackColor = Color.Red;
            }
        }
       
        private void btn_StsDel_Click(object sender, EventArgs e)
        {
            try
            {
                int rowIndex = this.dataGridView_Sts.CurrentCell.RowIndex;//取得当前单元格所在的行的Index
                dataGridView_Sts.Rows.RemoveAt(rowIndex);//根据索引删除选中行
            }
            catch (Exception)
            {
                System.Windows.Forms.MessageBox.Show("无可删除的轴");
            }
        }
       
        private void button_StsClr_Click(object sender, EventArgs e)
        {
            dataGridView_Sts.Rows.Clear();
        }
      
        private void dataGridView_Sts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i_row = e.RowIndex;
            short s_core = Convert.ToInt16(dataGridView_Sts.Rows[i_row].Cells[0].Value);
            short s_axis = Convert.ToInt16(dataGridView_Sts.Rows[i_row].Cells[1].Value);
            if (e.ColumnIndex == 8)         //位置清零
                rtn = GTN.mc.GTN_ZeroPos(s_core, s_axis, 1);
            if (e.ColumnIndex == 9)         //清除状态
                rtn = GTN.mc.GTN_ClrSts(s_core, s_axis, 1);
            if (e.ColumnIndex == 10 )         //伺服使能
            {
                if(dataGridView_Sts.Rows[i_row].Cells[10].Value.ToString() == "上使能")
                    rtn = GTN.mc.GTN_AxisOn(s_core, s_axis);
                else
                    rtn = GTN.mc.GTN_AxisOff(s_core, s_axis);
            }
            if (e.ColumnIndex == 11)         //停止运动
                rtn = GTN.mc.GTN_Stop(s_core, 1 << (s_axis-1), 1 << (s_axis-1));
            if (e.ColumnIndex == 12)         //报警屏蔽
                rtn = GTN.mc.GTN_AlarmOff(s_core, s_axis);
        }

        private void PDORead_Click(object sender, EventArgs e)
        {
            short sCore = 1;
            ushort usStation = Convert.ToUInt16(PDO_Station.Text);
            ushort usIndex = ushort.Parse(PDO_Index.Text, System.Globalization.NumberStyles.HexNumber);
            byte bSubIndex = Convert.ToByte(PDO_SubIndex.Text);
            byte[] bRData = new byte[4];
            uint uiSize = Convert.ToUInt32(PDO_Size.Text);
            rtn = GTN.mc.GTN_GetEcatSlavePdo(sCore, usStation, usIndex, bSubIndex, out bRData[0], uiSize);
            //例: GTN.mc.GTN_GetEcatSlavePdo(1    , 0        , 6092   , 1        , out bData[0], 4     );//读取核1第一个从站的0x6092索引的第一个子索引的值,0x6092的大小为4
            this.RPDO_Data.Text = (BitConverter.ToInt32(bRData, 0)).ToString();
        }

        private void button_InitgL500_Click(object sender, EventArgs e)
        {
            rtn = GTN.glink.GT_GLinkInit(0);        //初始化模块
            if (rtn == 0)
            {
                rtn = GTN.glink.GT_GetGLinkOnlineSlaveNum(out slavenum);
                MessageBox.Show(slavenum + ("个模块初始化成功！"));
            }
            timer_gL500.Start();
        }

        private void timer_gL500_Tick(object sender, EventArgs e)
        {
            //gL500扩展模块
            short station = Convert.ToInt16(this.comboBox_SlaveNo.Text);
            if (slavenum > 0)       //如果检测到存在扩展模块
            {
                timerDiEx(station);        //定时器刷新获取gL500输入
                timerDoEx(station);        //定时器刷新获取gL500输出
            }
            short[] sExtAi = new short[6];
            rtn = GTN.glink.GT_GetGLinkAi(station, 0, out sExtAi[0], 1);        //获取gl500模拟量输入
            for (int i = 0; i < 6; i++)
            {
                label_ExtAI[i].Text = sExtAi[i].ToString();
            }
        }
        private void timerDiEx(short station)
        {
            ushort length = 4;
            rtn = GTN.glink.GT_GetGLinkDi(station, 0, out bDiData[0], length);
            label_DiData.Text = (bDiData[0] + bDiData[1] * 256).ToString();
            for (int j = 0; j < 2; j++)
            {
                for (int i = 0; i < 8; i++)
                {
                    if ((bDiData[j] & (1 << (i))) != 0)
                    {
                        SCANIex[i + j * 8].BackColor = Color.LightGreen;
                        SCANIex[i + j * 8].ForeColor = Color.Black;
                    }
                    else
                    {
                        SCANIex[i + j * 8].BackColor = Color.LightGray;
                        SCANIex[i + j * 8].ForeColor = Color.Black;
                    }
                }
               
            }
        }
        private void timerDoEx(short station)
        {
            ushort length = 2;
            rtn = GTN.glink.GT_GetGLinkDo(station, 0, ref bDoData[0], length);
            label_DoData.Text = (bDoData[0] + bDoData[1] * 256).ToString();
            for (int j = 0; j < 2; j++)
            {
                for (int i = 0; i < 8; i++)
                {
                    if ((bDoData[j] & (1 << i)) != 0)
                    {
                        button_DoEx[i + j * 8].BackColor = Color.LightGreen;
                    }
                    else
                    {
                        button_DoEx[i + j * 8].BackColor = Color.LightGray;
                    }
                }
            }
        }
        private void button_DoEx0_Click(object sender, EventArgs e)
        {
            short station = Convert.ToInt16(this.comboBox_SlaveNo.Text);
            System.Windows.Forms.Button tempbutton = sender as System.Windows.Forms.Button;
            for (short i = 0; i < 16; i++)
            {
                if (tempbutton.Name == button_DoEx[i].Name)
                {
                    if (button_DoEx[i].BackColor == Color.LightGray)
                    {
                        rtn = GTN.glink.GT_SetGLinkDoBit(station, i, 1);
                    }
                    else
                    {
                        rtn = GTN.glink.GT_SetGLinkDoBit(station, i, 0);
                    }

                }
            }
        }
        private void button_ExtAO_Click(object sender, EventArgs e)
        {
            short station = Convert.ToInt16(this.comboBox_SlaveNo.Text);
            short[] sExtDO = new short[6];
            for (int i = 0; i < 6; i++)
            {
                sExtDO[i] = Convert.ToInt16(textBox_ExtAO[i].Text);
            }
            rtn = GTN.glink.GT_SetGLinkAo(station, 0, ref sExtDO[0], 6);
        }
        private void timer_EcatAxis_Tick(object sender, EventArgs e)
        {
            //GNME六轴模块
            rtn = GTN.mc.GTN_GetEcatAxisDI(Convert.ToInt16(comboBox_EcatCore.Text), Convert.ToInt16(comboBox_EcatAxis.Text), out PdiValue);
            rtn = GTN.mc.GTN_GetEcatAxisDO(Convert.ToInt16(comboBox_EcatCore.Text), Convert.ToInt16(comboBox_EcatAxis.Text), out PdoValue);
            this.label_EcatAxisDi.Text = PdiValue.ToString();
            this.label_EcatAxisDo.Text = PdoValue.ToString();
            timerEcatAxisDi(PdiValue);
            timerEcatAxisLimitHome(PdiValue);
            timerEcatAxisDo(PdoValue);
        }

        private void button_EcatIOW_Click(object sender, EventArgs e)
        {
            short sCore = 1;
            ushort usSlave = Convert.ToUInt16(textBox_IOSlaveW.Text);
            ushort usOffset = Convert.ToUInt16(textBox_IoOffsetW.Text);
            ushort usSize = Convert.ToByte(textBox_IoSizeW.Text);
            //将32位的int型写入到byte型数组里
            byte[] bValue = BitConverter.GetBytes(Convert.ToInt32(textBox_IoValueW.Text));
            rtn = GTN.mc.GTN_EcatIOWriteOutput(sCore, usSlave, usOffset, usSize, ref bValue[0]);
        }

        private void button_EcatIOR_Click(object sender, EventArgs e)
        {
            short sCore = 1;
            ushort usSlave = Convert.ToUInt16(textBox_IOSlaveR.Text);
            ushort usOffset = Convert.ToUInt16(textBox_IoOffsetR.Text);
            ushort usSize = Convert.ToByte(textBox_IoSizeR.Text);
            //将32位的int型写入到byte型数组里
            byte[] bValue =new byte[4];
            rtn = GTN.mc.GTN_EcatIOReadInput(sCore, usSlave, usOffset, usSize, out bValue[0]);
            textBox_IoValueR.Text = BitConverter.ToInt32(bValue,0).ToString();
        }

        private void output0_Click(object sender, EventArgs e)
        {
            short sCore = Convert.ToInt16(comboBox_EcatCore.Text);
            short sAxis = Convert.ToInt16(comboBox_EcatAxis.Text);
            //Button tempbutton = sender as Button;
            System.Windows.Forms.Button tempbutton = sender as System.Windows.Forms.Button;
            for (short i = 0; i < 16; i++)
            {
                if (tempbutton.Name == outputdo[i].Name)
                {
                    if (outputdo[i].BackColor == Color.LightGreen)
                    {
                        rtn = GTN.mc.GTN_SetEcatAxisDOBit(sCore, sAxis,i , 1);
                    }
                    else
                    {
                        rtn = GTN.mc.GTN_SetEcatAxisDOBit(sCore, sAxis, i, 0);
                    }
                }
            }
        }
        private void button_EcatIOBitR_Click(object sender, EventArgs e)
        {
            short sCore = 1;
            ushort usSlave = Convert.ToUInt16(textBox_IOSlaveR.Text);
            ushort usOffset = Convert.ToUInt16(textBox_IoOffsetR.Text);
            ushort usIndex = Convert.ToUInt16(textBox_IoSizeR.Text);
            byte bValue;
            rtn = GTN.mc.GTN_EcatIOBitReadInput(sCore, usSlave, usOffset, usIndex, out bValue);
            textBox_IoValueR.Text = bValue.ToString();
        }

        private void button_StartCompare_Click(object sender, EventArgs e)
        {
            short core = 1;
            short station = 0;      //位置比较索引，从0开始
            short sDataType;        //设置输出功能类型的数据类型
            int sRow = dataGridView_CompareData.Rows.Count;     //获取总行数
            if (comboBox_dataType.Text == "HSO")     //根据输出通道类型不同
            {
                sDataType = MC_HSO;
            }
            else
            {
                sDataType = MC_GPO;
            }
            short sPosCompareIndex = Convert.ToInt16(comboBox_PosCompareIndex.Text);    //sPosCompareIndex=1与控制权HSO1绑定，sPosCompareIndex=2与控制权HSO2绑定
            short index = Convert.ToInt16(comboBox_compareIndex.Text);     //控制权起始硬件通道序号当类型为GPO时，index为comboBox_compareIndex所选索引
            short sPermit = (short)(1 << Convert.ToInt16(comboBox_permit.Items.IndexOf(comboBox_permit.Text)));      //控制权移交
            short count = 1;        //控制权起始硬件通道个数
            rtn = GTN_PosCompareStop(core, sPosCompareIndex);
            rtn = GTN_PosCompareClear(core, sPosCompareIndex);
            TPosCompareMode PosCompareMode;
            PosCompareMode.mode = Convert.ToInt16(comboBox_CompareMode.Items.IndexOf(comboBox_CompareMode.Text));
            PosCompareMode.dimension = Convert.ToInt16(comboBox_dimension.Text);
            PosCompareMode.outputMode = Convert.ToInt16(comboBox_outputMode.Items.IndexOf(comboBox_outputMode.Text));
            PosCompareMode.sourceX = Convert.ToInt16(comboBox_sourceX.Text);
            PosCompareMode.sourceY = Convert.ToInt16(comboBox_sourceY.Text);
            PosCompareMode.outputPulseWidth = Convert.ToUInt16(textBox_outputPulseWidth.Text);
            PosCompareMode.errorBand = Convert.ToUInt16(textBox_errorBand.Text);
            PosCompareMode.outputCounter = 1;       //保留参数
            PosCompareMode.sourceMode = 2;          //GENA的比较源只能填 2：辅助编码器
            rtn = GTN.mc.GTN_SetTerminalPermitEx(core, station, sDataType, ref sPermit, index, count);//对于GEN卡+扩展io板,核号填1.站号station填写0
            rtn = GTN.mc.GTN_SetPosCompareMode(core, sPosCompareIndex, ref PosCompareMode);
            string str_CM = comboBox_CompareMode.SelectedItem.ToString();
            string str_OM = comboBox_outputMode.SelectedItem.ToString();
            string str_DM = comboBox_dimension.SelectedItem.ToString();
            if (str_CM == "PSO")     //PSO模式下
            {
                TPosComparePsoPrm PosComparePsoPrm;
                PosComparePsoPrm.count = 1;
                PosComparePsoPrm.syncPos = Convert.ToUInt16(textBox_outputPulseWidth.Text);
                //PSO模式下无效参数
                PosComparePsoPrm.startPosX = 0;
                PosComparePsoPrm.startPosY = 0;
                PosComparePsoPrm.time = 0;
                short[] shorts = new short[20];
                PosComparePsoPrm.reserve = shorts;
                PosComparePsoPrm.hso = 0;
                PosComparePsoPrm.gpo = 0;
                rtn = GTN.mc.GTN_SetPosComparePsoPrm(core, sPosCompareIndex, ref PosComparePsoPrm);
            }
            else if ((str_CM == "FIFO") && (str_OM == "Pluse") && (str_DM == "1"))
            //FIFO模式 脉冲输出 一维位置比
            {
                TPosCompareData PosCompareData;
                PosCompareData.gpo = 0xffff;
                PosCompareData.hso = 0xffff;
                for (int iRow = 0; iRow < sRow; iRow++)
                {
                    PosCompareData.pos = Convert.ToInt32(dataGridView_CompareData.Rows[iRow].Cells[0].Value);
                    PosCompareData.segmentNumber = Convert.ToUInt32(iRow);
                    rtn = GTN_PosCompareData(core, sPosCompareIndex, ref PosCompareData);
                }
            }
            else if ((str_CM == "FIFO") && (str_OM == "Pluse") && (str_DM == "2"))
            //FIFO模式 脉冲输出 二维位置比较
            {
                TPosCompareData2D PosCompareData2D;
                PosCompareData2D.gpo = 0xffff;
                PosCompareData2D.hso = 0xffff;
                for (int iRow = 0; iRow < sRow; iRow++)
                {
                    PosCompareData2D.posX = Convert.ToInt32(dataGridView_CompareData.Rows[iRow].Cells[0].Value);
                    PosCompareData2D.posY = Convert.ToInt32(dataGridView_CompareData.Rows[iRow].Cells[1].Value);
                    PosCompareData2D.segmentNumber = Convert.ToUInt32(iRow);
                    rtn = GTN_PosCompareData2D(core, sPosCompareIndex, ref PosCompareData2D);
                }
            }
            else if ((str_CM == "FIFO") && (str_OM == "Level") && (str_DM == "1"))
            //FIFO模式 电平输出 一维位置比较
            {
                TPosCompareData PosCompareData;
                for (int iRow = 0; iRow < sRow; iRow++)
                {
                    PosCompareData.gpo = Convert.ToUInt16(((iRow % 2) == 0 ? 0xffff : 0));
                    PosCompareData.hso = Convert.ToUInt16(((iRow % 2) == 0 ? 0xffff : 0));
                    PosCompareData.pos = Convert.ToInt32(dataGridView_CompareData.Rows[iRow].Cells[0].Value);
                    PosCompareData.segmentNumber = Convert.ToUInt32(iRow);
                    rtn = GTN_PosCompareData(core, sPosCompareIndex, ref PosCompareData);
                }
            }
            else if ((str_CM == "FIFO") && (str_OM == "Level") && (str_DM == "2"))
            //FIFO模式 电平输出 二维位置比较
            {
                TPosCompareData2D PosCompareData2D;
                for (int iRow = 0; iRow < sRow; iRow++)
                {
                    PosCompareData2D.gpo = Convert.ToUInt16(((iRow % 2) == 0 ? 0xffff : 0));
                    PosCompareData2D.hso = Convert.ToUInt16(((iRow % 2) == 0 ? 0xffff : 0));
                    PosCompareData2D.posX = Convert.ToInt32(dataGridView_CompareData.Rows[iRow].Cells[0].Value);
                    PosCompareData2D.posY = Convert.ToInt32(dataGridView_CompareData.Rows[iRow].Cells[1].Value);
                    PosCompareData2D.segmentNumber = Convert.ToUInt32(iRow);
                    rtn = GTN_PosCompareData2D(core, sPosCompareIndex, ref PosCompareData2D);
                }
            }
            rtn = GTN_PosCompareStart(core, sPosCompareIndex);
        }

        private void comboBox_CompareMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str_CM = comboBox_CompareMode.SelectedItem.ToString();
            int xPos = 0;
            dataGridView_CompareData.Rows.Clear();
            switch (str_CM)
            {
                case "FIFO":
                    textBox_syncPos.Enabled = false;
                    if (comboBox_dimension.Text == "2")    //当维数为2且模式为FIFO时
                    {
                        dataGridView_CompareData.Columns[0].HeaderCell.Value = "XPos";
                        dataGridView_CompareData.Columns[1].HeaderCell.Value = "YPos";
                        dataGridView_CompareData.Columns[2].HeaderCell.Value = "段号";
                        //int iCPData = 100;//datagridview的总行数
                        for (int i = 0; i < 100; i++)
                        {
                            dataGridView_CompareData.Rows.Add(xPos, i, 0);//添加行值
                            xPos += 100;
                        }
                        break;
                    }
                    dataGridView_CompareData.Columns[0].HeaderCell.Value = "XPos";
                    dataGridView_CompareData.Columns[1].HeaderCell.Value = "段号";
                    dataGridView_CompareData.Columns[2].HeaderCell.Value = "";
                    for (int i = 0; i < 100; i++)
                    {
                        dataGridView_CompareData.Rows.Add(xPos, 0,"");//添加行值
                        xPos += 100;
                    }
                    break;
                case "Liner":
                    textBox_syncPos.Enabled = false;
                    break;
                case "PSO":
                    textBox_syncPos.Enabled = true; ;
                    dataGridView_CompareData.Rows.Clear();
                    break;
                default:
                    break;
            }
        }

        private void comboBox_dimension_SelectedIndexChanged(object sender, EventArgs e)
        {
            short s_DM = Convert.ToInt16(comboBox_dimension.Text);
            int xPos = 0;
            dataGridView_CompareData.Rows.Clear();
            if (textBox_syncPos.Enabled == false)
            {

                switch (s_DM)
                {
                    case 1:
                        dataGridView_CompareData.Columns[0].HeaderCell.Value = "XPos";
                        dataGridView_CompareData.Columns[1].HeaderCell.Value = "段号";
                        dataGridView_CompareData.Columns[2].HeaderCell.Value = "";
                        for (int i = 0; i < 100; i++)
                        {
                            dataGridView_CompareData.Rows.Add(xPos, 0, "");//添加行值
                            xPos += 100;
                        }
                        break;
                    case 2:
                        dataGridView_CompareData.Columns[0].HeaderCell.Value = "XPos";
                        dataGridView_CompareData.Columns[1].HeaderCell.Value = "YPos";
                        dataGridView_CompareData.Columns[2].HeaderCell.Value = "段号";
                        for (int i = 0; i < 100; i++)
                        {
                            dataGridView_CompareData.Rows.Add(xPos, 0, 0);//添加行值
                            xPos += 100;
                        }
                        break;
                    default:
                        break;
                }
            }

        }

        private void tabControl_Funtion_SelectedIndexChanged(object sender, EventArgs e)
        {
            // MessageBox.Show("tabControl_Funtion_SelectedIndexChanged");
            if (tabControl_Funtion.TabIndex == 0)
            {
                MessageBox.Show("tabControl_Funtion_Selected");
            }
        }

        private void button_CmpareStop_Click(object sender, EventArgs e)
        {
            short core = 1;
            short station = 0;      //位置比较索引，从0开始
            short sDataType;        //设置输出功能类型的数据类型
            short sPosCompareIndex = Convert.ToInt16(comboBox_PosCompareIndex.Text);
            short index = Convert.ToInt16(comboBox_compareIndex.Text);       //控制权起始硬件通道序号，当类型为HSO时，index设为1
            sDataType = MC_GPO;
            short sPermit = 0x1; ;      //控制权移交
            short count = 1;        //控制权起始硬件通道个数
            rtn = GTN_PosCompareStop(core, sPosCompareIndex);
            rtn = GTN_PosCompareClear(core, sPosCompareIndex);
            TPosCompareMode PosCompareMode;
            PosCompareMode.mode = Convert.ToInt16(comboBox_CompareMode.Items.IndexOf(comboBox_CompareMode.Text));
            PosCompareMode.dimension = Convert.ToInt16(comboBox_dimension.Text);
            PosCompareMode.outputMode = Convert.ToInt16(comboBox_outputMode.Items.IndexOf(comboBox_outputMode.Text));
            PosCompareMode.sourceX = Convert.ToInt16(comboBox_sourceX.Text);
            PosCompareMode.sourceY = Convert.ToInt16(comboBox_sourceY.Text);
            PosCompareMode.outputPulseWidth = Convert.ToUInt16(textBox_outputPulseWidth.Text);
            PosCompareMode.errorBand = Convert.ToUInt16(textBox_errorBand.Text);
            PosCompareMode.outputCounter = 1;       //保留参数
            PosCompareMode.sourceMode = 2;          //GENA的比较源只能填 2：辅助编码器
            rtn = GTN.mc.GTN_SetTerminalPermitEx(core, station, sDataType, ref sPermit, index, count);//对于GEN卡+扩展io板,核号填1.站号station填写0
            rtn = GTN.mc.GTN_SetPosCompareMode(core, sPosCompareIndex, ref PosCompareMode);
        }

        private void timerEcatAxisDi(uint PdiValue)
        {
            for (int i = 0; i < 12; i++)                                        //比如10进制的8             1000
            {                                                                   //移位然后按位比较 i=0时，   0000         按位&后等于0000即为0
                if ((PdiValue & (1 << (i + 18))) != 0)                          //移位然后按位比较 i=3时，   1000         按位&后等于1000即为8
                {
                    SCANI[i].BackColor = Color.LightGreen;
                    SCANI[i].ForeColor = Color.Black;
                }
                else
                {
                    SCANI[i].BackColor = Color.LightGray;
                    SCANI[i].ForeColor = Color.Black;
                }
            }
        }
        private void timerEcatAxisLimitHome(uint PdiValue)
        {
            for (int i = 0; i < 18; i++)                                       
            {                                                                  
                if ((PdiValue & (1 << i)) != 0)                                
                {
                    Alarm[i].BackColor = Color.LightGreen;
                    Alarm[i].ForeColor = Color.Black;
                }
                else
                {
                    Alarm[i].BackColor = Color.LightGray;
                    Alarm[i].ForeColor = Color.Black;
                }
            }
        }

        private void button_StopHoming_Click(object sender, EventArgs e)
        {
            short sCore = Convert.ToInt16(comboBox_HMCore.Text);
            short sAxis = Convert.ToInt16(this.COMBOBOX_AXISNUM.Text);
            rtn = GTN.mc.GTN_StopEcatHoming(sCore, sAxis);
            rtn = GTN.mc.GTN_SetHomingMode(sCore, sAxis, 8);
        }

        private void timerEcatAxisDo(uint PdoValue)
        {
            for (int i = 0; i < 16; i++)
            {
                if ((PdoValue & (1 << i)) != 0)
                {
                    outputdo[i].BackColor = Color.LightGray;
                }
                else
                {
                    outputdo[i].BackColor = Color.LightGreen;
                }

            }
        }
        private void timer_EcatHM_Tick(object sender, EventArgs e)
        {
            ushort usHomingStatus;
            ushort usDrvMode;

            rtn = GTN.mc.GTN_GetEcatHomingStatus(Convert.ToInt16(comboBox_HMCore.Text), Convert.ToInt16(COMBOBOX_AXISNUM.Text), out usHomingStatus);
            label_HomingStatus.Text = usHomingStatus.ToString();
            rtn = GTN.mc.GTN_GetEcatAxisMode(Convert.ToInt16(comboBox_HMCore.Text), Convert.ToInt16(COMBOBOX_AXISNUM.Text), out usDrvMode);
            label_AxisMode.Text = usDrvMode.ToString();
        }

        private void button_Terminate_Click(object sender, EventArgs e)
        {
            rtn = GTN.mc.GTN_TerminateEcatComm(1);
            if (rtn == 0)
                GetEcatSlaves();
        }

        private void button_CloseCard_Click(object sender, EventArgs e)
        {
            rtn = GTN.mc.GTN_Close();
        }

        private void button_EcDO0_Click(object sender, EventArgs e)
        {
            short sCore = 1;
            ushort usSlave = Convert.ToUInt16(textBox_IOSlaveW.Text);
            ushort usOffset = Convert.ToUInt16(textBox_IoOffsetW.Text);
            System.Windows.Forms.Button tempbutton = sender as System.Windows.Forms.Button;
            for (ushort i = 0; i < 16; i++)
            {
                if (tempbutton.Name == button_EcDO[i].Name)
                {
                    if (button_EcDO[i].BackColor == Color.LightGreen)
                    {
                        rtn = GTN.mc.GTN_EcatIOBitWriteOutput(sCore, usSlave, usOffset, i, 0);
                    }
                    else
                    {
                        rtn = GTN.mc.GTN_EcatIOBitWriteOutput(sCore, usSlave, usOffset, i, 1);
                    }
                }
            }
        }
        private void timer_EcatIO_Tick(object sender, EventArgs e)
        {
            //EcatIO模块
            short stationW = Convert.ToInt16(this.textBox_IOSlaveW.Text);
            short stationR = Convert.ToInt16(this.textBox_IOSlaveR.Text);
            //if (slavenum > 0)       //如果检测到存在扩展模块
            {
                timerDiEcat(stationR);        //定时器刷新获取gL500输入
                timerDoEcat(stationW);        //定时器刷新获取gL500输出
            }
        }
        //Jog运动例程
        private void BUTTON_NJOG_MouseDown(object sender, MouseEventArgs e)
        {
            short axis = Convert.ToInt16(comboBox_trapAxisNum.Text);
            GTN.mc.TJogPrm jog;
            rtn = GTN.mc.GTN_PrfJog(1, axis);
            rtn = GTN.mc.GTN_GetJogPrm(1, axis, out jog);
            jog.acc = 0.5;
            jog.dec = 0.5;
            // 设置 Jog 运动参数
            rtn = GTN.mc.GTN_SetJogPrm(1, axis, ref jog);
            rtn = GTN.mc.GTN_SetVel(1, axis, -200);
            rtn = GTN.mc.GTN_Update(1, 1 << (axis - 1));
        }

        private void BUTTON_PJOG_MouseDown(object sender, MouseEventArgs e)
        {
            short axis = Convert.ToInt16(comboBox_trapAxisNum.Text);
            GTN.mc.TJogPrm jog;
            rtn = GTN.mc.GTN_PrfJog(1, axis);
            rtn = GTN.mc.GTN_GetJogPrm(1, axis, out jog);
            jog.acc = 0.5;
            jog.dec = 0.5;
            // 设置 Jog 运动参数
            rtn = GTN.mc.GTN_SetJogPrm(1, axis, ref jog);
            rtn = GTN.mc.GTN_SetVel(1, axis, 200);
            rtn = GTN.mc.GTN_Update(1, 1 << (axis - 1));
        }

        private void BUTTON_PTP_Click(object sender, EventArgs e)
        {
            short axis = Convert.ToInt16(comboBox_trapAxisNum.Text);
            GTN.mc.TTrapPrm trap;

            rtn = GTN.mc.GTN_PrfTrap(1, axis);
            rtn = GTN.mc.GTN_GetTrapPrm(1, axis, out trap);
            trap.acc = 0.5;
            trap.dec = 0.5;
            trap.smoothTime = 50;
            rtn = GTN.mc.GTN_SetTrapPrm(1, axis, ref trap);
            rtn = GTN.mc.GTN_SetVel(1, axis, 50);
            rtn = GTN.mc.GTN_SetPos(1, axis, 100000);
            rtn = GTN.mc.GTN_Update(1, 1 << (axis - 1));
        }

        private void timer_PosCmp_Tick(object sender, EventArgs e)
        {
            short sPosCompareIndex = Convert.ToInt16(comboBox_PosCompareIndex.Text);
            if (comboBox_CompareMode.Text == "PSO")
                textBox_syncPos.Enabled = true;
            TPosCompareStatus PosCompareStatus;
            rtn = GTN_PosCompareStatus(core1, sPosCompareIndex, out PosCompareStatus);
            if (PosCompareStatus.run == 0)
                label_PosCmpStatus.Text = "停止";
            else
                label_PosCmpStatus.Text = "开启";
            label_PosCmpSpace.Text = PosCompareStatus.space.ToString();
            label_PosCmpSegment.Text = PosCompareStatus.segmentNumber.ToString();
            label_PosCmpCount.Text = PosCompareStatus.pulseCount.ToString();
        }

        private void timerDiEcat(short station)
        {
            short sCore = 1;
            ushort usSlave = Convert.ToUInt16(textBox_IOSlaveR.Text);
            ushort usOffset = Convert.ToUInt16(textBox_IoOffsetR.Text);
            ushort usSize = Convert.ToByte(textBox_IoSizeR.Text);
            //将32位的int型写入到byte型数组里
            byte[] bValue = new byte[4];
            rtn = GTN.mc.GTN_EcatIOReadInput(sCore, usSlave, usOffset, usSize, out bValue[0]);
            textBox_IoValueR.Text = (bValue[0] + bValue[1] * 256).ToString();
            for (int j = 0; j < 2; j++)
            {
                for (int i = 0; i < 8; i++)
                {
                    if ((bValue[j] & (1 << (i))) != 0)
                    {
                        label_EcDI[i + j * 8].BackColor = Color.LightGreen;
                        label_EcDI[i + j * 8].ForeColor = Color.Black;
                    }
                    else
                    {
                        label_EcDI[i + j * 8].BackColor = Color.LightGray;
                        label_EcDI[i + j * 8].ForeColor = Color.Black;
                    }
                }

            }
        }
        private void timerDoEcat(short station)
        {
            short sCore = 1;
            ushort usSlave = Convert.ToUInt16(textBox_IOSlaveW.Text);
            ushort usOffset = Convert.ToUInt16(textBox_IoOffsetW.Text);
            ushort usSize = Convert.ToByte(textBox_IoSizeW.Text);
            //将32位的int型写入到byte型数组里
            byte[] bValue = new byte[4];
            rtn = GTN.mc.GTN_EcatIOReadOutput(sCore, usSlave, usOffset, usSize, out bValue[0]);
            textBox_IoValueW.Text = (bValue[0] + bValue[1] * 256).ToString();
            for (int j = 0; j < 2; j++)
            {
                for (int i = 0; i < 8; i++)
                {
                    if ((bValue[j] & (1 << i)) != 0)
                    {
                        button_EcDO[i + j * 8].BackColor = Color.LightGreen;
                    }
                    else
                    {
                        button_EcDO[i + j * 8].BackColor = Color.LightGray;
                    }
                }
            }
        }
        private void button_EcatIsReady_Click(object sender, EventArgs e)
        {
            short status;
            rtn = GTN.mc.GTN_IsEcatReady(core1, out status);
            label_EcatStatus.Text = status.ToString();
        }

        private void button_StartEcat_Click(object sender, EventArgs e)
        {
            rtn = GTN.mc.GTN_StartEcatComm(core1);
            if (rtn == 0)
                GetEcatSlaves();
        }
        private void GetEcatSlaves()
        {
            short sMotionNum, sIONum;
            rtn = GTN.mc.GTN_GetEcatSlaves(core1, out sMotionNum, out sIONum);
            label_MotionNum.Text = sMotionNum.ToString();
            label_IONum.Text = sIONum.ToString();
            BUTTON_INITIAL_COORDINATE.Enabled = true;
        }

        private void button_InitEcatComm_Click(object sender, EventArgs e)
        {
            if (txtEniName.Text == "")
            {
                rtn = GTN.mc.GTN_InitEcatComm(core1);
            }
            else
            {
                rtn = GTN.mc.GTN_InitEcatCommEx(core1, txtEniName.Text);
            }
            if (rtn != 0)
            {
                return;
            }
            
        }

        private void button_OpenCard_Click(object sender, EventArgs e)
        {
            rtn = GTN.mc.GTN_Open(5, 1);                //开卡
            if (rtn != 0)
            {
                MessageBox.Show("开卡失败GTN_Open返回" + rtn);
                return;
            }
        }

        private void button_Reset_Click(object sender, EventArgs e)
        {
            rtn = GTN.mc.GTN_Reset(1);                  //复位核1
        }

        private void pdowrite_Click(object sender, EventArgs e)
        {
            short sCore = 1;
            ushort usStation = Convert.ToUInt16(PDO_Station.Text);
            ushort usIndex = ushort.Parse(PDO_Index.Text, System.Globalization.NumberStyles.HexNumber);
            byte bSubIndex = Convert.ToByte(PDO_SubIndex.Text);
            ////将32位的int型写入到byte型数组里
            byte[] bData = BitConverter.GetBytes(Convert.ToInt32(PDO_Data.Text));
            uint uiSize = Convert.ToUInt32(PDO_Size.Text);
            rtn = GTN.mc.GTN_SetEcatSlavePdo(sCore, usStation, usIndex, bSubIndex, ref bData[0], uiSize);
			if (rtn != 0)
                MessageBox.Show("GTN_SetEcatSlavePdo" + rtn.ToString());
            //日志打印测试
            ConsoleApp1.WDLog CW = new ConsoleApp1.WDLog(1, true);
            string abc = "log";
            CW.Log(abc);
        }
        private void SDO_DownLoad_Click(object sender, EventArgs e)
        {
            short sCORE = 1;
            ushort usStation = Convert.ToUInt16(从站号.Text);
            ushort usIndex = ushort.Parse(地址.Text, System.Globalization.NumberStyles.HexNumber);
            byte bSubIndex = Convert.ToByte(子索引号.Text);
            uint uiSize = Convert.ToUInt32(data_size.Text);
            uint PAbort_code1 = 0;
            ////将32位的int型写入到byte型数组里
            byte[] data1 = BitConverter.GetBytes(Convert.ToInt32(pTarget.Text));
            rtn = GTN.mc.GTN_EcatSDODownload(sCORE, usStation, usIndex, bSubIndex, ref data1[0], uiSize, out PAbort_code1);
            //例: GTN.mc.GTN_EcatSDODownload(1    , 0        , 6092   , 1        , 10000       , 4     );//往核1第一个从站的0x6092索引的第一个子索引写入10000,0x6092的大小为4
			if(rtn != 0)
                MessageBox.Show("GTN_EcatSDODownload" + rtn.ToString());
        }

        private void SDO_UpLoad_Click(object sender, EventArgs e)
        {
            short rtn;
            short CORE = 1;
            uint dataout2, PAbort_code2;
            byte[] data2 = new byte[4];
            ushort index = ushort.Parse(地址2.Text, System.Globalization.NumberStyles.HexNumber);////将界面输入的16进制数据转为10进制
            //ushort slave = Convert.(this.从站号2.Text);
            rtn = GTN.mc.GTN_EcatSDOUpload(CORE, Convert.ToUInt16(从站号2.Text),
                index, Convert.ToByte(子索引号2.Text),
              out data2[0], Convert.ToUInt32(target_size2.Text), out dataout2, out PAbort_code2);
            if (rtn != 0)
                MessageBox.Show("GTN_EcatSDOUpload" + rtn.ToString());

            this.PAbort_code2.Text = PAbort_code2.ToString();
            this.result_size2.Text = dataout2.ToString();
            pTarget2.Text = (BitConverter.ToInt32(data2, 0)).ToString();
        }
      
    }
}
