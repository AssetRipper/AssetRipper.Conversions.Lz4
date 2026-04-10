using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_generic
{
	public unsafe static int Invoke(void* src, void* dst, int srcSize, int outputSize, int partialDecoding, int dict, void* lowPrefix, void* dictStart, long dictSize)
	{
		void* ptr = null;
		if (src == null || outputSize < 0)
		{
			return -1;
		}
		ptr = src;
		unchecked
		{
			void* ptr2 = (byte*)ptr + srcSize;
			void* ptr3 = dst;
			void* ptr4 = (byte*)ptr3 + outputSize;
			void* ptr5 = ((dictStart != null) ? ((byte*)dictStart + dictSize) : null);
			int num = (((ulong)dictSize < 65536uL) ? 1 : 0);
			void* ptr6 = (byte*)ptr2 + -14 + -2;
			void* ptr7 = (byte*)ptr4 + -14 + -18;
			if (outputSize == 0)
			{
				if (partialDecoding != 0)
				{
					return 0;
				}
				return InstructionHelper.Select(srcSize == 1 && (byte)(*(sbyte*)ptr) == 0, 0, -1);
			}
			if (srcSize == 0)
			{
				return -1;
			}
			while (true)
			{
				void* ptr8 = ptr;
				ptr = (byte*)ptr8 + 1;
				int num2 = (byte)(*(sbyte*)ptr8);
				long num3 = (uint)(num2 >>> 4);
				long num4;
				void* ptr10;
				void* ptr9;
				if (num3 != 15L && ptr < ptr6 && ptr3 <= ptr7)
				{
					llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr, 16L, isVolatile: false);
					ptr3 = (byte*)ptr3 + num3;
					ptr = (byte*)ptr + num3;
					num3 = (uint)(num2 & 0xF);
					num4 = (ushort)LZ4_readLE16.Invoke(ptr);
					ptr = (byte*)ptr + 2;
					ptr9 = (byte*)ptr3 + -num4;
					if (num3 != 15L && (ulong)num4 >= 8uL && (dict == 1 || ptr9 >= lowPrefix))
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr9, 8L, isVolatile: false);
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 8, (byte*)ptr9 + 8, 8L, isVolatile: false);
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 16, (byte*)ptr9 + 16, 2L, isVolatile: false);
						ptr3 = (byte*)ptr3 + (num3 + 4L);
						continue;
					}
				}
				else
				{
					if (num3 == 15L)
					{
						long num5 = read_variable_length.Invoke(&ptr, (byte*)ptr2 + -15, 1);
						if (num5 == -1L)
						{
							break;
						}
						num3 += num5;
						if ((ulong)((long)ptr3 + num3) < (ulong)ptr3 || (ulong)((long)ptr + num3) < (ulong)ptr)
						{
							break;
						}
					}
					ptr10 = (byte*)ptr3 + num3;
					if (ptr10 > (byte*)ptr4 + -12 || (byte*)ptr + num3 > (byte*)ptr2 + -8)
					{
						if (partialDecoding != 0)
						{
							if ((byte*)ptr + num3 > ptr2)
							{
								num3 = (long)ptr2 - (long)ptr;
								ptr10 = (byte*)ptr3 + num3;
							}
							if (ptr10 > ptr4)
							{
								ptr10 = ptr4;
								num3 = (long)ptr4 - (long)ptr3;
							}
						}
						else if ((byte*)ptr + num3 != ptr2 || ptr10 > ptr4)
						{
							break;
						}
						llvm_memmove_p0_p0_i64.Invoke(ptr3, ptr, num3, isVolatile: false);
						ptr = (byte*)ptr + num3;
						ptr3 = (byte*)ptr3 + num3;
						if (partialDecoding == 0 || ptr10 == ptr4 || ptr >= (byte*)ptr2 + -2)
						{
							goto IL_0886;
						}
					}
					else
					{
						LZ4_wildCopy8.Invoke(ptr3, ptr, ptr10);
						ptr = (byte*)ptr + num3;
						ptr3 = ptr10;
					}
					num4 = (ushort)LZ4_readLE16.Invoke(ptr);
					ptr = (byte*)ptr + 2;
					ptr9 = (byte*)ptr3 + -num4;
					num3 = (uint)(num2 & 0xF);
				}
				if (num3 == 15L)
				{
					long num6 = read_variable_length.Invoke(&ptr, (byte*)ptr2 + -5 + 1, 0);
					if (num6 == -1L)
					{
						break;
					}
					num3 += num6;
					if ((ulong)((long)ptr3 + num3) < (ulong)ptr3)
					{
						break;
					}
				}
				num3 += 4L;
				if (num != 0 && (byte*)ptr9 + dictSize < lowPrefix)
				{
					break;
				}
				if (dict == 2 && ptr9 < lowPrefix)
				{
					if ((byte*)ptr3 + num3 > (byte*)ptr4 + -5)
					{
						if (partialDecoding == 0)
						{
							break;
						}
						num3 = (((ulong)num3 >= (ulong)((long)ptr4 - (long)ptr3)) ? ((long)ptr4 - (long)ptr3) : num3);
					}
					if ((ulong)num3 <= (ulong)((long)lowPrefix - (long)ptr9))
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr3, (byte*)ptr5 + -((long)lowPrefix - (long)ptr9), num3, isVolatile: false);
						ptr3 = (byte*)ptr3 + num3;
						continue;
					}
					long num7 = (long)lowPrefix - (long)ptr9;
					long num8 = num3 - num7;
					llvm_memcpy_p0_p0_i64.Invoke(ptr3, (byte*)ptr5 + -num7, num7, isVolatile: false);
					ptr3 = (byte*)ptr3 + num7;
					if ((ulong)num8 > (ulong)((long)ptr3 - (long)lowPrefix))
					{
						void* ptr11 = (byte*)ptr3 + num8;
						void* ptr12 = lowPrefix;
						while (ptr3 < ptr11)
						{
							void* ptr13 = ptr12;
							ptr12 = (byte*)ptr13 + 1;
							sbyte b = *(sbyte*)ptr13;
							void* ptr14 = ptr3;
							ptr3 = (byte*)ptr14 + 1;
							*(sbyte*)ptr14 = b;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, lowPrefix, num8, isVolatile: false);
						ptr3 = (byte*)ptr3 + num8;
					}
					continue;
				}
				ptr10 = (byte*)ptr3 + num3;
				if (partialDecoding != 0 && ptr10 > (byte*)ptr4 + -12)
				{
					long num9 = (((ulong)num3 >= (ulong)((long)ptr4 - (long)ptr3)) ? ((long)ptr4 - (long)ptr3) : num3);
					void* ptr15 = (byte*)ptr9 + num9;
					void* ptr16 = (byte*)ptr3 + num9;
					if (ptr15 > ptr3)
					{
						while (ptr3 < ptr16)
						{
							void* ptr17 = ptr9;
							ptr9 = (byte*)ptr17 + 1;
							sbyte b2 = *(sbyte*)ptr17;
							void* ptr18 = ptr3;
							ptr3 = (byte*)ptr18 + 1;
							*(sbyte*)ptr18 = b2;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr9, num9, isVolatile: false);
					}
					ptr3 = ptr16;
					if (ptr3 != ptr4)
					{
						continue;
					}
					goto IL_0886;
				}
				if ((ulong)num4 < 8uL)
				{
					LZ4_write32.Invoke(ptr3, 0);
					*(sbyte*)ptr3 = *(sbyte*)ptr9;
					((sbyte*)ptr3)[1] = ((sbyte*)ptr9)[1];
					((sbyte*)ptr3)[2] = ((sbyte*)ptr9)[2];
					((sbyte*)ptr3)[3] = ((sbyte*)ptr9)[3];
					ptr9 = (byte*)ptr9 + (uint)((int*)inc32table.Pointer)[num4];
					llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 4, ptr9, 4L, isVolatile: false);
					ptr9 = (byte*)ptr9 + -((int*)dec64table.Pointer)[num4];
				}
				else
				{
					llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr9, 8L, isVolatile: false);
					ptr9 = (byte*)ptr9 + 8;
				}
				ptr3 = (byte*)ptr3 + 8;
				if (ptr10 > (byte*)ptr4 + -12)
				{
					void* ptr19 = (byte*)ptr4 + -7;
					if (ptr10 > (byte*)ptr4 + -5)
					{
						break;
					}
					if (ptr3 < ptr19)
					{
						LZ4_wildCopy8.Invoke(ptr3, ptr9, ptr19);
						ptr9 = (byte*)ptr9 + ((long)ptr19 - (long)ptr3);
						ptr3 = ptr19;
					}
					while (ptr3 < ptr10)
					{
						void* ptr20 = ptr9;
						ptr9 = (byte*)ptr20 + 1;
						sbyte b3 = *(sbyte*)ptr20;
						void* ptr21 = ptr3;
						ptr3 = (byte*)ptr21 + 1;
						*(sbyte*)ptr21 = b3;
					}
				}
				else
				{
					llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr9, 8L, isVolatile: false);
					if ((ulong)num3 > 16uL)
					{
						LZ4_wildCopy8.Invoke((byte*)ptr3 + 8, (byte*)ptr9 + 8, ptr10);
					}
				}
				ptr3 = ptr10;
				continue;
				IL_0886:
				return (int)((long)ptr3 - (long)dst);
			}
		}
		return unchecked((int)checked(-unchecked((long)ptr - (long)src))) - 1;
	}
}
