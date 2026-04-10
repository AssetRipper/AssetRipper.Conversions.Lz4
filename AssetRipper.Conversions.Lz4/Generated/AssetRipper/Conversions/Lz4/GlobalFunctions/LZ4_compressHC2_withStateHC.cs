namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compressHC2_withStateHC
{
	public unsafe static int Invoke(void* state, void* src, void* dst, int srcSize, int cLevel)
	{
		return LZ4_compress_HC_extStateHC.Invoke(state, src, dst, srcSize, LZ4_compressBound.Invoke(srcSize), cLevel);
	}
}
