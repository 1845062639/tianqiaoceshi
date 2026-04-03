using System;
using System.Runtime.InteropServices;

namespace Sharp7
{
	// Token: 0x02000004 RID: 4
	public static class S7Consts
	{
		// Token: 0x04000007 RID: 7
		public const int errTCPSocketCreation = 1;

		// Token: 0x04000008 RID: 8
		public const int errTCPConnectionTimeout = 2;

		// Token: 0x04000009 RID: 9
		public const int errTCPConnectionFailed = 3;

		// Token: 0x0400000A RID: 10
		public const int errTCPReceiveTimeout = 4;

		// Token: 0x0400000B RID: 11
		public const int errTCPDataReceive = 5;

		// Token: 0x0400000C RID: 12
		public const int errTCPSendTimeout = 6;

		// Token: 0x0400000D RID: 13
		public const int errTCPDataSend = 7;

		// Token: 0x0400000E RID: 14
		public const int errTCPConnectionReset = 8;

		// Token: 0x0400000F RID: 15
		public const int errTCPNotConnected = 9;

		// Token: 0x04000010 RID: 16
		public const int errTCPUnreachableHost = 10065;

		// Token: 0x04000011 RID: 17
		public const int errIsoConnect = 65536;

		// Token: 0x04000012 RID: 18
		public const int errIsoInvalidPDU = 196608;

		// Token: 0x04000013 RID: 19
		public const int errIsoInvalidDataSize = 262144;

		// Token: 0x04000014 RID: 20
		public const int errCliNegotiatingPDU = 1048576;

		// Token: 0x04000015 RID: 21
		public const int errCliInvalidParams = 2097152;

		// Token: 0x04000016 RID: 22
		public const int errCliJobPending = 3145728;

		// Token: 0x04000017 RID: 23
		public const int errCliTooManyItems = 4194304;

		// Token: 0x04000018 RID: 24
		public const int errCliInvalidWordLen = 5242880;

		// Token: 0x04000019 RID: 25
		public const int errCliPartialDataWritten = 6291456;

		// Token: 0x0400001A RID: 26
		public const int errCliSizeOverPDU = 7340032;

		// Token: 0x0400001B RID: 27
		public const int errCliInvalidPlcAnswer = 8388608;

		// Token: 0x0400001C RID: 28
		public const int errCliAddressOutOfRange = 9437184;

		// Token: 0x0400001D RID: 29
		public const int errCliInvalidTransportSize = 10485760;

		// Token: 0x0400001E RID: 30
		public const int errCliWriteDataSizeMismatch = 11534336;

		// Token: 0x0400001F RID: 31
		public const int errCliItemNotAvailable = 12582912;

		// Token: 0x04000020 RID: 32
		public const int errCliInvalidValue = 13631488;

		// Token: 0x04000021 RID: 33
		public const int errCliCannotStartPLC = 14680064;

		// Token: 0x04000022 RID: 34
		public const int errCliAlreadyRun = 15728640;

		// Token: 0x04000023 RID: 35
		public const int errCliCannotStopPLC = 16777216;

		// Token: 0x04000024 RID: 36
		public const int errCliCannotCopyRamToRom = 17825792;

		// Token: 0x04000025 RID: 37
		public const int errCliCannotCompress = 18874368;

		// Token: 0x04000026 RID: 38
		public const int errCliAlreadyStop = 19922944;

		// Token: 0x04000027 RID: 39
		public const int errCliFunNotAvailable = 20971520;

		// Token: 0x04000028 RID: 40
		public const int errCliUploadSequenceFailed = 22020096;

		// Token: 0x04000029 RID: 41
		public const int errCliInvalidDataSizeRecvd = 23068672;

		// Token: 0x0400002A RID: 42
		public const int errCliInvalidBlockType = 24117248;

		// Token: 0x0400002B RID: 43
		public const int errCliInvalidBlockNumber = 25165824;

		// Token: 0x0400002C RID: 44
		public const int errCliInvalidBlockSize = 26214400;

		// Token: 0x0400002D RID: 45
		public const int errCliNeedPassword = 30408704;

		// Token: 0x0400002E RID: 46
		public const int errCliInvalidPassword = 31457280;

		// Token: 0x0400002F RID: 47
		public const int errCliNoPasswordToSetOrClear = 32505856;

		// Token: 0x04000030 RID: 48
		public const int errCliJobTimeout = 33554432;

		// Token: 0x04000031 RID: 49
		public const int errCliPartialDataRead = 34603008;

		// Token: 0x04000032 RID: 50
		public const int errCliBufferTooSmall = 35651584;

		// Token: 0x04000033 RID: 51
		public const int errCliFunctionRefused = 36700160;

		// Token: 0x04000034 RID: 52
		public const int errCliDestroying = 37748736;

		// Token: 0x04000035 RID: 53
		public const int errCliInvalidParamNumber = 38797312;

		// Token: 0x04000036 RID: 54
		public const int errCliCannotChangeParam = 39845888;

		// Token: 0x04000037 RID: 55
		public const int errCliFunctionNotImplemented = 40894464;

		// Token: 0x04000038 RID: 56
		public const int p_u16_LocalPort = 1;

		// Token: 0x04000039 RID: 57
		public const int p_u16_RemotePort = 2;

		// Token: 0x0400003A RID: 58
		public const int p_i32_PingTimeout = 3;

		// Token: 0x0400003B RID: 59
		public const int p_i32_SendTimeout = 4;

		// Token: 0x0400003C RID: 60
		public const int p_i32_RecvTimeout = 5;

		// Token: 0x0400003D RID: 61
		public const int p_i32_WorkInterval = 6;

		// Token: 0x0400003E RID: 62
		public const int p_u16_SrcRef = 7;

		// Token: 0x0400003F RID: 63
		public const int p_u16_DstRef = 8;

		// Token: 0x04000040 RID: 64
		public const int p_u16_SrcTSap = 9;

		// Token: 0x04000041 RID: 65
		public const int p_i32_PDURequest = 10;

		// Token: 0x04000042 RID: 66
		public const int p_i32_MaxClients = 11;

		// Token: 0x04000043 RID: 67
		public const int p_i32_BSendTimeout = 12;

		// Token: 0x04000044 RID: 68
		public const int p_i32_BRecvTimeout = 13;

		// Token: 0x04000045 RID: 69
		public const int p_u32_RecoveryTime = 14;

		// Token: 0x04000046 RID: 70
		public const int p_u32_KeepAliveTime = 15;

		// Token: 0x04000047 RID: 71
		public const byte S7AreaPE = 129;

		// Token: 0x04000048 RID: 72
		public const byte S7AreaPA = 130;

		// Token: 0x04000049 RID: 73
		public const byte S7AreaMK = 131;

		// Token: 0x0400004A RID: 74
		public const byte S7AreaDB = 132;

		// Token: 0x0400004B RID: 75
		public const byte S7AreaCT = 28;

		// Token: 0x0400004C RID: 76
		public const byte S7AreaTM = 29;

		// Token: 0x0400004D RID: 77
		public const int S7WLBit = 1;

		// Token: 0x0400004E RID: 78
		public const int S7WLByte = 2;

		// Token: 0x0400004F RID: 79
		public const int S7WLChar = 3;

		// Token: 0x04000050 RID: 80
		public const int S7WLWord = 4;

		// Token: 0x04000051 RID: 81
		public const int S7WLInt = 5;

		// Token: 0x04000052 RID: 82
		public const int S7WLDWord = 6;

		// Token: 0x04000053 RID: 83
		public const int S7WLDInt = 7;

		// Token: 0x04000054 RID: 84
		public const int S7WLReal = 8;

		// Token: 0x04000055 RID: 85
		public const int S7WLCounter = 28;

		// Token: 0x04000056 RID: 86
		public const int S7WLTimer = 29;

		// Token: 0x04000057 RID: 87
		public const int S7CpuStatusUnknown = 0;

		// Token: 0x04000058 RID: 88
		public const int S7CpuStatusRun = 8;

		// Token: 0x04000059 RID: 89
		public const int S7CpuStatusStop = 4;

		// Token: 0x02000015 RID: 21
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct S7Tag
		{
			// Token: 0x040002C0 RID: 704
			public int Area;

			// Token: 0x040002C1 RID: 705
			public int DBNumber;

			// Token: 0x040002C2 RID: 706
			public int Start;

			// Token: 0x040002C3 RID: 707
			public int Elements;

			// Token: 0x040002C4 RID: 708
			public int WordLen;
		}
	}
}
