using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_unsafe_generic
{
	public unsafe static int Invoke(void* istart, void* ostart, int decompressedSize, long prefixSize, void* dictStart, long dictSize)
	{
		void* ptr = null;
		ptr = istart;
		void* ptr2 = ostart;
		unchecked
		{
			void* ptr3 = (byte*)ostart + decompressedSize;
			void* ptr4 = (byte*)ostart + -prefixSize;
			if (dictStart != null)
			{
			}
			do
			{
				void* ptr5 = ptr;
				ptr = (byte*)ptr5 + 1;
				int num = (byte)(*(sbyte*)ptr5);
				long num2 = (uint)(num >>> 4);
				if (num2 == 15L)
				{
					num2 += read_long_length_no_check.Invoke(&ptr);
				}
				if ((ulong)((long)ptr3 - (long)ptr2) < (ulong)num2)
				{
					return -1;
				}
				llvm_memmove_p0_p0_i64.Invoke(ptr2, ptr, num2, isVolatile: false);
				ptr2 = (byte*)ptr2 + num2;
				ptr = (byte*)ptr + num2;
				if ((ulong)((long)ptr3 - (long)ptr2) < 12uL)
				{
					if (ptr2 != ptr3)
					{
						return -1;
					}
					return (int)((long)ptr - (long)istart);
				}
				long num3 = (uint)(num & 0xF);
				long num4 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				if (num3 == 15L)
				{
					num3 += read_long_length_no_check.Invoke(&ptr);
				}
				num3 += 4L;
				if ((ulong)((long)ptr3 - (long)ptr2) < (ulong)num3)
				{
					return -1;
				}
				void* ptr6 = (byte*)ptr2 + -num4;
				if ((ulong)num4 > (ulong)((long)ptr2 - (long)ptr4 + dictSize))
				{
					return -1;
				}
				if ((ulong)num4 > (ulong)((long)ptr2 - (long)ptr4))
				{
					void* ptr7 = (byte*)dictStart + dictSize;
					void* ptr8 = (byte*)ptr7 + -(num4 - ((long)ptr2 - (long)ptr4));
					long num5 = (long)ptr7 - (long)ptr8;
					if ((ulong)num5 > (ulong)num3)
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr2, ptr8, num3, isVolatile: false);
						ptr2 = (byte*)ptr2 + num3;
						num3 = 0L;
					}
					else
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr2, ptr8, num5, isVolatile: false);
						ptr2 = (byte*)ptr2 + num5;
						num3 -= num5;
					}
					ptr6 = ptr4;
				}
				for (long num6 = 0L; (ulong)num6 < (ulong)num3; num6++)
				{
					((sbyte*)ptr2)[num6] = ((sbyte*)ptr6)[num6];
				}
				ptr2 = (byte*)ptr2 + num3;
			}
			while ((ulong)((long)ptr3 - (long)ptr2) >= 5uL);
			return -1;
		}
	}
}
