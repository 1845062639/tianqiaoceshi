using System;
using System.Text;

namespace Sharp7
{
    // Token: 0x02000005 RID: 5
    public static class S7
    {
        // Token: 0x06000012 RID: 18 RVA: 0x0000235E File Offset: 0x0000055E
        private static int BCDtoByte(byte B)
        {
            return (B >> 4) * 10 + (int)(B & 15);
        }

        // Token: 0x06000013 RID: 19 RVA: 0x0000236B File Offset: 0x0000056B
        private static byte ByteToBCD(int Value)
        {
            return (byte)(Value / 10 << 4 | Value % 10);
        }

        // Token: 0x06000014 RID: 20 RVA: 0x0000237C File Offset: 0x0000057C
        private static byte[] CopyFrom(byte[] Buffer, int Pos, int Size)
        {
            byte[] array = new byte[Size];
            Array.Copy(Buffer, Pos, array, 0, Size);
            return array;
        }

        // Token: 0x06000015 RID: 21 RVA: 0x0000239C File Offset: 0x0000059C
        public static int DataSizeByte(int WordLength)
        {
            switch (WordLength)
            {
                case 1:
                    return 1;

                case 2:
                    return 1;

                case 3:
                    return 1;

                case 4:
                    return 2;

                case 5:
                    return 2;

                case 6:
                    return 4;

                case 7:
                    return 4;

                case 8:
                    return 4;

                default:
                    if (WordLength == 28)
                    {
                        return 2;
                    }
                    if (WordLength != 29)
                    {
                        return 0;
                    }
                    return 2;
            }
        }

        // Token: 0x06000016 RID: 22 RVA: 0x000023F4 File Offset: 0x000005F4
        public static bool GetBitAt(byte[] Buffer, int Pos, int Bit)
        {
            byte[] array = new byte[]
            {
                1,
                2,
                4,
                8,
                16,
                32,
                64,
                128
            };
            if (Bit < 0)
            {
                Bit = 0;
            }
            if (Bit > 7)
            {
                Bit = 7;
            }
            return (Buffer[Pos] & array[Bit]) > 0;
        }

        // Token: 0x06000017 RID: 23 RVA: 0x0000242C File Offset: 0x0000062C
        public static void SetBitAt(ref byte[] Buffer, int Pos, int Bit, bool Value)
        {
            byte[] array = new byte[]
            {
                1,
                2,
                4,
                8,
                16,
                32,
                64,
                128
            };
            if (Bit < 0)
            {
                Bit = 0;
            }
            if (Bit > 7)
            {
                Bit = 7;
            }
            if (Value)
            {
                Buffer[Pos] |= array[Bit];
                return;
            }
            Buffer[Pos] &= (byte)~array[Bit];
        }

        // Token: 0x06000018 RID: 24 RVA: 0x00002478 File Offset: 0x00000678
        public static int GetSIntAt(byte[] Buffer, int Pos)
        {
            int num = (int)Buffer[Pos];
            if (num < 128)
            {
                return num;
            }
            return num - 256;
        }

        // Token: 0x06000019 RID: 25 RVA: 0x0000249A File Offset: 0x0000069A
        public static void SetSIntAt(byte[] Buffer, int Pos, int Value)
        {
            if (Value < -128)
            {
                Value = -128;
            }
            if (Value > 127)
            {
                Value = 127;
            }
            Buffer[Pos] = (byte)Value;
        }

        // Token: 0x0600001A RID: 26 RVA: 0x000024B3 File Offset: 0x000006B3
        public static int GetIntAt(byte[] Buffer, int Pos)
        {
            return (int)Buffer[Pos] << 8 | (int)Buffer[Pos + 1];
        }

        // Token: 0x0600001B RID: 27 RVA: 0x000024C0 File Offset: 0x000006C0
        public static void SetIntAt(byte[] Buffer, int Pos, short Value)
        {
            Buffer[Pos] = (byte)(Value >> 8);
            Buffer[Pos + 1] = (byte)(Value & 255);
        }

        // Token: 0x0600001C RID: 28 RVA: 0x000024D6 File Offset: 0x000006D6
        public static int GetDIntAt(byte[] Buffer, int Pos)
        {
            return ((((int)Buffer[Pos] << 8) + (int)Buffer[Pos + 1] << 8) + (int)Buffer[Pos + 2] << 8) + (int)Buffer[Pos + 3];
        }

        // Token: 0x0600001D RID: 29 RVA: 0x000024F3 File Offset: 0x000006F3
        public static void SetDIntAt(byte[] Buffer, int Pos, int Value)
        {
            Buffer[Pos + 3] = (byte)(Value & 255);
            Buffer[Pos + 2] = (byte)(Value >> 8 & 255);
            Buffer[Pos + 1] = (byte)(Value >> 16 & 255);
            Buffer[Pos] = (byte)(Value >> 24 & 255);
        }

        // Token: 0x0600001E RID: 30 RVA: 0x00002530 File Offset: 0x00000730
        public static long GetLIntAt(byte[] Buffer, int Pos)
        {
            return (long)(((((((((ulong)Buffer[Pos] << 8) + (ulong)Buffer[Pos + 1] << 8) + (ulong)Buffer[Pos + 2] << 8) + (ulong)Buffer[Pos + 3] << 8) + (ulong)Buffer[Pos + 4] << 8) + (ulong)Buffer[Pos + 5] << 8) + (ulong)Buffer[Pos + 6] << 8) + (ulong)Buffer[Pos + 7]);
        }

        // Token: 0x0600001F RID: 31 RVA: 0x00002580 File Offset: 0x00000780
        public static void SetLIntAt(byte[] Buffer, int Pos, long Value)
        {
            Buffer[Pos + 7] = (byte)(Value & 255L);
            Buffer[Pos + 6] = (byte)(Value >> 8 & 255L);
            Buffer[Pos + 5] = (byte)(Value >> 16 & 255L);
            Buffer[Pos + 4] = (byte)(Value >> 24 & 255L);
            Buffer[Pos + 3] = (byte)(Value >> 32 & 255L);
            Buffer[Pos + 2] = (byte)(Value >> 40 & 255L);
            Buffer[Pos + 1] = (byte)(Value >> 48 & 255L);
            Buffer[Pos] = (byte)(Value >> 56 & 255L);
        }

        // Token: 0x06000020 RID: 32 RVA: 0x0000260F File Offset: 0x0000080F
        public static byte GetUSIntAt(byte[] Buffer, int Pos)
        {
            return Buffer[Pos];
        }

        // Token: 0x06000021 RID: 33 RVA: 0x00002614 File Offset: 0x00000814
        public static void SetUSIntAt(byte[] Buffer, int Pos, byte Value)
        {
            Buffer[Pos] = Value;
        }

        // Token: 0x06000022 RID: 34 RVA: 0x0000261A File Offset: 0x0000081A
        public static ushort GetUIntAt(byte[] Buffer, int Pos)
        {
            return (ushort)((int)Buffer[Pos] << 8 | (int)Buffer[Pos + 1]);
        }

        // Token: 0x06000023 RID: 35 RVA: 0x000024C0 File Offset: 0x000006C0
        public static void SetUIntAt(byte[] Buffer, int Pos, ushort Value)
        {
            Buffer[Pos] = (byte)(Value >> 8);
            Buffer[Pos + 1] = (byte)(Value & 255);
        }

        // Token: 0x06000024 RID: 36 RVA: 0x00002628 File Offset: 0x00000828
        public static uint GetUDIntAt(byte[] Buffer, int Pos)
        {
            return (uint)((((int)Buffer[Pos] << 8 | (int)Buffer[Pos + 1]) << 8 | (int)Buffer[Pos + 2]) << 8 | (int)Buffer[Pos + 3]);
        }

        // Token: 0x06000025 RID: 37 RVA: 0x00002645 File Offset: 0x00000845
        public static void SetUDIntAt(byte[] Buffer, int Pos, uint Value)
        {
            Buffer[Pos + 3] = (byte)(Value & 255U);
            Buffer[Pos + 2] = (byte)(Value >> 8 & 255U);
            Buffer[Pos + 1] = (byte)(Value >> 16 & 255U);
            Buffer[Pos] = (byte)(Value >> 24 & 255U);
        }

        // Token: 0x06000026 RID: 38 RVA: 0x00002684 File Offset: 0x00000884
        public static ulong GetULIntAt(byte[] Buffer, int Pos)
        {
            return (((((((ulong)Buffer[Pos] << 8 | (ulong)Buffer[Pos + 1]) << 8 | (ulong)Buffer[Pos + 2]) << 8 | (ulong)Buffer[Pos + 3]) << 8 | (ulong)Buffer[Pos + 4]) << 8 | (ulong)Buffer[Pos + 5]) << 8 | (ulong)Buffer[Pos + 6]) << 8 | (ulong)Buffer[Pos + 7];
        }

        // Token: 0x06000027 RID: 39 RVA: 0x000026D4 File Offset: 0x000008D4
        public static void SetULintAt(byte[] Buffer, int Pos, ulong Value)
        {
            Buffer[Pos + 7] = (byte)(Value & 255UL);
            Buffer[Pos + 6] = (byte)(Value >> 8 & 255UL);
            Buffer[Pos + 5] = (byte)(Value >> 16 & 255UL);
            Buffer[Pos + 4] = (byte)(Value >> 24 & 255UL);
            Buffer[Pos + 3] = (byte)(Value >> 32 & 255UL);
            Buffer[Pos + 2] = (byte)(Value >> 40 & 255UL);
            Buffer[Pos + 1] = (byte)(Value >> 48 & 255UL);
            Buffer[Pos] = (byte)(Value >> 56 & 255UL);
        }

        // Token: 0x06000028 RID: 40 RVA: 0x0000260F File Offset: 0x0000080F
        public static byte GetByteAt(byte[] Buffer, int Pos)
        {
            return Buffer[Pos];
        }

        // Token: 0x06000029 RID: 41 RVA: 0x00002614 File Offset: 0x00000814
        public static void SetByteAt(byte[] Buffer, int Pos, byte Value)
        {
            Buffer[Pos] = Value;
        }

        // Token: 0x0600002A RID: 42 RVA: 0x00002763 File Offset: 0x00000963
        public static ushort GetWordAt(byte[] Buffer, int Pos)
        {
            return S7.GetUIntAt(Buffer, Pos);
        }

        // Token: 0x0600002B RID: 43 RVA: 0x0000276C File Offset: 0x0000096C
        public static void SetWordAt(byte[] Buffer, int Pos, ushort Value)
        {
            S7.SetUIntAt(Buffer, Pos, Value);
        }

        // Token: 0x0600002C RID: 44 RVA: 0x00002776 File Offset: 0x00000976
        public static uint GetDWordAt(byte[] Buffer, int Pos)
        {
            return S7.GetUDIntAt(Buffer, Pos);
        }

        // Token: 0x0600002D RID: 45 RVA: 0x0000277F File Offset: 0x0000097F
        public static void SetDWordAt(byte[] Buffer, int Pos, uint Value)
        {
            S7.SetUDIntAt(Buffer, Pos, Value);
        }

        // Token: 0x0600002E RID: 46 RVA: 0x00002789 File Offset: 0x00000989
        public static ulong GetLWordAt(byte[] Buffer, int Pos)
        {
            return S7.GetULIntAt(Buffer, Pos);
        }

        // Token: 0x0600002F RID: 47 RVA: 0x00002792 File Offset: 0x00000992
        public static void SetLWordAt(byte[] Buffer, int Pos, ulong Value)
        {
            S7.SetULintAt(Buffer, Pos, Value);
        }

        // Token: 0x06000030 RID: 48 RVA: 0x0000279C File Offset: 0x0000099C
        public static float GetRealAt(byte[] Buffer, int Pos)
        {
            return BitConverter.ToSingle(BitConverter.GetBytes(S7.GetUDIntAt(Buffer, Pos)), 0);
        }

        // Token: 0x06000031 RID: 49 RVA: 0x000027B0 File Offset: 0x000009B0
        public static void SetRealAt(byte[] Buffer, int Pos, float Value)
        {
            byte[] bytes = BitConverter.GetBytes(Value);
            Buffer[Pos] = bytes[3];
            Buffer[Pos + 1] = bytes[2];
            Buffer[Pos + 2] = bytes[1];
            Buffer[Pos + 3] = bytes[0];
        }

        // Token: 0x06000032 RID: 50 RVA: 0x000027E2 File Offset: 0x000009E2
        public static double GetLRealAt(byte[] Buffer, int Pos)
        {
            return BitConverter.ToDouble(BitConverter.GetBytes(S7.GetULIntAt(Buffer, Pos)), 0);
        }

        // Token: 0x06000033 RID: 51 RVA: 0x000027F8 File Offset: 0x000009F8
        public static void SetLRealAt(byte[] Buffer, int Pos, double Value)
        {
            byte[] bytes = BitConverter.GetBytes(Value);
            Buffer[Pos] = bytes[7];
            Buffer[Pos + 1] = bytes[6];
            Buffer[Pos + 2] = bytes[5];
            Buffer[Pos + 3] = bytes[4];
            Buffer[Pos + 4] = bytes[3];
            Buffer[Pos + 5] = bytes[2];
            Buffer[Pos + 6] = bytes[1];
            Buffer[Pos + 7] = bytes[0];
        }

        // Token: 0x06000034 RID: 52 RVA: 0x0000284C File Offset: 0x00000A4C
        public static DateTime GetDateTimeAt(byte[] Buffer, int Pos)
        {
            int num = S7.BCDtoByte(Buffer[Pos]);
            if (num < 90)
            {
                num += 2000;
            }
            else
            {
                num += 1900;
            }
            int month = S7.BCDtoByte(Buffer[Pos + 1]);
            int day = S7.BCDtoByte(Buffer[Pos + 2]);
            int hour = S7.BCDtoByte(Buffer[Pos + 3]);
            int minute = S7.BCDtoByte(Buffer[Pos + 4]);
            int second = S7.BCDtoByte(Buffer[Pos + 5]);
            int millisecond = S7.BCDtoByte(Buffer[Pos + 6]) * 10 + S7.BCDtoByte(Buffer[Pos + 7]) / 10;
            DateTime result;
            try
            {
                result = new DateTime(num, month, day, hour, minute, second, millisecond);
            }
            catch (ArgumentOutOfRangeException)
            {
                result = new DateTime(0L);
            }
            return result;
        }

        // Token: 0x06000035 RID: 53 RVA: 0x00002900 File Offset: 0x00000B00
        public static void SetDateTimeAt(byte[] Buffer, int Pos, DateTime Value)
        {
            int num = Value.Year;
            int month = Value.Month;
            int day = Value.Day;
            int hour = Value.Hour;
            int minute = Value.Minute;
            int second = Value.Second;
            int num2 = (int)(Value.DayOfWeek + 1);
            int value = Value.Millisecond / 10;
            int num3 = Value.Millisecond % 10;
            if (num > 1999)
            {
                num -= 2000;
            }
            Buffer[Pos] = S7.ByteToBCD(num);
            Buffer[Pos + 1] = S7.ByteToBCD(month);
            Buffer[Pos + 2] = S7.ByteToBCD(day);
            Buffer[Pos + 3] = S7.ByteToBCD(hour);
            Buffer[Pos + 4] = S7.ByteToBCD(minute);
            Buffer[Pos + 5] = S7.ByteToBCD(second);
            Buffer[Pos + 6] = S7.ByteToBCD(value);
            Buffer[Pos + 7] = S7.ByteToBCD(num3 * 10 + num2);
        }

        // Token: 0x06000036 RID: 54 RVA: 0x000029D4 File Offset: 0x00000BD4
        public static DateTime GetDateAt(byte[] Buffer, int Pos)
        {
            DateTime result;
            try
            {
                result = new DateTime(1990, 1, 1);
                result = result.AddDays((double)S7.GetIntAt(Buffer, Pos));
            }
            catch (ArgumentOutOfRangeException)
            {
                result = new DateTime(0L);
            }
            return result;
        }

        // Token: 0x06000037 RID: 55 RVA: 0x00002A1C File Offset: 0x00000C1C
        public static void SetDateAt(byte[] Buffer, int Pos, DateTime Value)
        {
            S7.SetIntAt(Buffer, Pos, (short)(Value - new DateTime(1990, 1, 1)).Days);
        }

        // Token: 0x06000038 RID: 56 RVA: 0x00002A4C File Offset: 0x00000C4C
        public static DateTime GetTODAt(byte[] Buffer, int Pos)
        {
            DateTime result;
            try
            {
                result = new DateTime(0L);
                result = result.AddMilliseconds((double)S7.GetDIntAt(Buffer, Pos));
            }
            catch (ArgumentOutOfRangeException)
            {
                result = new DateTime(0L);
            }
            return result;
        }

        // Token: 0x06000039 RID: 57 RVA: 0x00002A90 File Offset: 0x00000C90
        public static void SetTODAt(byte[] Buffer, int Pos, DateTime Value)
        {
            S7.SetDIntAt(Buffer, Pos, (int)Math.Round(Value.TimeOfDay.TotalMilliseconds));
        }

        // Token: 0x0600003A RID: 58 RVA: 0x00002ABC File Offset: 0x00000CBC
        public static DateTime GetLTODAt(byte[] Buffer, int Pos)
        {
            DateTime result;
            try
            {
                result = new DateTime(Math.Abs(S7.GetLIntAt(Buffer, Pos) / 100L));
            }
            catch (ArgumentOutOfRangeException)
            {
                result = new DateTime(0L);
            }
            return result;
        }

        // Token: 0x0600003B RID: 59 RVA: 0x00002B00 File Offset: 0x00000D00
        public static void SetLTODAt(byte[] Buffer, int Pos, DateTime Value)
        {
            S7.SetLIntAt(Buffer, Pos, Value.TimeOfDay.Ticks * 100L);
        }

        // Token: 0x0600003C RID: 60 RVA: 0x00002B28 File Offset: 0x00000D28
        public static DateTime GetLDTAt(byte[] Buffer, int Pos)
        {
            DateTime result;
            try
            {
                result = new DateTime(S7.GetLIntAt(Buffer, Pos) / 100L + S7.bias);
            }
            catch (ArgumentOutOfRangeException)
            {
                result = new DateTime(0L);
            }
            return result;
        }

        // Token: 0x0600003D RID: 61 RVA: 0x00002B6C File Offset: 0x00000D6C
        public static void SetLDTAt(byte[] Buffer, int Pos, DateTime Value)
        {
            S7.SetLIntAt(Buffer, Pos, (Value.Ticks - S7.bias) * 100L);
        }

        // Token: 0x0600003E RID: 62 RVA: 0x00002B88 File Offset: 0x00000D88
        public static DateTime GetDTLAt(byte[] Buffer, int Pos)
        {
            int year = (int)Buffer[Pos] * 256 + (int)Buffer[Pos + 1];
            int month = (int)Buffer[Pos + 2];
            int day = (int)Buffer[Pos + 3];
            int hour = (int)Buffer[Pos + 5];
            int minute = (int)Buffer[Pos + 6];
            int second = (int)Buffer[Pos + 7];
            int millisecond = (int)(S7.GetUDIntAt(Buffer, Pos + 8) / 1000000U);
            DateTime result;
            try
            {
                result = new DateTime(year, month, day, hour, minute, second, millisecond);
            }
            catch (ArgumentOutOfRangeException)
            {
                result = new DateTime(0L);
            }
            return result;
        }

        // Token: 0x0600003F RID: 63 RVA: 0x00002C08 File Offset: 0x00000E08
        public static void SetDTLAt(byte[] Buffer, int Pos, DateTime Value)
        {
            short value = (short)Value.Year;
            byte b = (byte)Value.Month;
            byte b2 = (byte)Value.Day;
            byte b3 = (byte)Value.Hour;
            byte b4 = (byte)Value.Minute;
            byte b5 = (byte)Value.Second;
            byte b6 = (byte)(Value.DayOfWeek + 1);
            int value2 = Value.Millisecond * 1000000;
            byte[] bytes = BitConverter.GetBytes(value);
            Buffer[Pos] = bytes[1];
            Buffer[Pos + 1] = bytes[0];
            Buffer[Pos + 2] = b;
            Buffer[Pos + 3] = b2;
            Buffer[Pos + 4] = b6;
            Buffer[Pos + 5] = b3;
            Buffer[Pos + 6] = b4;
            Buffer[Pos + 7] = b5;
            S7.SetDIntAt(Buffer, Pos + 8, value2);
        }

        // Token: 0x06000040 RID: 64 RVA: 0x00002CB0 File Offset: 0x00000EB0
        public static string GetStringAt(byte[] Buffer, int Pos)
        {
            int count = (int)Buffer[Pos + 1];
            return Encoding.UTF8.GetString(Buffer, Pos + 2, count);
        }

        // Token: 0x06000041 RID: 65 RVA: 0x00002CD4 File Offset: 0x00000ED4
        public static void SetStringAt(byte[] Buffer, int Pos, int MaxLen, string Value)
        {
            int length = Value.Length;
            Buffer[Pos] = (byte)MaxLen;
            Buffer[Pos + 1] = (byte)length;
            Encoding.UTF8.GetBytes(Value, 0, length, Buffer, Pos + 2);
        }

        // Token: 0x06000042 RID: 66 RVA: 0x00002D06 File Offset: 0x00000F06
        public static string GetCharsAt(byte[] Buffer, int Pos, int Size)
        {
            return Encoding.UTF8.GetString(Buffer, Pos, Size);
        }

        // Token: 0x06000043 RID: 67 RVA: 0x00002D18 File Offset: 0x00000F18
        public static void SetCharsAt(byte[] Buffer, int Pos, string Value)
        {
            int num = Buffer.Length - Pos;
            if (num > Value.Length)
            {
                num = Value.Length;
            }
            Encoding.UTF8.GetBytes(Value, 0, num, Buffer, Pos);
        }

        // Token: 0x06000044 RID: 68 RVA: 0x00002D4B File Offset: 0x00000F4B
        public static int GetCounter(ushort Value)
        {
            return S7.BCDtoByte((byte)Value) * 100 + S7.BCDtoByte((byte)(Value >> 8));
        }

        // Token: 0x06000045 RID: 69 RVA: 0x00002D61 File Offset: 0x00000F61
        public static int GetCounterAt(ushort[] Buffer, int Index)
        {
            return S7.GetCounter(Buffer[Index]);
        }

        // Token: 0x06000046 RID: 70 RVA: 0x00002D6B File Offset: 0x00000F6B
        public static ushort ToCounter(int Value)
        {
            return (ushort)((int)S7.ByteToBCD(Value / 100) + ((int)S7.ByteToBCD(Value % 100) << 8));
        }

        // Token: 0x06000047 RID: 71 RVA: 0x00002D83 File Offset: 0x00000F83
        public static void SetCounterAt(ushort[] Buffer, int Pos, int Value)
        {
            Buffer[Pos] = S7.ToCounter(Value);
        }

        // Token: 0x0400005A RID: 90
        private static long bias = 621355968000000000L;
    }
}