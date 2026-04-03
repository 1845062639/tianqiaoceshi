namespace WeightingSoftware
{
	// Token: 0x0200000B RID: 11
	public partial class Form_SplashScreen : global::DevExpress.XtraSplashScreen.SplashScreen
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00006AE7 File Offset: 0x00004CE7
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00006B08 File Offset: 0x00004D08
		private void InitializeComponent()
		{
			this.labelControl3 = new global::DevExpress.XtraEditors.LabelControl();
			this.labelControl1 = new global::DevExpress.XtraEditors.LabelControl();
			this.labelControl5 = new global::DevExpress.XtraEditors.LabelControl();
			this.labelControl4 = new global::DevExpress.XtraEditors.LabelControl();
			this.labelControl2 = new global::DevExpress.XtraEditors.LabelControl();
			this.marqueeProgressBarControl1 = new global::DevExpress.XtraEditors.MarqueeProgressBarControl();
			this.pictureEdit3 = new global::DevExpress.XtraEditors.PictureEdit();
			((global::System.ComponentModel.ISupportInitialize)this.marqueeProgressBarControl1.Properties).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.pictureEdit3.Properties).BeginInit();
			base.SuspendLayout();
			this.labelControl3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.labelControl3.Appearance.BackColor = global::System.Drawing.Color.Transparent;
			this.labelControl3.Appearance.Font = new global::System.Drawing.Font("楷体", 18f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.labelControl3.Appearance.ForeColor = global::System.Drawing.Color.Green;
			this.labelControl3.Appearance.Options.UseBackColor = true;
			this.labelControl3.Appearance.Options.UseFont = true;
			this.labelControl3.Appearance.Options.UseForeColor = true;
			this.labelControl3.BorderStyle = global::DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.labelControl3.Location = new global::System.Drawing.Point(111, 699);
			this.labelControl3.Margin = new global::System.Windows.Forms.Padding(4);
			this.labelControl3.Name = "labelControl3";
			this.labelControl3.Size = new global::System.Drawing.Size(390, 30);
			this.labelControl3.TabIndex = 112;
			this.labelControl3.Text = "株洲天桥起重机股份有限公司";
			this.labelControl1.Appearance.Font = new global::System.Drawing.Font("Tahoma", 14f);
			this.labelControl1.Appearance.Options.UseFont = true;
			this.labelControl1.BorderStyle = global::DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.labelControl1.Location = new global::System.Drawing.Point(760, 695);
			this.labelControl1.Margin = new global::System.Windows.Forms.Padding(4);
			this.labelControl1.Name = "labelControl1";
			this.labelControl1.Size = new global::System.Drawing.Size(244, 28);
			this.labelControl1.TabIndex = 111;
			this.labelControl1.Text = "Copyright © 2020-2030";
			this.labelControl5.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.labelControl5.Appearance.BackColor = global::System.Drawing.Color.Transparent;
			this.labelControl5.Appearance.Font = new global::System.Drawing.Font("楷体", 22.2f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.labelControl5.Appearance.ForeColor = global::System.Drawing.Color.Blue;
			this.labelControl5.Appearance.Options.UseBackColor = true;
			this.labelControl5.Appearance.Options.UseFont = true;
			this.labelControl5.Appearance.Options.UseForeColor = true;
			this.labelControl5.BorderStyle = global::DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.labelControl5.Location = new global::System.Drawing.Point(367, 368);
			this.labelControl5.Margin = new global::System.Windows.Forms.Padding(4);
			this.labelControl5.Name = "labelControl5";
			this.labelControl5.Size = new global::System.Drawing.Size(335, 38);
			this.labelControl5.TabIndex = 116;
			this.labelControl5.Text = "--天桥起重 2020版";
			this.labelControl5.Click += new global::System.EventHandler(this.labelControl5_Click);
			this.labelControl4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.labelControl4.Appearance.BackColor = global::System.Drawing.Color.Transparent;
			this.labelControl4.Appearance.Font = new global::System.Drawing.Font("楷体", 36f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.labelControl4.Appearance.ForeColor = global::System.Drawing.Color.Blue;
			this.labelControl4.Appearance.Options.UseBackColor = true;
			this.labelControl4.Appearance.Options.UseFont = true;
			this.labelControl4.Appearance.Options.UseForeColor = true;
			this.labelControl4.BorderStyle = global::DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.labelControl4.Location = new global::System.Drawing.Point(101, 221);
			this.labelControl4.Margin = new global::System.Windows.Forms.Padding(4);
			this.labelControl4.Name = "labelControl4";
			this.labelControl4.Size = new global::System.Drawing.Size(793, 60);
			this.labelControl4.TabIndex = 115;
			this.labelControl4.Text = "垃圾吊称重计量数据管理系统";
			this.labelControl2.Appearance.Font = new global::System.Drawing.Font("楷体", 16.2f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.labelControl2.Appearance.ForeColor = global::System.Drawing.Color.Blue;
			this.labelControl2.Appearance.Options.UseFont = true;
			this.labelControl2.Appearance.Options.UseForeColor = true;
			this.labelControl2.Location = new global::System.Drawing.Point(441, 571);
			this.labelControl2.Margin = new global::System.Windows.Forms.Padding(4);
			this.labelControl2.Name = "labelControl2";
			this.labelControl2.Size = new global::System.Drawing.Size(190, 28);
			this.labelControl2.TabIndex = 118;
			this.labelControl2.Text = "系统启动中...";
			this.marqueeProgressBarControl1.EditValue = 0;
			this.marqueeProgressBarControl1.Location = new global::System.Drawing.Point(13, 631);
			this.marqueeProgressBarControl1.Margin = new global::System.Windows.Forms.Padding(4);
			this.marqueeProgressBarControl1.Name = "marqueeProgressBarControl1";
			this.marqueeProgressBarControl1.Properties.Appearance.ForeColor = global::System.Drawing.Color.FromArgb(255, 128, 128);
			this.marqueeProgressBarControl1.Size = new global::System.Drawing.Size(1035, 45);
			this.marqueeProgressBarControl1.TabIndex = 117;
			this.pictureEdit3.Location = new global::System.Drawing.Point(25, 692);
			this.pictureEdit3.Margin = new global::System.Windows.Forms.Padding(4);
			this.pictureEdit3.Name = "pictureEdit3";
			this.pictureEdit3.Properties.Appearance.BackColor = global::System.Drawing.Color.Transparent;
			this.pictureEdit3.Properties.Appearance.ForeColor = global::System.Drawing.Color.Transparent;
			this.pictureEdit3.Properties.Appearance.Options.UseBackColor = true;
			this.pictureEdit3.Properties.Appearance.Options.UseForeColor = true;
			this.pictureEdit3.Properties.BorderStyle = global::DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
			this.pictureEdit3.Properties.ShowCameraMenuItem = global::DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
			this.pictureEdit3.Properties.SizeMode = global::DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
			this.pictureEdit3.Size = new global::System.Drawing.Size(78, 42);
			this.pictureEdit3.TabIndex = 113;
			this.pictureEdit3.EditValueChanged += new global::System.EventHandler(this.pictureEdit3_EditValueChanged);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(8f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1067, 750);
			base.Controls.Add(this.labelControl2);
			base.Controls.Add(this.marqueeProgressBarControl1);
			base.Controls.Add(this.labelControl5);
			base.Controls.Add(this.labelControl4);
			base.Controls.Add(this.pictureEdit3);
			base.Controls.Add(this.labelControl3);
			base.Controls.Add(this.labelControl1);
			base.Margin = new global::System.Windows.Forms.Padding(4);
			base.Name = "Form_SplashScreen";
			this.Text = "Form1";
			((global::System.ComponentModel.ISupportInitialize)this.marqueeProgressBarControl1.Properties).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.pictureEdit3.Properties).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000CD RID: 205
		private global::System.ComponentModel.IContainer components;

		// Token: 0x040000CE RID: 206
		private global::DevExpress.XtraEditors.PictureEdit pictureEdit3;

		// Token: 0x040000CF RID: 207
		private global::DevExpress.XtraEditors.LabelControl labelControl3;

		// Token: 0x040000D0 RID: 208
		private global::DevExpress.XtraEditors.LabelControl labelControl1;

		// Token: 0x040000D1 RID: 209
		private global::DevExpress.XtraEditors.LabelControl labelControl5;

		// Token: 0x040000D2 RID: 210
		private global::DevExpress.XtraEditors.LabelControl labelControl4;

		// Token: 0x040000D3 RID: 211
		private global::DevExpress.XtraEditors.LabelControl labelControl2;

		// Token: 0x040000D4 RID: 212
		private global::DevExpress.XtraEditors.MarqueeProgressBarControl marqueeProgressBarControl1;
	}
}
