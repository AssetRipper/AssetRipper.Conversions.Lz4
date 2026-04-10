namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_withState
{
	public unsafe static int Invoke(void* state, void* src, void* dst, int srcSize)
	{
		return LZ4_compress_fast_extState.Invoke(state, src, dst, srcSize, LZ4_compressBound.Invoke(srcSize), 1);
	}
}
