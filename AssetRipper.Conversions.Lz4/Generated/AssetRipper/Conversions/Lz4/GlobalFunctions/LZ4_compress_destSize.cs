using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_destSize
{
	public unsafe static int Invoke(void* src, void* dst, void* srcSizePtr, int targetDstSize)
	{
		LZ4_stream_u lZ4_stream_u = default(LZ4_stream_u);
		return LZ4_compress_destSize_extState_internal.Invoke(&lZ4_stream_u, src, dst, srcSizePtr, targetDstSize, 1);
	}
}
