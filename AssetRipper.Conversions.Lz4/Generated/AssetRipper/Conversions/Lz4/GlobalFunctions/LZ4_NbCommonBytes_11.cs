using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

[MangledName("LZ4_NbCommonBytes.11")]
[DemangledName("LZ4_NbCommonBytes.11")]
internal static partial class LZ4_NbCommonBytes_11
{
	public static int Invoke(long val)
	{
		unchecked
		{
			if (LZ4_isLittleEndian_4.Invoke() != 0)
			{
				return (int)((uint)llvm_cttz_i64.Invoke(val, parameter_1: false) >> 3);
			}
			return (int)((uint)llvm_ctlz_i64.Invoke(val, parameter_1: true) >> 3);
		}
	}
}
