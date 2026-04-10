using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_getCLevelParams
{
	public unsafe static void Invoke([MangledName("agg.result")] LZ4HC_match_t* agg_result, int cLevel)
	{
		int num = cLevel;
		if (num < 1)
		{
			num = 9;
		}
		llvm_memcpy_p0_p0_i64.Invoke(agg_result, unchecked((byte*)k_clTable.Pointer + (nint)((12 >= num) ? num : 12) * (nint)sizeof(LZ4HC_match_t)), 12L, isVolatile: false);
	}
}
