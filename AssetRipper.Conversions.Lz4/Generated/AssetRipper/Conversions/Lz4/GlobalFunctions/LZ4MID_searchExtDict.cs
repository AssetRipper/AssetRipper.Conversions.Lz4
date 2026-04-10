using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4MID_searchExtDict
{
	public unsafe static readonly void* __pointer = PointerIndices.Register((delegate*<cParams_t*, void*, int, void*, void*, int, void>)(&Invoke));

	public unsafe static void Invoke([MangledName("agg.result")] cParams_t* agg_result, void* ip, int ipIndex, void* iHighLimit, void* dictCtx, int gDictEndIndex)
	{
		unchecked
		{
			long num = (long)((LZ4HC_CCtx_internal*)dictCtx)->end - (long)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit;
			void* hashTable = &((LZ4HC_CCtx_internal*)dictCtx)->hashTable;
			int num2 = ((int*)((byte*)hashTable + 65536))[(uint)LZ4MID_hash8Ptr.Invoke(ip)];
			int num3 = num2 + gDictEndIndex - (int)num;
			if ((uint)(ipIndex - num3) <= 65535u)
			{
				int num4 = LZ4_count_9.Invoke(ip, (byte*)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit) + (uint)num2, (byte*)ip + (((ulong)(num - (uint)num2) >= (ulong)((long)iHighLimit - (long)ip)) ? ((long)iHighLimit - (long)ip) : (num - (uint)num2)));
				if (num4 >= 4)
				{
					agg_result->nbSearches = num4;
					agg_result->strat = ipIndex - num3;
					agg_result->targetLength = 0;
					return;
				}
			}
			int num5 = ((int*)hashTable)[(uint)LZ4MID_hash4Ptr.Invoke(ip)];
			int num6 = num5 + gDictEndIndex - (int)num;
			if ((uint)(ipIndex - num6) <= 65535u)
			{
				int num7 = LZ4_count_9.Invoke(ip, (byte*)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit) + (uint)num5, (byte*)ip + (((ulong)(num - (uint)num5) >= (ulong)((long)iHighLimit - (long)ip)) ? ((long)iHighLimit - (long)ip) : (num - (uint)num5)));
				if (num7 >= 4)
				{
					agg_result->nbSearches = num7;
					agg_result->strat = ipIndex - num6;
					agg_result->targetLength = 0;
					return;
				}
			}
			llvm_memset_p0_i64.Invoke(agg_result, 0, 12L, isVolatile: false);
		}
	}
}
