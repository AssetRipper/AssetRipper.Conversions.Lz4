namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_countBack
{
	public unsafe static int Invoke(void* ip, void* match, void* iMin, void* mMin)
	{
		int i = 0;
		int num = unchecked((int)(((long)iMin - (long)ip <= (long)mMin - (long)match) ? ((long)mMin - (long)match) : ((long)iMin - (long)ip)));
		while (i - num > 3)
		{
			int num2 = unchecked(LZ4_read32_7.Invoke((byte*)ip + i + -4) ^ LZ4_read32_7.Invoke((byte*)match + i + -4));
			if (num2 != 0)
			{
				return i - LZ4HC_NbCommonBytes32.Invoke(num2);
			}
			i -= 4;
		}
		for (; i > num && unchecked((byte)((sbyte*)ip)[checked(i - 1)] == (byte)((sbyte*)match)[checked(i - 1)]); i += -1)
		{
		}
		return i;
	}
}
