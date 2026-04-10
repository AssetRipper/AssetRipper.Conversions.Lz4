using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_compress_generic_internal
{
	public unsafe static int Invoke(void* ctx, void* src, void* dst, void* srcSizePtr, int dstCapacity, int cLevel, int limit, int dict)
	{
		cParams_t cParams_t2 = default(cParams_t);
		unchecked
		{
			if ((uint)(*(int*)srcSizePtr) > 2113929216u)
			{
				return 0;
			}
			if (dstCapacity < 1)
			{
				return 0;
			}
			if (*(int*)srcSizePtr == 0)
			{
				*(sbyte*)dst = 0;
				return 1;
			}
			int num = *(int*)srcSizePtr;
			void** end = &((LZ4HC_CCtx_internal*)ctx)->end;
			*end = (byte*)(*end) + num;
			LZ4HC_getCLevelParams.Invoke(&cParams_t2, cLevel);
			int num2 = InstructionHelper.Select(((LZ4HC_CCtx_internal*)ctx)->favorDecSpeed != 0, 1, 0);
			int num3 = ((cParams_t2.strat != 0) ? ((cParams_t2.strat != 1) ? LZ4HC_compress_optimal.Invoke(favorDecSpeed: num2, dict: dict, fullUpdate: (cLevel >= 12) ? 1 : 0, limit: limit, sufficient_len: (uint)cParams_t2.targetLength, ctx: ctx, source: src, dst: dst, srcSizePtr: srcSizePtr, dstCapacity: dstCapacity, nbSearches: cParams_t2.nbSearches) : LZ4HC_compress_hashChain.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, cParams_t2.nbSearches, limit, dict)) : LZ4MID_compress.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, limit, dict));
			if (num3 <= 0)
			{
				((LZ4HC_CCtx_internal*)ctx)->dirty = 1;
			}
			return num3;
		}
	}
}
