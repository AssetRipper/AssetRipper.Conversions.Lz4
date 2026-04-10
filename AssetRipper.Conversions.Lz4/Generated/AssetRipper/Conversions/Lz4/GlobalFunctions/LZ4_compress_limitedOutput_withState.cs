namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_limitedOutput_withState
{
	public unsafe static int Invoke(void* state, void* src, void* dst, int srcSize, int dstSize)
	{
		return LZ4_compress_fast_extState.Invoke(state, src, dst, srcSize, dstSize, 1);
	}
}
