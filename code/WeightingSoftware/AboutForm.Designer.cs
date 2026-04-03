namespace WeightingSoftware
{
	// Token: 0x02000008 RID: 8
	public partial class AboutForm : global::DevExpress.XtraEditors.XtraForm
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00005B98 File Offset: 0x00003D98
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005BB8 File Offset: 0x00003DB8
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::WeightingSoftware.AboutForm));
			this.layoutControl1 = new global::DevExpress.XtraLayout.LayoutControl();
			this.simpleButton_OK = new global::DevExpress.XtraEditors.SimpleButton();
			this.label1 = new global::System.Windows.Forms.Label();
			this.labelControl3 = new global::DevExpress.XtraEditors.LabelControl();
			this.memoEdit1 = new global::DevExpress.XtraEditors.MemoEdit();
			this.panelControl1 = new global::DevExpress.XtraEditors.PanelControl();
			this.labelControl2 = new global::DevExpress.XtraEditors.LabelControl();
			this.labelControl1 = new global::DevExpress.XtraEditors.LabelControl();
			this.label2 = new global::System.Windows.Forms.Label();
			this.layoutControlGroup1 = new global::DevExpress.XtraLayout.LayoutControlGroup();
			this.emptySpaceItem5 = new global::DevExpress.XtraLayout.EmptySpaceItem();
			this.layoutControlItem1 = new global::DevExpress.XtraLayout.LayoutControlItem();
			this.layoutControlItem3 = new global::DevExpress.XtraLayout.LayoutControlItem();
			this.layoutControlItem4 = new global::DevExpress.XtraLayout.LayoutControlItem();
			this.layoutControlItem5 = new global::DevExpress.XtraLayout.LayoutControlItem();
			this.emptySpaceItem1 = new global::DevExpress.XtraLayout.EmptySpaceItem();
			this.layoutControlItem2 = new global::DevExpress.XtraLayout.LayoutControlItem();
			this.layoutControlItem6 = new global::DevExpress.XtraLayout.LayoutControlItem();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControl1).BeginInit();
			this.layoutControl1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.memoEdit1.Properties).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.panelControl1).BeginInit();
			this.panelControl1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlGroup1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.emptySpaceItem5).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem4).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem5).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.emptySpaceItem1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem6).BeginInit();
			base.SuspendLayout();
			this.layoutControl1.Controls.Add(this.simpleButton_OK);
			this.layoutControl1.Controls.Add(this.label1);
			this.layoutControl1.Controls.Add(this.labelControl3);
			this.layoutControl1.Controls.Add(this.memoEdit1);
			this.layoutControl1.Controls.Add(this.panelControl1);
			this.layoutControl1.Controls.Add(this.label2);
			this.layoutControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.layoutControl1.Location = new global::System.Drawing.Point(0, 0);
			this.layoutControl1.Name = "layoutControl1";
			this.layoutControl1.Root = this.layoutControlGroup1;
			this.layoutControl1.Size = new global::System.Drawing.Size(479, 395);
			this.layoutControl1.TabIndex = 0;
			this.layoutControl1.Text = "layoutControl1";
			this.simpleButton_OK.Appearance.Font = new global::System.Drawing.Font("宋体", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.simpleButton_OK.Appearance.Options.UseFont = true;
			this.simpleButton_OK.Location = new global::System.Drawing.Point(382, 361);
			this.simpleButton_OK.Name = "simpleButton_OK";
			this.simpleButton_OK.Size = new global::System.Drawing.Size(85, 22);
			this.simpleButton_OK.StyleController = this.layoutControl1;
			this.simpleButton_OK.TabIndex = 9;
			this.simpleButton_OK.Text = "确定";
			this.simpleButton_OK.Click += new global::System.EventHandler(this.simpleButton_OK_Click);
			this.label1.Location = new global::System.Drawing.Point(12, 288);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(455, 31);
			this.label1.TabIndex = 8;
			this.label1.Text = "警告：本程序受著作权法和国际条约保护，未经授权请勿擅自复制或传播本程序。\r\n";
			this.labelControl3.Appearance.Font = new global::System.Drawing.Font("楷体", 13.8f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.labelControl3.Appearance.ForeColor = global::System.Drawing.Color.Blue;
			this.labelControl3.Appearance.Options.UseFont = true;
			this.labelControl3.Appearance.Options.UseForeColor = true;
			this.labelControl3.Location = new global::System.Drawing.Point(12, 120);
			this.labelControl3.Name = "labelControl3";
			this.labelControl3.Size = new global::System.Drawing.Size(84, 19);
			this.labelControl3.StyleController = this.layoutControl1;
			this.labelControl3.TabIndex = 7;
			this.labelControl3.Text = "联系方式";
			this.memoEdit1.EditValue = "联系方式：（0731）22337000 28432961  180 6791 7896\r\n\r\n\r\n网      址：http://www.tqchuax.cn/\r\n\r\n\r\n地      址：湖南省株洲市石峰区新民路266号";
			this.memoEdit1.Location = new global::System.Drawing.Point(12, 143);
			this.memoEdit1.Name = "memoEdit1";
			this.memoEdit1.Properties.LinesCount = 8;
			this.memoEdit1.Properties.ReadOnly = true;
			this.memoEdit1.Size = new global::System.Drawing.Size(455, 116);
			this.memoEdit1.StyleController = this.layoutControl1;
			this.memoEdit1.TabIndex = 6;
			this.panelControl1.Controls.Add(this.labelControl2);
			this.panelControl1.Controls.Add(this.labelControl1);
			this.panelControl1.Location = new global::System.Drawing.Point(12, 12);
			this.panelControl1.Name = "panelControl1";
			this.panelControl1.Size = new global::System.Drawing.Size(455, 104);
			this.panelControl1.TabIndex = 4;
			this.labelControl2.Appearance.Font = new global::System.Drawing.Font("Tahoma", 10f);
			this.labelControl2.Appearance.Options.UseFont = true;
			this.labelControl2.Location = new global::System.Drawing.Point(97, 53);
			this.labelControl2.Name = "labelControl2";
			this.labelControl2.Size = new global::System.Drawing.Size(350, 34);
			this.labelControl2.TabIndex = 0;
			this.labelControl2.Text = "版本：V1.2.0 ©株洲天桥起重机股份有限公司2020-2030\r\n保留所有权利。";
			this.labelControl2.Click += new global::System.EventHandler(this.labelControl2_Click);
			this.labelControl1.Appearance.Font = new global::System.Drawing.Font("楷体", 18f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Underline, global::System.Drawing.GraphicsUnit.Point, 0);
			this.labelControl1.Appearance.ForeColor = global::System.Drawing.Color.Blue;
			this.labelControl1.Appearance.Options.UseFont = true;
			this.labelControl1.Appearance.Options.UseForeColor = true;
			this.labelControl1.Enabled = false;
			this.labelControl1.Location = new global::System.Drawing.Point(5, 8);
			this.labelControl1.Name = "labelControl1";
			this.labelControl1.Size = new global::System.Drawing.Size(150, 24);
			this.labelControl1.TabIndex = 1;
			this.labelControl1.Text = "用户名及密码";
			this.label2.Font = new global::System.Drawing.Font("楷体", 13.8f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label2.ForeColor = global::System.Drawing.Color.Red;
			this.label2.Location = new global::System.Drawing.Point(12, 323);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(455, 34);
			this.label2.TabIndex = 10;
			this.label2.Text = "已经授权；";
			this.layoutControlGroup1.EnableIndentsWithoutBorders = global::DevExpress.Utils.DefaultBoolean.True;
			this.layoutControlGroup1.GroupBordersVisible = false;
			this.layoutControlGroup1.Items.AddRange(new global::DevExpress.XtraLayout.BaseLayoutItem[]
			{
				this.emptySpaceItem5,
				this.layoutControlItem1,
				this.layoutControlItem3,
				this.layoutControlItem4,
				this.layoutControlItem5,
				this.emptySpaceItem1,
				this.layoutControlItem2,
				this.layoutControlItem6
			});
			this.layoutControlGroup1.Name = "Root";
			this.layoutControlGroup1.Size = new global::System.Drawing.Size(479, 395);
			this.layoutControlGroup1.TextVisible = false;
			this.emptySpaceItem5.AllowHotTrack = false;
			this.emptySpaceItem5.Location = new global::System.Drawing.Point(0, 251);
			this.emptySpaceItem5.Name = "emptySpaceItem5";
			this.emptySpaceItem5.Size = new global::System.Drawing.Size(459, 25);
			this.emptySpaceItem5.TextSize = new global::System.Drawing.Size(0, 0);
			this.layoutControlItem1.Control = this.panelControl1;
			this.layoutControlItem1.Location = new global::System.Drawing.Point(0, 0);
			this.layoutControlItem1.Name = "layoutControlItem1";
			this.layoutControlItem1.Size = new global::System.Drawing.Size(459, 108);
			this.layoutControlItem1.TextSize = new global::System.Drawing.Size(0, 0);
			this.layoutControlItem1.TextVisible = false;
			this.layoutControlItem3.Control = this.memoEdit1;
			this.layoutControlItem3.Location = new global::System.Drawing.Point(0, 131);
			this.layoutControlItem3.Name = "layoutControlItem3";
			this.layoutControlItem3.Size = new global::System.Drawing.Size(459, 120);
			this.layoutControlItem3.TextSize = new global::System.Drawing.Size(0, 0);
			this.layoutControlItem3.TextVisible = false;
			this.layoutControlItem4.Control = this.labelControl3;
			this.layoutControlItem4.Location = new global::System.Drawing.Point(0, 108);
			this.layoutControlItem4.Name = "layoutControlItem4";
			this.layoutControlItem4.Size = new global::System.Drawing.Size(459, 23);
			this.layoutControlItem4.TextSize = new global::System.Drawing.Size(0, 0);
			this.layoutControlItem4.TextVisible = false;
			this.layoutControlItem5.Control = this.label1;
			this.layoutControlItem5.Location = new global::System.Drawing.Point(0, 276);
			this.layoutControlItem5.Name = "layoutControlItem5";
			this.layoutControlItem5.Size = new global::System.Drawing.Size(459, 35);
			this.layoutControlItem5.TextSize = new global::System.Drawing.Size(0, 0);
			this.layoutControlItem5.TextVisible = false;
			this.emptySpaceItem1.AllowHotTrack = false;
			this.emptySpaceItem1.Location = new global::System.Drawing.Point(0, 349);
			this.emptySpaceItem1.Name = "emptySpaceItem1";
			this.emptySpaceItem1.Size = new global::System.Drawing.Size(370, 26);
			this.emptySpaceItem1.TextSize = new global::System.Drawing.Size(0, 0);
			this.layoutControlItem2.Control = this.simpleButton_OK;
			this.layoutControlItem2.Location = new global::System.Drawing.Point(370, 349);
			this.layoutControlItem2.Name = "layoutControlItem2";
			this.layoutControlItem2.Size = new global::System.Drawing.Size(89, 26);
			this.layoutControlItem2.TextSize = new global::System.Drawing.Size(0, 0);
			this.layoutControlItem2.TextVisible = false;
			this.layoutControlItem6.AppearanceItemCaption.Font = new global::System.Drawing.Font("Tahoma", 14f);
			this.layoutControlItem6.AppearanceItemCaption.Options.UseFont = true;
			this.layoutControlItem6.Control = this.label2;
			this.layoutControlItem6.Location = new global::System.Drawing.Point(0, 311);
			this.layoutControlItem6.MinSize = new global::System.Drawing.Size(185, 27);
			this.layoutControlItem6.Name = "layoutControlItem6";
			this.layoutControlItem6.Size = new global::System.Drawing.Size(459, 38);
			this.layoutControlItem6.SizeConstraintsType = global::DevExpress.XtraLayout.SizeConstraintsType.Custom;
			this.layoutControlItem6.TextSize = new global::System.Drawing.Size(0, 0);
			this.layoutControlItem6.TextVisible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 14f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(479, 395);
			base.Controls.Add(this.layoutControl1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.IconOptions.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("AboutForm.IconOptions.Icon");
			base.Name = "AboutForm";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "关于称重系统管理软件";
			base.Load += new global::System.EventHandler(this.AboutForm_Load);
			((global::System.ComponentModel.ISupportInitialize)this.layoutControl1).EndInit();
			this.layoutControl1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.memoEdit1.Properties).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.panelControl1).EndInit();
			this.panelControl1.ResumeLayout(false);
			this.panelControl1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlGroup1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.emptySpaceItem5).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem4).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem5).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.emptySpaceItem1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.layoutControlItem6).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040000BA RID: 186
		private global::System.ComponentModel.IContainer components;

		// Token: 0x040000BB RID: 187
		private global::DevExpress.XtraLayout.LayoutControl layoutControl1;

		// Token: 0x040000BC RID: 188
		private global::DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;

		// Token: 0x040000BD RID: 189
		private global::DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem5;

		// Token: 0x040000BE RID: 190
		private global::DevExpress.XtraEditors.PanelControl panelControl1;

		// Token: 0x040000BF RID: 191
		private global::DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;

		// Token: 0x040000C0 RID: 192
		private global::DevExpress.XtraEditors.LabelControl labelControl1;

		// Token: 0x040000C1 RID: 193
		private global::DevExpress.XtraEditors.LabelControl labelControl2;

		// Token: 0x040000C2 RID: 194
		private global::DevExpress.XtraEditors.SimpleButton simpleButton_OK;

		// Token: 0x040000C3 RID: 195
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000C4 RID: 196
		private global::DevExpress.XtraEditors.LabelControl labelControl3;

		// Token: 0x040000C5 RID: 197
		private global::DevExpress.XtraEditors.MemoEdit memoEdit1;

		// Token: 0x040000C6 RID: 198
		private global::DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;

		// Token: 0x040000C7 RID: 199
		private global::DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;

		// Token: 0x040000C8 RID: 200
		private global::DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;

		// Token: 0x040000C9 RID: 201
		private global::DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;

		// Token: 0x040000CA RID: 202
		private global::DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;

		// Token: 0x040000CB RID: 203
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000CC RID: 204
		private global::DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
	}
}
