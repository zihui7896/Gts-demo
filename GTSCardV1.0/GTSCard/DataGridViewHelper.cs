using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Drawing;

namespace GTSCard
{
    public static class DataGridViewHelper
    {
        //初始化表格
        public static void InitalDataGridView(DataGridView dgv,string[] columnName)
        {
            DataGridViewColumn[] columns = new DataGridViewColumn[columnName.Length];
            for (int i = 0; i < columnName.Length; i++)
            {
                //columns[i].HeaderText = "1";
                dgv.Columns.Add(columns[i]);
                //dgv.Columns[i].Name = columnName[i];   
                   
            }
            
        }

        //增加一行
        //public void AddRow()
        //{

        //}
        //public List<int> interpolationNumber { get; set; }
        //List<int> interpolationMode { get; set; }
        //List<int> interpolationVelocity { get; set; }
        //List<int> interpolationAcc { get; set; }

        //List<int> endX { get; set; }
        //List<int> endY { get; set; }
        //List<int> endZ { get; set; }
        //List<int> centerX { get; set; }
        //List<int> centerY { get; set; }
        //List<int> centerZ { get; set; }

        //public DataTable SetDataTable(DataTable dt, string[] tableHeaderName)
        //{
        //    dt.Columns.Add(new DataColumn(tableHeaderName[],interpolationNumber.GetType()));//添加数据列
        //    dt.Columns.Add(new DataColumn(tableHeaderName[],typeof(int)));
        //    dt.Columns.Add(new DataColumn(tableHeaderName[], typeof(int)));
        //    dt.Columns.Add(new DataColumn(tableHeaderName[], typeof(int)));
        //    dt.Columns.Add(new DataColumn(tableHeaderName[], typeof(int)));
        //    dt.Columns.Add(new DataColumn(tableHeaderName[], typeof(int)));
        //    dt.Columns.Add(new DataColumn(tableHeaderName[], typeof(int)));
        //    dt.Columns.Add(new DataColumn(tableHeaderName[], typeof(int)));
        //    dt.Columns.Add(new DataColumn(tableHeaderName[],typeof(int)));
        //    dt.Columns.Add(new DataColumn(tableHeaderName[], typeof(int)));

        //    for (int i = 0; i < interpolationNumber.Count; i++)
        //    {
        //        DataRow dr = dt.NewRow();
        //        dr["编号"] = interpolationNumber[i];
        //        dr["类型"] = interpolationMode[i];
        //        dr["终点X"] = endX[i];
        //        dr["终点Y"] = endY[i];
        //        dr["终点Z"] = endZ[i];
        //        dr["圆心X"] = centerX[i];
        //        dr["圆心Y"] = centerY[i];
        //        dr["圆心Z"] = centerZ[i];
        //        dr["速度"] = interpolationVelocity[i];
        //        dr["加速度"] = interpolationAcc[i];
        //        dt.Rows.Add(dr);
        //    }
        //    return dt;
        //}

        //public void Display(DataGridView dgv, string[] tableHeaderName, DataTable dt)
        //{
        //    dt = new DataTable("插补数据");
        //    dt.Columns.Add(new DataColumn("编号", typeof(int)));//添加数据列
        //    dt.Columns.Add(new DataColumn("类型", typeof(int)));
        //    dt.Columns.Add(new DataColumn("终点X", typeof(int)));
        //    dt.Columns.Add(new DataColumn("终点Y", typeof(int)));
        //    dt.Columns.Add(new DataColumn("终点Z", typeof(int)));
        //    dt.Columns.Add(new DataColumn("圆心X", typeof(int)));
        //    dt.Columns.Add(new DataColumn("圆心Y", typeof(int)));
        //    dt.Columns.Add(new DataColumn("圆心Z", typeof(int)));
        //    dt.Columns.Add(new DataColumn("速度", typeof(int)));
        //    dt.Columns.Add(new DataColumn("加速度", typeof(int)));

        //    for (int i = 0; i < interpolationNumber.Count; i++)
        //    {
        //        DataRow dr = dt.NewRow();
        //        dr["编号"] = interpolationNumber[i];
        //        dr["类型"] = interpolationMode[i];
        //        dr["终点X"] = endX[i];
        //        dr["终点Y"] = endY[i];
        //        dr["终点Z"] = endZ[i];
        //        dr["圆心X"] = centerX[i];
        //        dr["圆心Y"] = centerY[i];
        //        dr["圆心Z"] = centerZ[i];
        //        dr["速度"] = interpolationVelocity[i];
        //        dr["加速度"] = interpolationAcc[i];
        //        dt.Rows.Add(dr);
        //    }
        //    dgv_InterpolationData.DataSource = dt;
        //}
    }
}
