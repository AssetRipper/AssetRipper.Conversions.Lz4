using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class isStateCompatible
{
	public unsafe static int Invoke(void* ctx1, void* ctx2)
	{
		cParams_t cParams_t2 = default(cParams_t);
		cParams_t cParams_t3 = default(cParams_t);
		unchecked
		{
			LZ4HC_getCLevelParams.Invoke(&cParams_t2, ((LZ4HC_CCtx_internal*)ctx1)->compressionLevel);
			int num = ((cParams_t2.strat == 0) ? 1 : 0);
			LZ4HC_getCLevelParams.Invoke(&cParams_t3, ((LZ4HC_CCtx_internal*)ctx2)->compressionLevel);
			return ((((uint)num ^ ((cParams_t3.strat == 0) ? 1u : 0u)) != 0) ? 1 : 0) ^ -1;
		}
	}
}
