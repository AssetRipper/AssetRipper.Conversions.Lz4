using System;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_encodeSequence
{
	public unsafe static int Invoke([MangledName("_ip")] void* ip, [MangledName("_op")] void* op, [MangledName("_anchor")] void* anchor, int matchLength, int offset, int limit, void* oend)
	{
		unchecked
		{
			void* ptr = (void*)(*(IntPtr*)op)++;
			long num = (long)(nuint)(*(nint*)ip) - (long)(nuint)(*(nint*)anchor);
			if (limit != 0 && (nuint)((nint)(*(IntPtr*)op) + (nint)((ulong)num / 255uL) + (nint)num + 8) > (nuint)oend)
			{
				return 1;
			}
			if ((ulong)num >= 15uL)
			{
				long num2 = num - 15L;
				*(sbyte*)ptr = -16;
				while ((ulong)num2 >= 255uL)
				{
					*(sbyte*)(*(IntPtr*)op)++ = -1;
					num2 -= 255L;
				}
				*(sbyte*)(*(IntPtr*)op)++ = (sbyte)num2;
			}
			else
			{
				*(sbyte*)ptr = (sbyte)(num << 4);
			}
			LZ4_wildCopy8_2.Invoke(dstEnd: (void*)((nint)(*(IntPtr*)op) + (nint)num), srcPtr: *(void**)anchor, dstPtr: *(void**)op);
			*(IntPtr*)op += (nint)num;
			LZ4_writeLE16_3.Invoke(*(void**)op, (short)offset);
			*(IntPtr*)op += (nint)2;
			long num3 = matchLength - 4L;
			if (limit != 0 && (nuint)((nint)(*(IntPtr*)op) + (nint)((ulong)num3 / 255uL) + 6) > (nuint)oend)
			{
				return 1;
			}
			if ((ulong)num3 >= 15uL)
			{
				void* ptr2 = ptr;
				*(sbyte*)ptr2 = (sbyte)((byte)(*(sbyte*)ptr2) + 15);
				num3 -= 15L;
				while ((ulong)num3 >= 510uL)
				{
					*(sbyte*)(*(IntPtr*)op)++ = -1;
					*(sbyte*)(*(IntPtr*)op)++ = -1;
					num3 -= 510L;
				}
				if ((ulong)num3 >= 255uL)
				{
					num3 -= 255L;
					*(sbyte*)(*(IntPtr*)op)++ = -1;
				}
				*(sbyte*)(*(IntPtr*)op)++ = (sbyte)num3;
			}
			else
			{
				int num4 = (byte)(sbyte)num3;
				void* ptr3 = ptr;
				*(sbyte*)ptr3 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr3)) + num4);
			}
			*(IntPtr*)ip += (nint)matchLength;
			*(IntPtr*)anchor = *(IntPtr*)ip;
			return 0;
		}
	}
}
