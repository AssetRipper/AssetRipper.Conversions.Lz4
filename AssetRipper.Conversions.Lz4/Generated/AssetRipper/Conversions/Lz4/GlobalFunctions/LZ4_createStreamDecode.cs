using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_createStreamDecode
{
	public unsafe static void* Invoke()
	{
		return calloc.Invoke(1L, 32L);
	}
}
