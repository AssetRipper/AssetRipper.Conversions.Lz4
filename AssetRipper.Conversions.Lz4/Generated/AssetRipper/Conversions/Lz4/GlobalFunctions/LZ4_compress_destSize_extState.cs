namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_destSize_extState
{
	public unsafe static int Invoke(void* state, void* src, void* dst, void* srcSizePtr, int targetDstSize, int acceleration)
	{
		int result = LZ4_compress_destSize_extState_internal.Invoke(state, src, dst, srcSizePtr, targetDstSize, acceleration);
		LZ4_initStream.Invoke(state, 16416L);
		return result;
	}
}
