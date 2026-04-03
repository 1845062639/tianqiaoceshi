using System;
using System.Runtime.InteropServices;

namespace Sharp7
{
    // Token: 0x02000007 RID: 7
    public class S7Client
    {
        // Token: 0x06000053 RID: 83 RVA: 0x000031AC File Offset: 0x000013AC
        private void CreateSocket()
        {
            try
            {
                this.Socket = new MsgSocket();
                this.Socket.ConnectTimeout = this._ConnTimeout;
                this.Socket.ReadTimeout = this._RecvTimeout;
                this.Socket.WriteTimeout = this._SendTimeout;
            }
            catch
            {
            }
        }

        // Token: 0x06000054 RID: 84 RVA: 0x0000320C File Offset: 0x0000140C
        private int TCPConnect()
        {
            if (this._LastError == 0)
            {
                try
                {
                    this._LastError = this.Socket.Connect(this.IPAddress, this._PLCPort);
                }
                catch
                {
                    this._LastError = 3;
                }
            }
            return this._LastError;
        }

        // Token: 0x06000055 RID: 85 RVA: 0x00003260 File Offset: 0x00001460
        private void RecvPacket(byte[] Buffer, int Start, int Size)
        {
            if (this.Connected)
            {
                this._LastError = this.Socket.Receive(Buffer, Start, Size);
                return;
            }
            this._LastError = 9;
        }

        // Token: 0x06000056 RID: 86 RVA: 0x00003287 File Offset: 0x00001487
        private void SendPacket(byte[] Buffer, int Len)
        {
            this._LastError = this.Socket.Send(Buffer, Len);
        }

        // Token: 0x06000057 RID: 87 RVA: 0x0000329C File Offset: 0x0000149C
        private void SendPacket(byte[] Buffer)
        {
            if (this.Connected)
            {
                this.SendPacket(Buffer, Buffer.Length);
                return;
            }
            this._LastError = 9;
        }

        // Token: 0x06000058 RID: 88 RVA: 0x000032BC File Offset: 0x000014BC
        private int RecvIsoPacket()
        {
            bool flag = false;
            int num = 0;
            while (this._LastError == 0 && !flag)
            {
                this.RecvPacket(this.PDU, 0, 4);
                if (this._LastError == 0)
                {
                    num = (int)S7.GetWordAt(this.PDU, 2);
                    if (num == S7Client.IsoHSize)
                    {
                        this.RecvPacket(this.PDU, 4, 3);
                    }
                    else if (num > this._PduSizeRequested + S7Client.IsoHSize || num < S7Client.MinPduSize)
                    {
                        this._LastError = 196608;
                    }
                    else
                    {
                        flag = true;
                    }
                }
            }
            if (this._LastError == 0)
            {
                this.RecvPacket(this.PDU, 4, 3);
                this.LastPDUType = this.PDU[5];
                this.RecvPacket(this.PDU, 7, num - S7Client.IsoHSize);
            }
            if (this._LastError == 0)
            {
                return num;
            }
            return 0;
        }

        // Token: 0x06000059 RID: 89 RVA: 0x00003380 File Offset: 0x00001580
        private int ISOConnect()
        {
            this.ISO_CR[16] = this.LocalTSAP_HI;
            this.ISO_CR[17] = this.LocalTSAP_LO;
            this.ISO_CR[20] = this.RemoteTSAP_HI;
            this.ISO_CR[21] = this.RemoteTSAP_LO;
            this.SendPacket(this.ISO_CR);
            if (this._LastError == 0)
            {
                int num = this.RecvIsoPacket();
                if (this._LastError == 0)
                {
                    if (num == 22)
                    {
                        if (this.LastPDUType != 208)
                        {
                            this._LastError = 65536;
                        }
                    }
                    else
                    {
                        this._LastError = 196608;
                    }
                }
            }
            return this._LastError;
        }

        // Token: 0x0600005A RID: 90 RVA: 0x0000341C File Offset: 0x0000161C
        private int NegotiatePduLength()
        {
            S7.SetWordAt(this.S7_PN, 23, (ushort)this._PduSizeRequested);
            this.SendPacket(this.S7_PN);
            if (this._LastError == 0)
            {
                int num = this.RecvIsoPacket();
                if (this._LastError == 0)
                {
                    if (num == 27 && this.PDU[17] == 0 && this.PDU[18] == 0)
                    {
                        this._PDULength = (int)S7.GetWordAt(this.PDU, 25);
                        if (this._PDULength <= 0)
                        {
                            this._LastError = 1048576;
                        }
                    }
                    else
                    {
                        this._LastError = 1048576;
                    }
                }
            }
            return this._LastError;
        }

        // Token: 0x0600005B RID: 91 RVA: 0x000034B8 File Offset: 0x000016B8
        private int CpuError(ushort Error)
        {
            if (Error <= 34048)
            {
                if (Error <= 10)
                {
                    if (Error == 0)
                    {
                        return 0;
                    }
                    switch (Error)
                    {
                        case 5:
                            return 9437184;

                        case 6:
                            return 10485760;

                        case 7:
                            return 11534336;

                        case 8:
                        case 9:
                            return 36700160;

                        case 10:
                            break;

                        default:
                            return 36700160;
                    }
                }
                else
                {
                    if (Error == 33028)
                    {
                        return 20971520;
                    }
                    if (Error != 34048)
                    {
                        return 36700160;
                    }
                    return 7340032;
                }
            }
            else if (Error <= 53825)
            {
                if (Error != 53769)
                {
                    if (Error != 53825)
                    {
                        return 36700160;
                    }
                    return 30408704;
                }
            }
            else
            {
                switch (Error)
                {
                    case 54786:
                        return 31457280;

                    case 54787:
                        return 36700160;

                    case 54788:
                    case 54789:
                        return 32505856;

                    default:
                        if (Error != 56321)
                        {
                            return 36700160;
                        }
                        return 13631488;
                }
            }
            return 12582912;
        }

        // Token: 0x0600005C RID: 92 RVA: 0x00003590 File Offset: 0x00001790
        public S7Client()
        {
            this.CreateSocket();
        }

        // Token: 0x0600005D RID: 93 RVA: 0x000037C4 File Offset: 0x000019C4
        ~S7Client()
        {
            this.Disconnect();
        }

        // Token: 0x0600005E RID: 94 RVA: 0x000037F4 File Offset: 0x000019F4
        public int Connect()
        {
            this._LastError = 0;
            this.Time_ms = 0;
            int tickCount = Environment.TickCount;
            if (!this.Connected)
            {
                this.TCPConnect();
                if (this._LastError == 0)
                {
                    this.ISOConnect();
                    if (this._LastError == 0)
                    {
                        this._LastError = this.NegotiatePduLength();
                    }
                }
            }
            if (this._LastError != 0)
            {
                this.Disconnect();
            }
            else
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x0600005F RID: 95 RVA: 0x0000386C File Offset: 0x00001A6C
        public int ConnectTo(string Address, int Rack, int Slot)
        {
            ushort remoteTSAP = (ushort)(((int)this.ConnType << 8) + Rack * 32 + Slot);
            this.SetConnectionParams(Address, 256, remoteTSAP);
            return this.Connect();
        }

        // Token: 0x06000060 RID: 96 RVA: 0x000038A0 File Offset: 0x00001AA0
        public int SetConnectionParams(string Address, ushort LocalTSAP, ushort RemoteTSAP)
        {
            int num = (int)(LocalTSAP & ushort.MaxValue);
            int num2 = (int)(RemoteTSAP & ushort.MaxValue);
            this.IPAddress = Address;
            this.LocalTSAP_HI = (byte)(num >> 8);
            this.LocalTSAP_LO = (byte)(num & 255);
            this.RemoteTSAP_HI = (byte)(num2 >> 8);
            this.RemoteTSAP_LO = (byte)(num2 & 255);
            return 0;
        }

        // Token: 0x06000061 RID: 97 RVA: 0x000038F5 File Offset: 0x00001AF5
        public int SetConnectionType(ushort ConnectionType)
        {
            this.ConnType = ConnectionType;
            return 0;
        }

        // Token: 0x06000062 RID: 98 RVA: 0x000038FF File Offset: 0x00001AFF
        public int Disconnect()
        {
            this.Socket.Close();
            return 0;
        }

        // Token: 0x06000063 RID: 99 RVA: 0x00003910 File Offset: 0x00001B10
        public int GetParam(int ParamNumber, ref int Value)
        {
            int result = 0;
            switch (ParamNumber)
            {
                case 2:
                    Value = this.PLCPort;
                    return result;

                case 3:
                    Value = this.ConnTimeout;
                    return result;

                case 4:
                    Value = this.SendTimeout;
                    return result;

                case 5:
                    Value = this.RecvTimeout;
                    return result;

                case 10:
                    Value = this.PduSizeRequested;
                    return result;
            }
            result = 38797312;
            return result;
        }

        // Token: 0x06000064 RID: 100 RVA: 0x00003988 File Offset: 0x00001B88
        public int SetParam(int ParamNumber, ref int Value)
        {
            int result = 0;
            switch (ParamNumber)
            {
                case 2:
                    this.PLCPort = Value;
                    return result;

                case 3:
                    this.ConnTimeout = Value;
                    return result;

                case 4:
                    this.SendTimeout = Value;
                    return result;

                case 5:
                    this.RecvTimeout = Value;
                    return result;

                case 10:
                    this.PduSizeRequested = Value;
                    return result;
            }
            result = 38797312;
            return result;
        }

        // Token: 0x06000065 RID: 101 RVA: 0x000039FE File Offset: 0x00001BFE
        public int SetAsCallBack(S7Client.S7CliCompletion Completion, IntPtr usrPtr)
        {
            return 40894464;
        }

        // Token: 0x06000066 RID: 102 RVA: 0x00003A08 File Offset: 0x00001C08
        public int ReadArea(int Area, int DBNumber, int Start, int Amount, int WordLen, byte[] Buffer)
        {
            int num = 0;
            return this.ReadArea(Area, DBNumber, Start, Amount, WordLen, Buffer, ref num);
        }

        // Token: 0x06000067 RID: 103 RVA: 0x00003A28 File Offset: 0x00001C28
        public int ReadArea(int Area, int DBNumber, int Start, int Amount, int WordLen, byte[] Buffer, ref int BytesRead)
        {
            int num = 0;
            this._LastError = 0;
            this.Time_ms = 0;
            int tickCount = Environment.TickCount;
            if (Area == 28)
            {
                WordLen = 28;
            }
            if (Area == 29)
            {
                WordLen = 29;
            }
            int num2 = S7.DataSizeByte(WordLen);
            if (num2 == 0)
            {
                return 5242880;
            }
            if (WordLen == 1)
            {
                Amount = 1;
            }
            else if (WordLen != 28 && WordLen != 29)
            {
                Amount *= num2;
                num2 = 1;
                WordLen = 2;
            }
            int num3 = (this._PDULength - 18) / num2;
            int num4 = Amount;
            while (num4 > 0 && this._LastError == 0)
            {
                int num5 = num4;
                if (num5 > num3)
                {
                    num5 = num3;
                }
                int num6 = num5 * num2;
                Array.Copy(this.S7_RW, 0, this.PDU, 0, S7Client.Size_RD);
                this.PDU[27] = (byte)Area;
                if (Area == 132)
                {
                    S7.SetWordAt(this.PDU, 25, (ushort)DBNumber);
                }
                int num7;
                if (WordLen == 1 || WordLen == 28 || WordLen == 29)
                {
                    num7 = Start;
                    this.PDU[22] = (byte)WordLen;
                }
                else
                {
                    num7 = Start << 3;
                }
                S7.SetWordAt(this.PDU, 23, (ushort)num5);
                this.PDU[30] = (byte)(num7 & 255);
                num7 >>= 8;
                this.PDU[29] = (byte)(num7 & 255);
                num7 >>= 8;
                this.PDU[28] = (byte)(num7 & 255);
                this.SendPacket(this.PDU, S7Client.Size_RD);
                if (this._LastError == 0)
                {
                    int num8 = this.RecvIsoPacket();
                    if (this._LastError == 0)
                    {
                        if (num8 < 25)
                        {
                            this._LastError = 262144;
                        }
                        else if (this.PDU[21] != 255)
                        {
                            this._LastError = this.CpuError((ushort)this.PDU[21]);
                        }
                        else
                        {
                            Array.Copy(this.PDU, 25, Buffer, num, num6);
                            num += num6;
                        }
                    }
                }
                num4 -= num5;
                Start += num5 * num2;
            }
            if (this._LastError == 0)
            {
                BytesRead = num;
                this.Time_ms = Environment.TickCount - tickCount;
            }
            else
            {
                BytesRead = 0;
            }
            return this._LastError;
        }

        // Token: 0x06000068 RID: 104 RVA: 0x00003C24 File Offset: 0x00001E24
        public int WriteArea(int Area, int DBNumber, int Start, int Amount, int WordLen, byte[] Buffer)
        {
            int num = 0;
            return this.WriteArea(Area, DBNumber, Start, Amount, WordLen, Buffer, ref num);
        }

        // Token: 0x06000069 RID: 105 RVA: 0x00003C44 File Offset: 0x00001E44
        public int WriteArea(int Area, int DBNumber, int Start, int Amount, int WordLen, byte[] Buffer, ref int BytesWritten)
        {
            int num = 0;
            this._LastError = 0;
            this.Time_ms = 0;
            int tickCount = Environment.TickCount;
            if (Area == 28)
            {
                WordLen = 28;
            }
            if (Area == 29)
            {
                WordLen = 29;
            }
            int num2 = S7.DataSizeByte(WordLen);
            if (num2 == 0)
            {
                return 5242880;
            }
            if (WordLen == 1)
            {
                Amount = 1;
            }
            else if (WordLen != 28 && WordLen != 29)
            {
                Amount *= num2;
                num2 = 1;
                WordLen = 2;
            }
            int num3 = (this._PDULength - 35) / num2;
            int num4 = Amount;
            while (num4 > 0 && this._LastError == 0)
            {
                int num5 = num4;
                if (num5 > num3)
                {
                    num5 = num3;
                }
                if (num5 <= 0)
                {
                    break;
                }
                int num6 = num5 * num2;
                int num7 = S7Client.Size_WR + num6;
                Array.Copy(this.S7_RW, 0, this.PDU, 0, S7Client.Size_WR);
                S7.SetWordAt(this.PDU, 2, (ushort)num7);
                int num8 = num6 + 4;
                S7.SetWordAt(this.PDU, 15, (ushort)num8);
                this.PDU[17] = 5;
                this.PDU[27] = (byte)Area;
                if (Area == 132)
                {
                    S7.SetWordAt(this.PDU, 25, (ushort)DBNumber);
                }
                int num9;
                if (WordLen == 1 || WordLen == 28 || WordLen == 29)
                {
                    num9 = Start;
                    num8 = num6;
                    this.PDU[22] = (byte)WordLen;
                }
                else
                {
                    num9 = Start << 3;
                    num8 = num6 << 3;
                }
                S7.SetWordAt(this.PDU, 23, (ushort)num5);
                this.PDU[30] = (byte)(num9 & 255);
                num9 >>= 8;
                this.PDU[29] = (byte)(num9 & 255);
                num9 >>= 8;
                this.PDU[28] = (byte)(num9 & 255);
                if (WordLen != 1)
                {
                    if (WordLen != 28 && WordLen != 29)
                    {
                        this.PDU[32] = 4;
                    }
                    else
                    {
                        this.PDU[32] = 9;
                    }
                }
                else
                {
                    this.PDU[32] = 3;
                }
                S7.SetWordAt(this.PDU, 33, (ushort)num8);
                Array.Copy(Buffer, num, this.PDU, 35, num6);
                this.SendPacket(this.PDU, num7);
                if (this._LastError == 0)
                {
                    num8 = this.RecvIsoPacket();
                    if (this._LastError == 0)
                    {
                        if (num8 == 22)
                        {
                            if (this.PDU[21] != 255)
                            {
                                this._LastError = this.CpuError((ushort)this.PDU[21]);
                            }
                        }
                        else
                        {
                            this._LastError = 196608;
                        }
                    }
                }
                num += num6;
                num4 -= num5;
                Start += num5 * num2;
            }
            if (this._LastError == 0)
            {
                BytesWritten = num;
                this.Time_ms = Environment.TickCount - tickCount;
            }
            else
            {
                BytesWritten = 0;
            }
            return this._LastError;
        }

        // Token: 0x0600006A RID: 106 RVA: 0x00003ECC File Offset: 0x000020CC
        public int ReadMultiVars(S7Client.S7DataItem[] Items, int ItemsCount)
        {
            byte[] array = new byte[12];
            byte[] array2 = new byte[1024];
            this._LastError = 0;
            this.Time_ms = 0;
            int tickCount = Environment.TickCount;
            if (ItemsCount > S7Client.MaxVars)
            {
                return 4194304;
            }
            Array.Copy(this.S7_MRD_HEADER, 0, this.PDU, 0, this.S7_MRD_HEADER.Length);
            S7.SetWordAt(this.PDU, 13, (ushort)(ItemsCount * array.Length + 2));
            this.PDU[18] = (byte)ItemsCount;
            int num = 19;
            for (int i = 0; i < ItemsCount; i++)
            {
                Array.Copy(this.S7_MRD_ITEM, array, array.Length);
                array[3] = (byte)Items[i].WordLen;
                S7.SetWordAt(array, 4, (ushort)Items[i].Amount);
                if (Items[i].Area == 132)
                {
                    S7.SetWordAt(array, 6, (ushort)Items[i].DBNumber);
                }
                array[8] = (byte)Items[i].Area;
                int num2 = Items[i].Start;
                array[11] = (byte)(num2 & 255);
                num2 >>= 8;
                array[10] = (byte)(num2 & 255);
                num2 >>= 8;
                array[9] = (byte)(num2 & 255);
                Array.Copy(array, 0, this.PDU, num, array.Length);
                num += array.Length;
            }
            if (num > this._PDULength)
            {
                return 7340032;
            }
            S7.SetWordAt(this.PDU, 2, (ushort)num);
            this.SendPacket(this.PDU, num);
            if (this._LastError != 0)
            {
                return this._LastError;
            }
            int num3 = this.RecvIsoPacket();
            if (this._LastError != 0)
            {
                return this._LastError;
            }
            if (num3 < 22)
            {
                this._LastError = 196608;
                return this._LastError;
            }
            this._LastError = this.CpuError(S7.GetWordAt(this.PDU, 17));
            if (this._LastError != 0)
            {
                return this._LastError;
            }
            int byteAt = (int)S7.GetByteAt(this.PDU, 20);
            if (byteAt != ItemsCount || byteAt > S7Client.MaxVars)
            {
                this._LastError = 8388608;
                return this._LastError;
            }
            num = 21;
            for (int j = 0; j < ItemsCount; j++)
            {
                Array.Copy(this.PDU, num, array2, 0, num3 - num);
                if (array2[0] == 255)
                {
                    int num4 = (int)S7.GetWordAt(array2, 2);
                    if (array2[1] != 9 && array2[1] != 7 && array2[1] != 3)
                    {
                        num4 >>= 3;
                    }
                    Marshal.Copy(array2, 4, Items[j].pData, num4);
                    Items[j].Result = 0;
                    if (num4 % 2 != 0)
                    {
                        num4++;
                    }
                    num = num + 4 + num4;
                }
                else
                {
                    Items[j].Result = this.CpuError((ushort)array2[0]);
                    num += 4;
                }
            }
            this.Time_ms = Environment.TickCount - tickCount;
            return this._LastError;
        }

        // Token: 0x0600006B RID: 107 RVA: 0x000041A8 File Offset: 0x000023A8
        public int WriteMultiVars(S7Client.S7DataItem[] Items, int ItemsCount)
        {
            byte[] array = new byte[this.S7_MWR_PARAM.Length];
            byte[] array2 = new byte[1024];
            this._LastError = 0;
            this.Time_ms = 0;
            int tickCount = Environment.TickCount;
            if (ItemsCount > S7Client.MaxVars)
            {
                return 4194304;
            }
            Array.Copy(this.S7_MWR_HEADER, 0, this.PDU, 0, this.S7_MWR_HEADER.Length);
            int num = ItemsCount * this.S7_MWR_PARAM.Length + 2;
            S7.SetWordAt(this.PDU, 13, (ushort)num);
            this.PDU[18] = (byte)ItemsCount;
            int num2 = this.S7_MWR_HEADER.Length;
            for (int i = 0; i < ItemsCount; i++)
            {
                Array.Copy(this.S7_MWR_PARAM, 0, array, 0, this.S7_MWR_PARAM.Length);
                array[3] = (byte)Items[i].WordLen;
                array[8] = (byte)Items[i].Area;
                S7.SetWordAt(array, 4, (ushort)Items[i].Amount);
                S7.SetWordAt(array, 6, (ushort)Items[i].DBNumber);
                int num3 = Items[i].Start;
                array[11] = (byte)(num3 & 255);
                num3 >>= 8;
                array[10] = (byte)(num3 & 255);
                num3 >>= 8;
                array[9] = (byte)(num3 & 255);
                Array.Copy(array, 0, this.PDU, num2, array.Length);
                num2 += this.S7_MWR_PARAM.Length;
            }
            int num4 = 0;
            for (int j = 0; j < ItemsCount; j++)
            {
                array2[0] = 0;
                int wordLen = Items[j].WordLen;
                if (wordLen != 1)
                {
                    if (wordLen != 28 && wordLen != 29)
                    {
                        array2[1] = 4;
                    }
                    else
                    {
                        array2[1] = 9;
                    }
                }
                else
                {
                    array2[1] = 3;
                }
                int num5;
                if (Items[j].WordLen == 29 || Items[j].WordLen == 28)
                {
                    num5 = Items[j].Amount * 2;
                }
                else
                {
                    num5 = Items[j].Amount;
                }
                if (array2[1] != 9 && array2[1] != 3)
                {
                    S7.SetWordAt(array2, 2, (ushort)(num5 * 8));
                }
                else
                {
                    S7.SetWordAt(array2, 2, (ushort)num5);
                }
                Marshal.Copy(Items[j].pData, array2, 4, num5);
                if (num5 % 2 != 0)
                {
                    array2[num5 + 4] = 0;
                    num5++;
                }
                Array.Copy(array2, 0, this.PDU, num2, num5 + 4);
                num2 = num2 + num5 + 4;
                num4 = num4 + num5 + 4;
            }
            if (num2 > this._PDULength)
            {
                return 7340032;
            }
            S7.SetWordAt(this.PDU, 2, (ushort)num2);
            S7.SetWordAt(this.PDU, 15, (ushort)num4);
            this.SendPacket(this.PDU, num2);
            this.RecvIsoPacket();
            if (this._LastError == 0)
            {
                this._LastError = this.CpuError(S7.GetWordAt(this.PDU, 17));
                if (this._LastError != 0)
                {
                    return this._LastError;
                }
                int byteAt = (int)S7.GetByteAt(this.PDU, 20);
                if (byteAt != ItemsCount || byteAt > S7Client.MaxVars)
                {
                    this._LastError = 8388608;
                    return this._LastError;
                }
                for (int k = 0; k < ItemsCount; k++)
                {
                    if (this.PDU[k + 21] == 255)
                    {
                        Items[k].Result = 0;
                    }
                    else
                    {
                        Items[k].Result = this.CpuError((ushort)this.PDU[k + 21]);
                    }
                }
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x0600006C RID: 108 RVA: 0x00004526 File Offset: 0x00002726
        public int DBRead(int DBNumber, int Start, int Size, byte[] Buffer)
        {
            return this.ReadArea(132, DBNumber, Start, Size, 2, Buffer);
        }

        // Token: 0x0600006D RID: 109 RVA: 0x00004539 File Offset: 0x00002739
        public int DBWrite(int DBNumber, int Start, int Size, byte[] Buffer)
        {
            return this.WriteArea(132, DBNumber, Start, Size, 2, Buffer);
        }

        // Token: 0x0600006E RID: 110 RVA: 0x0000454C File Offset: 0x0000274C
        public int MBRead(int Start, int Size, byte[] Buffer)
        {
            return this.ReadArea(131, 0, Start, Size, 2, Buffer);
        }

        // Token: 0x0600006F RID: 111 RVA: 0x0000455E File Offset: 0x0000275E
        public int MBWrite(int Start, int Size, byte[] Buffer)
        {
            return this.WriteArea(131, 0, Start, Size, 2, Buffer);
        }

        // Token: 0x06000070 RID: 112 RVA: 0x00004570 File Offset: 0x00002770
        public int EBRead(int Start, int Size, byte[] Buffer)
        {
            return this.ReadArea(129, 0, Start, Size, 2, Buffer);
        }

        // Token: 0x06000071 RID: 113 RVA: 0x00004582 File Offset: 0x00002782
        public int EBWrite(int Start, int Size, byte[] Buffer)
        {
            return this.WriteArea(129, 0, Start, Size, 2, Buffer);
        }

        // Token: 0x06000072 RID: 114 RVA: 0x00004594 File Offset: 0x00002794
        public int ABRead(int Start, int Size, byte[] Buffer)
        {
            return this.ReadArea(130, 0, Start, Size, 2, Buffer);
        }

        // Token: 0x06000073 RID: 115 RVA: 0x000045A6 File Offset: 0x000027A6
        public int ABWrite(int Start, int Size, byte[] Buffer)
        {
            return this.WriteArea(130, 0, Start, Size, 2, Buffer);
        }

        // Token: 0x06000074 RID: 116 RVA: 0x000045B8 File Offset: 0x000027B8
        public int TMRead(int Start, int Amount, ushort[] Buffer)
        {
            byte[] array = new byte[Amount * 2];
            int num = this.ReadArea(29, 0, Start, Amount, 29, array);
            if (num == 0)
            {
                for (int i = 0; i < Amount; i++)
                {
                    Buffer[i] = (ushort)(((int)array[i * 2 + 1] << 8) + (int)array[i * 2]);
                }
            }
            return num;
        }

        // Token: 0x06000075 RID: 117 RVA: 0x00004600 File Offset: 0x00002800
        public int TMWrite(int Start, int Amount, ushort[] Buffer)
        {
            byte[] array = new byte[Amount * 2];
            for (int i = 0; i < Amount; i++)
            {
                array[i * 2 + 1] = (byte)((Buffer[i] & 65280) >> 8);
                array[i * 2] = (byte)(Buffer[i] & 255);
            }
            return this.WriteArea(29, 0, Start, Amount, 29, array);
        }

        // Token: 0x06000076 RID: 118 RVA: 0x00004654 File Offset: 0x00002854
        public int CTRead(int Start, int Amount, ushort[] Buffer)
        {
            byte[] array = new byte[Amount * 2];
            int num = this.ReadArea(28, 0, Start, Amount, 28, array);
            if (num == 0)
            {
                for (int i = 0; i < Amount; i++)
                {
                    Buffer[i] = (ushort)(((int)array[i * 2 + 1] << 8) + (int)array[i * 2]);
                }
            }
            return num;
        }

        // Token: 0x06000077 RID: 119 RVA: 0x0000469C File Offset: 0x0000289C
        public int CTWrite(int Start, int Amount, ushort[] Buffer)
        {
            byte[] array = new byte[Amount * 2];
            for (int i = 0; i < Amount; i++)
            {
                array[i * 2 + 1] = (byte)((Buffer[i] & 65280) >> 8);
                array[i * 2] = (byte)(Buffer[i] & 255);
            }
            return this.WriteArea(28, 0, Start, Amount, 28, array);
        }

        // Token: 0x06000078 RID: 120 RVA: 0x000039FE File Offset: 0x00001BFE
        public int ListBlocks(ref S7Client.S7BlocksList List)
        {
            return 40894464;
        }

        // Token: 0x06000079 RID: 121 RVA: 0x000046F0 File Offset: 0x000028F0
        private string SiemensTimestamp(long EncodedDate)
        {
            return new DateTime(1984, 1, 1).AddSeconds((double)(EncodedDate * 86400L)).ToShortDateString();
        }

        // Token: 0x0600007A RID: 122 RVA: 0x00004724 File Offset: 0x00002924
        public int GetAgBlockInfo(int BlockType, int BlockNum, ref S7Client.S7BlockInfo Info)
        {
            this._LastError = 0;
            this.Time_ms = 0;
            int tickCount = Environment.TickCount;
            this.S7_BI[30] = (byte)BlockType;
            this.S7_BI[31] = (byte)(BlockNum / 10000 + 48);
            BlockNum %= 10000;
            this.S7_BI[32] = (byte)(BlockNum / 1000 + 48);
            BlockNum %= 1000;
            this.S7_BI[33] = (byte)(BlockNum / 100 + 48);
            BlockNum %= 100;
            this.S7_BI[34] = (byte)(BlockNum / 10 + 48);
            BlockNum %= 10;
            this.S7_BI[35] = (byte)(BlockNum / 1 + 48);
            this.SendPacket(this.S7_BI);
            if (this._LastError == 0)
            {
                if (this.RecvIsoPacket() > 32)
                {
                    ushort wordAt = S7.GetWordAt(this.PDU, 27);
                    if (wordAt == 0)
                    {
                        Info.BlkFlags = (int)this.PDU[42];
                        Info.BlkLang = (int)this.PDU[43];
                        Info.BlkType = (int)this.PDU[44];
                        Info.BlkNumber = (int)S7.GetWordAt(this.PDU, 45);
                        Info.LoadSize = S7.GetDIntAt(this.PDU, 47);
                        Info.CodeDate = this.SiemensTimestamp((long)((ulong)S7.GetWordAt(this.PDU, 59)));
                        Info.IntfDate = this.SiemensTimestamp((long)((ulong)S7.GetWordAt(this.PDU, 65)));
                        Info.SBBLength = (int)S7.GetWordAt(this.PDU, 67);
                        Info.LocalData = (int)S7.GetWordAt(this.PDU, 71);
                        Info.MC7Size = (int)S7.GetWordAt(this.PDU, 73);
                        Info.Author = S7.GetCharsAt(this.PDU, 75, 8).Trim(new char[1]);
                        Info.Family = S7.GetCharsAt(this.PDU, 83, 8).Trim(new char[1]);
                        Info.Header = S7.GetCharsAt(this.PDU, 91, 8).Trim(new char[1]);
                        Info.Version = (int)this.PDU[99];
                        Info.CheckSum = (int)S7.GetWordAt(this.PDU, 101);
                    }
                    else
                    {
                        this._LastError = this.CpuError(wordAt);
                    }
                }
                else
                {
                    this._LastError = 196608;
                }
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x0600007B RID: 123 RVA: 0x000039FE File Offset: 0x00001BFE
        public int GetPgBlockInfo(ref S7Client.S7BlockInfo Info, byte[] Buffer, int Size)
        {
            return 40894464;
        }

        // Token: 0x0600007C RID: 124 RVA: 0x000039FE File Offset: 0x00001BFE
        public int ListBlocksOfType(int BlockType, ushort[] List, ref int ItemsCount)
        {
            return 40894464;
        }

        // Token: 0x0600007D RID: 125 RVA: 0x000039FE File Offset: 0x00001BFE
        public int Upload(int BlockType, int BlockNum, byte[] UsrData, ref int Size)
        {
            return 40894464;
        }

        // Token: 0x0600007E RID: 126 RVA: 0x000039FE File Offset: 0x00001BFE
        public int FullUpload(int BlockType, int BlockNum, byte[] UsrData, ref int Size)
        {
            return 40894464;
        }

        // Token: 0x0600007F RID: 127 RVA: 0x000039FE File Offset: 0x00001BFE
        public int Download(int BlockNum, byte[] UsrData, int Size)
        {
            return 40894464;
        }

        // Token: 0x06000080 RID: 128 RVA: 0x000039FE File Offset: 0x00001BFE
        public int Delete(int BlockType, int BlockNum)
        {
            return 40894464;
        }

        // Token: 0x06000081 RID: 129 RVA: 0x00004978 File Offset: 0x00002B78
        public int DBGet(int DBNumber, byte[] UsrData, ref int Size)
        {
            S7Client.S7BlockInfo s7BlockInfo = default(S7Client.S7BlockInfo);
            int tickCount = Environment.TickCount;
            this.Time_ms = 0;
            this._LastError = this.GetAgBlockInfo(65, DBNumber, ref s7BlockInfo);
            if (this._LastError == 0)
            {
                int mc7Size = s7BlockInfo.MC7Size;
                if (mc7Size <= UsrData.Length)
                {
                    Size = mc7Size;
                    this._LastError = this.DBRead(DBNumber, 0, mc7Size, UsrData);
                    if (this._LastError == 0)
                    {
                        Size = mc7Size;
                    }
                }
                else
                {
                    this._LastError = 35651584;
                }
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x06000082 RID: 130 RVA: 0x00004A08 File Offset: 0x00002C08
        public int DBFill(int DBNumber, int FillChar)
        {
            S7Client.S7BlockInfo s7BlockInfo = default(S7Client.S7BlockInfo);
            int tickCount = Environment.TickCount;
            this.Time_ms = 0;
            this._LastError = this.GetAgBlockInfo(65, DBNumber, ref s7BlockInfo);
            if (this._LastError == 0)
            {
                byte[] array = new byte[s7BlockInfo.MC7Size];
                for (int i = 0; i < s7BlockInfo.MC7Size; i++)
                {
                    array[i] = (byte)FillChar;
                }
                this._LastError = this.DBWrite(DBNumber, 0, s7BlockInfo.MC7Size, array);
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x06000083 RID: 131 RVA: 0x00004A98 File Offset: 0x00002C98
        public int GetPlcDateTime(ref DateTime DT)
        {
            this._LastError = 0;
            this.Time_ms = 0;
            int tickCount = Environment.TickCount;
            this.SendPacket(this.S7_GET_DT);
            if (this._LastError == 0)
            {
                if (this.RecvIsoPacket() > 30)
                {
                    if (S7.GetWordAt(this.PDU, 27) == 0 && this.PDU[29] == 255)
                    {
                        DT = S7.GetDateTimeAt(this.PDU, 35);
                    }
                    else
                    {
                        this._LastError = 8388608;
                    }
                }
                else
                {
                    this._LastError = 196608;
                }
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x06000084 RID: 132 RVA: 0x00004B40 File Offset: 0x00002D40
        public int SetPlcDateTime(DateTime DT)
        {
            this._LastError = 0;
            this.Time_ms = 0;
            int tickCount = Environment.TickCount;
            S7.SetDateTimeAt(this.S7_SET_DT, 31, DT);
            this.SendPacket(this.S7_SET_DT);
            if (this._LastError == 0)
            {
                if (this.RecvIsoPacket() > 30)
                {
                    if (S7.GetWordAt(this.PDU, 27) != 0)
                    {
                        this._LastError = 8388608;
                    }
                }
                else
                {
                    this._LastError = 196608;
                }
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x06000085 RID: 133 RVA: 0x00004BCF File Offset: 0x00002DCF
        public int SetPlcSystemDateTime()
        {
            return this.SetPlcDateTime(DateTime.Now);
        }

        // Token: 0x06000086 RID: 134 RVA: 0x00004BDC File Offset: 0x00002DDC
        public int GetOrderCode(ref S7Client.S7OrderCode Info)
        {
            S7Client.S7SZL s7SZL = default(S7Client.S7SZL);
            int num = 1024;
            s7SZL.Data = new byte[num];
            int tickCount = Environment.TickCount;
            this._LastError = this.ReadSZL(17, 0, ref s7SZL, ref num);
            if (this._LastError == 0)
            {
                Info.Code = S7.GetCharsAt(s7SZL.Data, 2, 20);
                Info.V1 = s7SZL.Data[num - 3];
                Info.V2 = s7SZL.Data[num - 2];
                Info.V3 = s7SZL.Data[num - 1];
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x06000087 RID: 135 RVA: 0x00004C84 File Offset: 0x00002E84
        public int GetCpuInfo(ref S7Client.S7CpuInfo Info)
        {
            S7Client.S7SZL s7SZL = default(S7Client.S7SZL);
            int num = 1024;
            s7SZL.Data = new byte[num];
            int tickCount = Environment.TickCount;
            this._LastError = this.ReadSZL(28, 0, ref s7SZL, ref num);
            if (this._LastError == 0)
            {
                Info.ModuleTypeName = S7.GetCharsAt(s7SZL.Data, 172, 32);
                Info.SerialNumber = S7.GetCharsAt(s7SZL.Data, 138, 24);
                Info.ASName = S7.GetCharsAt(s7SZL.Data, 2, 24);
                Info.Copyright = S7.GetCharsAt(s7SZL.Data, 104, 26);
                Info.ModuleName = S7.GetCharsAt(s7SZL.Data, 36, 24);
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x06000088 RID: 136 RVA: 0x00004D58 File Offset: 0x00002F58
        public int GetCpInfo(ref S7Client.S7CpInfo Info)
        {
            S7Client.S7SZL s7SZL = default(S7Client.S7SZL);
            int num = 1024;
            s7SZL.Data = new byte[num];
            int tickCount = Environment.TickCount;
            this._LastError = this.ReadSZL(305, 1, ref s7SZL, ref num);
            if (this._LastError == 0)
            {
                Info.MaxPduLength = S7.GetIntAt(this.PDU, 2);
                Info.MaxConnections = S7.GetIntAt(this.PDU, 4);
                Info.MaxMpiRate = S7.GetDIntAt(this.PDU, 6);
                Info.MaxBusRate = S7.GetDIntAt(this.PDU, 10);
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x06000089 RID: 137 RVA: 0x00004E08 File Offset: 0x00003008
        public int ReadSZL(int ID, int Index, ref S7Client.S7SZL SZL, ref int Size)
        {
            int num = 0;
            bool flag = false;
            bool flag2 = true;
            byte b = 0;
            ushort num2 = 0;
            this._LastError = 0;
            this.Time_ms = 0;
            int tickCount = Environment.TickCount;
            SZL.Header.LENTHDR = 0;
            for (; ; )
            {
                if (flag2)
                {
                    S7.SetWordAt(this.S7_SZL_FIRST, 11, num2 += 1);
                    S7.SetWordAt(this.S7_SZL_FIRST, 29, (ushort)ID);
                    S7.SetWordAt(this.S7_SZL_FIRST, 31, (ushort)Index);
                    this.SendPacket(this.S7_SZL_FIRST);
                }
                else
                {
                    S7.SetWordAt(this.S7_SZL_NEXT, 11, num2 += 1);
                    this.PDU[24] = b;
                    this.SendPacket(this.S7_SZL_NEXT);
                }
                if (this._LastError != 0)
                {
                    break;
                }
                int num3 = this.RecvIsoPacket();
                if (this._LastError == 0)
                {
                    if (flag2)
                    {
                        if (num3 > 32)
                        {
                            if (S7.GetWordAt(this.PDU, 27) == 0 && this.PDU[29] == 255)
                            {
                                int num4 = (int)(S7.GetWordAt(this.PDU, 31) - 8);
                                flag = (this.PDU[26] == 0);
                                b = this.PDU[24];
                                SZL.Header.LENTHDR = S7.GetWordAt(this.PDU, 37);
                                SZL.Header.N_DR = S7.GetWordAt(this.PDU, 39);
                                Array.Copy(this.PDU, 41, SZL.Data, num, num4);
                                num += num4;
                                SZL.Header.LENTHDR = (ushort)(SZL.Header.LENTHDR + SZL.Header.LENTHDR);
                            }
                            else
                            {
                                this._LastError = 8388608;
                            }
                        }
                        else
                        {
                            this._LastError = 196608;
                        }
                    }
                    else if (num3 > 32)
                    {
                        if (S7.GetWordAt(this.PDU, 27) == 0 && this.PDU[29] == 255)
                        {
                            int num4 = (int)S7.GetWordAt(this.PDU, 31);
                            flag = (this.PDU[26] == 0);
                            b = this.PDU[24];
                            Array.Copy(this.PDU, 37, SZL.Data, num, num4);
                            num += num4;
                            SZL.Header.LENTHDR = (ushort)(SZL.Header.LENTHDR + SZL.Header.LENTHDR);
                        }
                        else
                        {
                            this._LastError = 8388608;
                        }
                    }
                    else
                    {
                        this._LastError = 196608;
                    }
                }
                flag2 = false;
                if (flag || this._LastError != 0)
                {
                    goto IL_251;
                }
            }
            return this._LastError;
        IL_251:
            if (this._LastError == 0)
            {
                Size = (int)SZL.Header.LENTHDR;
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x0600008A RID: 138 RVA: 0x000039FE File Offset: 0x00001BFE
        public int ReadSZLList(ref S7Client.S7SZLList List, ref int ItemsCount)
        {
            return 40894464;
        }

        // Token: 0x0600008B RID: 139 RVA: 0x00005090 File Offset: 0x00003290
        public int PlcHotStart()
        {
            this._LastError = 0;
            int tickCount = Environment.TickCount;
            this.SendPacket(this.S7_HOT_START);
            if (this._LastError == 0)
            {
                if (this.RecvIsoPacket() > 18)
                {
                    if (this.PDU[19] != 40)
                    {
                        this._LastError = 14680064;
                    }
                    else if (this.PDU[20] == 2)
                    {
                        this._LastError = 15728640;
                    }
                    else
                    {
                        this._LastError = 14680064;
                    }
                }
                else
                {
                    this._LastError = 196608;
                }
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x0600008C RID: 140 RVA: 0x00005130 File Offset: 0x00003330
        public int PlcColdStart()
        {
            this._LastError = 0;
            int tickCount = Environment.TickCount;
            this.SendPacket(this.S7_COLD_START);
            if (this._LastError == 0)
            {
                if (this.RecvIsoPacket() > 18)
                {
                    if (this.PDU[19] != 40)
                    {
                        this._LastError = 14680064;
                    }
                    else if (this.PDU[20] == 2)
                    {
                        this._LastError = 15728640;
                    }
                    else
                    {
                        this._LastError = 14680064;
                    }
                }
                else
                {
                    this._LastError = 196608;
                }
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x0600008D RID: 141 RVA: 0x000051D0 File Offset: 0x000033D0
        public int PlcStop()
        {
            this._LastError = 0;
            int tickCount = Environment.TickCount;
            this.SendPacket(this.S7_STOP);
            if (this._LastError == 0)
            {
                if (this.RecvIsoPacket() > 18)
                {
                    if (this.PDU[19] != 41)
                    {
                        this._LastError = 16777216;
                    }
                    else if (this.PDU[20] == 7)
                    {
                        this._LastError = 19922944;
                    }
                    else
                    {
                        this._LastError = 16777216;
                    }
                }
                else
                {
                    this._LastError = 196608;
                }
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x0600008E RID: 142 RVA: 0x000039FE File Offset: 0x00001BFE
        public int PlcCopyRamToRom(uint Timeout)
        {
            return 40894464;
        }

        // Token: 0x0600008F RID: 143 RVA: 0x000039FE File Offset: 0x00001BFE
        public int PlcCompress(uint Timeout)
        {
            return 40894464;
        }

        // Token: 0x06000090 RID: 144 RVA: 0x00005270 File Offset: 0x00003470
        public int PlcGetStatus(ref int Status)
        {
            this._LastError = 0;
            int tickCount = Environment.TickCount;
            this.SendPacket(this.S7_GET_STAT);
            if (this._LastError == 0)
            {
                if (this.RecvIsoPacket() > 30)
                {
                    ushort wordAt = S7.GetWordAt(this.PDU, 27);
                    if (wordAt == 0)
                    {
                        byte b = this.PDU[44];
                        if (b == 0 || b == 4 || b == 8)
                        {
                            Status = (int)this.PDU[44];
                        }
                        else
                        {
                            Status = 4;
                        }
                    }
                    else
                    {
                        this._LastError = this.CpuError(wordAt);
                    }
                }
                else
                {
                    this._LastError = 196608;
                }
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x06000091 RID: 145 RVA: 0x00005318 File Offset: 0x00003518
        public int SetSessionPassword(string Password)
        {
            byte[] array = new byte[]
            {
                32,
                32,
                32,
                32,
                32,
                32,
                32,
                32
            };
            this._LastError = 0;
            int tickCount = Environment.TickCount;
            S7.SetCharsAt(array, 0, Password);
            array[0] = (byte)(array[0] ^ 85);
            array[1] = (byte)(array[1] ^ 85);
            for (int i = 2; i < 8; i++)
            {
                array[i] = (byte)(array[i] ^ 85 ^ array[i - 2]);
            }
            Array.Copy(array, 0, this.S7_SET_PWD, 29, 8);
            this.SendPacket(this.S7_SET_PWD);
            if (this._LastError == 0)
            {
                if (this.RecvIsoPacket() > 32)
                {
                    ushort wordAt = S7.GetWordAt(this.PDU, 27);
                    if (wordAt != 0)
                    {
                        this._LastError = this.CpuError(wordAt);
                    }
                }
                else
                {
                    this._LastError = 196608;
                }
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            return this._LastError;
        }

        // Token: 0x06000092 RID: 146 RVA: 0x000053F0 File Offset: 0x000035F0
        public int ClearSessionPassword()
        {
            this._LastError = 0;
            int tickCount = Environment.TickCount;
            this.SendPacket(this.S7_CLR_PWD);
            if (this._LastError == 0)
            {
                if (this.RecvIsoPacket() > 30)
                {
                    ushort wordAt = S7.GetWordAt(this.PDU, 27);
                    if (wordAt != 0)
                    {
                        this._LastError = this.CpuError(wordAt);
                    }
                }
                else
                {
                    this._LastError = 196608;
                }
            }
            return this._LastError;
        }

        // Token: 0x06000093 RID: 147 RVA: 0x0000545C File Offset: 0x0000365C
        public int GetProtection(ref S7Client.S7Protection Protection)
        {
            S7Client.S7SZL s7SZL = default(S7Client.S7SZL);
            int num = 256;
            s7SZL.Data = new byte[num];
            this._LastError = this.ReadSZL(562, 4, ref s7SZL, ref num);
            if (this._LastError == 0)
            {
                Protection.sch_schal = S7.GetWordAt(s7SZL.Data, 2);
                Protection.sch_par = S7.GetWordAt(s7SZL.Data, 4);
                Protection.sch_rel = S7.GetWordAt(s7SZL.Data, 6);
                Protection.bart_sch = S7.GetWordAt(s7SZL.Data, 8);
                Protection.anl_sch = S7.GetWordAt(s7SZL.Data, 10);
            }
            return this._LastError;
        }

        // Token: 0x06000094 RID: 148 RVA: 0x00005504 File Offset: 0x00003704
        public int IsoExchangeBuffer(byte[] Buffer, ref int Size)
        {
            this._LastError = 0;
            this.Time_ms = 0;
            int tickCount = Environment.TickCount;
            Array.Copy(this.TPKT_ISO, 0, this.PDU, 0, this.TPKT_ISO.Length);
            S7.SetWordAt(this.PDU, 2, (ushort)(Size + this.TPKT_ISO.Length));
            try
            {
                Array.Copy(Buffer, 0, this.PDU, this.TPKT_ISO.Length, Size);
            }
            catch
            {
                return 196608;
            }
            this.SendPacket(this.PDU, this.TPKT_ISO.Length + Size);
            if (this._LastError == 0)
            {
                int num = this.RecvIsoPacket();
                if (this._LastError == 0)
                {
                    Array.Copy(this.PDU, this.TPKT_ISO.Length, Buffer, 0, num - this.TPKT_ISO.Length);
                    Size = num - this.TPKT_ISO.Length;
                }
            }
            if (this._LastError == 0)
            {
                this.Time_ms = Environment.TickCount - tickCount;
            }
            else
            {
                Size = 0;
            }
            return this._LastError;
        }

        // Token: 0x06000095 RID: 149 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsReadArea(int Area, int DBNumber, int Start, int Amount, int WordLen, byte[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x06000096 RID: 150 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsWriteArea(int Area, int DBNumber, int Start, int Amount, int WordLen, byte[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x06000097 RID: 151 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsDBRead(int DBNumber, int Start, int Size, byte[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x06000098 RID: 152 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsDBWrite(int DBNumber, int Start, int Size, byte[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x06000099 RID: 153 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsMBRead(int Start, int Size, byte[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x0600009A RID: 154 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsMBWrite(int Start, int Size, byte[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x0600009B RID: 155 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsEBRead(int Start, int Size, byte[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x0600009C RID: 156 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsEBWrite(int Start, int Size, byte[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x0600009D RID: 157 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsABRead(int Start, int Size, byte[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x0600009E RID: 158 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsABWrite(int Start, int Size, byte[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x0600009F RID: 159 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsTMRead(int Start, int Amount, ushort[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x060000A0 RID: 160 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsTMWrite(int Start, int Amount, ushort[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x060000A1 RID: 161 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsCTRead(int Start, int Amount, ushort[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x060000A2 RID: 162 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsCTWrite(int Start, int Amount, ushort[] Buffer)
        {
            return 40894464;
        }

        // Token: 0x060000A3 RID: 163 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsListBlocksOfType(int BlockType, ushort[] List)
        {
            return 40894464;
        }

        // Token: 0x060000A4 RID: 164 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsReadSZL(int ID, int Index, ref S7Client.S7SZL Data, ref int Size)
        {
            return 40894464;
        }

        // Token: 0x060000A5 RID: 165 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsReadSZLList(ref S7Client.S7SZLList List, ref int ItemsCount)
        {
            return 40894464;
        }

        // Token: 0x060000A6 RID: 166 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsUpload(int BlockType, int BlockNum, byte[] UsrData, ref int Size)
        {
            return 40894464;
        }

        // Token: 0x060000A7 RID: 167 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsFullUpload(int BlockType, int BlockNum, byte[] UsrData, ref int Size)
        {
            return 40894464;
        }

        // Token: 0x060000A8 RID: 168 RVA: 0x000039FE File Offset: 0x00001BFE
        public int ASDownload(int BlockNum, byte[] UsrData, int Size)
        {
            return 40894464;
        }

        // Token: 0x060000A9 RID: 169 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsPlcCopyRamToRom(uint Timeout)
        {
            return 40894464;
        }

        // Token: 0x060000AA RID: 170 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsPlcCompress(uint Timeout)
        {
            return 40894464;
        }

        // Token: 0x060000AB RID: 171 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsDBGet(int DBNumber, byte[] UsrData, ref int Size)
        {
            return 40894464;
        }

        // Token: 0x060000AC RID: 172 RVA: 0x000039FE File Offset: 0x00001BFE
        public int AsDBFill(int DBNumber, int FillChar)
        {
            return 40894464;
        }

        // Token: 0x060000AD RID: 173 RVA: 0x00005608 File Offset: 0x00003808
        public bool CheckAsCompletion(ref int opResult)
        {
            opResult = 0;
            return false;
        }

        // Token: 0x060000AE RID: 174 RVA: 0x000039FE File Offset: 0x00001BFE
        public int WaitAsCompletion(int Timeout)
        {
            return 40894464;
        }

        // Token: 0x060000AF RID: 175 RVA: 0x00005610 File Offset: 0x00003810
        public string ErrorText(int Error)
        {
            if (Error <= 15728640)
            {
                if (Error <= 5242880)
                {
                    if (Error <= 262144)
                    {
                        if (Error <= 10065)
                        {
                            switch (Error)
                            {
                                case 0:
                                    return "OK";

                                case 1:
                                    return "SYS : Error creating the Socket";

                                case 2:
                                    return "TCP : Connection Timeout";

                                case 3:
                                    return "TCP : Connection Error";

                                case 4:
                                    return "TCP : Data receive Timeout";

                                case 5:
                                    return "TCP : Error receiving Data";

                                case 6:
                                    return "TCP : Data send Timeout";

                                case 7:
                                    return "TCP : Error sending Data";

                                case 8:
                                    return "TCP : Connection reset by the Peer";

                                case 9:
                                    return "CLI : Client not connected";

                                default:
                                    if (Error == 10065)
                                    {
                                        return "TCP : Unreachable host";
                                    }
                                    break;
                            }
                        }
                        else
                        {
                            if (Error == 65536)
                            {
                                return "ISO : Connection Error";
                            }
                            if (Error == 196608)
                            {
                                return "ISO : Invalid PDU received";
                            }
                            if (Error == 262144)
                            {
                                return "ISO : Invalid Buffer passed to Send/Receive";
                            }
                        }
                    }
                    else if (Error <= 2097152)
                    {
                        if (Error == 1048576)
                        {
                            return "CLI : Error in PDU negotiation";
                        }
                        if (Error == 2097152)
                        {
                            return "CLI : invalid param(s) supplied";
                        }
                    }
                    else
                    {
                        if (Error == 3145728)
                        {
                            return "CLI : Job pending";
                        }
                        if (Error == 4194304)
                        {
                            return "CLI : too may items (>20) in multi read/write";
                        }
                        if (Error == 5242880)
                        {
                            return "CLI : invalid WordLength";
                        }
                    }
                }
                else if (Error <= 10485760)
                {
                    if (Error <= 7340032)
                    {
                        if (Error == 6291456)
                        {
                            return "CLI : Partial data written";
                        }
                        if (Error == 7340032)
                        {
                            return "CPU : total data exceeds the PDU size";
                        }
                    }
                    else
                    {
                        if (Error == 8388608)
                        {
                            return "CLI : invalid CPU answer";
                        }
                        if (Error == 9437184)
                        {
                            return "CPU : Address out of range";
                        }
                        if (Error == 10485760)
                        {
                            return "CPU : Invalid Transport size";
                        }
                    }
                }
                else if (Error <= 12582912)
                {
                    if (Error == 11534336)
                    {
                        return "CPU : Data size mismatch";
                    }
                    if (Error == 12582912)
                    {
                        return "CPU : Item not available";
                    }
                }
                else
                {
                    if (Error == 13631488)
                    {
                        return "CPU : Invalid value supplied";
                    }
                    if (Error == 14680064)
                    {
                        return "CPU : Cannot start PLC";
                    }
                    if (Error == 15728640)
                    {
                        return "CPU : PLC already RUN";
                    }
                }
            }
            else if (Error <= 26214400)
            {
                if (Error <= 20971520)
                {
                    if (Error <= 17825792)
                    {
                        if (Error == 16777216)
                        {
                            return "CPU : Cannot stop PLC";
                        }
                        if (Error == 17825792)
                        {
                            return "CPU : Cannot copy RAM to ROM";
                        }
                    }
                    else
                    {
                        if (Error == 18874368)
                        {
                            return "CPU : Cannot compress";
                        }
                        if (Error == 19922944)
                        {
                            return "CPU : PLC already STOP";
                        }
                        if (Error == 20971520)
                        {
                            return "CPU : Function not available";
                        }
                    }
                }
                else if (Error <= 23068672)
                {
                    if (Error == 22020096)
                    {
                        return "CPU : Upload sequence failed";
                    }
                    if (Error == 23068672)
                    {
                        return "CLI : Invalid data size received";
                    }
                }
                else
                {
                    if (Error == 24117248)
                    {
                        return "CLI : Invalid block type";
                    }
                    if (Error == 25165824)
                    {
                        return "CLI : Invalid block number";
                    }
                    if (Error == 26214400)
                    {
                        return "CLI : Invalid block size";
                    }
                }
            }
            else if (Error <= 34603008)
            {
                if (Error <= 31457280)
                {
                    if (Error == 30408704)
                    {
                        return "CPU : Function not authorized for current protection level";
                    }
                    if (Error == 31457280)
                    {
                        return "CPU : Invalid password";
                    }
                }
                else
                {
                    if (Error == 32505856)
                    {
                        return "CPU : No password to set or clear";
                    }
                    if (Error == 33554432)
                    {
                        return "CLI : Job Timeout";
                    }
                    if (Error == 34603008)
                    {
                        return "CLI : Partial data read";
                    }
                }
            }
            else if (Error <= 37748736)
            {
                if (Error == 35651584)
                {
                    return "CLI : The buffer supplied is too small to accomplish the operation";
                }
                if (Error == 36700160)
                {
                    return "CLI : function refused by CPU (Unknown error)";
                }
                if (Error == 37748736)
                {
                    return "CLI : Cannot perform (destroying)";
                }
            }
            else
            {
                if (Error == 38797312)
                {
                    return "CLI : Invalid Param Number";
                }
                if (Error == 39845888)
                {
                    return "CLI : Cannot change this param now";
                }
                if (Error == 40894464)
                {
                    return "CLI : Function not implemented";
                }
            }
            return "CLI : Unknown error (0x" + Convert.ToString(Error, 16) + ")";
        }

        // Token: 0x060000B0 RID: 176 RVA: 0x00005A17 File Offset: 0x00003C17
        public int LastError()
        {
            return this._LastError;
        }

        // Token: 0x060000B1 RID: 177 RVA: 0x00005A1F File Offset: 0x00003C1F
        public int RequestedPduLength()
        {
            return this._PduSizeRequested;
        }

        // Token: 0x060000B2 RID: 178 RVA: 0x00005A27 File Offset: 0x00003C27
        public int NegotiatedPduLength()
        {
            return this._PDULength;
        }

        // Token: 0x060000B3 RID: 179 RVA: 0x00005A2F File Offset: 0x00003C2F
        public int ExecTime()
        {
            return this.Time_ms;
        }

        // Token: 0x17000005 RID: 5
        // (get) Token: 0x060000B4 RID: 180 RVA: 0x00005A2F File Offset: 0x00003C2F
        public int ExecutionTime
        {
            get
            {
                return this.Time_ms;
            }
        }

        // Token: 0x17000006 RID: 6
        // (get) Token: 0x060000B5 RID: 181 RVA: 0x00005A27 File Offset: 0x00003C27
        public int PduSizeNegotiated
        {
            get
            {
                return this._PDULength;
            }
        }

        // Token: 0x17000007 RID: 7
        // (get) Token: 0x060000B6 RID: 182 RVA: 0x00005A1F File Offset: 0x00003C1F
        // (set) Token: 0x060000B7 RID: 183 RVA: 0x00005A37 File Offset: 0x00003C37
        public int PduSizeRequested
        {
            get
            {
                return this._PduSizeRequested;
            }
            set
            {
                if (value < S7Client.MinPduSizeToRequest)
                {
                    value = S7Client.MinPduSizeToRequest;
                }
                if (value > S7Client.MaxPduSizeToRequest)
                {
                    value = S7Client.MaxPduSizeToRequest;
                }
                this._PduSizeRequested = value;
            }
        }

        // Token: 0x17000008 RID: 8
        // (get) Token: 0x060000B8 RID: 184 RVA: 0x00005A5E File Offset: 0x00003C5E
        // (set) Token: 0x060000B9 RID: 185 RVA: 0x00005A66 File Offset: 0x00003C66
        public int PLCPort
        {
            get
            {
                return this._PLCPort;
            }
            set
            {
                this._PLCPort = value;
            }
        }

        // Token: 0x17000009 RID: 9
        // (get) Token: 0x060000BA RID: 186 RVA: 0x00005A6F File Offset: 0x00003C6F
        // (set) Token: 0x060000BB RID: 187 RVA: 0x00005A77 File Offset: 0x00003C77
        public int ConnTimeout
        {
            get
            {
                return this._ConnTimeout;
            }
            set
            {
                this._ConnTimeout = value;
            }
        }

        // Token: 0x1700000A RID: 10
        // (get) Token: 0x060000BC RID: 188 RVA: 0x00005A80 File Offset: 0x00003C80
        // (set) Token: 0x060000BD RID: 189 RVA: 0x00005A88 File Offset: 0x00003C88
        public int RecvTimeout
        {
            get
            {
                return this._RecvTimeout;
            }
            set
            {
                this._RecvTimeout = value;
            }
        }

        // Token: 0x1700000B RID: 11
        // (get) Token: 0x060000BE RID: 190 RVA: 0x00005A91 File Offset: 0x00003C91
        // (set) Token: 0x060000BF RID: 191 RVA: 0x00005A99 File Offset: 0x00003C99
        public int SendTimeout
        {
            get
            {
                return this._SendTimeout;
            }
            set
            {
                this._SendTimeout = value;
            }
        }

        // Token: 0x1700000C RID: 12
        // (get) Token: 0x060000C0 RID: 192 RVA: 0x00005AA2 File Offset: 0x00003CA2
        public bool Connected
        {
            get
            {
                return this.Socket != null && this.Socket.Connected;
            }
        }

        // Token: 0x04000060 RID: 96
        public const int Block_OB = 56;

        // Token: 0x04000061 RID: 97
        public const int Block_DB = 65;

        // Token: 0x04000062 RID: 98
        public const int Block_SDB = 66;

        // Token: 0x04000063 RID: 99
        public const int Block_FC = 67;

        // Token: 0x04000064 RID: 100
        public const int Block_SFC = 68;

        // Token: 0x04000065 RID: 101
        public const int Block_FB = 69;

        // Token: 0x04000066 RID: 102
        public const int Block_SFB = 70;

        // Token: 0x04000067 RID: 103
        public const byte SubBlk_OB = 8;

        // Token: 0x04000068 RID: 104
        public const byte SubBlk_DB = 10;

        // Token: 0x04000069 RID: 105
        public const byte SubBlk_SDB = 11;

        // Token: 0x0400006A RID: 106
        public const byte SubBlk_FC = 12;

        // Token: 0x0400006B RID: 107
        public const byte SubBlk_SFC = 13;

        // Token: 0x0400006C RID: 108
        public const byte SubBlk_FB = 14;

        // Token: 0x0400006D RID: 109
        public const byte SubBlk_SFB = 15;

        // Token: 0x0400006E RID: 110
        public const byte BlockLangAWL = 1;

        // Token: 0x0400006F RID: 111
        public const byte BlockLangKOP = 2;

        // Token: 0x04000070 RID: 112
        public const byte BlockLangFUP = 3;

        // Token: 0x04000071 RID: 113
        public const byte BlockLangSCL = 4;

        // Token: 0x04000072 RID: 114
        public const byte BlockLangDB = 5;

        // Token: 0x04000073 RID: 115
        public const byte BlockLangGRAPH = 6;

        // Token: 0x04000074 RID: 116
        public static readonly int MaxVars = 20;

        // Token: 0x04000075 RID: 117
        private const byte TS_ResBit = 3;

        // Token: 0x04000076 RID: 118
        private const byte TS_ResByte = 4;

        // Token: 0x04000077 RID: 119
        private const byte TS_ResInt = 5;

        // Token: 0x04000078 RID: 120
        private const byte TS_ResReal = 7;

        // Token: 0x04000079 RID: 121
        private const byte TS_ResOctet = 9;

        // Token: 0x0400007A RID: 122
        private const ushort Code7Ok = 0;

        // Token: 0x0400007B RID: 123
        private const ushort Code7AddressOutOfRange = 5;

        // Token: 0x0400007C RID: 124
        private const ushort Code7InvalidTransportSize = 6;

        // Token: 0x0400007D RID: 125
        private const ushort Code7WriteDataSizeMismatch = 7;

        // Token: 0x0400007E RID: 126
        private const ushort Code7ResItemNotAvailable = 10;

        // Token: 0x0400007F RID: 127
        private const ushort Code7ResItemNotAvailable1 = 53769;

        // Token: 0x04000080 RID: 128
        private const ushort Code7InvalidValue = 56321;

        // Token: 0x04000081 RID: 129
        private const ushort Code7NeedPassword = 53825;

        // Token: 0x04000082 RID: 130
        private const ushort Code7InvalidPassword = 54786;

        // Token: 0x04000083 RID: 131
        private const ushort Code7NoPasswordToClear = 54788;

        // Token: 0x04000084 RID: 132
        private const ushort Code7NoPasswordToSet = 54789;

        // Token: 0x04000085 RID: 133
        private const ushort Code7FunNotAvailable = 33028;

        // Token: 0x04000086 RID: 134
        private const ushort Code7DataOverPDU = 34048;

        // Token: 0x04000087 RID: 135
        public static readonly ushort CONNTYPE_PG = 1;

        // Token: 0x04000088 RID: 136
        public static readonly ushort CONNTYPE_OP = 2;

        // Token: 0x04000089 RID: 137
        public static readonly ushort CONNTYPE_BASIC = 3;

        // Token: 0x0400008A RID: 138
        public int _LastError;

        // Token: 0x0400008B RID: 139
        private byte[] ISO_CR = new byte[]
        {
            3,
            0,
            0,
            22,
            17,
            224,
            0,
            0,
            0,
            1,
            0,
            192,
            1,
            10,
            193,
            2,
            1,
            0,
            194,
            2,
            1,
            2
        };

        // Token: 0x0400008C RID: 140
        private byte[] TPKT_ISO = new byte[]
        {
            3,
            0,
            0,
            31,
            2,
            240,
            128
        };

        // Token: 0x0400008D RID: 141
        private byte[] S7_PN = new byte[]
        {
            3,
            0,
            0,
            25,
            2,
            240,
            128,
            50,
            1,
            0,
            0,
            4,
            0,
            0,
            8,
            0,
            0,
            240,
            0,
            0,
            1,
            0,
            1,
            0,
            30
        };

        // Token: 0x0400008E RID: 142
        private byte[] S7_RW = new byte[]
        {
            3,
            0,
            0,
            31,
            2,
            240,
            128,
            50,
            1,
            0,
            0,
            5,
            0,
            0,
            14,
            0,
            0,
            4,
            1,
            18,
            10,
            16,
            2,
            0,
            0,
            0,
            0,
            132,
            0,
            0,
            0,
            0,
            4,
            0,
            0
        };

        // Token: 0x0400008F RID: 143
        private static int Size_RD = 31;

        // Token: 0x04000090 RID: 144
        private static int Size_WR = 35;

        // Token: 0x04000091 RID: 145
        private byte[] S7_MRD_HEADER = new byte[]
        {
            3,
            0,
            0,
            31,
            2,
            240,
            128,
            50,
            1,
            0,
            0,
            5,
            0,
            0,
            14,
            0,
            0,
            4,
            1
        };

        // Token: 0x04000092 RID: 146
        private byte[] S7_MRD_ITEM = new byte[]
        {
            18,
            10,
            16,
            2,
            0,
            0,
            0,
            0,
            132,
            0,
            0,
            0
        };

        // Token: 0x04000093 RID: 147
        private byte[] S7_MWR_HEADER = new byte[]
        {
            3,
            0,
            0,
            31,
            2,
            240,
            128,
            50,
            1,
            0,
            0,
            5,
            0,
            0,
            14,
            0,
            0,
            5,
            1
        };

        // Token: 0x04000094 RID: 148
        private byte[] S7_MWR_PARAM = new byte[]
        {
            18,
            10,
            16,
            2,
            0,
            0,
            0,
            0,
            132,
            0,
            0,
            0
        };

        // Token: 0x04000095 RID: 149
        private byte[] S7_SZL_FIRST = new byte[]
        {
            3,
            0,
            0,
            33,
            2,
            240,
            128,
            50,
            7,
            0,
            0,
            5,
            0,
            0,
            8,
            0,
            8,
            0,
            1,
            18,
            4,
            17,
            68,
            1,
            0,
            byte.MaxValue,
            9,
            0,
            4,
            0,
            0,
            0,
            0
        };

        // Token: 0x04000096 RID: 150
        private byte[] S7_SZL_NEXT = new byte[]
        {
            3,
            0,
            0,
            33,
            2,
            240,
            128,
            50,
            7,
            0,
            0,
            6,
            0,
            0,
            12,
            0,
            4,
            0,
            1,
            18,
            8,
            18,
            68,
            1,
            1,
            0,
            0,
            0,
            0,
            10,
            0,
            0,
            0
        };

        // Token: 0x04000097 RID: 151
        private byte[] S7_GET_DT = new byte[]
        {
            3,
            0,
            0,
            29,
            2,
            240,
            128,
            50,
            7,
            0,
            0,
            56,
            0,
            0,
            8,
            0,
            4,
            0,
            1,
            18,
            4,
            17,
            71,
            1,
            0,
            10,
            0,
            0,
            0
        };

        // Token: 0x04000098 RID: 152
        private byte[] S7_SET_DT = new byte[]
        {
            3,
            0,
            0,
            39,
            2,
            240,
            128,
            50,
            7,
            0,
            0,
            137,
            3,
            0,
            8,
            0,
            14,
            0,
            1,
            18,
            4,
            17,
            71,
            2,
            0,
            byte.MaxValue,
            9,
            0,
            10,
            0,
            25,
            19,
            18,
            6,
            23,
            55,
            19,
            0,
            1
        };

        // Token: 0x04000099 RID: 153
        private byte[] S7_SET_PWD = new byte[]
        {
            3,
            0,
            0,
            37,
            2,
            240,
            128,
            50,
            7,
            0,
            0,
            39,
            0,
            0,
            8,
            0,
            12,
            0,
            1,
            18,
            4,
            17,
            69,
            1,
            0,
            byte.MaxValue,
            9,
            0,
            8,
            0,
            0,
            0,
            0,
            0,
            0,
            0,
            0
        };

        // Token: 0x0400009A RID: 154
        private byte[] S7_CLR_PWD = new byte[]
        {
            3,
            0,
            0,
            29,
            2,
            240,
            128,
            50,
            7,
            0,
            0,
            41,
            0,
            0,
            8,
            0,
            4,
            0,
            1,
            18,
            4,
            17,
            69,
            2,
            0,
            10,
            0,
            0,
            0
        };

        // Token: 0x0400009B RID: 155
        private byte[] S7_STOP = new byte[]
        {
            3,
            0,
            0,
            33,
            2,
            240,
            128,
            50,
            1,
            0,
            0,
            14,
            0,
            0,
            16,
            0,
            0,
            41,
            0,
            0,
            0,
            0,
            0,
            9,
            80,
            95,
            80,
            82,
            79,
            71,
            82,
            65,
            77
        };

        // Token: 0x0400009C RID: 156
        private byte[] S7_HOT_START = new byte[]
        {
            3,
            0,
            0,
            37,
            2,
            240,
            128,
            50,
            1,
            0,
            0,
            12,
            0,
            0,
            20,
            0,
            0,
            40,
            0,
            0,
            0,
            0,
            0,
            0,
            253,
            0,
            0,
            9,
            80,
            95,
            80,
            82,
            79,
            71,
            82,
            65,
            77
        };

        // Token: 0x0400009D RID: 157
        private byte[] S7_COLD_START = new byte[]
        {
            3,
            0,
            0,
            39,
            2,
            240,
            128,
            50,
            1,
            0,
            0,
            15,
            0,
            0,
            22,
            0,
            0,
            40,
            0,
            0,
            0,
            0,
            0,
            0,
            253,
            0,
            2,
            67,
            32,
            9,
            80,
            95,
            80,
            82,
            79,
            71,
            82,
            65,
            77
        };

        // Token: 0x0400009E RID: 158
        private const byte pduStart = 40;

        // Token: 0x0400009F RID: 159
        private const byte pduStop = 41;

        // Token: 0x040000A0 RID: 160
        private const byte pduAlreadyStarted = 2;

        // Token: 0x040000A1 RID: 161
        private const byte pduAlreadyStopped = 7;

        // Token: 0x040000A2 RID: 162
        private byte[] S7_GET_STAT = new byte[]
        {
            3,
            0,
            0,
            33,
            2,
            240,
            128,
            50,
            7,
            0,
            0,
            44,
            0,
            0,
            8,
            0,
            8,
            0,
            1,
            18,
            4,
            17,
            68,
            1,
            0,
            byte.MaxValue,
            9,
            0,
            4,
            4,
            36,
            0,
            0
        };

        // Token: 0x040000A3 RID: 163
        private byte[] S7_BI = new byte[]
        {
            3,
            0,
            0,
            37,
            2,
            240,
            128,
            50,
            7,
            0,
            0,
            5,
            0,
            0,
            8,
            0,
            12,
            0,
            1,
            18,
            4,
            17,
            67,
            3,
            0,
            byte.MaxValue,
            9,
            0,
            8,
            48,
            65,
            48,
            48,
            48,
            48,
            48,
            65
        };

        // Token: 0x040000A4 RID: 164
        private static int ISOTCP = 102;

        // Token: 0x040000A5 RID: 165
        private static int MinPduSize = 16;

        // Token: 0x040000A6 RID: 166
        private static int MinPduSizeToRequest = 240;

        // Token: 0x040000A7 RID: 167
        private static int MaxPduSizeToRequest = 960;

        // Token: 0x040000A8 RID: 168
        private static int DefaultTimeout = 2000;

        // Token: 0x040000A9 RID: 169
        private static int IsoHSize = 7;

        // Token: 0x040000AA RID: 170
        private int _PDULength;

        // Token: 0x040000AB RID: 171
        private int _PduSizeRequested = 480;

        // Token: 0x040000AC RID: 172
        private int _PLCPort = S7Client.ISOTCP;

        // Token: 0x040000AD RID: 173
        private int _RecvTimeout = S7Client.DefaultTimeout;

        // Token: 0x040000AE RID: 174
        private int _SendTimeout = S7Client.DefaultTimeout;

        // Token: 0x040000AF RID: 175
        private int _ConnTimeout = S7Client.DefaultTimeout;

        // Token: 0x040000B0 RID: 176
        private string IPAddress;

        // Token: 0x040000B1 RID: 177
        private byte LocalTSAP_HI;

        // Token: 0x040000B2 RID: 178
        private byte LocalTSAP_LO;

        // Token: 0x040000B3 RID: 179
        private byte RemoteTSAP_HI;

        // Token: 0x040000B4 RID: 180
        private byte RemoteTSAP_LO;

        // Token: 0x040000B5 RID: 181
        private byte LastPDUType;

        // Token: 0x040000B6 RID: 182
        private ushort ConnType = S7Client.CONNTYPE_OP;

        // Token: 0x040000B7 RID: 183
        private byte[] PDU = new byte[2048];

        // Token: 0x040000B8 RID: 184
        private MsgSocket Socket;

        // Token: 0x040000B9 RID: 185
        private int Time_ms;

        // Token: 0x02000016 RID: 22
        public struct S7DataItem
        {
            // Token: 0x040002C5 RID: 709
            public int Area;

            // Token: 0x040002C6 RID: 710
            public int WordLen;

            // Token: 0x040002C7 RID: 711
            public int Result;

            // Token: 0x040002C8 RID: 712
            public int DBNumber;

            // Token: 0x040002C9 RID: 713
            public int Start;

            // Token: 0x040002CA RID: 714
            public int Amount;

            // Token: 0x040002CB RID: 715
            public IntPtr pData;
        }

        // Token: 0x02000017 RID: 23
        public struct S7OrderCode
        {
            // Token: 0x040002CC RID: 716
            public string Code;

            // Token: 0x040002CD RID: 717
            public byte V1;

            // Token: 0x040002CE RID: 718
            public byte V2;

            // Token: 0x040002CF RID: 719
            public byte V3;
        }

        // Token: 0x02000018 RID: 24
        public struct S7CpuInfo
        {
            // Token: 0x040002D0 RID: 720
            public string ModuleTypeName;

            // Token: 0x040002D1 RID: 721
            public string SerialNumber;

            // Token: 0x040002D2 RID: 722
            public string ASName;

            // Token: 0x040002D3 RID: 723
            public string Copyright;

            // Token: 0x040002D4 RID: 724
            public string ModuleName;
        }

        // Token: 0x02000019 RID: 25
        public struct S7CpInfo
        {
            // Token: 0x040002D5 RID: 725
            public int MaxPduLength;

            // Token: 0x040002D6 RID: 726
            public int MaxConnections;

            // Token: 0x040002D7 RID: 727
            public int MaxMpiRate;

            // Token: 0x040002D8 RID: 728
            public int MaxBusRate;
        }

        // Token: 0x0200001A RID: 26
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct S7BlocksList
        {
            // Token: 0x040002D9 RID: 729
            public int OBCount;

            // Token: 0x040002DA RID: 730
            public int FBCount;

            // Token: 0x040002DB RID: 731
            public int FCCount;

            // Token: 0x040002DC RID: 732
            public int SFBCount;

            // Token: 0x040002DD RID: 733
            public int SFCCount;

            // Token: 0x040002DE RID: 734
            public int DBCount;

            // Token: 0x040002DF RID: 735
            public int SDBCount;
        }

        // Token: 0x0200001B RID: 27
        public struct S7BlockInfo
        {
            // Token: 0x040002E0 RID: 736
            public int BlkType;

            // Token: 0x040002E1 RID: 737
            public int BlkNumber;

            // Token: 0x040002E2 RID: 738
            public int BlkLang;

            // Token: 0x040002E3 RID: 739
            public int BlkFlags;

            // Token: 0x040002E4 RID: 740
            public int MC7Size;

            // Token: 0x040002E5 RID: 741
            public int LoadSize;

            // Token: 0x040002E6 RID: 742
            public int LocalData;

            // Token: 0x040002E7 RID: 743
            public int SBBLength;

            // Token: 0x040002E8 RID: 744
            public int CheckSum;

            // Token: 0x040002E9 RID: 745
            public int Version;

            // Token: 0x040002EA RID: 746
            public string CodeDate;

            // Token: 0x040002EB RID: 747
            public string IntfDate;

            // Token: 0x040002EC RID: 748
            public string Author;

            // Token: 0x040002ED RID: 749
            public string Family;

            // Token: 0x040002EE RID: 750
            public string Header;
        }

        // Token: 0x0200001C RID: 28
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct SZL_HEADER
        {
            // Token: 0x040002EF RID: 751
            public ushort LENTHDR;

            // Token: 0x040002F0 RID: 752
            public ushort N_DR;
        }

        // Token: 0x0200001D RID: 29
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct S7SZL
        {
            // Token: 0x040002F1 RID: 753
            public S7Client.SZL_HEADER Header;

            // Token: 0x040002F2 RID: 754
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
            public byte[] Data;
        }

        // Token: 0x0200001E RID: 30
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct S7SZLList
        {
            // Token: 0x040002F3 RID: 755
            public S7Client.SZL_HEADER Header;

            // Token: 0x040002F4 RID: 756
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8190)]
            public ushort[] Data;
        }

        // Token: 0x0200001F RID: 31
        public struct S7Protection
        {
            // Token: 0x040002F5 RID: 757
            public ushort sch_schal;

            // Token: 0x040002F6 RID: 758
            public ushort sch_par;

            // Token: 0x040002F7 RID: 759
            public ushort sch_rel;

            // Token: 0x040002F8 RID: 760
            public ushort bart_sch;

            // Token: 0x040002F9 RID: 761
            public ushort anl_sch;
        }

        // Token: 0x02000020 RID: 32
        // (Invoke) Token: 0x0600015C RID: 348
        public delegate void S7CliCompletion(IntPtr usrPtr, int opCode, int opResult);
    }
}