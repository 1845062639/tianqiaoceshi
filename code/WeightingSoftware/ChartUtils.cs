using System;
using System.Drawing;
using DevExpress.Utils;
using DevExpress.XtraCharts;

namespace WeightingSoftware
{
    // Token: 0x02000009 RID: 9
    public static class ChartUtils
    {
        // Token: 0x060000C8 RID: 200 RVA: 0x0000688B File Offset: 0x00004A8B
        public static void AddDataFilter(this SeriesBase series, string columnName, object value, DataFilterCondition dataFilterCondition)
        {
            series.AddDataFilter(columnName, value.GetType().FullName, dataFilterCondition);
        }

        // Token: 0x060000C9 RID: 201 RVA: 0x000068AC File Offset: 0x00004AAC
        public static void SetXLableAngle(this ChartControl chart, int angle)
        {
            XYDiagram xydiagram = (XYDiagram)chart.Diagram;
            if (xydiagram != null)
            {
                xydiagram.AxisX.Label.Angle = angle;
            }
        }

        // Token: 0x060000CA RID: 202 RVA: 0x000068D9 File Offset: 0x00004AD9
        public static void SetYLableAngle(this ChartControl chart, int angle)
        {
            ((XYDiagram)chart.Diagram).AxisY.Label.Angle = angle;
        }

        // Token: 0x060000CB RID: 203 RVA: 0x000068F8 File Offset: 0x00004AF8
        public static void SetColorEach(this Series series, bool colorEach)
        {
            SeriesViewColorEachSupportBase seriesViewColorEachSupportBase = (SeriesViewColorEachSupportBase)series.View;
            if (seriesViewColorEachSupportBase != null)
            {
                seriesViewColorEachSupportBase.ColorEach = colorEach;
            }
        }

        // Token: 0x060000CC RID: 204 RVA: 0x0000691B File Offset: 0x00004B1B
        public static void SetCrosshair(this ChartControl chart, bool crosshair)
        {
            chart.CrosshairEnabled = (crosshair ? DefaultBoolean.True : DefaultBoolean.False);
            chart.CrosshairOptions.ShowArgumentLabels = crosshair;
            chart.CrosshairOptions.ShowArgumentLine = crosshair;
            chart.CrosshairOptions.ShowValueLabels = crosshair;
            chart.CrosshairOptions.ShowValueLine = crosshair;
        }

        // Token: 0x060000CD RID: 205 RVA: 0x0000695C File Offset: 0x00004B5C
        public static void AddTitle(this ChartControl chart, string title)
        {
            chart.Titles.Clear();
            ChartTitle chartTitle = new ChartTitle();
            chartTitle.Text = title;
            chartTitle.Visibility = DefaultBoolean.True;
            chart.Titles.Add(chartTitle);
        }

        // Token: 0x060000CE RID: 206 RVA: 0x00006998 File Offset: 0x00004B98
        public static void SetPiePercentage(this Series series)
        {
            if (series.View is PieSeriesView)
            {
                ((PiePointOptions)series.PointOptions).PercentOptions.ValueAsPercent = true;
                ((PiePointOptions)series.PointOptions).ValueNumericOptions.Format = NumericFormat.Percent;
                ((PiePointOptions)series.PointOptions).ValueNumericOptions.Precision = 0;
            }
        }

        // Token: 0x060000CF RID: 207 RVA: 0x000069F4 File Offset: 0x00004BF4
        public static void SetPieNumber(Series series)
        {
            if (series.View is PieSeriesView)
            {
                ((PiePointOptions)series.PointOptions).PercentOptions.ValueAsPercent = false;
                ((PiePointOptions)series.PointOptions).ValueNumericOptions.Format = NumericFormat.Number;
                ((PiePointOptions)series.PointOptions).ValueNumericOptions.Precision = 0;
            }
        }

        // Token: 0x060000D0 RID: 208 RVA: 0x00006A50 File Offset: 0x00004C50
        public static void SetHZTitle(ref ChartControl chartControl, string HTitle)
        {
            chartControl.Titles.Clear();
            ChartTitle chartTitle = new ChartTitle();
            chartTitle.Text = HTitle;
            chartTitle.TextColor = Color.Black;
            chartTitle.Indent = 5;
            chartTitle.Font = new Font("Tahoma", 14f, FontStyle.Bold);
            chartTitle.Dock = ChartTitleDockStyle.Top;
            chartTitle.Alignment = StringAlignment.Center;
            chartControl.Titles.Add(chartTitle);
        }
    }
}