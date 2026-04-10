using System;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class read_long_length_no_check
{
	public unsafe static long Invoke(void* pp)
	{
		long num = 0L;
		unchecked
		{
			long num2;
			do
			{
				num2 = (byte)(*(*(sbyte**)pp));
				*(IntPtr*)pp += (nint)1;
				num += num2;
			}
			while (num2 == 255L);
			return num;
		}
	}
}
