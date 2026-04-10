using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_fast_usingDict
{
	public unsafe static int Invoke(void* source, void* dest, int originalSize, void* dictStart, int dictSize)
	{
		void* ptr = null;
		unchecked
		{
			if (dictSize == 0 || (byte*)dictStart + dictSize == dest)
			{
				long num = dictSize;
				int num2 = originalSize;
				void* ptr2 = dest;
				void* ptr3 = source;
				long num3 = 0L;
				void* ptr4 = null;
				long num4 = num;
				int num5 = num2;
				void* ptr5 = ptr2;
				void* ptr6 = ptr3;
				ptr = ptr6;
				void* ptr7 = ptr5;
				void* ptr8 = (byte*)ptr5 + num5;
				void* ptr9 = (byte*)ptr5 + -num4;
				if (ptr4 != null)
				{
				}
				int result;
				while (true)
				{
					void* ptr10 = ptr;
					ptr = (byte*)ptr10 + 1;
					int num6 = (byte)(*(sbyte*)ptr10);
					long num7 = (uint)(num6 >>> 4);
					if (num7 == 15L)
					{
						num7 += read_long_length_no_check.Invoke(&ptr);
					}
					if ((ulong)((long)ptr8 - (long)ptr7) < (ulong)num7)
					{
						result = -1;
						break;
					}
					llvm_memmove_p0_p0_i64.Invoke(ptr7, ptr, num7, isVolatile: false);
					ptr7 = (byte*)ptr7 + num7;
					ptr = (byte*)ptr + num7;
					if ((ulong)((long)ptr8 - (long)ptr7) < 12uL)
					{
						result = (int)((ptr7 != ptr8) ? (-1) : ((long)ptr - (long)ptr6));
						break;
					}
					long num8 = (uint)(num6 & 0xF);
					long num9 = (ushort)LZ4_readLE16.Invoke(ptr);
					ptr = (byte*)ptr + 2;
					if (num8 == 15L)
					{
						num8 += read_long_length_no_check.Invoke(&ptr);
					}
					num8 += 4L;
					if ((ulong)((long)ptr8 - (long)ptr7) < (ulong)num8)
					{
						result = -1;
						break;
					}
					void* ptr11 = (byte*)ptr7 + -num9;
					if ((ulong)num9 > (ulong)((long)ptr7 - (long)ptr9 + num3))
					{
						result = -1;
						break;
					}
					if ((ulong)num9 > (ulong)((long)ptr7 - (long)ptr9))
					{
						void* ptr12 = (byte*)ptr4 + num3;
						void* ptr13 = (byte*)ptr12 + -(num9 - ((long)ptr7 - (long)ptr9));
						long num10 = (long)ptr12 - (long)ptr13;
						if ((ulong)num10 > (ulong)num8)
						{
							llvm_memmove_p0_p0_i64.Invoke(ptr7, ptr13, num8, isVolatile: false);
							ptr7 = (byte*)ptr7 + num8;
							num8 = 0L;
						}
						else
						{
							llvm_memmove_p0_p0_i64.Invoke(ptr7, ptr13, num10, isVolatile: false);
							ptr7 = (byte*)ptr7 + num10;
							num8 -= num10;
						}
						ptr11 = ptr9;
					}
					for (long num11 = 0L; (ulong)num11 < (ulong)num8; num11++)
					{
						((sbyte*)ptr7)[num11] = ((sbyte*)ptr11)[num11];
					}
					ptr7 = (byte*)ptr7 + num8;
					if ((ulong)((long)ptr8 - (long)ptr7) >= 5uL)
					{
						continue;
					}
					result = -1;
					break;
				}
				return result;
			}
			return LZ4_decompress_fast_extDict.Invoke(source, dest, originalSize, dictStart, dictSize);
		}
	}
}
