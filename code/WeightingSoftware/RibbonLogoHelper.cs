using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars.Ribbon.ViewInfo;

namespace WeightingSoftware
{
	// Token: 0x02000010 RID: 16
	[DesignerCategory("")]
	[Designer("")]
	public class RibbonLogoHelper : Component
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600013E RID: 318 RVA: 0x000212C8 File Offset: 0x0001F4C8
		// (set) Token: 0x0600013F RID: 319 RVA: 0x000212D0 File Offset: 0x0001F4D0
		public RibbonControl RibbonControl
		{
			get
			{
				return this._RibbonControl;
			}
			set
			{
				if (value == this._RibbonControl)
				{
					return;
				}
				RibbonControl ribbonControl = this._RibbonControl;
				this._RibbonControl = value;
				this.OnRibbonChanged(ribbonControl, this._RibbonControl);
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00021302 File Offset: 0x0001F502
		private void OnRibbonChanged(RibbonControl prevValue, RibbonControl ribbonControl)
		{
			if (prevValue != null)
			{
				prevValue.Paint -= this.ribbonControl_Paint;
			}
			if (ribbonControl != null)
			{
				ribbonControl.Paint += this.ribbonControl_Paint;
				ribbonControl.Invalidate();
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00021334 File Offset: 0x0001F534
		private void ribbonControl_Paint(object sender, PaintEventArgs e)
		{
			this.DrawRibbonLogo(e.Graphics);
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00021342 File Offset: 0x0001F542
		// (set) Token: 0x06000143 RID: 323 RVA: 0x0002134A File Offset: 0x0001F54A
		public Image Image
		{
			get
			{
				return this._Image;
			}
			set
			{
				if (value == this._Image)
				{
					return;
				}
				this._Image = value;
				this.OnImageChanged();
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00021363 File Offset: 0x0001F563
		private void OnImageChanged()
		{
			if (this.RibbonControl != null)
			{
				this.RibbonControl.Invalidate();
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00021378 File Offset: 0x0001F578
		private void DrawRibbonLogo(Graphics graphics)
		{
			if (this.Image == null)
			{
				return;
			}
			RibbonViewInfo viewInfo = this.RibbonControl.ViewInfo;
			if (viewInfo == null)
			{
				return;
			}
			RibbonPanelViewInfo panel = viewInfo.Panel;
			if (panel == null)
			{
				return;
			}
			Rectangle bounds = panel.Bounds;
			int x = bounds.X;
			RibbonPageGroupViewInfoCollection groups = panel.Groups;
			if (groups == null)
			{
				return;
			}
			if (groups.Count > 0)
			{
				RibbonPageGroupViewInfoCollection ribbonPageGroupViewInfoCollection = groups;
				int right = ribbonPageGroupViewInfoCollection[ribbonPageGroupViewInfoCollection.Count - 1].Bounds.Right;
			}
			int num = this.Image.Width;
			int num2 = this.Image.Height;
			if (this.Image.Height > 40)
			{
				num2 = 40;
				num = (int)(40.0 / (double)this.Image.Height * (double)this.Image.Width);
			}
			int num3 = (bounds.Height - num2) / 2;
			bounds.X = bounds.Width - num - 5;
			bounds.Width = num;
			bounds.Y += num3;
			bounds.Height = num2;
			graphics.DrawImage(this.Image, bounds.Location.X, bounds.Location.Y, bounds.Width, bounds.Height);
		}

		// Token: 0x040002A2 RID: 674
		private Image _Image;

		// Token: 0x040002A3 RID: 675
		private RibbonControl _RibbonControl;
	}
}
