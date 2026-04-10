namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compressHC_continue
{
	public unsafe static int Invoke(void* ctx, void* src, void* dst, int srcSize)
	{
		return LZ4_compress_HC_continue.Invoke(ctx, src, dst, srcSize, LZ4_compressBound.Invoke(srcSize));
	}
}
