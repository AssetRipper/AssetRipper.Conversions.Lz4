namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_limitedOutput_continue
{
	public unsafe static int Invoke(void* LZ4_stream, void* src, void* dst, int srcSize, int dstCapacity)
	{
		return LZ4_compress_fast_continue.Invoke(LZ4_stream, src, dst, srcSize, dstCapacity, 1);
	}
}
