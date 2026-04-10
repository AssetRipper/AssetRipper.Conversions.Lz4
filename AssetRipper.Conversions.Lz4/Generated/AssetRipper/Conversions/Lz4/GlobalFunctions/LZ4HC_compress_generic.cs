using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_compress_generic
{
	public unsafe static int Invoke(void* ctx, void* src, void* dst, void* srcSizePtr, int dstCapacity, int cLevel, int limit)
	{
		if (unchecked((LZ4HC_CCtx_internal*)ctx)->dictCtx == null)
		{
			return LZ4HC_compress_generic_noDictCtx.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, cLevel, limit);
		}
		return LZ4HC_compress_generic_dictCtx.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, cLevel, limit);
	}
}
