using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//引用命名空间
using gts;
using System.Threading;
using static gts.mc;
using static gts.mc_cfg;

//仅供参考，GT_开头指令为固高底层指令
namespace GTSCard
{
    public class GTSCardHelper
    {
        /// <summary>
        /// 控制卡卡号
        /// </summary>
        public short CardNo { get; set; }

        /// <summary>
        /// 控制卡最大轴数
        /// </summary>
        public short AxisNum { get; set; }

        /// <summary>
        /// 规划位置
        /// </summary>
        public double[] PrfPosition { get; private set; }

        /// <summary>
        /// 实际位置
        /// </summary>
        public double[] EncPosition { get; private set; }

        /// <summary>
        /// 捕获状态
        /// </summary>
        public short[] CaptureStatus { get; private set; }

        /// <summary>
        /// 捕获值
        /// </summary>
        public int[] CapturePositionValue { get; private set; }

        /// <summary>
        ///回零状态 
        /// </summary>
        public short[] HomeRunning { get; private set; }

        /// <summary>
        /// 回零阶段
        /// </summary>
        public short[] HomeStage { get; private set; }

        /// <summary>
        /// 回零错误
        /// </summary>
        public short[] HomeError { get; private set; }

        /// <summary>
        /// 回零捕获位置
        /// </summary>
        public int[] HomeCapturePos { get; private set; }

        /// <summary>
        /// 回零目标位置
        /// </summary>
        public int[] HomeTargetPos { get; private set; }


        public GTSCardHelper(short card, short cardAxisNum)  //构造函数
        {
            this.CardNo = card;  //传入卡号
            this.AxisNum = cardAxisNum;  //传入轴数
            this.CaptureStatus = new short[AxisNum];//初始化捕获状态数组
            this.CapturePositionValue = new int[AxisNum];//初始化捕获位置数组
            this.EncPosition = new double[AxisNum];//初始化实际位置数组
            this.PrfPosition = new double[AxisNum];//初始化规划位置数组
            this.HomeRunning = new short[AxisNum];
            this.HomeStage = new short[AxisNum];
            this.HomeError = new short[AxisNum];
            this.HomeCapturePos = new int[AxisNum];
            this.HomeTargetPos = new int[AxisNum];
        }

        #region 控制卡初始化
        /// <summary>
        /// 初始化控制卡
        /// </summary>
        /// <param name="configFile">配置文件</param>
        /// <returns></returns>
        public bool CardInit(string configFile)
        {
            short sRtn = 0;
            sRtn += mc.GT_Open(CardNo, 0, 1);//channel 0:正常打开；1：内部模式（用户不使用）。 param默认为1有效。
            sRtn += mc.GT_Reset(CardNo);     //复位控制器，恢复所有状态标志。会复位本地IO输出。
            sRtn += mc.GT_LoadConfig(CardNo, configFile);//加载配置文件.cfg格式文件。 放在应用程序目录使用文件名或使用绝对路径加载。
            sRtn += mc.GT_ClrSts(CardNo, 1, AxisNum);    //加载配置文件后复位所有轴状态
            sRtn = mc.GT_SetAxisBand(CardNo, 1, 10, 1);
            // mc.GT_EncSns(CardNo,)
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 使能控制
        /// <summary>
        /// 单轴使能
        /// </summary>
        /// <param name="axis">轴号（从1开始）</param>
        public bool AxisServoOn(short axis)
        {
            short sRtn = 0;
            sRtn += mc.GT_ClrSts(CardNo, 1, 1);
            sRtn += mc.GT_AxisOn(CardNo, axis);
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 单轴下使能
        /// </summary>
        /// <param name="axis">轴号（从1开始）</param>
        /// <returns></returns>
        public bool AxisServoOff(short axis)
        {
            short sRtn = 0;
            sRtn += mc.GT_ClrSts(CardNo, 1, 1);
            sRtn += mc.GT_AxisOff(CardNo, axis);
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 全部轴使能
        /// </summary>
        /// <returns>指令执行情况</returns>
        public bool AnyAxisServoOn()
        {
            short sRtn = 0;
            sRtn += mc.GT_ClrSts(CardNo, 1, AxisNum);
            for (short i = 0; i < AxisNum; i++)
            {
                sRtn += mc.GT_AxisOn(CardNo, (short)(i + 1));
            }
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 全部轴下使能
        /// </summary>
        /// <returns>指令执行情况</returns>
        public bool AnyAxisServoOff()
        {
            short sRtn = 0;
            sRtn += mc.GT_ClrSts(CardNo, 1, AxisNum);
            for (short i = 0; i < AxisNum; i++)
            {
                sRtn += mc.GT_AxisOff(CardNo, (short)(i + 1));
            }
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 轴停止控制
        /// <summary>
        /// 单轴平滑停止
        /// </summary>
        /// <param name="axis">轴号</param>
        /// <returns></returns>
        public bool AxisStopSoomth(short axis)
        {
            short sRtn = 0;
            sRtn += mc.GT_Stop(CardNo, 1 << (axis - 1), 0);
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        ///单轴紧急停止
        /// </summary>
        /// <param name="axis">轴号</param>
        /// <returns></returns>
        public bool AxisStopAbrupt(short axis)
        {
            short sRtn = 0;
            sRtn += mc.GT_Stop(CardNo, 1 << (axis - 1), 1 << (axis - 1));
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 基本运动
        public bool SetPrfTrap(short axis)
        {
            short sRtn = 0;
            sRtn += mc.GT_Stop(CardNo, 1 << (axis - 1), 0);//先停止运动，再切换模式
            sRtn += mc.GT_PrfTrap(CardNo, axis);     //设置为点位运动，模式切换需要停止轴运动。
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// 绝对位置运动（回零后）
        /// </summary>
        /// <param name="axis">轴号</param>
        /// <param name="velP">速度</param>
        /// <param name="acc">加速度</param>
        /// <param name="dec">减速度</param>
        /// <param name="posP">目标位置</param>
        /// <returns></returns>
        public bool P2PAbs(short axis, double velP, double acc, short smoothTimeA, int posP)  //单轴绝对位置点位运动
        {
            short sRtn = 0;//返回值
            gts.mc.TTrapPrm trap;
            sRtn += gts.mc.GT_PrfTrap(CardNo, axis);     //设置为点位运动，模式切换需要停止轴运动。
            //若返回值为 1：若当前轴在规划运动，请调用GT_Stop停止运动再调用该指令。
            sRtn += gts.mc.GT_GetTrapPrm(CardNo, axis, out trap);       /*读取点位运动参数（不一定需要）。若返回值为 1：请检查当前轴是否为 Trap 模式
                                                                    若不是，请先调用 GT_PrfTrap 将当前轴设置为 Trap 模式。*/
            trap.acc = acc;              //单位pulse/ms2
            trap.dec = acc;              //单位pulse/ms2
            trap.velStart = 0;           //起跳速度，默认为0。
            trap.smoothTime = smoothTimeA;         //平滑时间，使加减速更为平滑。范围[0,50]单位ms。

            sRtn += gts.mc.GT_SetTrapPrm(CardNo, axis, ref trap);//设置点位运动参数。

            sRtn += gts.mc.GT_SetVel(CardNo, axis, velP);        //设置目标速度
            sRtn += gts.mc.GT_SetPos(CardNo, axis, posP);        //设置目标位置
            sRtn += gts.mc.GT_Update(CardNo, 1 << (axis - 1));   //更新轴运动
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 增量点位运动
        /// </summary>
        /// <param name="axis">轴号</param>
        /// <param name="velP">速度</param>
        /// <param name="acc">加速度</param>
        /// <param name="dec">减速度</param>
        /// <param name="posP">位置</param>
        /// <returns></returns>
        public bool P2PInc(short axis, double velP, double acc, short smoothTimeI, int posP)  //单轴增量位置点位运动
        {
            short sRtn = 0;     //返回值
            double prfPos; //规划脉冲
            uint pClock;    //时钟信号
            gts.mc.TTrapPrm trap;
            sRtn += gts.mc.GT_SetStopDec(CardNo, 1, 0.1, 0.1);
            sRtn += gts.mc.GT_PrfTrap(CardNo, axis);     //设置为点位运动，模式切换需要停止轴运动。
            //若返回值为 1：若当前轴在规划运动，请调用GT_Stop停止运动再调用该指令。
            sRtn += gts.mc.GT_GetTrapPrm(CardNo, axis, out trap);       /*读取点位运动参数（不一定需要）。若返回值为 1：请检查当前轴是否为 Trap 模式
                                                                    若不是，请先调用 GT_PrfTrap 将当前轴设置为 Trap 模式。*/
            trap.acc = acc;              //单位pulse/ms2
            trap.dec = acc;              //单位pulse/ms2
            trap.velStart = 0;           //起跳速度，默认为0。
            trap.smoothTime = smoothTimeI;         //平滑时间，使加减速更为平滑。范围[0,50]单位ms。

            sRtn += gts.mc.GT_SetTrapPrm(CardNo, axis, ref trap);//设置点位运动参数。
            sRtn += gts.mc.GT_GetPrfPos(CardNo, axis, out prfPos, 1, out pClock);//读取规划位置
            sRtn += gts.mc.GT_SetVel(CardNo, axis, velP);        //设置目标速度
            sRtn += gts.mc.GT_SetPos(CardNo, axis, (int)(posP + prfPos));        //设置目标位置
            sRtn += gts.mc.GT_Update(CardNo, 1 << (axis - 1));   //更新轴运动
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool P2PInterval(short axis, double velP, int interval, int time, int delayTime, int startPos)  //单轴增量位置点位运动
        {
            short sRtn = 0;     //返回值
            int pStatus;        //轴状态字
            double prfPos;      //规划脉冲
            uint pClock;        //时钟信号
            gts.mc.TTrapPrm trap;
            sRtn += gts.mc.GT_PrfTrap(CardNo, axis);     //设置为点位运动，模式切换需要停止轴运动。
            //若返回值为 1：若当前轴在规划运动，请调用GT_Stop停止运动再调用该指令。
            sRtn += gts.mc.GT_GetTrapPrm(CardNo, axis, out trap);       /*读取点位运动参数（不一定需要）。若返回值为 1：请检查当前轴是否为 Trap 模式
                                                                    若不是，请先调用 GT_PrfTrap 将当前轴设置为 Trap 模式。*/
            trap.acc = 1;              //单位pulse/ms2
            trap.dec = 1;              //单位pulse/ms2
            trap.velStart = 0;           //起跳速度，默认为0。
            trap.smoothTime = 0;         //平滑时间，使加减速更为平滑。范围[0,50]单位ms。

            sRtn += gts.mc.GT_SetTrapPrm(CardNo, axis, ref trap);//设置点位运动参数。
            sRtn += gts.mc.GT_GetPrfPos(CardNo, axis, out prfPos, 1, out pClock);//读取规划位置
            sRtn += gts.mc.GT_SetVel(CardNo, axis, velP);        //设置目标速度
            sRtn += gts.mc.GT_SetPos(CardNo, axis, startPos);
            sRtn += gts.mc.GT_Update(CardNo, 1 << (axis - 1));   //更新轴运动
            do
            {
                sRtn = mc.GT_GetSts(CardNo, axis, out pStatus, 1, out pClock);
            } while ((pStatus & 0x0400) != 0);
            Thread.Sleep(delayTime);

            for (int i = 0; i < time; i++)
            {
                sRtn += gts.mc.GT_SetPos(CardNo, axis, interval * (i + 1));        //设置目标位置
                sRtn += gts.mc.GT_Update(CardNo, 1 << (axis - 1));   //更新轴运动
                do
                {
                    sRtn = mc.GT_GetSts(CardNo, axis, out pStatus, 1, out pClock);
                } while ((pStatus & 0x0400) != 0);
                Thread.Sleep(delayTime);
            }

            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// JOG运动
        /// </summary>
        /// <param name="axis">轴号</param>
        /// <param name="velJ">速度</param>
        /// <param name="acc">加速度</param>
        /// <param name="dec">减速度</param>
        /// <returns></returns>
        public bool JOG(short axis, double velJ, double acc, double dec, double smoothTime)     //jog运动模式
        {
            short sRtn = 0;
            gts.mc.TJogPrm pJog;
            sRtn += gts.mc.GT_PrfJog(CardNo, axis);
            pJog.acc = acc;
            pJog.dec = dec;
            pJog.smooth = smoothTime;//平滑系数,取值范围[0, 1),平滑系数的数值越大，加减速过程越平稳。
            sRtn += gts.mc.GT_SetJogPrm(CardNo, axis, ref pJog);//设置jog运动参数
            sRtn += gts.mc.GT_SetVel(CardNo, axis, velJ);//设置目标速度,velJd的符号决定JOG运动方向
            sRtn += gts.mc.GT_Update(CardNo, 1 << (axis - 1));//更新轴运动
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        /// <summary>
        /// Gear模式
        /// </summary>
        /// <param name="axisM">主轴轴号</param>
        /// <param name="axisS">从轴轴号</param>
        /// <param name="gearDir">跟随方向</param>
        /// <param name="gearType">跟随类型</param>
        /// <param name="ratio"></param>
        /// <param name="slope"></param>
        /// <returns></returns>
        public bool Gear(short axisM, short axisS, short gearDir, short gearType, int ratio, int slope, short filter)//电子齿轮模式
        {
            short sRtn = 0;
            //sRtn = mc.GT_SetAxisPrfVelFilter(CardNo, axisS, filter);//滤波
            sRtn += gts.mc.GT_PrfGear(CardNo, axisS, gearDir);                  //从轴跟随模式
            sRtn += gts.mc.GT_SetGearMaster(CardNo, axisS, axisM, gearType, 0); //  gearType 1：编码器 2：规划器 3：轴输出
            sRtn += gts.mc.GT_SetGearRatio(CardNo, axisS, 1, ratio, slope);     //slope不能小于0或=1，离合区位移 ratio/1 表示齿轮比；
            sRtn += gts.mc.GT_GearStart(CardNo, 1 << (axisS - 1));              //开启Gear运动
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// follow运动
        /// </summary>
        /// <param name="axisM">主轴</param>
        /// <param name="axisF">跟随轴</param>
        /// <param name="follow">位移跟随方式</param>
        /// <param name="followDir">跟随方向</param>
        /// <param name="masterPostion">主轴位移</param>
        /// <param name="followPostion">从轴位移</param>
        /// <param name="filter">滤波时间</param>
        /// <returns></returns>
        public bool Follow(short axisM, short axisF, short follow, short followDir, int masterPostion, double followPostion, short filter = 3)
        {
            short sRtn = 0;
            sRtn = mc.GT_PrfFollow(CardNo, axisF, followDir);   //双向跟随followDir 0:双向跟随 1：正向跟随 -1：负向跟随
            sRtn = mc.GT_FollowClear(CardNo, axisF, 0);         //清空缓存区数据，这里默认使用fifo0
            //sRtn = mc.GT_SetAxisPrfVelFilter(CardNo, axisF, filter); //设置滤波，消除可能的电机杂音一般0-10 单位 250us
            sRtn = mc.GT_SetFollowMaster(CardNo, axisF, axisM, follow, 0);//Follow运动下主轴设置 follow参数 1：编码器 2：规划器 3：轴输出
            sRtn = mc.GT_FollowData(CardNo, axisF, masterPostion, followPostion, mc.FOLLOW_SEGMENT_NORMAL, 0);//压入数据
            sRtn = mc.GT_SetFollowEvent(CardNo, axisF, mc.FOLLOW_EVENT_START, 1, 0);//设定为FollowStart启动，后两个参数设置不生效
            sRtn = mc.GT_FollowStart(CardNo, 1 << (axisF - 1), 0);   //启动Follow运动，使用fifo0缓存区数据
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 回零
        public bool SetHomeMode(short axis, short homeMode, double vel1, double vel2, short searchDir, short zDir)
        {
            short sRtn = 0;
            gts.mc.THomePrm tHomePrm;
            mc.THomeStatus pHomeStatus;
            //使用home回零或home+index回零，若轴停止在home点则需要先移开home点在开启回零。由实际情况确认。
            sRtn += gts.mc.GT_ClrSts(CardNo, axis, AxisNum);
            sRtn += gts.mc.GT_ZeroPos(CardNo, axis, 1);
            sRtn += gts.mc.GT_GetHomePrm(CardNo, axis, out tHomePrm);
            tHomePrm.mode = homeMode;           //回零方式
            tHomePrm.searchHomeDistance = 0;    //搜索限位距离，0为无限大
            tHomePrm.searchIndexDistance = 0;   //搜索index距离，0为无限大
            tHomePrm.moveDir = searchDir;       //回零方向
            tHomePrm.indexDir = zDir;           //index搜索方向
            tHomePrm.velHigh = vel1;            //搜索限位的速度
            tHomePrm.velLow = vel2;             //搜索原点、index的速度
            tHomePrm.smoothTime = 10;
            tHomePrm.acc = vel1 / 100;    //经验值
            tHomePrm.dec = vel2 / 100;
            tHomePrm.escapeStep = 10000;//限位回零后方式时第一次找到限位反向移动距离
            tHomePrm.homeOffset = 0;    //原点偏移 = 0
            tHomePrm.edge = 1;
            sRtn += gts.mc.GT_GoHome(CardNo, axis, ref tHomePrm);//启动SmartHome回原点
            do
            {
                sRtn += mc.GT_GetHomeStatus(CardNo, axis, out pHomeStatus);//获取回原点状态
            } while (pHomeStatus.run == 1 || pHomeStatus.stage != 100); // 等待搜索原点停止
            Thread.Sleep(1000);     //等待电机完全停止，时间由电机调试效果确定
            sRtn += gts.mc.GT_ZeroPos(CardNo, axis, 1);  //回零完成手动清零
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void GetHomeStatus(short axis)
        {
            short sRtn = 0;
            mc.THomeStatus tHomeStatus = new mc.THomeStatus();
            sRtn += mc.GT_GetHomeStatus(CardNo, axis, out tHomeStatus);
            //HomeRunning[axis - 1] = tHomeStatus.run;
            HomeStage[axis - 1] = tHomeStatus.stage;
            HomeError[axis - 1] = tHomeStatus.error;
            HomeCapturePos[axis - 1] = tHomeStatus.capturePos;
            HomeTargetPos[axis - 1] = tHomeStatus.targetPos;
        }
        #endregion

        #region 捕获功能
        /// <summary>
        /// 设置捕获模式及捕获边沿
        /// </summary>
        /// <param name="axis">需要捕获轴</param>
        /// <param name="captureMode">捕获模式</param>
        /// <param name="sense">捕获沿设置</param>
        /// <returns></returns>
        public bool SetCaptureMode(short axis, short captureMode, short sense)   //设置捕获模式、参数
        {
            short sRtn = 0;
            sRtn += mc.GT_SetCaptureSense(CardNo, axis, captureMode, sense);//设置捕获边沿 0：下降沿 1：上升沿
            sRtn += mc.GT_SetCaptureMode(CardNo, axis, captureMode); //设置捕获模式 1：home捕获 2：index捕获 3：探针捕获
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 设置捕获
        /// </summary>
        /// <param name="cardNum">卡号</param>
        /// <param name="axis">要捕获的轴号，捕获编码器应该与主轴编码器一致</param>
        /// <param name="prdbeType">捕获类型,1:Home捕获，2：Index捕获，3：探针捕获，6：Hsio0捕获，7：HSIO1捕获</param>
        /// <param name="triggerIndex">捕获索引，探针索引，如果是捕获的原点的话，和轴号一致</param>
        /// <returns></returns>
        public bool SetTrigger(short cardNum, short axis, short prdbeType, short triggerIndex)
        {
            short rtn = 0;
            TTrigger trigger = new TTrigger();
            rtn = GT_GetTrigger(cardNum, 1, out trigger);
            trigger.encoder = axis; // 捕获编码器应该与主轴编码器一致
            trigger.probeType = prdbeType; // Home 捕获
            trigger.probeIndex = triggerIndex; // 捕获
            rtn = GT_SetTrigger(cardNum, 1, ref trigger);
            return rtn == 0 ? true : false;
        }
        /// <summary>
        /// 读取捕获状态
        /// </summary>
        /// <param name="count"></param>
        /// <param name="status"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public void GetCaptureStatus()
        {
            short sRtn = 0;
            uint pClock;
            sRtn += mc.GT_GetCaptureStatus(CardNo, 1, out CaptureStatus[0], out CapturePositionValue[0], AxisNum, out pClock);
            //读取最大轴数的捕获位置，通过数组索引

        }

        public bool ClearCaptureStatus(short axis)
        {
            short sRtn = 0;
            sRtn += mc.GT_ClearCaptureStatus(CardNo, axis);
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region IO状态
        /// <summary>
        /// 清除报警信号
        /// </summary>
        /// <param name="axis">轴号</param>
        /// <returns></returns>
        public bool ClearAlarmOn(short axis)
        {
            short sRtn = 0;
            sRtn += mc.GT_SetDoBit(CardNo, mc.MC_CLEAR, axis, 0);//报警清除信号未取反是0表示输出低电平。
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 关闭报警清除信号
        /// </summary>
        /// <param name="axis">轴号</param>
        /// <returns></returns>
        public bool ClearAlarmOff(short axis)
        {
            short sRtn = 0;
            sRtn += mc.GT_SetDoBit(CardNo, mc.MC_CLEAR, axis, 1);//报警清除信号未取反是1表示关闭输出。
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 轴卡状态信息
        /// <summary>
        /// 读取所有轴规划位置
        /// </summary>
        /// <returns></returns>
        public bool GetPrfPosition()
        {
            short sRtn = 0;
            short axisStart = 1;    //读取起始轴1
            uint pClock;            //时钟信号
            sRtn += mc.GT_GetPrfPos(CardNo, axisStart, out PrfPosition[0], AxisNum, out pClock);    //一般由1轴开始读取4轴或8轴
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 读取所有轴的实际位置
        /// </summary>
        /// <returns></returns>
        public bool GetEncPosition()
        {
            short sRtn = 0;
            short axisStart = 1;    //读取起始轴1
            uint pClock;    //时钟信号
            sRtn += mc.GT_GetEncPos(CardNo, axisStart, out EncPosition[0], AxisNum, out pClock);    //一般由1轴开始读取4轴或8轴
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// 清除单轴状态
        /// </summary>
        /// <param name="axis"></param>
        /// <returns></returns>
        public bool ClearStatus(short axis)
        {
            short sRtn = 0;
            sRtn += mc.GT_ClrSts(CardNo, axis, 1);  //清除单轴状态
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 清除单轴报警
        /// </summary>
        /// <param name="axis">轴号</param>
        /// <returns></returns>
        public bool ClearPosition(short axis)
        {
            short sRtn = 0;
            sRtn += mc.GT_ZeroPos(CardNo, axis, 1);//清除单轴规划位置和实际位置，必须在轴静止状态下才可以清除位置，否则返回值1。
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region NewWatch功能
        /// <summary>
        /// 添加watch变量
        /// </summary>
        /// <param name="watchType">watch种类</param>
        /// <param name="varIndex">watch索引</param>
        /// <returns></returns>
        public bool AddWatchVar(ushort watchType, ushort varIndex)
        {
            short sRtn = 0;
            mc_cfg.TWatchVar tWatchVar = new mc_cfg.TWatchVar();
            tWatchVar.type = watchType;    //对照说明填写
            tWatchVar.index = varIndex;    //x轴轴号
            sRtn += mc_cfg.GT_AddWatchVar(CardNo, ref tWatchVar);//添加watch变量
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 添加watch事件
        /// </summary>
        /// <param name="watchType"></param>
        /// <param name="varIndex"></param>
        /// <returns></returns>
        public bool AddWatchEvent(ushort watchType, ushort varIndex, short eventType, short eventCondition, short conditionValue)
        {
            short sRtn = 0;
            //设置启动watch条件
            mc_cfg.TWatchEvent tWatchEvent = new mc_cfg.TWatchEvent();
            mc_cfg.TWatchVar tWatchVar = new mc_cfg.TWatchVar();
            tWatchVar.type = watchType;    //对照说明填写
            tWatchVar.index = varIndex;    //变量索引

            tWatchEvent.type = (ushort)mc_cfg.WATCH_EVENT_START;    //满足条件时开启
            tWatchEvent.var = tWatchVar;                            //变量作为条件
            tWatchEvent.loop = 0;//循环次数 0：无限
            tWatchEvent.condition = (ushort)mc_cfg.WATCH_CONDITION_EQ;//条件等于
            tWatchEvent.watchCount = 10000;//watch数据次数
            tWatchEvent.value = conditionValue;//WATCH_VAR_PRF_RUN值 = 1 开始watch数据，即1轴规划运动中开始watch功能
            sRtn = mc_cfg.GT_AddWatchEvent(CardNo, ref tWatchEvent);
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 位置比较输出
        public bool CompareSingleOutput(short outputSet, short outputType, short pulseWidth, short index)
        {
            short sRtn = 0;
            sRtn += mc.GT_CompareStop(CardNo);  //停止位置比较输出
            sRtn += mc.GT_ComparePulse(CardNo, outputSet, outputType, pulseWidth);
            if (sRtn == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region 插补跟随
        public bool SetTriggerTaskEvent()
        {
            short taskIndex = 0;
            return SetTrigger(1, 1, 1, 1) || AddCardTask(1, 0x4004, ref taskIndex) || AddEvent(1, taskIndex, 38010, 1, 12, 0, 0);
        }
        /// <summary>
        /// 坐标系跟随参数设置
        /// </summary> 
        /// <param name="crd">坐标系号</param>
        /// <param name="velRatioMax">最大速度比例</param>
        /// <param name="masterLead">同步位移</param>
        /// <returns></returns>
        public bool SetCrdFollow(short cardNum, short crd, double velRatioMax, int masterLead)
        {
            short rtn = 0;
            mc.TCrdFollowPrm crdFollowPrm = new mc.TCrdFollowPrm();
            crdFollowPrm.velRatioMax = velRatioMax;
            crdFollowPrm.accRatioMax = 1.0 / 100;
            crdFollowPrm.masterLead = masterLead;
            crdFollowPrm.masterEven = 1;
            crdFollowPrm.slaveEven = 1;
            crdFollowPrm.dir = 0;
            crdFollowPrm.smoothPersent = 10;
            crdFollowPrm.synchAlign = 0;
            rtn = mc.GT_SetCrdFollowPrm(cardNum, crd, ref crdFollowPrm);
            return rtn == 0 ? true : false;
        }

        /// <summary>
        /// 设置坐标系跟随方向&跟随轴
        /// </summary>
        /// <param name="crd">坐标系号</param>
        /// <param name="crdDir">1，X方向，2，Y方向，3，Z方向</param>
        /// <param name="masterAxisIndex">跟随主轴轴号</param>
        /// <param name="followType">跟随模式，1，编码器；2，规划期；3，Axis</param>
        /// <returns></returns>
        public bool SetCrdFollowMaster(short cardNum, short crd, short crdDir, short masterAxisIndex, short followType)
        {
            short rtn = 0;
            TBufFollowMaster bufFollowMaster = new TBufFollowMaster();
            bufFollowMaster.crdAxis = crdDir;
            bufFollowMaster.masterIndex = masterAxisIndex;
            bufFollowMaster.masterType = followType;
            rtn = GT_BufFollowMaster(cardNum, crd, ref bufFollowMaster);
            return rtn == 0 ? true : false;
        }
        /// <summary>
        /// 设置缓冲区插补坐标系 Follow 功能的触发事件。
        /// </summary>
        /// <param name="crd">坐标系号</param>
        /// <param name="triggerIndex">触发器捕获编号</param>
        /// <param name="triggerOffset">主轴运动为位置偏置</param>
        /// <param name="fifo">缓存区号</param>
        /// <returns></returns>
        public bool SetFollowEventTrigger(short cardNum, short crd, short triggerIndex, int triggerOffset, short fifo)
        {
            short rtn = 0;
            TBufFollowEventTrigger eventTrigger = new TBufFollowEventTrigger();
            eventTrigger.triggerIndex = triggerIndex;
            eventTrigger.triggerOffset = triggerOffset;
            rtn = GT_BufFollowEventTrigger(cardNum, crd, ref eventTrigger);
            return rtn == 0 ? true : false;
        }
        #endregion
        #region 任务事件
        /// <summary>
        /// 添加插补任务功能
        /// </summary>
        /// <param name="taskType">任务类型,0x1101:GPO输出，0x4004：启动插补运动，0x4006：设置插补倍率，0x4005：停止插补运动</param>
        /// <param name="taskIndex">添加任务后相关的任务索引</param>
        /// <returns></returns>
        public bool AddCardTask(short cardNum, short taskType, ref short taskIndex)
        {
            short rtn = 0;
            //设置插补任务,根据不同的任务来用相关结构体
            TTaskCrdStart crdStart = new TTaskCrdStart();//跟crdstart参数一样
            crdStart.mask = 1;//坐标系号对应的bit位
            crdStart.option = 0;//缓存区号
            IntPtr taskdata1 = StructToIntPtr(crdStart);//将结构体转为指针
            rtn += mc_cfg.GT_AddTask(cardNum, taskType, taskdata1, ref taskIndex);
            return rtn == 0 ? true : false;
        }
        /// <summary>
        /// 结构体转为指针
        /// </summary>
        /// <param name="structure">结构体</param>
        /// <returns></returns>
        public IntPtr StructToIntPtr(object structure)
        {
            int length = System.Runtime.InteropServices.Marshal.SizeOf(structure);
            System.IntPtr ptr = System.Runtime.InteropServices.Marshal.AllocHGlobal(length);
            System.Runtime.InteropServices.Marshal.StructureToPtr(structure, ptr, false);
            return ptr;
        }
        /// <summary>
        /// 添加事件,绑定任务并启动
        /// </summary>
        /// <param name="cardNum">卡号</param>
        /// <param name="taskIndex">任务索引</param>
        /// <param name="type">事件类型，规划器（6000），编码器（30000）捕获次数（）38010</param>
        /// <param name="index">相关事件的索引</param>
        /// <param name="condition">条件判断，值更改（12）大于（3），小于（4）等于（1）不等于（2）/param>
        /// <param name="value">条件判断的值</param>
        /// <param name="LoopNum">循环次数，0为无限循环</param>
        /// <returns></returns>
        public bool AddEvent(short cardNum, short taskIndex, ushort type, ushort index, ushort condition, double value, int LoopNum)
        {
            short linkIndex = 0, eventIndex = 0, rtn = 0;
            TEvent event1 = new TEvent();
            //建立事件
            event1.loop = LoopNum;//设置循环次数
            event1.var.type = type;//事件触发类型
            event1.var.index = index;//相关类型的索引
            event1.condition = condition;//触发事件条件
            event1.value = value;//事件变量的比较值
            rtn = GT_AddEvent(cardNum, ref event1, ref eventIndex);
            rtn += GT_AddEventTaskLink(cardNum, eventIndex, taskIndex, ref linkIndex); //关联任务和事件
            rtn += GT_EventOn(cardNum, eventIndex, 1); //启动事件监测
            return rtn == 0 ? true : false;
        }
        public bool ClearTaskEvent(short CardNum)
        {
            short rtn = 0;
            rtn += GT_ClearEvent(CardNum);
            rtn += GT_ClearTask(CardNum);
            rtn += GT_ClearEventTaskLink(CardNum);
            return rtn == 0 ? true : false;
        }
        #endregion
    }
}
