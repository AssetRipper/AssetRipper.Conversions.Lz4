using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_NbCommonBytes
{
	public static int Invoke(long val)
	{
		unchecked
		{
			if (LZ4_isLittleEndian.Invoke() != 0)
			{
				return (int)((uint)llvm_cttz_i64.Invoke(val, parameter_1: false) >> 3);
			}
			return (int)((uint)llvm_ctlz_i64.Invoke(val, parameter_1: true) >> 3);
		}
	}
}
