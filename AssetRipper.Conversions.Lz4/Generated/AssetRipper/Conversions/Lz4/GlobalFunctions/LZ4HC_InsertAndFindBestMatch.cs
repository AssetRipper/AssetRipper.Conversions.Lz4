using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_InsertAndFindBestMatch
{
	public unsafe static void Invoke([MangledName("agg.result")] cParams_t* agg_result, void* hc4, void* ip, void* iLimit, int maxNbAttempts, int patternAnalysis, int dict)
	{
		LZ4HC_InsertAndGetWiderMatch.Invoke(agg_result, hc4, ip, ip, iLimit, 3, maxNbAttempts, patternAnalysis, 0, dict, 0);
	}
}
