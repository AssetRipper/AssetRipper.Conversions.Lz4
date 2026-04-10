using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_FindLongerMatch
{
	public unsafe static void Invoke([MangledName("agg.result")] cParams_t* agg_result, void* ctx, void* ip, void* iHighLimit, int minLen, int nbSearches, int dict, int favorDecSpeed)
	{
		cParams_t cParams_t2 = default(cParams_t);
		cParams_t cParams_t3 = default(cParams_t);
		llvm_memset_p0_i64.Invoke(&cParams_t2, 0, 12L, isVolatile: false);
		LZ4HC_InsertAndGetWiderMatch.Invoke(&cParams_t3, ctx, ip, ip, iHighLimit, minLen, nbSearches, 1, 1, dict, favorDecSpeed);
		if (cParams_t3.nbSearches <= minLen)
		{
			llvm_memcpy_p0_p0_i64.Invoke(agg_result, &cParams_t2, 12L, isVolatile: false);
			return;
		}
		if (favorDecSpeed != 0 && ((cParams_t3.nbSearches > 18) & (cParams_t3.nbSearches <= 36)))
		{
			cParams_t3.nbSearches = 18;
		}
		llvm_memcpy_p0_p0_i64.Invoke(agg_result, &cParams_t3, 12L, isVolatile: false);
	}
}
