using System;
using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int maxDecompressedSize)
	{
		InlineArray8_SByte inlineArray8_SByte = default(InlineArray8_SByte);
		void* ptr = null;
		long num = 0L;
		void* ptr2 = null;
		int num2 = 0;
		int num3 = 0;
		if (source == null || maxDecompressedSize < 0)
		{
			return -1;
		}
		ptr = source;
		void* ptr3;
		void* ptr5;
		void* ptr6;
		int num4;
		void* ptr7;
		void* ptr8;
		int num5;
		long num16;
		long num6;
		void* ptr19;
		void* ptr4;
		unchecked
		{
			ptr3 = (byte*)ptr + compressedSize;
			ptr4 = dest;
			ptr5 = (byte*)ptr4 + maxDecompressedSize;
			ptr6 = ((ptr2 != null) ? ((byte*)ptr2 + num) : null);
			num4 = (((ulong)num < 65536uL) ? 1 : 0);
			ptr7 = (byte*)ptr3 + -14 + -2;
			ptr8 = (byte*)ptr5 + -14 + -18;
			if (maxDecompressedSize == 0)
			{
				if (num3 != 0)
				{
					return 0;
				}
				return InstructionHelper.Select(compressedSize == 1 && (byte)(*(sbyte*)ptr) == 0, 0, -1);
			}
			if (compressedSize == 0)
			{
				return -1;
			}
			if ((long)ptr5 - (long)ptr4 < 64L)
			{
				goto IL_0c45;
			}
			while (true)
			{
				void* ptr9 = ptr;
				ptr = (byte*)ptr9 + 1;
				num5 = (byte)(*(sbyte*)ptr9);
				num6 = (uint)(num5 >>> 4);
				if (num6 == 15L)
				{
					byte* num7 = (byte*)ptr3 + -15;
					int num8 = 1;
					void* ptr10 = num7;
					void* ptr11 = &ptr;
					long num9 = 0L;
					long num10;
					if (num8 != 0 && (nuint)(nint)(*(IntPtr*)ptr11) >= (nuint)ptr10)
					{
						num10 = -1L;
					}
					else
					{
						long num11 = (byte)(*(*(sbyte**)ptr11));
						*(IntPtr*)ptr11 += (nint)1;
						num9 += num11;
						if ((nuint)(nint)(*(IntPtr*)ptr11) > (nuint)ptr10)
						{
							num10 = -1L;
						}
						else if (num11 != 255L)
						{
							num10 = num9;
						}
						else
						{
							while (true)
							{
								num11 = (byte)(*(*(sbyte**)ptr11));
								*(IntPtr*)ptr11 += (nint)1;
								num9 += num11;
								if ((nuint)(nint)(*(IntPtr*)ptr11) > (nuint)ptr10)
								{
									num10 = -1L;
									break;
								}
								if (num11 != 255L)
								{
									num10 = num9;
									break;
								}
							}
						}
					}
					long num12 = num10;
					if (num12 != -1L)
					{
						num6 += num12;
						if ((ulong)((long)ptr4 + num6) >= (ulong)ptr4 && (ulong)((long)ptr + num6) >= (ulong)ptr)
						{
							if ((byte*)ptr4 + num6 > (byte*)ptr5 + -32 || (byte*)ptr + num6 > (byte*)ptr3 + -32)
							{
								break;
							}
							byte* num13 = (byte*)ptr4 + num6;
							void* ptr12 = ptr;
							void* ptr13 = ptr4;
							void* ptr14 = num13;
							void* ptr15 = ptr12;
							void* ptr16 = ptr13;
							void* ptr17 = ptr15;
							void* ptr18 = ptr14;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr16, ptr17, 16L, isVolatile: false);
								llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr16 + 16, (byte*)ptr17 + 16, 16L, isVolatile: false);
								ptr16 = (byte*)ptr16 + 32;
								ptr17 = (byte*)ptr17 + 32;
							}
							while (ptr16 < ptr18);
							ptr = (byte*)ptr + num6;
							ptr4 = (byte*)ptr4 + num6;
							goto IL_0540;
						}
					}
					goto IL_16ff;
				}
				if (ptr > (byte*)ptr3 + -17)
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr, 16L, isVolatile: false);
				ptr = (byte*)ptr + num6;
				ptr4 = (byte*)ptr4 + num6;
				goto IL_0540;
				IL_07ac:
				if (num4 != 0 && (byte*)ptr19 + num < dest)
				{
					goto IL_16ff;
				}
				if (num2 == 2 && ptr19 < dest)
				{
					if ((byte*)ptr4 + num6 > (byte*)ptr5 + -5)
					{
						if (num3 == 0)
						{
							goto IL_16ff;
						}
						num6 = (((ulong)num6 >= (ulong)((long)ptr5 - (long)ptr4)) ? ((long)ptr5 - (long)ptr4) : num6);
					}
					if ((ulong)num6 <= (ulong)((long)dest - (long)ptr19))
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr4, (byte*)ptr6 + -((long)dest - (long)ptr19), num6, isVolatile: false);
						ptr4 = (byte*)ptr4 + num6;
						continue;
					}
					long num14 = (long)dest - (long)ptr19;
					long num15 = num6 - num14;
					llvm_memcpy_p0_p0_i64.Invoke(ptr4, (byte*)ptr6 + -num14, num14, isVolatile: false);
					ptr4 = (byte*)ptr4 + num14;
					if ((ulong)num15 > (ulong)((long)ptr4 - (long)dest))
					{
						void* ptr20 = (byte*)ptr4 + num15;
						void* ptr21 = dest;
						while (ptr4 < ptr20)
						{
							void* ptr22 = ptr21;
							ptr21 = (byte*)ptr22 + 1;
							sbyte b = *(sbyte*)ptr22;
							void* ptr23 = ptr4;
							ptr4 = (byte*)ptr23 + 1;
							*(sbyte*)ptr23 = b;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr4, dest, num15, isVolatile: false);
						ptr4 = (byte*)ptr4 + num15;
					}
					continue;
				}
				void* ptr24 = (byte*)ptr4 + num6;
				if ((ulong)num16 < 16uL)
				{
					long num17 = num16;
					void* ptr25 = ptr24;
					void* ptr26 = ptr19;
					void* ptr27 = ptr4;
					long num18 = num17;
					void* ptr28 = ptr25;
					void* ptr29 = ptr26;
					void* ptr30 = ptr27;
					long num19 = num18;
					if (num19 != 1L)
					{
						if (num19 != 2L)
						{
							if (num19 != 4L)
							{
								void* ptr31 = ptr28;
								void* ptr32 = ptr29;
								void* ptr33 = ptr30;
								long num20 = num18;
								void* ptr34 = ptr31;
								void* ptr35 = ptr32;
								void* ptr36 = ptr33;
								if ((ulong)num20 < 8uL)
								{
									LZ4_write32.Invoke(ptr36, 0);
									*(sbyte*)ptr36 = *(sbyte*)ptr35;
									((sbyte*)ptr36)[1] = ((sbyte*)ptr35)[1];
									((sbyte*)ptr36)[2] = ((sbyte*)ptr35)[2];
									((sbyte*)ptr36)[3] = ((sbyte*)ptr35)[3];
									ptr35 = (byte*)ptr35 + (uint)((int*)inc32table.Pointer)[num20];
									llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr36 + 4, ptr35, 4L, isVolatile: false);
									ptr35 = (byte*)ptr35 + -((int*)dec64table.Pointer)[num20];
									ptr36 = (byte*)ptr36 + 8;
								}
								else
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr36, ptr35, 8L, isVolatile: false);
									ptr36 = (byte*)ptr36 + 8;
									ptr35 = (byte*)ptr35 + 8;
								}
								void* ptr37 = ptr35;
								void* ptr38 = ptr36;
								void* ptr39 = ptr34;
								void* ptr40 = ptr37;
								void* ptr41 = ptr38;
								void* ptr42 = ptr40;
								void* ptr43 = ptr39;
								do
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr41, ptr42, 8L, isVolatile: false);
									ptr41 = (byte*)ptr41 + 8;
									ptr42 = (byte*)ptr42 + 8;
								}
								while (ptr41 < ptr43);
								goto IL_0c3c;
							}
							llvm_memcpy_p0_p0_i64.Invoke(&inlineArray8_SByte, ptr29, 4L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 4)), ptr29, 4L, isVolatile: false);
						}
						else
						{
							llvm_memcpy_p0_p0_i64.Invoke(&inlineArray8_SByte, ptr29, 2L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 2)), ptr29, 2L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 4)), &inlineArray8_SByte, 4L, isVolatile: false);
						}
					}
					else
					{
						llvm_memset_p0_i64.Invoke(&inlineArray8_SByte, *(sbyte*)ptr29, 8L, isVolatile: false);
					}
					llvm_memcpy_p0_p0_i64.Invoke(ptr30, &inlineArray8_SByte, 8L, isVolatile: false);
					for (ptr30 = (byte*)ptr30 + 8; ptr30 < ptr28; ptr30 = (byte*)ptr30 + 8)
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr30, &inlineArray8_SByte, 8L, isVolatile: false);
					}
				}
				else
				{
					void* intPtr = ptr24;
					void* ptr44 = ptr19;
					void* ptr45 = ptr4;
					void* ptr46 = intPtr;
					void* ptr47 = ptr44;
					void* ptr48 = ptr45;
					void* ptr49 = ptr47;
					void* ptr50 = ptr46;
					do
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr48, ptr49, 16L, isVolatile: false);
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr48 + 16, (byte*)ptr49 + 16, 16L, isVolatile: false);
						ptr48 = (byte*)ptr48 + 32;
						ptr49 = (byte*)ptr49 + 32;
					}
					while (ptr48 < ptr50);
				}
				goto IL_0c3c;
				IL_0540:
				num16 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr19 = (byte*)ptr4 + -num16;
				num6 = (uint)(num5 & 0xF);
				if (num6 == 15L)
				{
					byte* num21 = (byte*)ptr3 + -5 + 1;
					int num22 = 0;
					void* ptr51 = num21;
					void* ptr52 = &ptr;
					long num23 = 0L;
					long num24;
					if (num22 != 0 && (nuint)(nint)(*(IntPtr*)ptr52) >= (nuint)ptr51)
					{
						num24 = -1L;
					}
					else
					{
						long num25 = (byte)(*(*(sbyte**)ptr52));
						*(IntPtr*)ptr52 += (nint)1;
						num23 += num25;
						if ((nuint)(nint)(*(IntPtr*)ptr52) > (nuint)ptr51)
						{
							num24 = -1L;
						}
						else if (num25 != 255L)
						{
							num24 = num23;
						}
						else
						{
							while (true)
							{
								num25 = (byte)(*(*(sbyte**)ptr52));
								*(IntPtr*)ptr52 += (nint)1;
								num23 += num25;
								if ((nuint)(nint)(*(IntPtr*)ptr52) > (nuint)ptr51)
								{
									num24 = -1L;
									break;
								}
								if (num25 != 255L)
								{
									num24 = num23;
									break;
								}
							}
						}
					}
					long num26 = num24;
					if (num26 != -1L)
					{
						num6 = num6 + num26 + 4L;
						if ((ulong)((long)ptr4 + num6) >= (ulong)ptr4)
						{
							if ((byte*)ptr4 + num6 < (byte*)ptr5 + -64)
							{
								goto IL_07ac;
							}
							goto IL_1209;
						}
					}
					goto IL_16ff;
				}
				num6 += 4L;
				if ((byte*)ptr4 + num6 >= (byte*)ptr5 + -64)
				{
					goto IL_1209;
				}
				if ((num2 != 1 && ptr19 < dest) || (ulong)num16 < 8uL)
				{
					goto IL_07ac;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr19, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr4 + 8, (byte*)ptr19 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr4 + 16, (byte*)ptr19 + 16, 2L, isVolatile: false);
				ptr4 = (byte*)ptr4 + num6;
				continue;
				IL_0c3c:
				ptr4 = ptr24;
			}
			goto IL_0f16;
		}
		IL_16eb:
		return unchecked((int)((long)ptr4 - (long)dest));
		IL_0f16:
		unchecked
		{
			void* ptr24 = (byte*)ptr4 + num6;
			if (ptr24 > (byte*)ptr5 + -12 || (byte*)ptr + num6 > (byte*)ptr3 + -8)
			{
				if (num3 != 0)
				{
					if ((byte*)ptr + num6 > ptr3)
					{
						num6 = (long)ptr3 - (long)ptr;
						ptr24 = (byte*)ptr4 + num6;
					}
					if (ptr24 > ptr5)
					{
						ptr24 = ptr5;
						num6 = (long)ptr5 - (long)ptr4;
					}
				}
				else if ((byte*)ptr + num6 != ptr3 || ptr24 > ptr5)
				{
					goto IL_16ff;
				}
				llvm_memmove_p0_p0_i64.Invoke(ptr4, ptr, num6, isVolatile: false);
				ptr = (byte*)ptr + num6;
				ptr4 = (byte*)ptr4 + num6;
				if (num3 == 0 || ptr24 == ptr5 || ptr >= (byte*)ptr3 + -2)
				{
					goto IL_16eb;
				}
			}
			else
			{
				void* intPtr2 = ptr24;
				void* ptr53 = ptr;
				void* ptr54 = ptr4;
				void* ptr55 = intPtr2;
				void* ptr56 = ptr53;
				void* ptr57 = ptr54;
				void* ptr58 = ptr56;
				void* ptr59 = ptr55;
				do
				{
					llvm_memcpy_p0_p0_i64.Invoke(ptr57, ptr58, 8L, isVolatile: false);
					ptr57 = (byte*)ptr57 + 8;
					ptr58 = (byte*)ptr58 + 8;
				}
				while (ptr57 < ptr59);
				ptr = (byte*)ptr + num6;
				ptr4 = ptr24;
			}
			num16 = (ushort)LZ4_readLE16.Invoke(ptr);
			ptr = (byte*)ptr + 2;
			ptr19 = (byte*)ptr4 + -num16;
			num6 = (uint)(num5 & 0xF);
			goto IL_1097;
		}
		IL_1097:
		if (num6 != 15L)
		{
			goto IL_11f9;
		}
		unchecked
		{
			byte* num27 = (byte*)ptr3 + -5 + 1;
			int num28 = 0;
			void* ptr60 = num27;
			void* ptr61 = &ptr;
			long num29 = 0L;
			long num30;
			if (num28 != 0 && (nuint)(nint)(*(IntPtr*)ptr61) >= (nuint)ptr60)
			{
				num30 = -1L;
			}
			else
			{
				long num31 = (byte)(*(*(sbyte**)ptr61));
				*(IntPtr*)ptr61 += (nint)1;
				num29 += num31;
				if ((nuint)(nint)(*(IntPtr*)ptr61) > (nuint)ptr60)
				{
					num30 = -1L;
				}
				else if (num31 != 255L)
				{
					num30 = num29;
				}
				else
				{
					while (true)
					{
						num31 = (byte)(*(*(sbyte**)ptr61));
						*(IntPtr*)ptr61 += (nint)1;
						num29 += num31;
						if ((nuint)(nint)(*(IntPtr*)ptr61) > (nuint)ptr60)
						{
							num30 = -1L;
							break;
						}
						if (num31 != 255L)
						{
							num30 = num29;
							break;
						}
					}
				}
			}
			long num32 = num30;
			if (num32 != -1L)
			{
				num6 += num32;
				if ((ulong)((long)ptr4 + num6) >= (ulong)ptr4)
				{
					goto IL_11f9;
				}
			}
			goto IL_16ff;
		}
		IL_0c45:
		unchecked
		{
			while (true)
			{
				void* ptr62 = ptr;
				ptr = (byte*)ptr62 + 1;
				num5 = (byte)(*(sbyte*)ptr62);
				num6 = (uint)(num5 >>> 4);
				if (num6 == 15L || !(ptr < ptr7 && ptr4 <= ptr8))
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr, 16L, isVolatile: false);
				ptr4 = (byte*)ptr4 + num6;
				ptr = (byte*)ptr + num6;
				num6 = (uint)(num5 & 0xF);
				num16 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr19 = (byte*)ptr4 + -num16;
				if (num6 == 15L || (ulong)num16 < 8uL || (num2 != 1 && ptr19 < dest))
				{
					goto IL_1097;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr19, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr4 + 8, (byte*)ptr19 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr4 + 16, (byte*)ptr19 + 16, 2L, isVolatile: false);
				ptr4 = (byte*)ptr4 + (num6 + 4L);
			}
			if (num6 != 15L)
			{
				goto IL_0f16;
			}
			byte* num33 = (byte*)ptr3 + -15;
			int num34 = 1;
			void* ptr63 = num33;
			void* ptr64 = &ptr;
			long num35 = 0L;
			long num36;
			if (num34 != 0 && (nuint)(nint)(*(IntPtr*)ptr64) >= (nuint)ptr63)
			{
				num36 = -1L;
			}
			else
			{
				long num37 = (byte)(*(*(sbyte**)ptr64));
				*(IntPtr*)ptr64 += (nint)1;
				num35 += num37;
				if ((nuint)(nint)(*(IntPtr*)ptr64) > (nuint)ptr63)
				{
					num36 = -1L;
				}
				else if (num37 != 255L)
				{
					num36 = num35;
				}
				else
				{
					while (true)
					{
						num37 = (byte)(*(*(sbyte**)ptr64));
						*(IntPtr*)ptr64 += (nint)1;
						num35 += num37;
						if ((nuint)(nint)(*(IntPtr*)ptr64) > (nuint)ptr63)
						{
							num36 = -1L;
							break;
						}
						if (num37 != 255L)
						{
							num36 = num35;
							break;
						}
					}
				}
			}
			long num38 = num36;
			if (num38 != -1L)
			{
				num6 += num38;
				if ((ulong)((long)ptr4 + num6) >= (ulong)ptr4 && (ulong)((long)ptr + num6) >= (ulong)ptr)
				{
					goto IL_0f16;
				}
			}
			goto IL_16ff;
		}
		IL_16ff:
		return unchecked((int)checked(-unchecked((long)ptr - (long)source))) - 1;
		IL_11f9:
		num6 = unchecked(num6 + 4L);
		goto IL_1209;
		IL_1209:
		unchecked
		{
			if (num4 != 0 && (byte*)ptr19 + num < dest)
			{
				goto IL_16ff;
			}
			if (num2 == 2 && ptr19 < dest)
			{
				if ((byte*)ptr4 + num6 > (byte*)ptr5 + -5)
				{
					if (num3 == 0)
					{
						goto IL_16ff;
					}
					num6 = (((ulong)num6 >= (ulong)((long)ptr5 - (long)ptr4)) ? ((long)ptr5 - (long)ptr4) : num6);
				}
				if ((ulong)num6 <= (ulong)((long)dest - (long)ptr19))
				{
					llvm_memmove_p0_p0_i64.Invoke(ptr4, (byte*)ptr6 + -((long)dest - (long)ptr19), num6, isVolatile: false);
					ptr4 = (byte*)ptr4 + num6;
				}
				else
				{
					long num39 = (long)dest - (long)ptr19;
					long num40 = num6 - num39;
					llvm_memcpy_p0_p0_i64.Invoke(ptr4, (byte*)ptr6 + -num39, num39, isVolatile: false);
					ptr4 = (byte*)ptr4 + num39;
					if ((ulong)num40 > (ulong)((long)ptr4 - (long)dest))
					{
						void* ptr65 = (byte*)ptr4 + num40;
						void* ptr66 = dest;
						while (ptr4 < ptr65)
						{
							void* ptr67 = ptr66;
							ptr66 = (byte*)ptr67 + 1;
							sbyte b2 = *(sbyte*)ptr67;
							void* ptr68 = ptr4;
							ptr4 = (byte*)ptr68 + 1;
							*(sbyte*)ptr68 = b2;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr4, dest, num40, isVolatile: false);
						ptr4 = (byte*)ptr4 + num40;
					}
				}
			}
			else
			{
				void* ptr24 = (byte*)ptr4 + num6;
				if (num3 != 0 && ptr24 > (byte*)ptr5 + -12)
				{
					long num41 = (((ulong)num6 >= (ulong)((long)ptr5 - (long)ptr4)) ? ((long)ptr5 - (long)ptr4) : num6);
					void* ptr69 = (byte*)ptr19 + num41;
					void* ptr70 = (byte*)ptr4 + num41;
					if (ptr69 > ptr4)
					{
						while (ptr4 < ptr70)
						{
							void* ptr71 = ptr19;
							ptr19 = (byte*)ptr71 + 1;
							sbyte b3 = *(sbyte*)ptr71;
							void* ptr72 = ptr4;
							ptr4 = (byte*)ptr72 + 1;
							*(sbyte*)ptr72 = b3;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr19, num41, isVolatile: false);
					}
					ptr4 = ptr70;
					if (ptr4 == ptr5)
					{
						goto IL_16eb;
					}
				}
				else
				{
					if ((ulong)num16 < 8uL)
					{
						LZ4_write32.Invoke(ptr4, 0);
						*(sbyte*)ptr4 = *(sbyte*)ptr19;
						((sbyte*)ptr4)[1] = ((sbyte*)ptr19)[1];
						((sbyte*)ptr4)[2] = ((sbyte*)ptr19)[2];
						((sbyte*)ptr4)[3] = ((sbyte*)ptr19)[3];
						ptr19 = (byte*)ptr19 + (uint)((int*)inc32table.Pointer)[num16];
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr4 + 4, ptr19, 4L, isVolatile: false);
						ptr19 = (byte*)ptr19 + -((int*)dec64table.Pointer)[num16];
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr19, 8L, isVolatile: false);
						ptr19 = (byte*)ptr19 + 8;
					}
					ptr4 = (byte*)ptr4 + 8;
					if (ptr24 > (byte*)ptr5 + -12)
					{
						void* ptr73 = (byte*)ptr5 + -7;
						if (ptr24 > (byte*)ptr5 + -5)
						{
							goto IL_16ff;
						}
						if (ptr4 < ptr73)
						{
							void* ptr74 = ptr19;
							void* ptr75 = ptr4;
							void* ptr76 = ptr73;
							void* ptr77 = ptr74;
							void* ptr78 = ptr75;
							void* ptr79 = ptr77;
							void* ptr80 = ptr76;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr78, ptr79, 8L, isVolatile: false);
								ptr78 = (byte*)ptr78 + 8;
								ptr79 = (byte*)ptr79 + 8;
							}
							while (ptr78 < ptr80);
							ptr19 = (byte*)ptr19 + ((long)ptr73 - (long)ptr4);
							ptr4 = ptr73;
						}
						while (ptr4 < ptr24)
						{
							void* ptr81 = ptr19;
							ptr19 = (byte*)ptr81 + 1;
							sbyte b4 = *(sbyte*)ptr81;
							void* ptr82 = ptr4;
							ptr4 = (byte*)ptr82 + 1;
							*(sbyte*)ptr82 = b4;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr19, 8L, isVolatile: false);
						if ((ulong)num6 > 16uL)
						{
							void* intPtr3 = ptr24;
							sbyte* ptr83 = (sbyte*)ptr19 + 8;
							sbyte* ptr84 = (sbyte*)ptr4 + 8;
							void* ptr85 = intPtr3;
							void* ptr86 = ptr83;
							void* ptr87 = ptr84;
							void* ptr88 = ptr86;
							void* ptr89 = ptr85;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr87, ptr88, 8L, isVolatile: false);
								ptr87 = (byte*)ptr87 + 8;
								ptr88 = (byte*)ptr88 + 8;
							}
							while (ptr87 < ptr89);
						}
					}
					ptr4 = ptr24;
				}
			}
			goto IL_0c45;
		}
	}
}
