using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using ZedGraph;
using System.Reflection;
using System.IO;

namespace HUWEI_COC_Test
{
    public partial class ZedGraphPanel : UserControl
    {
        public const Int16 NoAutoRefresh = -1;
        private Int16 _refreshRate = 10;
        private Int16 _maxPoints = 10000;
        private object _locker = new object();
        private Thread _thread;
        private bool _disposing;
        Dictionary<string, Queue<DataPair>> curveQueueList = new Dictionary<string, Queue<DataPair>>();
        struct DataPair
        {
            public DataPair(double x, double y)
            {
                _X = x;
                _y = y;
            }

            public double _X;
            public double _y;
        }
        public void SetDoubleBufferd(Control mcontrol)
        {
            typeof(Control).InvokeMember("DoubleBuffered", BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic, null, mcontrol, new object[] { true });
        }
        public ZedGraphPanel()
        {
            InitializeComponent();
         //   ZedGraphControl1.GraphPane.Chart.Fill = new Fill(Color.White, Color.LightSeaGreen, 45f);
            ZedGraphControl1.GraphPane.Fill = new Fill(Color.White, Color.LightGray, 45f);
            ZedGraphControl1.GraphPane.IsFontsScaled = false;

            ZedGraphControl1.GraphPane.Legend.IsVisible = true;
            ZedGraphControl1.GraphPane.Legend.FontSpec.Size = 10;

            ZedGraphControl1.GraphPane.Title.Text = "";
            ZedGraphControl1.GraphPane.Title.IsVisible = false;

            ZedGraphControl1.GraphPane.YAxis.MajorGrid.IsVisible = true;
            ZedGraphControl1.GraphPane.XAxis.MajorGrid.IsVisible = true;

            ZedGraphControl1.GraphPane.XAxis.Title.FontSpec.Size = 10;
            ZedGraphControl1.GraphPane.YAxis.Title.FontSpec.Size = 10;
            ZedGraphControl1.GraphPane.XAxis.Title.FontSpec.IsBold = false;
            ZedGraphControl1.GraphPane.YAxis.Title.FontSpec.IsBold = false;
            ZedGraphControl1.GraphPane.XAxis.Title.IsOmitMag = false;
            ZedGraphControl1.GraphPane.YAxis.Title.IsOmitMag = false;

            ZedGraphControl1.GraphPane.XAxis.Scale.FontSpec.Size = 10;
            ZedGraphControl1.GraphPane.YAxis.Scale.FontSpec.Size = 10;
            ZedGraphControl1.GraphPane.XAxis.Scale.MagAuto = false;
            ZedGraphControl1.GraphPane.YAxis.Scale.MagAuto = false;
            ZedGraphControl1.GraphPane.XAxis.Scale.IsUseTenPower = false;
            ZedGraphControl1.GraphPane.YAxis.Scale.IsUseTenPower = false;
            ZedGraphControl1.GraphPane.XAxis.Scale.FormatAuto = true;
            ZedGraphControl1.GraphPane.YAxis.Scale.FormatAuto = true;
            ZedGraphControl1.GraphPane.XAxis.Scale.IsPreventLabelOverlap = false;
            ZedGraphControl1.GraphPane.YAxis.Scale.IsPreventLabelOverlap = false;
            SetDoubleBufferd(ZedGraphControl1);
            SetDoubleBufferd(this);
            _thread = new Thread(new ThreadStart(ProcessQueue));
            _thread.IsBackground = true;
            _thread.Start();
        }
        public string Title
        {
            get { return ZedGraphControl1.GraphPane.Title.Text; }
            set
            {
                ZedGraphControl1.GraphPane.Title.Text = value;
                if (ZedGraphControl1.GraphPane.Title.Text == null | ZedGraphControl1.GraphPane.Title.Text == "")
                {
                    ZedGraphControl1.GraphPane.Title.IsVisible = false;
                }
                else
                {
                    ZedGraphControl1.GraphPane.Title.IsVisible = true;
                }
            }
        }
        public string TitlAxis
        {
            get { return ZedGraphControl1.GraphPane.XAxis.Title.Text; }
            set
            {
                ZedGraphControl1.GraphPane.XAxis.Title.Text = value;
                ZedGraphControl1.Invalidate();
            }
        }
        public string TitleX2Axis
        {
            get { return ZedGraphControl1.GraphPane.X2Axis.Title.Text; }
            set
            {
                ZedGraphControl1.GraphPane.X2Axis.Title.Text = value;
                ZedGraphControl1.Invalidate();
            }
        }
        public string TitleYAxis
        {
            get { return ZedGraphControl1.GraphPane.YAxis.Title.Text; }
            set
            {
                ZedGraphControl1.GraphPane.YAxis.Title.Text = value;
                ZedGraphControl1.Invalidate();
            }
        }
        public string TitleY2Axis
        {
            get { return ZedGraphControl1.GraphPane.Y2Axis.Title.Text; }
            set
            {
                ZedGraphControl1.GraphPane.Y2Axis.Title.Text = value;
                ZedGraphControl1.Invalidate();
            }
        }
        public string RefreshRateInMs
        {
            get { return _refreshRate.ToString(); }
            set { _refreshRate =Convert.ToInt16( value); }
        }
        public ZedGraphControl ZedGraphControl
        {
            get { return ZedGraphControl1; }
        }
        public GraphPane GraphPane
        {
            get { return ZedGraphControl1.GraphPane; }
        }

        public Int16 ReferenceCount { get; set; }

        public void Reset(string CurveName)
        {
            if (ZedGraphControl1.InvokeRequired)
            {
                ZedGraphControl1.Invoke(new Action<string>(Reset), new object[] { CurveName });
            }
            else
            {
                lock (_locker)
                {
                    curveQueueList[CurveName].Clear();
                    ZedGraphControl1.GraphPane.CurveList[CurveName].Clear();
                    Refresh();
                    ZedGraphControl1.ZoomOutAll(ZedGraphControl1.GraphPane);
                }
            }
        }
        public LineItem RegisterCurve(string curveName, Color lineColor, SymbolType symbolType, ushort symbolSize, Int16 maxPoints)
        {
            return RegisterCurve(curveName, lineColor, symbolType, symbolSize, maxPoints, false, false);
        }

        public LineItem RegisterCurve(string curveName, Color lineColor, SymbolType symbolType, ushort symbolSize, Int16 maxPoints, bool usingX2Axis, bool usingY2Axis)
        {
            lock (_locker)
            {
                if (curveQueueList.ContainsKey(curveName))
                {
                    throw new Exception(string.Format("The curve with the name of [{0}] is already registered.", curveName));
                }
                else
                {
                    _maxPoints = maxPoints;
                    LineItem line = ZedGraphControl1.GraphPane.AddCurve(curveName, new RollingPointPairList(maxPoints), lineColor, symbolType);
                    line.Symbol.Size = symbolSize;
                    line.Line.IsOptimizedDraw = false;
                    line.Line.IsVisible = true;
                    line.Line.StepType = StepType.NonStep;
                    line.Line.Style = System.Drawing.Drawing2D.DashStyle.Solid;
                    line.IsSelectable = true;
                    line.Line.IsAntiAlias = true;
                    line.Line.IsSmooth = true;
                    Queue<DataPair> qu = new Queue<DataPair>();
                    curveQueueList.Add(curveName, qu);
                    if (usingX2Axis)
                    {
                        line.IsX2Axis = true;
                        ZedGraphControl1.GraphPane.X2Axis.IsVisible = true;

                        ZedGraphControl1.GraphPane.X2Axis.MajorGrid.IsVisible = true;
                        ZedGraphControl1.GraphPane.X2Axis.Title.FontSpec.Size = 10;
                        ZedGraphControl1.GraphPane.X2Axis.Title.FontSpec.IsBold = false;
                        ZedGraphControl1.GraphPane.X2Axis.Title.IsOmitMag = true;

                        ZedGraphControl1.GraphPane.X2Axis.Scale.FontSpec.Size = 10;
                        ZedGraphControl1.GraphPane.X2Axis.Scale.MagAuto = false;
                        ZedGraphControl1.GraphPane.X2Axis.Scale.IsUseTenPower = false;
                        ZedGraphControl1.GraphPane.X2Axis.Scale.FormatAuto = true;
                        ZedGraphControl1.GraphPane.X2Axis.Scale.IsPreventLabelOverlap = false;
                        ZedGraphControl1.GraphPane.X2Axis.MajorTic.IsOpposite = false;
                        ZedGraphControl1.GraphPane.X2Axis.MinorTic.IsOpposite = false;
                        ZedGraphControl1.GraphPane.XAxis.MajorTic.IsOpposite = false;
                        ZedGraphControl1.GraphPane.XAxis.MinorTic.IsOpposite = false;
                    }
                    else
                    {
                        line.IsX2Axis = false;
                        ZedGraphControl1.GraphPane.XAxis.IsVisible = true;
                        ZedGraphControl1.GraphPane.XAxis.MajorGrid.IsVisible = true;
                        ZedGraphControl1.GraphPane.XAxis.Title.FontSpec.IsBold = false;
                        ZedGraphControl1.GraphPane.XAxis.Title.IsOmitMag = true;

                        ZedGraphControl1.GraphPane.XAxis.Scale.FontSpec.Size = 10;
                        ZedGraphControl1.GraphPane.XAxis.Scale.MagAuto = false;
                        ZedGraphControl1.GraphPane.XAxis.Scale.IsUseTenPower = false;
                        ZedGraphControl1.GraphPane.XAxis.Scale.FormatAuto = true;
                        ZedGraphControl1.GraphPane.XAxis.Scale.IsPreventLabelOverlap = false;
                        ZedGraphControl1.GraphPane.XAxis.MajorTic.IsOpposite = false;
                        ZedGraphControl1.GraphPane.XAxis.MinorTic.IsOpposite = false;
                    }
                    if (usingY2Axis)
                    {
                        line.IsY2Axis = true;
                        ZedGraphControl1.GraphPane.Y2Axis.IsVisible = true;

                        ZedGraphControl1.GraphPane.Y2Axis.MajorGrid.IsVisible = true;
                        ZedGraphControl1.GraphPane.Y2Axis.Title.FontSpec.Size = 10;
                        ZedGraphControl1.GraphPane.Y2Axis.Title.FontSpec.IsBold = false;
                        ZedGraphControl1.GraphPane.Y2Axis.Title.IsOmitMag = true;

                        ZedGraphControl1.GraphPane.Y2Axis.Scale.FontSpec.Size = 10;
                        ZedGraphControl1.GraphPane.Y2Axis.Scale.MagAuto = false;
                        ZedGraphControl1.GraphPane.Y2Axis.Scale.IsUseTenPower = false;
                        ZedGraphControl1.GraphPane.Y2Axis.Scale.FormatAuto = true;
                        ZedGraphControl1.GraphPane.Y2Axis.Scale.IsPreventLabelOverlap = false;
                        ZedGraphControl1.GraphPane.Y2Axis.MajorTic.IsOpposite = false;
                        ZedGraphControl1.GraphPane.Y2Axis.MinorTic.IsOpposite = false;
                        ZedGraphControl1.GraphPane.YAxis.MajorTic.IsOpposite = false;
                        ZedGraphControl1.GraphPane.YAxis.MinorTic.IsOpposite = false;
                    }
                    else
                    {
                        line.IsY2Axis = false;
                        ZedGraphControl1.GraphPane.YAxis.IsVisible = true;

                        ZedGraphControl1.GraphPane.YAxis.MajorGrid.IsVisible = true;
                        ZedGraphControl1.GraphPane.YAxis.Title.FontSpec.IsBold = false;
                        ZedGraphControl1.GraphPane.YAxis.Title.IsOmitMag = true;

                        ZedGraphControl1.GraphPane.YAxis.Scale.FontSpec.Size = 10;
                        ZedGraphControl1.GraphPane.YAxis.Scale.MagAuto = false;
                        ZedGraphControl1.GraphPane.YAxis.Scale.IsUseTenPower = false;
                        ZedGraphControl1.GraphPane.YAxis.Scale.FormatAuto = true;
                        ZedGraphControl1.GraphPane.YAxis.Scale.IsPreventLabelOverlap = false;
                    }
                    ZedGraphControl1.GraphPane.XAxis.Scale.MinGrace = 0;
                    ZedGraphControl1.GraphPane.XAxis.Scale.MaxGrace = 0;
                    ZedGraphControl1.GraphPane.XAxis.Scale.MajorStep = 1;
                    ZedGraphControl1.GraphPane.XAxis.Scale.MinorStep = 1;
                    ZedGraphControl1.GraphPane.XAxis.Scale.IsPreventLabelOverlap = true;

                    ZedGraphControl1.GraphPane.XAxis.MajorGrid.IsVisible = false;
                    ZedGraphControl1.GraphPane.XAxis.MinorGrid.IsVisible = false;

                    ZedGraphControl1.GraphPane.XAxis.MajorTic.Size = 0.2f;

                    return line;
                }
            }
        }
        public void AddPoint(string curveName, double x, double y)
        {
            if (ZedGraphControl1.InvokeRequired)
            {
                ZedGraphControl1.Invoke(new Action<string, double, double>(AddPoint), new object[] {
				curveName,
				x,
				y
			});
            }
            else
            {
                lock (_locker)
                {
                    if (!curveQueueList.ContainsKey(curveName))
                    {
                        throw new Exception(string.Format("The curve with the name of [{0}] is not registered.", curveName));
                    }
                    curveQueueList[curveName].Enqueue(new DataPair(x, y));
                    ShowPointValue(false);
                }
            }
        }
        public void AddPointList(string curveName, IPointList pointList)
        {
            if (ZedGraphControl1.InvokeRequired)
            {
                ZedGraphControl1.Invoke(new Action<string, IPointList>(AddPointList), new object[] {
				curveName,
				pointList
			});
            }
            else
            {
                lock (_locker)
                {
                    if (!curveQueueList.ContainsKey(curveName))
                    {
                        throw new Exception(string.Format("The curve with the name of [{0}] is not registered.", curveName));
                    }
                    ZedGraphControl1.GraphPane.CurveList[curveName].Points = pointList;
                }
            }
        }
        public void AddPointY(string curveName, double y)
        {
            if (ZedGraphControl1.InvokeRequired)
            {
                ZedGraphControl1.Invoke(new Action<string, double>(AddPointY), new object[] {
				curveName,
				y
			});
            }
            else
            {
                lock (_locker)
                {
                    if (!curveQueueList.ContainsKey(curveName))
                    {
                        throw new Exception(string.Format("The curve with the name of [{0}] is not registered.", curveName));
                    }
                    ReferenceCount =(short)( ReferenceCount + 1);
                    curveQueueList[curveName].Enqueue(new DataPair(ReferenceCount, y));
                    ShowPointValue(false);
                }
            }
        }
        public void AddPointYlist(string curveName, double[] y)
        {
            if (ZedGraphControl1.InvokeRequired)
            {
                ZedGraphControl1.Invoke(new Action<string, double[]>(AddPointYlist), new object[] {
				curveName,
				y
			});
            }
            else
            {
                lock (_locker)
                {
                    if (!curveQueueList.ContainsKey(curveName))
                    {
                        throw new Exception(string.Format("The curve with the name of [{0}] is not registered.", curveName));
                    }
                    for (int i = 0; i <= y.Length - 1; i++)
                    {
                        AddPointY(curveName, y[i]);
                    }
                }
            }
        }
        public virtual void Refresh()
        {
            if (ZedGraphControl1.InvokeRequired)
            {
                ZedGraphControl1.Invoke(new Action(Refresh));
            }
            else
            {
                RefleshHelper();
                // Me.Refresh()
            }
        }
        public void SavePointValue(string curveName, string filePath)
        {
            lock (_locker)
            {
                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    int length = ZedGraphControl1.GraphPane.CurveList[curveName].Points.Count;
                    for (int x = 0; x <= length - 1; x++)
                    {
                        PointPair pp = ZedGraphControl1.GraphPane.CurveList[curveName].Points[x];
                        sw.WriteLine(string.Format("{0},{1}", pp.X, pp.Y));
                    }
                }
            }
        }
        public Bitmap SaveBitmap()
        {
            
                Refresh();
                    return (Bitmap) ZedGraphControl1.GetImage();
              
            
        }
        public void ClearGraph()
        {
            if (ZedGraphControl1.InvokeRequired)
            {
                ZedGraphControl1.Invoke(new Action(ClearGraph));
            }
            else
            {
                lock (_locker)
                {
                    ReferenceCount = 0;
                    int ln = ZedGraphControl1.GraphPane.CurveList.Count;
                    for (Int16 i = 0; i <= ln - 1; i++)
                    {
                        ZedGraphControl1.GraphPane.CurveList[i].Clear();
                    }
                    Refresh();
                    ZedGraphControl1.ZoomOutAll(ZedGraphControl1.GraphPane);
                }
            }
        }
        public LineItem GetLineItem(string curveName)
        {
            return (LineItem)ZedGraphControl1.GraphPane.CurveList[curveName];
        }
        private void ProcessQueue()
        {
            while (true)
            {
                if (this.Disposing | this.IsDisposed)
                {
                    return;
                }
                if (_refreshRate <= NoAutoRefresh)
                {
                    System.Threading.Thread.Sleep(1000);
                }
                else
                {
                    System.Threading.Thread.Sleep(_refreshRate);
                    RefleshHelper();
                }

                if (_disposing)
                {
                    return;
                }
            }
        }
        private void ShowPointValue(bool show)
        {
            if (ZedGraphControl1.IsShowPointValues != show)
            {
                ZedGraphControl1.IsShowPointValues = show;
                ZedGraphControl1.IsShowContextMenu = show;
                ZedGraphControl1.IsEnableZoom = show;
            }
        }
        private bool IsContainData()
        {
            foreach (KeyValuePair<string, Queue<DataPair>> kvp in curveQueueList)
            {
                if (kvp.Value.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }
        private void RefleshHelper()
        {
            lock (_locker)
            {
                foreach (KeyValuePair<string, Queue<DataPair>> kvp in curveQueueList)
                {
                    Int32 cnt = kvp.Value.Count;
                    for (Int16 x = 0; x <= cnt - 1; x++)
                    {
                        DataPair pp = (DataPair)kvp.Value.Dequeue();
                        ZedGraphControl1.GraphPane.CurveList[kvp.Key].AddPoint(pp._X, pp._y);
                         
                    }
                }
            }
            lock (ZedGraphControl1)
            {
                if (ZedGraphControl1 != null && !ZedGraphControl1.IsDisposed && ZedGraphControl1.IsHandleCreated)
                {
                    ZedGraphControl1.AxisChange();
                    ZedGraphControl1.Invalidate();
                    ShowPointValue(!IsContainData());
                }
            }
        }

    }
}
