using System;
using System.Net.Sockets;
using System.Threading;

namespace Sharp7
{
	// Token: 0x02000003 RID: 3
	internal class MsgSocket
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002084 File Offset: 0x00000284
		~MsgSocket()
		{
			this.Close();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020B0 File Offset: 0x000002B0
		public void Close()
		{
			if (this.TCPSocket != null)
			{
				this.TCPSocket.Dispose();
				this.TCPSocket = null;
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020CC File Offset: 0x000002CC
		private void CreateSocket()
		{
			this.TCPSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			this.TCPSocket.NoDelay = true;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020E8 File Offset: 0x000002E8
		private void TCPPing(string Host, int Port)
		{
			this.LastError = 0;
			Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			try
			{
				if (!socket.BeginConnect(Host, Port, null, null).AsyncWaitHandle.WaitOne(this._ConnectTimeout, true))
				{
					this.LastError = 3;
				}
			}
			catch
			{
				this.LastError = 3;
			}
			socket.Close();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000214C File Offset: 0x0000034C
		public int Connect(string Host, int Port)
		{
			this.LastError = 0;
			if (!this.Connected)
			{
				this.TCPPing(Host, Port);
				if (this.LastError == 0)
				{
					try
					{
						this.CreateSocket();
						this.TCPSocket.Connect(Host, Port);
					}
					catch
					{
						this.LastError = 3;
					}
				}
			}
			return this.LastError;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021B0 File Offset: 0x000003B0
		private int WaitForData(int Size, int Timeout)
		{
			bool flag = false;
			int tickCount = Environment.TickCount;
			this.LastError = 0;
			try
			{
				int available = this.TCPSocket.Available;
				while (available < Size && !flag)
				{
					Thread.Sleep(2);
					available = this.TCPSocket.Available;
					flag = (Environment.TickCount - tickCount > Timeout);
					if (flag && available > 0)
					{
						try
						{
							byte[] buffer = new byte[available];
							this.TCPSocket.Receive(buffer, 0, available, SocketFlags.None);
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
				this.LastError = 5;
			}
			if (flag)
			{
				this.LastError = 5;
			}
			return this.LastError;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000225C File Offset: 0x0000045C
		public int Receive(byte[] Buffer, int Start, int Size)
		{
			int num = 0;
			this.LastError = this.WaitForData(Size, this._ReadTimeout);
			if (this.LastError == 0)
			{
				try
				{
					num = this.TCPSocket.Receive(Buffer, Start, Size, SocketFlags.None);
				}
				catch
				{
					this.LastError = 5;
				}
				if (num == 0)
				{
					this.LastError = 5;
					this.Close();
				}
			}
			return this.LastError;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022C8 File Offset: 0x000004C8
		public int Send(byte[] Buffer, int Size)
		{
			this.LastError = 0;
			try
			{
				this.TCPSocket.Send(Buffer, Size, SocketFlags.None);
			}
			catch
			{
				this.LastError = 7;
				this.Close();
			}
			return this.LastError;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002314 File Offset: 0x00000514
		public bool Connected
		{
			get
			{
				return this.TCPSocket != null && this.TCPSocket.Connected;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000232B File Offset: 0x0000052B
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002333 File Offset: 0x00000533
		public int ReadTimeout
		{
			get
			{
				return this._ReadTimeout;
			}
			set
			{
				this._ReadTimeout = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000E RID: 14 RVA: 0x0000233C File Offset: 0x0000053C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002344 File Offset: 0x00000544
		public int WriteTimeout
		{
			get
			{
				return this._WriteTimeout;
			}
			set
			{
				this._WriteTimeout = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000234D File Offset: 0x0000054D
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002355 File Offset: 0x00000555
		public int ConnectTimeout
		{
			get
			{
				return this._ConnectTimeout;
			}
			set
			{
				this._ConnectTimeout = value;
			}
		}

		// Token: 0x04000002 RID: 2
		private Socket TCPSocket;

		// Token: 0x04000003 RID: 3
		private int _ReadTimeout = 2000;

		// Token: 0x04000004 RID: 4
		private int _WriteTimeout = 2000;

		// Token: 0x04000005 RID: 5
		private int _ConnectTimeout = 1000;

		// Token: 0x04000006 RID: 6
		public int LastError;
	}
}
