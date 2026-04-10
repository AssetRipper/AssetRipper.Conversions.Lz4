using System;
using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_forceExtDict
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int maxOutputSize, void* dictStart, long dictSize)
	{
		InlineArray8_SByte inlineArray8_SByte = default(InlineArray8_SByte);
		void* ptr = null;
		int num = 2;
		int num2 = 0;
		if (source == null || maxOutputSize < 0)
		{
			return -1;
		}
		ptr = source;
		void* ptr2;
		void* ptr4;
		void* ptr5;
		int num3;
		void* ptr6;
		void* ptr7;
		int num4;
		long num15;
		long num5;
		void* ptr18;
		void* ptr3;
		unchecked
		{
			ptr2 = (byte*)ptr + compressedSize;
			ptr3 = dest;
			ptr4 = (byte*)ptr3 + maxOutputSize;
			ptr5 = ((dictStart != null) ? ((byte*)dictStart + dictSize) : null);
			num3 = (((ulong)dictSize < 65536uL) ? 1 : 0);
			ptr6 = (byte*)ptr2 + -14 + -2;
			ptr7 = (byte*)ptr4 + -14 + -18;
			if (maxOutputSize == 0)
			{
				if (num2 != 0)
				{
					return 0;
				}
				return InstructionHelper.Select(compressedSize == 1 && (byte)(*(sbyte*)ptr) == 0, 0, -1);
			}
			if (compressedSize == 0)
			{
				return -1;
			}
			if ((long)ptr4 - (long)ptr3 < 64L)
			{
				goto IL_0c55;
			}
			while (true)
			{
				void* ptr8 = ptr;
				ptr = (byte*)ptr8 + 1;
				num4 = (byte)(*(sbyte*)ptr8);
				num5 = (uint)(num4 >>> 4);
				if (num5 == 15L)
				{
					byte* num6 = (byte*)ptr2 + -15;
					int num7 = 1;
					void* ptr9 = num6;
					void* ptr10 = &ptr;
					long num8 = 0L;
					long num9;
					if (num7 != 0 && (nuint)(nint)(*(IntPtr*)ptr10) >= (nuint)ptr9)
					{
						num9 = -1L;
					}
					else
					{
						long num10 = (byte)(*(*(sbyte**)ptr10));
						*(IntPtr*)ptr10 += (nint)1;
						num8 += num10;
						if ((nuint)(nint)(*(IntPtr*)ptr10) > (nuint)ptr9)
						{
							num9 = -1L;
						}
						else if (num10 != 255L)
						{
							num9 = num8;
						}
						else
						{
							while (true)
							{
								num10 = (byte)(*(*(sbyte**)ptr10));
								*(IntPtr*)ptr10 += (nint)1;
								num8 += num10;
								if ((nuint)(nint)(*(IntPtr*)ptr10) > (nuint)ptr9)
								{
									num9 = -1L;
									break;
								}
								if (num10 != 255L)
								{
									num9 = num8;
									break;
								}
							}
						}
					}
					long num11 = num9;
					if (num11 != -1L)
					{
						num5 += num11;
						if ((ulong)((long)ptr3 + num5) >= (ulong)ptr3 && (ulong)((long)ptr + num5) >= (ulong)ptr)
						{
							if ((byte*)ptr3 + num5 > (byte*)ptr4 + -32 || (byte*)ptr + num5 > (byte*)ptr2 + -32)
							{
								break;
							}
							byte* num12 = (byte*)ptr3 + num5;
							void* ptr11 = ptr;
							void* ptr12 = ptr3;
							void* ptr13 = num12;
							void* ptr14 = ptr11;
							void* ptr15 = ptr12;
							void* ptr16 = ptr14;
							void* ptr17 = ptr13;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr15, ptr16, 16L, isVolatile: false);
								llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr15 + 16, (byte*)ptr16 + 16, 16L, isVolatile: false);
								ptr15 = (byte*)ptr15 + 32;
								ptr16 = (byte*)ptr16 + 32;
							}
							while (ptr15 < ptr17);
							ptr = (byte*)ptr + num5;
							ptr3 = (byte*)ptr3 + num5;
							goto IL_0550;
						}
					}
					goto IL_1723;
				}
				if (ptr > (byte*)ptr2 + -17)
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr, 16L, isVolatile: false);
				ptr = (byte*)ptr + num5;
				ptr3 = (byte*)ptr3 + num5;
				goto IL_0550;
				IL_07bc:
				if (num3 != 0 && (byte*)ptr18 + dictSize < dest)
				{
					goto IL_1723;
				}
				if (num == 2 && ptr18 < dest)
				{
					if ((byte*)ptr3 + num5 > (byte*)ptr4 + -5)
					{
						if (num2 == 0)
						{
							goto IL_1723;
						}
						num5 = (((ulong)num5 >= (ulong)((long)ptr4 - (long)ptr3)) ? ((long)ptr4 - (long)ptr3) : num5);
					}
					if ((ulong)num5 <= (ulong)((long)dest - (long)ptr18))
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr3, (byte*)ptr5 + -((long)dest - (long)ptr18), num5, isVolatile: false);
						ptr3 = (byte*)ptr3 + num5;
						continue;
					}
					long num13 = (long)dest - (long)ptr18;
					long num14 = num5 - num13;
					llvm_memcpy_p0_p0_i64.Invoke(ptr3, (byte*)ptr5 + -num13, num13, isVolatile: false);
					ptr3 = (byte*)ptr3 + num13;
					if ((ulong)num14 > (ulong)((long)ptr3 - (long)dest))
					{
						void* ptr19 = (byte*)ptr3 + num14;
						void* ptr20 = dest;
						while (ptr3 < ptr19)
						{
							void* ptr21 = ptr20;
							ptr20 = (byte*)ptr21 + 1;
							sbyte b = *(sbyte*)ptr21;
							void* ptr22 = ptr3;
							ptr3 = (byte*)ptr22 + 1;
							*(sbyte*)ptr22 = b;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, dest, num14, isVolatile: false);
						ptr3 = (byte*)ptr3 + num14;
					}
					continue;
				}
				void* ptr23 = (byte*)ptr3 + num5;
				if ((ulong)num15 < 16uL)
				{
					long num16 = num15;
					void* ptr24 = ptr23;
					void* ptr25 = ptr18;
					void* ptr26 = ptr3;
					long num17 = num16;
					void* ptr27 = ptr24;
					void* ptr28 = ptr25;
					void* ptr29 = ptr26;
					long num18 = num17;
					if (num18 != 1L)
					{
						if (num18 != 2L)
						{
							if (num18 != 4L)
							{
								void* ptr30 = ptr27;
								void* ptr31 = ptr28;
								void* ptr32 = ptr29;
								long num19 = num17;
								void* ptr33 = ptr30;
								void* ptr34 = ptr31;
								void* ptr35 = ptr32;
								if ((ulong)num19 < 8uL)
								{
									LZ4_write32.Invoke(ptr35, 0);
									*(sbyte*)ptr35 = *(sbyte*)ptr34;
									((sbyte*)ptr35)[1] = ((sbyte*)ptr34)[1];
									((sbyte*)ptr35)[2] = ((sbyte*)ptr34)[2];
									((sbyte*)ptr35)[3] = ((sbyte*)ptr34)[3];
									ptr34 = (byte*)ptr34 + (uint)((int*)inc32table.Pointer)[num19];
									llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr35 + 4, ptr34, 4L, isVolatile: false);
									ptr34 = (byte*)ptr34 + -((int*)dec64table.Pointer)[num19];
									ptr35 = (byte*)ptr35 + 8;
								}
								else
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr35, ptr34, 8L, isVolatile: false);
									ptr35 = (byte*)ptr35 + 8;
									ptr34 = (byte*)ptr34 + 8;
								}
								void* ptr36 = ptr34;
								void* ptr37 = ptr35;
								void* ptr38 = ptr33;
								void* ptr39 = ptr36;
								void* ptr40 = ptr37;
								void* ptr41 = ptr39;
								void* ptr42 = ptr38;
								do
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr40, ptr41, 8L, isVolatile: false);
									ptr40 = (byte*)ptr40 + 8;
									ptr41 = (byte*)ptr41 + 8;
								}
								while (ptr40 < ptr42);
								goto IL_0c4c;
							}
							llvm_memcpy_p0_p0_i64.Invoke(&inlineArray8_SByte, ptr28, 4L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 4)), ptr28, 4L, isVolatile: false);
						}
						else
						{
							llvm_memcpy_p0_p0_i64.Invoke(&inlineArray8_SByte, ptr28, 2L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 2)), ptr28, 2L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 4)), &inlineArray8_SByte, 4L, isVolatile: false);
						}
					}
					else
					{
						llvm_memset_p0_i64.Invoke(&inlineArray8_SByte, *(sbyte*)ptr28, 8L, isVolatile: false);
					}
					llvm_memcpy_p0_p0_i64.Invoke(ptr29, &inlineArray8_SByte, 8L, isVolatile: false);
					for (ptr29 = (byte*)ptr29 + 8; ptr29 < ptr27; ptr29 = (byte*)ptr29 + 8)
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr29, &inlineArray8_SByte, 8L, isVolatile: false);
					}
				}
				else
				{
					void* intPtr = ptr23;
					void* ptr43 = ptr18;
					void* ptr44 = ptr3;
					void* ptr45 = intPtr;
					void* ptr46 = ptr43;
					void* ptr47 = ptr44;
					void* ptr48 = ptr46;
					void* ptr49 = ptr45;
					do
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr47, ptr48, 16L, isVolatile: false);
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr47 + 16, (byte*)ptr48 + 16, 16L, isVolatile: false);
						ptr47 = (byte*)ptr47 + 32;
						ptr48 = (byte*)ptr48 + 32;
					}
					while (ptr47 < ptr49);
				}
				goto IL_0c4c;
				IL_0550:
				num15 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr18 = (byte*)ptr3 + -num15;
				num5 = (uint)(num4 & 0xF);
				if (num5 == 15L)
				{
					byte* num20 = (byte*)ptr2 + -5 + 1;
					int num21 = 0;
					void* ptr50 = num20;
					void* ptr51 = &ptr;
					long num22 = 0L;
					long num23;
					if (num21 != 0 && (nuint)(nint)(*(IntPtr*)ptr51) >= (nuint)ptr50)
					{
						num23 = -1L;
					}
					else
					{
						long num24 = (byte)(*(*(sbyte**)ptr51));
						*(IntPtr*)ptr51 += (nint)1;
						num22 += num24;
						if ((nuint)(nint)(*(IntPtr*)ptr51) > (nuint)ptr50)
						{
							num23 = -1L;
						}
						else if (num24 != 255L)
						{
							num23 = num22;
						}
						else
						{
							while (true)
							{
								num24 = (byte)(*(*(sbyte**)ptr51));
								*(IntPtr*)ptr51 += (nint)1;
								num22 += num24;
								if ((nuint)(nint)(*(IntPtr*)ptr51) > (nuint)ptr50)
								{
									num23 = -1L;
									break;
								}
								if (num24 != 255L)
								{
									num23 = num22;
									break;
								}
							}
						}
					}
					long num25 = num23;
					if (num25 != -1L)
					{
						num5 = num5 + num25 + 4L;
						if ((ulong)((long)ptr3 + num5) >= (ulong)ptr3)
						{
							if ((byte*)ptr3 + num5 < (byte*)ptr4 + -64)
							{
								goto IL_07bc;
							}
							goto IL_1219;
						}
					}
					goto IL_1723;
				}
				num5 += 4L;
				if ((byte*)ptr3 + num5 >= (byte*)ptr4 + -64)
				{
					goto IL_1219;
				}
				if ((num != 1 && ptr18 < dest) || (ulong)num15 < 8uL)
				{
					goto IL_07bc;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr18, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 8, (byte*)ptr18 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 16, (byte*)ptr18 + 16, 2L, isVolatile: false);
				ptr3 = (byte*)ptr3 + num5;
				continue;
				IL_0c4c:
				ptr3 = ptr23;
			}
			goto IL_0f26;
		}
		IL_170f:
		return unchecked((int)((long)ptr3 - (long)dest));
		IL_0f26:
		unchecked
		{
			void* ptr23 = (byte*)ptr3 + num5;
			if (ptr23 > (byte*)ptr4 + -12 || (byte*)ptr + num5 > (byte*)ptr2 + -8)
			{
				if (num2 != 0)
				{
					if ((byte*)ptr + num5 > ptr2)
					{
						num5 = (long)ptr2 - (long)ptr;
						ptr23 = (byte*)ptr3 + num5;
					}
					if (ptr23 > ptr4)
					{
						ptr23 = ptr4;
						num5 = (long)ptr4 - (long)ptr3;
					}
				}
				else if ((byte*)ptr + num5 != ptr2 || ptr23 > ptr4)
				{
					goto IL_1723;
				}
				llvm_memmove_p0_p0_i64.Invoke(ptr3, ptr, num5, isVolatile: false);
				ptr = (byte*)ptr + num5;
				ptr3 = (byte*)ptr3 + num5;
				if (num2 == 0 || ptr23 == ptr4 || ptr >= (byte*)ptr2 + -2)
				{
					goto IL_170f;
				}
			}
			else
			{
				void* intPtr2 = ptr23;
				void* ptr52 = ptr;
				void* ptr53 = ptr3;
				void* ptr54 = intPtr2;
				void* ptr55 = ptr52;
				void* ptr56 = ptr53;
				void* ptr57 = ptr55;
				void* ptr58 = ptr54;
				do
				{
					llvm_memcpy_p0_p0_i64.Invoke(ptr56, ptr57, 8L, isVolatile: false);
					ptr56 = (byte*)ptr56 + 8;
					ptr57 = (byte*)ptr57 + 8;
				}
				while (ptr56 < ptr58);
				ptr = (byte*)ptr + num5;
				ptr3 = ptr23;
			}
			num15 = (ushort)LZ4_readLE16.Invoke(ptr);
			ptr = (byte*)ptr + 2;
			ptr18 = (byte*)ptr3 + -num15;
			num5 = (uint)(num4 & 0xF);
			goto IL_10a7;
		}
		IL_10a7:
		if (num5 != 15L)
		{
			goto IL_1209;
		}
		unchecked
		{
			byte* num26 = (byte*)ptr2 + -5 + 1;
			int num27 = 0;
			void* ptr59 = num26;
			void* ptr60 = &ptr;
			long num28 = 0L;
			long num29;
			if (num27 != 0 && (nuint)(nint)(*(IntPtr*)ptr60) >= (nuint)ptr59)
			{
				num29 = -1L;
			}
			else
			{
				long num30 = (byte)(*(*(sbyte**)ptr60));
				*(IntPtr*)ptr60 += (nint)1;
				num28 += num30;
				if ((nuint)(nint)(*(IntPtr*)ptr60) > (nuint)ptr59)
				{
					num29 = -1L;
				}
				else if (num30 != 255L)
				{
					num29 = num28;
				}
				else
				{
					while (true)
					{
						num30 = (byte)(*(*(sbyte**)ptr60));
						*(IntPtr*)ptr60 += (nint)1;
						num28 += num30;
						if ((nuint)(nint)(*(IntPtr*)ptr60) > (nuint)ptr59)
						{
							num29 = -1L;
							break;
						}
						if (num30 != 255L)
						{
							num29 = num28;
							break;
						}
					}
				}
			}
			long num31 = num29;
			if (num31 != -1L)
			{
				num5 += num31;
				if ((ulong)((long)ptr3 + num5) >= (ulong)ptr3)
				{
					goto IL_1209;
				}
			}
			goto IL_1723;
		}
		IL_0c55:
		unchecked
		{
			while (true)
			{
				void* ptr61 = ptr;
				ptr = (byte*)ptr61 + 1;
				num4 = (byte)(*(sbyte*)ptr61);
				num5 = (uint)(num4 >>> 4);
				if (num5 == 15L || !(ptr < ptr6 && ptr3 <= ptr7))
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr, 16L, isVolatile: false);
				ptr3 = (byte*)ptr3 + num5;
				ptr = (byte*)ptr + num5;
				num5 = (uint)(num4 & 0xF);
				num15 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr18 = (byte*)ptr3 + -num15;
				if (num5 == 15L || (ulong)num15 < 8uL || (num != 1 && ptr18 < dest))
				{
					goto IL_10a7;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr18, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 8, (byte*)ptr18 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 16, (byte*)ptr18 + 16, 2L, isVolatile: false);
				ptr3 = (byte*)ptr3 + (num5 + 4L);
			}
			if (num5 != 15L)
			{
				goto IL_0f26;
			}
			byte* num32 = (byte*)ptr2 + -15;
			int num33 = 1;
			void* ptr62 = num32;
			void* ptr63 = &ptr;
			long num34 = 0L;
			long num35;
			if (num33 != 0 && (nuint)(nint)(*(IntPtr*)ptr63) >= (nuint)ptr62)
			{
				num35 = -1L;
			}
			else
			{
				long num36 = (byte)(*(*(sbyte**)ptr63));
				*(IntPtr*)ptr63 += (nint)1;
				num34 += num36;
				if ((nuint)(nint)(*(IntPtr*)ptr63) > (nuint)ptr62)
				{
					num35 = -1L;
				}
				else if (num36 != 255L)
				{
					num35 = num34;
				}
				else
				{
					while (true)
					{
						num36 = (byte)(*(*(sbyte**)ptr63));
						*(IntPtr*)ptr63 += (nint)1;
						num34 += num36;
						if ((nuint)(nint)(*(IntPtr*)ptr63) > (nuint)ptr62)
						{
							num35 = -1L;
							break;
						}
						if (num36 != 255L)
						{
							num35 = num34;
							break;
						}
					}
				}
			}
			long num37 = num35;
			if (num37 != -1L)
			{
				num5 += num37;
				if ((ulong)((long)ptr3 + num5) >= (ulong)ptr3 && (ulong)((long)ptr + num5) >= (ulong)ptr)
				{
					goto IL_0f26;
				}
			}
			goto IL_1723;
		}
		IL_1723:
		return unchecked((int)checked(-unchecked((long)ptr - (long)source))) - 1;
		IL_1209:
		num5 = unchecked(num5 + 4L);
		goto IL_1219;
		IL_1219:
		unchecked
		{
			if (num3 != 0 && (byte*)ptr18 + dictSize < dest)
			{
				goto IL_1723;
			}
			if (num == 2 && ptr18 < dest)
			{
				if ((byte*)ptr3 + num5 > (byte*)ptr4 + -5)
				{
					if (num2 == 0)
					{
						goto IL_1723;
					}
					num5 = (((ulong)num5 >= (ulong)((long)ptr4 - (long)ptr3)) ? ((long)ptr4 - (long)ptr3) : num5);
				}
				if ((ulong)num5 <= (ulong)((long)dest - (long)ptr18))
				{
					llvm_memmove_p0_p0_i64.Invoke(ptr3, (byte*)ptr5 + -((long)dest - (long)ptr18), num5, isVolatile: false);
					ptr3 = (byte*)ptr3 + num5;
				}
				else
				{
					long num38 = (long)dest - (long)ptr18;
					long num39 = num5 - num38;
					llvm_memcpy_p0_p0_i64.Invoke(ptr3, (byte*)ptr5 + -num38, num38, isVolatile: false);
					ptr3 = (byte*)ptr3 + num38;
					if ((ulong)num39 > (ulong)((long)ptr3 - (long)dest))
					{
						void* ptr64 = (byte*)ptr3 + num39;
						void* ptr65 = dest;
						while (ptr3 < ptr64)
						{
							void* ptr66 = ptr65;
							ptr65 = (byte*)ptr66 + 1;
							sbyte b2 = *(sbyte*)ptr66;
							void* ptr67 = ptr3;
							ptr3 = (byte*)ptr67 + 1;
							*(sbyte*)ptr67 = b2;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, dest, num39, isVolatile: false);
						ptr3 = (byte*)ptr3 + num39;
					}
				}
			}
			else
			{
				void* ptr23 = (byte*)ptr3 + num5;
				if (num2 != 0 && ptr23 > (byte*)ptr4 + -12)
				{
					long num40 = (((ulong)num5 >= (ulong)((long)ptr4 - (long)ptr3)) ? ((long)ptr4 - (long)ptr3) : num5);
					void* ptr68 = (byte*)ptr18 + num40;
					void* ptr69 = (byte*)ptr3 + num40;
					if (ptr68 > ptr3)
					{
						while (ptr3 < ptr69)
						{
							void* ptr70 = ptr18;
							ptr18 = (byte*)ptr70 + 1;
							sbyte b3 = *(sbyte*)ptr70;
							void* ptr71 = ptr3;
							ptr3 = (byte*)ptr71 + 1;
							*(sbyte*)ptr71 = b3;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr18, num40, isVolatile: false);
					}
					ptr3 = ptr69;
					if (ptr3 == ptr4)
					{
						goto IL_170f;
					}
				}
				else
				{
					if ((ulong)num15 < 8uL)
					{
						LZ4_write32.Invoke(ptr3, 0);
						*(sbyte*)ptr3 = *(sbyte*)ptr18;
						((sbyte*)ptr3)[1] = ((sbyte*)ptr18)[1];
						((sbyte*)ptr3)[2] = ((sbyte*)ptr18)[2];
						((sbyte*)ptr3)[3] = ((sbyte*)ptr18)[3];
						ptr18 = (byte*)ptr18 + (uint)((int*)inc32table.Pointer)[num15];
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 4, ptr18, 4L, isVolatile: false);
						ptr18 = (byte*)ptr18 + -((int*)dec64table.Pointer)[num15];
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr18, 8L, isVolatile: false);
						ptr18 = (byte*)ptr18 + 8;
					}
					ptr3 = (byte*)ptr3 + 8;
					if (ptr23 > (byte*)ptr4 + -12)
					{
						void* ptr72 = (byte*)ptr4 + -7;
						if (ptr23 > (byte*)ptr4 + -5)
						{
							goto IL_1723;
						}
						if (ptr3 < ptr72)
						{
							void* ptr73 = ptr18;
							void* ptr74 = ptr3;
							void* ptr75 = ptr72;
							void* ptr76 = ptr73;
							void* ptr77 = ptr74;
							void* ptr78 = ptr76;
							void* ptr79 = ptr75;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr77, ptr78, 8L, isVolatile: false);
								ptr77 = (byte*)ptr77 + 8;
								ptr78 = (byte*)ptr78 + 8;
							}
							while (ptr77 < ptr79);
							ptr18 = (byte*)ptr18 + ((long)ptr72 - (long)ptr3);
							ptr3 = ptr72;
						}
						while (ptr3 < ptr23)
						{
							void* ptr80 = ptr18;
							ptr18 = (byte*)ptr80 + 1;
							sbyte b4 = *(sbyte*)ptr80;
							void* ptr81 = ptr3;
							ptr3 = (byte*)ptr81 + 1;
							*(sbyte*)ptr81 = b4;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr18, 8L, isVolatile: false);
						if ((ulong)num5 > 16uL)
						{
							void* intPtr3 = ptr23;
							sbyte* ptr82 = (sbyte*)ptr18 + 8;
							sbyte* ptr83 = (sbyte*)ptr3 + 8;
							void* ptr84 = intPtr3;
							void* ptr85 = ptr82;
							void* ptr86 = ptr83;
							void* ptr87 = ptr85;
							void* ptr88 = ptr84;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr86, ptr87, 8L, isVolatile: false);
								ptr86 = (byte*)ptr86 + 8;
								ptr87 = (byte*)ptr87 + 8;
							}
							while (ptr86 < ptr88);
						}
					}
					ptr3 = ptr23;
				}
			}
			goto IL_0c55;
		}
	}
}
