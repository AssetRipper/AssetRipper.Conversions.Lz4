using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_createStreamHC
{
	public unsafe static void* Invoke()
	{
		void* ptr = calloc.Invoke(1L, 262200L);
		if (ptr == null)
		{
			return null;
		}
		LZ4_setCompressionLevel.Invoke(ptr, 9);
		return ptr;
	}
}
