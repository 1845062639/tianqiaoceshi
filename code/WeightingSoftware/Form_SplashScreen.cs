using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraSplashScreen;

namespace WeightingSoftware
{
    // Token: 0x0200000B RID: 11
    public partial class Form_SplashScreen : SplashScreen
    {
        // Token: 0x060000D2 RID: 210 RVA: 0x00006ABA File Offset: 0x00004CBA
        public Form_SplashScreen()
        {
            this.InitializeComponent();
            //this.pictureEdit3.Image = Image.FromFile("Resources\\logo.png");
        }

        // Token: 0x060000D3 RID: 211 RVA: 0x00006ADD File Offset: 0x00004CDD
        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }

        // Token: 0x060000D4 RID: 212 RVA: 0x00005B96 File Offset: 0x00003D96
        private void pictureEdit2_EditValueChanged(object sender, EventArgs e)
        {
        }

        // Token: 0x060000D5 RID: 213 RVA: 0x00005B96 File Offset: 0x00003D96
        private void pictureEdit3_EditValueChanged(object sender, EventArgs e)
        {
        }

        // Token: 0x060000D6 RID: 214 RVA: 0x00005B96 File Offset: 0x00003D96
        private void labelControl5_Click(object sender, EventArgs e)
        {
        }

        // Token: 0x02000021 RID: 33
        public enum SplashScreenCommand
        {
        }
    }
}