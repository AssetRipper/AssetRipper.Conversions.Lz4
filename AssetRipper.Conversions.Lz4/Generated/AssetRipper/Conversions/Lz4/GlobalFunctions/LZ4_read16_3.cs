using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

[MangledName("LZ4_read16.3")]
[DemangledName("LZ4_read16.3")]
internal static partial class LZ4_read16_3
{
	public unsafe static short Invoke(void* memPtr)
	{
		short result = 0;
		llvm_memcpy_p0_p0_i64.Invoke(&result, memPtr, 2L, isVolatile: false);
		return result;
	}
}
