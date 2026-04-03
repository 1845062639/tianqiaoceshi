using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace WeightingSoftware
{
	// Token: 0x02000008 RID: 8
	public partial class AboutForm : XtraForm
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x00005B24 File Offset: 0x00003D24
		public AboutForm()
		{
			this.InitializeComponent();
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			this.Text = "关于" + MainForm.SoftWareName;
			this.label2.Text = MainForm.KeyMessage;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005B70 File Offset: 0x00003D70
		private void AboutForm_Load(object sender, EventArgs e)
		{
			this.labelControl1.Text = MainForm.SoftWareName;
			this.simpleButton_OK.Focus();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00005B8E File Offset: 0x00003D8E
		private void simpleButton_OK_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005B96 File Offset: 0x00003D96
		private void labelControl2_Click(object sender, EventArgs e)
		{
		}
	}
}
