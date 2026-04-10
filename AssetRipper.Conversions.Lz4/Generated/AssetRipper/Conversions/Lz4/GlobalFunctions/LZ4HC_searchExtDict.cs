using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_searchExtDict
{
	public unsafe static void Invoke([MangledName("agg.result")] cParams_t* agg_result, void* ip, int ipIndex, void* iLowLimit, void* iHighLimit, void* dictCtx, int gDictEndIndex, int currentBestML, int nbAttempts)
	{
		int num = nbAttempts;
		int num2 = currentBestML;
		unchecked
		{
			long num3 = (long)((LZ4HC_CCtx_internal*)dictCtx)->end - (long)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit;
			int num4 = ((int*)(&((LZ4HC_CCtx_internal*)dictCtx)->hashTable))[(uint)LZ4HC_hashPtr.Invoke(ip)];
			int num5 = num4 + gDictEndIndex - (int)num3;
			int strat = 0;
			int targetLength = 0;
			if (num4 == 0)
			{
			}
			while ((uint)(ipIndex - num5) <= 65535u)
			{
				int num6 = num;
				num = checked(num6 + -1);
				if (num6 == 0)
				{
					break;
				}
				void* ptr = (byte*)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit) + (uint)num4;
				if (LZ4_read32_7.Invoke(ptr) == LZ4_read32_7.Invoke(ip))
				{
					void* ptr2 = (byte*)ip + (num3 - (uint)num4);
					if (ptr2 > iHighLimit)
					{
						ptr2 = iHighLimit;
					}
					int num8;
					int num7;
					checked
					{
						num7 = unchecked(LZ4_count_9.Invoke((byte*)ip + 4, (byte*)ptr + 4, ptr2)) + 4;
						num8 = ((ip > iLowLimit) ? LZ4HC_countBack.Invoke(ip, ptr, iLowLimit, unchecked((LZ4HC_CCtx_internal*)dictCtx)->prefixStart) : 0);
						num7 -= num8;
					}
					if (num7 > num2)
					{
						num2 = num7;
						strat = ipIndex - num5;
						targetLength = num8;
					}
				}
				int num9 = (ushort)((short*)(&((LZ4HC_CCtx_internal*)dictCtx)->chainTable))[(ushort)(short)num4];
				num4 -= num9;
				num5 -= num9;
			}
			agg_result->nbSearches = num2;
			agg_result->strat = strat;
			agg_result->targetLength = targetLength;
		}
	}
}
