using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace WeightingSoftware.Properties
{
	// Token: 0x02000012 RID: 18
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x06000152 RID: 338 RVA: 0x00002050 File Offset: 0x00000250
		internal Resources()
		{
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00021515 File Offset: 0x0001F715
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (Resources.resourceMan == null)
				{
					Resources.resourceMan = new ResourceManager("WeightingSoftware.Properties.Resources", typeof(Resources).Assembly);
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00021541 File Offset: 0x0001F741
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00021548 File Offset: 0x0001F748
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00021550 File Offset: 0x0001F750
		internal static Bitmap logo
		{
			get
			{
				return (Bitmap)Resources.ResourceManager.GetObject("logo", Resources.resourceCulture);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0002156B File Offset: 0x0001F76B
		internal static Bitmap 测试模型
		{
			get
			{
				return (Bitmap)Resources.ResourceManager.GetObject("测试模型", Resources.resourceCulture);
			}
		}

		// Token: 0x040002A9 RID: 681
		private static ResourceManager resourceMan;

		// Token: 0x040002AA RID: 682
		private static CultureInfo resourceCulture;
	}
}
