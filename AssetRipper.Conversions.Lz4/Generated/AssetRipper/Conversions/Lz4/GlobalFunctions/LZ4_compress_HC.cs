using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_HC
{
	public unsafe static int Invoke(void* src, void* dst, int srcSize, int dstCapacity, int compressionLevel)
	{
		void* ptr = malloc.Invoke(262200L);
		if (ptr == null)
		{
			return 0;
		}
		int result = LZ4_compress_HC_extStateHC.Invoke(ptr, src, dst, srcSize, dstCapacity, compressionLevel);
		free.Invoke(ptr);
		return result;
	}
}
