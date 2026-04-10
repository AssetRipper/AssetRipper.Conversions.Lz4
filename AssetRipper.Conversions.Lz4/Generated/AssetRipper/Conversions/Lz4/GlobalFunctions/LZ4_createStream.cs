using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_createStream
{
	public unsafe static void* Invoke()
	{
		void* ptr = malloc.Invoke(16416L);
		if (ptr == null)
		{
			return null;
		}
		LZ4_initStream.Invoke(ptr, 16416L);
		return ptr;
	}
}
