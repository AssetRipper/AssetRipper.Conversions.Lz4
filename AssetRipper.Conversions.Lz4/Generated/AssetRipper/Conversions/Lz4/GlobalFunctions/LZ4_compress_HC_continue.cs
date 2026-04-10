namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_HC_continue
{
	public unsafe static int Invoke(void* LZ4_streamHCPtr, void* src, void* dst, int srcSize, int dstCapacity)
	{
		int isize = 0;
		isize = srcSize;
		if (dstCapacity < LZ4_compressBound.Invoke(isize))
		{
			return LZ4_compressHC_continue_generic.Invoke(LZ4_streamHCPtr, src, dst, &isize, dstCapacity, 1);
		}
		return LZ4_compressHC_continue_generic.Invoke(LZ4_streamHCPtr, src, dst, &isize, dstCapacity, 0);
	}
}
