using System;

namespace WeightingSoftware
{
	// Token: 0x02000011 RID: 17
	public class WeightAdd
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000214C0 File Offset: 0x0001F6C0
		// (set) Token: 0x06000148 RID: 328 RVA: 0x000214C8 File Offset: 0x0001F6C8
		public DateTime Dt
		{
			get
			{
				return this.dt;
			}
			set
			{
				this.dt = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000149 RID: 329 RVA: 0x000214D1 File Offset: 0x0001F6D1
		// (set) Token: 0x0600014A RID: 330 RVA: 0x000214D9 File Offset: 0x0001F6D9
		public string WorkName
		{
			get
			{
				return this.workName;
			}
			set
			{
				this.workName = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600014B RID: 331 RVA: 0x000214E2 File Offset: 0x0001F6E2
		// (set) Token: 0x0600014C RID: 332 RVA: 0x000214EA File Offset: 0x0001F6EA
		public string CraneName
		{
			get
			{
				return this.craneName;
			}
			set
			{
				this.craneName = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600014D RID: 333 RVA: 0x000214F3 File Offset: 0x0001F6F3
		// (set) Token: 0x0600014E RID: 334 RVA: 0x000214FB File Offset: 0x0001F6FB
		public int LuNumber
		{
			get
			{
				return this.luNumber;
			}
			set
			{
				this.luNumber = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00021504 File Offset: 0x0001F704
		// (set) Token: 0x06000150 RID: 336 RVA: 0x0002150C File Offset: 0x0001F70C
		public double Weight
		{
			get
			{
				return this.weight;
			}
			set
			{
				this.weight = value;
			}
		}

		// Token: 0x040002A4 RID: 676
		private DateTime dt;

		// Token: 0x040002A5 RID: 677
		private string workName;

		// Token: 0x040002A6 RID: 678
		private string craneName;

		// Token: 0x040002A7 RID: 679
		private int luNumber;

		// Token: 0x040002A8 RID: 680
		private double weight;
	}
}
