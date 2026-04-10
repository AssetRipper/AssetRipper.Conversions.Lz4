namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compressHC_limitedOutput_continue
{
	public unsafe static int Invoke(void* ctx, void* src, void* dst, int srcSize, int maxDstSize)
	{
		return LZ4_compress_HC_continue.Invoke(ctx, src, dst, srcSize, maxDstSize);
	}
}
