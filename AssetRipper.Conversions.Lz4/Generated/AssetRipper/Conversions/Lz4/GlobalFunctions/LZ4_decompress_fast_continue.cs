using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_fast_continue
{
	public unsafe static int Invoke(void* LZ4_streamDecode, void* source, void* dest, int originalSize)
	{
		void* ptr = null;
		unchecked
		{
			int num;
			if (((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize == 0L)
			{
				num = LZ4_decompress_fast.Invoke(source, dest, originalSize);
				if (num <= 0)
				{
					return num;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize = originalSize;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd = (byte*)dest + originalSize;
			}
			else if (((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd == dest)
			{
				long extDictSize = ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize;
				void* externalDict = ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict;
				long prefixSize = ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize;
				int num2 = originalSize;
				void* ptr2 = dest;
				void* ptr3 = source;
				long num3 = extDictSize;
				void* ptr4 = externalDict;
				long num4 = prefixSize;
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
				int num8;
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
						num8 = -1;
						break;
					}
					llvm_memmove_p0_p0_i64.Invoke(ptr7, ptr, num7, isVolatile: false);
					ptr7 = (byte*)ptr7 + num7;
					ptr = (byte*)ptr + num7;
					if ((ulong)((long)ptr8 - (long)ptr7) < 12uL)
					{
						num8 = (int)((ptr7 != ptr8) ? (-1) : ((long)ptr - (long)ptr6));
						break;
					}
					long num9 = (uint)(num6 & 0xF);
					long num10 = (ushort)LZ4_readLE16.Invoke(ptr);
					ptr = (byte*)ptr + 2;
					if (num9 == 15L)
					{
						num9 += read_long_length_no_check.Invoke(&ptr);
					}
					num9 += 4L;
					if ((ulong)((long)ptr8 - (long)ptr7) < (ulong)num9)
					{
						num8 = -1;
						break;
					}
					void* ptr11 = (byte*)ptr7 + -num10;
					if ((ulong)num10 > (ulong)((long)ptr7 - (long)ptr9 + num3))
					{
						num8 = -1;
						break;
					}
					if ((ulong)num10 > (ulong)((long)ptr7 - (long)ptr9))
					{
						void* ptr12 = (byte*)ptr4 + num3;
						void* ptr13 = (byte*)ptr12 + -(num10 - ((long)ptr7 - (long)ptr9));
						long num11 = (long)ptr12 - (long)ptr13;
						if ((ulong)num11 > (ulong)num9)
						{
							llvm_memmove_p0_p0_i64.Invoke(ptr7, ptr13, num9, isVolatile: false);
							ptr7 = (byte*)ptr7 + num9;
							num9 = 0L;
						}
						else
						{
							llvm_memmove_p0_p0_i64.Invoke(ptr7, ptr13, num11, isVolatile: false);
							ptr7 = (byte*)ptr7 + num11;
							num9 -= num11;
						}
						ptr11 = ptr9;
					}
					for (long num12 = 0L; (ulong)num12 < (ulong)num9; num12++)
					{
						((sbyte*)ptr7)[num12] = ((sbyte*)ptr11)[num12];
					}
					ptr7 = (byte*)ptr7 + num9;
					if ((ulong)((long)ptr8 - (long)ptr7) >= 5uL)
					{
						continue;
					}
					num8 = -1;
					break;
				}
				num = num8;
				if (num <= 0)
				{
					return num;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize += originalSize;
				void** prefixEnd = &((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd;
				*prefixEnd = (byte*)(*prefixEnd) + originalSize;
			}
			else
			{
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize = ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict = (byte*)((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd + -((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize;
				num = LZ4_decompress_fast_extDict.Invoke(dictSize: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize, source: source, dest: dest, originalSize: originalSize, dictStart: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict);
				if (num <= 0)
				{
					return num;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize = originalSize;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd = (byte*)dest + originalSize;
			}
			return num;
		}
	}
}
