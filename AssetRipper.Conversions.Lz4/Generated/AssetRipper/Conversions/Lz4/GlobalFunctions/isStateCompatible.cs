using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class isStateCompatible
{
	public unsafe static int Invoke(void* ctx1, void* ctx2)
	{
		LZ4HC_match_t lZ4HC_match_t = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t2 = default(LZ4HC_match_t);
		unchecked
		{
			LZ4HC_getCLevelParams.Invoke(&lZ4HC_match_t, ((LZ4HC_CCtx_internal*)ctx1)->compressionLevel);
			int num = ((lZ4HC_match_t.strat == 0) ? 1 : 0);
			LZ4HC_getCLevelParams.Invoke(&lZ4HC_match_t2, ((LZ4HC_CCtx_internal*)ctx2)->compressionLevel);
			return ((((uint)num ^ ((lZ4HC_match_t2.strat == 0) ? 1u : 0u)) != 0) ? 1 : 0) ^ -1;
		}
	}
}
