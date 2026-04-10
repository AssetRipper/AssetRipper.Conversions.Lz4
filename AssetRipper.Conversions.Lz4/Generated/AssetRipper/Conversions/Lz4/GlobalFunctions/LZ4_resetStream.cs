using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_resetStream
{
	public unsafe static void Invoke(void* LZ4_stream)
	{
		llvm_memset_p0_i64.Invoke(LZ4_stream, 0, 16416L, isVolatile: false);
	}
}
