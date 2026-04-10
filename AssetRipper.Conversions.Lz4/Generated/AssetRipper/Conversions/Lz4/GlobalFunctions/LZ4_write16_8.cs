using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

[MangledName("LZ4_write16.8")]
[DemangledName("LZ4_write16.8")]
internal static partial class LZ4_write16_8
{
	public unsafe static void Invoke(void* memPtr, short value)
	{
		short num = value;
		llvm_memcpy_p0_p0_i64.Invoke(memPtr, &num, 2L, isVolatile: false);
	}
}
