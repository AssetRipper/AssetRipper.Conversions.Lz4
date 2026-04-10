namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_default
{
	public unsafe static int Invoke(void* src, void* dst, int srcSize, int dstCapacity)
	{
		return LZ4_compress_fast.Invoke(src, dst, srcSize, dstCapacity, 1);
	}
}
