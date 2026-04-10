using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_fast
{
	public unsafe static int Invoke(void* src, void* dest, int srcSize, int dstCapacity, int acceleration)
	{
		LZ4_stream_u lZ4_stream_u = default(LZ4_stream_u);
		return LZ4_compress_fast_extState.Invoke(&lZ4_stream_u, src, dest, srcSize, dstCapacity, acceleration);
	}
}
