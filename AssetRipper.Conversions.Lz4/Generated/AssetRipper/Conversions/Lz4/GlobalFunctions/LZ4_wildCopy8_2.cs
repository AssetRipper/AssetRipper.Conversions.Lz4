using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

[MangledName("LZ4_wildCopy8.2")]
[DemangledName("LZ4_wildCopy8.2")]
internal static partial class LZ4_wildCopy8_2
{
	public unsafe static void Invoke(void* dstPtr, void* srcPtr, void* dstEnd)
	{
		void* ptr = dstPtr;
		void* ptr2 = srcPtr;
		unchecked
		{
			do
			{
				llvm_memcpy_p0_p0_i64.Invoke(ptr, ptr2, 8L, isVolatile: false);
				ptr = (byte*)ptr + 8;
				ptr2 = (byte*)ptr2 + 8;
			}
			while (ptr < dstEnd);
		}
	}
}
