using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4MID_searchHCDict
{
	public unsafe static readonly void* __pointer = PointerIndices.Register((delegate*<LZ4HC_match_t*, void*, int, void*, void*, int, void>)(&Invoke));

	public unsafe static void Invoke([MangledName("agg.result")] LZ4HC_match_t* agg_result, void* ip, int ipIndex, void* iHighLimit, void* dictCtx, int gDictEndIndex)
	{
		LZ4HC_searchExtDict.Invoke(agg_result, ip, ipIndex, ip, iHighLimit, dictCtx, gDictEndIndex, 3, 2);
	}
}
