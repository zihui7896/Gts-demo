using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GTSCard
{
    //控制卡基类
    public abstract class CardBase
    {
        //属性
        /// <summary>
        /// 卡号
        /// </summary>
        private int CardNo;

        public int CardNo1
        {
            get { return CardNo; }
            set { CardNo = value; }
        }

        public int AxisNum { get; set; }

        /// <summary>
        /// 指令位置
        /// </summary>
        public int[] Cmd_Pos { get; set; }

        /// <summary>
        /// 实际位置
        /// </summary>
        public int[] Actual_Pos { get; set; }

        
        //构造函数
        public CardBase() 
        {
            
        }
        #region 运动管理
        /// <summary>
        /// 轴上使能
        /// </summary>
        /// <returns></returns>
        public abstract bool MC_AxisEnable();

        /// <summary>
        /// 轴下使能
        /// </summary>
        /// <returns></returns>
        public abstract bool MC_AxisDisable();

        /// <summary>
        /// 控制卡绝对运动
        /// </summary>
        public abstract void MC_MoveAbsolute();

        /// <summary>
        /// 控制卡相对运动
        /// </summary>
        public abstract void MC_MoveRelative();

        /// <summary>
        /// 控制卡速度运动
        /// </summary>
        public abstract void MC_MoveVelocity();

        /// <summary>
        /// 控制卡回零运动
        /// </summary>
        public abstract void MC_Home();

        /// <summary>
        /// 控制卡停止
        /// </summary>
        public abstract void MC_Stop(); 

        #endregion
        

        
    }
}
