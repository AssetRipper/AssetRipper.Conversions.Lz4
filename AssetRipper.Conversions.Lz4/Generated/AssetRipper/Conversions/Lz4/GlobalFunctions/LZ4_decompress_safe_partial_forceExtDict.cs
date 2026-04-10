using System;
using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_partial_forceExtDict
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int targetOutputSize, int dstCapacity, void* dictStart, long dictSize)
	{
		InlineArray8_SByte inlineArray8_SByte = default(InlineArray8_SByte);
		void* ptr = null;
		int num = dstCapacity;
		num = ((targetOutputSize >= num) ? num : targetOutputSize);
		int num2 = num;
		int num3 = 2;
		int num4 = 1;
		int num5 = num2;
		if (source == null || num5 < 0)
		{
			return -1;
		}
		ptr = source;
		void* ptr2;
		void* ptr4;
		void* ptr5;
		int num6;
		void* ptr6;
		void* ptr7;
		int num7;
		long num18;
		void* ptr18;
		void* ptr3;
		long num8;
		unchecked
		{
			ptr2 = (byte*)ptr + compressedSize;
			ptr3 = dest;
			ptr4 = (byte*)ptr3 + num5;
			ptr5 = ((dictStart != null) ? ((byte*)dictStart + dictSize) : null);
			num6 = (((ulong)dictSize < 65536uL) ? 1 : 0);
			ptr6 = (byte*)ptr2 + -14 + -2;
			ptr7 = (byte*)ptr4 + -14 + -18;
			if (num5 == 0)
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
			if ((long)ptr4 - (long)ptr3 < 64L)
			{
				goto IL_0c95;
			}
			while (true)
			{
				void* ptr8 = ptr;
				ptr = (byte*)ptr8 + 1;
				num7 = (byte)(*(sbyte*)ptr8);
				num8 = (uint)(num7 >>> 4);
				if (num8 == 15L)
				{
					byte* num9 = (byte*)ptr2 + -15;
					int num10 = 1;
					void* ptr9 = num9;
					void* ptr10 = &ptr;
					long num11 = 0L;
					long num12;
					if (num10 != 0 && (nuint)(nint)(*(IntPtr*)ptr10) >= (nuint)ptr9)
					{
						num12 = -1L;
					}
					else
					{
						long num13 = (byte)(*(*(sbyte**)ptr10));
						*(IntPtr*)ptr10 += (nint)1;
						num11 += num13;
						if ((nuint)(nint)(*(IntPtr*)ptr10) > (nuint)ptr9)
						{
							num12 = -1L;
						}
						else if (num13 != 255L)
						{
							num12 = num11;
						}
						else
						{
							while (true)
							{
								num13 = (byte)(*(*(sbyte**)ptr10));
								*(IntPtr*)ptr10 += (nint)1;
								num11 += num13;
								if ((nuint)(nint)(*(IntPtr*)ptr10) > (nuint)ptr9)
								{
									num12 = -1L;
									break;
								}
								if (num13 != 255L)
								{
									num12 = num11;
									break;
								}
							}
						}
					}
					long num14 = num12;
					if (num14 != -1L)
					{
						num8 += num14;
						if ((ulong)((long)ptr3 + num8) >= (ulong)ptr3 && (ulong)((long)ptr + num8) >= (ulong)ptr)
						{
							if ((byte*)ptr3 + num8 > (byte*)ptr4 + -32 || (byte*)ptr + num8 > (byte*)ptr2 + -32)
							{
								break;
							}
							byte* num15 = (byte*)ptr3 + num8;
							void* ptr11 = ptr;
							void* ptr12 = ptr3;
							void* ptr13 = num15;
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
							ptr = (byte*)ptr + num8;
							ptr3 = (byte*)ptr3 + num8;
							goto IL_0590;
						}
					}
					goto IL_1771;
				}
				if (ptr > (byte*)ptr2 + -17)
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr, 16L, isVolatile: false);
				ptr = (byte*)ptr + num8;
				ptr3 = (byte*)ptr3 + num8;
				goto IL_0590;
				IL_07fc:
				if (num6 != 0 && (byte*)ptr18 + dictSize < dest)
				{
					goto IL_1771;
				}
				if (num3 == 2 && ptr18 < dest)
				{
					if ((byte*)ptr3 + num8 > (byte*)ptr4 + -5)
					{
						if (num4 == 0)
						{
							goto IL_1771;
						}
						num8 = (((ulong)num8 >= (ulong)((long)ptr4 - (long)ptr3)) ? ((long)ptr4 - (long)ptr3) : num8);
					}
					if ((ulong)num8 <= (ulong)((long)dest - (long)ptr18))
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr3, (byte*)ptr5 + -((long)dest - (long)ptr18), num8, isVolatile: false);
						ptr3 = (byte*)ptr3 + num8;
						continue;
					}
					long num16 = (long)dest - (long)ptr18;
					long num17 = num8 - num16;
					llvm_memcpy_p0_p0_i64.Invoke(ptr3, (byte*)ptr5 + -num16, num16, isVolatile: false);
					ptr3 = (byte*)ptr3 + num16;
					if ((ulong)num17 > (ulong)((long)ptr3 - (long)dest))
					{
						void* ptr19 = (byte*)ptr3 + num17;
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
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, dest, num17, isVolatile: false);
						ptr3 = (byte*)ptr3 + num17;
					}
					continue;
				}
				void* ptr23 = (byte*)ptr3 + num8;
				if ((ulong)num18 < 16uL)
				{
					long num19 = num18;
					void* ptr24 = ptr23;
					void* ptr25 = ptr18;
					void* ptr26 = ptr3;
					long num20 = num19;
					void* ptr27 = ptr24;
					void* ptr28 = ptr25;
					void* ptr29 = ptr26;
					long num21 = num20;
					if (num21 != 1L)
					{
						if (num21 != 2L)
						{
							if (num21 != 4L)
							{
								void* ptr30 = ptr27;
								void* ptr31 = ptr28;
								void* ptr32 = ptr29;
								long num22 = num20;
								void* ptr33 = ptr30;
								void* ptr34 = ptr31;
								void* ptr35 = ptr32;
								if ((ulong)num22 < 8uL)
								{
									LZ4_write32.Invoke(ptr35, 0);
									*(sbyte*)ptr35 = *(sbyte*)ptr34;
									((sbyte*)ptr35)[1] = ((sbyte*)ptr34)[1];
									((sbyte*)ptr35)[2] = ((sbyte*)ptr34)[2];
									((sbyte*)ptr35)[3] = ((sbyte*)ptr34)[3];
									ptr34 = (byte*)ptr34 + (uint)((int*)inc32table.Pointer)[num22];
									llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr35 + 4, ptr34, 4L, isVolatile: false);
									ptr34 = (byte*)ptr34 + -((int*)dec64table.Pointer)[num22];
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
								goto IL_0c8c;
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
				goto IL_0c8c;
				IL_0590:
				num18 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr18 = (byte*)ptr3 + -num18;
				num8 = (uint)(num7 & 0xF);
				if (num8 == 15L)
				{
					byte* num23 = (byte*)ptr2 + -5 + 1;
					int num24 = 0;
					void* ptr50 = num23;
					void* ptr51 = &ptr;
					long num25 = 0L;
					long num26;
					if (num24 != 0 && (nuint)(nint)(*(IntPtr*)ptr51) >= (nuint)ptr50)
					{
						num26 = -1L;
					}
					else
					{
						long num27 = (byte)(*(*(sbyte**)ptr51));
						*(IntPtr*)ptr51 += (nint)1;
						num25 += num27;
						if ((nuint)(nint)(*(IntPtr*)ptr51) > (nuint)ptr50)
						{
							num26 = -1L;
						}
						else if (num27 != 255L)
						{
							num26 = num25;
						}
						else
						{
							while (true)
							{
								num27 = (byte)(*(*(sbyte**)ptr51));
								*(IntPtr*)ptr51 += (nint)1;
								num25 += num27;
								if ((nuint)(nint)(*(IntPtr*)ptr51) > (nuint)ptr50)
								{
									num26 = -1L;
									break;
								}
								if (num27 != 255L)
								{
									num26 = num25;
									break;
								}
							}
						}
					}
					long num28 = num26;
					if (num28 != -1L)
					{
						num8 = num8 + num28 + 4L;
						if ((ulong)((long)ptr3 + num8) >= (ulong)ptr3)
						{
							if ((byte*)ptr3 + num8 < (byte*)ptr4 + -64)
							{
								goto IL_07fc;
							}
							goto IL_1259;
						}
					}
					goto IL_1771;
				}
				num8 += 4L;
				if ((byte*)ptr3 + num8 >= (byte*)ptr4 + -64)
				{
					goto IL_1259;
				}
				if ((num3 != 1 && ptr18 < dest) || (ulong)num18 < 8uL)
				{
					goto IL_07fc;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr18, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 8, (byte*)ptr18 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 16, (byte*)ptr18 + 16, 2L, isVolatile: false);
				ptr3 = (byte*)ptr3 + num8;
				continue;
				IL_0c8c:
				ptr3 = ptr23;
			}
			goto IL_0f66;
		}
		IL_1259:
		unchecked
		{
			if (num6 != 0 && (byte*)ptr18 + dictSize < dest)
			{
				goto IL_1771;
			}
			if (num3 == 2 && ptr18 < dest)
			{
				if ((byte*)ptr3 + num8 > (byte*)ptr4 + -5)
				{
					if (num4 == 0)
					{
						goto IL_1771;
					}
					num8 = (((ulong)num8 >= (ulong)((long)ptr4 - (long)ptr3)) ? ((long)ptr4 - (long)ptr3) : num8);
				}
				if ((ulong)num8 <= (ulong)((long)dest - (long)ptr18))
				{
					llvm_memmove_p0_p0_i64.Invoke(ptr3, (byte*)ptr5 + -((long)dest - (long)ptr18), num8, isVolatile: false);
					ptr3 = (byte*)ptr3 + num8;
				}
				else
				{
					long num29 = (long)dest - (long)ptr18;
					long num30 = num8 - num29;
					llvm_memcpy_p0_p0_i64.Invoke(ptr3, (byte*)ptr5 + -num29, num29, isVolatile: false);
					ptr3 = (byte*)ptr3 + num29;
					if ((ulong)num30 > (ulong)((long)ptr3 - (long)dest))
					{
						void* ptr52 = (byte*)ptr3 + num30;
						void* ptr53 = dest;
						while (ptr3 < ptr52)
						{
							void* ptr54 = ptr53;
							ptr53 = (byte*)ptr54 + 1;
							sbyte b2 = *(sbyte*)ptr54;
							void* ptr55 = ptr3;
							ptr3 = (byte*)ptr55 + 1;
							*(sbyte*)ptr55 = b2;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, dest, num30, isVolatile: false);
						ptr3 = (byte*)ptr3 + num30;
					}
				}
			}
			else
			{
				void* ptr23 = (byte*)ptr3 + num8;
				if (num4 != 0 && ptr23 > (byte*)ptr4 + -12)
				{
					long num31 = (((ulong)num8 >= (ulong)((long)ptr4 - (long)ptr3)) ? ((long)ptr4 - (long)ptr3) : num8);
					void* ptr56 = (byte*)ptr18 + num31;
					void* ptr57 = (byte*)ptr3 + num31;
					if (ptr56 > ptr3)
					{
						while (ptr3 < ptr57)
						{
							void* ptr58 = ptr18;
							ptr18 = (byte*)ptr58 + 1;
							sbyte b3 = *(sbyte*)ptr58;
							void* ptr59 = ptr3;
							ptr3 = (byte*)ptr59 + 1;
							*(sbyte*)ptr59 = b3;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr18, num31, isVolatile: false);
					}
					ptr3 = ptr57;
					if (ptr3 == ptr4)
					{
						goto IL_175d;
					}
				}
				else
				{
					if ((ulong)num18 < 8uL)
					{
						LZ4_write32.Invoke(ptr3, 0);
						*(sbyte*)ptr3 = *(sbyte*)ptr18;
						((sbyte*)ptr3)[1] = ((sbyte*)ptr18)[1];
						((sbyte*)ptr3)[2] = ((sbyte*)ptr18)[2];
						((sbyte*)ptr3)[3] = ((sbyte*)ptr18)[3];
						ptr18 = (byte*)ptr18 + (uint)((int*)inc32table.Pointer)[num18];
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 4, ptr18, 4L, isVolatile: false);
						ptr18 = (byte*)ptr18 + -((int*)dec64table.Pointer)[num18];
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr18, 8L, isVolatile: false);
						ptr18 = (byte*)ptr18 + 8;
					}
					ptr3 = (byte*)ptr3 + 8;
					if (ptr23 > (byte*)ptr4 + -12)
					{
						void* ptr60 = (byte*)ptr4 + -7;
						if (ptr23 > (byte*)ptr4 + -5)
						{
							goto IL_1771;
						}
						if (ptr3 < ptr60)
						{
							void* ptr61 = ptr18;
							void* ptr62 = ptr3;
							void* ptr63 = ptr60;
							void* ptr64 = ptr61;
							void* ptr65 = ptr62;
							void* ptr66 = ptr64;
							void* ptr67 = ptr63;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr65, ptr66, 8L, isVolatile: false);
								ptr65 = (byte*)ptr65 + 8;
								ptr66 = (byte*)ptr66 + 8;
							}
							while (ptr65 < ptr67);
							ptr18 = (byte*)ptr18 + ((long)ptr60 - (long)ptr3);
							ptr3 = ptr60;
						}
						while (ptr3 < ptr23)
						{
							void* ptr68 = ptr18;
							ptr18 = (byte*)ptr68 + 1;
							sbyte b4 = *(sbyte*)ptr68;
							void* ptr69 = ptr3;
							ptr3 = (byte*)ptr69 + 1;
							*(sbyte*)ptr69 = b4;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr18, 8L, isVolatile: false);
						if ((ulong)num8 > 16uL)
						{
							void* intPtr2 = ptr23;
							sbyte* ptr70 = (sbyte*)ptr18 + 8;
							sbyte* ptr71 = (sbyte*)ptr3 + 8;
							void* ptr72 = intPtr2;
							void* ptr73 = ptr70;
							void* ptr74 = ptr71;
							void* ptr75 = ptr73;
							void* ptr76 = ptr72;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr74, ptr75, 8L, isVolatile: false);
								ptr74 = (byte*)ptr74 + 8;
								ptr75 = (byte*)ptr75 + 8;
							}
							while (ptr74 < ptr76);
						}
					}
					ptr3 = ptr23;
				}
			}
			goto IL_0c95;
		}
		IL_1249:
		num8 = unchecked(num8 + 4L);
		goto IL_1259;
		IL_1771:
		return unchecked((int)checked(-unchecked((long)ptr - (long)source))) - 1;
		IL_175d:
		return unchecked((int)((long)ptr3 - (long)dest));
		IL_0f66:
		unchecked
		{
			void* ptr23 = (byte*)ptr3 + num8;
			if (ptr23 > (byte*)ptr4 + -12 || (byte*)ptr + num8 > (byte*)ptr2 + -8)
			{
				if (num4 != 0)
				{
					if ((byte*)ptr + num8 > ptr2)
					{
						num8 = (long)ptr2 - (long)ptr;
						ptr23 = (byte*)ptr3 + num8;
					}
					if (ptr23 > ptr4)
					{
						ptr23 = ptr4;
						num8 = (long)ptr4 - (long)ptr3;
					}
				}
				else if ((byte*)ptr + num8 != ptr2 || ptr23 > ptr4)
				{
					goto IL_1771;
				}
				llvm_memmove_p0_p0_i64.Invoke(ptr3, ptr, num8, isVolatile: false);
				ptr = (byte*)ptr + num8;
				ptr3 = (byte*)ptr3 + num8;
				if (num4 == 0 || ptr23 == ptr4 || ptr >= (byte*)ptr2 + -2)
				{
					goto IL_175d;
				}
			}
			else
			{
				void* intPtr3 = ptr23;
				void* ptr77 = ptr;
				void* ptr78 = ptr3;
				void* ptr79 = intPtr3;
				void* ptr80 = ptr77;
				void* ptr81 = ptr78;
				void* ptr82 = ptr80;
				void* ptr83 = ptr79;
				do
				{
					llvm_memcpy_p0_p0_i64.Invoke(ptr81, ptr82, 8L, isVolatile: false);
					ptr81 = (byte*)ptr81 + 8;
					ptr82 = (byte*)ptr82 + 8;
				}
				while (ptr81 < ptr83);
				ptr = (byte*)ptr + num8;
				ptr3 = ptr23;
			}
			num18 = (ushort)LZ4_readLE16.Invoke(ptr);
			ptr = (byte*)ptr + 2;
			ptr18 = (byte*)ptr3 + -num18;
			num8 = (uint)(num7 & 0xF);
			goto IL_10e7;
		}
		IL_10e7:
		if (num8 != 15L)
		{
			goto IL_1249;
		}
		unchecked
		{
			byte* num32 = (byte*)ptr2 + -5 + 1;
			int num33 = 0;
			void* ptr84 = num32;
			void* ptr85 = &ptr;
			long num34 = 0L;
			long num35;
			if (num33 != 0 && (nuint)(nint)(*(IntPtr*)ptr85) >= (nuint)ptr84)
			{
				num35 = -1L;
			}
			else
			{
				long num36 = (byte)(*(*(sbyte**)ptr85));
				*(IntPtr*)ptr85 += (nint)1;
				num34 += num36;
				if ((nuint)(nint)(*(IntPtr*)ptr85) > (nuint)ptr84)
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
						num36 = (byte)(*(*(sbyte**)ptr85));
						*(IntPtr*)ptr85 += (nint)1;
						num34 += num36;
						if ((nuint)(nint)(*(IntPtr*)ptr85) > (nuint)ptr84)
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
				num8 += num37;
				if ((ulong)((long)ptr3 + num8) >= (ulong)ptr3)
				{
					goto IL_1249;
				}
			}
			goto IL_1771;
		}
		IL_0c95:
		unchecked
		{
			while (true)
			{
				void* ptr86 = ptr;
				ptr = (byte*)ptr86 + 1;
				num7 = (byte)(*(sbyte*)ptr86);
				num8 = (uint)(num7 >>> 4);
				if (num8 == 15L || !(ptr < ptr6 && ptr3 <= ptr7))
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr, 16L, isVolatile: false);
				ptr3 = (byte*)ptr3 + num8;
				ptr = (byte*)ptr + num8;
				num8 = (uint)(num7 & 0xF);
				num18 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr18 = (byte*)ptr3 + -num18;
				if (num8 == 15L || (ulong)num18 < 8uL || (num3 != 1 && ptr18 < dest))
				{
					goto IL_10e7;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr18, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 8, (byte*)ptr18 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr3 + 16, (byte*)ptr18 + 16, 2L, isVolatile: false);
				ptr3 = (byte*)ptr3 + (num8 + 4L);
			}
			if (num8 != 15L)
			{
				goto IL_0f66;
			}
			byte* num38 = (byte*)ptr2 + -15;
			int num39 = 1;
			void* ptr87 = num38;
			void* ptr88 = &ptr;
			long num40 = 0L;
			long num41;
			if (num39 != 0 && (nuint)(nint)(*(IntPtr*)ptr88) >= (nuint)ptr87)
			{
				num41 = -1L;
			}
			else
			{
				long num42 = (byte)(*(*(sbyte**)ptr88));
				*(IntPtr*)ptr88 += (nint)1;
				num40 += num42;
				if ((nuint)(nint)(*(IntPtr*)ptr88) > (nuint)ptr87)
				{
					num41 = -1L;
				}
				else if (num42 != 255L)
				{
					num41 = num40;
				}
				else
				{
					while (true)
					{
						num42 = (byte)(*(*(sbyte**)ptr88));
						*(IntPtr*)ptr88 += (nint)1;
						num40 += num42;
						if ((nuint)(nint)(*(IntPtr*)ptr88) > (nuint)ptr87)
						{
							num41 = -1L;
							break;
						}
						if (num42 != 255L)
						{
							num41 = num40;
							break;
						}
					}
				}
			}
			long num43 = num41;
			if (num43 != -1L)
			{
				num8 += num43;
				if ((ulong)((long)ptr3 + num8) >= (ulong)ptr3 && (ulong)((long)ptr + num8) >= (ulong)ptr)
				{
					goto IL_0f66;
				}
			}
			goto IL_1771;
		}
	}
}
