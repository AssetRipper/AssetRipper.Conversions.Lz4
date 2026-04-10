using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_initStreamHC
{
	public unsafe static void* Invoke(void* buffer, long size)
	{
		if (buffer == null)
		{
			return null;
		}
		if (unchecked((ulong)size) < 262200uL)
		{
			return null;
		}
		if (LZ4_isAligned_1.Invoke(buffer, LZ4_streamHC_t_alignment.Invoke()) == 0)
		{
			return null;
		}
		llvm_memset_p0_i64.Invoke(buffer, 0, 262192L, isVolatile: false);
		LZ4_setCompressionLevel.Invoke(buffer, 9);
		return buffer;
	}
}
