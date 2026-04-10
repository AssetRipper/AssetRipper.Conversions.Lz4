namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_HC_extStateHC
{
	public unsafe static int Invoke(void* state, void* src, void* dst, int srcSize, int dstCapacity, int compressionLevel)
	{
		if (LZ4_initStreamHC.Invoke(state, 262200L) == null)
		{
			return 0;
		}
		return LZ4_compress_HC_extStateHC_fastReset.Invoke(state, src, dst, srcSize, dstCapacity, compressionLevel);
	}
}
