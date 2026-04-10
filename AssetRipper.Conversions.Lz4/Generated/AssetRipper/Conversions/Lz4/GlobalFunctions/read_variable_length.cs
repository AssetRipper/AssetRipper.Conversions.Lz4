using System;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class read_variable_length
{
	public unsafe static long Invoke(void* ip, void* ilimit, int initial_check)
	{
		long num = 0L;
		unchecked
		{
			if (initial_check != 0 && (nuint)(nint)(*(IntPtr*)ip) >= (nuint)ilimit)
			{
				return -1L;
			}
			long num2 = (byte)(*(*(sbyte**)ip));
			*(IntPtr*)ip += (nint)1;
			num += num2;
			if ((nuint)(nint)(*(IntPtr*)ip) > (nuint)ilimit)
			{
				return -1L;
			}
			if (num2 != 255L)
			{
				return num;
			}
			do
			{
				num2 = (byte)(*(*(sbyte**)ip));
				*(IntPtr*)ip += (nint)1;
				num += num2;
				if ((nuint)(nint)(*(IntPtr*)ip) > (nuint)ilimit)
				{
					return -1L;
				}
			}
			while (num2 == 255L);
			return num;
		}
	}
}
