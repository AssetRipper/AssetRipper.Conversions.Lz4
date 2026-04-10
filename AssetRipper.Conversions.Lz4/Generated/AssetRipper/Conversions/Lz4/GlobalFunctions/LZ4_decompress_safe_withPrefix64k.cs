using System;
using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_withPrefix64k
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int maxOutputSize)
	{
		InlineArray8_SByte inlineArray8_SByte = default(InlineArray8_SByte);
		void* ptr = null;
		long num;
		void* ptr4;
		int num2;
		int num3;
		void* ptr5;
		void* ptr7;
		void* ptr8;
		int num4;
		void* ptr9;
		void* ptr10;
		int num5;
		long num16;
		long num6;
		void* ptr21;
		void* ptr6;
		unchecked
		{
			sbyte* ptr2 = (sbyte*)dest + -65536;
			num = 0L;
			void* ptr3 = null;
			ptr4 = ptr2;
			num2 = 1;
			num3 = 0;
			if (source == null || maxOutputSize < 0)
			{
				return -1;
			}
			ptr = source;
			ptr5 = (byte*)ptr + compressedSize;
			ptr6 = dest;
			ptr7 = (byte*)ptr6 + maxOutputSize;
			ptr8 = ((ptr3 != null) ? ((byte*)ptr3 + num) : null);
			num4 = (((ulong)num < 65536uL) ? 1 : 0);
			ptr9 = (byte*)ptr5 + -14 + -2;
			ptr10 = (byte*)ptr7 + -14 + -18;
			if (maxOutputSize == 0)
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
			if ((long)ptr7 - (long)ptr6 < 64L)
			{
				goto IL_0c4c;
			}
			while (true)
			{
				void* ptr11 = ptr;
				ptr = (byte*)ptr11 + 1;
				num5 = (byte)(*(sbyte*)ptr11);
				num6 = (uint)(num5 >>> 4);
				if (num6 == 15L)
				{
					byte* num7 = (byte*)ptr5 + -15;
					int num8 = 1;
					void* ptr12 = num7;
					void* ptr13 = &ptr;
					long num9 = 0L;
					long num10;
					if (num8 != 0 && (nuint)(nint)(*(IntPtr*)ptr13) >= (nuint)ptr12)
					{
						num10 = -1L;
					}
					else
					{
						long num11 = (byte)(*(*(sbyte**)ptr13));
						*(IntPtr*)ptr13 += (nint)1;
						num9 += num11;
						if ((nuint)(nint)(*(IntPtr*)ptr13) > (nuint)ptr12)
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
								num11 = (byte)(*(*(sbyte**)ptr13));
								*(IntPtr*)ptr13 += (nint)1;
								num9 += num11;
								if ((nuint)(nint)(*(IntPtr*)ptr13) > (nuint)ptr12)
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
						if ((ulong)((long)ptr6 + num6) >= (ulong)ptr6 && (ulong)((long)ptr + num6) >= (ulong)ptr)
						{
							if ((byte*)ptr6 + num6 > (byte*)ptr7 + -32 || (byte*)ptr + num6 > (byte*)ptr5 + -32)
							{
								break;
							}
							byte* num13 = (byte*)ptr6 + num6;
							void* ptr14 = ptr;
							void* ptr15 = ptr6;
							void* ptr16 = num13;
							void* ptr17 = ptr14;
							void* ptr18 = ptr15;
							void* ptr19 = ptr17;
							void* ptr20 = ptr16;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr18, ptr19, 16L, isVolatile: false);
								llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr18 + 16, (byte*)ptr19 + 16, 16L, isVolatile: false);
								ptr18 = (byte*)ptr18 + 32;
								ptr19 = (byte*)ptr19 + 32;
							}
							while (ptr18 < ptr20);
							ptr = (byte*)ptr + num6;
							ptr6 = (byte*)ptr6 + num6;
							goto IL_0547;
						}
					}
					goto IL_1706;
				}
				if (ptr > (byte*)ptr5 + -17)
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr6, ptr, 16L, isVolatile: false);
				ptr = (byte*)ptr + num6;
				ptr6 = (byte*)ptr6 + num6;
				goto IL_0547;
				IL_07b3:
				if (num4 != 0 && (byte*)ptr21 + num < ptr4)
				{
					goto IL_1706;
				}
				if (num2 == 2 && ptr21 < ptr4)
				{
					if ((byte*)ptr6 + num6 > (byte*)ptr7 + -5)
					{
						if (num3 == 0)
						{
							goto IL_1706;
						}
						num6 = (((ulong)num6 >= (ulong)((long)ptr7 - (long)ptr6)) ? ((long)ptr7 - (long)ptr6) : num6);
					}
					if ((ulong)num6 <= (ulong)((long)ptr4 - (long)ptr21))
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr6, (byte*)ptr8 + -((long)ptr4 - (long)ptr21), num6, isVolatile: false);
						ptr6 = (byte*)ptr6 + num6;
						continue;
					}
					long num14 = (long)ptr4 - (long)ptr21;
					long num15 = num6 - num14;
					llvm_memcpy_p0_p0_i64.Invoke(ptr6, (byte*)ptr8 + -num14, num14, isVolatile: false);
					ptr6 = (byte*)ptr6 + num14;
					if ((ulong)num15 > (ulong)((long)ptr6 - (long)ptr4))
					{
						void* ptr22 = (byte*)ptr6 + num15;
						void* ptr23 = ptr4;
						while (ptr6 < ptr22)
						{
							void* ptr24 = ptr23;
							ptr23 = (byte*)ptr24 + 1;
							sbyte b = *(sbyte*)ptr24;
							void* ptr25 = ptr6;
							ptr6 = (byte*)ptr25 + 1;
							*(sbyte*)ptr25 = b;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr6, ptr4, num15, isVolatile: false);
						ptr6 = (byte*)ptr6 + num15;
					}
					continue;
				}
				void* ptr26 = (byte*)ptr6 + num6;
				if ((ulong)num16 < 16uL)
				{
					long num17 = num16;
					void* ptr27 = ptr26;
					void* ptr28 = ptr21;
					void* ptr29 = ptr6;
					long num18 = num17;
					void* ptr30 = ptr27;
					void* ptr31 = ptr28;
					void* ptr32 = ptr29;
					long num19 = num18;
					if (num19 != 1L)
					{
						if (num19 != 2L)
						{
							if (num19 != 4L)
							{
								void* ptr33 = ptr30;
								void* ptr34 = ptr31;
								void* ptr35 = ptr32;
								long num20 = num18;
								void* ptr36 = ptr33;
								void* ptr37 = ptr34;
								void* ptr38 = ptr35;
								if ((ulong)num20 < 8uL)
								{
									LZ4_write32.Invoke(ptr38, 0);
									*(sbyte*)ptr38 = *(sbyte*)ptr37;
									((sbyte*)ptr38)[1] = ((sbyte*)ptr37)[1];
									((sbyte*)ptr38)[2] = ((sbyte*)ptr37)[2];
									((sbyte*)ptr38)[3] = ((sbyte*)ptr37)[3];
									ptr37 = (byte*)ptr37 + (uint)((int*)inc32table.Pointer)[num20];
									llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr38 + 4, ptr37, 4L, isVolatile: false);
									ptr37 = (byte*)ptr37 + -((int*)dec64table.Pointer)[num20];
									ptr38 = (byte*)ptr38 + 8;
								}
								else
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr38, ptr37, 8L, isVolatile: false);
									ptr38 = (byte*)ptr38 + 8;
									ptr37 = (byte*)ptr37 + 8;
								}
								void* ptr39 = ptr37;
								void* ptr40 = ptr38;
								void* ptr41 = ptr36;
								void* ptr42 = ptr39;
								void* ptr43 = ptr40;
								void* ptr44 = ptr42;
								void* ptr45 = ptr41;
								do
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr43, ptr44, 8L, isVolatile: false);
									ptr43 = (byte*)ptr43 + 8;
									ptr44 = (byte*)ptr44 + 8;
								}
								while (ptr43 < ptr45);
								goto IL_0c43;
							}
							llvm_memcpy_p0_p0_i64.Invoke(&inlineArray8_SByte, ptr31, 4L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 4)), ptr31, 4L, isVolatile: false);
						}
						else
						{
							llvm_memcpy_p0_p0_i64.Invoke(&inlineArray8_SByte, ptr31, 2L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 2)), ptr31, 2L, isVolatile: false);
							llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 4)), &inlineArray8_SByte, 4L, isVolatile: false);
						}
					}
					else
					{
						llvm_memset_p0_i64.Invoke(&inlineArray8_SByte, *(sbyte*)ptr31, 8L, isVolatile: false);
					}
					llvm_memcpy_p0_p0_i64.Invoke(ptr32, &inlineArray8_SByte, 8L, isVolatile: false);
					for (ptr32 = (byte*)ptr32 + 8; ptr32 < ptr30; ptr32 = (byte*)ptr32 + 8)
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr32, &inlineArray8_SByte, 8L, isVolatile: false);
					}
				}
				else
				{
					void* intPtr = ptr26;
					void* ptr46 = ptr21;
					void* ptr47 = ptr6;
					void* ptr48 = intPtr;
					void* ptr49 = ptr46;
					void* ptr50 = ptr47;
					void* ptr51 = ptr49;
					void* ptr52 = ptr48;
					do
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr50, ptr51, 16L, isVolatile: false);
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr50 + 16, (byte*)ptr51 + 16, 16L, isVolatile: false);
						ptr50 = (byte*)ptr50 + 32;
						ptr51 = (byte*)ptr51 + 32;
					}
					while (ptr50 < ptr52);
				}
				goto IL_0c43;
				IL_0547:
				num16 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr21 = (byte*)ptr6 + -num16;
				num6 = (uint)(num5 & 0xF);
				if (num6 == 15L)
				{
					byte* num21 = (byte*)ptr5 + -5 + 1;
					int num22 = 0;
					void* ptr53 = num21;
					void* ptr54 = &ptr;
					long num23 = 0L;
					long num24;
					if (num22 != 0 && (nuint)(nint)(*(IntPtr*)ptr54) >= (nuint)ptr53)
					{
						num24 = -1L;
					}
					else
					{
						long num25 = (byte)(*(*(sbyte**)ptr54));
						*(IntPtr*)ptr54 += (nint)1;
						num23 += num25;
						if ((nuint)(nint)(*(IntPtr*)ptr54) > (nuint)ptr53)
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
								num25 = (byte)(*(*(sbyte**)ptr54));
								*(IntPtr*)ptr54 += (nint)1;
								num23 += num25;
								if ((nuint)(nint)(*(IntPtr*)ptr54) > (nuint)ptr53)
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
						if ((ulong)((long)ptr6 + num6) >= (ulong)ptr6)
						{
							if ((byte*)ptr6 + num6 < (byte*)ptr7 + -64)
							{
								goto IL_07b3;
							}
							goto IL_1210;
						}
					}
					goto IL_1706;
				}
				num6 += 4L;
				if ((byte*)ptr6 + num6 >= (byte*)ptr7 + -64)
				{
					goto IL_1210;
				}
				if ((num2 != 1 && ptr21 < ptr4) || (ulong)num16 < 8uL)
				{
					goto IL_07b3;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr6, ptr21, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr6 + 8, (byte*)ptr21 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr6 + 16, (byte*)ptr21 + 16, 2L, isVolatile: false);
				ptr6 = (byte*)ptr6 + num6;
				continue;
				IL_0c43:
				ptr6 = ptr26;
			}
			goto IL_0f1d;
		}
		IL_16f2:
		return unchecked((int)((long)ptr6 - (long)dest));
		IL_0f1d:
		unchecked
		{
			void* ptr26 = (byte*)ptr6 + num6;
			if (ptr26 > (byte*)ptr7 + -12 || (byte*)ptr + num6 > (byte*)ptr5 + -8)
			{
				if (num3 != 0)
				{
					if ((byte*)ptr + num6 > ptr5)
					{
						num6 = (long)ptr5 - (long)ptr;
						ptr26 = (byte*)ptr6 + num6;
					}
					if (ptr26 > ptr7)
					{
						ptr26 = ptr7;
						num6 = (long)ptr7 - (long)ptr6;
					}
				}
				else if ((byte*)ptr + num6 != ptr5 || ptr26 > ptr7)
				{
					goto IL_1706;
				}
				llvm_memmove_p0_p0_i64.Invoke(ptr6, ptr, num6, isVolatile: false);
				ptr = (byte*)ptr + num6;
				ptr6 = (byte*)ptr6 + num6;
				if (num3 == 0 || ptr26 == ptr7 || ptr >= (byte*)ptr5 + -2)
				{
					goto IL_16f2;
				}
			}
			else
			{
				void* intPtr2 = ptr26;
				void* ptr55 = ptr;
				void* ptr56 = ptr6;
				void* ptr57 = intPtr2;
				void* ptr58 = ptr55;
				void* ptr59 = ptr56;
				void* ptr60 = ptr58;
				void* ptr61 = ptr57;
				do
				{
					llvm_memcpy_p0_p0_i64.Invoke(ptr59, ptr60, 8L, isVolatile: false);
					ptr59 = (byte*)ptr59 + 8;
					ptr60 = (byte*)ptr60 + 8;
				}
				while (ptr59 < ptr61);
				ptr = (byte*)ptr + num6;
				ptr6 = ptr26;
			}
			num16 = (ushort)LZ4_readLE16.Invoke(ptr);
			ptr = (byte*)ptr + 2;
			ptr21 = (byte*)ptr6 + -num16;
			num6 = (uint)(num5 & 0xF);
			goto IL_109e;
		}
		IL_109e:
		if (num6 != 15L)
		{
			goto IL_1200;
		}
		unchecked
		{
			byte* num27 = (byte*)ptr5 + -5 + 1;
			int num28 = 0;
			void* ptr62 = num27;
			void* ptr63 = &ptr;
			long num29 = 0L;
			long num30;
			if (num28 != 0 && (nuint)(nint)(*(IntPtr*)ptr63) >= (nuint)ptr62)
			{
				num30 = -1L;
			}
			else
			{
				long num31 = (byte)(*(*(sbyte**)ptr63));
				*(IntPtr*)ptr63 += (nint)1;
				num29 += num31;
				if ((nuint)(nint)(*(IntPtr*)ptr63) > (nuint)ptr62)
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
						num31 = (byte)(*(*(sbyte**)ptr63));
						*(IntPtr*)ptr63 += (nint)1;
						num29 += num31;
						if ((nuint)(nint)(*(IntPtr*)ptr63) > (nuint)ptr62)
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
				if ((ulong)((long)ptr6 + num6) >= (ulong)ptr6)
				{
					goto IL_1200;
				}
			}
			goto IL_1706;
		}
		IL_0c4c:
		unchecked
		{
			while (true)
			{
				void* ptr64 = ptr;
				ptr = (byte*)ptr64 + 1;
				num5 = (byte)(*(sbyte*)ptr64);
				num6 = (uint)(num5 >>> 4);
				if (num6 == 15L || !(ptr < ptr9 && ptr6 <= ptr10))
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr6, ptr, 16L, isVolatile: false);
				ptr6 = (byte*)ptr6 + num6;
				ptr = (byte*)ptr + num6;
				num6 = (uint)(num5 & 0xF);
				num16 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr21 = (byte*)ptr6 + -num16;
				if (num6 == 15L || (ulong)num16 < 8uL || (num2 != 1 && ptr21 < ptr4))
				{
					goto IL_109e;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr6, ptr21, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr6 + 8, (byte*)ptr21 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr6 + 16, (byte*)ptr21 + 16, 2L, isVolatile: false);
				ptr6 = (byte*)ptr6 + (num6 + 4L);
			}
			if (num6 != 15L)
			{
				goto IL_0f1d;
			}
			byte* num33 = (byte*)ptr5 + -15;
			int num34 = 1;
			void* ptr65 = num33;
			void* ptr66 = &ptr;
			long num35 = 0L;
			long num36;
			if (num34 != 0 && (nuint)(nint)(*(IntPtr*)ptr66) >= (nuint)ptr65)
			{
				num36 = -1L;
			}
			else
			{
				long num37 = (byte)(*(*(sbyte**)ptr66));
				*(IntPtr*)ptr66 += (nint)1;
				num35 += num37;
				if ((nuint)(nint)(*(IntPtr*)ptr66) > (nuint)ptr65)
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
						num37 = (byte)(*(*(sbyte**)ptr66));
						*(IntPtr*)ptr66 += (nint)1;
						num35 += num37;
						if ((nuint)(nint)(*(IntPtr*)ptr66) > (nuint)ptr65)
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
				if ((ulong)((long)ptr6 + num6) >= (ulong)ptr6 && (ulong)((long)ptr + num6) >= (ulong)ptr)
				{
					goto IL_0f1d;
				}
			}
			goto IL_1706;
		}
		IL_1706:
		return unchecked((int)checked(-unchecked((long)ptr - (long)source))) - 1;
		IL_1200:
		num6 = unchecked(num6 + 4L);
		goto IL_1210;
		IL_1210:
		unchecked
		{
			if (num4 != 0 && (byte*)ptr21 + num < ptr4)
			{
				goto IL_1706;
			}
			if (num2 == 2 && ptr21 < ptr4)
			{
				if ((byte*)ptr6 + num6 > (byte*)ptr7 + -5)
				{
					if (num3 == 0)
					{
						goto IL_1706;
					}
					num6 = (((ulong)num6 >= (ulong)((long)ptr7 - (long)ptr6)) ? ((long)ptr7 - (long)ptr6) : num6);
				}
				if ((ulong)num6 <= (ulong)((long)ptr4 - (long)ptr21))
				{
					llvm_memmove_p0_p0_i64.Invoke(ptr6, (byte*)ptr8 + -((long)ptr4 - (long)ptr21), num6, isVolatile: false);
					ptr6 = (byte*)ptr6 + num6;
				}
				else
				{
					long num39 = (long)ptr4 - (long)ptr21;
					long num40 = num6 - num39;
					llvm_memcpy_p0_p0_i64.Invoke(ptr6, (byte*)ptr8 + -num39, num39, isVolatile: false);
					ptr6 = (byte*)ptr6 + num39;
					if ((ulong)num40 > (ulong)((long)ptr6 - (long)ptr4))
					{
						void* ptr67 = (byte*)ptr6 + num40;
						void* ptr68 = ptr4;
						while (ptr6 < ptr67)
						{
							void* ptr69 = ptr68;
							ptr68 = (byte*)ptr69 + 1;
							sbyte b2 = *(sbyte*)ptr69;
							void* ptr70 = ptr6;
							ptr6 = (byte*)ptr70 + 1;
							*(sbyte*)ptr70 = b2;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr6, ptr4, num40, isVolatile: false);
						ptr6 = (byte*)ptr6 + num40;
					}
				}
			}
			else
			{
				void* ptr26 = (byte*)ptr6 + num6;
				if (num3 != 0 && ptr26 > (byte*)ptr7 + -12)
				{
					long num41 = (((ulong)num6 >= (ulong)((long)ptr7 - (long)ptr6)) ? ((long)ptr7 - (long)ptr6) : num6);
					void* ptr71 = (byte*)ptr21 + num41;
					void* ptr72 = (byte*)ptr6 + num41;
					if (ptr71 > ptr6)
					{
						while (ptr6 < ptr72)
						{
							void* ptr73 = ptr21;
							ptr21 = (byte*)ptr73 + 1;
							sbyte b3 = *(sbyte*)ptr73;
							void* ptr74 = ptr6;
							ptr6 = (byte*)ptr74 + 1;
							*(sbyte*)ptr74 = b3;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr6, ptr21, num41, isVolatile: false);
					}
					ptr6 = ptr72;
					if (ptr6 == ptr7)
					{
						goto IL_16f2;
					}
				}
				else
				{
					if ((ulong)num16 < 8uL)
					{
						LZ4_write32.Invoke(ptr6, 0);
						*(sbyte*)ptr6 = *(sbyte*)ptr21;
						((sbyte*)ptr6)[1] = ((sbyte*)ptr21)[1];
						((sbyte*)ptr6)[2] = ((sbyte*)ptr21)[2];
						((sbyte*)ptr6)[3] = ((sbyte*)ptr21)[3];
						ptr21 = (byte*)ptr21 + (uint)((int*)inc32table.Pointer)[num16];
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr6 + 4, ptr21, 4L, isVolatile: false);
						ptr21 = (byte*)ptr21 + -((int*)dec64table.Pointer)[num16];
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr6, ptr21, 8L, isVolatile: false);
						ptr21 = (byte*)ptr21 + 8;
					}
					ptr6 = (byte*)ptr6 + 8;
					if (ptr26 > (byte*)ptr7 + -12)
					{
						void* ptr75 = (byte*)ptr7 + -7;
						if (ptr26 > (byte*)ptr7 + -5)
						{
							goto IL_1706;
						}
						if (ptr6 < ptr75)
						{
							void* ptr76 = ptr21;
							void* ptr77 = ptr6;
							void* ptr78 = ptr75;
							void* ptr79 = ptr76;
							void* ptr80 = ptr77;
							void* ptr81 = ptr79;
							void* ptr82 = ptr78;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr80, ptr81, 8L, isVolatile: false);
								ptr80 = (byte*)ptr80 + 8;
								ptr81 = (byte*)ptr81 + 8;
							}
							while (ptr80 < ptr82);
							ptr21 = (byte*)ptr21 + ((long)ptr75 - (long)ptr6);
							ptr6 = ptr75;
						}
						while (ptr6 < ptr26)
						{
							void* ptr83 = ptr21;
							ptr21 = (byte*)ptr83 + 1;
							sbyte b4 = *(sbyte*)ptr83;
							void* ptr84 = ptr6;
							ptr6 = (byte*)ptr84 + 1;
							*(sbyte*)ptr84 = b4;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr6, ptr21, 8L, isVolatile: false);
						if ((ulong)num6 > 16uL)
						{
							void* intPtr3 = ptr26;
							sbyte* ptr85 = (sbyte*)ptr21 + 8;
							sbyte* ptr86 = (sbyte*)ptr6 + 8;
							void* ptr87 = intPtr3;
							void* ptr88 = ptr85;
							void* ptr89 = ptr86;
							void* ptr90 = ptr88;
							void* ptr91 = ptr87;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr89, ptr90, 8L, isVolatile: false);
								ptr89 = (byte*)ptr89 + 8;
								ptr90 = (byte*)ptr90 + 8;
							}
							while (ptr89 < ptr91);
						}
					}
					ptr6 = ptr26;
				}
			}
			goto IL_0c4c;
		}
	}
}
