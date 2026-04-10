namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_compress_generic_noDictCtx
{
	public unsafe static int Invoke(void* ctx, void* src, void* dst, void* srcSizePtr, int dstCapacity, int cLevel, int limit)
	{
		return LZ4HC_compress_generic_internal.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, cLevel, limit, 0);
	}
}
