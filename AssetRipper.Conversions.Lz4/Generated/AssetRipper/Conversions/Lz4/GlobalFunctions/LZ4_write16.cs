using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_write16
{
	public unsafe static void Invoke(void* memPtr, short value)
	{
		short num = value;
		llvm_memcpy_p0_p0_i64.Invoke(memPtr, &num, 2L, isVolatile: false);
	}
}
