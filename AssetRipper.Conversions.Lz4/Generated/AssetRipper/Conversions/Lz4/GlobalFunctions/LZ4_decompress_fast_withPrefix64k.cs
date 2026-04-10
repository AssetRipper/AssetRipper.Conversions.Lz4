using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_fast_withPrefix64k
{
	public unsafe static int Invoke(void* source, void* dest, int originalSize)
	{
		void* ptr = null;
		long num = 0L;
		void* ptr2 = null;
		long num2 = 65536L;
		ptr = source;
		void* ptr3 = dest;
		unchecked
		{
			void* ptr4 = (byte*)dest + originalSize;
			void* ptr5 = (byte*)dest + -num2;
			if (ptr2 != null)
			{
			}
			do
			{
				void* ptr6 = ptr;
				ptr = (byte*)ptr6 + 1;
				int num3 = (byte)(*(sbyte*)ptr6);
				long num4 = (uint)(num3 >>> 4);
				if (num4 == 15L)
				{
					num4 += read_long_length_no_check.Invoke(&ptr);
				}
				if ((ulong)((long)ptr4 - (long)ptr3) < (ulong)num4)
				{
					return -1;
				}
				llvm_memmove_p0_p0_i64.Invoke(ptr3, ptr, num4, isVolatile: false);
				ptr3 = (byte*)ptr3 + num4;
				ptr = (byte*)ptr + num4;
				if ((ulong)((long)ptr4 - (long)ptr3) < 12uL)
				{
					if (ptr3 == ptr4)
					{
						return (int)((long)ptr - (long)source);
					}
					return -1;
				}
				long num5 = (uint)(num3 & 0xF);
				long num6 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				if (num5 == 15L)
				{
					num5 += read_long_length_no_check.Invoke(&ptr);
				}
				num5 += 4L;
				if ((ulong)((long)ptr4 - (long)ptr3) < (ulong)num5)
				{
					return -1;
				}
				void* ptr7 = (byte*)ptr3 + -num6;
				if ((ulong)num6 > (ulong)((long)ptr3 - (long)ptr5 + num))
				{
					return -1;
				}
				if ((ulong)num6 > (ulong)((long)ptr3 - (long)ptr5))
				{
					void* ptr8 = (byte*)ptr2 + num;
					void* ptr9 = (byte*)ptr8 + -(num6 - ((long)ptr3 - (long)ptr5));
					long num7 = (long)ptr8 - (long)ptr9;
					if ((ulong)num7 > (ulong)num5)
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr3, ptr9, num5, isVolatile: false);
						ptr3 = (byte*)ptr3 + num5;
						num5 = 0L;
					}
					else
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr3, ptr9, num7, isVolatile: false);
						ptr3 = (byte*)ptr3 + num7;
						num5 -= num7;
					}
					ptr7 = ptr5;
				}
				for (long num8 = 0L; (ulong)num8 < (ulong)num5; num8++)
				{
					((sbyte*)ptr3)[num8] = ((sbyte*)ptr7)[num8];
				}
				ptr3 = (byte*)ptr3 + num5;
			}
			while ((ulong)((long)ptr4 - (long)ptr3) >= 5uL);
			return -1;
		}
	}
}
