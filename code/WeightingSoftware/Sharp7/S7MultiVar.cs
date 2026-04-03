using System;
using System.Runtime.InteropServices;

namespace Sharp7
{
	// Token: 0x02000006 RID: 6
	public class S7MultiVar
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00002DA0 File Offset: 0x00000FA0
		private bool AdjustWordLength(int Area, ref int WordLen, ref int Amount, ref int Start)
		{
			int num = S7.DataSizeByte(WordLen);
			if (num == 0)
			{
				return false;
			}
			if (Area == 28)
			{
				WordLen = 28;
			}
			if (Area == 29)
			{
				WordLen = 29;
			}
			if (WordLen == 1)
			{
				Amount = 1;
			}
			else if (WordLen != 28 && WordLen != 29)
			{
				Amount *= num;
				Start *= 8;
				WordLen = 2;
			}
			return true;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002DF4 File Offset: 0x00000FF4
		public S7MultiVar(S7Client Client)
		{
			this.FClient = Client;
			for (int i = 0; i < S7Client.MaxVars; i++)
			{
				this.Results[i] = 12582912;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002E5C File Offset: 0x0000105C
		~S7MultiVar()
		{
			this.Clear();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002E88 File Offset: 0x00001088
		public bool Add<T>(S7Consts.S7Tag Tag, ref T[] Buffer, int Offset)
		{
			return this.Add<T>(Tag.Area, Tag.WordLen, Tag.DBNumber, Tag.Start, Tag.Elements, ref Buffer, Offset);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002EB0 File Offset: 0x000010B0
		public bool Add<T>(S7Consts.S7Tag Tag, ref T[] Buffer)
		{
			return this.Add<T>(Tag.Area, Tag.WordLen, Tag.DBNumber, Tag.Start, Tag.Elements, ref Buffer);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002ED7 File Offset: 0x000010D7
		public bool Add<T>(int Area, int WordLen, int DBNumber, int Start, int Amount, ref T[] Buffer)
		{
			return this.Add<T>(Area, WordLen, DBNumber, Start, Amount, ref Buffer, 0);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002EEC File Offset: 0x000010EC
		public bool Add<T>(int Area, int WordLen, int DBNumber, int Start, int Amount, ref T[] Buffer, int Offset)
		{
			if (this.Count >= S7Client.MaxVars)
			{
				return false;
			}
			if (this.AdjustWordLength(Area, ref WordLen, ref Amount, ref Start))
			{
				this.Items[this.Count].Area = Area;
				this.Items[this.Count].WordLen = WordLen;
				this.Items[this.Count].Result = 12582912;
				this.Items[this.Count].DBNumber = DBNumber;
				this.Items[this.Count].Start = Start;
				this.Items[this.Count].Amount = Amount;
				GCHandle gchandle = GCHandle.Alloc(Buffer, GCHandleType.Pinned);
				if (IntPtr.Size == 4)
				{
					this.Items[this.Count].pData = (IntPtr)(gchandle.AddrOfPinnedObject().ToInt32() + Offset * Marshal.SizeOf(typeof(T)));
				}
				else
				{
					this.Items[this.Count].pData = (IntPtr)(gchandle.AddrOfPinnedObject().ToInt64() + (long)(Offset * Marshal.SizeOf(typeof(T))));
				}
				this.Handles[this.Count] = gchandle;
				this.Count++;
				return true;
			}
			return false;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003060 File Offset: 0x00001260
		public int Read()
		{
			int result = 36700160;
			try
			{
				if (this.Count > 0)
				{
					int num = this.FClient.ReadMultiVars(this.Items, this.Count);
					if (num == 0)
					{
						for (int i = 0; i < S7Client.MaxVars; i++)
						{
							this.Results[i] = this.Items[i].Result;
						}
					}
					result = num;
				}
				else
				{
					result = 36700160;
				}
			}
			finally
			{
				this.Clear();
			}
			return result;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000030E4 File Offset: 0x000012E4
		public int Write()
		{
			int result = 36700160;
			try
			{
				if (this.Count > 0)
				{
					int num = this.FClient.WriteMultiVars(this.Items, this.Count);
					if (num == 0)
					{
						for (int i = 0; i < S7Client.MaxVars; i++)
						{
							this.Results[i] = this.Items[i].Result;
						}
					}
					result = num;
				}
				else
				{
					result = 36700160;
				}
			}
			finally
			{
				this.Clear();
			}
			return result;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003168 File Offset: 0x00001368
		public void Clear()
		{
			for (int i = 0; i < this.Count; i++)
			{
				GCHandle[] handles = this.Handles;
				this.Handles[i].Free();
			}
			this.Count = 0;
		}

		// Token: 0x0400005B RID: 91
		private S7Client FClient;

		// Token: 0x0400005C RID: 92
		private GCHandle[] Handles = new GCHandle[S7Client.MaxVars];

		// Token: 0x0400005D RID: 93
		private int Count;

		// Token: 0x0400005E RID: 94
		private S7Client.S7DataItem[] Items = new S7Client.S7DataItem[S7Client.MaxVars];

		// Token: 0x0400005F RID: 95
		public int[] Results = new int[S7Client.MaxVars];
	}
}
