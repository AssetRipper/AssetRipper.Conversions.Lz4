using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_NbCommonBytes32
{
	public static int Invoke(int val)
	{
		int num = 0;
		int num2 = 0;
		if (LZ4_isLittleEndian_4.Invoke() != 0)
		{
			int num3 = val;
			if (num3 != 0)
			{
				num = 31 - llvm_ctlz_i32.Invoke(num3, parameter_1: true);
			}
			return unchecked(31 - num) >>> 3;
		}
		if (val != 0)
		{
			num2 = llvm_cttz_i32.Invoke(val, parameter_1: true);
		}
		return num2 >>> 3;
	}
}
