namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_HC_extStateHC_fastReset
{
	public unsafe static int Invoke(void* state, void* src, void* dst, int srcSize, int dstCapacity, int compressionLevel)
	{
		int isize = 0;
		isize = srcSize;
		if (LZ4_isAligned_1.Invoke(state, LZ4_streamHC_t_alignment.Invoke()) == 0)
		{
			return 0;
		}
		LZ4_resetStreamHC_fast.Invoke(state, compressionLevel);
		LZ4HC_init_internal.Invoke(state, src);
		if (dstCapacity < LZ4_compressBound.Invoke(isize))
		{
			return LZ4HC_compress_generic.Invoke(state, src, dst, &isize, dstCapacity, compressionLevel, 1);
		}
		return LZ4HC_compress_generic.Invoke(state, src, dst, &isize, dstCapacity, compressionLevel, 0);
	}
}
