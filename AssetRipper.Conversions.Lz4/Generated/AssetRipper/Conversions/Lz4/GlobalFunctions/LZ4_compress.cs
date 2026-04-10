namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress
{
	public unsafe static int Invoke(void* src, void* dest, int srcSize)
	{
		return LZ4_compress_default.Invoke(src, dest, srcSize, LZ4_compressBound.Invoke(srcSize));
	}
}
