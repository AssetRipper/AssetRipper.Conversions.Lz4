namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_countPattern
{
	public unsafe static int Invoke(void* ip, void* iEnd, int pattern32)
	{
		void* ptr = ip;
		void* ptr2 = ptr;
		unchecked
		{
			long num = (long)((uint)pattern32 + ((ulong)(uint)pattern32 << 32));
			for (; ptr < (byte*)iEnd + -7; ptr = (byte*)ptr + 8)
			{
				long num2 = LZ4_read_ARCH_10.Invoke(ptr) ^ num;
				if (num2 != 0L)
				{
					return (int)((long)((byte*)ptr + (uint)LZ4_NbCommonBytes_11.Invoke(num2)) - (long)ptr2);
				}
			}
			if (LZ4_isLittleEndian_4.Invoke() != 0)
			{
				long num3 = num;
				while (ptr < iEnd && (byte)(*(sbyte*)ptr) == (byte)(sbyte)num3)
				{
					ptr = (byte*)ptr + 1;
					num3 >>>= 8;
				}
			}
			else
			{
				int num4 = 56;
				while (ptr < iEnd && (byte)(*(sbyte*)ptr) == (byte)(sbyte)(num >>> (int)(uint)num4))
				{
					ptr = (byte*)ptr + 1;
					num4 -= 8;
				}
			}
			return (int)((long)ptr - (long)ptr2);
		}
	}
}
