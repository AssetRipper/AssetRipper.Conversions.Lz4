using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class select_searchDict_function
{
	public unsafe static void* Invoke(void* dictCtx)
	{
		LZ4HC_match_t lZ4HC_match_t = default(LZ4HC_match_t);
		if (dictCtx == null)
		{
			return null;
		}
		LZ4HC_getCLevelParams.Invoke(&lZ4HC_match_t, unchecked((LZ4HC_CCtx_internal*)dictCtx)->compressionLevel);
		if (lZ4HC_match_t.strat == 0)
		{
			return LZ4MID_searchExtDict.__pointer;
		}
		return LZ4MID_searchHCDict.__pointer;
	}
}
