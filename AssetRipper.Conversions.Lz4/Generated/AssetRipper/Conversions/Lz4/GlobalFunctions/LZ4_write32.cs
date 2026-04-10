using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_write32
{
	public unsafe static void Invoke(void* memPtr, int value)
	{
		int num = value;
		llvm_memcpy_p0_p0_i64.Invoke(memPtr, &num, 4L, isVolatile: false);
	}
}
