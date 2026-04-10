using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_rotatePattern
{
	public static int Invoke(long rotate, int pattern)
	{
		long num = (rotate & 3L) << 3;
		if (num == 0L)
		{
			return pattern;
		}
		return llvm_fshl_i32.Invoke(pattern, pattern, unchecked((int)num));
	}
}
