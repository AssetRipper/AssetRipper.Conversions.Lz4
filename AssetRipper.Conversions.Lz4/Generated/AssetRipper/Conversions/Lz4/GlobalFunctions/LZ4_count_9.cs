using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

[MangledName("LZ4_count.9")]
[DemangledName("LZ4_count.9")]
internal static partial class LZ4_count_9
{
	public unsafe static int Invoke(void* pIn, void* pMatch, void* pInLimit)
	{
		void* ptr = pMatch;
		void* ptr2 = pIn;
		void* ptr3 = ptr2;
		unchecked
		{
			if (ptr2 < (byte*)pInLimit + -7)
			{
				long num = LZ4_read_ARCH_10.Invoke(ptr) ^ LZ4_read_ARCH_10.Invoke(ptr2);
				if (num != 0L)
				{
					return LZ4_NbCommonBytes_11.Invoke(num);
				}
				ptr2 = (byte*)ptr2 + 8;
				ptr = (byte*)ptr + 8;
			}
			while (ptr2 < (byte*)pInLimit + -7)
			{
				long num2 = LZ4_read_ARCH_10.Invoke(ptr) ^ LZ4_read_ARCH_10.Invoke(ptr2);
				if (num2 == 0L)
				{
					ptr2 = (byte*)ptr2 + 8;
					ptr = (byte*)ptr + 8;
					continue;
				}
				return (int)((long)((byte*)ptr2 + (uint)LZ4_NbCommonBytes_11.Invoke(num2)) - (long)ptr3);
			}
			if (ptr2 < (byte*)pInLimit + -3 && LZ4_read32_7.Invoke(ptr) == LZ4_read32_7.Invoke(ptr2))
			{
				ptr2 = (byte*)ptr2 + 4;
				ptr = (byte*)ptr + 4;
			}
			if (ptr2 < (byte*)pInLimit + -1 && (ushort)LZ4_read16_8.Invoke(ptr) == (ushort)LZ4_read16_8.Invoke(ptr2))
			{
				ptr2 = (byte*)ptr2 + 2;
				ptr = (byte*)ptr + 2;
			}
			if (ptr2 < pInLimit && (byte)(*(sbyte*)ptr) == (byte)(*(sbyte*)ptr2))
			{
				ptr2 = (byte*)ptr2 + 1;
			}
			return (int)((long)ptr2 - (long)ptr3);
		}
	}
}
