using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_read32
{
	public unsafe static int Invoke(void* memPtr)
	{
		int result = 0;
		llvm_memcpy_p0_p0_i64.Invoke(&result, memPtr, 4L, isVolatile: false);
		return result;
	}
}
