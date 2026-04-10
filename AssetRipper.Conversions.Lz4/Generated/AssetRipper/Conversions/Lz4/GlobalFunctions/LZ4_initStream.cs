using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_initStream
{
	public unsafe static void* Invoke(void* buffer, long size)
	{
		if (buffer == null)
		{
			return null;
		}
		if (unchecked((ulong)size) < 16416uL)
		{
			return null;
		}
		if (LZ4_isAligned.Invoke(buffer, LZ4_stream_t_alignment.Invoke()) == 0)
		{
			return null;
		}
		llvm_memset_p0_i64.Invoke(buffer, 0, 16416L, isVolatile: false);
		return buffer;
	}
}
