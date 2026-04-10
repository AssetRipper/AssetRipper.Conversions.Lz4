using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

[MangledName("LZ4_read_ARCH.5")]
[DemangledName("LZ4_read_ARCH.5")]
internal static partial class LZ4_read_ARCH_5
{
	public unsafe static long Invoke(void* memPtr)
	{
		long result = 0L;
		llvm_memcpy_p0_p0_i64.Invoke(&result, memPtr, 8L, isVolatile: false);
		return result;
	}
}
