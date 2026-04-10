namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compressHC_limitedOutput
{
	public unsafe static int Invoke(void* src, void* dst, int srcSize, int maxDstSize)
	{
		return LZ4_compress_HC.Invoke(src, dst, srcSize, maxDstSize, 0);
	}
}
