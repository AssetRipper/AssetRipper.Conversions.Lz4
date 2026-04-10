namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_destSize_extState_internal
{
	public unsafe static int Invoke(void* state, void* src, void* dst, void* srcSizePtr, int targetDstSize, int acceleration)
	{
		LZ4_initStream.Invoke(state, 16416L);
		unchecked
		{
			if (targetDstSize >= LZ4_compressBound.Invoke(*(int*)srcSizePtr))
			{
				return LZ4_compress_fast_extState.Invoke(state, src, dst, *(int*)srcSizePtr, targetDstSize, acceleration);
			}
			if (*(int*)srcSizePtr < 65547)
			{
				return LZ4_compress_generic.Invoke(state, src, dst, *(int*)srcSizePtr, srcSizePtr, targetDstSize, 2, 3, 0, 0, acceleration);
			}
			return LZ4_compress_generic.Invoke(state, src, dst, *(int*)srcSizePtr, srcSizePtr, targetDstSize, 2, 2, 0, 0, acceleration);
		}
	}
}
