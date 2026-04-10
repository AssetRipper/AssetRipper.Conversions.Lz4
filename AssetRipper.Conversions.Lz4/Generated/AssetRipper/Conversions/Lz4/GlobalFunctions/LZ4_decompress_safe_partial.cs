using System;
using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_partial
{
	public unsafe static int Invoke(void* src, void* dst, int compressedSize, int targetOutputSize, int dstCapacity)
	{
		InlineArray8_SByte inlineArray8_SByte = default(InlineArray8_SByte);
		void* ptr = null;
		int num = dstCapacity;
		num = ((targetOutputSize >= num) ? num : targetOutputSize);
		int num2 = num;
		long num3 = 0L;
		void* ptr2 = null;
		int num4 = 0;
		int num5 = 1;
		int num6 = num2;
		if (src == null || num6 < 0)
		{
			return -1;
		}
		ptr = src;
		void* ptr3;
		void* ptr5;
		void* ptr6;
		int num7;
		void* ptr7;
		void* ptr8;
		int num8;
		long num19;
		void* ptr19;
		void* ptr4;
		long num9;
		unchecked
		{
			ptr3 = (byte*)ptr + compressedSize;
			ptr4 = dst;
			ptr5 = (byte*)ptr4 + num6;
			ptr6 = ((ptr2 != null) ? ((byte*)ptr2 + num3) : null);
			num7 = (((ulong)num3 < 65536uL) ? 1 : 0);
			ptr7 = (byte*)ptr3 + -14 + -2;
			ptr8 = (byte*)ptr5 + -14 + -18;
			if (num6 == 0)
			{
				if (num5 != 0)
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
				goto IL_0c85;
			}
			while (true)
			{
				void* ptr9 = ptr;
				ptr = (byte*)ptr9 + 1;
				num8 = (byte)(*(sbyte*)ptr9);
				num9 = (uint)(num8 >>> 4);
				if (num9 == 15L)
				{
					byte* num10 = (byte*)ptr3 + -15;
					int num11 = 1;
					void* ptr10 = num10;
					void* ptr11 = &ptr;
					long num12 = 0L;
					long num13;
					if (num11 != 0 && (nuint)(nint)(*(IntPtr*)ptr11) >= (nuint)ptr10)
					{
						num13 = -1L;
					}
					else
					{
						long num14 = (byte)(*(*(sbyte**)ptr11));
						*(IntPtr*)ptr11 += (nint)1;
						num12 += num14;
						if ((nuint)(nint)(*(IntPtr*)ptr11) > (nuint)ptr10)
						{
							num13 = -1L;
						}
						else if (num14 != 255L)
						{
							num13 = num12;
						}
						else
						{
							while (true)
							{
								num14 = (byte)(*(*(sbyte**)ptr11));
								*(IntPtr*)ptr11 += (nint)1;
								num12 += num14;
								if ((nuint)(nint)(*(IntPtr*)ptr11) > (nuint)ptr10)
								{
									num13 = -1L;
									break;
								}
								if (num14 != 255L)
								{
									num13 = num12;
									break;
								}
							}
						}
					}
					long num15 = num13;
					if (num15 != -1L)
					{
						num9 += num15;
						if ((ulong)((long)ptr4 + num9) >= (ulong)ptr4 && (ulong)((long)ptr + num9) >= (ulong)ptr)
						{
							if ((byte*)ptr4 + num9 > (byte*)ptr5 + -32 || (byte*)ptr + num9 > (byte*)ptr3 + -32)
							{
								break;
							}
							byte* num16 = (byte*)ptr4 + num9;
							void* ptr12 = ptr;
							void* ptr13 = ptr4;
							void* ptr14 = num16;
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
							ptr = (byte*)ptr + num9;
							ptr4 = (byte*)ptr4 + num9;
							goto IL_0580;
						}
					}
					goto IL_174d;
				}
				if (ptr > (byte*)ptr3 + -17)
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr, 16L, isVolatile: false);
				ptr = (byte*)ptr + num9;
				ptr4 = (byte*)ptr4 + num9;
				goto IL_0580;
				IL_07ec:
				if (num7 != 0 && (byte*)ptr19 + num3 < dst)
				{
					goto IL_174d;
				}
				if (num4 == 2 && ptr19 < dst)
				{
					if ((byte*)ptr4 + num9 > (byte*)ptr5 + -5)
					{
						if (num5 == 0)
						{
							goto IL_174d;
						}
						num9 = (((ulong)num9 >= (ulong)((long)ptr5 - (long)ptr4)) ? ((long)ptr5 - (long)ptr4) : num9);
					}
					if ((ulong)num9 <= (ulong)((long)dst - (long)ptr19))
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr4, (byte*)ptr6 + -((long)dst - (long)ptr19), num9, isVolatile: false);
						ptr4 = (byte*)ptr4 + num9;
						continue;
					}
					long num17 = (long)dst - (long)ptr19;
					long num18 = num9 - num17;
					llvm_memcpy_p0_p0_i64.Invoke(ptr4, (byte*)ptr6 + -num17, num17, isVolatile: false);
					ptr4 = (byte*)ptr4 + num17;
					if ((ulong)num18 > (ulong)((long)ptr4 - (long)dst))
					{
						void* ptr20 = (byte*)ptr4 + num18;
						void* ptr21 = dst;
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
						llvm_memcpy_p0_p0_i64.Invoke(ptr4, dst, num18, isVolatile: false);
						ptr4 = (byte*)ptr4 + num18;
					}
					continue;
				}
				void* ptr24 = (byte*)ptr4 + num9;
				if ((ulong)num19 < 16uL)
				{
					long num20 = num19;
					void* ptr25 = ptr24;
					void* ptr26 = ptr19;
					void* ptr27 = ptr4;
					long num21 = num20;
					void* ptr28 = ptr25;
					void* ptr29 = ptr26;
					void* ptr30 = ptr27;
					long num22 = num21;
					if (num22 != 1L)
					{
						if (num22 != 2L)
						{
							if (num22 != 4L)
							{
								void* ptr31 = ptr28;
								void* ptr32 = ptr29;
								void* ptr33 = ptr30;
								long num23 = num21;
								void* ptr34 = ptr31;
								void* ptr35 = ptr32;
								void* ptr36 = ptr33;
								if ((ulong)num23 < 8uL)
								{
									LZ4_write32.Invoke(ptr36, 0);
									*(sbyte*)ptr36 = *(sbyte*)ptr35;
									((sbyte*)ptr36)[1] = ((sbyte*)ptr35)[1];
									((sbyte*)ptr36)[2] = ((sbyte*)ptr35)[2];
									((sbyte*)ptr36)[3] = ((sbyte*)ptr35)[3];
									ptr35 = (byte*)ptr35 + (uint)((int*)inc32table.Pointer)[num23];
									llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr36 + 4, ptr35, 4L, isVolatile: false);
									ptr35 = (byte*)ptr35 + -((int*)dec64table.Pointer)[num23];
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
								goto IL_0c7c;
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
				goto IL_0c7c;
				IL_0580:
				num19 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr19 = (byte*)ptr4 + -num19;
				num9 = (uint)(num8 & 0xF);
				if (num9 == 15L)
				{
					byte* num24 = (byte*)ptr3 + -5 + 1;
					int num25 = 0;
					void* ptr51 = num24;
					void* ptr52 = &ptr;
					long num26 = 0L;
					long num27;
					if (num25 != 0 && (nuint)(nint)(*(IntPtr*)ptr52) >= (nuint)ptr51)
					{
						num27 = -1L;
					}
					else
					{
						long num28 = (byte)(*(*(sbyte**)ptr52));
						*(IntPtr*)ptr52 += (nint)1;
						num26 += num28;
						if ((nuint)(nint)(*(IntPtr*)ptr52) > (nuint)ptr51)
						{
							num27 = -1L;
						}
						else if (num28 != 255L)
						{
							num27 = num26;
						}
						else
						{
							while (true)
							{
								num28 = (byte)(*(*(sbyte**)ptr52));
								*(IntPtr*)ptr52 += (nint)1;
								num26 += num28;
								if ((nuint)(nint)(*(IntPtr*)ptr52) > (nuint)ptr51)
								{
									num27 = -1L;
									break;
								}
								if (num28 != 255L)
								{
									num27 = num26;
									break;
								}
							}
						}
					}
					long num29 = num27;
					if (num29 != -1L)
					{
						num9 = num9 + num29 + 4L;
						if ((ulong)((long)ptr4 + num9) >= (ulong)ptr4)
						{
							if ((byte*)ptr4 + num9 < (byte*)ptr5 + -64)
							{
								goto IL_07ec;
							}
							goto IL_1249;
						}
					}
					goto IL_174d;
				}
				num9 += 4L;
				if ((byte*)ptr4 + num9 >= (byte*)ptr5 + -64)
				{
					goto IL_1249;
				}
				if ((num4 != 1 && ptr19 < dst) || (ulong)num19 < 8uL)
				{
					goto IL_07ec;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr19, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr4 + 8, (byte*)ptr19 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr4 + 16, (byte*)ptr19 + 16, 2L, isVolatile: false);
				ptr4 = (byte*)ptr4 + num9;
				continue;
				IL_0c7c:
				ptr4 = ptr24;
			}
			goto IL_0f56;
		}
		IL_1249:
		unchecked
		{
			if (num7 != 0 && (byte*)ptr19 + num3 < dst)
			{
				goto IL_174d;
			}
			if (num4 == 2 && ptr19 < dst)
			{
				if ((byte*)ptr4 + num9 > (byte*)ptr5 + -5)
				{
					if (num5 == 0)
					{
						goto IL_174d;
					}
					num9 = (((ulong)num9 >= (ulong)((long)ptr5 - (long)ptr4)) ? ((long)ptr5 - (long)ptr4) : num9);
				}
				if ((ulong)num9 <= (ulong)((long)dst - (long)ptr19))
				{
					llvm_memmove_p0_p0_i64.Invoke(ptr4, (byte*)ptr6 + -((long)dst - (long)ptr19), num9, isVolatile: false);
					ptr4 = (byte*)ptr4 + num9;
				}
				else
				{
					long num30 = (long)dst - (long)ptr19;
					long num31 = num9 - num30;
					llvm_memcpy_p0_p0_i64.Invoke(ptr4, (byte*)ptr6 + -num30, num30, isVolatile: false);
					ptr4 = (byte*)ptr4 + num30;
					if ((ulong)num31 > (ulong)((long)ptr4 - (long)dst))
					{
						void* ptr53 = (byte*)ptr4 + num31;
						void* ptr54 = dst;
						while (ptr4 < ptr53)
						{
							void* ptr55 = ptr54;
							ptr54 = (byte*)ptr55 + 1;
							sbyte b2 = *(sbyte*)ptr55;
							void* ptr56 = ptr4;
							ptr4 = (byte*)ptr56 + 1;
							*(sbyte*)ptr56 = b2;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr4, dst, num31, isVolatile: false);
						ptr4 = (byte*)ptr4 + num31;
					}
				}
			}
			else
			{
				void* ptr24 = (byte*)ptr4 + num9;
				if (num5 != 0 && ptr24 > (byte*)ptr5 + -12)
				{
					long num32 = (((ulong)num9 >= (ulong)((long)ptr5 - (long)ptr4)) ? ((long)ptr5 - (long)ptr4) : num9);
					void* ptr57 = (byte*)ptr19 + num32;
					void* ptr58 = (byte*)ptr4 + num32;
					if (ptr57 > ptr4)
					{
						while (ptr4 < ptr58)
						{
							void* ptr59 = ptr19;
							ptr19 = (byte*)ptr59 + 1;
							sbyte b3 = *(sbyte*)ptr59;
							void* ptr60 = ptr4;
							ptr4 = (byte*)ptr60 + 1;
							*(sbyte*)ptr60 = b3;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr19, num32, isVolatile: false);
					}
					ptr4 = ptr58;
					if (ptr4 == ptr5)
					{
						goto IL_1739;
					}
				}
				else
				{
					if ((ulong)num19 < 8uL)
					{
						LZ4_write32.Invoke(ptr4, 0);
						*(sbyte*)ptr4 = *(sbyte*)ptr19;
						((sbyte*)ptr4)[1] = ((sbyte*)ptr19)[1];
						((sbyte*)ptr4)[2] = ((sbyte*)ptr19)[2];
						((sbyte*)ptr4)[3] = ((sbyte*)ptr19)[3];
						ptr19 = (byte*)ptr19 + (uint)((int*)inc32table.Pointer)[num19];
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr4 + 4, ptr19, 4L, isVolatile: false);
						ptr19 = (byte*)ptr19 + -((int*)dec64table.Pointer)[num19];
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr19, 8L, isVolatile: false);
						ptr19 = (byte*)ptr19 + 8;
					}
					ptr4 = (byte*)ptr4 + 8;
					if (ptr24 > (byte*)ptr5 + -12)
					{
						void* ptr61 = (byte*)ptr5 + -7;
						if (ptr24 > (byte*)ptr5 + -5)
						{
							goto IL_174d;
						}
						if (ptr4 < ptr61)
						{
							void* ptr62 = ptr19;
							void* ptr63 = ptr4;
							void* ptr64 = ptr61;
							void* ptr65 = ptr62;
							void* ptr66 = ptr63;
							void* ptr67 = ptr65;
							void* ptr68 = ptr64;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr66, ptr67, 8L, isVolatile: false);
								ptr66 = (byte*)ptr66 + 8;
								ptr67 = (byte*)ptr67 + 8;
							}
							while (ptr66 < ptr68);
							ptr19 = (byte*)ptr19 + ((long)ptr61 - (long)ptr4);
							ptr4 = ptr61;
						}
						while (ptr4 < ptr24)
						{
							void* ptr69 = ptr19;
							ptr19 = (byte*)ptr69 + 1;
							sbyte b4 = *(sbyte*)ptr69;
							void* ptr70 = ptr4;
							ptr4 = (byte*)ptr70 + 1;
							*(sbyte*)ptr70 = b4;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr19, 8L, isVolatile: false);
						if ((ulong)num9 > 16uL)
						{
							void* intPtr2 = ptr24;
							sbyte* ptr71 = (sbyte*)ptr19 + 8;
							sbyte* ptr72 = (sbyte*)ptr4 + 8;
							void* ptr73 = intPtr2;
							void* ptr74 = ptr71;
							void* ptr75 = ptr72;
							void* ptr76 = ptr74;
							void* ptr77 = ptr73;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr75, ptr76, 8L, isVolatile: false);
								ptr75 = (byte*)ptr75 + 8;
								ptr76 = (byte*)ptr76 + 8;
							}
							while (ptr75 < ptr77);
						}
					}
					ptr4 = ptr24;
				}
			}
			goto IL_0c85;
		}
		IL_1239:
		num9 = unchecked(num9 + 4L);
		goto IL_1249;
		IL_174d:
		return unchecked((int)checked(-unchecked((long)ptr - (long)src))) - 1;
		IL_1739:
		return unchecked((int)((long)ptr4 - (long)dst));
		IL_0f56:
		unchecked
		{
			void* ptr24 = (byte*)ptr4 + num9;
			if (ptr24 > (byte*)ptr5 + -12 || (byte*)ptr + num9 > (byte*)ptr3 + -8)
			{
				if (num5 != 0)
				{
					if ((byte*)ptr + num9 > ptr3)
					{
						num9 = (long)ptr3 - (long)ptr;
						ptr24 = (byte*)ptr4 + num9;
					}
					if (ptr24 > ptr5)
					{
						ptr24 = ptr5;
						num9 = (long)ptr5 - (long)ptr4;
					}
				}
				else if ((byte*)ptr + num9 != ptr3 || ptr24 > ptr5)
				{
					goto IL_174d;
				}
				llvm_memmove_p0_p0_i64.Invoke(ptr4, ptr, num9, isVolatile: false);
				ptr = (byte*)ptr + num9;
				ptr4 = (byte*)ptr4 + num9;
				if (num5 == 0 || ptr24 == ptr5 || ptr >= (byte*)ptr3 + -2)
				{
					goto IL_1739;
				}
			}
			else
			{
				void* intPtr3 = ptr24;
				void* ptr78 = ptr;
				void* ptr79 = ptr4;
				void* ptr80 = intPtr3;
				void* ptr81 = ptr78;
				void* ptr82 = ptr79;
				void* ptr83 = ptr81;
				void* ptr84 = ptr80;
				do
				{
					llvm_memcpy_p0_p0_i64.Invoke(ptr82, ptr83, 8L, isVolatile: false);
					ptr82 = (byte*)ptr82 + 8;
					ptr83 = (byte*)ptr83 + 8;
				}
				while (ptr82 < ptr84);
				ptr = (byte*)ptr + num9;
				ptr4 = ptr24;
			}
			num19 = (ushort)LZ4_readLE16.Invoke(ptr);
			ptr = (byte*)ptr + 2;
			ptr19 = (byte*)ptr4 + -num19;
			num9 = (uint)(num8 & 0xF);
			goto IL_10d7;
		}
		IL_10d7:
		if (num9 != 15L)
		{
			goto IL_1239;
		}
		unchecked
		{
			byte* num33 = (byte*)ptr3 + -5 + 1;
			int num34 = 0;
			void* ptr85 = num33;
			void* ptr86 = &ptr;
			long num35 = 0L;
			long num36;
			if (num34 != 0 && (nuint)(nint)(*(IntPtr*)ptr86) >= (nuint)ptr85)
			{
				num36 = -1L;
			}
			else
			{
				long num37 = (byte)(*(*(sbyte**)ptr86));
				*(IntPtr*)ptr86 += (nint)1;
				num35 += num37;
				if ((nuint)(nint)(*(IntPtr*)ptr86) > (nuint)ptr85)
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
						num37 = (byte)(*(*(sbyte**)ptr86));
						*(IntPtr*)ptr86 += (nint)1;
						num35 += num37;
						if ((nuint)(nint)(*(IntPtr*)ptr86) > (nuint)ptr85)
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
				num9 += num38;
				if ((ulong)((long)ptr4 + num9) >= (ulong)ptr4)
				{
					goto IL_1239;
				}
			}
			goto IL_174d;
		}
		IL_0c85:
		unchecked
		{
			while (true)
			{
				void* ptr87 = ptr;
				ptr = (byte*)ptr87 + 1;
				num8 = (byte)(*(sbyte*)ptr87);
				num9 = (uint)(num8 >>> 4);
				if (num9 == 15L || !(ptr < ptr7 && ptr4 <= ptr8))
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr, 16L, isVolatile: false);
				ptr4 = (byte*)ptr4 + num9;
				ptr = (byte*)ptr + num9;
				num9 = (uint)(num8 & 0xF);
				num19 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr19 = (byte*)ptr4 + -num19;
				if (num9 == 15L || (ulong)num19 < 8uL || (num4 != 1 && ptr19 < dst))
				{
					goto IL_10d7;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr4, ptr19, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr4 + 8, (byte*)ptr19 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr4 + 16, (byte*)ptr19 + 16, 2L, isVolatile: false);
				ptr4 = (byte*)ptr4 + (num9 + 4L);
			}
			if (num9 != 15L)
			{
				goto IL_0f56;
			}
			byte* num39 = (byte*)ptr3 + -15;
			int num40 = 1;
			void* ptr88 = num39;
			void* ptr89 = &ptr;
			long num41 = 0L;
			long num42;
			if (num40 != 0 && (nuint)(nint)(*(IntPtr*)ptr89) >= (nuint)ptr88)
			{
				num42 = -1L;
			}
			else
			{
				long num43 = (byte)(*(*(sbyte**)ptr89));
				*(IntPtr*)ptr89 += (nint)1;
				num41 += num43;
				if ((nuint)(nint)(*(IntPtr*)ptr89) > (nuint)ptr88)
				{
					num42 = -1L;
				}
				else if (num43 != 255L)
				{
					num42 = num41;
				}
				else
				{
					while (true)
					{
						num43 = (byte)(*(*(sbyte**)ptr89));
						*(IntPtr*)ptr89 += (nint)1;
						num41 += num43;
						if ((nuint)(nint)(*(IntPtr*)ptr89) > (nuint)ptr88)
						{
							num42 = -1L;
							break;
						}
						if (num43 != 255L)
						{
							num42 = num41;
							break;
						}
					}
				}
			}
			long num44 = num42;
			if (num44 != -1L)
			{
				num9 += num44;
				if ((ulong)((long)ptr4 + num9) >= (ulong)ptr4 && (ulong)((long)ptr + num9) >= (ulong)ptr)
				{
					goto IL_0f56;
				}
			}
			goto IL_174d;
		}
	}
}
