using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using DevExpress.Data;
using DevExpress.DataAccess.Excel;
using DevExpress.Spreadsheet;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Commands;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars.Ribbon.Gallery;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGauges.Base;
using DevExpress.XtraGauges.Core.Base;
using DevExpress.XtraGauges.Core.Drawing;
using DevExpress.XtraGauges.Core.Model;
using DevExpress.XtraGauges.Win;
using DevExpress.XtraGauges.Win.Gauges.Circular;
using DevExpress.XtraGauges.Win.Gauges.Digital;
using DevExpress.XtraGauges.Win.Gauges.State;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.EditForm;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using DevExpress.XtraNavBar;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraSpreadsheet;
using DevExpress.XtraSpreadsheet.UI;
using Sharp7;
using SuperDog;
using WeightingSoftware.Properties;
using ZBobb;

namespace WeightingSoftware
{
    // Token: 0x0200000C RID: 12
    public partial class MainForm : XtraForm
    {
        // Token: 0x060000D9 RID: 217 RVA: 0x00007304 File Offset: 0x00005504
        protected string getTimeSpan()
        {
            string bc_First_StartTime = MainForm.BC_First_StartTime;
            string bc_First_EndTime = MainForm.BC_First_EndTime;
            TimeSpan timeOfDay = DateTime.Parse(bc_First_StartTime).TimeOfDay;
            TimeSpan timeOfDay2 = DateTime.Parse(bc_First_EndTime).TimeOfDay;
            string bc_Second_StartTime = MainForm.BC_Second_StartTime;
            string bc_Second_EndTime = MainForm.BC_Second_EndTime;
            TimeSpan timeOfDay3 = DateTime.Parse(bc_Second_StartTime).TimeOfDay;
            TimeSpan timeOfDay4 = DateTime.Parse(bc_Second_EndTime).TimeOfDay;
            string bc_Thrid_StartTime = MainForm.BC_Thrid_StartTime;
            string bc_Thrid_EndTime = MainForm.BC_Thrid_EndTime;
            TimeSpan timeOfDay5 = DateTime.Parse(bc_Thrid_StartTime).TimeOfDay;
            TimeSpan timeOfDay6 = DateTime.Parse(bc_Thrid_EndTime).TimeOfDay;
            TimeSpan timeOfDay7 = DateTime.Now.TimeOfDay;
            if (MainForm.BC_Total == 3)
            {
                if (timeOfDay7 > timeOfDay && timeOfDay7 <= timeOfDay2)
                {
                    return MainForm.BC_First_name;
                }
                if (timeOfDay7 > timeOfDay3 && timeOfDay7 <= timeOfDay4)
                {
                    return MainForm.BC_Second_name;
                }
                return MainForm.BC_Thrid_name;
            }
            else if (MainForm.BC_Total == 2)
            {
                if (timeOfDay7 > timeOfDay && timeOfDay7 <= timeOfDay2)
                {
                    return MainForm.BC_First_name;
                }
                return MainForm.BC_Second_name;
            }
            else
            {
                if (MainForm.BC_Total == 1)
                {
                    return MainForm.BC_First_name;
                }
                return "null";
            }
        }

        // Token: 0x060000DA RID: 218 RVA: 0x00007424 File Offset: 0x00005624
        public void historyAWrite()
        {
            if (this.APutDown_Weight < 1.0)
            {
                return;
            }
            DateTime now = DateTime.Now;
            if (this.lastWeightAddA.LuNumber != 0 && (now - this.lastWeightAddA.Dt).TotalSeconds < (double)this.IntervalTime)
            {
                return;
            }
            this.lastWeightAddA.Dt = now;
            this.lastWeightAddA.WorkName = this.getTimeSpan();
            this.lastWeightAddA.CraneName = this.CheName1;
            this.lastWeightAddA.LuNumber = this.APutDown_Number;
            this.lastWeightAddA.Weight = this.APutDown_Weight;
            this.luWeight_Now[this.APutDown_Number] = this.APutDown_Weight;
            MySQL mySQL = new MySQL();
            try
            {
                mySQL.WeightInfoAdd(this.lastWeightAddA);
                MainForm.Sql_Connect_Right = true;
            }
            catch
            {
                MainForm.Sql_Connect_Right = false;
            }
        }

        // Token: 0x060000DB RID: 219 RVA: 0x00007510 File Offset: 0x00005710
        public void historyBWrite()
        {
            if (this.BPutDown_Weight < 1.0)
            {
                return;
            }
            DateTime now = DateTime.Now;
            if (this.lastWeightAddB.LuNumber != 0 && (now - this.lastWeightAddB.Dt).TotalSeconds < (double)this.IntervalTime)
            {
                return;
            }
            this.lastWeightAddB.Dt = now;
            this.lastWeightAddB.WorkName = this.getTimeSpan();
            this.lastWeightAddB.CraneName = this.CheName2;
            this.lastWeightAddB.LuNumber = this.BPutDown_Number;
            this.lastWeightAddB.Weight = this.BPutDown_Weight;
            this.luWeight_Now[this.BPutDown_Number] = this.BPutDown_Weight;
            MySQL mySQL = new MySQL();
            try
            {
                mySQL.WeightInfoAdd(this.lastWeightAddB);
                MainForm.Sql_Connect_Right = true;
            }
            catch
            {
                MainForm.Sql_Connect_Right = false;
            }
        }

        // Token: 0x060000DC RID: 220 RVA: 0x000075FC File Offset: 0x000057FC
        public void historyCWrite()
        {
            if (this.CPutDown_Weight < 1.0)
            {
                return;
            }
            DateTime now = DateTime.Now;
            if (this.lastWeightAddC.LuNumber != 0 && (now - this.lastWeightAddC.Dt).TotalSeconds < (double)this.IntervalTime)
            {
                return;
            }
            this.lastWeightAddC.Dt = now;
            this.lastWeightAddC.WorkName = this.getTimeSpan();
            this.lastWeightAddC.CraneName = this.CheName3;
            this.lastWeightAddC.LuNumber = this.CPutDown_Number;
            this.lastWeightAddC.Weight = this.CPutDown_Weight;
            this.luWeight_Now[this.CPutDown_Number] = this.CPutDown_Weight;
            MySQL mySQL = new MySQL();
            try
            {
                mySQL.WeightInfoAdd(this.lastWeightAddC);
                MainForm.Sql_Connect_Right = true;
            }
            catch
            {
                MainForm.Sql_Connect_Right = false;
            }
        }

        // Token: 0x060000DD RID: 221 RVA: 0x000076E8 File Offset: 0x000058E8
        public void CraneAOPCSetandStart()
        {
            try
            {
                this.CraneAReadPLC = new Thread(delegate ()
                {
                    this.CraneAReadplc();
                });
                this.CraneAReadPLC.Start();
            }
            catch
            {
                this.CraneAConnect = false;
            }
        }

        // Token: 0x060000DE RID: 222 RVA: 0x00007734 File Offset: 0x00005934
        public void CraneBOPCSetandStart()
        {
            try
            {
                this.CraneBReadPLC = new Thread(delegate ()
                {
                    this.CraneBReadplc();
                });
                this.CraneBReadPLC.Start();
            }
            catch
            {
                this.CraneBConnect = false;
            }
        }

        // Token: 0x060000DF RID: 223 RVA: 0x00007780 File Offset: 0x00005980
        public void CraneCOPCSetandStart()
        {
            try
            {
                this.CraneCReadPLC = new Thread(delegate ()
                {
                    this.CraneCReadplc();
                });
                this.CraneCReadPLC.Start();
            }
            catch
            {
                this.CraneBConnect = false;
            }
        }

        // Token: 0x060000E0 RID: 224 RVA: 0x000077CC File Offset: 0x000059CC
        public void DCSOPCSetandStart()
        {
            try
            {
                this.DCSReadPLC = new Thread(delegate ()
                {
                    this.DCSReadplc();
                });
                this.DCSReadPLC.Start();
            }
            catch
            {
                this.DCSConnect = false;
            }
        }

        // Token: 0x060000E1 RID: 225 RVA: 0x00007818 File Offset: 0x00005A18
        private int BufferToDec(byte[] bytes, int start, int end)
        {
            string text = "";
            for (int i = start; i <= end; i++)
            {
                string str = bytes[i].ToString("X2");
                text += str;
            }
            int num = Convert.ToInt32(text, 16);
            if (num > Convert.ToInt32("7FFF", 16))
            {
                num -= Convert.ToInt32("10000", 16);
            }
            return num;
        }

        // Token: 0x060000E2 RID: 226 RVA: 0x0000787C File Offset: 0x00005A7C
        public void CraneAReadplc()
        {
            this.lastWeightAddA.LuNumber = 0;
            do
            {
                Thread.Sleep(200);
                try
                {
                    if (!this.CraneAConnect)
                    {
                        if (this.PLC_AClient.ConnectTo(MainForm.PLC_AConStr_IP, MainForm.PLC_AConStr_Rack, MainForm.PLC_AConStr_Slot) == 0)
                        {
                            this.CraneAConnect = true;
                        }
                        else
                        {
                            this.CraneAConnect = false;
                            this.AWeight_Now = 0.0;
                            this.ALocation_Now = 0;
                            this.APutDown_Weight = 0.0;
                            this.APutDown_Number = 0;
                        }
                    }
                }
                catch
                {
                    this.AWeight_Now = 0.0;
                    this.ALocation_Now = 0;
                    this.APutDown_Weight = 0.0;
                    this.APutDown_Number = 0;
                }
                try
                {
                    if (this.CraneAConnect)
                    {
                        try
                        {
                            object obj = MainForm.sumDataLock;
                            lock (obj)
                            {
                                for (int i = 0; i < this.current_SumData.Rows.Count; i++)
                                {
                                    if (Convert.ToInt16(this.current_SumData.Rows[i]["投入炉号"]) >= 1 && Convert.ToInt16(this.current_SumData.Rows[i]["投入炉号"]) <= 4)
                                    {
                                        int num = (int)Convert.ToInt16(this.current_SumData.Rows[i]["投入炉号"]);
                                        byte[] buffer = new byte[16];
                                        int value = (int)(Convert.ToDouble(this.current_SumData.Rows[i]["合计炉重"]) * 1000.0) / 10;
                                        S7.SetDIntAt(buffer, 0, value);
                                        for (int j = 0; j < MainForm.BC_Total; j++)
                                        {
                                            int value2 = (int)(Convert.ToDouble(this.current_SumData.Rows[i][3 + j]) * 1000.0) / 10;
                                            S7.SetDIntAt(buffer, 4 * (j + 1), value2);
                                        }
                                        if (this.PLC_AClient.DBWrite(MainForm.PLC_AConStr_DB, 34 + 16 * (num - 1), 4 * (MainForm.BC_Total + 1), buffer) != 0)
                                        {
                                            break;
                                        }
                                        Thread.Sleep(10);
                                    }
                                }
                            }
                        }
                        catch
                        {
                        }
                        int num2 = 0;
                        int num3 = 0;
                        int num4 = this.PLC_AClient.ReadArea(132, MainForm.PLC_AConStr_DB, 0, 4, 5, this.PLC_AReceiveBuffer, ref num3);
                        if (num4 == 0)
                        {
                            this.AWeight_Now = (double)this.BufferToDec(this.PLC_AReceiveBuffer, 0, 1) / 100.0;
                            this.ALocation_Now = this.BufferToDec(this.PLC_AReceiveBuffer, 2, 3);
                            this.APutDown_Weight = (double)this.BufferToDec(this.PLC_AReceiveBuffer, 4, 5) / 100.0;
                            this.APutDown_Number = this.BufferToDec(this.PLC_AReceiveBuffer, 6, 7);
                            if (this.APutDown_Number != 0)
                            {
                                byte[] buffer2 = new byte[]
                                {
                                    0,
                                    0
                                };
                                do
                                {
                                    Thread.Sleep(10);
                                    num2++;
                                    num4 = this.PLC_AClient.WriteArea(132, MainForm.PLC_AConStr_DB, 6, 1, 5, buffer2, ref num3);
                                }
                                while (num4 != 0 && num2 < 10);
                            }
                            if (num4 == 0 && num2 < 5)
                            {
                                this.CraneAConnect = true;
                                if (this.APutDown_Number != 0)
                                {
                                    base.Invoke(new MainForm.MyADelegate(this.historyAWrite));
                                }
                            }
                            else
                            {
                                this.CraneAConnect = false;
                                this.PLC_AClient.Disconnect();
                                this.AWeight_Now = 0.0;
                                this.ALocation_Now = 0;
                                this.APutDown_Weight = 0.0;
                                this.APutDown_Number = 0;
                            }
                        }
                        else
                        {
                            this.AWeight_Now = 0.0;
                            this.ALocation_Now = 0;
                            this.APutDown_Weight = 0.0;
                            this.APutDown_Number = 0;
                            this.PLC_AClient.Disconnect();
                            this.CraneAConnect = false;
                        }
                    }
                }
                catch
                {
                    this.CraneAConnect = false;
                    this.AWeight_Now = 0.0;
                    this.ALocation_Now = 0;
                    this.APutDown_Weight = 0.0;
                    this.APutDown_Number = 0;
                    try
                    {
                        this.PLC_AClient.Disconnect();
                    }
                    catch
                    {
                    }
                }
            }
            while (!this.NotRead);
            Console.WriteLine("123");
        }

        // Token: 0x060000E3 RID: 227 RVA: 0x00007D20 File Offset: 0x00005F20
        public void CraneBReadplc()
        {
            this.lastWeightAddB.LuNumber = 0;
            do
            {
                Thread.Sleep(200);
                try
                {
                    if (!this.CraneBConnect)
                    {
                        if (this.PLC_BClient.ConnectTo(MainForm.PLC_BConStr_IP, MainForm.PLC_BConStr_Rack, MainForm.PLC_BConStr_Slot) == 0)
                        {
                            this.CraneBConnect = true;
                        }
                        else
                        {
                            this.CraneBConnect = false;
                            this.BWeight_Now = 0.0;
                            this.BLocation_Now = 0;
                            this.BPutDown_Weight = 0.0;
                            this.BPutDown_Number = 0;
                        }
                    }
                }
                catch
                {
                    this.BWeight_Now = 0.0;
                    this.BLocation_Now = 0;
                    this.BPutDown_Weight = 0.0;
                    this.BPutDown_Number = 0;
                }
                try
                {
                    if (this.CraneBConnect)
                    {
                        int num = 0;
                        int num2 = 0;
                        int num3 = this.PLC_BClient.ReadArea(132, MainForm.PLC_BConStr_DB, 0, 4, 5, this.PLC_BReceiveBuffer, ref num2);
                        if (num3 == 0)
                        {
                            this.CraneBConnect = true;
                            this.BWeight_Now = (double)this.BufferToDec(this.PLC_BReceiveBuffer, 0, 1) / 100.0;
                            this.BLocation_Now = this.BufferToDec(this.PLC_BReceiveBuffer, 2, 3);
                            this.BPutDown_Weight = (double)this.BufferToDec(this.PLC_BReceiveBuffer, 4, 5) / 100.0;
                            this.BPutDown_Number = this.BufferToDec(this.PLC_BReceiveBuffer, 6, 7);
                            if (this.BPutDown_Number != 0)
                            {
                                byte[] buffer = new byte[]
                                {
                                    0,
                                    0
                                };
                                do
                                {
                                    Thread.Sleep(10);
                                    num++;
                                    num3 = this.PLC_BClient.WriteArea(132, MainForm.PLC_BConStr_DB, 6, 1, 5, buffer, ref num2);
                                }
                                while (num3 != 0 && num < 10);
                            }
                            if (num3 == 0 && num < 5)
                            {
                                this.CraneBConnect = true;
                                if (this.BPutDown_Number != 0)
                                {
                                    base.Invoke(new MainForm.MyBDelegate(this.historyBWrite));
                                }
                            }
                            else
                            {
                                this.CraneBConnect = false;
                                this.BWeight_Now = 0.0;
                                this.BLocation_Now = 0;
                                this.BPutDown_Weight = 0.0;
                                this.BPutDown_Number = 0;
                            }
                        }
                        else
                        {
                            this.BWeight_Now = 0.0;
                            this.BLocation_Now = 0;
                            this.BPutDown_Weight = 0.0;
                            this.BPutDown_Number = 0;
                            this.CraneBConnect = false;
                        }
                    }
                }
                catch
                {
                    this.CraneBConnect = false;
                    this.BWeight_Now = 0.0;
                    this.BLocation_Now = 0;
                    this.BPutDown_Weight = 0.0;
                    this.BPutDown_Number = 0;
                    try
                    {
                        this.PLC_BClient.Disconnect();
                    }
                    catch
                    {
                    }
                }
            }
            while (!this.NotRead);
        }

        // Token: 0x060000E4 RID: 228 RVA: 0x00007FF4 File Offset: 0x000061F4
        public void CraneCReadplc()
        {
            this.lastWeightAddC.LuNumber = 0;
            do
            {
                Thread.Sleep(200);
                try
                {
                    if (!this.CraneCConnect)
                    {
                        if (this.PLC_CClient.ConnectTo(MainForm.PLC_CConStr_IP, MainForm.PLC_CConStr_Rack, MainForm.PLC_CConStr_Slot) == 0)
                        {
                            this.CraneCConnect = true;
                        }
                        else
                        {
                            this.CraneCConnect = false;
                            this.CWeight_Now = 0.0;
                            this.CLocation_Now = 0;
                            this.CPutDown_Weight = 0.0;
                            this.CPutDown_Number = 0;
                        }
                    }
                }
                catch
                {
                    this.CWeight_Now = 0.0;
                    this.CLocation_Now = 0;
                    this.CPutDown_Weight = 0.0;
                    this.CPutDown_Number = 0;
                }
                try
                {
                    if (this.CraneCConnect)
                    {
                        int num = 0;
                        int num2 = 0;
                        int num3 = this.PLC_CClient.ReadArea(132, MainForm.PLC_CConStr_DB, 0, 4, 5, this.PLC_CReceiveBuffer, ref num2);
                        if (num3 == 0)
                        {
                            this.CraneCConnect = true;
                            this.CWeight_Now = (double)this.BufferToDec(this.PLC_CReceiveBuffer, 0, 1) / 100.0;
                            this.CLocation_Now = this.BufferToDec(this.PLC_CReceiveBuffer, 2, 3);
                            this.CPutDown_Weight = (double)this.BufferToDec(this.PLC_CReceiveBuffer, 4, 5) / 100.0;
                            this.CPutDown_Number = this.BufferToDec(this.PLC_CReceiveBuffer, 6, 7);
                            if (this.CPutDown_Number != 0)
                            {
                                byte[] buffer = new byte[]
                                {
                                    0,
                                    0
                                };
                                do
                                {
                                    Thread.Sleep(10);
                                    num++;
                                    num3 = this.PLC_CClient.WriteArea(132, MainForm.PLC_CConStr_DB, 6, 1, 5, buffer, ref num2);
                                }
                                while (num3 != 0 && num < 10);
                            }
                            if (num3 == 0 && num < 5)
                            {
                                this.CraneCConnect = true;
                                if (this.CPutDown_Number != 0)
                                {
                                    base.Invoke(new MainForm.MyBDelegate(this.historyCWrite));
                                }
                            }
                            else
                            {
                                this.CraneCConnect = false;
                                this.CWeight_Now = 0.0;
                                this.CLocation_Now = 0;
                                this.CPutDown_Weight = 0.0;
                                this.CPutDown_Number = 0;
                            }
                        }
                        else
                        {
                            this.CWeight_Now = 0.0;
                            this.CLocation_Now = 0;
                            this.CPutDown_Weight = 0.0;
                            this.CPutDown_Number = 0;
                            this.CraneCConnect = false;
                        }
                    }
                }
                catch
                {
                    this.CraneCConnect = false;
                    this.CWeight_Now = 0.0;
                    this.CLocation_Now = 0;
                    this.CPutDown_Weight = 0.0;
                    this.CPutDown_Number = 0;
                    try
                    {
                        this.PLC_CClient.Disconnect();
                    }
                    catch
                    {
                    }
                }
            }
            while (!this.NotRead);
        }

        // Token: 0x060000E5 RID: 229 RVA: 0x000082C8 File Offset: 0x000064C8
        public void DCSReadplc()
        {
            do
            {
                Thread.Sleep(200);
                try
                {
                    if (!this.DCSConnect)
                    {
                        if (this.DCS_Client.ConnectTo(MainForm.DCS_ConStr_IP, MainForm.DCS_ConStr_Rack, MainForm.DCS_ConStr_Slot) == 0)
                        {
                            this.DCSConnect = true;
                        }
                        else
                        {
                            this.DCSConnect = false;
                        }
                    }
                }
                catch
                {
                }
                try
                {
                    if (this.DCSConnect)
                    {
                        int num = 0;
                        object obj = MainForm.sumDataLock;
                        lock (obj)
                        {
                            for (int i = 0; i < this.current_SumData.Rows.Count; i++)
                            {
                                if (Convert.ToInt16(this.current_SumData.Rows[i]["投入炉号"]) >= 1 && Convert.ToInt16(this.current_SumData.Rows[i]["投入炉号"]) <= 4)
                                {
                                    int num2 = (int)Convert.ToInt16(this.current_SumData.Rows[i]["投入炉号"]);
                                    int value = (int)(Convert.ToDouble(this.current_SumData.Rows[i]["合计炉重"]) * 1000.0) / 10;
                                    int num3 = this.DCS_Client.WriteArea(132, MainForm.DCS_ConStr_DB, 600 + (num2 - 1) * 20 + 4, 1, 7, this.intToBytes(value), ref num);
                                    int value2 = (int)(this.luWeight_Now[num2] * 1000.0) / 10;
                                    num3 = this.DCS_Client.WriteArea(132, MainForm.DCS_ConStr_DB, 600 + (num2 - 1) * 20, 1, 7, this.intToBytes(value2), ref num);
                                    for (int j = 0; j < MainForm.BC_Total; j++)
                                    {
                                        int value3 = (int)(Convert.ToDouble(this.current_SumData.Rows[i][3 + j]) * 1000.0) / 10;
                                        this.DCS_Client.WriteArea(132, MainForm.DCS_ConStr_DB, 600 + (num2 - 1) * 20 + (j + 2) * 4, 4, 2, this.intToBytes(value3), ref num);
                                    }
                                    if (num3 != 0)
                                    {
                                        this.DCSConnect = false;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    this.DCSConnect = false;
                }
            }
            while (!this.NotRead);
        }

        // Token: 0x060000E6 RID: 230 RVA: 0x00008564 File Offset: 0x00006764
        public byte[] intToBytes(int value)
        {
            return new byte[]
            {
                (byte)(value >> 24 & 255),
                (byte)(value >> 16 & 255),
                (byte)(value >> 8 & 255),
                (byte)(value & 255)
            };
        }

        // Token: 0x060000E7 RID: 231 RVA: 0x000085A0 File Offset: 0x000067A0
        public MainForm()
        {
            SplashScreenManager.ShowForm(typeof(Form_SplashScreen));
            this.InitializeComponent();
            this.InitSkinGallery();
            SplashScreenManager.CloseForm(true);
            base.SizeChanged += this.MainForm_SizeChanged;
            try
            {
                this.ribbonLogoHelper1.Image = Image.FromFile("Resources\\logo.png");
            }
            catch
            {
            }
            this.calControlPos();
        }

        // Token: 0x060000E8 RID: 232 RVA: 0x000086F8 File Offset: 0x000068F8
        private void MainForm_SizeChanged(object sender, EventArgs e)
        {
            this.calControlPos();
        }

        // Token: 0x060000E9 RID: 233 RVA: 0x00008700 File Offset: 0x00006900
        private void calControlPos()
        {
            this.ribbonControl.Dock = DockStyle.None;
            this.tabPane_Form.Dock = DockStyle.None;
            this.ribbonControl.Location = new Point(2, 2);
            this.ribbonControl.Height = 100;
            this.ribbonControl.Width = base.Width - 20;
            this.tabPane_Form.Top = this.ribbonControl.Bottom - 30;
            this.tabPane_Form.Width = base.Width - 20;
            this.tabPane_Form.Height = base.Height - 100 - 25;
            this.tabPane_Form.Invalidate();
            this.tableLayoutPanel2.Invalidate();
            this.tableLayoutPanel3.Invalidate();
            this.tableLayoutPanel4.Invalidate();
        }

        // Token: 0x060000EA RID: 234 RVA: 0x000087C8 File Offset: 0x000069C8
        private void InitSkinGallery()
        {
            SkinHelper.InitSkinGallery(this.rgbiSkins, true);
        }

        // Token: 0x060000EB RID: 235 RVA: 0x00005B8E File Offset: 0x00003D8E
        private void Button_Exit_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Close();
        }

        // Token: 0x060000EC RID: 236 RVA: 0x000087D8 File Offset: 0x000069D8
        private void ConnectPLC()
        {
            this.CraneAConnect = false;
            this.CraneBConnect = false;
            this.CraneCConnect = false;
            this.DCSConnect = false;
            this.NotRead = true;
            Thread.Sleep(1000);
            try
            {
                this.PLC_AClient.Disconnect();
            }
            catch
            {
            }
            try
            {
                this.PLC_BClient.Disconnect();
            }
            catch
            {
            }
            try
            {
                this.PLC_CClient.Disconnect();
            }
            catch
            {
            }
            try
            {
                this.DCS_Client.Disconnect();
            }
            catch
            {
            }
            try
            {
                this.CraneAReadPLC.Abort();
            }
            catch
            {
            }
            try
            {
                this.CraneBReadPLC.Abort();
            }
            catch
            {
            }
            try
            {
                this.CraneCReadPLC.Abort();
            }
            catch
            {
            }
            try
            {
                this.DCSReadPLC.Abort();
            }
            catch
            {
            }
            Thread.Sleep(2000);
            this.NotRead = false;
            try
            {
                this.CraneAOPCSetandStart();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.ToString());
            }
            try
            {
                this.CraneBOPCSetandStart();
            }
            catch (Exception ex2)
            {
                XtraMessageBox.Show(ex2.ToString());
            }
            try
            {
                this.CraneCOPCSetandStart();
            }
            catch (Exception ex3)
            {
                XtraMessageBox.Show(ex3.ToString());
            }
            try
            {
                this.DCSOPCSetandStart();
            }
            catch (Exception ex4)
            {
                XtraMessageBox.Show(ex4.ToString());
            }
        }

        // Token: 0x060000ED RID: 237 RVA: 0x0000899C File Offset: 0x00006B9C
        private void MainForm_Load(object sender, EventArgs e)
        {
            this.LoadConfiguration();
            this.FormTitleCenter();
            this.dateEdit_ReportStart.DateTime = DateTime.Now;
            this.dateEdit_ReportStart.Properties.DisplayFormat.FormatString = "yyyy年MM月dd日";
            this.dateEdit_ReportStart.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            this.dateEdit_ReportStart.Properties.Mask.EditMask = "yyyy年MM月dd日";
            if (this.tabPane_Form.SelectedPage != this.tabPane_Form.Pages[0])
            {
                this.tabPane_Form.SelectedPageIndex = 0;
            }
            this.timer_Refersh.Enabled = true;
            this.label_KeyDue.Visible = false;
            this.labelControl19.Text = "#" + this.CheName1 + "车IP:";
            this.labelControl35.Text = this.CheName1 + "车状态：";
            this.labelControl20.Text = "#" + this.CheName2 + "车IP:";
            this.labelControl36.Text = this.CheName2 + "车状态：";
            this.labelControl6.Text = "#" + this.CheName3 + "车IP:";
            this.labelControl38.Text = this.CheName3 + "车状态：";
        }

        // Token: 0x060000EE RID: 238 RVA: 0x00008B04 File Offset: 0x00006D04
        public DateTime ConvertIntDatetime(double utc)
        {
            return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddSeconds(utc).AddHours(8.0);
        }

        // Token: 0x060000EF RID: 239 RVA: 0x00008B44 File Offset: 0x00006D44
        private void FormTitleCenter()
        {
            Graphics graphics = base.CreateGraphics();
            double num = (double)((float)(base.Width / 2) - graphics.MeasureString(this.Text.Trim(), this.Font).Width / 2f + (float)(base.Width / 2));
            double num2 = (double)graphics.MeasureString("*", this.Font).Width;
            string text = " ";
            double num3 = 0.0;
            while (num3 + num2 < num)
            {
                text += "*";
                num3 += num2;
            }
            this.Text = text.Replace("*", " ") + this.Text.Trim();
        }

        // Token: 0x060000F0 RID: 240 RVA: 0x00008C02 File Offset: 0x00006E02
        private void MainForm_Resize(object sender, EventArgs e)
        {
            this.FormTitleCenter();
        }

        // Token: 0x060000F1 RID: 241 RVA: 0x00008C0A File Offset: 0x00006E0A
        private void barButton_MainForm_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (this.tabPane_Form.SelectedPage != this.tabPane_Form.Pages[0])
            {
                this.tabPane_Form.SelectedPageIndex = 0;
            }
        }

        // Token: 0x060000F2 RID: 242 RVA: 0x00008C36 File Offset: 0x00006E36
        private void barButton_DataView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (this.tabPane_Form.SelectedPage != this.tabPane_Form.Pages[1])
            {
                this.tabPane_Form.SelectedPageIndex = 1;
            }
        }

        // Token: 0x060000F3 RID: 243 RVA: 0x00008C64 File Offset: 0x00006E64
        private void timer_Close_Tick(object sender, EventArgs e)
        {
            this.NotRead = true;
            try
            {
                if (this.CraneAReadPLC.IsAlive)
                {
                    this.CraneAReadPLC.Abort();
                }
            }
            catch
            {
            }
            try
            {
                if (this.CraneBReadPLC.IsAlive)
                {
                    this.CraneBReadPLC.Abort();
                }
            }
            catch
            {
            }
            Application.Exit();
        }

        // Token: 0x060000F4 RID: 244 RVA: 0x00005B96 File Offset: 0x00003D96
        private void comboBoxEdit_StatisticalType_SelectedIndexChanged_1(object sender, EventArgs e)
        {
        }

        // Token: 0x060000F5 RID: 245 RVA: 0x00008CD4 File Offset: 0x00006ED4
        private void iSave_ItemClick(object sender, ItemClickEventArgs e)
        {
            new AboutForm().ShowDialog();
        }

        // Token: 0x060000F6 RID: 246 RVA: 0x00008CE1 File Offset: 0x00006EE1
        private void barButton_Report_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (this.tabPane_Form.SelectedPage != this.tabPane_Form.Pages[2])
            {
                this.tabPane_Form.SelectedPageIndex = 2;
            }
        }

        // Token: 0x060000F7 RID: 247 RVA: 0x00008D10 File Offset: 0x00006F10
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.NotRead = true;
            try
            {
                if (this.CraneAReadPLC.IsAlive)
                {
                    this.CraneAReadPLC.Abort();
                }
            }
            catch
            {
            }
            try
            {
                if (this.CraneBReadPLC.IsAlive)
                {
                    this.CraneBReadPLC.Abort();
                }
            }
            catch
            {
            }
            Application.Exit();
        }

        // Token: 0x060000F8 RID: 248 RVA: 0x00008D80 File Offset: 0x00006F80
        private void barButton_Setting_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (this.tabPane_Form.SelectedPage != this.tabPane_Form.Pages[3] && new PassWordForm().ShowDialog() == DialogResult.OK && this.tabPane_Form.SelectedPage != this.tabPane_Form.Pages[3])
            {
                this.tabPane_Form.SelectedPageIndex = 3;
                this.LoadConfiguration();
            }
        }

        // Token: 0x060000F9 RID: 249 RVA: 0x00008DE8 File Offset: 0x00006FE8
        private void updateStatus(GaugeControl ctl, int stateIndex)
        {
            if (ctl.InvokeRequired)
            {
                MainForm.SetStatus method = new MainForm.SetStatus(this.updateStatus);
                try
                {
                    base.Invoke(method, new object[]
                    {
                        ctl,
                        stateIndex
                    });
                    return;
                }
                catch
                {
                    return;
                }
            }
            (ctl.Gauges[0] as StateIndicatorGauge).Indicators[0].StateIndex = stateIndex;
        }

        // Token: 0x060000FA RID: 250 RVA: 0x00008E5C File Offset: 0x0000705C
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!this.tabPane_Form.Pages[0].Equals(this.tabPane_Form.SelectedPage))
            {
                return;
            }
            this.lbBC.Text = this.getTimeSpan();
            if (!this.current_BC.Equals(this.lbBC.Text) || this.current_Lu != MainForm.LuNumber)
            {
                this.current_Lu = MainForm.LuNumber;
                this.current_BC = this.lbBC.Text;
                for (int i = 1; i <= this.current_Lu; i++)
                {
                    if (this.ShowLu[i - 1] != 0)
                    {
                        base.Controls.Find("chartControl" + i, true)[0].Visible = true;
                        this.tableLayoutPanel3.RowStyles[i].Height = 25f;
                        this.CreateStoveBar(base.Controls.Find("chartControl" + i, true)[0] as ChartControl, i);
                    }
                    else
                    {
                        base.Controls.Find("chartControl" + i, true)[0].Visible = false;
                        this.tableLayoutPanel3.RowStyles[i].Height = 0f;
                    }
                }
                for (int j = 4; j > this.current_Lu; j--)
                {
                    base.Controls.Find("chartControl" + j, true)[0].Visible = false;
                    this.tableLayoutPanel3.RowStyles[j].Height = 0f;
                }
            }
            this.lbDateTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Action act0 = new Action(this.RefreshCurrentSumData);
            act0.BeginInvoke(delegate (IAsyncResult ar)
            {
                act0.EndInvoke(ar);
            }, null);
            Action act1 = new Action(this.RefreshDetailData);
            act1.BeginInvoke(delegate (IAsyncResult ar)
            {
                act1.EndInvoke(ar);
            }, null);
            for (int k = 1; k <= this.current_Lu; k++)
            {
                if (this.ShowLu[k - 1] != 0)
                {
                    Action<ChartControl, int> act = new Action<ChartControl, int>(this.RefreshStoveBar);
                    act.BeginInvoke(base.Controls.Find("chartControl" + k, true)[0] as ChartControl, k, delegate (IAsyncResult ar)
                    {
                        act.EndInvoke(ar);
                    }, null);
                }
            }
            if (MainForm.Sql_Connect_Right)
            {
                this.stateIndicatorComponent2.StateIndex = 3;
            }
            else
            {
                new Thread(delegate ()
                {
                    this.updateStatus(this.gaugeControl1, 2);
                    Thread.Sleep(200);
                    this.updateStatus(this.gaugeControl1, 1);
                }).Start();
            }
            if (this.CraneAConnect)
            {
                this.stateIndicatorComponent3.StateIndex = 3;
            }
            else if (string.IsNullOrWhiteSpace(MainForm.PLC_AConStr_IP))
            {
                this.stateIndicatorComponent3.StateIndex = 0;
            }
            else
            {
                new Thread(delegate ()
                {
                    this.updateStatus(this.gaugeControl2, 2);
                    Thread.Sleep(200);
                    this.updateStatus(this.gaugeControl2, 1);
                }).Start();
            }
            if (this.CraneBConnect)
            {
                this.stateIndicatorComponent4.StateIndex = 3;
            }
            else if (string.IsNullOrWhiteSpace(MainForm.PLC_BConStr_IP))
            {
                this.stateIndicatorComponent4.StateIndex = 0;
            }
            else
            {
                new Thread(delegate ()
                {
                    this.updateStatus(this.gaugeControl3, 2);
                    Thread.Sleep(200);
                    this.updateStatus(this.gaugeControl3, 1);
                }).Start();
            }
            if (this.CraneCConnect)
            {
                this.stateIndicatorComponent5.StateIndex = 3;
            }
            else if (string.IsNullOrWhiteSpace(MainForm.PLC_CConStr_IP))
            {
                this.stateIndicatorComponent5.StateIndex = 0;
            }
            else
            {
                new Thread(delegate ()
                {
                    this.updateStatus(this.gaugeControl4, 2);
                    Thread.Sleep(200);
                    this.updateStatus(this.gaugeControl4, 1);
                }).Start();
            }
            if (this.DCSConnect)
            {
                this.stateIndicatorComponent6.StateIndex = 3;
                return;
            }
            if (string.IsNullOrWhiteSpace(MainForm.DCS_ConStr_IP))
            {
                this.stateIndicatorComponent6.StateIndex = 0;
                return;
            }
            new Thread(delegate ()
            {
                this.updateStatus(this.gaugeControl6, 2);
                Thread.Sleep(200);
                this.updateStatus(this.gaugeControl6, 1);
            }).Start();
        }

        // Token: 0x060000FB RID: 251 RVA: 0x00009238 File Offset: 0x00007438
        private void timer_Refersh_Tick(object sender, EventArgs e)
        {
            Dog dog = new Dog(new DogFeature(1));
            dog.SetLibPath(Process.GetCurrentProcess().MainModule.FileName);
            if (dog.Login("nBjqtjiR4hY1rbkk1VqrxIpg2Et3SN24W71+pNSQ3kCCZdZQ8fn48vXj/mPDooAsbISEZPV0zHDPU2zOSlYzbKyj60XyWWF1qYXNm9EKna81lQrJwxcg+DUtVQGjHEwMtEZvQWAlCgEjCJlpS10+ILDNXZx+RtKxoIYuWW/Hk2LfP0BIgz+EI/OZghoqdoe8zZJ0N4xOixlHtMtoJTGl5aRVkfQCgfmkLeLrAqziIfzXvPMpVFTxFwIbCvEYhvQPBqn1hyHDHsCkmLM4SKFwfiHZStWNFyGS3RXzGiWRbxxSqeDlCpfWevDdIYV06ktFl5aET4cbSN9PHT5ce7Is6scIR9uRVlW6+4D3rmk9+TF2llmCZnsfaEhhmh9GrbgQjXwunbWZvbWBE8nPYFK16+ZLR6Z6xxDDBkG8hpju/Oophu77rOxqrCEEDmb2Ct5A7m4K4lEq94Wzfj3CvkuRoSBhoULqCzZxcxwLKtC+POsEl/JHIMssgEUtXZdETed2hByq2SBq8xKbqjrpQzbYvHB/HyIkmVHoeng4Hd/LgTym34P9Cie/VBUhn36L4rOOThVXp7ZnNyLW2+vsMdhxBWXT6Qu05g8EzbXBKAjc+fy+r6KzCVrQGbzIal+zyakiIo6S+3A168Z/qbND/TC7hCpV4QY87SGpgN/mxyhN6GCUtW8E8OFef3iS2uya9xaa1/F20zZCp0xaGL4hjWkkM+aQAEAwcyW4bXXv6iw10TY7o6zLIeedP9D1HTlLxQInxMZxGX4JQuBz1q3tZt7eWY3i2A2x98j8d2MfsiqBaGVam+n9HW4XdqZk9ZCujqXReigKI1+QVoVJL4ooEozScTbzkHv8mRESlQP+lxN7zMrGAn02mQBCl0wd1OWmjU3cv5gVyc/15btXOVo86QQdDo4ZyJDnfYHW7CPUidvfgFTpsMUUVN+KHb4E6PRBfgj2HOCOInOltwKxqKFpmVqJfQ==") != DogStatus.StatusOk)
            {
                if (!this.isShowInValid)
                {
                    this.isShowInValid = true;
                    this.dt_Start = DateTime.Now;
                    this.timer_Close.Interval = this.totalrunTime * 1000;
                    this.timer_Close.Enabled = true;
                    XtraMessageBox.Show("未检测到授权文件，系统将在10分钟后关闭", "未授权", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                this.alphaBlendTextBox1.Text = "未授权";
                this.alphaBlendTextBox1.Visible = true;
                this.alphaBlendTextBox3.Text = "未授权";
                this.alphaBlendTextBox3.Visible = true;
                this.alphaBlendTextBox6.Visible = true;
                MainForm.KeyMessage = "未授权!!!";
            }
            else
            {
                dog.Logout();
                this.timer_Close.Enabled = false;
                this.alphaBlendTextBox1.Visible = false;
                this.alphaBlendTextBox3.Visible = false;
                this.alphaBlendTextBox6.Visible = false;
                string format = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><dogformat root=\"dog_info\"> <feature>  <attribute name=\"id\" />  <element name=\"license\" /> </feature></dogformat>";
                string xml = null;
                Dog.GetInfo(this.scope, format, "nBjqtjiR4hY1rbkk1VqrxIpg2Et3SN24W71+pNSQ3kCCZdZQ8fn48vXj/mPDooAsbISEZPV0zHDPU2zOSlYzbKyj60XyWWF1qYXNm9EKna81lQrJwxcg+DUtVQGjHEwMtEZvQWAlCgEjCJlpS10+ILDNXZx+RtKxoIYuWW/Hk2LfP0BIgz+EI/OZghoqdoe8zZJ0N4xOixlHtMtoJTGl5aRVkfQCgfmkLeLrAqziIfzXvPMpVFTxFwIbCvEYhvQPBqn1hyHDHsCkmLM4SKFwfiHZStWNFyGS3RXzGiWRbxxSqeDlCpfWevDdIYV06ktFl5aET4cbSN9PHT5ce7Is6scIR9uRVlW6+4D3rmk9+TF2llmCZnsfaEhhmh9GrbgQjXwunbWZvbWBE8nPYFK16+ZLR6Z6xxDDBkG8hpju/Oophu77rOxqrCEEDmb2Ct5A7m4K4lEq94Wzfj3CvkuRoSBhoULqCzZxcxwLKtC+POsEl/JHIMssgEUtXZdETed2hByq2SBq8xKbqjrpQzbYvHB/HyIkmVHoeng4Hd/LgTym34P9Cie/VBUhn36L4rOOThVXp7ZnNyLW2+vsMdhxBWXT6Qu05g8EzbXBKAjc+fy+r6KzCVrQGbzIal+zyakiIo6S+3A168Z/qbND/TC7hCpV4QY87SGpgN/mxyhN6GCUtW8E8OFef3iS2uya9xaa1/F20zZCp0xaGL4hjWkkM+aQAEAwcyW4bXXv6iw10TY7o6zLIeedP9D1HTlLxQInxMZxGX4JQuBz1q3tZt7eWY3i2A2x98j8d2MfsiqBaGVam+n9HW4XdqZk9ZCujqXReigKI1+QVoVJL4ooEozScTbzkHv8mRESlQP+lxN7zMrGAn02mQBCl0wd1OWmjU3cv5gVyc/15btXOVo86QQdDo4ZyJDnfYHW7CPUidvfgFTpsMUUVN+KHb4E6PRBfgj2HOCOInOltwKxqKFpmVqJfQ==", ref xml);
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(xml);
                XmlNode xmlNode = xmlDocument.SelectSingleNode("//exp_date");
                if (xmlNode != null)
                {
                    string innerText = xmlNode.SelectSingleNode("//exp_date").InnerText;
                    DateTime t = this.ConvertIntDatetime(Convert.ToDouble(innerText));
                    MainForm.KeyMessage = "已经授权，授权到期时间：" + t.ToLongDateString() + "。";
                    DateTime now = DateTime.Now;
                    if (Convert.ToInt64(t.Subtract(now).Days.ToString()) < 7L)
                    {
                        this.label_KeyDue.Visible = true;
                        this.label_KeyDue.Text = "请注意：许可将在" + t.ToLongDateString() + "到期。";
                    }
                    else if (t < now)
                    {
                        this.label_KeyDue.Visible = true;
                        this.label_KeyDue.Text = "请注意：许可已经到期，请联系管理员。";
                        if (!this.timer_Close.Enabled)
                        {
                            this.dt_Start = DateTime.Now;
                            this.timer_Close.Interval = this.totalrunTime * 1000;
                            this.timer_Close.Enabled = true;
                        }
                    }
                    else
                    {
                        this.isShowInValid = false;
                    }
                }
            }
            if (this.timer_Close.Enabled)
            {
                this.dt_End = DateTime.Now;
                TimeSpan timeSpan = this.dt_End - this.dt_Start;
                int num = (int)((double)this.totalrunTime - timeSpan.TotalSeconds);
                this.alphaBlendTextBox6.Text = "系统将在" + num.ToString() + "秒后关闭!";
            }
        }

        // Token: 0x060000FC RID: 252 RVA: 0x000094EC File Offset: 0x000076EC
        private void button1_Click(object sender, EventArgs e)
        {
            WeightAdd weightAdd = new WeightAdd();
            weightAdd.Dt = DateTime.Now;
            weightAdd.WorkName = "晚班";
            weightAdd.CraneName = this.CheName1;
            weightAdd.LuNumber = 3;
            weightAdd.Weight = 4.57;
            new MySQL().WeightInfoAdd(weightAdd);
        }

        // Token: 0x060000FD RID: 253 RVA: 0x00009544 File Offset: 0x00007744
        private void ShowMessage(string str, string Messageclass)
        {
            if (Messageclass == "InputError")
            {
                XtraMessageBox.Show(str, "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            if (Messageclass == "OpError")
            {
                XtraMessageBox.Show(str, "操作错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            if (Messageclass == "OpDone")
            {
                XtraMessageBox.Show(str, "操作完成", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
        }

        // Token: 0x060000FE RID: 254 RVA: 0x000095A8 File Offset: 0x000077A8
        private string getCurrentDayTimeRange()
        {
            string bc_First_StartTime = MainForm.BC_First_StartTime;
            string bc_First_EndTime = MainForm.BC_First_EndTime;
            TimeSpan timeOfDay = DateTime.Parse(bc_First_StartTime).TimeOfDay;
            TimeSpan timeOfDay2 = DateTime.Parse(bc_First_EndTime).TimeOfDay;
            string bc_Second_StartTime = MainForm.BC_Second_StartTime;
            string bc_Second_EndTime = MainForm.BC_Second_EndTime;
            TimeSpan timeOfDay3 = DateTime.Parse(bc_Second_StartTime).TimeOfDay;
            TimeSpan timeOfDay4 = DateTime.Parse(bc_Second_EndTime).TimeOfDay;
            string bc_Thrid_StartTime = MainForm.BC_Thrid_StartTime;
            string bc_Thrid_EndTime = MainForm.BC_Thrid_EndTime;
            TimeSpan timeOfDay5 = DateTime.Parse(bc_Thrid_StartTime).TimeOfDay;
            TimeSpan timeOfDay6 = DateTime.Parse(bc_Thrid_EndTime).TimeOfDay;
            TimeSpan timeOfDay7 = DateTime.Now.TimeOfDay;
            if (MainForm.BC_Total == 3)
            {
                if (timeOfDay < timeOfDay5 && timeOfDay < timeOfDay6)
                {
                    return string.Concat(new string[]
                    {
                        "投料时间 between '",
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_First_StartTime,
                        "' and '",
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_Thrid_EndTime,
                        "'"
                    });
                }
                if (timeOfDay7 >= timeOfDay && timeOfDay7 <= timeOfDay2)
                {
                    return string.Concat(new string[]
                    {
                        "投料时间 between '",
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_First_StartTime,
                        "' and '",
                        DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_Second_EndTime,
                        "'"
                    });
                }
                if (timeOfDay7 >= timeOfDay3 && timeOfDay7 <= timeOfDay4)
                {
                    return string.Concat(new string[]
                    {
                        "投料时间 between '",
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_First_StartTime,
                        "' and '",
                        DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_Second_EndTime,
                        "'"
                    });
                }
                if (timeOfDay7 >= timeOfDay5)
                {
                    return string.Concat(new string[]
                    {
                        "投料时间 between '",
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_First_StartTime,
                        "' and '",
                        DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_Second_EndTime,
                        "'"
                    });
                }
                return string.Concat(new string[]
                {
                    "投料时间 between '",
                    DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd"),
                    " ",
                    MainForm.BC_First_StartTime,
                    "' and '",
                    DateTime.Now.ToString("yyyy-MM-dd"),
                    " ",
                    MainForm.BC_Thrid_EndTime,
                    "'"
                });
            }
            else if (MainForm.BC_Total == 2)
            {
                if (timeOfDay < timeOfDay3 && timeOfDay < timeOfDay4)
                {
                    return string.Concat(new string[]
                    {
                        "投料时间 between '",
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_First_StartTime,
                        "' and '",
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_Second_EndTime,
                        "'"
                    });
                }
                if (timeOfDay7 >= timeOfDay && timeOfDay7 <= timeOfDay2)
                {
                    return string.Concat(new string[]
                    {
                        "投料时间 between '",
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_First_StartTime,
                        "' and '",
                        DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_Second_EndTime,
                        "'"
                    });
                }
                if (timeOfDay7 >= timeOfDay3)
                {
                    return string.Concat(new string[]
                    {
                        "投料时间 between '",
                        DateTime.Now.AddDays(0.0).ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_First_StartTime,
                        "' and '",
                        DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_Second_EndTime,
                        "'"
                    });
                }
                return string.Concat(new string[]
                {
                    "投料时间 between '",
                    DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd"),
                    " ",
                    MainForm.BC_First_StartTime,
                    "' and '",
                    DateTime.Now.ToString("yyyy-MM-dd"),
                    " ",
                    MainForm.BC_Second_EndTime,
                    "'"
                });
            }
            else
            {
                if (MainForm.BC_Total != 1)
                {
                    return "null";
                }
                if (timeOfDay < timeOfDay2)
                {
                    return string.Concat(new string[]
                    {
                        "投料时间 between '",
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_First_StartTime,
                        "' and '",
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_First_EndTime,
                        "'"
                    });
                }
                if (timeOfDay7 >= timeOfDay && timeOfDay7 <= timeOfDay2)
                {
                    return string.Concat(new string[]
                    {
                        "投料时间 between '",
                        DateTime.Now.ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_First_StartTime,
                        "' and '",
                        DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd"),
                        " ",
                        MainForm.BC_Second_EndTime,
                        "'"
                    });
                }
                return string.Concat(new string[]
                {
                    "投料时间 between '",
                    DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd"),
                    " ",
                    MainForm.BC_First_StartTime,
                    "' and '",
                    DateTime.Now.AddDays(0.0).ToString("yyyy-MM-dd"),
                    " ",
                    MainForm.BC_Second_EndTime,
                    "'"
                });
            }
        }

        // Token: 0x060000FF RID: 255 RVA: 0x00009D38 File Offset: 0x00007F38
        private string getCurrentStartDay()
        {
            string bc_First_StartTime = MainForm.BC_First_StartTime;
            string bc_First_EndTime = MainForm.BC_First_EndTime;
            TimeSpan timeOfDay = DateTime.Parse(bc_First_StartTime).TimeOfDay;
            TimeSpan timeOfDay2 = DateTime.Parse(bc_First_EndTime).TimeOfDay;
            string bc_Second_StartTime = MainForm.BC_Second_StartTime;
            string bc_Second_EndTime = MainForm.BC_Second_EndTime;
            TimeSpan timeOfDay3 = DateTime.Parse(bc_Second_StartTime).TimeOfDay;
            TimeSpan timeOfDay4 = DateTime.Parse(bc_Second_EndTime).TimeOfDay;
            string bc_Thrid_StartTime = MainForm.BC_Thrid_StartTime;
            string bc_Thrid_EndTime = MainForm.BC_Thrid_EndTime;
            TimeSpan timeOfDay5 = DateTime.Parse(bc_Thrid_StartTime).TimeOfDay;
            TimeSpan timeOfDay6 = DateTime.Parse(bc_Thrid_EndTime).TimeOfDay;
            TimeSpan timeOfDay7 = DateTime.Now.TimeOfDay;
            if (MainForm.BC_Total == 3)
            {
                if (timeOfDay < timeOfDay5 && timeOfDay < timeOfDay6)
                {
                    return DateTime.Now.ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay && timeOfDay7 <= timeOfDay2)
                {
                    return DateTime.Now.ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay3 && timeOfDay7 <= timeOfDay4)
                {
                    return DateTime.Now.ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay5)
                {
                    return DateTime.Now.ToString("yyyy-MM-dd");
                }
                return DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd");
            }
            else if (MainForm.BC_Total == 2)
            {
                if (timeOfDay < timeOfDay3 && timeOfDay < timeOfDay4)
                {
                    return DateTime.Now.ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay && timeOfDay7 <= timeOfDay2)
                {
                    return DateTime.Now.AddDays(0.0).ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay3)
                {
                    return DateTime.Now.AddDays(0.0).ToString("yyyy-MM-dd");
                }
                return DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd");
            }
            else
            {
                if (MainForm.BC_Total != 1)
                {
                    return "null";
                }
                if (timeOfDay < timeOfDay2)
                {
                    return DateTime.Now.ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay && timeOfDay7 <= timeOfDay2)
                {
                    return DateTime.Now.ToString("yyyy-MM-dd");
                }
                return DateTime.Now.AddDays(-1.0).ToString("yyyy-MM-dd");
            }
        }

        // Token: 0x06000100 RID: 256 RVA: 0x00009FE0 File Offset: 0x000081E0
        private string getCurrentEndDay()
        {
            string bc_First_StartTime = MainForm.BC_First_StartTime;
            string bc_First_EndTime = MainForm.BC_First_EndTime;
            TimeSpan timeOfDay = DateTime.Parse(bc_First_StartTime).TimeOfDay;
            TimeSpan timeOfDay2 = DateTime.Parse(bc_First_EndTime).TimeOfDay;
            string bc_Second_StartTime = MainForm.BC_Second_StartTime;
            string bc_Second_EndTime = MainForm.BC_Second_EndTime;
            TimeSpan timeOfDay3 = DateTime.Parse(bc_Second_StartTime).TimeOfDay;
            TimeSpan timeOfDay4 = DateTime.Parse(bc_Second_EndTime).TimeOfDay;
            string bc_Thrid_StartTime = MainForm.BC_Thrid_StartTime;
            string bc_Thrid_EndTime = MainForm.BC_Thrid_EndTime;
            TimeSpan timeOfDay5 = DateTime.Parse(bc_Thrid_StartTime).TimeOfDay;
            TimeSpan timeOfDay6 = DateTime.Parse(bc_Thrid_EndTime).TimeOfDay;
            TimeSpan timeOfDay7 = DateTime.Now.TimeOfDay;
            if (MainForm.BC_Total == 3)
            {
                if (timeOfDay < timeOfDay5 && timeOfDay < timeOfDay6)
                {
                    return DateTime.Now.ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay && timeOfDay7 <= timeOfDay2)
                {
                    return DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay3 && timeOfDay7 <= timeOfDay4)
                {
                    return DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay5)
                {
                    return DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd");
                }
                return DateTime.Now.AddDays(0.0).ToString("yyyy-MM-dd");
            }
            else if (MainForm.BC_Total == 2)
            {
                if (timeOfDay < timeOfDay3 && timeOfDay < timeOfDay4)
                {
                    return DateTime.Now.ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay && timeOfDay7 <= timeOfDay2)
                {
                    return DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay3)
                {
                    return DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd");
                }
                return DateTime.Now.AddDays(0.0).ToString("yyyy-MM-dd");
            }
            else
            {
                if (MainForm.BC_Total != 1)
                {
                    return "null";
                }
                if (timeOfDay < timeOfDay2)
                {
                    return DateTime.Now.ToString("yyyy-MM-dd");
                }
                if (timeOfDay7 >= timeOfDay && timeOfDay7 <= timeOfDay2)
                {
                    return DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd");
                }
                return DateTime.Now.AddDays(0.0).ToString("yyyy-MM-dd");
            }
        }

        // Token: 0x06000101 RID: 257 RVA: 0x0000A2D0 File Offset: 0x000084D0
        private void RefreshCurrentSumData()
        {
            string currentDayTimeRange = this.getCurrentDayTimeRange();
            string text = "SELECT * FROM(SELECT 投入炉号, CONCAT(投入炉号,'号炉') as 炉号, 工作班次, 投料重量, 0.0 as 合计炉重 FROM [HistoryRecord]  where id in (select id from HistoryRecord where  " + currentDayTimeRange + ")) p PIVOT (SUM(投料重量) FOR 工作班次 IN(";
            string text2 = "";
            ColumnView cv = this.gridControl1.MainView as ColumnView;
            if (MainForm.BC_Total >= 1)
            {
                text2 = MainForm.BC_First_name;
            }
            if (MainForm.BC_Total >= 2)
            {
                text2 = text2 + "," + MainForm.BC_Second_name;
            }
            if (MainForm.BC_Total >= 3)
            {
                text2 = text2 + "," + MainForm.BC_Thrid_name;
            }
            text = text + text2 + ") ) AS pvt ORDER BY pvt.投入炉号; ";
            try
            {
                Task<DataTable> dataSet = new MySQL().getDataSet(text);
                object obj = MainForm.sumDataLock;
                lock (obj)
                {
                    this.current_SumData = dataSet.Result;
                    if (this.current_SumData.Columns.Count == 0)
                    {
                        return;
                    }
                    double num = 0.0;
                    double num2 = 0.0;
                    double num3 = 0.0;
                    for (int i = 0; i < this.current_SumData.Rows.Count; i++)
                    {
                        if (MainForm.BC_Total >= 1)
                        {
                            this.current_SumData.Rows[i][MainForm.BC_First_name] = Convert.ToDouble((!this.current_SumData.Rows[i][MainForm.BC_First_name].Equals(DBNull.Value)) ? this.current_SumData.Rows[i][MainForm.BC_First_name] : 0.0);
                            num += Convert.ToDouble(this.current_SumData.Rows[i][MainForm.BC_First_name]);
                            this.current_SumData.Rows[i]["合计炉重"] = Convert.ToDouble(this.current_SumData.Rows[i][MainForm.BC_First_name]);
                        }
                        if (MainForm.BC_Total >= 2)
                        {
                            this.current_SumData.Rows[i][MainForm.BC_Second_name] = Convert.ToDouble((!this.current_SumData.Rows[i][MainForm.BC_Second_name].Equals(DBNull.Value)) ? this.current_SumData.Rows[i][MainForm.BC_Second_name] : 0.0);
                            num2 += Convert.ToDouble(this.current_SumData.Rows[i][MainForm.BC_Second_name]);
                            this.current_SumData.Rows[i]["合计炉重"] = Convert.ToDouble(this.current_SumData.Rows[i]["合计炉重"]) + Convert.ToDouble(this.current_SumData.Rows[i][MainForm.BC_Second_name]);
                        }
                        if (MainForm.BC_Total >= 3)
                        {
                            this.current_SumData.Rows[i][MainForm.BC_Thrid_name] = Convert.ToDouble((!this.current_SumData.Rows[i][MainForm.BC_Thrid_name].Equals(DBNull.Value)) ? this.current_SumData.Rows[i][MainForm.BC_Thrid_name] : 0.0);
                            num3 += Convert.ToDouble(this.current_SumData.Rows[i][MainForm.BC_Thrid_name]);
                            this.current_SumData.Rows[i]["合计炉重"] = Convert.ToDouble(this.current_SumData.Rows[i]["合计炉重"]) + Convert.ToDouble(this.current_SumData.Rows[i][MainForm.BC_Thrid_name]);
                        }
                    }
                    DataRow dataRow = this.current_SumData.NewRow();
                    dataRow["投入炉号"] = -1;
                    dataRow["炉号"] = "班合计量";
                    if (MainForm.BC_Total >= 1)
                    {
                        dataRow[MainForm.BC_First_name] = num;
                    }
                    if (MainForm.BC_Total >= 2)
                    {
                        dataRow[MainForm.BC_Second_name] = num2;
                    }
                    if (MainForm.BC_Total >= 3)
                    {
                        dataRow[MainForm.BC_Thrid_name] = num3;
                    }
                    dataRow["合计炉重"] = num + num2 + num3;
                    this.current_SumData.Rows.Add(dataRow);
                }
                base.BeginInvoke(new Action(delegate ()
                {
                    if (MainForm.BC_Total >= 1)
                    {
                        cv.Columns[1].Visible = true;
                    }
                    if (MainForm.BC_Total >= 2)
                    {
                        cv.Columns[2].Visible = true;
                    }
                    else
                    {
                        cv.Columns[2].Visible = false;
                    }
                    if (MainForm.BC_Total >= 3)
                    {
                        cv.Columns[3].Visible = true;
                    }
                    else
                    {
                        cv.Columns[3].Visible = false;
                    }
                    if (MainForm.BC_Total > 1)
                    {
                        cv.Columns[4].Visible = true;
                    }
                    else
                    {
                        cv.Columns[4].Visible = false;
                    }
                    if (this.current_SumData.Columns.Count == 0)
                    {
                        return;
                    }
                    this.gridControl1.DataSource = this.current_SumData;
                }));
            }
            catch
            {
            }
        }

        // Token: 0x06000102 RID: 258 RVA: 0x0000A808 File Offset: 0x00008A08
        private void RefreshDetailData()
        {
            string currentDayTimeRange = this.getCurrentDayTimeRange();
            MySQL mySQL = new MySQL();
            string sqlstr = "select *, ROW_NUMBER() over(order by id ) as rows from HistoryRecord where id in (select id from HistoryRecord where  " + currentDayTimeRange + ") order by rows desc";
            DataTable ds = mySQL.getDataSet(sqlstr).Result;
            if (ds.Columns.Count == 0)
            {
                MainForm.Sql_Connect_Right = false;
            }
            else
            {
                MainForm.Sql_Connect_Right = true;
            }
            this.gridControl2.Invoke(new Action(delegate ()
            {
                if (ds.Columns.Count == 0)
                {
                    return;
                }
                this.gridControl2.DataSource = ds;
            }));
        }

        // Token: 0x06000103 RID: 259 RVA: 0x0000A88C File Offset: 0x00008A8C
        private void CreateStoveBar(ChartControl ctl, int stove)
        {
            ctl.Series.Clear();
            Series series = new Series("", ViewType.Bar);
            series.ArgumentDataMember = "GroupHH";
            series.ArgumentScaleType = ScaleType.Auto;
            series.ValueScaleType = ScaleType.Numerical;
            series.ValueDataMembers[0] = "feeCount";
            series.LabelsVisibility = DefaultBoolean.True;
            ctl.Series.Add(series);
            ctl.Legend.Direction = LegendDirection.LeftToRight;
            ctl.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            ctl.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            SeriesViewColorEachSupportBase seriesViewColorEachSupportBase = (SeriesViewColorEachSupportBase)series.View;
            if (seriesViewColorEachSupportBase != null)
            {
                seriesViewColorEachSupportBase.Color = Color.Green;
            }
            this.getCurrentStartDay();
            this.getCurrentEndDay();
            this.getCurrentDayTimeRange();
            string bc_First_EndTime = MainForm.BC_First_EndTime;
            XYDiagram xydiagram = (XYDiagram)ctl.Diagram;
            if (xydiagram != null)
            {
                xydiagram.AxisX.Label.Visible = true;
            }
            ctl.AutoLayout = false;
            ctl.AddTitle(stove + "号炉当日投料计重数据统计");
        }

        // Token: 0x06000104 RID: 260 RVA: 0x0000A984 File Offset: 0x00008B84
        private void RefreshStoveBar(ChartControl ctl, int stove)
        {
            string currentStartDay = this.getCurrentStartDay();
            string currentEndDay = this.getCurrentEndDay();
            string currentDayTimeRange = this.getCurrentDayTimeRange();
            string text = MainForm.BC_First_EndTime;
            if (MainForm.BC_Total == 3)
            {
                text = MainForm.BC_Thrid_EndTime;
            }
            else if (MainForm.BC_Total == 2)
            {
                text = MainForm.BC_Second_EndTime;
            }
            MySQL mySQL = new MySQL();
            string text2 = "";
            text2 += "select  CONVERT(varchar(10),DatePart (HOUR,CONVERT(datetime,a.GroupDay,101))) as GroupHH,CONVERT(datetime,a.GroupDay,101) as GroupDay, ISNULL(b.e, 0) 'feeCount' from(";
            text2 += "     SELECT";
            text2 = string.Concat(new string[]
            {
                text2,
                "         substring(convert(char(32), DATEADD(HH, number, CONCAT('",
                currentStartDay,
                "', ' ', '",
                MainForm.BC_First_StartTime,
                " ')), 120), 1, 16) AS GroupDay, type"
            });
            text2 += "   FROM";
            text2 += "          master..spt_values";
            text2 += "     WHERE";
            text2 = string.Concat(new string[]
            {
                text2,
                "         type = 'p' AND DATEDIFF(HH, DATEADD(HH, number, CONCAT('",
                currentStartDay,
                "', ' ', '",
                MainForm.BC_First_StartTime,
                "')), CONCAT('",
                currentEndDay,
                "', ' ', '",
                text,
                "')) >= 0"
            });
            text2 += "     ) a";
            text2 += "   left join(";
            text2 += "    select";
            text2 += "       convert(char(32), 投料时间, 23) as d, datepart(hh, 投料时间) as h,";
            text2 += "       substring(convert(char(32), DATEADD(HH, datepart(hh, 投料时间), convert(char(32), 投料时间, 23)), 120), 1, 16) as st,";
            text2 += "       sum(投料重量) as e";
            text2 += "     from";
            text2 += "       HistoryRecord";
            text2 = string.Concat(new object[]
            {
                text2,
                "   where id in (select id from HistoryRecord where  ",
                currentDayTimeRange,
                ") and 投入炉号 = ",
                stove
            });
            text2 += "   group by convert(char(32), 投料时间, 23), datepart(hh, 投料时间)) b";
            text2 += "       on b.st = a.GroupDay order by GroupDay";
            try
            {
                DataTable ds = mySQL.getDataSet(text2).Result;
                base.BeginInvoke(new Action(delegate ()
                {
                    if (ds.Columns.Count == 0)
                    {
                        return;
                    }
                    try
                    {
                        ctl.Series[0].DataSource = ds;
                        ctl.RefreshData();
                        ctl.Refresh();
                    }
                    catch
                    {
                    }
                }));
            }
            catch
            {
            }
        }

        // Token: 0x06000107 RID: 263 RVA: 0x0001AD48 File Offset: 0x00018F48
        private void gridView_DataSource_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            if (e.Info.IsRowIndicator && e.RowHandle >= 0)
            {
                e.Info.DisplayText = (e.RowHandle + 1).ToString();
            }
        }

        // Token: 0x06000108 RID: 264 RVA: 0x0001AD88 File Offset: 0x00018F88
        private void SetGridFont(GridView view, Font font)
        {
            foreach (object obj in view.Appearance)
            {
                ((AppearanceObject)obj).Font = font;
            }
        }

        // Token: 0x06000109 RID: 265 RVA: 0x0001ADE0 File Offset: 0x00018FE0
        private void simpleButton_Clear_Click(object sender, EventArgs e)
        {
            this.Search_DateStart.Text = "";
            this.Search_DateStop.Text = "";
            this.Search_CraneNumber.Text = "";
            this.Search_LUNumber.Text = "";
            this.Search_WorkNumber.Text = "";
        }

        // Token: 0x0600010A RID: 266 RVA: 0x0001AE40 File Offset: 0x00019040
        private void simpleButton_Search_Click(object sender, EventArgs e)
        {
            this.gridControl_DataSource.DataSource = null;
            string text = this.GenerateSQLStr();
            if (text != "Select * From HistoryRecord Where ")
            {
                try
                {
                    DataTable result = new MySQL().getDataSet(text).Result;
                    this.gridControl_DataSource.DataSource = result;
                    MainForm.Sql_Connect_Right = true;
                }
                catch
                {
                    MainForm.Sql_Connect_Right = false;
                }
            }
        }

        // Token: 0x0600010B RID: 267 RVA: 0x0001AEAC File Offset: 0x000190AC
        private void simpleButton_ExportRecord_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel 文件(*.xlsx)|*.xlsx|Excel 文件(*.xls)|*.xls|所有文件(*.*)|*.*";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = saveFileDialog.FileName;
                this.gridView_DataSource.ExportToXlsx(saveFileDialog.FileName);
                this.ShowMessage("导出成功", "OpDone");
            }
        }

        // Token: 0x0600010C RID: 268 RVA: 0x0001AEFC File Offset: 0x000190FC
        private string GenerateSQLStr()
        {
            string text = "Select * From HistoryRecord Where id in (select id from HistoryRecord) and ";
            bool flag = false;
            if (this.Search_DateStart.Text.Trim() != "")
            {
                if (!(this.Search_DateStop.Text.Trim() != ""))
                {
                    this.ShowMessage("投料时间段输入错误，请重新输入", "InputError");
                    return "";
                }
                DateTime dateTime = this.Search_DateStart.DateTime;
                DateTime dateTime2 = this.Search_DateStop.DateTime;
                if (!(dateTime <= dateTime2))
                {
                    this.ShowMessage("投料时间段输入错误，请重新输入", "InputError");
                    return "";
                }
                text = string.Concat(new string[]
                {
                    text,
                    " 投料时间>='",
                    dateTime.ToString(),
                    "' and 投料时间<= '",
                    dateTime2.ToString(),
                    "' "
                });
                flag = true;
            }
            if (this.Search_WorkNumber.Text.Trim() != "")
            {
                if (flag)
                {
                    text = text + " and 工作班次='" + this.Search_WorkNumber.Text.ToString() + "'";
                }
                else
                {
                    text = text + " 工作班次='" + this.Search_WorkNumber.Text.ToString() + "'";
                }
                flag = true;
            }
            if (this.Search_CraneNumber.Text.Trim() != "")
            {
                if (flag)
                {
                    text = text + " and 投料车号='" + this.Search_CraneNumber.Text.ToString() + "'";
                }
                else
                {
                    text = text + "  投料车号='" + this.Search_CraneNumber.Text.ToString() + "'";
                }
                flag = true;
            }
            if (this.Search_LUNumber.Text.Trim() != "")
            {
                if (flag)
                {
                    text = text + " and 投入炉号=" + this.Search_LUNumber.Text.ToString();
                }
                else
                {
                    text = text + "  投入炉号=" + this.Search_LUNumber.Text.ToString();
                }
            }
            return text;
        }

        // Token: 0x0600010D RID: 269 RVA: 0x0001B110 File Offset: 0x00019310
        private void comboBoxEdit_ReportCycle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.comboBoxEdit_ReportCycle.SelectedIndex == 3)
            {
                this.dateEdit_ReportStart.Properties.DisplayFormat.FormatString = "yyyy年";
                this.dateEdit_ReportStart.Properties.DisplayFormat.FormatType = FormatType.DateTime;
                this.dateEdit_ReportStart.Properties.Mask.EditMask = "yyyy年";
            }
            else if (this.comboBoxEdit_ReportCycle.SelectedIndex == 2)
            {
                this.dateEdit_ReportStart.Properties.DisplayFormat.FormatString = "yyyy年MM月";
                this.dateEdit_ReportStart.Properties.DisplayFormat.FormatType = FormatType.DateTime;
                this.dateEdit_ReportStart.Properties.Mask.EditMask = "yyyy年MM月";
            }
            else
            {
                this.dateEdit_ReportStart.Properties.DisplayFormat.FormatString = "yyyy年MM月dd日";
                this.dateEdit_ReportStart.Properties.DisplayFormat.FormatType = FormatType.DateTime;
                this.dateEdit_ReportStart.Properties.Mask.EditMask = "yyyy年MM月dd日";
            }
            if (this.comboBoxEdit_ReportCycle.SelectedIndex == 0)
            {
                this.layoutControl_WorkNumber.Enabled = true;
                return;
            }
            this.layoutControl_WorkNumber.Enabled = false;
        }

        // Token: 0x0600010E RID: 270 RVA: 0x0001B244 File Offset: 0x00019444
        public void GenerateReport()
        {
            if (this.comboBoxEdit_ReportType.Text == "按炉号" || this.comboBoxEdit_ReportType.Text == "按车号")
            {
                if (this.comboBoxEdit_ReportType.Text == "按炉号")
                {
                    try
                    {
                        this.spreadsheetControl_Result.LoadDocument("Report Template\\\\炉口报表.xlsx");
                    }
                    catch
                    {
                        this.ShowMessage("报表模板丢失，请联系软件供应商(Tel:18113153053)", "OpError");
                        return;
                    }
                }
                if (this.comboBoxEdit_ReportType.Text == "按车号")
                {
                    try
                    {
                        this.spreadsheetControl_Result.LoadDocument("Report Template\\\\行车报表.xlsx");
                        goto IL_C2;
                    }
                    catch
                    {
                        this.ShowMessage("报表模板丢失，请联系软件供应商(Tel:18113153053)", "OpError");
                        return;
                    }
                    goto IL_B1;
                }
            IL_C2:
                if (this.comboBoxEdit_ReportCycle.SelectedIndex == 0)
                {
                    if (this.comboBox_WorkName.Text.Trim() != "" && this.dateEdit_ReportStart.Text != "")
                    {
                        try
                        {
                            DateTime dateTime = this.dateEdit_ReportStart.DateTime;
                            string title = string.Concat(new string[]
                            {
                                dateTime.Year.ToString(),
                                "年",
                                dateTime.Month.ToString(),
                                "月",
                                dateTime.Day.ToString(),
                                "日",
                                this.comboBox_WorkName.Text.Trim(),
                                "投料统计报表"
                            });
                            string timeQuantum = string.Concat(new string[]
                            {
                                "统计时间段：",
                                dateTime.ToShortDateString(),
                                " 00:00:00至",
                                dateTime.ToShortDateString(),
                                " 23:59:59"
                            });
                            if (this.comboBox_WorkName.Text.Trim() == MainForm.BC_First_name)
                            {
                                timeQuantum = string.Concat(new string[]
                                {
                                    "统计时间段：",
                                    dateTime.ToShortDateString(),
                                    " ",
                                    MainForm.BC_First_StartTime,
                                    "至",
                                    dateTime.ToShortDateString(),
                                    " ",
                                    MainForm.BC_First_EndTime
                                });
                            }
                            else if (this.comboBox_WorkName.Text.Trim() == MainForm.BC_Second_name)
                            {
                                timeQuantum = string.Concat(new string[]
                                {
                                    "统计时间段：",
                                    dateTime.ToShortDateString(),
                                    " ",
                                    MainForm.BC_Second_StartTime,
                                    "至",
                                    dateTime.ToShortDateString(),
                                    " ",
                                    MainForm.BC_Second_EndTime
                                });
                            }
                            else if (this.comboBox_WorkName.Text.Trim() == MainForm.BC_Thrid_name)
                            {
                                timeQuantum = string.Concat(new string[]
                                {
                                    "统计时间段：",
                                    dateTime.ToShortDateString(),
                                    " ",
                                    MainForm.BC_Thrid_StartTime,
                                    "至",
                                    dateTime.ToShortDateString(),
                                    " ",
                                    MainForm.BC_Thrid_EndTime
                                });
                            }
                            if (this.comboBoxEdit_ReportType.Text == "按炉号")
                            {
                                DataTable ds = this.GenerateTable("班", dateTime, this.comboBox_WorkName.Text.Trim());
                                this.GenerateLUReport(this.spreadsheetControl_Result.ActiveWorksheet, MainForm.companyName, title, timeQuantum, ds, "班");
                            }
                            if (this.comboBoxEdit_ReportType.Text == "按车号")
                            {
                                DataTable ds2 = this.GenerateCraneTable("班", dateTime, this.comboBox_WorkName.Text.Trim());
                                this.GenerateCraneReport(this.spreadsheetControl_Result.ActiveWorksheet, MainForm.companyName, title, timeQuantum, ds2, "班");
                            }
                            goto IL_3DA;
                        }
                        catch (Exception ex)
                        {
                            XtraMessageBox.Show(ex.ToString());
                            return;
                        }
                    }
                    this.ShowMessage("工作班次或者时间选择错误", "InputError");
                    return;
                }
            IL_3DA:
                if (this.comboBoxEdit_ReportCycle.SelectedIndex == 1)
                {
                    if (this.dateEdit_ReportStart.Text != "")
                    {
                        try
                        {
                            DateTime dateTime2 = this.dateEdit_ReportStart.DateTime;
                            string title2 = string.Concat(new string[]
                            {
                                dateTime2.Year.ToString(),
                                "年",
                                dateTime2.Month.ToString(),
                                "月",
                                dateTime2.Day.ToString(),
                                "日投料统计报表"
                            });
                            string timeQuantum2 = string.Concat(new string[]
                            {
                                "统计时间段：",
                                dateTime2.ToShortDateString(),
                                " 00:00:00至",
                                dateTime2.ToShortDateString(),
                                " 23:59:59"
                            });
                            if (this.comboBoxEdit_ReportType.Text == "按炉号")
                            {
                                DataTable ds3 = this.GenerateTable("日", dateTime2, this.comboBox_WorkName.Text.Trim());
                                this.GenerateLUReport(this.spreadsheetControl_Result.ActiveWorksheet, MainForm.companyName, title2, timeQuantum2, ds3, "日");
                            }
                            if (this.comboBoxEdit_ReportType.Text == "按车号")
                            {
                                DataTable ds4 = this.GenerateCraneTable("日", dateTime2, this.comboBox_WorkName.Text.Trim());
                                this.GenerateCraneReport(this.spreadsheetControl_Result.ActiveWorksheet, MainForm.companyName, title2, timeQuantum2, ds4, "日");
                            }
                            goto IL_577;
                        }
                        catch (Exception ex2)
                        {
                            XtraMessageBox.Show(ex2.ToString());
                            return;
                        }
                    }
                    this.ShowMessage("时间选择错误", "InputError");
                    return;
                }
            IL_577:
                if (this.comboBoxEdit_ReportCycle.SelectedIndex == 2)
                {
                    if (this.dateEdit_ReportStart.Text != "")
                    {
                        try
                        {
                            DateTime dateTime3 = this.dateEdit_ReportStart.DateTime;
                            string title3 = dateTime3.Year.ToString() + "年" + dateTime3.Month.ToString() + "月投料统计报表";
                            DateTime dateTime4 = dateTime3.AddDays((double)(1 - dateTime3.Day));
                            DateTime dateTime5 = dateTime3.AddDays((double)(1 - dateTime3.Day)).AddMonths(1).AddDays(-1.0);
                            string timeQuantum3 = "统计时间段：" + dateTime4.ToShortDateString() + "至" + dateTime5.ToShortDateString();
                            if (this.comboBoxEdit_ReportType.Text == "按炉号")
                            {
                                DataTable ds5 = this.GenerateTable("月", dateTime3, this.comboBox_WorkName.Text.Trim());
                                this.GenerateLUReport(this.spreadsheetControl_Result.ActiveWorksheet, MainForm.companyName, title3, timeQuantum3, ds5, "月");
                            }
                            if (this.comboBoxEdit_ReportType.Text == "按车号")
                            {
                                DataTable ds6 = this.GenerateCraneTable("月", dateTime3, this.comboBox_WorkName.Text.Trim());
                                this.GenerateCraneReport(this.spreadsheetControl_Result.ActiveWorksheet, MainForm.companyName, title3, timeQuantum3, ds6, "月");
                            }
                            goto IL_710;
                        }
                        catch (Exception ex3)
                        {
                            XtraMessageBox.Show(ex3.ToString());
                            return;
                        }
                    }
                    this.ShowMessage("时间选择错误", "InputError");
                    return;
                }
            IL_710:
                if (this.comboBoxEdit_ReportCycle.SelectedIndex == 3)
                {
                    if (this.dateEdit_ReportStart.Text != "")
                    {
                        try
                        {
                            DateTime dateTime6 = this.dateEdit_ReportStart.DateTime;
                            string title4 = dateTime6.Year.ToString() + "年投料统计报表";
                            string timeQuantum4 = string.Concat(new string[]
                            {
                                "统计时间段：",
                                dateTime6.Year.ToString(),
                                "/01/01至",
                                dateTime6.Year.ToString(),
                                "/12/31"
                            });
                            if (this.comboBoxEdit_ReportType.Text == "按炉号")
                            {
                                DataTable ds7 = this.GenerateTable("年", dateTime6, this.comboBox_WorkName.Text.Trim());
                                this.GenerateLUReport(this.spreadsheetControl_Result.ActiveWorksheet, MainForm.companyName, title4, timeQuantum4, ds7, "年");
                            }
                            if (this.comboBoxEdit_ReportType.Text == "按车号")
                            {
                                DataTable ds8 = this.GenerateCraneTable("年", dateTime6, this.comboBox_WorkName.Text.Trim());
                                this.GenerateCraneReport(this.spreadsheetControl_Result.ActiveWorksheet, MainForm.companyName, title4, timeQuantum4, ds8, "年");
                            }
                            goto IL_87A;
                        }
                        catch (Exception ex4)
                        {
                            XtraMessageBox.Show(ex4.ToString());
                            return;
                        }
                    }
                    this.ShowMessage("时间选择错误", "InputError");
                    return;
                }
            IL_87A:
                this.spreadsheetControl_Result.Focus();
                this.spreadsheetControl_Result.ActiveWorksheet[0, 0].Select();
                SendKeys.SendWait("{TAB}");
                return;
            }
        IL_B1:
            this.ShowMessage("报表统计形式选择错误", "InputError");
        }

        // Token: 0x0600010F RID: 271 RVA: 0x0001BB8C File Offset: 0x00019D8C
        public void GenerateLUReport(Worksheet ws, string company, string title, string timeQuantum, DataTable ds, string category)
        {
            ws.Name = title;
            Cell cell = ws[0, 0];
            if (MainForm.Print_companyName)
            {
                cell.SetValue(company);
            }
            else
            {
                cell.SetValue("");
            }
            cell = ws[1, 0];
            cell.SetValue(title);
            cell = ws[2, 0];
            cell.SetValue(timeQuantum);
            cell = ws[3, 0];
            Cell cell2 = ws[3, 5];
            if (category == "年")
            {
                cell.SetValue("月份");
                cell2.SetValue("合计月投料（t）");
            }
            if (category == "月")
            {
                cell.SetValue("日期");
                cell2.SetValue("合计日投料（t）");
            }
            if (category == "周")
            {
                cell.SetValue("日期");
                cell2.SetValue("合计日投料（t）");
            }
            if (category == "日")
            {
                cell.SetValue("班次");
                cell2.SetValue("合计班投料（t）");
            }
            if (category == "班")
            {
                cell.SetValue("班次");
                cell2.SetValue("合计班投料（t）");
            }
            for (int i = 0; i < 31 - ds.Rows.Count; i++)
            {
                ws.Rows[ds.Rows.Count + 4].Delete();
            }
            cell = ws[ds.Rows.Count + 4 + 1, 0];
            string value = "制表日期：" + DateTime.Now.ToString();
            cell.SetValue(value);
            if (ds.Columns.Count == 5)
            {
                for (int j = 0; j < ds.Columns.Count; j++)
                {
                    ws.Columns[j].Width = 320.0;
                }
                ws.Columns[5].Width = 400.0;
            }
            if (ds.Columns.Count == 4)
            {
                ws.Columns[4].Delete();
                ws.DefaultColumnWidth = 400f;
                for (int k = 0; k < ds.Columns.Count + 2; k++)
                {
                    ws.Columns[k].Width = 400.0;
                }
            }
            if (ds.Columns.Count == 3)
            {
                ws.Columns[3].Delete();
                ws.Columns[3].Delete();
                for (int l = 0; l < ds.Columns.Count + 2; l++)
                {
                    ws.Columns[l].Width = 500.0;
                }
            }
            if (ds.Columns.Count == 2)
            {
                ws.Columns[2].Delete();
                ws.Columns[2].Delete();
                ws.Columns[2].Delete();
                for (int m = 0; m < ds.Columns.Count + 2; m++)
                {
                    ws.Columns[m].Width = 666.0;
                }
            }
            for (int n = 0; n < ds.Rows.Count; n++)
            {
                for (int num = 0; num < ds.Columns.Count; num++)
                {
                    if (num != 0)
                    {
                        cell = ws[4 + n, num];
                        cell.SetValue(Convert.ToDouble(ds.Rows[n][num]));
                        cell.NumberFormat = "0.00";
                    }
                    else
                    {
                        cell = ws[4 + n, num];
                        cell.SetValue(ds.Rows[n][num]);
                    }
                }
            }
        }

        // Token: 0x06000110 RID: 272 RVA: 0x0001BF70 File Offset: 0x0001A170
        public DataTable GenerateYearTable(DataTable dtDetail)
        {
            DataTable dataTable = new DataTable();
            DataColumn column = new DataColumn("月份");
            dataTable.Columns.Add(column);
            column = new DataColumn("#1炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#2炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#3炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#4炉");
            dataTable.Columns.Add(column);
            Dictionary<int, string> dictionary = new Dictionary<int, string>
            {
                {
                    1,
                    "第一月"
                },
                {
                    2,
                    "第二月"
                },
                {
                    3,
                    "第三月"
                },
                {
                    4,
                    "第四月"
                },
                {
                    5,
                    "第五月"
                },
                {
                    6,
                    "第六月"
                },
                {
                    7,
                    "第七月"
                },
                {
                    8,
                    "第八月"
                },
                {
                    9,
                    "第九月"
                },
                {
                    10,
                    "第十月"
                },
                {
                    11,
                    "第十一月"
                },
                {
                    12,
                    "第十二月"
                }
            };
            for (int i = 1; i <= 12; i++)
            {
                DataRow row = dataTable.NewRow();
                dataTable.Rows.Add(row);
                dataTable.Rows[i - 1]["月份"] = dictionary[i];
                dataTable.Rows[i - 1]["#1炉"] = 0.0;
                dataTable.Rows[i - 1]["#2炉"] = 0.0;
                dataTable.Rows[i - 1]["#3炉"] = 0.0;
                dataTable.Rows[i - 1]["#4炉"] = 0.0;
            }
            for (int j = 0; j < dtDetail.Rows.Count; j++)
            {
                int month = ((DateTime)dtDetail.Rows[j]["投料时间"]).Month;
                int columnIndex = (int)Convert.ToInt16(dtDetail.Rows[j]["投入炉号"]);
                dataTable.Rows[month - 1][columnIndex] = (Convert.ToDouble(dataTable.Rows[month - 1][columnIndex]) + Convert.ToDouble(dtDetail.Rows[j]["投料重量"])).ToString();
            }
            if (MainForm.LuNumber == 1)
            {
                dataTable.Columns.Remove("#2炉");
                dataTable.Columns.Remove("#3炉");
                dataTable.Columns.Remove("#4炉");
            }
            if (MainForm.LuNumber == 2)
            {
                dataTable.Columns.Remove("#3炉");
                dataTable.Columns.Remove("#4炉");
            }
            if (MainForm.LuNumber == 3)
            {
                dataTable.Columns.Remove("#4炉");
            }
            return dataTable;
        }

        // Token: 0x06000111 RID: 273 RVA: 0x0001C2A4 File Offset: 0x0001A4A4
        public DataTable GenerateMonthTable(DataTable dtDetail, DateTime dtScale)
        {
            DataTable dataTable = new DataTable();
            DataColumn column = new DataColumn("日期");
            dataTable.Columns.Add(column);
            column = new DataColumn("#1炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#2炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#3炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#4炉");
            dataTable.Columns.Add(column);
            int num = DateTime.DaysInMonth(dtScale.Year, dtScale.Month);
            DateTime dateTime = dtScale.AddDays((double)(1 - dtScale.Day));
            for (int i = 1; i <= num; i++)
            {
                DataRow row = dataTable.NewRow();
                dataTable.Rows.Add(row);
                dataTable.Rows[i - 1]["日期"] = dateTime.AddDays((double)(i - 1)).ToShortDateString();
                dataTable.Rows[i - 1]["#1炉"] = 0.0;
                dataTable.Rows[i - 1]["#2炉"] = 0.0;
                dataTable.Rows[i - 1]["#3炉"] = 0.0;
                dataTable.Rows[i - 1]["#4炉"] = 0.0;
            }
            for (int j = 0; j < dtDetail.Rows.Count; j++)
            {
                int index = ((DateTime)dtDetail.Rows[j]["投料时间"]).Day - dateTime.Day;
                int columnIndex = (int)Convert.ToInt16(dtDetail.Rows[j]["投入炉号"]);
                dataTable.Rows[index][columnIndex] = (Convert.ToDouble(dataTable.Rows[index][columnIndex]) + Convert.ToDouble(dtDetail.Rows[j]["投料重量"])).ToString();
            }
            if (MainForm.LuNumber == 1)
            {
                dataTable.Columns.Remove("#2炉");
                dataTable.Columns.Remove("#3炉");
                dataTable.Columns.Remove("#4炉");
            }
            if (MainForm.LuNumber == 2)
            {
                dataTable.Columns.Remove("#3炉");
                dataTable.Columns.Remove("#4炉");
            }
            if (MainForm.LuNumber == 3)
            {
                dataTable.Columns.Remove("#4炉");
            }
            return dataTable;
        }

        // Token: 0x06000112 RID: 274 RVA: 0x0001C580 File Offset: 0x0001A780
        public DataTable GenerateDayTable(DataTable dtDetail)
        {
            DataTable dataTable = new DataTable();
            DataColumn column = new DataColumn("班次");
            dataTable.Columns.Add(column);
            column = new DataColumn("#1炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#2炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#3炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#4炉");
            dataTable.Columns.Add(column);
            List<string> list = new List<string>();
            foreach (object obj in dtDetail.Rows)
            {
                DataRow dataRow = (DataRow)obj;
                bool flag = true;
                using (List<string>.Enumerator enumerator2 = list.GetEnumerator())
                {
                    while (enumerator2.MoveNext())
                    {
                        if (enumerator2.Current == dataRow["工作班次"].ToString())
                        {
                            flag = false;
                            break;
                        }
                    }
                }
                if (flag)
                {
                    list.Add(dataRow["工作班次"].ToString());
                }
            }
            if (MainForm.BC_Total == 1 && !list.Contains(MainForm.BC_First_name))
            {
                list.Add(MainForm.BC_First_name);
            }
            if (MainForm.BC_Total == 2)
            {
                if (!list.Contains(MainForm.BC_First_name))
                {
                    list.Add(MainForm.BC_First_name);
                }
                if (!list.Contains(MainForm.BC_Second_name))
                {
                    list.Add(MainForm.BC_Second_name);
                }
            }
            if (MainForm.BC_Total == 3)
            {
                if (!list.Contains(MainForm.BC_First_name))
                {
                    list.Add(MainForm.BC_First_name);
                }
                if (!list.Contains(MainForm.BC_Second_name))
                {
                    list.Add(MainForm.BC_Second_name);
                }
                if (!list.Contains(MainForm.BC_Thrid_name))
                {
                    list.Add(MainForm.BC_Thrid_name);
                }
            }
            if (MainForm.BC_Total == 1 && list[0] != MainForm.BC_First_name)
            {
                for (int i = 1; i < list.Count; i++)
                {
                    if (list[i] == MainForm.BC_First_name)
                    {
                        string value = list[0];
                        list[0] = list[i];
                        list[i] = value;
                    }
                }
            }
            if (MainForm.BC_Total == 2)
            {
                if (list[0] != MainForm.BC_First_name)
                {
                    for (int j = 1; j < list.Count; j++)
                    {
                        if (list[j] == MainForm.BC_First_name)
                        {
                            string value2 = list[0];
                            list[0] = list[j];
                            list[j] = value2;
                        }
                    }
                }
                if (list[1] != MainForm.BC_Second_name)
                {
                    for (int k = 2; k < list.Count; k++)
                    {
                        if (list[k] == MainForm.BC_Second_name)
                        {
                            string value3 = list[1];
                            list[1] = list[k];
                            list[k] = value3;
                        }
                    }
                }
            }
            if (MainForm.BC_Total == 3)
            {
                if (list[0] != MainForm.BC_First_name)
                {
                    for (int l = 1; l < list.Count; l++)
                    {
                        if (list[l] == MainForm.BC_First_name)
                        {
                            string value4 = list[0];
                            list[0] = list[l];
                            list[l] = value4;
                        }
                    }
                }
                if (list[1] != MainForm.BC_Second_name)
                {
                    for (int m = 2; m < list.Count; m++)
                    {
                        if (list[m] == MainForm.BC_Second_name)
                        {
                            string value5 = list[1];
                            list[1] = list[m];
                            list[m] = value5;
                        }
                    }
                }
                if (list[2] != MainForm.BC_Thrid_name)
                {
                    for (int n = 3; n < list.Count; n++)
                    {
                        if (list[n] == MainForm.BC_Thrid_name)
                        {
                            string value6 = list[2];
                            list[2] = list[n];
                            list[n] = value6;
                        }
                    }
                }
            }
            for (int num = 0; num < list.Count; num++)
            {
                DataRow row = dataTable.NewRow();
                dataTable.Rows.Add(row);
                dataTable.Rows[num]["班次"] = list[num];
                dataTable.Rows[num]["#1炉"] = 0.0;
                dataTable.Rows[num]["#2炉"] = 0.0;
                dataTable.Rows[num]["#3炉"] = 0.0;
                dataTable.Rows[num]["#4炉"] = 0.0;
            }
            for (int num2 = 0; num2 < dtDetail.Rows.Count; num2++)
            {
                DateTime dateTime = (DateTime)dtDetail.Rows[num2]["投料时间"];
                int num3 = 0;
                for (int num4 = 0; num4 < list.Count; num4++)
                {
                    if (dtDetail.Rows[num2]["工作班次"].ToString() == list[num4])
                    {
                        num3 = num4 + 1;
                    }
                }
                if (num3 >= 1)
                {
                    int columnIndex = (int)Convert.ToInt16(dtDetail.Rows[num2]["投入炉号"]);
                    dataTable.Rows[num3 - 1][columnIndex] = (Convert.ToDouble(dataTable.Rows[num3 - 1][columnIndex]) + Convert.ToDouble(dtDetail.Rows[num2]["投料重量"])).ToString();
                }
            }
            if (MainForm.LuNumber == 1)
            {
                dataTable.Columns.Remove("#2炉");
                dataTable.Columns.Remove("#3炉");
                dataTable.Columns.Remove("#4炉");
            }
            if (MainForm.LuNumber == 2)
            {
                dataTable.Columns.Remove("#3炉");
                dataTable.Columns.Remove("#4炉");
            }
            if (MainForm.LuNumber == 3)
            {
                dataTable.Columns.Remove("#4炉");
            }
            return dataTable;
        }

        // Token: 0x06000113 RID: 275 RVA: 0x0001CC1C File Offset: 0x0001AE1C
        public DataTable GenerateClassTable(DataTable dtDetail, string workname)
        {
            DataTable dataTable = new DataTable();
            DataColumn column = new DataColumn("班次");
            dataTable.Columns.Add(column);
            column = new DataColumn("#1炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#2炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#3炉");
            dataTable.Columns.Add(column);
            column = new DataColumn("#4炉");
            dataTable.Columns.Add(column);
            for (int i = 1; i <= 1; i++)
            {
                DataRow row = dataTable.NewRow();
                dataTable.Rows.Add(row);
                dataTable.Rows[i - 1]["班次"] = workname;
                dataTable.Rows[i - 1]["#1炉"] = 0.0;
                dataTable.Rows[i - 1]["#2炉"] = 0.0;
                dataTable.Rows[i - 1]["#3炉"] = 0.0;
                dataTable.Rows[i - 1]["#4炉"] = 0.0;
            }
            for (int j = 0; j < dtDetail.Rows.Count; j++)
            {
                DateTime dateTime = (DateTime)dtDetail.Rows[j]["投料时间"];
                int columnIndex = (int)Convert.ToInt16(dtDetail.Rows[j]["投入炉号"]);
                dataTable.Rows[0][columnIndex] = (Convert.ToDouble(dataTable.Rows[0][columnIndex]) + Convert.ToDouble(dtDetail.Rows[j]["投料重量"])).ToString();
            }
            if (MainForm.LuNumber == 1)
            {
                dataTable.Columns.Remove("#2炉");
                dataTable.Columns.Remove("#3炉");
                dataTable.Columns.Remove("#4炉");
            }
            if (MainForm.LuNumber == 2)
            {
                dataTable.Columns.Remove("#3炉");
                dataTable.Columns.Remove("#4炉");
            }
            if (MainForm.LuNumber == 3)
            {
                dataTable.Columns.Remove("#4炉");
            }
            return dataTable;
        }

        // Token: 0x06000114 RID: 276 RVA: 0x0001CEA0 File Offset: 0x0001B0A0
        public DataTable GenerateTable(string category, DateTime dt, string workName)
        {
            string text = "select * from HistoryRecord where id in (select id from HistoryRecord) and  DATEPART(YEAR, 投料时间) = " + dt.Year.ToString();
            DataTable result = new DataTable();
            if (category == "年")
            {
                DataTable result2 = new MySQL().getDataSet(text).Result;
                result = this.GenerateYearTable(result2);
            }
            if (category == "月")
            {
                text = text + " and MONTH(投料时间) =" + dt.Month.ToString();
                DataTable result3 = new MySQL().getDataSet(text).Result;
                result = this.GenerateMonthTable(result3, dt);
            }
            //category == "周";
            if (category == "日")
            {
                text = text + " and MONTH(投料时间) =" + dt.Month.ToString();
                text = text + " and DAY(投料时间) =" + dt.Day.ToString();
                DataTable result4 = new MySQL().getDataSet(text).Result;
                result = this.GenerateDayTable(result4);
            }
            if (category == "班")
            {
                text = text + " and MONTH(投料时间) =" + dt.Month.ToString();
                text = text + " and DAY(投料时间) =" + dt.Day.ToString();
                text = text + " and 工作班次 ='" + workName + "'";
                DataTable result5 = new MySQL().getDataSet(text).Result;
                result = this.GenerateClassTable(result5, workName);
            }
            return result;
        }

        // Token: 0x06000115 RID: 277 RVA: 0x0001D014 File Offset: 0x0001B214
        public void GenerateCraneReport(Worksheet ws, string company, string title, string timeQuantum, DataTable ds, string category)
        {
            ws.Name = title;
            Cell cell = ws[0, 0];
            if (MainForm.Print_companyName)
            {
                cell.SetValue(company);
            }
            else
            {
                cell.SetValue("");
            }
            cell = ws[1, 0];
            cell.SetValue(title);
            cell = ws[2, 0];
            cell.SetValue(timeQuantum);
            cell = ws[3, 1];
            cell.SetValue("#" + this.CheName1 + "车投料（t）");
            cell = ws[3, 2];
            cell.SetValue("#" + this.CheName2 + "车投料（t）");
            cell = ws[3, 0];
            Cell cell2 = ws[3, 3];
            if (category == "年")
            {
                cell.SetValue("月份");
                cell2.SetValue("合计月投料（t）");
            }
            if (category == "月")
            {
                cell.SetValue("日期");
                cell2.SetValue("合计日投料（t）");
            }
            if (category == "周")
            {
                cell.SetValue("日期");
                cell2.SetValue("合计日投料（t）");
            }
            if (category == "日")
            {
                cell.SetValue("班次");
                cell2.SetValue("合计班投料（t）");
            }
            if (category == "班")
            {
                cell.SetValue("班次");
                cell2.SetValue("合计班投料（t）");
            }
            for (int i = 0; i < 31 - ds.Rows.Count; i++)
            {
                ws.Rows[ds.Rows.Count + 4].Delete();
            }
            cell = ws[ds.Rows.Count + 4 + 1, 0];
            string value = "制表日期：" + DateTime.Now.ToString();
            cell.SetValue(value);
            ws.DefaultColumnWidth = 500f;
            for (int j = 0; j < 4; j++)
            {
                ws.Columns[j].Width = 500.0;
            }
            for (int k = 0; k < ds.Rows.Count; k++)
            {
                for (int l = 0; l < ds.Columns.Count; l++)
                {
                    if (l != 0)
                    {
                        cell = ws[4 + k, l];
                        cell.SetValue(Convert.ToDouble(ds.Rows[k][l]));
                        cell.NumberFormat = "0.00";
                    }
                    else
                    {
                        cell = ws[4 + k, l];
                        cell.SetValue(ds.Rows[k][l]);
                    }
                }
            }
        }

        // Token: 0x06000116 RID: 278 RVA: 0x0001D2D4 File Offset: 0x0001B4D4
        public DataTable GenerateCraneYearTable(DataTable dtDetail)
        {
            DataTable dataTable = new DataTable();
            DataColumn column = new DataColumn("月份");
            dataTable.Columns.Add(column);
            column = new DataColumn("#A车");
            dataTable.Columns.Add(column);
            column = new DataColumn("#B车");
            dataTable.Columns.Add(column);
            Dictionary<int, string> dictionary = new Dictionary<int, string>
            {
                {
                    1,
                    "第一月"
                },
                {
                    2,
                    "第二月"
                },
                {
                    3,
                    "第三月"
                },
                {
                    4,
                    "第四月"
                },
                {
                    5,
                    "第五月"
                },
                {
                    6,
                    "第六月"
                },
                {
                    7,
                    "第七月"
                },
                {
                    8,
                    "第八月"
                },
                {
                    9,
                    "第九月"
                },
                {
                    10,
                    "第十月"
                },
                {
                    11,
                    "第十一月"
                },
                {
                    12,
                    "第十二月"
                }
            };
            for (int i = 1; i <= 12; i++)
            {
                DataRow row = dataTable.NewRow();
                dataTable.Rows.Add(row);
                dataTable.Rows[i - 1]["月份"] = dictionary[i];
                dataTable.Rows[i - 1]["#A车"] = 0.0;
                dataTable.Rows[i - 1]["#B车"] = 0.0;
            }
            for (int j = 0; j < dtDetail.Rows.Count; j++)
            {
                int month = ((DateTime)dtDetail.Rows[j]["投料时间"]).Month;
                int num = 0;
                if (dtDetail.Rows[j]["投料车号"].ToString().Trim() == this.CheName1)
                {
                    num = 1;
                }
                if (dtDetail.Rows[j]["投料车号"].ToString().Trim() == this.CheName2)
                {
                    num = 2;
                }
                if (num != 0)
                {
                    dataTable.Rows[month - 1][num] = (Convert.ToDouble(dataTable.Rows[month - 1][num]) + Convert.ToDouble(dtDetail.Rows[j]["投料重量"])).ToString();
                }
            }
            return dataTable;
        }

        // Token: 0x06000117 RID: 279 RVA: 0x0001D564 File Offset: 0x0001B764
        public DataTable GenerateCraneMonthTable(DataTable dtDetail, DateTime dtScale)
        {
            DataTable dataTable = new DataTable();
            DataColumn column = new DataColumn("日期");
            dataTable.Columns.Add(column);
            column = new DataColumn("#A车");
            dataTable.Columns.Add(column);
            column = new DataColumn("#B车");
            dataTable.Columns.Add(column);
            int num = DateTime.DaysInMonth(dtScale.Year, dtScale.Month);
            DateTime dateTime = dtScale.AddDays((double)(1 - dtScale.Day));
            for (int i = 1; i <= num; i++)
            {
                DataRow row = dataTable.NewRow();
                dataTable.Rows.Add(row);
                dataTable.Rows[i - 1]["日期"] = dateTime.AddDays((double)(i - 1)).ToShortDateString();
                dataTable.Rows[i - 1]["#A车"] = 0.0;
                dataTable.Rows[i - 1]["#B车"] = 0.0;
            }
            for (int j = 0; j < dtDetail.Rows.Count; j++)
            {
                int index = ((DateTime)dtDetail.Rows[j]["投料时间"]).Day - dateTime.Day;
                int num2 = 0;
                if (dtDetail.Rows[j]["投料车号"].ToString().Trim() == this.CheName1)
                {
                    num2 = 1;
                }
                if (dtDetail.Rows[j]["投料车号"].ToString().Trim() == this.CheName2)
                {
                    num2 = 2;
                }
                if (num2 != 0)
                {
                    dataTable.Rows[index][num2] = (Convert.ToDouble(dataTable.Rows[index][num2]) + Convert.ToDouble(dtDetail.Rows[j]["投料重量"])).ToString();
                }
            }
            return dataTable;
        }

        // Token: 0x06000118 RID: 280 RVA: 0x0001D798 File Offset: 0x0001B998
        public DataTable GenerateCraneDayTable(DataTable dtDetail)
        {
            DataTable dataTable = new DataTable();
            DataColumn column = new DataColumn("班次");
            dataTable.Columns.Add(column);
            column = new DataColumn("#A车");
            dataTable.Columns.Add(column);
            column = new DataColumn("#B车");
            dataTable.Columns.Add(column);
            List<string> list = new List<string>();
            foreach (object obj in dtDetail.Rows)
            {
                DataRow dataRow = (DataRow)obj;
                bool flag = true;
                using (List<string>.Enumerator enumerator2 = list.GetEnumerator())
                {
                    while (enumerator2.MoveNext())
                    {
                        if (enumerator2.Current == dataRow["工作班次"].ToString())
                        {
                            flag = false;
                            break;
                        }
                    }
                }
                if (flag)
                {
                    list.Add(dataRow["工作班次"].ToString());
                }
            }
            if (MainForm.BC_Total == 1 && !list.Contains(MainForm.BC_First_name))
            {
                list.Add(MainForm.BC_First_name);
            }
            if (MainForm.BC_Total == 2)
            {
                if (!list.Contains(MainForm.BC_First_name))
                {
                    list.Add(MainForm.BC_First_name);
                }
                if (!list.Contains(MainForm.BC_Second_name))
                {
                    list.Add(MainForm.BC_Second_name);
                }
            }
            if (MainForm.BC_Total == 3)
            {
                if (!list.Contains(MainForm.BC_First_name))
                {
                    list.Add(MainForm.BC_First_name);
                }
                if (!list.Contains(MainForm.BC_Second_name))
                {
                    list.Add(MainForm.BC_Second_name);
                }
                if (!list.Contains(MainForm.BC_Thrid_name))
                {
                    list.Add(MainForm.BC_Thrid_name);
                }
            }
            if (MainForm.BC_Total == 1 && list[0] != MainForm.BC_First_name)
            {
                for (int i = 1; i < list.Count; i++)
                {
                    if (list[i] == MainForm.BC_First_name)
                    {
                        string value = list[0];
                        list[0] = list[i];
                        list[i] = value;
                    }
                }
            }
            if (MainForm.BC_Total == 2)
            {
                if (list[0] != MainForm.BC_First_name)
                {
                    for (int j = 1; j < list.Count; j++)
                    {
                        if (list[j] == MainForm.BC_First_name)
                        {
                            string value2 = list[0];
                            list[0] = list[j];
                            list[j] = value2;
                        }
                    }
                }
                if (list[1] != MainForm.BC_Second_name)
                {
                    for (int k = 2; k < list.Count; k++)
                    {
                        if (list[k] == MainForm.BC_Second_name)
                        {
                            string value3 = list[1];
                            list[1] = list[k];
                            list[k] = value3;
                        }
                    }
                }
            }
            if (MainForm.BC_Total == 3)
            {
                if (list[0] != MainForm.BC_First_name)
                {
                    for (int l = 1; l < list.Count; l++)
                    {
                        if (list[l] == MainForm.BC_First_name)
                        {
                            string value4 = list[0];
                            list[0] = list[l];
                            list[l] = value4;
                        }
                    }
                }
                if (list[1] != MainForm.BC_Second_name)
                {
                    for (int m = 2; m < list.Count; m++)
                    {
                        if (list[m] == MainForm.BC_Second_name)
                        {
                            string value5 = list[1];
                            list[1] = list[m];
                            list[m] = value5;
                        }
                    }
                }
                if (list[2] != MainForm.BC_Thrid_name)
                {
                    for (int n = 3; n < list.Count; n++)
                    {
                        if (list[n] == MainForm.BC_Thrid_name)
                        {
                            string value6 = list[2];
                            list[2] = list[n];
                            list[n] = value6;
                        }
                    }
                }
            }
            for (int num = 0; num < list.Count; num++)
            {
                DataRow row = dataTable.NewRow();
                dataTable.Rows.Add(row);
                dataTable.Rows[num]["班次"] = list[num];
                dataTable.Rows[num]["#A车"] = 0.0;
                dataTable.Rows[num]["#B车"] = 0.0;
            }
            for (int num2 = 0; num2 < dtDetail.Rows.Count; num2++)
            {
                DateTime dateTime = (DateTime)dtDetail.Rows[num2]["投料时间"];
                int num3 = 0;
                for (int num4 = 0; num4 < list.Count; num4++)
                {
                    if (dtDetail.Rows[num2]["工作班次"].ToString() == list[num4])
                    {
                        num3 = num4 + 1;
                    }
                }
                if (num3 >= 1)
                {
                    int num5 = 0;
                    if (dtDetail.Rows[num2]["投料车号"].ToString().Trim() == this.CheName1)
                    {
                        num5 = 1;
                    }
                    if (dtDetail.Rows[num2]["投料车号"].ToString().Trim() == this.CheName2)
                    {
                        num5 = 2;
                    }
                    if (num5 != 0)
                    {
                        dataTable.Rows[num3 - 1][num5] = (Convert.ToDouble(dataTable.Rows[num3 - 1][num5]) + Convert.ToDouble(dtDetail.Rows[num2]["投料重量"])).ToString();
                    }
                }
            }
            return dataTable;
        }

        // Token: 0x06000119 RID: 281 RVA: 0x0001DD94 File Offset: 0x0001BF94
        public DataTable GenerateCraneClassTable(DataTable dtDetail, string workname)
        {
            DataTable dataTable = new DataTable();
            DataColumn column = new DataColumn("班次");
            dataTable.Columns.Add(column);
            column = new DataColumn("#A车");
            dataTable.Columns.Add(column);
            column = new DataColumn("#B车");
            dataTable.Columns.Add(column);
            for (int i = 1; i <= 1; i++)
            {
                DataRow row = dataTable.NewRow();
                dataTable.Rows.Add(row);
                dataTable.Rows[i - 1]["班次"] = workname;
                dataTable.Rows[i - 1]["#A车"] = 0.0;
                dataTable.Rows[i - 1]["#B车"] = 0.0;
            }
            for (int j = 0; j < dtDetail.Rows.Count; j++)
            {
                DateTime dateTime = (DateTime)dtDetail.Rows[j]["投料时间"];
                int num = 0;
                if (dtDetail.Rows[j]["投料车号"].ToString().Trim() == this.CheName1)
                {
                    num = 1;
                }
                if (dtDetail.Rows[j]["投料车号"].ToString().Trim() == this.CheName2)
                {
                    num = 2;
                }
                if (num != 0)
                {
                    dataTable.Rows[0][num] = (Convert.ToDouble(dataTable.Rows[0][num]) + Convert.ToDouble(dtDetail.Rows[j]["投料重量"])).ToString();
                }
            }
            return dataTable;
        }

        // Token: 0x0600011A RID: 282 RVA: 0x0001DF68 File Offset: 0x0001C168
        public DataTable GenerateCraneTable(string category, DateTime dt, string workName)
        {
            string text = "select * from HistoryRecord where id in (select id from HistoryRecord) and  DATEPART(YEAR, 投料时间) = " + dt.Year.ToString();
            DataTable result = new DataTable();
            if (category == "年")
            {
                DataTable result2 = new MySQL().getDataSet(text).Result;
                result = this.GenerateCraneYearTable(result2);
            }
            if (category == "月")
            {
                text = text + " and MONTH(投料时间) =" + dt.Month.ToString();
                DataTable result3 = new MySQL().getDataSet(text).Result;
                result = this.GenerateCraneMonthTable(result3, dt);
            }
            //category == "周";
            if (category == "日")
            {
                text = text + " and MONTH(投料时间) =" + dt.Month.ToString();
                text = text + " and DAY(投料时间) =" + dt.Day.ToString();
                DataTable result4 = new MySQL().getDataSet(text).Result;
                result = this.GenerateCraneDayTable(result4);
            }
            if (category == "班")
            {
                text = text + " and MONTH(投料时间) =" + dt.Month.ToString();
                text = text + " and DAY(投料时间) =" + dt.Day.ToString();
                text = text + " and 工作班次 ='" + workName + "'";
                DataTable result5 = new MySQL().getDataSet(text).Result;
                result = this.GenerateCraneClassTable(result5, workName);
            }
            return result;
        }

        // Token: 0x0600011B RID: 283 RVA: 0x0001E0DB File Offset: 0x0001C2DB
        private void Button_GenerateReport_Click(object sender, EventArgs e)
        {
            this.GenerateReport();
        }

        // Token: 0x0600011C RID: 284 RVA: 0x0001E0E3 File Offset: 0x0001C2E3
        private void Button_ProntView_Click(object sender, EventArgs e)
        {
            this.spreadsheetControl_Result.ShowPrintPreview();
        }

        // Token: 0x0600011D RID: 285 RVA: 0x0001E0F0 File Offset: 0x0001C2F0
        private void Button_SaveReport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel 文件(*.xlsx)|*.xlsx|Excel 文件(*.xls)|*.xls|所有文件(*.*)|*.*";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string fileName = saveFileDialog.FileName;
                this.spreadsheetControl_Result.SaveDocument(saveFileDialog.FileName);
                XtraMessageBox.Show("导出成功");
            }
        }

        // Token: 0x0600011E RID: 286 RVA: 0x0001E13A File Offset: 0x0001C33A
        private void comboBoxEdit_LUTotal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.comboBoxEdit_LUTotal.SelectedIndex == 0)
            {
                return;
            }
            if (this.comboBoxEdit_LUTotal.SelectedIndex == 1)
            {
                return;
            }
            if (this.comboBoxEdit_LUTotal.SelectedIndex == 2)
            {
                return;
            }
            int selectedIndex = this.comboBoxEdit_LUTotal.SelectedIndex;
        }

        // Token: 0x0600011F RID: 287 RVA: 0x00005B96 File Offset: 0x00003D96
        private void comboBoxEdit_StatisticalType_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        // Token: 0x06000120 RID: 288 RVA: 0x0001E176 File Offset: 0x0001C376
        private void simpleButton_SetOK_Click(object sender, EventArgs e)
        {
            if (this.JudgeCanSet())
            {
                this.SetConfigure();
            }
        }

        // Token: 0x06000121 RID: 289 RVA: 0x0001E186 File Offset: 0x0001C386
        private void simpleButton_SetCancel_Click(object sender, EventArgs e)
        {
            this.LoadConfiguration();
        }

        // Token: 0x06000122 RID: 290 RVA: 0x0001E190 File Offset: 0x0001C390
        private void comboBoxEdit_BC_Total_SelectedIndexChanged(object sender, EventArgs e)
        {
            short num = Convert.ToInt16(this.comboBoxEdit_BC_Total.Text);
            if (num == 1)
            {
                this.textEdit_BCFirst.Enabled = true;
                this.timeEdit_FirstStart.Enabled = true;
                this.timeEdit_FirstStop.Enabled = true;
                this.textEdit_BCSecond.Enabled = false;
                this.timeEdit_SecondStart.Enabled = false;
                this.timeEdit_SecondStop.Enabled = false;
                this.textEdit_BCThrid.Enabled = false;
                this.timeEdit_ThridStart.Enabled = false;
                this.timeEdit_ThridStop.Enabled = false;
                this.textEdit_BCSecond.Text = "";
                this.timeEdit_SecondStart.Text = "";
                this.timeEdit_SecondStop.Text = "";
                this.textEdit_BCThrid.Text = "";
                this.timeEdit_ThridStart.Text = "";
                this.timeEdit_ThridStop.Text = "";
            }
            if (num == 2)
            {
                this.textEdit_BCFirst.Enabled = true;
                this.timeEdit_FirstStart.Enabled = true;
                this.timeEdit_FirstStop.Enabled = true;
                this.textEdit_BCSecond.Enabled = true;
                this.timeEdit_SecondStart.Enabled = true;
                this.timeEdit_SecondStop.Enabled = true;
                this.textEdit_BCThrid.Enabled = false;
                this.timeEdit_ThridStart.Enabled = false;
                this.timeEdit_ThridStop.Enabled = false;
                this.textEdit_BCThrid.Text = "";
                this.timeEdit_ThridStart.Text = "";
                this.timeEdit_ThridStop.Text = "";
            }
            if (num == 3)
            {
                this.textEdit_BCFirst.Enabled = true;
                this.timeEdit_FirstStart.Enabled = true;
                this.timeEdit_FirstStop.Enabled = true;
                this.textEdit_BCSecond.Enabled = true;
                this.timeEdit_SecondStart.Enabled = true;
                this.timeEdit_SecondStop.Enabled = true;
                this.textEdit_BCThrid.Enabled = true;
                this.timeEdit_ThridStart.Enabled = true;
                this.timeEdit_ThridStop.Enabled = true;
            }
        }

        // Token: 0x06000123 RID: 291 RVA: 0x0001E394 File Offset: 0x0001C594
        private void SetConfigure()
        {
            Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            configuration.AppSettings.Settings["Set_SqlConnectionStr"].Value = this.textEdit_SQLString.Text.Trim();
            configuration.AppSettings.Settings["Set_Print_CompanyName"].Value = this.textEdit_CompanyName.Text.Trim();
            configuration.AppSettings.Settings["Set_Print_CompanyName_True"].Value = this.checkEdit_Printcompany_true.Checked.ToString();
            configuration.AppSettings.Settings["Set_LU_Total"].Value = this.comboBoxEdit_LUTotal.Text.Trim();
            configuration.AppSettings.Settings["Set_BC_Total"].Value = this.comboBoxEdit_BC_Total.Text.Trim();
            configuration.AppSettings.Settings["Set_BC_First_Name"].Value = this.textEdit_BCFirst.Text.Trim();
            configuration.AppSettings.Settings["Set_BC_First_StartTime"].Value = this.timeEdit_FirstStart.Text.Trim();
            configuration.AppSettings.Settings["Set_BC_First_EndTime"].Value = this.timeEdit_FirstStop.Text.Trim();
            configuration.AppSettings.Settings["Set_BC_Second_Name"].Value = this.textEdit_BCSecond.Text.Trim();
            configuration.AppSettings.Settings["Set_BC_Second_StartTime"].Value = this.timeEdit_SecondStart.Text.Trim();
            configuration.AppSettings.Settings["Set_BC_Second_EndTime"].Value = this.timeEdit_SecondStop.Text.Trim();
            configuration.AppSettings.Settings["Set_BC_Thrid_Name"].Value = this.textEdit_BCThrid.Text.Trim();
            configuration.AppSettings.Settings["Set_BC_Thrid_StartTime"].Value = this.timeEdit_ThridStart.Text.Trim();
            configuration.AppSettings.Settings["Set_BC_Thrid_EndTime"].Value = this.timeEdit_ThridStop.Text.Trim();
            configuration.AppSettings.Settings["Set_StatisticalType"].Value = this.comboBoxEdit_StatisticalType.Text.Trim();
            configuration.AppSettings.Settings["Set_CraneA_IP"].Value = this.textEdit_CarneA_IP.Text.Trim();
            configuration.AppSettings.Settings["Set_CraneA_Rack"].Value = this.textEdit_CarneA_Rack.Text.Trim();
            configuration.AppSettings.Settings["Set_CraneA_Slot"].Value = this.textEdit_CarneA_Slot.Text.Trim();
            configuration.AppSettings.Settings["Set_CraneB_IP"].Value = this.textEdit_CarneB_IP.Text.Trim();
            configuration.AppSettings.Settings["Set_CraneB_Rack"].Value = this.textEdit_CarneB_Rack.Text.Trim();
            configuration.AppSettings.Settings["Set_CraneB_Slot"].Value = this.textEdit_CarneB_Slot.Text.Trim();
            if (configuration.AppSettings.Settings["Set_CraneC_IP"] == null)
            {
                configuration.AppSettings.Settings.Add("Set_CraneC_IP", this.textEdit_CarneC_IP.Text.Trim());
            }
            else
            {
                configuration.AppSettings.Settings["Set_CraneC_IP"].Value = this.textEdit_CarneC_IP.Text.Trim();
            }
            if (configuration.AppSettings.Settings["Set_CraneC_Rack"] == null)
            {
                configuration.AppSettings.Settings.Add("Set_CraneC_Rack", this.textEdit_CarneC_Rack.Text.Trim());
            }
            else
            {
                configuration.AppSettings.Settings["Set_CraneC_Rack"].Value = this.textEdit_CarneC_Rack.Text.Trim();
            }
            if (configuration.AppSettings.Settings["Set_CraneC_Slot"] == null)
            {
                configuration.AppSettings.Settings.Add("Set_CraneC_Slot", this.textEdit_CarneC_Slot.Text.Trim());
            }
            else
            {
                configuration.AppSettings.Settings["Set_CraneC_Slot"].Value = this.textEdit_CarneC_Slot.Text.Trim();
            }
            if (configuration.AppSettings.Settings["Set_DCS_IP"] == null)
            {
                configuration.AppSettings.Settings.Add("Set_DCS_IP", this.textEdit_DCS_IP.Text.Trim());
            }
            else
            {
                configuration.AppSettings.Settings["Set_DCS_IP"].Value = this.textEdit_DCS_IP.Text.Trim();
            }
            if (configuration.AppSettings.Settings["Set_DCS_Rack"] == null)
            {
                configuration.AppSettings.Settings.Add("Set_DCS_Rack", this.textEdit_DCS_Rack.Text.Trim());
            }
            else
            {
                configuration.AppSettings.Settings["Set_DCS_Rack"].Value = this.textEdit_DCS_Rack.Text.Trim();
            }
            if (configuration.AppSettings.Settings["Set_DCS_Slot"] == null)
            {
                configuration.AppSettings.Settings.Add("Set_DCS_Slot", this.textEdit_DCS_Slot.Text.Trim());
            }
            else
            {
                configuration.AppSettings.Settings["Set_DCS_Slot"].Value = this.textEdit_DCS_Slot.Text.Trim();
            }
            configuration.AppSettings.Settings["UserID"].Value = this.textEdit_User.Text.Trim();
            configuration.AppSettings.Settings["PassWord"].Value = this.textEdit_PassWord.Text.Trim();
            configuration.Save(ConfigurationSaveMode.Full);
            ConfigurationManager.RefreshSection("appSettings");
            this.LoadConfiguration();
            this.ShowMessage("设置成功", "OpDone");
        }

        // Token: 0x06000124 RID: 292 RVA: 0x0001EA08 File Offset: 0x0001CC08
        private void LoadConfiguration()
        {
            this.ShowLu[0] = (int)Convert.ToInt16(ConfigurationManager.AppSettings["ShowLu1"]);
            this.ShowLu[1] = (int)Convert.ToInt16(ConfigurationManager.AppSettings["ShowLu2"]);
            this.ShowLu[2] = (int)Convert.ToInt16(ConfigurationManager.AppSettings["ShowLu3"]);
            this.ShowLu[3] = (int)Convert.ToInt16(ConfigurationManager.AppSettings["ShowLu4"]);
            this.CheName1 = ConfigurationManager.AppSettings["CheName1"];
            this.CheName2 = ConfigurationManager.AppSettings["CheName2"];
            this.CheName3 = ConfigurationManager.AppSettings["CheName3"];
            if (string.IsNullOrEmpty(this.CheName1) || string.IsNullOrEmpty(this.CheName2) || string.IsNullOrEmpty(this.CheName3))
            {
                this.CheName1 = "A";
                this.CheName2 = "B";
                this.CheName3 = "C";
            }
            this.IntervalTime = (int)Convert.ToInt16(ConfigurationManager.AppSettings["IntervalTime"]);
            if (this.IntervalTime < 0)
            {
                this.IntervalTime = 90;
            }
            MainForm.M_str_sqlcon = ConfigurationManager.AppSettings["Set_SqlConnectionStr"];
            this.textEdit_SQLString.Text = MainForm.M_str_sqlcon;
            MainForm.SoftWareName = (this.Text = ConfigurationManager.AppSettings["Set_SoftWare_Name"]);
            this.FormTitleCenter();
            this.textEdit_CompanyName.Text = (MainForm.companyName = ConfigurationManager.AppSettings["Set_Print_CompanyName"]);
            MainForm.Print_companyName = Convert.ToBoolean(ConfigurationManager.AppSettings["Set_Print_CompanyName_True"]);
            this.checkEdit_Printcompany_true.Checked = MainForm.Print_companyName;
            MainForm.LuNumber = (int)Convert.ToInt16(ConfigurationManager.AppSettings["Set_LU_Total"]);
            this.comboBoxEdit_LUTotal.Text = MainForm.LuNumber.ToString();
            this.barStaticItem5.Caption = MainForm.companyName;
            //this.barStaticItem5.ImageOptions.LargeImage = Image.FromFile("Resources/logo.png");
            MainForm.BC_Total = (int)Convert.ToInt16(ConfigurationManager.AppSettings["Set_BC_Total"]);
            this.comboBoxEdit_BC_Total.Text = MainForm.BC_Total.ToString();
            MainForm.BC_First_name = (this.textEdit_BCFirst.Text = ConfigurationManager.AppSettings["Set_BC_First_Name"]);
            MainForm.BC_First_StartTime = ConfigurationManager.AppSettings["Set_BC_First_StartTime"];
            MainForm.BC_First_EndTime = ConfigurationManager.AppSettings["Set_BC_First_EndTime"];
            this.timeEdit_FirstStart.Time = Convert.ToDateTime(MainForm.BC_First_StartTime);
            this.timeEdit_FirstStop.Time = Convert.ToDateTime(MainForm.BC_First_EndTime);
            MainForm.BC_Second_name = (this.textEdit_BCSecond.Text = ConfigurationManager.AppSettings["Set_BC_Second_Name"]);
            MainForm.BC_Second_StartTime = ConfigurationManager.AppSettings["Set_BC_Second_StartTime"];
            MainForm.BC_Second_EndTime = ConfigurationManager.AppSettings["Set_BC_Second_EndTime"];
            this.timeEdit_SecondStart.Time = Convert.ToDateTime(MainForm.BC_Second_StartTime);
            this.timeEdit_SecondStop.Time = Convert.ToDateTime(MainForm.BC_Second_EndTime);
            MainForm.BC_Thrid_name = (this.textEdit_BCThrid.Text = ConfigurationManager.AppSettings["Set_BC_Thrid_Name"]);
            MainForm.BC_Thrid_StartTime = ConfigurationManager.AppSettings["Set_BC_Thrid_StartTime"];
            MainForm.BC_Thrid_EndTime = ConfigurationManager.AppSettings["Set_BC_Thrid_EndTime"];
            this.timeEdit_ThridStart.Time = Convert.ToDateTime(MainForm.BC_Thrid_StartTime);
            this.timeEdit_ThridStop.Time = Convert.ToDateTime(MainForm.BC_Thrid_EndTime);
            this.comboBox_WorkName.Properties.Items.Clear();
            if (MainForm.BC_Total == 1)
            {
                this.comboBox_WorkName.Properties.Items.Add(MainForm.BC_First_name);
                this.textEdit_BCFirst.Enabled = true;
                this.timeEdit_FirstStart.Enabled = true;
                this.timeEdit_FirstStop.Enabled = true;
                this.textEdit_BCSecond.Enabled = false;
                this.timeEdit_SecondStart.Enabled = false;
                this.timeEdit_SecondStop.Enabled = false;
                this.textEdit_BCThrid.Enabled = false;
                this.timeEdit_ThridStart.Enabled = false;
                this.timeEdit_ThridStop.Enabled = false;
                this.textEdit_BCSecond.Text = "";
                this.timeEdit_SecondStart.Text = "";
                this.timeEdit_SecondStop.Text = "";
                this.textEdit_BCThrid.Text = "";
                this.timeEdit_ThridStart.Text = "";
                this.timeEdit_ThridStop.Text = "";
            }
            if (MainForm.BC_Total == 2)
            {
                this.comboBox_WorkName.Properties.Items.Add(MainForm.BC_First_name);
                this.comboBox_WorkName.Properties.Items.Add(MainForm.BC_Second_name);
                this.textEdit_BCFirst.Enabled = true;
                this.timeEdit_FirstStart.Enabled = true;
                this.timeEdit_FirstStop.Enabled = true;
                this.textEdit_BCSecond.Enabled = true;
                this.timeEdit_SecondStart.Enabled = true;
                this.timeEdit_SecondStop.Enabled = true;
                this.textEdit_BCThrid.Enabled = false;
                this.timeEdit_ThridStart.Enabled = false;
                this.timeEdit_ThridStop.Enabled = false;
                this.textEdit_BCThrid.Text = "";
                this.timeEdit_ThridStart.Text = "";
                this.timeEdit_ThridStop.Text = "";
            }
            if (MainForm.BC_Total == 3)
            {
                this.comboBox_WorkName.Properties.Items.Add(MainForm.BC_First_name);
                this.comboBox_WorkName.Properties.Items.Add(MainForm.BC_Second_name);
                this.comboBox_WorkName.Properties.Items.Add(MainForm.BC_Thrid_name);
                this.textEdit_BCFirst.Enabled = true;
                this.timeEdit_FirstStart.Enabled = true;
                this.timeEdit_FirstStop.Enabled = true;
                this.textEdit_BCSecond.Enabled = true;
                this.timeEdit_SecondStart.Enabled = true;
                this.timeEdit_SecondStop.Enabled = true;
                this.textEdit_BCThrid.Enabled = true;
                this.timeEdit_ThridStart.Enabled = true;
                this.timeEdit_ThridStop.Enabled = true;
            }
            this.comboBoxEdit_StatisticalType.Text = (MainForm.StatisticalType = ConfigurationManager.AppSettings["Set_StatisticalType"]);
            string str = "";
            for (int i = 0; i < MainForm.StatisticalType.Length; i++)
            {
                str = str + MainForm.StatisticalType.Substring(i, 1) + "   ";
            }
            this.textEdit_CarneA_IP.Text = (MainForm.PLC_AConStr_IP = ConfigurationManager.AppSettings["Set_CraneA_IP"]);
            MainForm.PLC_AConStr_Rack = (int)Convert.ToInt16(ConfigurationManager.AppSettings["Set_CraneA_Rack"]);
            this.textEdit_CarneA_Rack.Text = MainForm.PLC_AConStr_Rack.ToString();
            MainForm.PLC_AConStr_Slot = (int)Convert.ToInt16(ConfigurationManager.AppSettings["Set_CraneA_Slot"]);
            this.textEdit_CarneA_Slot.Text = MainForm.PLC_AConStr_Slot.ToString();
            this.textEdit_CarneB_IP.Text = (MainForm.PLC_BConStr_IP = ConfigurationManager.AppSettings["Set_CraneB_IP"]);
            MainForm.PLC_BConStr_Rack = (int)Convert.ToInt16(ConfigurationManager.AppSettings["Set_CraneB_Rack"]);
            this.textEdit_CarneB_Rack.Text = MainForm.PLC_BConStr_Rack.ToString();
            MainForm.PLC_BConStr_Slot = (int)Convert.ToInt16(ConfigurationManager.AppSettings["Set_CraneB_Slot"]);
            this.textEdit_CarneB_Slot.Text = MainForm.PLC_BConStr_Slot.ToString();
            this.textEdit_CarneC_IP.Text = (MainForm.PLC_CConStr_IP = ConfigurationManager.AppSettings["Set_CraneC_IP"]);
            MainForm.PLC_CConStr_Rack = (int)Convert.ToInt16(ConfigurationManager.AppSettings["Set_CraneC_Rack"]);
            this.textEdit_CarneC_Rack.Text = MainForm.PLC_CConStr_Rack.ToString();
            MainForm.PLC_CConStr_Slot = (int)Convert.ToInt16(ConfigurationManager.AppSettings["Set_CraneC_Slot"]);
            this.textEdit_CarneC_Slot.Text = MainForm.PLC_CConStr_Slot.ToString();
            this.textEdit_DCS_IP.Text = (MainForm.DCS_ConStr_IP = ConfigurationManager.AppSettings["Set_DCS_IP"]);
            MainForm.DCS_ConStr_Rack = (int)Convert.ToInt16(ConfigurationManager.AppSettings["Set_DCS_Rack"]);
            this.textEdit_DCS_Rack.Text = MainForm.DCS_ConStr_Rack.ToString();
            MainForm.DCS_ConStr_Slot = (int)Convert.ToInt16(ConfigurationManager.AppSettings["Set_DCS_Slot"]);
            this.textEdit_DCS_Slot.Text = MainForm.DCS_ConStr_Slot.ToString();
            this.textEdit_User.Text = (MainForm.UserID = ConfigurationManager.AppSettings["UserID"]);
            this.textEdit_PassWord.Text = (MainForm.UserPass = ConfigurationManager.AppSettings["PassWord"]);
            this.ConnectPLC();
        }

        // Token: 0x06000125 RID: 293 RVA: 0x0001F2E0 File Offset: 0x0001D4E0
        private bool JudgeCanSet()
        {
            try
            {
                SqlConnection sqlConnection = new SqlConnection(this.textEdit_SQLString.Text.Trim());
                sqlConnection.Open();
                sqlConnection.Close();
                MainForm.Sql_Connect_Right = true;
            }
            catch
            {
                MainForm.Sql_Connect_Right = false;
                this.ShowMessage("数据库连接字符串输入错误", "InputError");
            }
            try
            {
                int num = (int)Convert.ToInt16(this.comboBoxEdit_LUTotal.Text.Trim());
                if (num <= 0 || num > 4)
                {
                    this.ShowMessage("炉口数量录入错误", "InputError");
                    return false;
                }
            }
            catch
            {
                return false;
            }
            try
            {
                int num2 = (int)Convert.ToInt16(this.comboBoxEdit_BC_Total.Text.Trim());
                if (num2 <= 0 || num2 > 3)
                {
                    this.ShowMessage("班次数量录入错误", "InputError");
                    return false;
                }
                if (num2 == 1)
                {
                    if (this.textEdit_BCFirst.Text.Trim() == "")
                    {
                        this.ShowMessage("第一班未命名", "InputError");
                        return false;
                    }
                    TimeSpan timeOfDay = DateTime.Parse(this.timeEdit_FirstStart.Text.Trim()).TimeOfDay;
                    TimeSpan timeOfDay2 = DateTime.Parse(this.timeEdit_FirstStop.Text.Trim()).TimeOfDay;
                    if (timeOfDay >= timeOfDay2)
                    {
                        this.ShowMessage("第一班开始时间大于或等于结束时间", "InputError");
                        return false;
                    }
                }
                if (num2 == 2)
                {
                    if (this.textEdit_BCFirst.Text.Trim() == "")
                    {
                        this.ShowMessage("第一班未命名", "InputError");
                        return false;
                    }
                    if (this.textEdit_BCSecond.Text.Trim() == "")
                    {
                        this.ShowMessage("第二班未命名", "InputError");
                        return false;
                    }
                    if (this.textEdit_BCFirst.Text.Trim() == this.textEdit_BCSecond.Text.Trim())
                    {
                        this.ShowMessage("第一二班相同命名", "InputError");
                        return false;
                    }
                    TimeSpan timeOfDay3 = DateTime.Parse(this.timeEdit_FirstStart.Text.Trim()).TimeOfDay;
                    TimeSpan timeOfDay4 = DateTime.Parse(this.timeEdit_FirstStop.Text.Trim()).TimeOfDay;
                    TimeSpan timeOfDay5 = DateTime.Parse(this.timeEdit_SecondStart.Text.Trim()).TimeOfDay;
                    TimeSpan timeOfDay6 = DateTime.Parse(this.timeEdit_SecondStop.Text.Trim()).TimeOfDay;
                    if (timeOfDay3 >= timeOfDay4)
                    {
                        this.ShowMessage("第一班开始时间大于或等于结束时间", "InputError");
                        return false;
                    }
                    if (timeOfDay4 >= timeOfDay5 && timeOfDay6 >= timeOfDay3)
                    {
                        this.ShowMessage("第二班结束时间大于或等于第一班开始时间", "InputError");
                        return false;
                    }
                    if (timeOfDay5 >= timeOfDay6)
                    {
                        this.ShowMessage("第二班开始时间大于或等于结束时间", "InputError");
                        return false;
                    }
                }
                if (num2 == 3)
                {
                    if (this.textEdit_BCFirst.Text.Trim() == "")
                    {
                        this.ShowMessage("第一班未命名", "InputError");
                        return false;
                    }
                    if (this.textEdit_BCSecond.Text.Trim() == "")
                    {
                        this.ShowMessage("第二班未命名", "InputError");
                        return false;
                    }
                    if (this.textEdit_BCThrid.Text.Trim() == "")
                    {
                        this.ShowMessage("第三班未命名", "InputError");
                        return false;
                    }
                    if (this.textEdit_BCFirst.Text.Trim() == this.textEdit_BCSecond.Text.Trim())
                    {
                        this.ShowMessage("第一二班相同命名", "InputError");
                        return false;
                    }
                    if (this.textEdit_BCFirst.Text.Trim() == this.textEdit_BCThrid.Text.Trim())
                    {
                        this.ShowMessage("第一三班相同命名", "InputError");
                        return false;
                    }
                    if (this.textEdit_BCSecond.Text.Trim() == this.textEdit_BCThrid.Text.Trim())
                    {
                        this.ShowMessage("第二三班相同命名", "InputError");
                        return false;
                    }
                    TimeSpan timeOfDay7 = DateTime.Parse(this.timeEdit_FirstStart.Text.Trim()).TimeOfDay;
                    TimeSpan timeOfDay8 = DateTime.Parse(this.timeEdit_FirstStop.Text.Trim()).TimeOfDay;
                    TimeSpan timeOfDay9 = DateTime.Parse(this.timeEdit_SecondStart.Text.Trim()).TimeOfDay;
                    TimeSpan timeOfDay10 = DateTime.Parse(this.timeEdit_SecondStop.Text.Trim()).TimeOfDay;
                    TimeSpan timeOfDay11 = DateTime.Parse(this.timeEdit_ThridStart.Text.Trim()).TimeOfDay;
                    TimeSpan timeOfDay12 = DateTime.Parse(this.timeEdit_ThridStop.Text.Trim()).TimeOfDay;
                    if (timeOfDay7 >= timeOfDay8)
                    {
                        this.ShowMessage("第一班开始时间大于或等于结束时间", "InputError");
                        return false;
                    }
                    if (timeOfDay8 >= timeOfDay9)
                    {
                        this.ShowMessage("第一班结束时间大于或等于第二班开始时间", "InputError");
                        return false;
                    }
                    if (timeOfDay9 >= timeOfDay10)
                    {
                        this.ShowMessage("第二班开始时间大于或等于结束时间", "InputError");
                        return false;
                    }
                    if (timeOfDay10 >= timeOfDay11 && timeOfDay12 >= timeOfDay7)
                    {
                        this.ShowMessage("第三班结束时间大于或等于第一班开始时间", "InputError");
                        return false;
                    }
                    if (timeOfDay11 >= timeOfDay12)
                    {
                        this.ShowMessage("第三班开始时间大于或等于结束时间", "InputError");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.ToString());
                return false;
            }
            try
            {
                if (this.textEdit_User.Text.Trim().Length < 5 || this.textEdit_PassWord.Text.Trim().Length < 6)
                {
                    this.ShowMessage("管理员用户名位数少于五位或管理员密码少于六位", "InputError");
                    return false;
                }
            }
            catch
            {
                this.ShowMessage("管理员用户名位或管理员密码输入错误", "InputError");
                return false;
            }
            return true;
        }

        // Token: 0x06000126 RID: 294 RVA: 0x0001F978 File Offset: 0x0001DB78
        private void simpleButton_Test_SqlConn_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection sqlConnection = new SqlConnection(this.textEdit_SQLString.Text.Trim());
                sqlConnection.Open();
                sqlConnection.Close();
                MainForm.Sql_Connect_Right = true;
                this.ShowMessage("连接成功", "OpDone");
            }
            catch
            {
                MainForm.Sql_Connect_Right = false;
                this.ShowMessage("数据库连接字符串输入错误", "InputError");
            }
        }

        // Token: 0x040000D5 RID: 213
        public static string KeyMessage = "";

        // Token: 0x040000D6 RID: 214
        public static string M_str_sqlcon = "Data Source=.\\TESTSQL;Initial Catalog=WeightingSoftwareDB;Integrated Security=True";

        // Token: 0x040000D7 RID: 215
        public static bool Sql_Connect_Right = false;

        // Token: 0x040000D8 RID: 216
        public static string SoftWareName = "";

        // Token: 0x040000D9 RID: 217
        public static string companyName = "杭州华新机电工程有限公司";

        // Token: 0x040000DA RID: 218
        public static bool Print_companyName = true;

        // Token: 0x040000DB RID: 219
        public static int BC_Total = 3;

        // Token: 0x040000DC RID: 220
        public static string BC_First_name = "早班";

        // Token: 0x040000DD RID: 221
        public static string BC_First_StartTime = "0:00:01";

        // Token: 0x040000DE RID: 222
        public static string BC_First_EndTime = "8:00:00";

        // Token: 0x040000DF RID: 223
        public static string BC_Second_name = "中班";

        // Token: 0x040000E0 RID: 224
        public static string BC_Second_StartTime = "8:00:01";

        // Token: 0x040000E1 RID: 225
        public static string BC_Second_EndTime = "16:00:00";

        // Token: 0x040000E2 RID: 226
        public static string BC_Thrid_name = "晚班";

        // Token: 0x040000E3 RID: 227
        public static string BC_Thrid_StartTime = "16:00:01";

        // Token: 0x040000E4 RID: 228
        public static string BC_Thrid_EndTime = "24:00:00";

        // Token: 0x040000E5 RID: 229
        public static int LuNumber = 4;

        // Token: 0x040000E6 RID: 230
        public static string StatisticalType = "当班投料统计";

        // Token: 0x040000E7 RID: 231
        public static string StatisticalStartTime = "2017/8/8 8:08:08";

        // Token: 0x040000E8 RID: 232
        public static string PLC_AConStr_IP = "192.168.2.1";

        // Token: 0x040000E9 RID: 233
        public static int PLC_AConStr_Rack = 0;

        // Token: 0x040000EA RID: 234
        public static int PLC_AConStr_Slot = 2;

        // Token: 0x040000EB RID: 235
        public static int PLC_AConStr_DB = 10;

        // Token: 0x040000EC RID: 236
        public static string PLC_BConStr_IP = "192.168.2.2";

        // Token: 0x040000ED RID: 237
        public static int PLC_BConStr_Rack = 0;

        // Token: 0x040000EE RID: 238
        public static int PLC_BConStr_Slot = 2;

        // Token: 0x040000EF RID: 239
        public static int PLC_BConStr_DB = 10;

        // Token: 0x040000F0 RID: 240
        public static string PLC_CConStr_IP = "192.168.2.3";

        // Token: 0x040000F1 RID: 241
        public static int PLC_CConStr_Rack = 0;

        // Token: 0x040000F2 RID: 242
        public static int PLC_CConStr_Slot = 2;

        // Token: 0x040000F3 RID: 243
        public static int PLC_CConStr_DB = 10;

        // Token: 0x040000F4 RID: 244
        public static string DCS_ConStr_IP = "192.168.2.4";

        // Token: 0x040000F5 RID: 245
        public static int DCS_ConStr_Rack = 0;

        // Token: 0x040000F6 RID: 246
        public static int DCS_ConStr_Slot = 2;

        // Token: 0x040000F7 RID: 247
        public static int DCS_ConStr_DB = 10;

        // Token: 0x040000F8 RID: 248
        public static string UserID = "Admin";

        // Token: 0x040000F9 RID: 249
        public static string UserPass = "88888888";

        // Token: 0x040000FA RID: 250
        private S7Client PLC_AClient = new S7Client();

        // Token: 0x040000FB RID: 251
        private byte[] PLC_AReceiveBuffer = new byte[12];

        // Token: 0x040000FC RID: 252
        private S7Client PLC_BClient = new S7Client();

        // Token: 0x040000FD RID: 253
        private byte[] PLC_BReceiveBuffer = new byte[12];

        // Token: 0x040000FE RID: 254
        private S7Client PLC_CClient = new S7Client();

        // Token: 0x040000FF RID: 255
        private byte[] PLC_CReceiveBuffer = new byte[12];

        // Token: 0x04000100 RID: 256
        private S7Client DCS_Client = new S7Client();

        // Token: 0x04000101 RID: 257
        private string current_BC = "";

        // Token: 0x04000102 RID: 258
        private int current_Lu;

        // Token: 0x04000103 RID: 259
        private DataTable current_SumData = new DataTable();

        // Token: 0x04000104 RID: 260
        private static readonly object sumDataLock = new object();

        // Token: 0x04000105 RID: 261
        private WeightAdd lastWeightAddA = new WeightAdd();

        // Token: 0x04000106 RID: 262
        private WeightAdd lastWeightAddB = new WeightAdd();

        // Token: 0x04000107 RID: 263
        private WeightAdd lastWeightAddC = new WeightAdd();

        // Token: 0x04000108 RID: 264
        public double AWeight_Now;

        // Token: 0x04000109 RID: 265
        public double APutDown_Weight;

        // Token: 0x0400010A RID: 266
        public int ALocation_Now;

        // Token: 0x0400010B RID: 267
        public int APutDown_Number;

        // Token: 0x0400010C RID: 268
        public double BWeight_Now;

        // Token: 0x0400010D RID: 269
        public double BPutDown_Weight;

        // Token: 0x0400010E RID: 270
        public int BLocation_Now;

        // Token: 0x0400010F RID: 271
        public int BPutDown_Number;

        // Token: 0x04000110 RID: 272
        public double CWeight_Now;

        // Token: 0x04000111 RID: 273
        public double CPutDown_Weight;

        // Token: 0x04000112 RID: 274
        public int CLocation_Now;

        // Token: 0x04000113 RID: 275
        public int CPutDown_Number;

        // Token: 0x04000114 RID: 276
        public double[] luWeight_Now = new double[5];

        // Token: 0x04000115 RID: 277
        public Thread CraneAReadPLC;

        // Token: 0x04000116 RID: 278
        public Thread CraneBReadPLC;

        // Token: 0x04000117 RID: 279
        public Thread CraneCReadPLC;

        // Token: 0x04000118 RID: 280
        public Thread DCSReadPLC;

        // Token: 0x04000119 RID: 281
        private bool CraneAConnect;

        // Token: 0x0400011A RID: 282
        private bool CraneBConnect;

        // Token: 0x0400011B RID: 283
        private bool CraneCConnect;

        // Token: 0x0400011C RID: 284
        private bool DCSConnect;

        // Token: 0x0400011D RID: 285
        public bool NotRead;

        // Token: 0x0400011E RID: 286
        public int[] ShowLu = new int[4];

        // Token: 0x0400011F RID: 287
        public string CheName1 = "A";

        // Token: 0x04000120 RID: 288
        public string CheName2 = "B";

        // Token: 0x04000121 RID: 289
        public string CheName3 = "C";

        // Token: 0x04000122 RID: 290
        public int IntervalTime = 90;

        // Token: 0x04000123 RID: 291
        private DateTime dt_Start;

        // Token: 0x04000124 RID: 292
        private DateTime dt_End;

        // Token: 0x04000125 RID: 293
        private int totalrunTime = 600;

        // Token: 0x04000126 RID: 294
        private string scope = "<dogscope />";

        // Token: 0x04000127 RID: 295
        private bool isShowInValid;

        // Token: 0x02000022 RID: 34
        // (Invoke) Token: 0x06000160 RID: 352
        public delegate void MyADelegate();

        // Token: 0x02000023 RID: 35
        // (Invoke) Token: 0x06000164 RID: 356
        public delegate void MyBDelegate();

        // Token: 0x02000024 RID: 36
        // (Invoke) Token: 0x06000168 RID: 360
        private delegate void SetStatus(GaugeControl ctl, int progress);
    }
}