using System.Runtime.CompilerServices;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_reverseCountPattern
{
	public unsafe static int Invoke(void* ip, void* iLow, int pattern)
	{
		int num = 0;
		num = pattern;
		void* ptr = ip;
		void* ptr2 = ptr;
		unchecked
		{
			for (; ptr >= (byte*)iLow + 4 && LZ4_read32_7.Invoke((byte*)ptr + -4) == num; ptr = (byte*)ptr + -4)
			{
			}
			void* ptr3 = Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref num, 3));
			while (ptr > iLow && (byte)((sbyte*)ptr)[-1] == (byte)(*(sbyte*)ptr3))
			{
				ptr = (byte*)ptr + -1;
				ptr3 = (byte*)ptr3 + -1;
			}
			return (int)((long)ptr2 - (long)ptr);
		}
	}
}
