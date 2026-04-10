using System;
using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_withSmallPrefix
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int maxOutputSize, long prefixSize)
	{
		InlineArray8_SByte inlineArray8_SByte = default(InlineArray8_SByte);
		void* ptr = null;
		long num2;
		void* ptr3;
		int num3;
		int num4;
		void* ptr4;
		void* ptr6;
		void* ptr7;
		int num5;
		void* ptr8;
		void* ptr9;
		int num6;
		long num17;
		long num7;
		void* ptr20;
		void* ptr5;
		unchecked
		{
			byte* num = (byte*)dest + -prefixSize;
			num2 = 0L;
			void* ptr2 = null;
			ptr3 = num;
			num3 = 0;
			num4 = 0;
			if (source == null || maxOutputSize < 0)
			{
				return -1;
			}
			ptr = source;
			ptr4 = (byte*)ptr + compressedSize;
			ptr5 = dest;
			ptr6 = (byte*)ptr5 + maxOutputSize;
			ptr7 = ((ptr2 != null) ? ((byte*)ptr2 + num2) : null);
			num5 = (((ulong)num2 < 65536uL) ? 1 : 0);
			ptr8 = (byte*)ptr4 + -14 + -2;
			ptr9 = (byte*)ptr6 + -14 + -18;
			if (maxOutputSize == 0)
			{
				if (num4 != 0)
				{
					return 0;
				}
				return InstructionHelper.Select(compressedSize == 1 && (byte)(*(sbyte*)ptr) == 0, 0, -1);
			}
			if (compressedSize == 0)
			{
				return -1;
			}
			if ((long)ptr6 - (long)ptr5 < 64L)
			{
				goto IL_0c67;
			}
			while (true)
			{
				void* ptr10 = ptr;
				ptr = (byte*)ptr10 + 1;
				num6 = (byte)(*(sbyte*)ptr10);
				num7 = (uint)(num6 >>> 4);
				if (num7 == 15L)
				{
					byte* num8 = (byte*)ptr4 + -15;
					int num9 = 1;
					void* ptr11 = num8;
					void* ptr12 = &ptr;
					long num10 = 0L;
					long num11;
					if (num9 != 0 && (nuint)(nint)(*(IntPtr*)ptr12) >= (nuint)ptr11)
					{
						num11 = -1L;
					}
					else
					{
						long num12 = (byte)(*(*(sbyte**)ptr12));
						*(IntPtr*)ptr12 += (nint)1;
						num10 += num12;
						if ((nuint)(nint)(*(IntPtr*)ptr12) > (nuint)ptr11)
						{
							num11 = -1L;
						}
						else if (num12 != 255L)
						{
							num11 = num10;
						}
						else
						{
							while (true)
							{
								num12 = (byte)(*(*(sbyte**)ptr12));
								*(IntPtr*)ptr12 += (nint)1;
								num10 += num12;
								if ((nuint)(nint)(*(IntPtr*)ptr12) > (nuint)ptr11)
								{
									num11 = -1L;
									break;
								}
								if (num12 != 255L)
								{
									num11 = num10;
									break;
								}
							}
						}
					}
					long num13 = num11;
					if (num13 != -1L)
					{
						num7 += num13;
						if ((ulong)((long)ptr5 + num7) >= (ulong)ptr5 && (ulong)((long)ptr + num7) >= (ulong)ptr)
						{
							if ((byte*)ptr5 + num7 > (byte*)ptr6 + -32 || (byte*)ptr + num7 > (byte*)ptr4 + -32)
							{
								break;
							}
							byte* num14 = (byte*)ptr5 + num7;
							void* ptr13 = ptr;
							void* ptr14 = ptr5;
							void* ptr15 = num14;
							void* ptr16 = ptr13;
							void* ptr17 = ptr14;
							void* ptr18 = ptr16;
							void* ptr19 = ptr15;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr17, ptr18, 16L, isVolatile: false);
								llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr17 + 16, (byte*)ptr18 + 16, 16L, isVolatile: false);
								ptr17 = (byte*)ptr17 + 32;
								ptr18 = (byte*)ptr18 + 32;
							}
							while (ptr17 < ptr19);
							ptr = (byte*)ptr + num7;
							ptr5 = (byte*)ptr5 + num7;
							goto IL_0562;
						}
					}
					goto IL_1739;
				}
				if (ptr > (byte*)ptr4 + -17)
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr, 16L, isVolatile: false);
				ptr = (byte*)ptr + num7;
				ptr5 = (byte*)ptr5 + num7;
				goto IL_0562;
				IL_07ce:
				if (num5 != 0 && (byte*)ptr20 + num2 < ptr3)
				{
					goto IL_1739;
				}
				if (num3 == 2 && ptr20 < ptr3)
				{
					if ((byte*)ptr5 + num7 > (byte*)ptr6 + -5)
					{
						if (num4 == 0)
						{
							goto IL_1739;
						}
						num7 = (((ulong)num7 >= (ulong)((long)ptr6 - (long)ptr5)) ? ((long)ptr6 - (long)ptr5) : num7);
					}
					if ((ulong)num7 <= (ulong)((long)ptr3 - (long)ptr20))
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr5, (byte*)ptr7 + -((long)ptr3 - (long)ptr20), num7, isVolatile: false);
						ptr5 = (byte*)ptr5 + num7;
						continue;
					}
					long num15 = (long)ptr3 - (long)ptr20;
					long num16 = num7 - num15;
					llvm_memcpy_p0_p0_i64.Invoke(ptr5, (byte*)ptr7 + -num15, num15, isVolatile: false);
					ptr5 = (byte*)ptr5 + num15;
					if ((ulong)num16 > (ulong)((long)ptr5 - (long)ptr3))
					{
						void* ptr21 = (byte*)ptr5 + num16;
						void* ptr22 = ptr3;
						while (ptr5 < ptr21)
						{
							void* ptr23 = ptr22;
							ptr22 = (byte*)ptr23 + 1;
							sbyte b = *(sbyte*)ptr23;
							void* ptr24 = ptr5;
							ptr5 = (byte*)ptr24 + 1;
							*(sbyte*)ptr24 = b;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr3, num16, isVolatile: false);
						ptr5 = (byte*)ptr5 + num16;
					}
					continue;
				}
				void* ptr25 = (byte*)ptr5 + num7;
				if ((ulong)num17 < 16uL)
				{
					long num18 = num17;
					void* ptr26 = ptr25;
					void* ptr27 = ptr20;
					void* ptr28 = ptr5;
					long num19 = num18;
					void* ptr29 = ptr26;
					void* ptr30 = ptr27;
					void* ptr31 = ptr28;
					long num20 = num19;
					if (num20 != 1L)
					{
						if (num20 != 2L)
						{
							if (num20 != 4L)
							{
								void* ptr32 = ptr29;
								void* ptr33 = ptr30;
								void* ptr34 = ptr31;
								long num21 = num19;
								void* ptr35 = ptr32;
								void* ptr36 = ptr33;
								void* ptr37 = ptr34;
								if ((ulong)num21 < 8uL)
								{
									LZ4_write32.Invoke(ptr37, 0);
									*(sbyte*)ptr37 = *(sbyte*)ptr36;
									((sbyte*)ptr37)[1] = ((sbyte*)ptr36)[1];
									((sbyte*)ptr37)[2] = ((sbyte*)ptr36)[2];
									((sbyte*)ptr37)[3] = ((sbyte*)ptr36)[3];
									ptr36 = (byte*)ptr36 + (uint)((int*)inc32table.Pointer)[num21];
									llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr37 + 4, ptr36, 4L, isVolatile: false);
									ptr36 = (byte*)ptr36 + -((int*)dec64table.Pointer)[num21];
									ptr37 = (byte*)ptr37 + 8;
								}
								else
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr37, ptr36, 8L, isVolatile: false);
									ptr37 = (byte*)ptr37 + 8;
									ptr36 = (byte*)ptr36 + 8;
								}
								void* ptr38 = ptr36;
								void* ptr39 = ptr37;
								void* ptr40 = ptr35;
								void* ptr41 = ptr38;
								void* ptr42 = ptr39;
								void* ptr43 = ptr41;
								void* ptr44 = ptr40;
								do
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr42, ptr43, 8L, isVolatile: false);
									ptr42 = (byte*)ptr42 + 8;
									ptr43 = (byte*)ptr43 + 8;
								}
								while (ptr42 < ptr44);
								goto IL_0c5e;
							}
							llvm_memcpy_p0_p0_i64.Invoke(&inlineArray8_SByte, ptr30, 4L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 4)), ptr30, 4L, isVolatile: false);
						}
						else
						{
							llvm_memcpy_p0_p0_i64.Invoke(&inlineArray8_SByte, ptr30, 2L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 2)), ptr30, 2L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 4)), &inlineArray8_SByte, 4L, isVolatile: false);
						}
					}
					else
					{
						llvm_memset_p0_i64.Invoke(&inlineArray8_SByte, *(sbyte*)ptr30, 8L, isVolatile: false);
					}
					llvm_memcpy_p0_p0_i64.Invoke(ptr31, &inlineArray8_SByte, 8L, isVolatile: false);
					for (ptr31 = (byte*)ptr31 + 8; ptr31 < ptr29; ptr31 = (byte*)ptr31 + 8)
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr31, &inlineArray8_SByte, 8L, isVolatile: false);
					}
				}
				else
				{
					void* intPtr = ptr25;
					void* ptr45 = ptr20;
					void* ptr46 = ptr5;
					void* ptr47 = intPtr;
					void* ptr48 = ptr45;
					void* ptr49 = ptr46;
					void* ptr50 = ptr48;
					void* ptr51 = ptr47;
					do
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr49, ptr50, 16L, isVolatile: false);
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr49 + 16, (byte*)ptr50 + 16, 16L, isVolatile: false);
						ptr49 = (byte*)ptr49 + 32;
						ptr50 = (byte*)ptr50 + 32;
					}
					while (ptr49 < ptr51);
				}
				goto IL_0c5e;
				IL_0562:
				num17 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr20 = (byte*)ptr5 + -num17;
				num7 = (uint)(num6 & 0xF);
				if (num7 == 15L)
				{
					byte* num22 = (byte*)ptr4 + -5 + 1;
					int num23 = 0;
					void* ptr52 = num22;
					void* ptr53 = &ptr;
					long num24 = 0L;
					long num25;
					if (num23 != 0 && (nuint)(nint)(*(IntPtr*)ptr53) >= (nuint)ptr52)
					{
						num25 = -1L;
					}
					else
					{
						long num26 = (byte)(*(*(sbyte**)ptr53));
						*(IntPtr*)ptr53 += (nint)1;
						num24 += num26;
						if ((nuint)(nint)(*(IntPtr*)ptr53) > (nuint)ptr52)
						{
							num25 = -1L;
						}
						else if (num26 != 255L)
						{
							num25 = num24;
						}
						else
						{
							while (true)
							{
								num26 = (byte)(*(*(sbyte**)ptr53));
								*(IntPtr*)ptr53 += (nint)1;
								num24 += num26;
								if ((nuint)(nint)(*(IntPtr*)ptr53) > (nuint)ptr52)
								{
									num25 = -1L;
									break;
								}
								if (num26 != 255L)
								{
									num25 = num24;
									break;
								}
							}
						}
					}
					long num27 = num25;
					if (num27 != -1L)
					{
						num7 = num7 + num27 + 4L;
						if ((ulong)((long)ptr5 + num7) >= (ulong)ptr5)
						{
							if ((byte*)ptr5 + num7 < (byte*)ptr6 + -64)
							{
								goto IL_07ce;
							}
							goto IL_122b;
						}
					}
					goto IL_1739;
				}
				num7 += 4L;
				if ((byte*)ptr5 + num7 >= (byte*)ptr6 + -64)
				{
					goto IL_122b;
				}
				if ((num3 != 1 && ptr20 < ptr3) || (ulong)num17 < 8uL)
				{
					goto IL_07ce;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr20, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr5 + 8, (byte*)ptr20 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr5 + 16, (byte*)ptr20 + 16, 2L, isVolatile: false);
				ptr5 = (byte*)ptr5 + num7;
				continue;
				IL_0c5e:
				ptr5 = ptr25;
			}
			goto IL_0f38;
		}
		IL_1725:
		return unchecked((int)((long)ptr5 - (long)dest));
		IL_0f38:
		unchecked
		{
			void* ptr25 = (byte*)ptr5 + num7;
			if (ptr25 > (byte*)ptr6 + -12 || (byte*)ptr + num7 > (byte*)ptr4 + -8)
			{
				if (num4 != 0)
				{
					if ((byte*)ptr + num7 > ptr4)
					{
						num7 = (long)ptr4 - (long)ptr;
						ptr25 = (byte*)ptr5 + num7;
					}
					if (ptr25 > ptr6)
					{
						ptr25 = ptr6;
						num7 = (long)ptr6 - (long)ptr5;
					}
				}
				else if ((byte*)ptr + num7 != ptr4 || ptr25 > ptr6)
				{
					goto IL_1739;
				}
				llvm_memmove_p0_p0_i64.Invoke(ptr5, ptr, num7, isVolatile: false);
				ptr = (byte*)ptr + num7;
				ptr5 = (byte*)ptr5 + num7;
				if (num4 == 0 || ptr25 == ptr6 || ptr >= (byte*)ptr4 + -2)
				{
					goto IL_1725;
				}
			}
			else
			{
				void* intPtr2 = ptr25;
				void* ptr54 = ptr;
				void* ptr55 = ptr5;
				void* ptr56 = intPtr2;
				void* ptr57 = ptr54;
				void* ptr58 = ptr55;
				void* ptr59 = ptr57;
				void* ptr60 = ptr56;
				do
				{
					llvm_memcpy_p0_p0_i64.Invoke(ptr58, ptr59, 8L, isVolatile: false);
					ptr58 = (byte*)ptr58 + 8;
					ptr59 = (byte*)ptr59 + 8;
				}
				while (ptr58 < ptr60);
				ptr = (byte*)ptr + num7;
				ptr5 = ptr25;
			}
			num17 = (ushort)LZ4_readLE16.Invoke(ptr);
			ptr = (byte*)ptr + 2;
			ptr20 = (byte*)ptr5 + -num17;
			num7 = (uint)(num6 & 0xF);
			goto IL_10b9;
		}
		IL_10b9:
		if (num7 != 15L)
		{
			goto IL_121b;
		}
		unchecked
		{
			byte* num28 = (byte*)ptr4 + -5 + 1;
			int num29 = 0;
			void* ptr61 = num28;
			void* ptr62 = &ptr;
			long num30 = 0L;
			long num31;
			if (num29 != 0 && (nuint)(nint)(*(IntPtr*)ptr62) >= (nuint)ptr61)
			{
				num31 = -1L;
			}
			else
			{
				long num32 = (byte)(*(*(sbyte**)ptr62));
				*(IntPtr*)ptr62 += (nint)1;
				num30 += num32;
				if ((nuint)(nint)(*(IntPtr*)ptr62) > (nuint)ptr61)
				{
					num31 = -1L;
				}
				else if (num32 != 255L)
				{
					num31 = num30;
				}
				else
				{
					while (true)
					{
						num32 = (byte)(*(*(sbyte**)ptr62));
						*(IntPtr*)ptr62 += (nint)1;
						num30 += num32;
						if ((nuint)(nint)(*(IntPtr*)ptr62) > (nuint)ptr61)
						{
							num31 = -1L;
							break;
						}
						if (num32 != 255L)
						{
							num31 = num30;
							break;
						}
					}
				}
			}
			long num33 = num31;
			if (num33 != -1L)
			{
				num7 += num33;
				if ((ulong)((long)ptr5 + num7) >= (ulong)ptr5)
				{
					goto IL_121b;
				}
			}
			goto IL_1739;
		}
		IL_0c67:
		unchecked
		{
			while (true)
			{
				void* ptr63 = ptr;
				ptr = (byte*)ptr63 + 1;
				num6 = (byte)(*(sbyte*)ptr63);
				num7 = (uint)(num6 >>> 4);
				if (num7 == 15L || !(ptr < ptr8 && ptr5 <= ptr9))
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr, 16L, isVolatile: false);
				ptr5 = (byte*)ptr5 + num7;
				ptr = (byte*)ptr + num7;
				num7 = (uint)(num6 & 0xF);
				num17 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr20 = (byte*)ptr5 + -num17;
				if (num7 == 15L || (ulong)num17 < 8uL || (num3 != 1 && ptr20 < ptr3))
				{
					goto IL_10b9;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr20, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr5 + 8, (byte*)ptr20 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr5 + 16, (byte*)ptr20 + 16, 2L, isVolatile: false);
				ptr5 = (byte*)ptr5 + (num7 + 4L);
			}
			if (num7 != 15L)
			{
				goto IL_0f38;
			}
			byte* num34 = (byte*)ptr4 + -15;
			int num35 = 1;
			void* ptr64 = num34;
			void* ptr65 = &ptr;
			long num36 = 0L;
			long num37;
			if (num35 != 0 && (nuint)(nint)(*(IntPtr*)ptr65) >= (nuint)ptr64)
			{
				num37 = -1L;
			}
			else
			{
				long num38 = (byte)(*(*(sbyte**)ptr65));
				*(IntPtr*)ptr65 += (nint)1;
				num36 += num38;
				if ((nuint)(nint)(*(IntPtr*)ptr65) > (nuint)ptr64)
				{
					num37 = -1L;
				}
				else if (num38 != 255L)
				{
					num37 = num36;
				}
				else
				{
					while (true)
					{
						num38 = (byte)(*(*(sbyte**)ptr65));
						*(IntPtr*)ptr65 += (nint)1;
						num36 += num38;
						if ((nuint)(nint)(*(IntPtr*)ptr65) > (nuint)ptr64)
						{
							num37 = -1L;
							break;
						}
						if (num38 != 255L)
						{
							num37 = num36;
							break;
						}
					}
				}
			}
			long num39 = num37;
			if (num39 != -1L)
			{
				num7 += num39;
				if ((ulong)((long)ptr5 + num7) >= (ulong)ptr5 && (ulong)((long)ptr + num7) >= (ulong)ptr)
				{
					goto IL_0f38;
				}
			}
			goto IL_1739;
		}
		IL_1739:
		return unchecked((int)checked(-unchecked((long)ptr - (long)source))) - 1;
		IL_121b:
		num7 = unchecked(num7 + 4L);
		goto IL_122b;
		IL_122b:
		unchecked
		{
			if (num5 != 0 && (byte*)ptr20 + num2 < ptr3)
			{
				goto IL_1739;
			}
			if (num3 == 2 && ptr20 < ptr3)
			{
				if ((byte*)ptr5 + num7 > (byte*)ptr6 + -5)
				{
					if (num4 == 0)
					{
						goto IL_1739;
					}
					num7 = (((ulong)num7 >= (ulong)((long)ptr6 - (long)ptr5)) ? ((long)ptr6 - (long)ptr5) : num7);
				}
				if ((ulong)num7 <= (ulong)((long)ptr3 - (long)ptr20))
				{
					llvm_memmove_p0_p0_i64.Invoke(ptr5, (byte*)ptr7 + -((long)ptr3 - (long)ptr20), num7, isVolatile: false);
					ptr5 = (byte*)ptr5 + num7;
				}
				else
				{
					long num40 = (long)ptr3 - (long)ptr20;
					long num41 = num7 - num40;
					llvm_memcpy_p0_p0_i64.Invoke(ptr5, (byte*)ptr7 + -num40, num40, isVolatile: false);
					ptr5 = (byte*)ptr5 + num40;
					if ((ulong)num41 > (ulong)((long)ptr5 - (long)ptr3))
					{
						void* ptr66 = (byte*)ptr5 + num41;
						void* ptr67 = ptr3;
						while (ptr5 < ptr66)
						{
							void* ptr68 = ptr67;
							ptr67 = (byte*)ptr68 + 1;
							sbyte b2 = *(sbyte*)ptr68;
							void* ptr69 = ptr5;
							ptr5 = (byte*)ptr69 + 1;
							*(sbyte*)ptr69 = b2;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr3, num41, isVolatile: false);
						ptr5 = (byte*)ptr5 + num41;
					}
				}
			}
			else
			{
				void* ptr25 = (byte*)ptr5 + num7;
				if (num4 != 0 && ptr25 > (byte*)ptr6 + -12)
				{
					long num42 = (((ulong)num7 >= (ulong)((long)ptr6 - (long)ptr5)) ? ((long)ptr6 - (long)ptr5) : num7);
					void* ptr70 = (byte*)ptr20 + num42;
					void* ptr71 = (byte*)ptr5 + num42;
					if (ptr70 > ptr5)
					{
						while (ptr5 < ptr71)
						{
							void* ptr72 = ptr20;
							ptr20 = (byte*)ptr72 + 1;
							sbyte b3 = *(sbyte*)ptr72;
							void* ptr73 = ptr5;
							ptr5 = (byte*)ptr73 + 1;
							*(sbyte*)ptr73 = b3;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr20, num42, isVolatile: false);
					}
					ptr5 = ptr71;
					if (ptr5 == ptr6)
					{
						goto IL_1725;
					}
				}
				else
				{
					if ((ulong)num17 < 8uL)
					{
						LZ4_write32.Invoke(ptr5, 0);
						*(sbyte*)ptr5 = *(sbyte*)ptr20;
						((sbyte*)ptr5)[1] = ((sbyte*)ptr20)[1];
						((sbyte*)ptr5)[2] = ((sbyte*)ptr20)[2];
						((sbyte*)ptr5)[3] = ((sbyte*)ptr20)[3];
						ptr20 = (byte*)ptr20 + (uint)((int*)inc32table.Pointer)[num17];
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr5 + 4, ptr20, 4L, isVolatile: false);
						ptr20 = (byte*)ptr20 + -((int*)dec64table.Pointer)[num17];
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr20, 8L, isVolatile: false);
						ptr20 = (byte*)ptr20 + 8;
					}
					ptr5 = (byte*)ptr5 + 8;
					if (ptr25 > (byte*)ptr6 + -12)
					{
						void* ptr74 = (byte*)ptr6 + -7;
						if (ptr25 > (byte*)ptr6 + -5)
						{
							goto IL_1739;
						}
						if (ptr5 < ptr74)
						{
							void* ptr75 = ptr20;
							void* ptr76 = ptr5;
							void* ptr77 = ptr74;
							void* ptr78 = ptr75;
							void* ptr79 = ptr76;
							void* ptr80 = ptr78;
							void* ptr81 = ptr77;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr79, ptr80, 8L, isVolatile: false);
								ptr79 = (byte*)ptr79 + 8;
								ptr80 = (byte*)ptr80 + 8;
							}
							while (ptr79 < ptr81);
							ptr20 = (byte*)ptr20 + ((long)ptr74 - (long)ptr5);
							ptr5 = ptr74;
						}
						while (ptr5 < ptr25)
						{
							void* ptr82 = ptr20;
							ptr20 = (byte*)ptr82 + 1;
							sbyte b4 = *(sbyte*)ptr82;
							void* ptr83 = ptr5;
							ptr5 = (byte*)ptr83 + 1;
							*(sbyte*)ptr83 = b4;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr20, 8L, isVolatile: false);
						if ((ulong)num7 > 16uL)
						{
							void* intPtr3 = ptr25;
							sbyte* ptr84 = (sbyte*)ptr20 + 8;
							sbyte* ptr85 = (sbyte*)ptr5 + 8;
							void* ptr86 = intPtr3;
							void* ptr87 = ptr84;
							void* ptr88 = ptr85;
							void* ptr89 = ptr87;
							void* ptr90 = ptr86;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr88, ptr89, 8L, isVolatile: false);
								ptr88 = (byte*)ptr88 + 8;
								ptr89 = (byte*)ptr89 + 8;
							}
							while (ptr88 < ptr90);
						}
					}
					ptr5 = ptr25;
				}
			}
			goto IL_0c67;
		}
	}
}
