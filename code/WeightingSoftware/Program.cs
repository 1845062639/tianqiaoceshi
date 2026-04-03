using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;

namespace WeightingSoftware
{
    // Token: 0x0200000E RID: 14
    internal static class Program
    {
        // Token: 0x06000136 RID: 310 RVA: 0x000210B4 File Offset: 0x0001F2B4
        [STAThread]
        private static void Main()
        {
            bool flag;
            Program.g_mutex = new Mutex(true, Application.ProductName, out flag);
            if (!flag)
            {
                MessageBox.Show("应用程序已经在运行!");
                Application.Exit();
                return;
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            SkinManager.EnableFormSkins();
            BonusSkins.Register();
            UserLookAndFeel.Default.SetSkinStyle("Office 2013 Light Gray");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("zh-CN");
            Application.Run(new MainForm());
        }

        // Token: 0x0400029B RID: 667
        private static Mutex g_mutex;
    }
}