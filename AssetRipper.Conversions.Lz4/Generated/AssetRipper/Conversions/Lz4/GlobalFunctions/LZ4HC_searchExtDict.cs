using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_searchExtDict
{
	public unsafe static void Invoke([MangledName("agg.result")] LZ4HC_match_t* agg_result, void* ip, int ipIndex, void* iLowLimit, void* iHighLimit, void* dictCtx, int gDictEndIndex, int currentBestML, int nbAttempts)
	{
		int num = 0;
		int num2 = 0;
		int num3 = nbAttempts;
		int num4 = currentBestML;
		unchecked
		{
			long num5 = (long)((LZ4HC_CCtx_internal*)dictCtx)->end - (long)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit;
			int num6 = ((int*)(&((LZ4HC_CCtx_internal*)dictCtx)->hashTable))[(uint)LZ4HC_hashPtr.Invoke(ip)];
			int num7 = num6 + gDictEndIndex - (int)num5;
			int strat = 0;
			int targetLength = 0;
			if (num6 == 0)
			{
			}
			int num23;
			for (; (uint)(ipIndex - num7) <= 65535u; num23 = (ushort)((short*)(&((LZ4HC_CCtx_internal*)dictCtx)->chainTable))[(ushort)(short)num6], num6 -= num23, num7 -= num23)
			{
				int num8 = num3;
				num3 = checked(num8 + -1);
				if (num8 == 0)
				{
					break;
				}
				void* ptr = (byte*)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit) + (uint)num6;
				if (LZ4_read32_2.Invoke(ptr) != LZ4_read32_2.Invoke(ip))
				{
					continue;
				}
				void* ptr2 = (byte*)ip + (num5 - (uint)num6);
				if (ptr2 > iHighLimit)
				{
					ptr2 = iHighLimit;
				}
				void* intPtr = ptr2;
				sbyte* ptr3 = (sbyte*)ptr + 4;
				sbyte* ptr4 = (sbyte*)ip + 4;
				void* ptr5 = intPtr;
				void* ptr6 = ptr3;
				void* ptr7 = ptr4;
				void* ptr8 = ptr7;
				int num10;
				if (ptr7 < (byte*)ptr5 + -7)
				{
					long num9 = LZ4_read_ARCH_5.Invoke(ptr6) ^ LZ4_read_ARCH_5.Invoke(ptr7);
					if (num9 != 0L)
					{
						num10 = LZ4_NbCommonBytes_6.Invoke(num9);
						goto IL_02dd;
					}
					ptr7 = (byte*)ptr7 + 8;
					ptr6 = (byte*)ptr6 + 8;
				}
				while (true)
				{
					if (ptr7 < (byte*)ptr5 + -7)
					{
						long num11 = LZ4_read_ARCH_5.Invoke(ptr6) ^ LZ4_read_ARCH_5.Invoke(ptr7);
						if (num11 == 0L)
						{
							ptr7 = (byte*)ptr7 + 8;
							ptr6 = (byte*)ptr6 + 8;
							continue;
						}
						num10 = (int)((long)((byte*)ptr7 + (uint)LZ4_NbCommonBytes_6.Invoke(num11)) - (long)ptr8);
						break;
					}
					if (ptr7 < (byte*)ptr5 + -3 && LZ4_read32_2.Invoke(ptr6) == LZ4_read32_2.Invoke(ptr7))
					{
						ptr7 = (byte*)ptr7 + 4;
						ptr6 = (byte*)ptr6 + 4;
					}
					if (ptr7 < (byte*)ptr5 + -1 && (ushort)LZ4_read16_3.Invoke(ptr6) == (ushort)LZ4_read16_3.Invoke(ptr7))
					{
						ptr7 = (byte*)ptr7 + 2;
						ptr6 = (byte*)ptr6 + 2;
					}
					if (ptr7 < ptr5 && (byte)(*(sbyte*)ptr6) == (byte)(*(sbyte*)ptr7))
					{
						ptr7 = (byte*)ptr7 + 1;
					}
					num10 = (int)((long)ptr7 - (long)ptr8);
					break;
				}
				goto IL_02dd;
				IL_02dd:
				int num12 = checked(num10 + 4);
				int num21;
				if (ip > iLowLimit)
				{
					void* prefixStart = ((LZ4HC_CCtx_internal*)dictCtx)->prefixStart;
					void* ptr9 = iLowLimit;
					void* ptr10 = ptr;
					void* ptr11 = ip;
					void* ptr12 = prefixStart;
					void* ptr13 = ptr9;
					void* ptr14 = ptr10;
					void* ptr15 = ptr11;
					int i = 0;
					int num13 = (int)(((long)ptr13 - (long)ptr15 <= (long)ptr12 - (long)ptr14) ? ((long)ptr12 - (long)ptr14) : ((long)ptr13 - (long)ptr15));
					int num20;
					while (true)
					{
						checked
						{
							if (i - num13 > 3)
							{
								int num14 = unchecked(LZ4_read32_2.Invoke((byte*)ptr15 + i + -4) ^ LZ4_read32_2.Invoke((byte*)ptr14 + i + -4));
								if (num14 != 0)
								{
									int num15 = i;
									int num16 = num14;
									int num18;
									if (LZ4_isLittleEndian_4.Invoke() != 0)
									{
										int num17 = num16;
										if (num17 != 0)
										{
											num = 31 - llvm_ctlz_i32.Invoke(num17, parameter_1: true);
										}
										num18 = unchecked(31 - num) >>> 3;
									}
									else
									{
										int num19 = num16;
										if (num19 != 0)
										{
											num2 = llvm_cttz_i32.Invoke(num19, parameter_1: true);
										}
										num18 = num2 >>> 3;
									}
									num20 = num15 - num18;
									break;
								}
								i -= 4;
								continue;
							}
						}
						for (; i > num13 && (byte)((sbyte*)ptr15)[checked(i - 1)] == (byte)((sbyte*)ptr14)[checked(i - 1)]; i = checked(i + -1))
						{
						}
						num20 = i;
						break;
					}
					num21 = num20;
				}
				else
				{
					num21 = 0;
				}
				int num22 = num21;
				num12 = checked(num12 - num22);
				if (num12 > num4)
				{
					num4 = num12;
					strat = ipIndex - num7;
					targetLength = num22;
				}
			}
			agg_result->nbSearches = num4;
			agg_result->strat = strat;
			agg_result->targetLength = targetLength;
		}
	}
}
