using System;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4MID_compress
{
	public unsafe static int Invoke(void* ctx, void* src, void* dst, void* srcSizePtr, int maxOutputSize, int limit, int dict)
	{
		void* ptr = null;
		void* ptr2 = null;
		void* ptr3 = null;
		LZ4HC_match_t lZ4HC_match_t = default(LZ4HC_match_t);
		unchecked
		{
			void* hashTable = &((LZ4HC_CCtx_internal*)ctx)->hashTable;
			void* ptr4 = (byte*)hashTable + 65536;
			ptr = src;
			ptr2 = ptr;
			void* ptr5 = (byte*)ptr + *(int*)srcSizePtr;
			void* ptr6 = (byte*)ptr5 + -12;
			void* ptr7 = (byte*)ptr5 + -5;
			void* ptr8 = (byte*)ptr5 + -8;
			ptr3 = dst;
			void* ptr9 = (byte*)ptr3 + maxOutputSize;
			void* prefixStart = ((LZ4HC_CCtx_internal*)ctx)->prefixStart;
			int dictLimit = ((LZ4HC_CCtx_internal*)ctx)->dictLimit;
			int num = (int)((long)ptr8 - (long)prefixStart) + dictLimit;
			void* dictStart = ((LZ4HC_CCtx_internal*)ctx)->dictStart;
			int lowLimit = ((LZ4HC_CCtx_internal*)ctx)->lowLimit;
			int lowLimit2 = ((LZ4HC_CCtx_internal*)ctx)->lowLimit;
			void* ptr10 = ((dict != 1) ? null : select_searchDict_function.Invoke(((LZ4HC_CCtx_internal*)ctx)->dictCtx));
			if (dict != 1)
			{
			}
			if (limit == 2)
			{
				ptr9 = (byte*)ptr9 + -5;
			}
			if (*(int*)srcSizePtr >= 13)
			{
				while (ptr <= ptr6)
				{
					int num2 = (int)((long)ptr - (long)prefixStart) + dictLimit;
					int num3 = LZ4MID_hash8Ptr.Invoke(ptr);
					int num4 = ((int*)ptr4)[(uint)num3];
					((int*)ptr4)[(uint)num3] = num2;
					int num6;
					int num10;
					if ((uint)(num2 - num4) <= 65535u)
					{
						if ((uint)num4 >= (uint)dictLimit)
						{
							void* ptr11 = (byte*)prefixStart + (uint)num4 + (0L - (long)(uint)dictLimit);
							void* ptr12 = ptr11;
							void* ptr13 = ptr;
							void* ptr14 = ptr7;
							void* ptr15 = ptr12;
							void* ptr16 = ptr13;
							void* ptr17 = ptr16;
							if (ptr16 < (byte*)ptr14 + -7)
							{
								long num5 = LZ4_read_ARCH_5.Invoke(ptr15) ^ LZ4_read_ARCH_5.Invoke(ptr16);
								if (num5 != 0L)
								{
									num6 = LZ4_NbCommonBytes_6.Invoke(num5);
									goto IL_0514;
								}
								ptr16 = (byte*)ptr16 + 8;
								ptr15 = (byte*)ptr15 + 8;
							}
							while (true)
							{
								if (ptr16 < (byte*)ptr14 + -7)
								{
									long num7 = LZ4_read_ARCH_5.Invoke(ptr15) ^ LZ4_read_ARCH_5.Invoke(ptr16);
									if (num7 == 0L)
									{
										ptr16 = (byte*)ptr16 + 8;
										ptr15 = (byte*)ptr15 + 8;
										continue;
									}
									num6 = (int)((long)((byte*)ptr16 + (uint)LZ4_NbCommonBytes_6.Invoke(num7)) - (long)ptr17);
									break;
								}
								if (ptr16 < (byte*)ptr14 + -3 && LZ4_read32_2.Invoke(ptr15) == LZ4_read32_2.Invoke(ptr16))
								{
									ptr16 = (byte*)ptr16 + 4;
									ptr15 = (byte*)ptr15 + 4;
								}
								if (ptr16 < (byte*)ptr14 + -1 && (ushort)LZ4_read16_3.Invoke(ptr15) == (ushort)LZ4_read16_3.Invoke(ptr16))
								{
									ptr16 = (byte*)ptr16 + 2;
									ptr15 = (byte*)ptr15 + 2;
								}
								if (ptr16 < ptr14 && (byte)(*(sbyte*)ptr15) == (byte)(*(sbyte*)ptr16))
								{
									ptr16 = (byte*)ptr16 + 1;
								}
								num6 = (int)((long)ptr16 - (long)ptr17);
								break;
							}
							goto IL_0514;
						}
						if ((uint)num4 >= (uint)lowLimit)
						{
							void* ptr18 = (byte*)dictStart + (uint)(num4 - lowLimit);
							byte* num8 = (byte*)ptr + (((ulong)(uint)(dictLimit - num4) >= (ulong)((long)ptr7 - (long)ptr)) ? ((long)ptr7 - (long)ptr) : ((uint)(dictLimit - num4)));
							void* ptr19 = ptr18;
							void* ptr20 = ptr;
							void* ptr21 = num8;
							void* ptr22 = ptr19;
							void* ptr23 = ptr20;
							void* ptr24 = ptr23;
							if (ptr23 < (byte*)ptr21 + -7)
							{
								long num9 = LZ4_read_ARCH_5.Invoke(ptr22) ^ LZ4_read_ARCH_5.Invoke(ptr23);
								if (num9 != 0L)
								{
									num10 = LZ4_NbCommonBytes_6.Invoke(num9);
									goto IL_0708;
								}
								ptr23 = (byte*)ptr23 + 8;
								ptr22 = (byte*)ptr22 + 8;
							}
							while (true)
							{
								if (ptr23 < (byte*)ptr21 + -7)
								{
									long num11 = LZ4_read_ARCH_5.Invoke(ptr22) ^ LZ4_read_ARCH_5.Invoke(ptr23);
									if (num11 == 0L)
									{
										ptr23 = (byte*)ptr23 + 8;
										ptr22 = (byte*)ptr22 + 8;
										continue;
									}
									num10 = (int)((long)((byte*)ptr23 + (uint)LZ4_NbCommonBytes_6.Invoke(num11)) - (long)ptr24);
									break;
								}
								if (ptr23 < (byte*)ptr21 + -3 && LZ4_read32_2.Invoke(ptr22) == LZ4_read32_2.Invoke(ptr23))
								{
									ptr23 = (byte*)ptr23 + 4;
									ptr22 = (byte*)ptr22 + 4;
								}
								if (ptr23 < (byte*)ptr21 + -1 && (ushort)LZ4_read16_3.Invoke(ptr22) == (ushort)LZ4_read16_3.Invoke(ptr23))
								{
									ptr23 = (byte*)ptr23 + 2;
									ptr22 = (byte*)ptr22 + 2;
								}
								if (ptr23 < ptr21 && (byte)(*(sbyte*)ptr22) == (byte)(*(sbyte*)ptr23))
								{
									ptr23 = (byte*)ptr23 + 1;
								}
								num10 = (int)((long)ptr23 - (long)ptr24);
								break;
							}
							goto IL_0708;
						}
					}
					goto IL_072a;
					IL_0514:
					int num12 = num6;
					if ((uint)num12 < 4u)
					{
						goto IL_072a;
					}
					int num13 = num2 - num4;
					goto IL_0e0a;
					IL_0d66:
					if (dict == 1 && (uint)(num2 - lowLimit2) < 65527u)
					{
						void* ptr25 = ptr10;
						int num14 = lowLimit2;
						void* dictCtx = ((LZ4HC_CCtx_internal*)ctx)->dictCtx;
						((delegate*<LZ4HC_match_t*, void*, int, void*, void*, int, void>)ptr25)(&lZ4HC_match_t, ptr, num2, ptr7, dictCtx, num14);
						if (lZ4HC_match_t.nbSearches >= 4)
						{
							num12 = lZ4HC_match_t.nbSearches;
							num13 = lZ4HC_match_t.strat;
							goto IL_0e0a;
						}
					}
					ptr = (byte*)ptr + checked(1L + (unchecked((long)ptr - (long)ptr2) >> 9));
					continue;
					IL_072a:
					int num15 = LZ4MID_hash4Ptr.Invoke(ptr);
					int num16 = ((int*)hashTable)[(uint)num15];
					((int*)hashTable)[(uint)num15] = num2;
					int num18;
					int num22;
					if ((uint)(num2 - num16) <= 65535u)
					{
						if ((uint)num16 >= (uint)dictLimit)
						{
							void* ptr26 = (byte*)prefixStart + (uint)(num16 - dictLimit);
							void* ptr27 = ptr26;
							void* ptr28 = ptr;
							void* ptr29 = ptr7;
							void* ptr30 = ptr27;
							void* ptr31 = ptr28;
							void* ptr32 = ptr31;
							if (ptr31 < (byte*)ptr29 + -7)
							{
								long num17 = LZ4_read_ARCH_5.Invoke(ptr30) ^ LZ4_read_ARCH_5.Invoke(ptr31);
								if (num17 != 0L)
								{
									num18 = LZ4_NbCommonBytes_6.Invoke(num17);
									goto IL_091a;
								}
								ptr31 = (byte*)ptr31 + 8;
								ptr30 = (byte*)ptr30 + 8;
							}
							while (true)
							{
								if (ptr31 < (byte*)ptr29 + -7)
								{
									long num19 = LZ4_read_ARCH_5.Invoke(ptr30) ^ LZ4_read_ARCH_5.Invoke(ptr31);
									if (num19 == 0L)
									{
										ptr31 = (byte*)ptr31 + 8;
										ptr30 = (byte*)ptr30 + 8;
										continue;
									}
									num18 = (int)((long)((byte*)ptr31 + (uint)LZ4_NbCommonBytes_6.Invoke(num19)) - (long)ptr32);
									break;
								}
								if (ptr31 < (byte*)ptr29 + -3 && LZ4_read32_2.Invoke(ptr30) == LZ4_read32_2.Invoke(ptr31))
								{
									ptr31 = (byte*)ptr31 + 4;
									ptr30 = (byte*)ptr30 + 4;
								}
								if (ptr31 < (byte*)ptr29 + -1 && (ushort)LZ4_read16_3.Invoke(ptr30) == (ushort)LZ4_read16_3.Invoke(ptr31))
								{
									ptr31 = (byte*)ptr31 + 2;
									ptr30 = (byte*)ptr30 + 2;
								}
								if (ptr31 < ptr29 && (byte)(*(sbyte*)ptr30) == (byte)(*(sbyte*)ptr31))
								{
									ptr31 = (byte*)ptr31 + 1;
								}
								num18 = (int)((long)ptr31 - (long)ptr32);
								break;
							}
							goto IL_091a;
						}
						if ((uint)num16 >= (uint)lowLimit)
						{
							void* ptr33 = (byte*)dictStart + (uint)(num16 - lowLimit);
							byte* num20 = (byte*)ptr + (((ulong)(uint)(dictLimit - num16) >= (ulong)((long)ptr7 - (long)ptr)) ? ((long)ptr7 - (long)ptr) : ((uint)(dictLimit - num16)));
							void* ptr34 = ptr33;
							void* ptr35 = ptr;
							void* ptr36 = num20;
							void* ptr37 = ptr34;
							void* ptr38 = ptr35;
							void* ptr39 = ptr38;
							if (ptr38 < (byte*)ptr36 + -7)
							{
								long num21 = LZ4_read_ARCH_5.Invoke(ptr37) ^ LZ4_read_ARCH_5.Invoke(ptr38);
								if (num21 != 0L)
								{
									num22 = LZ4_NbCommonBytes_6.Invoke(num21);
									goto IL_0d44;
								}
								ptr38 = (byte*)ptr38 + 8;
								ptr37 = (byte*)ptr37 + 8;
							}
							while (true)
							{
								if (ptr38 < (byte*)ptr36 + -7)
								{
									long num23 = LZ4_read_ARCH_5.Invoke(ptr37) ^ LZ4_read_ARCH_5.Invoke(ptr38);
									if (num23 == 0L)
									{
										ptr38 = (byte*)ptr38 + 8;
										ptr37 = (byte*)ptr37 + 8;
										continue;
									}
									num22 = (int)((long)((byte*)ptr38 + (uint)LZ4_NbCommonBytes_6.Invoke(num23)) - (long)ptr39);
									break;
								}
								if (ptr38 < (byte*)ptr36 + -3 && LZ4_read32_2.Invoke(ptr37) == LZ4_read32_2.Invoke(ptr38))
								{
									ptr38 = (byte*)ptr38 + 4;
									ptr37 = (byte*)ptr37 + 4;
								}
								if (ptr38 < (byte*)ptr36 + -1 && (ushort)LZ4_read16_3.Invoke(ptr37) == (ushort)LZ4_read16_3.Invoke(ptr38))
								{
									ptr38 = (byte*)ptr38 + 2;
									ptr37 = (byte*)ptr37 + 2;
								}
								if (ptr38 < ptr36 && (byte)(*(sbyte*)ptr37) == (byte)(*(sbyte*)ptr38))
								{
									ptr38 = (byte*)ptr38 + 1;
								}
								num22 = (int)((long)ptr38 - (long)ptr39);
								break;
							}
							goto IL_0d44;
						}
					}
					goto IL_0d66;
					IL_0d44:
					num12 = num22;
					if ((uint)num12 < 4u)
					{
						goto IL_0d66;
					}
					num13 = num2 - num16;
					goto IL_0e0a;
					IL_0b1f:
					int num25;
					int num24 = num25;
					int num26;
					int num27;
					if ((uint)num24 > (uint)num12)
					{
						((int*)ptr4)[(uint)num26] = num2 + 1;
						ptr = (byte*)ptr + 1;
						num12 = num24;
						num13 = num27;
					}
					goto IL_0e0a;
					IL_091a:
					num12 = num18;
					if ((uint)num12 < 4u)
					{
						goto IL_0d66;
					}
					num26 = LZ4MID_hash8Ptr.Invoke((byte*)ptr + 1);
					int num28 = ((int*)ptr4)[(uint)num26];
					num27 = num2 + 1 - num28;
					num13 = num2 - num16;
					if ((uint)num27 > 65535u || (uint)num28 < (uint)dictLimit || !(ptr < ptr6))
					{
						goto IL_0e0a;
					}
					void* ptr40 = (byte*)prefixStart + (uint)(num28 - dictLimit);
					void* ptr41 = ptr40;
					sbyte* ptr42 = (sbyte*)ptr + 1;
					void* ptr43 = ptr7;
					void* ptr44 = ptr41;
					void* ptr45 = ptr42;
					void* ptr46 = ptr45;
					if (ptr45 < (byte*)ptr43 + -7)
					{
						long num29 = LZ4_read_ARCH_5.Invoke(ptr44) ^ LZ4_read_ARCH_5.Invoke(ptr45);
						if (num29 != 0L)
						{
							num25 = LZ4_NbCommonBytes_6.Invoke(num29);
							goto IL_0b1f;
						}
						ptr45 = (byte*)ptr45 + 8;
						ptr44 = (byte*)ptr44 + 8;
					}
					while (true)
					{
						if (ptr45 < (byte*)ptr43 + -7)
						{
							long num30 = LZ4_read_ARCH_5.Invoke(ptr44) ^ LZ4_read_ARCH_5.Invoke(ptr45);
							if (num30 == 0L)
							{
								ptr45 = (byte*)ptr45 + 8;
								ptr44 = (byte*)ptr44 + 8;
								continue;
							}
							num25 = (int)((long)((byte*)ptr45 + (uint)LZ4_NbCommonBytes_6.Invoke(num30)) - (long)ptr46);
							break;
						}
						if (ptr45 < (byte*)ptr43 + -3 && LZ4_read32_2.Invoke(ptr44) == LZ4_read32_2.Invoke(ptr45))
						{
							ptr45 = (byte*)ptr45 + 4;
							ptr44 = (byte*)ptr44 + 4;
						}
						if (ptr45 < (byte*)ptr43 + -1 && (ushort)LZ4_read16_3.Invoke(ptr44) == (ushort)LZ4_read16_3.Invoke(ptr45))
						{
							ptr45 = (byte*)ptr45 + 2;
							ptr44 = (byte*)ptr44 + 2;
						}
						if (ptr45 < ptr43 && (byte)(*(sbyte*)ptr44) == (byte)(*(sbyte*)ptr45))
						{
							ptr45 = (byte*)ptr45 + 1;
						}
						num25 = (int)((long)ptr45 - (long)ptr46);
						break;
					}
					goto IL_0b1f;
					IL_0708:
					num12 = num10;
					if ((uint)num12 < 4u)
					{
						goto IL_072a;
					}
					num13 = num2 - num4;
					goto IL_0e0a;
					IL_0e0a:
					while (ptr > ptr2 && (uint)((long)ptr - (long)prefixStart) > (uint)num13 && (byte)((sbyte*)ptr)[-1] == (byte)((sbyte*)ptr)[checked(-num13 - 1)])
					{
						ptr = (byte*)ptr + -1;
						num12++;
					}
					((int*)ptr4)[(uint)LZ4MID_hash8Ptr.Invoke((byte*)ptr + 1)] = num2 + 1;
					((int*)ptr4)[(uint)LZ4MID_hash8Ptr.Invoke((byte*)ptr + 2)] = num2 + 2;
					((int*)hashTable)[(uint)LZ4MID_hash4Ptr.Invoke((byte*)ptr + 1)] = num2 + 1;
					void* ptr47 = ptr3;
					void* intPtr = ptr9;
					int num31 = limit;
					int num32 = num13;
					int num33 = num12;
					void* ptr48 = intPtr;
					int num34 = num31;
					int num35 = num32;
					int num36 = num33;
					void* ptr49 = &ptr2;
					void* ptr50 = &ptr3;
					void* ptr51 = &ptr;
					void* ptr52 = (void*)(*(IntPtr*)ptr50)++;
					long num37 = (long)(nuint)(*(nint*)ptr51) - (long)(nuint)(*(nint*)ptr49);
					int num38;
					if (num34 != 0 && (nuint)((nint)(*(IntPtr*)ptr50) + (nint)((ulong)num37 / 255uL) + (nint)num37 + 8) > (nuint)ptr48)
					{
						num38 = 1;
					}
					else
					{
						if ((ulong)num37 >= 15uL)
						{
							long num39 = num37 - 15L;
							*(sbyte*)ptr52 = -16;
							while ((ulong)num39 >= 255uL)
							{
								*(sbyte*)(*(IntPtr*)ptr50)++ = -1;
								num39 -= 255L;
							}
							*(sbyte*)(*(IntPtr*)ptr50)++ = (sbyte)num39;
						}
						else
						{
							*(sbyte*)ptr52 = (sbyte)(num37 << 4);
						}
						nint num40 = (nint)(*(IntPtr*)ptr50) + (nint)num37;
						void* ptr53 = *(void**)ptr49;
						void* ptr54 = *(void**)ptr50;
						void* ptr55 = (void*)num40;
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
						*(IntPtr*)ptr50 += (nint)num37;
						LZ4_writeLE16_7.Invoke(*(void**)ptr50, (short)num35);
						*(IntPtr*)ptr50 += (nint)2;
						long num41 = num36 - 4L;
						if (num34 != 0 && (nuint)((nint)(*(IntPtr*)ptr50) + (nint)((ulong)num41 / 255uL) + 6) > (nuint)ptr48)
						{
							num38 = 1;
						}
						else
						{
							if ((ulong)num41 >= 15uL)
							{
								void* ptr60 = ptr52;
								*(sbyte*)ptr60 = (sbyte)((byte)(*(sbyte*)ptr60) + 15);
								num41 -= 15L;
								while ((ulong)num41 >= 510uL)
								{
									*(sbyte*)(*(IntPtr*)ptr50)++ = -1;
									*(sbyte*)(*(IntPtr*)ptr50)++ = -1;
									num41 -= 510L;
								}
								if ((ulong)num41 >= 255uL)
								{
									num41 -= 255L;
									*(sbyte*)(*(IntPtr*)ptr50)++ = -1;
								}
								*(sbyte*)(*(IntPtr*)ptr50)++ = (sbyte)num41;
							}
							else
							{
								int num42 = (byte)(sbyte)num41;
								void* ptr61 = ptr52;
								*(sbyte*)ptr61 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr61)) + num42);
							}
							*(IntPtr*)ptr51 += (nint)num36;
							*(IntPtr*)ptr49 = *(IntPtr*)ptr51;
							num38 = 0;
						}
					}
					if (num38 != 0)
					{
						ptr3 = ptr47;
						if (limit == 2)
						{
							long num43 = (long)ptr - (long)ptr2;
							long num44 = (long)(1L + (ulong)(num43 + 240L) / 255uL) + num43;
							void* ptr62 = (byte*)ptr9 + -3;
							if ((byte*)ptr3 + num44 > ptr62)
							{
								break;
							}
							long num45 = 18L + ((long)ptr62 - (long)((byte*)ptr3 + num44)) * 255L;
							if ((ulong)(uint)num12 > (ulong)num45)
							{
								num12 = (int)num45;
							}
							void* ptr63;
							int num48;
							int num49;
							int num50;
							void* ptr64;
							void* ptr65;
							void* ptr66;
							checked
							{
								if (unchecked((long)((byte*)ptr9 + 5) - (long)((byte*)ptr3 + num44 + 2)) - 1L + unchecked((uint)num12) < 12L)
								{
									break;
								}
								void* intPtr2 = ptr9;
								int num46 = num13;
								int num47 = num12;
								ptr63 = intPtr2;
								num48 = 0;
								num49 = num46;
								num50 = num47;
								ptr64 = &ptr2;
								ptr65 = &ptr3;
								ptr66 = &ptr;
							}
							void* ptr67 = (void*)(*(IntPtr*)ptr65)++;
							long num51 = (long)(nuint)(*(nint*)ptr66) - (long)(nuint)(*(nint*)ptr64);
							if (num48 != 0 && (nuint)((nint)(*(IntPtr*)ptr65) + (nint)((ulong)num51 / 255uL) + (nint)num51 + 8) > (nuint)ptr63)
							{
								break;
							}
							if ((ulong)num51 >= 15uL)
							{
								long num52 = num51 - 15L;
								*(sbyte*)ptr67 = -16;
								while ((ulong)num52 >= 255uL)
								{
									*(sbyte*)(*(IntPtr*)ptr65)++ = -1;
									num52 -= 255L;
								}
								*(sbyte*)(*(IntPtr*)ptr65)++ = (sbyte)num52;
							}
							else
							{
								*(sbyte*)ptr67 = (sbyte)(num51 << 4);
							}
							nint num53 = (nint)(*(IntPtr*)ptr65) + (nint)num51;
							void* ptr68 = *(void**)ptr64;
							void* ptr69 = *(void**)ptr65;
							void* ptr70 = (void*)num53;
							void* ptr71 = ptr68;
							void* ptr72 = ptr69;
							void* ptr73 = ptr71;
							void* ptr74 = ptr70;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr72, ptr73, 8L, isVolatile: false);
								ptr72 = (byte*)ptr72 + 8;
								ptr73 = (byte*)ptr73 + 8;
							}
							while (ptr72 < ptr74);
							*(IntPtr*)ptr65 += (nint)num51;
							LZ4_writeLE16_7.Invoke(*(void**)ptr65, (short)num49);
							*(IntPtr*)ptr65 += (nint)2;
							long num54 = num50 - 4L;
							if (num48 != 0 && (nuint)((nint)(*(IntPtr*)ptr65) + (nint)((ulong)num54 / 255uL) + 6) > (nuint)ptr63)
							{
								break;
							}
							if ((ulong)num54 >= 15uL)
							{
								void* ptr75 = ptr67;
								*(sbyte*)ptr75 = (sbyte)((byte)(*(sbyte*)ptr75) + 15);
								num54 -= 15L;
								while ((ulong)num54 >= 510uL)
								{
									*(sbyte*)(*(IntPtr*)ptr65)++ = -1;
									*(sbyte*)(*(IntPtr*)ptr65)++ = -1;
									num54 -= 510L;
								}
								if ((ulong)num54 >= 255uL)
								{
									num54 -= 255L;
									*(sbyte*)(*(IntPtr*)ptr65)++ = -1;
								}
								*(sbyte*)(*(IntPtr*)ptr65)++ = (sbyte)num54;
							}
							else
							{
								int num55 = (byte)(sbyte)num54;
								void* ptr76 = ptr67;
								*(sbyte*)ptr76 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr76)) + num55);
							}
							*(IntPtr*)ptr66 += (nint)num50;
							*(IntPtr*)ptr64 = *(IntPtr*)ptr66;
							break;
						}
						return 0;
					}
					int num56 = (int)((long)ptr - (long)prefixStart) + dictLimit;
					if ((uint)(num56 - 2) < (uint)num)
					{
						if ((long)ptr - (long)prefixStart > 5L)
						{
							((int*)ptr4)[(uint)LZ4MID_hash8Ptr.Invoke((byte*)ptr + -5)] = num56 - 5;
						}
						((int*)ptr4)[(uint)LZ4MID_hash8Ptr.Invoke((byte*)ptr + -3)] = num56 - 3;
						((int*)ptr4)[(uint)LZ4MID_hash8Ptr.Invoke((byte*)ptr + -2)] = num56 - 2;
						((int*)hashTable)[(uint)LZ4MID_hash4Ptr.Invoke((byte*)ptr + -2)] = num56 - 2;
						((int*)hashTable)[(uint)LZ4MID_hash4Ptr.Invoke((byte*)ptr + -1)] = num56 - 1;
					}
				}
			}
			long num57 = (long)ptr5 - (long)ptr2;
			long num58 = (long)(1L + (ulong)(num57 + 255L - 15L) / 255uL) + num57;
			if (limit == 2)
			{
				ptr9 = (byte*)ptr9 + 5;
			}
			if (limit != 0 && (byte*)ptr3 + num58 > ptr9)
			{
				if (limit == 1)
				{
					return 0;
				}
				num57 = (long)ptr9 - (long)ptr3 - 1L;
				num57 -= (long)((ulong)(num57 + 256L - 15L) / 256uL);
			}
			ptr = (byte*)ptr2 + num57;
			if ((ulong)num57 >= 15uL)
			{
				long num59 = num57 - 15L;
				void* ptr77 = ptr3;
				ptr3 = (byte*)ptr77 + 1;
				*(sbyte*)ptr77 = -16;
				while ((ulong)num59 >= 255uL)
				{
					void* ptr78 = ptr3;
					ptr3 = (byte*)ptr78 + 1;
					*(sbyte*)ptr78 = -1;
					num59 -= 255L;
				}
				sbyte b = (sbyte)num59;
				void* ptr79 = ptr3;
				ptr3 = (byte*)ptr79 + 1;
				*(sbyte*)ptr79 = b;
			}
			else
			{
				sbyte b2 = (sbyte)(num57 << 4);
				void* ptr80 = ptr3;
				ptr3 = (byte*)ptr80 + 1;
				*(sbyte*)ptr80 = b2;
			}
			llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr2, num57, isVolatile: false);
			ptr3 = (byte*)ptr3 + num57;
			*(int*)srcSizePtr = (int)((long)ptr - (long)src);
			return (int)((long)ptr3 - (long)dst);
		}
	}
}
