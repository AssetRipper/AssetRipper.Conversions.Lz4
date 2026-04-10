namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_HC_continue_destSize
{
	public unsafe static int Invoke(void* LZ4_streamHCPtr, void* src, void* dst, void* srcSizePtr, int targetDestSize)
	{
		return LZ4_compressHC_continue_generic.Invoke(LZ4_streamHCPtr, src, dst, srcSizePtr, targetDestSize, 2);
	}
}
