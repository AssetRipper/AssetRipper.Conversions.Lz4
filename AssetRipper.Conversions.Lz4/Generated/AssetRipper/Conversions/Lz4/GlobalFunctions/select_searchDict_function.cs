using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class select_searchDict_function
{
	public unsafe static void* Invoke(void* dictCtx)
	{
		cParams_t cParams_t2 = default(cParams_t);
		if (dictCtx == null)
		{
			return null;
		}
		LZ4HC_getCLevelParams.Invoke(&cParams_t2, unchecked((LZ4HC_CCtx_internal*)dictCtx)->compressionLevel);
		if (cParams_t2.strat == 0)
		{
			return LZ4MID_searchExtDict.__pointer;
		}
		return LZ4MID_searchHCDict.__pointer;
	}
}
