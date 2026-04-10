using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_InsertAndGetWiderMatch
{
	public unsafe static void Invoke([MangledName("agg.result")] cParams_t* agg_result, void* hc4, void* ip, void* iLowLimit, void* iHighLimit, int longest, int maxNbAttempts, int patternAnalysis, int chainSwap, int dict, int favorDecSpeed)
	{
		int num = longest;
		unchecked
		{
			void* chainTable = &((LZ4HC_CCtx_internal*)hc4)->chainTable;
			void* hashTable = &((LZ4HC_CCtx_internal*)hc4)->hashTable;
			void* dictCtx = ((LZ4HC_CCtx_internal*)hc4)->dictCtx;
			void* prefixStart = ((LZ4HC_CCtx_internal*)hc4)->prefixStart;
			int dictLimit = ((LZ4HC_CCtx_internal*)hc4)->dictLimit;
			int num2 = (int)((long)ip - (long)prefixStart) + dictLimit;
			int num3 = (((uint)(((LZ4HC_CCtx_internal*)hc4)->lowLimit + 65536) > (uint)num2) ? 1 : 0);
			int num4 = ((num3 == 0) ? (num2 - 65535) : ((LZ4HC_CCtx_internal*)hc4)->lowLimit);
			void* dictStart = ((LZ4HC_CCtx_internal*)hc4)->dictStart;
			int lowLimit = ((LZ4HC_CCtx_internal*)hc4)->lowLimit;
			void* ptr = (byte*)dictStart + (uint)dictLimit + (0L - (long)(uint)lowLimit);
			int num5 = (int)((long)ip - (long)iLowLimit);
			int num6 = maxNbAttempts;
			int num7 = 0;
			int num8 = LZ4_read32_7.Invoke(ip);
			int num9 = 0;
			long num10 = 0L;
			int strat = 0;
			int targetLength = 0;
			LZ4HC_Insert.Invoke(hc4, ip);
			int num11 = ((int*)hashTable)[(uint)LZ4HC_hashPtr.Invoke(ip)];
			while ((uint)num11 >= (uint)num4 && num6 > 0)
			{
				int num12 = 0;
				num6 = checked(num6 + -1);
				if (favorDecSpeed == 0 || (uint)(num2 - num11) >= 8u)
				{
					if ((uint)num11 >= (uint)dictLimit)
					{
						void* ptr2 = (byte*)prefixStart + (uint)(num11 - dictLimit);
						if ((ushort)LZ4_read16_8.Invoke((byte*)iLowLimit + num + -1) == (ushort)LZ4_read16_8.Invoke((byte*)ptr2 + -num5 + num + -1) && LZ4_read32_7.Invoke(ptr2) == num8)
						{
							int num13 = ((num5 != 0) ? LZ4HC_countBack.Invoke(ip, ptr2, iLowLimit, prefixStart) : 0);
							checked
							{
								num12 = 4 + unchecked(LZ4_count_9.Invoke((byte*)ip + 4, (byte*)ptr2 + 4, iHighLimit)) - num13;
							}
							if (num12 > num)
							{
								num = num12;
								strat = num2 - num11;
								targetLength = num13;
							}
						}
					}
					else
					{
						void* ptr3 = (byte*)dictStart + (uint)(num11 - lowLimit);
						if ((uint)num11 <= (uint)(dictLimit - 4) && LZ4_read32_7.Invoke(ptr3) == num8)
						{
							void* ptr4 = (byte*)ip + (uint)(dictLimit - num11);
							if (ptr4 > iHighLimit)
							{
								ptr4 = iHighLimit;
							}
							checked
							{
								num12 = unchecked(LZ4_count_9.Invoke((byte*)ip + 4, (byte*)ptr3 + 4, ptr4)) + 4;
							}
							if ((byte*)ip + num12 == ptr4 && ptr4 < iHighLimit)
							{
								num12 += LZ4_count_9.Invoke((byte*)ip + num12, prefixStart, iHighLimit);
							}
							int num14 = ((num5 != 0) ? LZ4HC_countBack.Invoke(ip, ptr3, iLowLimit, dictStart) : 0);
							num12 = checked(num12 - num14);
							if (num12 > num)
							{
								num = num12;
								strat = num2 - num11;
								targetLength = num14;
							}
						}
					}
				}
				if (chainSwap != 0 && num12 == num && (uint)(num11 + num) <= (uint)num2)
				{
					int num15 = 1;
					int num16 = checked(num - 4 + 1);
					int num17 = 16;
					int num19;
					for (int i = 0; i < num16; i = checked(i + num19))
					{
						int num18 = (ushort)((short*)chainTable)[(ushort)(short)(num11 + i)];
						num19 = checked(num17++) >> 4;
						if ((uint)num18 > (uint)num15)
						{
							num15 = num18;
							num7 = i;
							num17 = 16;
						}
					}
					if ((uint)num15 > 1u)
					{
						if ((uint)num15 > (uint)num11)
						{
							break;
						}
						num11 -= num15;
						continue;
					}
				}
				int num20 = (ushort)((short*)chainTable)[(ushort)(short)num11];
				if (patternAnalysis != 0 && num20 == 1 && num7 == 0)
				{
					int num21 = num11 - 1;
					if (num9 == 0)
					{
						if ((num8 & 0xFFFF) == num8 >>> 16 && (num8 & 0xFF) == num8 >>> 24)
						{
							num9 = 2;
							num10 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ip + 4, iHighLimit, num8) + 4L;
						}
						else
						{
							num9 = 1;
						}
					}
					if (num9 == 2 && (uint)num21 >= (uint)num4 && LZ4HC_protectDictEnd.Invoke(dictLimit, num21) != 0)
					{
						int num22 = (((uint)num21 < (uint)dictLimit) ? 1 : 0);
						void* ptr5 = ((num22 == 0) ? ((byte*)prefixStart + (uint)(num21 - dictLimit)) : ((byte*)dictStart + (uint)(num21 - lowLimit)));
						if (LZ4_read32_7.Invoke(ptr5) == num8)
						{
							void* ptr6 = ((num22 == 0) ? iHighLimit : ptr);
							long num23 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr5 + 4, ptr6, num8) + 4L;
							if (num22 != 0 && (byte*)ptr5 + num23 == ptr6)
							{
								num23 += (uint)LZ4HC_countPattern.Invoke(prefixStart, iHighLimit, LZ4HC_rotatePattern.Invoke(num23, num8));
							}
							long num24 = (uint)LZ4HC_reverseCountPattern.Invoke(ptr5, (num22 == 0) ? prefixStart : dictStart, num8);
							if (num22 == 0 && (byte*)ptr5 + -num24 == prefixStart && (uint)lowLimit < (uint)dictLimit)
							{
								num24 += (uint)LZ4HC_reverseCountPattern.Invoke(ptr, dictStart, LZ4HC_rotatePattern.Invoke((uint)checked(-unchecked((int)num24)), num8));
							}
							num24 = (uint)(num21 - (((uint)(num21 - (int)num24) <= (uint)num4) ? num4 : (num21 - (int)num24)));
							long num25 = num24 + num23;
							if ((ulong)num25 >= (ulong)num10 && (ulong)num23 <= (ulong)num10)
							{
								int num26 = num21 + (int)num23 - (int)num10;
								num11 = ((LZ4HC_protectDictEnd.Invoke(dictLimit, num26) == 0) ? dictLimit : num26);
								continue;
							}
							int num27 = num21 - (int)num24;
							if (LZ4HC_protectDictEnd.Invoke(dictLimit, num27) == 0)
							{
								num11 = dictLimit;
								continue;
							}
							num11 = num27;
							if (num5 != 0)
							{
								continue;
							}
							long num28 = (((ulong)num25 >= (ulong)num10) ? num10 : num25);
							if ((ulong)num < (ulong)num28)
							{
								if ((ulong)((long)ip - (long)prefixStart + (uint)dictLimit - (uint)num11) > 65535uL)
								{
									break;
								}
								num = (int)num28;
								strat = num2 - num11;
							}
							int num29 = (ushort)((short*)chainTable)[(ushort)(short)num11];
							if ((uint)num29 > (uint)num11)
							{
								break;
							}
							num11 -= num29;
							continue;
						}
					}
				}
				num11 -= (ushort)((short*)chainTable)[(ushort)(short)(num11 + num7)];
			}
			if (dict == 1 && num6 > 0 && num3 != 0)
			{
				long num30 = (long)((LZ4HC_CCtx_internal*)dictCtx)->end - (long)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit;
				int num31 = ((int*)(&((LZ4HC_CCtx_internal*)dictCtx)->hashTable))[(uint)LZ4HC_hashPtr.Invoke(ip)];
				num11 = num31 + num4 - (int)num30;
				if (num31 == 0)
				{
				}
				while ((uint)(num2 - num11) <= 65535u)
				{
					int num32 = num6;
					num6 = checked(num32 + -1);
					if (num32 == 0)
					{
						break;
					}
					void* ptr7 = (byte*)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit) + (uint)num31;
					if (LZ4_read32_7.Invoke(ptr7) == num8)
					{
						void* ptr8 = (byte*)ip + (num30 - (uint)num31);
						if (ptr8 > iHighLimit)
						{
							ptr8 = iHighLimit;
						}
						int num34;
						int num33;
						checked
						{
							num33 = unchecked(LZ4_count_9.Invoke((byte*)ip + 4, (byte*)ptr7 + 4, ptr8)) + 4;
							num34 = ((num5 != 0) ? LZ4HC_countBack.Invoke(ip, ptr7, iLowLimit, unchecked((LZ4HC_CCtx_internal*)dictCtx)->prefixStart) : 0);
							num33 -= num34;
						}
						if (num33 > num)
						{
							num = num33;
							strat = num2 - num11;
							targetLength = num34;
						}
					}
					int num35 = (ushort)((short*)(&((LZ4HC_CCtx_internal*)dictCtx)->chainTable))[(ushort)(short)num31];
					num31 -= num35;
					num11 -= num35;
				}
			}
			agg_result->nbSearches = num;
			agg_result->strat = strat;
			agg_result->targetLength = targetLength;
		}
	}
}
