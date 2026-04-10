using System;
using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_partial_withSmallPrefix
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int targetOutputSize, int dstCapacity, long prefixSize)
	{
		InlineArray8_SByte inlineArray8_SByte = default(InlineArray8_SByte);
		void* ptr = null;
		int num = dstCapacity;
		num = ((targetOutputSize >= num) ? num : targetOutputSize);
		long num4;
		void* ptr3;
		int num5;
		int num6;
		void* ptr4;
		void* ptr6;
		void* ptr7;
		int num8;
		void* ptr8;
		void* ptr9;
		int num9;
		long num20;
		void* ptr20;
		void* ptr5;
		long num10;
		unchecked
		{
			byte* num2 = (byte*)dest + -prefixSize;
			int num3 = num;
			num4 = 0L;
			void* ptr2 = null;
			ptr3 = num2;
			num5 = 0;
			num6 = 1;
			int num7 = num3;
			if (source == null || num7 < 0)
			{
				return -1;
			}
			ptr = source;
			ptr4 = (byte*)ptr + compressedSize;
			ptr5 = dest;
			ptr6 = (byte*)ptr5 + num7;
			ptr7 = ((ptr2 != null) ? ((byte*)ptr2 + num4) : null);
			num8 = (((ulong)num4 < 65536uL) ? 1 : 0);
			ptr8 = (byte*)ptr4 + -14 + -2;
			ptr9 = (byte*)ptr6 + -14 + -18;
			if (num7 == 0)
			{
				if (num6 != 0)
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
				goto IL_0c9b;
			}
			while (true)
			{
				void* ptr10 = ptr;
				ptr = (byte*)ptr10 + 1;
				num9 = (byte)(*(sbyte*)ptr10);
				num10 = (uint)(num9 >>> 4);
				if (num10 == 15L)
				{
					byte* num11 = (byte*)ptr4 + -15;
					int num12 = 1;
					void* ptr11 = num11;
					void* ptr12 = &ptr;
					long num13 = 0L;
					long num14;
					if (num12 != 0 && (nuint)(nint)(*(IntPtr*)ptr12) >= (nuint)ptr11)
					{
						num14 = -1L;
					}
					else
					{
						long num15 = (byte)(*(*(sbyte**)ptr12));
						*(IntPtr*)ptr12 += (nint)1;
						num13 += num15;
						if ((nuint)(nint)(*(IntPtr*)ptr12) > (nuint)ptr11)
						{
							num14 = -1L;
						}
						else if (num15 != 255L)
						{
							num14 = num13;
						}
						else
						{
							while (true)
							{
								num15 = (byte)(*(*(sbyte**)ptr12));
								*(IntPtr*)ptr12 += (nint)1;
								num13 += num15;
								if ((nuint)(nint)(*(IntPtr*)ptr12) > (nuint)ptr11)
								{
									num14 = -1L;
									break;
								}
								if (num15 != 255L)
								{
									num14 = num13;
									break;
								}
							}
						}
					}
					long num16 = num14;
					if (num16 != -1L)
					{
						num10 += num16;
						if ((ulong)((long)ptr5 + num10) >= (ulong)ptr5 && (ulong)((long)ptr + num10) >= (ulong)ptr)
						{
							if ((byte*)ptr5 + num10 > (byte*)ptr6 + -32 || (byte*)ptr + num10 > (byte*)ptr4 + -32)
							{
								break;
							}
							byte* num17 = (byte*)ptr5 + num10;
							void* ptr13 = ptr;
							void* ptr14 = ptr5;
							void* ptr15 = num17;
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
							ptr = (byte*)ptr + num10;
							ptr5 = (byte*)ptr5 + num10;
							goto IL_0596;
						}
					}
					goto IL_176d;
				}
				if (ptr > (byte*)ptr4 + -17)
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr, 16L, isVolatile: false);
				ptr = (byte*)ptr + num10;
				ptr5 = (byte*)ptr5 + num10;
				goto IL_0596;
				IL_0802:
				if (num8 != 0 && (byte*)ptr20 + num4 < ptr3)
				{
					goto IL_176d;
				}
				if (num5 == 2 && ptr20 < ptr3)
				{
					if ((byte*)ptr5 + num10 > (byte*)ptr6 + -5)
					{
						if (num6 == 0)
						{
							goto IL_176d;
						}
						num10 = (((ulong)num10 >= (ulong)((long)ptr6 - (long)ptr5)) ? ((long)ptr6 - (long)ptr5) : num10);
					}
					if ((ulong)num10 <= (ulong)((long)ptr3 - (long)ptr20))
					{
						llvm_memmove_p0_p0_i64.Invoke(ptr5, (byte*)ptr7 + -((long)ptr3 - (long)ptr20), num10, isVolatile: false);
						ptr5 = (byte*)ptr5 + num10;
						continue;
					}
					long num18 = (long)ptr3 - (long)ptr20;
					long num19 = num10 - num18;
					llvm_memcpy_p0_p0_i64.Invoke(ptr5, (byte*)ptr7 + -num18, num18, isVolatile: false);
					ptr5 = (byte*)ptr5 + num18;
					if ((ulong)num19 > (ulong)((long)ptr5 - (long)ptr3))
					{
						void* ptr21 = (byte*)ptr5 + num19;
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
						llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr3, num19, isVolatile: false);
						ptr5 = (byte*)ptr5 + num19;
					}
					continue;
				}
				void* ptr25 = (byte*)ptr5 + num10;
				if ((ulong)num20 < 16uL)
				{
					long num21 = num20;
					void* ptr26 = ptr25;
					void* ptr27 = ptr20;
					void* ptr28 = ptr5;
					long num22 = num21;
					void* ptr29 = ptr26;
					void* ptr30 = ptr27;
					void* ptr31 = ptr28;
					long num23 = num22;
					if (num23 != 1L)
					{
						if (num23 != 2L)
						{
							if (num23 != 4L)
							{
								void* ptr32 = ptr29;
								void* ptr33 = ptr30;
								void* ptr34 = ptr31;
								long num24 = num22;
								void* ptr35 = ptr32;
								void* ptr36 = ptr33;
								void* ptr37 = ptr34;
								if ((ulong)num24 < 8uL)
								{
									LZ4_write32.Invoke(ptr37, 0);
									*(sbyte*)ptr37 = *(sbyte*)ptr36;
									((sbyte*)ptr37)[1] = ((sbyte*)ptr36)[1];
									((sbyte*)ptr37)[2] = ((sbyte*)ptr36)[2];
									((sbyte*)ptr37)[3] = ((sbyte*)ptr36)[3];
									ptr36 = (byte*)ptr36 + (uint)((int*)inc32table.Pointer)[num24];
									llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr37 + 4, ptr36, 4L, isVolatile: false);
									ptr36 = (byte*)ptr36 + -((int*)dec64table.Pointer)[num24];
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
								goto IL_0c92;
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
				goto IL_0c92;
				IL_0596:
				num20 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr20 = (byte*)ptr5 + -num20;
				num10 = (uint)(num9 & 0xF);
				if (num10 == 15L)
				{
					byte* num25 = (byte*)ptr4 + -5 + 1;
					int num26 = 0;
					void* ptr52 = num25;
					void* ptr53 = &ptr;
					long num27 = 0L;
					long num28;
					if (num26 != 0 && (nuint)(nint)(*(IntPtr*)ptr53) >= (nuint)ptr52)
					{
						num28 = -1L;
					}
					else
					{
						long num29 = (byte)(*(*(sbyte**)ptr53));
						*(IntPtr*)ptr53 += (nint)1;
						num27 += num29;
						if ((nuint)(nint)(*(IntPtr*)ptr53) > (nuint)ptr52)
						{
							num28 = -1L;
						}
						else if (num29 != 255L)
						{
							num28 = num27;
						}
						else
						{
							while (true)
							{
								num29 = (byte)(*(*(sbyte**)ptr53));
								*(IntPtr*)ptr53 += (nint)1;
								num27 += num29;
								if ((nuint)(nint)(*(IntPtr*)ptr53) > (nuint)ptr52)
								{
									num28 = -1L;
									break;
								}
								if (num29 != 255L)
								{
									num28 = num27;
									break;
								}
							}
						}
					}
					long num30 = num28;
					if (num30 != -1L)
					{
						num10 = num10 + num30 + 4L;
						if ((ulong)((long)ptr5 + num10) >= (ulong)ptr5)
						{
							if ((byte*)ptr5 + num10 < (byte*)ptr6 + -64)
							{
								goto IL_0802;
							}
							goto IL_125f;
						}
					}
					goto IL_176d;
				}
				num10 += 4L;
				if ((byte*)ptr5 + num10 >= (byte*)ptr6 + -64)
				{
					goto IL_125f;
				}
				if ((num5 != 1 && ptr20 < ptr3) || (ulong)num20 < 8uL)
				{
					goto IL_0802;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr20, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr5 + 8, (byte*)ptr20 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr5 + 16, (byte*)ptr20 + 16, 2L, isVolatile: false);
				ptr5 = (byte*)ptr5 + num10;
				continue;
				IL_0c92:
				ptr5 = ptr25;
			}
			goto IL_0f6c;
		}
		IL_125f:
		unchecked
		{
			if (num8 != 0 && (byte*)ptr20 + num4 < ptr3)
			{
				goto IL_176d;
			}
			if (num5 == 2 && ptr20 < ptr3)
			{
				if ((byte*)ptr5 + num10 > (byte*)ptr6 + -5)
				{
					if (num6 == 0)
					{
						goto IL_176d;
					}
					num10 = (((ulong)num10 >= (ulong)((long)ptr6 - (long)ptr5)) ? ((long)ptr6 - (long)ptr5) : num10);
				}
				if ((ulong)num10 <= (ulong)((long)ptr3 - (long)ptr20))
				{
					llvm_memmove_p0_p0_i64.Invoke(ptr5, (byte*)ptr7 + -((long)ptr3 - (long)ptr20), num10, isVolatile: false);
					ptr5 = (byte*)ptr5 + num10;
				}
				else
				{
					long num31 = (long)ptr3 - (long)ptr20;
					long num32 = num10 - num31;
					llvm_memcpy_p0_p0_i64.Invoke(ptr5, (byte*)ptr7 + -num31, num31, isVolatile: false);
					ptr5 = (byte*)ptr5 + num31;
					if ((ulong)num32 > (ulong)((long)ptr5 - (long)ptr3))
					{
						void* ptr54 = (byte*)ptr5 + num32;
						void* ptr55 = ptr3;
						while (ptr5 < ptr54)
						{
							void* ptr56 = ptr55;
							ptr55 = (byte*)ptr56 + 1;
							sbyte b2 = *(sbyte*)ptr56;
							void* ptr57 = ptr5;
							ptr5 = (byte*)ptr57 + 1;
							*(sbyte*)ptr57 = b2;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr3, num32, isVolatile: false);
						ptr5 = (byte*)ptr5 + num32;
					}
				}
			}
			else
			{
				void* ptr25 = (byte*)ptr5 + num10;
				if (num6 != 0 && ptr25 > (byte*)ptr6 + -12)
				{
					long num33 = (((ulong)num10 >= (ulong)((long)ptr6 - (long)ptr5)) ? ((long)ptr6 - (long)ptr5) : num10);
					void* ptr58 = (byte*)ptr20 + num33;
					void* ptr59 = (byte*)ptr5 + num33;
					if (ptr58 > ptr5)
					{
						while (ptr5 < ptr59)
						{
							void* ptr60 = ptr20;
							ptr20 = (byte*)ptr60 + 1;
							sbyte b3 = *(sbyte*)ptr60;
							void* ptr61 = ptr5;
							ptr5 = (byte*)ptr61 + 1;
							*(sbyte*)ptr61 = b3;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr20, num33, isVolatile: false);
					}
					ptr5 = ptr59;
					if (ptr5 == ptr6)
					{
						goto IL_1759;
					}
				}
				else
				{
					if ((ulong)num20 < 8uL)
					{
						LZ4_write32.Invoke(ptr5, 0);
						*(sbyte*)ptr5 = *(sbyte*)ptr20;
						((sbyte*)ptr5)[1] = ((sbyte*)ptr20)[1];
						((sbyte*)ptr5)[2] = ((sbyte*)ptr20)[2];
						((sbyte*)ptr5)[3] = ((sbyte*)ptr20)[3];
						ptr20 = (byte*)ptr20 + (uint)((int*)inc32table.Pointer)[num20];
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr5 + 4, ptr20, 4L, isVolatile: false);
						ptr20 = (byte*)ptr20 + -((int*)dec64table.Pointer)[num20];
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr20, 8L, isVolatile: false);
						ptr20 = (byte*)ptr20 + 8;
					}
					ptr5 = (byte*)ptr5 + 8;
					if (ptr25 > (byte*)ptr6 + -12)
					{
						void* ptr62 = (byte*)ptr6 + -7;
						if (ptr25 > (byte*)ptr6 + -5)
						{
							goto IL_176d;
						}
						if (ptr5 < ptr62)
						{
							void* ptr63 = ptr20;
							void* ptr64 = ptr5;
							void* ptr65 = ptr62;
							void* ptr66 = ptr63;
							void* ptr67 = ptr64;
							void* ptr68 = ptr66;
							void* ptr69 = ptr65;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr67, ptr68, 8L, isVolatile: false);
								ptr67 = (byte*)ptr67 + 8;
								ptr68 = (byte*)ptr68 + 8;
							}
							while (ptr67 < ptr69);
							ptr20 = (byte*)ptr20 + ((long)ptr62 - (long)ptr5);
							ptr5 = ptr62;
						}
						while (ptr5 < ptr25)
						{
							void* ptr70 = ptr20;
							ptr20 = (byte*)ptr70 + 1;
							sbyte b4 = *(sbyte*)ptr70;
							void* ptr71 = ptr5;
							ptr5 = (byte*)ptr71 + 1;
							*(sbyte*)ptr71 = b4;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr20, 8L, isVolatile: false);
						if ((ulong)num10 > 16uL)
						{
							void* intPtr2 = ptr25;
							sbyte* ptr72 = (sbyte*)ptr20 + 8;
							sbyte* ptr73 = (sbyte*)ptr5 + 8;
							void* ptr74 = intPtr2;
							void* ptr75 = ptr72;
							void* ptr76 = ptr73;
							void* ptr77 = ptr75;
							void* ptr78 = ptr74;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr76, ptr77, 8L, isVolatile: false);
								ptr76 = (byte*)ptr76 + 8;
								ptr77 = (byte*)ptr77 + 8;
							}
							while (ptr76 < ptr78);
						}
					}
					ptr5 = ptr25;
				}
			}
			goto IL_0c9b;
		}
		IL_124f:
		num10 = unchecked(num10 + 4L);
		goto IL_125f;
		IL_176d:
		return unchecked((int)checked(-unchecked((long)ptr - (long)source))) - 1;
		IL_1759:
		return unchecked((int)((long)ptr5 - (long)dest));
		IL_0f6c:
		unchecked
		{
			void* ptr25 = (byte*)ptr5 + num10;
			if (ptr25 > (byte*)ptr6 + -12 || (byte*)ptr + num10 > (byte*)ptr4 + -8)
			{
				if (num6 != 0)
				{
					if ((byte*)ptr + num10 > ptr4)
					{
						num10 = (long)ptr4 - (long)ptr;
						ptr25 = (byte*)ptr5 + num10;
					}
					if (ptr25 > ptr6)
					{
						ptr25 = ptr6;
						num10 = (long)ptr6 - (long)ptr5;
					}
				}
				else if ((byte*)ptr + num10 != ptr4 || ptr25 > ptr6)
				{
					goto IL_176d;
				}
				llvm_memmove_p0_p0_i64.Invoke(ptr5, ptr, num10, isVolatile: false);
				ptr = (byte*)ptr + num10;
				ptr5 = (byte*)ptr5 + num10;
				if (num6 == 0 || ptr25 == ptr6 || ptr >= (byte*)ptr4 + -2)
				{
					goto IL_1759;
				}
			}
			else
			{
				void* intPtr3 = ptr25;
				void* ptr79 = ptr;
				void* ptr80 = ptr5;
				void* ptr81 = intPtr3;
				void* ptr82 = ptr79;
				void* ptr83 = ptr80;
				void* ptr84 = ptr82;
				void* ptr85 = ptr81;
				do
				{
					llvm_memcpy_p0_p0_i64.Invoke(ptr83, ptr84, 8L, isVolatile: false);
					ptr83 = (byte*)ptr83 + 8;
					ptr84 = (byte*)ptr84 + 8;
				}
				while (ptr83 < ptr85);
				ptr = (byte*)ptr + num10;
				ptr5 = ptr25;
			}
			num20 = (ushort)LZ4_readLE16.Invoke(ptr);
			ptr = (byte*)ptr + 2;
			ptr20 = (byte*)ptr5 + -num20;
			num10 = (uint)(num9 & 0xF);
			goto IL_10ed;
		}
		IL_10ed:
		if (num10 != 15L)
		{
			goto IL_124f;
		}
		unchecked
		{
			byte* num34 = (byte*)ptr4 + -5 + 1;
			int num35 = 0;
			void* ptr86 = num34;
			void* ptr87 = &ptr;
			long num36 = 0L;
			long num37;
			if (num35 != 0 && (nuint)(nint)(*(IntPtr*)ptr87) >= (nuint)ptr86)
			{
				num37 = -1L;
			}
			else
			{
				long num38 = (byte)(*(*(sbyte**)ptr87));
				*(IntPtr*)ptr87 += (nint)1;
				num36 += num38;
				if ((nuint)(nint)(*(IntPtr*)ptr87) > (nuint)ptr86)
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
						num38 = (byte)(*(*(sbyte**)ptr87));
						*(IntPtr*)ptr87 += (nint)1;
						num36 += num38;
						if ((nuint)(nint)(*(IntPtr*)ptr87) > (nuint)ptr86)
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
				num10 += num39;
				if ((ulong)((long)ptr5 + num10) >= (ulong)ptr5)
				{
					goto IL_124f;
				}
			}
			goto IL_176d;
		}
		IL_0c9b:
		unchecked
		{
			while (true)
			{
				void* ptr88 = ptr;
				ptr = (byte*)ptr88 + 1;
				num9 = (byte)(*(sbyte*)ptr88);
				num10 = (uint)(num9 >>> 4);
				if (num10 == 15L || !(ptr < ptr8 && ptr5 <= ptr9))
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr, 16L, isVolatile: false);
				ptr5 = (byte*)ptr5 + num10;
				ptr = (byte*)ptr + num10;
				num10 = (uint)(num9 & 0xF);
				num20 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr20 = (byte*)ptr5 + -num20;
				if (num10 == 15L || (ulong)num20 < 8uL || (num5 != 1 && ptr20 < ptr3))
				{
					goto IL_10ed;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr5, ptr20, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr5 + 8, (byte*)ptr20 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr5 + 16, (byte*)ptr20 + 16, 2L, isVolatile: false);
				ptr5 = (byte*)ptr5 + (num10 + 4L);
			}
			if (num10 != 15L)
			{
				goto IL_0f6c;
			}
			byte* num40 = (byte*)ptr4 + -15;
			int num41 = 1;
			void* ptr89 = num40;
			void* ptr90 = &ptr;
			long num42 = 0L;
			long num43;
			if (num41 != 0 && (nuint)(nint)(*(IntPtr*)ptr90) >= (nuint)ptr89)
			{
				num43 = -1L;
			}
			else
			{
				long num44 = (byte)(*(*(sbyte**)ptr90));
				*(IntPtr*)ptr90 += (nint)1;
				num42 += num44;
				if ((nuint)(nint)(*(IntPtr*)ptr90) > (nuint)ptr89)
				{
					num43 = -1L;
				}
				else if (num44 != 255L)
				{
					num43 = num42;
				}
				else
				{
					while (true)
					{
						num44 = (byte)(*(*(sbyte**)ptr90));
						*(IntPtr*)ptr90 += (nint)1;
						num42 += num44;
						if ((nuint)(nint)(*(IntPtr*)ptr90) > (nuint)ptr89)
						{
							num43 = -1L;
							break;
						}
						if (num44 != 255L)
						{
							num43 = num42;
							break;
						}
					}
				}
			}
			long num45 = num43;
			if (num45 != -1L)
			{
				num10 += num45;
				if ((ulong)((long)ptr5 + num10) >= (ulong)ptr5 && (ulong)((long)ptr + num10) >= (ulong)ptr)
				{
					goto IL_0f6c;
				}
			}
			goto IL_176d;
		}
	}
}
