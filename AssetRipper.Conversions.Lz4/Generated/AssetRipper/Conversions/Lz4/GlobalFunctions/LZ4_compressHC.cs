namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compressHC
{
	public unsafe static int Invoke(void* src, void* dst, int srcSize)
	{
		return LZ4_compress_HC.Invoke(src, dst, srcSize, LZ4_compressBound.Invoke(srcSize), 0);
	}
}
