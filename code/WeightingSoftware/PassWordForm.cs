using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace WeightingSoftware
{
	// Token: 0x0200000D RID: 13
	public partial class PassWordForm : XtraForm
	{
		// Token: 0x06000131 RID: 305 RVA: 0x0001FC14 File Offset: 0x0001DE14
		public PassWordForm()
		{
			this.InitializeComponent();
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			Color backColor = Color.FromArgb(0, 122, 204);
			this.statusStrip1.BackColor = backColor;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0001FC55 File Offset: 0x0001DE55
		private void simpleButton_Cannel_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.No;
			base.Close();
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0001FC64 File Offset: 0x0001DE64
		private void simpleButton_OK_Click(object sender, EventArgs e)
		{
			if (this.textEdit_User.Text.Trim() == MainForm.UserID && this.textEdit_PassWord.Text.Trim() == MainForm.UserPass)
			{
				base.DialogResult = DialogResult.OK;
				return;
			}
			XtraMessageBox.Show("用户名或密码输入错误", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}
}
