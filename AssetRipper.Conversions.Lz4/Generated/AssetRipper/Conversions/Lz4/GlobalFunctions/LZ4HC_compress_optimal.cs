using System;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_compress_optimal
{
	public unsafe static int Invoke(void* ctx, void* source, void* dst, void* srcSizePtr, int dstCapacity, int nbSearches, long sufficient_len, int limit, int fullUpdate, int dict, int favorDecSpeed)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		LZ4HC_match_t lZ4HC_match_t = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t2 = default(LZ4HC_match_t);
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		LZ4HC_match_t lZ4HC_match_t3 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t4 = default(LZ4HC_match_t);
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		int num18 = 0;
		LZ4HC_match_t lZ4HC_match_t5 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t6 = default(LZ4HC_match_t);
		void* ptr = null;
		void* ptr2 = null;
		void* ptr3 = null;
		LZ4HC_match_t lZ4HC_match_t7 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t8 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t9 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t10 = default(LZ4HC_match_t);
		long num19 = sufficient_len;
		int result = 0;
		void* ptr4 = malloc.Invoke(65584L);
		ptr = source;
		ptr2 = ptr;
		unchecked
		{
			void* ptr5 = (byte*)ptr + *(int*)srcSizePtr;
			void* ptr6 = (byte*)ptr5 + -12;
			void* ptr7 = (byte*)ptr5 + -5;
			ptr3 = dst;
			void* ptr8 = (byte*)ptr3 + dstCapacity;
			if (ptr4 != null)
			{
				*(int*)srcSizePtr = 0;
				if (limit == 2)
				{
					ptr8 = (byte*)ptr8 + -5;
				}
				if ((ulong)num19 >= 4096uL)
				{
					num19 = 4095L;
				}
				while (true)
				{
					if (ptr > ptr6)
					{
						goto IL_70ec;
					}
					int num20 = (int)((long)ptr - (long)ptr2);
					int num21 = dict;
					int num22 = nbSearches;
					void* ptr9 = ptr7;
					void* ptr10 = ptr;
					void* ptr11 = ctx;
					llvm_experimental_noalias_scope_decl.Invoke(null);
					int num23 = favorDecSpeed;
					int num24 = num21;
					int num25 = num22;
					int num26 = 3;
					void* ptr12 = ptr9;
					void* ptr13 = ptr10;
					void* ptr14 = ptr11;
					llvm_memset_p0_i64.Invoke(&lZ4HC_match_t, 0, 12L, isVolatile: false);
					int num27 = num24;
					int num28 = num25;
					int num29 = num26;
					void* ptr15 = ptr12;
					void* ptr16 = ptr13;
					void* ptr17 = ptr13;
					void* ptr18 = ptr14;
					llvm_experimental_noalias_scope_decl.Invoke(null);
					int num30 = num23;
					int num31 = num27;
					int num32 = 1;
					int num33 = 1;
					int num34 = num28;
					int num35 = num29;
					void* ptr19 = ptr15;
					void* ptr20 = ptr16;
					void* ptr21 = ptr17;
					void* ptr22 = ptr18;
					void* chainTable = &((LZ4HC_CCtx_internal*)ptr22)->chainTable;
					void* ptr23 = ptr22;
					void* dictCtx = ((LZ4HC_CCtx_internal*)ptr22)->dictCtx;
					void* prefixStart = ((LZ4HC_CCtx_internal*)ptr22)->prefixStart;
					int dictLimit = ((LZ4HC_CCtx_internal*)ptr22)->dictLimit;
					int num36 = (int)((long)ptr21 - (long)prefixStart) + dictLimit;
					int num37 = (((uint)(((LZ4HC_CCtx_internal*)ptr22)->lowLimit + 65536) > (uint)num36) ? 1 : 0);
					int num38 = ((num37 == 0) ? (num36 - 65535) : ((LZ4HC_CCtx_internal*)ptr22)->lowLimit);
					void* dictStart = ((LZ4HC_CCtx_internal*)ptr22)->dictStart;
					int lowLimit = ((LZ4HC_CCtx_internal*)ptr22)->lowLimit;
					void* ptr24 = (byte*)dictStart + (uint)dictLimit + (0L - (long)(uint)lowLimit);
					int num39 = (int)((long)ptr21 - (long)ptr20);
					int num40 = num34;
					int num41 = 0;
					int num42 = LZ4_read32_2.Invoke(ptr21);
					int num43 = 0;
					long num44 = 0L;
					int num45 = 0;
					int targetLength = 0;
					void* ptr25 = ptr22;
					void* ptr26 = ptr21;
					void* ptr27 = ptr25;
					void* chainTable2 = &((LZ4HC_CCtx_internal*)ptr27)->chainTable;
					void* ptr28 = ptr27;
					void* prefixStart2 = ((LZ4HC_CCtx_internal*)ptr27)->prefixStart;
					int dictLimit2 = ((LZ4HC_CCtx_internal*)ptr27)->dictLimit;
					int num46 = (int)((long)ptr26 - (long)prefixStart2) + dictLimit2;
					for (int i = ((LZ4HC_CCtx_internal*)ptr27)->nextToUpdate; (uint)i < (uint)num46; i++)
					{
						int num47 = LZ4HC_hashPtr.Invoke((byte*)prefixStart2 + (uint)i + (0L - (long)(uint)dictLimit2));
						long num48 = (uint)(i - ((int*)ptr28)[(uint)num47]);
						if ((ulong)num48 > 65535uL)
						{
							num48 = 65535L;
						}
						((short*)chainTable2)[(ushort)(short)i] = (short)num48;
						((int*)ptr28)[(uint)num47] = i;
					}
					((LZ4HC_CCtx_internal*)ptr27)->nextToUpdate = num46;
					int num49 = ((int*)ptr23)[(uint)LZ4HC_hashPtr.Invoke(ptr21)];
					while ((uint)num49 >= (uint)num38 && num40 > 0)
					{
						int num50 = 0;
						num40 = checked(num40 + -1);
						int num60;
						int num62;
						void* ptr43;
						void* ptr44;
						int num65;
						if (num30 == 0 || (uint)(num36 - num49) >= 8u)
						{
							if ((uint)num49 >= (uint)dictLimit)
							{
								void* ptr29 = (byte*)prefixStart + (uint)(num49 - dictLimit);
								if ((ushort)LZ4_read16_3.Invoke((byte*)ptr20 + num35 + -1) == (ushort)LZ4_read16_3.Invoke((byte*)ptr29 + -num39 + num35 + -1) && LZ4_read32_2.Invoke(ptr29) == num42)
								{
									int num59;
									if (num39 != 0)
									{
										void* ptr30 = ptr20;
										void* ptr31 = ptr29;
										void* ptr32 = ptr21;
										void* ptr33 = prefixStart;
										void* ptr34 = ptr30;
										void* ptr35 = ptr31;
										void* ptr36 = ptr32;
										int j = 0;
										int num51 = (int)(((long)ptr34 - (long)ptr36 <= (long)ptr33 - (long)ptr35) ? ((long)ptr33 - (long)ptr35) : ((long)ptr34 - (long)ptr36));
										int num58;
										while (true)
										{
											checked
											{
												if (j - num51 > 3)
												{
													int num52 = unchecked(LZ4_read32_2.Invoke((byte*)ptr36 + j + -4) ^ LZ4_read32_2.Invoke((byte*)ptr35 + j + -4));
													if (num52 != 0)
													{
														int num53 = j;
														int num54 = num52;
														int num56;
														if (LZ4_isLittleEndian_4.Invoke() != 0)
														{
															int num55 = num54;
															if (num55 != 0)
															{
																num5 = 31 - llvm_ctlz_i32.Invoke(num55, parameter_1: true);
															}
															num56 = unchecked(31 - num5) >>> 3;
														}
														else
														{
															int num57 = num54;
															if (num57 != 0)
															{
																num6 = llvm_cttz_i32.Invoke(num57, parameter_1: true);
															}
															num56 = num6 >>> 3;
														}
														num58 = num53 - num56;
														break;
													}
													j -= 4;
													continue;
												}
											}
											for (; j > num51 && (byte)((sbyte*)ptr36)[checked(j - 1)] == (byte)((sbyte*)ptr35)[checked(j - 1)]; j = checked(j + -1))
											{
											}
											num58 = j;
											break;
										}
										num59 = num58;
									}
									else
									{
										num59 = 0;
									}
									num60 = num59;
									sbyte* ptr37 = (sbyte*)ptr29 + 4;
									sbyte* ptr38 = (sbyte*)ptr21 + 4;
									void* ptr39 = ptr19;
									void* ptr40 = ptr37;
									void* ptr41 = ptr38;
									void* ptr42 = ptr41;
									if (ptr41 < (byte*)ptr39 + -7)
									{
										long num61 = LZ4_read_ARCH_5.Invoke(ptr40) ^ LZ4_read_ARCH_5.Invoke(ptr41);
										if (num61 != 0L)
										{
											num62 = LZ4_NbCommonBytes_6.Invoke(num61);
											goto IL_1251;
										}
										ptr41 = (byte*)ptr41 + 8;
										ptr40 = (byte*)ptr40 + 8;
									}
									while (true)
									{
										if (ptr41 < (byte*)ptr39 + -7)
										{
											long num63 = LZ4_read_ARCH_5.Invoke(ptr40) ^ LZ4_read_ARCH_5.Invoke(ptr41);
											if (num63 == 0L)
											{
												ptr41 = (byte*)ptr41 + 8;
												ptr40 = (byte*)ptr40 + 8;
												continue;
											}
											num62 = (int)((long)((byte*)ptr41 + (uint)LZ4_NbCommonBytes_6.Invoke(num63)) - (long)ptr42);
											break;
										}
										if (ptr41 < (byte*)ptr39 + -3 && LZ4_read32_2.Invoke(ptr40) == LZ4_read32_2.Invoke(ptr41))
										{
											ptr41 = (byte*)ptr41 + 4;
											ptr40 = (byte*)ptr40 + 4;
										}
										if (ptr41 < (byte*)ptr39 + -1 && (ushort)LZ4_read16_3.Invoke(ptr40) == (ushort)LZ4_read16_3.Invoke(ptr41))
										{
											ptr41 = (byte*)ptr41 + 2;
											ptr40 = (byte*)ptr40 + 2;
										}
										if (ptr41 < ptr39 && (byte)(*(sbyte*)ptr40) == (byte)(*(sbyte*)ptr41))
										{
											ptr41 = (byte*)ptr41 + 1;
										}
										num62 = (int)((long)ptr41 - (long)ptr42);
										break;
									}
									goto IL_1251;
								}
							}
							else
							{
								ptr43 = (byte*)dictStart + (uint)(num49 - lowLimit);
								if ((uint)num49 <= (uint)(dictLimit - 4) && LZ4_read32_2.Invoke(ptr43) == num42)
								{
									ptr44 = (byte*)ptr21 + (uint)(dictLimit - num49);
									if (ptr44 > ptr19)
									{
										ptr44 = ptr19;
									}
									void* intPtr = ptr44;
									sbyte* ptr45 = (sbyte*)ptr43 + 4;
									sbyte* ptr46 = (sbyte*)ptr21 + 4;
									void* ptr47 = intPtr;
									void* ptr48 = ptr45;
									void* ptr49 = ptr46;
									void* ptr50 = ptr49;
									if (ptr49 < (byte*)ptr47 + -7)
									{
										long num64 = LZ4_read_ARCH_5.Invoke(ptr48) ^ LZ4_read_ARCH_5.Invoke(ptr49);
										if (num64 != 0L)
										{
											num65 = LZ4_NbCommonBytes_6.Invoke(num64);
											goto IL_149d;
										}
										ptr49 = (byte*)ptr49 + 8;
										ptr48 = (byte*)ptr48 + 8;
									}
									while (true)
									{
										if (ptr49 < (byte*)ptr47 + -7)
										{
											long num66 = LZ4_read_ARCH_5.Invoke(ptr48) ^ LZ4_read_ARCH_5.Invoke(ptr49);
											if (num66 == 0L)
											{
												ptr49 = (byte*)ptr49 + 8;
												ptr48 = (byte*)ptr48 + 8;
												continue;
											}
											num65 = (int)((long)((byte*)ptr49 + (uint)LZ4_NbCommonBytes_6.Invoke(num66)) - (long)ptr50);
											break;
										}
										if (ptr49 < (byte*)ptr47 + -3 && LZ4_read32_2.Invoke(ptr48) == LZ4_read32_2.Invoke(ptr49))
										{
											ptr49 = (byte*)ptr49 + 4;
											ptr48 = (byte*)ptr48 + 4;
										}
										if (ptr49 < (byte*)ptr47 + -1 && (ushort)LZ4_read16_3.Invoke(ptr48) == (ushort)LZ4_read16_3.Invoke(ptr49))
										{
											ptr49 = (byte*)ptr49 + 2;
											ptr48 = (byte*)ptr48 + 2;
										}
										if (ptr49 < ptr47 && (byte)(*(sbyte*)ptr48) == (byte)(*(sbyte*)ptr49))
										{
											ptr49 = (byte*)ptr49 + 1;
										}
										num65 = (int)((long)ptr49 - (long)ptr50);
										break;
									}
									goto IL_149d;
								}
							}
						}
						goto IL_1859;
						IL_166d:
						int num67;
						num50 += num67;
						goto IL_167e;
						IL_167e:
						int num76;
						if (num39 != 0)
						{
							void* ptr51 = ptr20;
							void* ptr52 = ptr43;
							void* ptr53 = ptr21;
							void* ptr54 = dictStart;
							void* ptr55 = ptr51;
							void* ptr56 = ptr52;
							void* ptr57 = ptr53;
							int k = 0;
							int num68 = (int)(((long)ptr55 - (long)ptr57 <= (long)ptr54 - (long)ptr56) ? ((long)ptr54 - (long)ptr56) : ((long)ptr55 - (long)ptr57));
							int num75;
							while (true)
							{
								checked
								{
									if (k - num68 > 3)
									{
										int num69 = unchecked(LZ4_read32_2.Invoke((byte*)ptr57 + k + -4) ^ LZ4_read32_2.Invoke((byte*)ptr56 + k + -4));
										if (num69 != 0)
										{
											int num70 = k;
											int num71 = num69;
											int num73;
											if (LZ4_isLittleEndian_4.Invoke() != 0)
											{
												int num72 = num71;
												if (num72 != 0)
												{
													num3 = 31 - llvm_ctlz_i32.Invoke(num72, parameter_1: true);
												}
												num73 = unchecked(31 - num3) >>> 3;
											}
											else
											{
												int num74 = num71;
												if (num74 != 0)
												{
													num4 = llvm_cttz_i32.Invoke(num74, parameter_1: true);
												}
												num73 = num4 >>> 3;
											}
											num75 = num70 - num73;
											break;
										}
										k -= 4;
										continue;
									}
								}
								for (; k > num68 && (byte)((sbyte*)ptr57)[checked(k - 1)] == (byte)((sbyte*)ptr56)[checked(k - 1)]; k = checked(k + -1))
								{
								}
								num75 = k;
								break;
							}
							num76 = num75;
						}
						else
						{
							num76 = 0;
						}
						int num77 = num76;
						num50 = checked(num50 - num77);
						if (num50 > num35)
						{
							num35 = num50;
							num45 = num36 - num49;
							targetLength = num77;
						}
						goto IL_1859;
						IL_149d:
						num50 = checked(num65 + 4);
						if ((byte*)ptr21 + num50 != ptr44 || ptr44 >= ptr19)
						{
							goto IL_167e;
						}
						void* ptr58 = prefixStart;
						sbyte* ptr59 = (sbyte*)ptr21 + num50;
						void* ptr60 = ptr19;
						void* ptr61 = ptr58;
						void* ptr62 = ptr59;
						void* ptr63 = ptr62;
						if (ptr62 < (byte*)ptr60 + -7)
						{
							long num78 = LZ4_read_ARCH_5.Invoke(ptr61) ^ LZ4_read_ARCH_5.Invoke(ptr62);
							if (num78 != 0L)
							{
								num67 = LZ4_NbCommonBytes_6.Invoke(num78);
								goto IL_166d;
							}
							ptr62 = (byte*)ptr62 + 8;
							ptr61 = (byte*)ptr61 + 8;
						}
						while (true)
						{
							if (ptr62 < (byte*)ptr60 + -7)
							{
								long num79 = LZ4_read_ARCH_5.Invoke(ptr61) ^ LZ4_read_ARCH_5.Invoke(ptr62);
								if (num79 == 0L)
								{
									ptr62 = (byte*)ptr62 + 8;
									ptr61 = (byte*)ptr61 + 8;
									continue;
								}
								num67 = (int)((long)((byte*)ptr62 + (uint)LZ4_NbCommonBytes_6.Invoke(num79)) - (long)ptr63);
								break;
							}
							if (ptr62 < (byte*)ptr60 + -3 && LZ4_read32_2.Invoke(ptr61) == LZ4_read32_2.Invoke(ptr62))
							{
								ptr62 = (byte*)ptr62 + 4;
								ptr61 = (byte*)ptr61 + 4;
							}
							if (ptr62 < (byte*)ptr60 + -1 && (ushort)LZ4_read16_3.Invoke(ptr61) == (ushort)LZ4_read16_3.Invoke(ptr62))
							{
								ptr62 = (byte*)ptr62 + 2;
								ptr61 = (byte*)ptr61 + 2;
							}
							if (ptr62 < ptr60 && (byte)(*(sbyte*)ptr61) == (byte)(*(sbyte*)ptr62))
							{
								ptr62 = (byte*)ptr62 + 1;
							}
							num67 = (int)((long)ptr62 - (long)ptr63);
							break;
						}
						goto IL_166d;
						IL_1859:
						if (num32 != 0 && num50 == num35 && (uint)(num49 + num35) <= (uint)num36)
						{
							int num80 = 1;
							int num81 = checked(num35 - 4 + 1);
							int num82 = 16;
							int num84;
							for (int l = 0; l < num81; l = checked(l + num84))
							{
								int num83 = (ushort)((short*)chainTable)[(ushort)(short)(num49 + l)];
								num84 = checked(num82++) >> 4;
								if ((uint)num83 > (uint)num80)
								{
									num80 = num83;
									num41 = l;
									num82 = 16;
								}
							}
							if ((uint)num80 > 1u)
							{
								if ((uint)num80 > (uint)num49)
								{
									break;
								}
								num49 -= num80;
								continue;
							}
						}
						int num85 = (ushort)((short*)chainTable)[(ushort)(short)num49];
						if (num33 != 0 && num85 == 1 && num41 == 0)
						{
							int num86 = num49 - 1;
							if (num43 == 0)
							{
								if ((num42 & 0xFFFF) == num42 >>> 16 && (num42 & 0xFF) == num42 >>> 24)
								{
									num43 = 2;
									num44 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr21 + 4, ptr19, num42) + 4L;
								}
								else
								{
									num43 = 1;
								}
							}
							if (num43 == 2 && (uint)num86 >= (uint)num38 && LZ4HC_protectDictEnd.Invoke(dictLimit, num86) != 0)
							{
								int num87 = (((uint)num86 < (uint)dictLimit) ? 1 : 0);
								void* ptr64 = ((num87 == 0) ? ((byte*)prefixStart + (uint)(num86 - dictLimit)) : ((byte*)dictStart + (uint)(num86 - lowLimit)));
								if (LZ4_read32_2.Invoke(ptr64) == num42)
								{
									void* ptr65 = ((num87 == 0) ? ptr19 : ptr24);
									long num88 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr64 + 4, ptr65, num42) + 4L;
									if (num87 != 0 && (byte*)ptr64 + num88 == ptr65)
									{
										num88 += (uint)LZ4HC_countPattern.Invoke(prefixStart, ptr19, LZ4HC_rotatePattern.Invoke(num88, num42));
									}
									long num89 = (uint)LZ4HC_reverseCountPattern.Invoke(ptr64, (num87 == 0) ? prefixStart : dictStart, num42);
									if (num87 == 0 && (byte*)ptr64 + -num89 == prefixStart && (uint)lowLimit < (uint)dictLimit)
									{
										num89 += (uint)LZ4HC_reverseCountPattern.Invoke(ptr24, dictStart, LZ4HC_rotatePattern.Invoke((uint)checked(-unchecked((int)num89)), num42));
									}
									num89 = (uint)(num86 - (((uint)(num86 - (int)num89) <= (uint)num38) ? num38 : (num86 - (int)num89)));
									long num90 = num89 + num88;
									if ((ulong)num90 >= (ulong)num44 && (ulong)num88 <= (ulong)num44)
									{
										int num91 = num86 + (int)num88 - (int)num44;
										num49 = ((LZ4HC_protectDictEnd.Invoke(dictLimit, num91) == 0) ? dictLimit : num91);
										continue;
									}
									int num92 = num86 - (int)num89;
									if (LZ4HC_protectDictEnd.Invoke(dictLimit, num92) == 0)
									{
										num49 = dictLimit;
										continue;
									}
									num49 = num92;
									if (num39 != 0)
									{
										continue;
									}
									long num93 = (((ulong)num90 >= (ulong)num44) ? num44 : num90);
									if ((ulong)num35 < (ulong)num93)
									{
										if ((ulong)((long)ptr21 - (long)prefixStart + (uint)dictLimit - (uint)num49) > 65535uL)
										{
											break;
										}
										num35 = (int)num93;
										num45 = num36 - num49;
									}
									int num94 = (ushort)((short*)chainTable)[(ushort)(short)num49];
									if ((uint)num94 > (uint)num49)
									{
										break;
									}
									num49 -= num94;
									continue;
								}
							}
						}
						num49 -= (ushort)((short*)chainTable)[(ushort)(short)(num49 + num41)];
						continue;
						IL_1251:
						num50 = checked(4 + num62 - num60);
						if (num50 > num35)
						{
							num35 = num50;
							num45 = num36 - num49;
							targetLength = num60;
						}
						goto IL_1859;
					}
					if (num31 == 1 && num40 > 0 && num37 != 0)
					{
						long num95 = (long)((LZ4HC_CCtx_internal*)dictCtx)->end - (long)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit;
						int num96 = ((int*)dictCtx)[(uint)LZ4HC_hashPtr.Invoke(ptr21)];
						num49 = num96 + num38 - (int)num95;
						if (num96 == 0)
						{
						}
						int num112;
						for (; (uint)(num36 - num49) <= 65535u; num112 = (ushort)((short*)(&((LZ4HC_CCtx_internal*)dictCtx)->chainTable))[(ushort)(short)num96], num96 -= num112, num49 -= num112)
						{
							int num97 = num40;
							num40 = checked(num97 + -1);
							if (num97 == 0)
							{
								break;
							}
							void* ptr66 = (byte*)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit) + (uint)num96;
							if (LZ4_read32_2.Invoke(ptr66) != num42)
							{
								continue;
							}
							void* ptr67 = (byte*)ptr21 + (num95 - (uint)num96);
							if (ptr67 > ptr19)
							{
								ptr67 = ptr19;
							}
							void* intPtr2 = ptr67;
							sbyte* ptr68 = (sbyte*)ptr66 + 4;
							sbyte* ptr69 = (sbyte*)ptr21 + 4;
							void* ptr70 = intPtr2;
							void* ptr71 = ptr68;
							void* ptr72 = ptr69;
							void* ptr73 = ptr72;
							int num99;
							if (ptr72 < (byte*)ptr70 + -7)
							{
								long num98 = LZ4_read_ARCH_5.Invoke(ptr71) ^ LZ4_read_ARCH_5.Invoke(ptr72);
								if (num98 != 0L)
								{
									num99 = LZ4_NbCommonBytes_6.Invoke(num98);
									goto IL_1fd2;
								}
								ptr72 = (byte*)ptr72 + 8;
								ptr71 = (byte*)ptr71 + 8;
							}
							while (true)
							{
								if (ptr72 < (byte*)ptr70 + -7)
								{
									long num100 = LZ4_read_ARCH_5.Invoke(ptr71) ^ LZ4_read_ARCH_5.Invoke(ptr72);
									if (num100 == 0L)
									{
										ptr72 = (byte*)ptr72 + 8;
										ptr71 = (byte*)ptr71 + 8;
										continue;
									}
									num99 = (int)((long)((byte*)ptr72 + (uint)LZ4_NbCommonBytes_6.Invoke(num100)) - (long)ptr73);
									break;
								}
								if (ptr72 < (byte*)ptr70 + -3 && LZ4_read32_2.Invoke(ptr71) == LZ4_read32_2.Invoke(ptr72))
								{
									ptr72 = (byte*)ptr72 + 4;
									ptr71 = (byte*)ptr71 + 4;
								}
								if (ptr72 < (byte*)ptr70 + -1 && (ushort)LZ4_read16_3.Invoke(ptr71) == (ushort)LZ4_read16_3.Invoke(ptr72))
								{
									ptr72 = (byte*)ptr72 + 2;
									ptr71 = (byte*)ptr71 + 2;
								}
								if (ptr72 < ptr70 && (byte)(*(sbyte*)ptr71) == (byte)(*(sbyte*)ptr72))
								{
									ptr72 = (byte*)ptr72 + 1;
								}
								num99 = (int)((long)ptr72 - (long)ptr73);
								break;
							}
							goto IL_1fd2;
							IL_1fd2:
							int num101 = checked(num99 + 4);
							int num110;
							if (num39 != 0)
							{
								void* prefixStart3 = ((LZ4HC_CCtx_internal*)dictCtx)->prefixStart;
								void* ptr74 = ptr20;
								void* ptr75 = ptr66;
								void* ptr76 = ptr21;
								void* ptr77 = prefixStart3;
								void* ptr78 = ptr74;
								void* ptr79 = ptr75;
								void* ptr80 = ptr76;
								int m = 0;
								int num102 = (int)(((long)ptr78 - (long)ptr80 <= (long)ptr77 - (long)ptr79) ? ((long)ptr77 - (long)ptr79) : ((long)ptr78 - (long)ptr80));
								int num109;
								while (true)
								{
									checked
									{
										if (m - num102 > 3)
										{
											int num103 = unchecked(LZ4_read32_2.Invoke((byte*)ptr80 + m + -4) ^ LZ4_read32_2.Invoke((byte*)ptr79 + m + -4));
											if (num103 != 0)
											{
												int num104 = m;
												int num105 = num103;
												int num107;
												if (LZ4_isLittleEndian_4.Invoke() != 0)
												{
													int num106 = num105;
													if (num106 != 0)
													{
														num = 31 - llvm_ctlz_i32.Invoke(num106, parameter_1: true);
													}
													num107 = unchecked(31 - num) >>> 3;
												}
												else
												{
													int num108 = num105;
													if (num108 != 0)
													{
														num2 = llvm_cttz_i32.Invoke(num108, parameter_1: true);
													}
													num107 = num2 >>> 3;
												}
												num109 = num104 - num107;
												break;
											}
											m -= 4;
											continue;
										}
									}
									for (; m > num102 && (byte)((sbyte*)ptr80)[checked(m - 1)] == (byte)((sbyte*)ptr79)[checked(m - 1)]; m = checked(m + -1))
									{
									}
									num109 = m;
									break;
								}
								num110 = num109;
							}
							else
							{
								num110 = 0;
							}
							int num111 = num110;
							num101 = checked(num101 - num111);
							if (num101 > num35)
							{
								num35 = num101;
								num45 = num36 - num49;
								targetLength = num111;
							}
						}
					}
					lZ4HC_match_t2.nbSearches = num35;
					*(int*)(&lZ4HC_match_t2) = num45;
					lZ4HC_match_t2.targetLength = targetLength;
					if (lZ4HC_match_t2.nbSearches <= num26)
					{
						llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t7, &lZ4HC_match_t, 12L, isVolatile: false);
					}
					else
					{
						if (num23 != 0 && ((lZ4HC_match_t2.nbSearches > 18) & (lZ4HC_match_t2.nbSearches <= 36)))
						{
							lZ4HC_match_t2.nbSearches = 18;
						}
						llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t7, &lZ4HC_match_t2, 12L, isVolatile: false);
					}
					if (lZ4HC_match_t7.nbSearches == 0)
					{
						ptr = (byte*)ptr + 1;
						continue;
					}
					void* ptr81;
					int num124;
					int num125;
					if ((ulong)lZ4HC_match_t7.nbSearches > (ulong)num19)
					{
						int nbSearches2 = lZ4HC_match_t7.nbSearches;
						ptr81 = ptr3;
						void* intPtr3 = ptr8;
						int num113 = limit;
						int strat = lZ4HC_match_t7.strat;
						int num114 = nbSearches2;
						void* ptr82 = intPtr3;
						int num115 = num113;
						int num116 = strat;
						int num117 = num114;
						void* ptr83 = &ptr2;
						void* ptr84 = &ptr3;
						void* ptr85 = &ptr;
						void* ptr86 = (void*)(*(IntPtr*)ptr84)++;
						long num118 = (long)(nuint)(*(nint*)ptr85) - (long)(nuint)(*(nint*)ptr83);
						int num119;
						if (num115 != 0 && (nuint)((nint)(*(IntPtr*)ptr84) + (nint)((ulong)num118 / 255uL) + (nint)num118 + 8) > (nuint)ptr82)
						{
							num119 = 1;
						}
						else
						{
							if ((ulong)num118 >= 15uL)
							{
								long num120 = num118 - 15L;
								*(sbyte*)ptr86 = -16;
								while ((ulong)num120 >= 255uL)
								{
									*(sbyte*)(*(IntPtr*)ptr84)++ = -1;
									num120 -= 255L;
								}
								*(sbyte*)(*(IntPtr*)ptr84)++ = (sbyte)num120;
							}
							else
							{
								*(sbyte*)ptr86 = (sbyte)(num118 << 4);
							}
							nint num121 = (nint)(*(IntPtr*)ptr84) + (nint)num118;
							void* ptr87 = *(void**)ptr83;
							void* ptr88 = *(void**)ptr84;
							void* ptr89 = (void*)num121;
							void* ptr90 = ptr87;
							void* ptr91 = ptr88;
							void* ptr92 = ptr90;
							void* ptr93 = ptr89;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr91, ptr92, 8L, isVolatile: false);
								ptr91 = (byte*)ptr91 + 8;
								ptr92 = (byte*)ptr92 + 8;
							}
							while (ptr91 < ptr93);
							*(IntPtr*)ptr84 += (nint)num118;
							LZ4_writeLE16_7.Invoke(*(void**)ptr84, (short)num116);
							*(IntPtr*)ptr84 += (nint)2;
							long num122 = num117 - 4L;
							if (num115 != 0 && (nuint)((nint)(*(IntPtr*)ptr84) + (nint)((ulong)num122 / 255uL) + 6) > (nuint)ptr82)
							{
								num119 = 1;
							}
							else
							{
								if ((ulong)num122 >= 15uL)
								{
									void* ptr94 = ptr86;
									*(sbyte*)ptr94 = (sbyte)((byte)(*(sbyte*)ptr94) + 15);
									num122 -= 15L;
									while ((ulong)num122 >= 510uL)
									{
										*(sbyte*)(*(IntPtr*)ptr84)++ = -1;
										*(sbyte*)(*(IntPtr*)ptr84)++ = -1;
										num122 -= 510L;
									}
									if ((ulong)num122 >= 255uL)
									{
										num122 -= 255L;
										*(sbyte*)(*(IntPtr*)ptr84)++ = -1;
									}
									*(sbyte*)(*(IntPtr*)ptr84)++ = (sbyte)num122;
								}
								else
								{
									int num123 = (byte)(sbyte)num122;
									void* ptr95 = ptr86;
									*(sbyte*)ptr95 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr95)) + num123);
								}
								*(IntPtr*)ptr85 += (nint)num117;
								*(IntPtr*)ptr83 = *(IntPtr*)ptr85;
								num119 = 0;
							}
						}
						if (num119 == 0)
						{
							continue;
						}
						num124 = nbSearches2;
						num125 = lZ4HC_match_t7.strat;
						goto IL_7350;
					}
					int num136;
					int num366;
					int mlen;
					int off;
					checked
					{
						for (int n = 0; n < 4; n++)
						{
							int num126 = num20 + n;
							int num127 = num126;
							if (num126 >= 15)
							{
								num127 += 1 + unchecked(checked(num126 - 15) / 255);
							}
							int price = num127;
							unchecked
							{
								((LZ4HC_optimal_t*)ptr4)[n].mlen = 1;
								((LZ4HC_optimal_t*)ptr4)[n].off = 0;
								((LZ4HC_optimal_t*)ptr4)[n].litlen = checked(num20 + n);
								((LZ4HC_optimal_t*)ptr4)[n].price = price;
							}
						}
						int nbSearches3 = lZ4HC_match_t7.nbSearches;
						int strat2 = lZ4HC_match_t7.strat;
						for (int num128 = 4; num128 <= nbSearches3; num128++)
						{
							int num129 = num128;
							int num130 = num20;
							int num131 = num129;
							int num132 = num130;
							int num133 = 3;
							int num134 = num132;
							int num135 = num134;
							if (num134 >= 15)
							{
								num135 += 1 + unchecked(checked(num134 - 15) / 255);
							}
							num133 += num135;
							if (num131 >= 19)
							{
								num133 += 1 + unchecked(checked(num131 - 19) / 255);
							}
							int price2 = num133;
							unchecked
							{
								((LZ4HC_optimal_t*)ptr4)[num128].mlen = num128;
								((LZ4HC_optimal_t*)ptr4)[num128].off = strat2;
								((LZ4HC_optimal_t*)ptr4)[num128].litlen = num20;
								((LZ4HC_optimal_t*)ptr4)[num128].price = price2;
							}
						}
						num136 = lZ4HC_match_t7.nbSearches;
						for (int num137 = 1; num137 <= 3; num137++)
						{
							unchecked((LZ4HC_optimal_t*)ptr4)[num136 + num137].mlen = 1;
							unchecked((LZ4HC_optimal_t*)ptr4)[num136 + num137].off = 0;
							unchecked((LZ4HC_optimal_t*)ptr4)[num136 + num137].litlen = num137;
							int price3 = unchecked((LZ4HC_optimal_t*)ptr4)[num136].price;
							int num138 = num137;
							int num139 = num138;
							if (num138 >= 15)
							{
								num139 += 1 + unchecked(checked(num138 - 15) / 255);
							}
							int price4 = price3 + num139;
							unchecked((LZ4HC_optimal_t*)ptr4)[num136 + num137].price = price4;
						}
						int num140 = 1;
						int num336;
						int num337;
						while (true)
						{
							unchecked
							{
								if (num140 < num136)
								{
									void* ptr96 = (byte*)ptr + num140;
									if (ptr96 <= ptr6)
									{
										if (fullUpdate != 0)
										{
											if (((LZ4HC_optimal_t*)ptr4)[checked(num140 + 1)].price <= ((LZ4HC_optimal_t*)ptr4)[num140].price && ((LZ4HC_optimal_t*)ptr4)[checked(num140 + 4)].price < checked(unchecked((LZ4HC_optimal_t*)ptr4)[num140].price + 3))
											{
												goto IL_6a50;
											}
										}
										else if (((LZ4HC_optimal_t*)ptr4)[checked(num140 + 1)].price <= ((LZ4HC_optimal_t*)ptr4)[num140].price)
										{
											goto IL_6a50;
										}
										if (fullUpdate != 0)
										{
											int num141 = dict;
											int num142 = nbSearches;
											void* ptr97 = ptr7;
											void* ptr98 = ptr96;
											void* ptr99 = ctx;
											llvm_experimental_noalias_scope_decl.Invoke(null);
											int num143 = favorDecSpeed;
											int num144 = num141;
											int num145 = num142;
											int num146 = 3;
											void* ptr100 = ptr97;
											void* ptr101 = ptr98;
											void* ptr102 = ptr99;
											llvm_memset_p0_i64.Invoke(&lZ4HC_match_t3, 0, 12L, isVolatile: false);
											int num147 = num144;
											int num148 = num145;
											int num149 = num146;
											void* ptr103 = ptr100;
											void* ptr104 = ptr101;
											void* ptr105 = ptr101;
											void* ptr106 = ptr102;
											llvm_experimental_noalias_scope_decl.Invoke(null);
											int num150 = num143;
											int num151 = num147;
											int num152 = 1;
											int num153 = 1;
											int num154 = num148;
											int num155 = num149;
											void* ptr107 = ptr103;
											void* ptr108 = ptr104;
											void* ptr109 = ptr105;
											void* ptr110 = ptr106;
											void* chainTable3 = &((LZ4HC_CCtx_internal*)ptr110)->chainTable;
											void* ptr111 = ptr110;
											void* dictCtx2 = ((LZ4HC_CCtx_internal*)ptr110)->dictCtx;
											void* prefixStart4 = ((LZ4HC_CCtx_internal*)ptr110)->prefixStart;
											int dictLimit3 = ((LZ4HC_CCtx_internal*)ptr110)->dictLimit;
											int num156 = (int)((long)ptr109 - (long)prefixStart4) + dictLimit3;
											int num157 = (((uint)(((LZ4HC_CCtx_internal*)ptr110)->lowLimit + 65536) > (uint)num156) ? 1 : 0);
											int num158 = ((num157 == 0) ? (num156 - 65535) : ((LZ4HC_CCtx_internal*)ptr110)->lowLimit);
											void* dictStart2 = ((LZ4HC_CCtx_internal*)ptr110)->dictStart;
											int lowLimit2 = ((LZ4HC_CCtx_internal*)ptr110)->lowLimit;
											void* ptr112 = (byte*)dictStart2 + (uint)dictLimit3 + (0L - (long)(uint)lowLimit2);
											int num159 = (int)((long)ptr109 - (long)ptr108);
											int num160 = num154;
											int num161 = 0;
											int num162 = LZ4_read32_2.Invoke(ptr109);
											int num163 = 0;
											long num164 = 0L;
											int num165 = 0;
											int targetLength2 = 0;
											void* ptr113 = ptr110;
											void* ptr114 = ptr109;
											void* ptr115 = ptr113;
											void* chainTable4 = &((LZ4HC_CCtx_internal*)ptr115)->chainTable;
											void* ptr116 = ptr115;
											void* prefixStart5 = ((LZ4HC_CCtx_internal*)ptr115)->prefixStart;
											int dictLimit4 = ((LZ4HC_CCtx_internal*)ptr115)->dictLimit;
											int num166 = (int)((long)ptr114 - (long)prefixStart5) + dictLimit4;
											for (int num167 = ((LZ4HC_CCtx_internal*)ptr115)->nextToUpdate; (uint)num167 < (uint)num166; num167++)
											{
												int num168 = LZ4HC_hashPtr.Invoke((byte*)prefixStart5 + (uint)num167 + (0L - (long)(uint)dictLimit4));
												long num169 = (uint)(num167 - ((int*)ptr116)[(uint)num168]);
												if ((ulong)num169 > 65535uL)
												{
													num169 = 65535L;
												}
												((short*)chainTable4)[(ushort)(short)num167] = (short)num169;
												((int*)ptr116)[(uint)num168] = num167;
											}
											((LZ4HC_CCtx_internal*)ptr115)->nextToUpdate = num166;
											int num170 = ((int*)ptr111)[(uint)LZ4HC_hashPtr.Invoke(ptr109)];
											while ((uint)num170 >= (uint)num158 && num160 > 0)
											{
												int num171 = 0;
												num160 = checked(num160 + -1);
												int num182;
												int num184;
												void* ptr131;
												void* ptr132;
												int num187;
												if (num150 == 0 || (uint)(num156 - num170) >= 8u)
												{
													if ((uint)num170 >= (uint)dictLimit3)
													{
														void* ptr117 = (byte*)prefixStart4 + (uint)(num170 - dictLimit3);
														if ((ushort)LZ4_read16_3.Invoke((byte*)ptr108 + num155 + -1) == (ushort)LZ4_read16_3.Invoke((byte*)ptr117 + -num159 + num155 + -1) && LZ4_read32_2.Invoke(ptr117) == num162)
														{
															int num181;
															if (num159 != 0)
															{
																void* ptr118 = ptr108;
																void* ptr119 = ptr117;
																void* ptr120 = ptr109;
																void* ptr121 = prefixStart4;
																void* ptr122 = ptr118;
																void* ptr123 = ptr119;
																void* ptr124 = ptr120;
																int num172 = 0;
																int num173 = (int)(((long)ptr122 - (long)ptr124 <= (long)ptr121 - (long)ptr123) ? ((long)ptr121 - (long)ptr123) : ((long)ptr122 - (long)ptr124));
																int num180;
																while (true)
																{
																	checked
																	{
																		if (num172 - num173 > 3)
																		{
																			int num174 = unchecked(LZ4_read32_2.Invoke((byte*)ptr124 + num172 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr123 + num172 + -4));
																			if (num174 != 0)
																			{
																				int num175 = num172;
																				int num176 = num174;
																				int num178;
																				if (LZ4_isLittleEndian_4.Invoke() != 0)
																				{
																					int num177 = num176;
																					if (num177 != 0)
																					{
																						num11 = 31 - llvm_ctlz_i32.Invoke(num177, parameter_1: true);
																					}
																					num178 = unchecked(31 - num11) >>> 3;
																				}
																				else
																				{
																					int num179 = num176;
																					if (num179 != 0)
																					{
																						num12 = llvm_cttz_i32.Invoke(num179, parameter_1: true);
																					}
																					num178 = num12 >>> 3;
																				}
																				num180 = num175 - num178;
																				break;
																			}
																			num172 -= 4;
																			continue;
																		}
																	}
																	for (; num172 > num173 && (byte)((sbyte*)ptr124)[checked(num172 - 1)] == (byte)((sbyte*)ptr123)[checked(num172 - 1)]; num172 = checked(num172 + -1))
																	{
																	}
																	num180 = num172;
																	break;
																}
																num181 = num180;
															}
															else
															{
																num181 = 0;
															}
															num182 = num181;
															sbyte* ptr125 = (sbyte*)ptr117 + 4;
															sbyte* ptr126 = (sbyte*)ptr109 + 4;
															void* ptr127 = ptr107;
															void* ptr128 = ptr125;
															void* ptr129 = ptr126;
															void* ptr130 = ptr129;
															if (ptr129 < (byte*)ptr127 + -7)
															{
																long num183 = LZ4_read_ARCH_5.Invoke(ptr128) ^ LZ4_read_ARCH_5.Invoke(ptr129);
																if (num183 != 0L)
																{
																	num184 = LZ4_NbCommonBytes_6.Invoke(num183);
																	goto IL_338b;
																}
																ptr129 = (byte*)ptr129 + 8;
																ptr128 = (byte*)ptr128 + 8;
															}
															while (true)
															{
																if (ptr129 < (byte*)ptr127 + -7)
																{
																	long num185 = LZ4_read_ARCH_5.Invoke(ptr128) ^ LZ4_read_ARCH_5.Invoke(ptr129);
																	if (num185 == 0L)
																	{
																		ptr129 = (byte*)ptr129 + 8;
																		ptr128 = (byte*)ptr128 + 8;
																		continue;
																	}
																	num184 = (int)((long)((byte*)ptr129 + (uint)LZ4_NbCommonBytes_6.Invoke(num185)) - (long)ptr130);
																	break;
																}
																if (ptr129 < (byte*)ptr127 + -3 && LZ4_read32_2.Invoke(ptr128) == LZ4_read32_2.Invoke(ptr129))
																{
																	ptr129 = (byte*)ptr129 + 4;
																	ptr128 = (byte*)ptr128 + 4;
																}
																if (ptr129 < (byte*)ptr127 + -1 && (ushort)LZ4_read16_3.Invoke(ptr128) == (ushort)LZ4_read16_3.Invoke(ptr129))
																{
																	ptr129 = (byte*)ptr129 + 2;
																	ptr128 = (byte*)ptr128 + 2;
																}
																if (ptr129 < ptr127 && (byte)(*(sbyte*)ptr128) == (byte)(*(sbyte*)ptr129))
																{
																	ptr129 = (byte*)ptr129 + 1;
																}
																num184 = (int)((long)ptr129 - (long)ptr130);
																break;
															}
															goto IL_338b;
														}
													}
													else
													{
														ptr131 = (byte*)dictStart2 + (uint)(num170 - lowLimit2);
														if ((uint)num170 <= (uint)(dictLimit3 - 4) && LZ4_read32_2.Invoke(ptr131) == num162)
														{
															ptr132 = (byte*)ptr109 + (uint)(dictLimit3 - num170);
															if (ptr132 > ptr107)
															{
																ptr132 = ptr107;
															}
															void* intPtr4 = ptr132;
															sbyte* ptr133 = (sbyte*)ptr131 + 4;
															sbyte* ptr134 = (sbyte*)ptr109 + 4;
															void* ptr135 = intPtr4;
															void* ptr136 = ptr133;
															void* ptr137 = ptr134;
															void* ptr138 = ptr137;
															if (ptr137 < (byte*)ptr135 + -7)
															{
																long num186 = LZ4_read_ARCH_5.Invoke(ptr136) ^ LZ4_read_ARCH_5.Invoke(ptr137);
																if (num186 != 0L)
																{
																	num187 = LZ4_NbCommonBytes_6.Invoke(num186);
																	goto IL_360d;
																}
																ptr137 = (byte*)ptr137 + 8;
																ptr136 = (byte*)ptr136 + 8;
															}
															while (true)
															{
																if (ptr137 < (byte*)ptr135 + -7)
																{
																	long num188 = LZ4_read_ARCH_5.Invoke(ptr136) ^ LZ4_read_ARCH_5.Invoke(ptr137);
																	if (num188 == 0L)
																	{
																		ptr137 = (byte*)ptr137 + 8;
																		ptr136 = (byte*)ptr136 + 8;
																		continue;
																	}
																	num187 = (int)((long)((byte*)ptr137 + (uint)LZ4_NbCommonBytes_6.Invoke(num188)) - (long)ptr138);
																	break;
																}
																if (ptr137 < (byte*)ptr135 + -3 && LZ4_read32_2.Invoke(ptr136) == LZ4_read32_2.Invoke(ptr137))
																{
																	ptr137 = (byte*)ptr137 + 4;
																	ptr136 = (byte*)ptr136 + 4;
																}
																if (ptr137 < (byte*)ptr135 + -1 && (ushort)LZ4_read16_3.Invoke(ptr136) == (ushort)LZ4_read16_3.Invoke(ptr137))
																{
																	ptr137 = (byte*)ptr137 + 2;
																	ptr136 = (byte*)ptr136 + 2;
																}
																if (ptr137 < ptr135 && (byte)(*(sbyte*)ptr136) == (byte)(*(sbyte*)ptr137))
																{
																	ptr137 = (byte*)ptr137 + 1;
																}
																num187 = (int)((long)ptr137 - (long)ptr138);
																break;
															}
															goto IL_360d;
														}
													}
												}
												goto IL_39f5;
												IL_37e9:
												int num189;
												num171 += num189;
												goto IL_37fe;
												IL_37fe:
												int num199;
												if (num159 != 0)
												{
													void* ptr139 = ptr108;
													void* ptr140 = ptr131;
													void* ptr141 = ptr109;
													void* ptr142 = dictStart2;
													void* ptr143 = ptr139;
													void* ptr144 = ptr140;
													void* ptr145 = ptr141;
													int num190 = 0;
													int num191 = (int)(((long)ptr143 - (long)ptr145 <= (long)ptr142 - (long)ptr144) ? ((long)ptr142 - (long)ptr144) : ((long)ptr143 - (long)ptr145));
													int num198;
													while (true)
													{
														checked
														{
															if (num190 - num191 > 3)
															{
																int num192 = unchecked(LZ4_read32_2.Invoke((byte*)ptr145 + num190 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr144 + num190 + -4));
																if (num192 != 0)
																{
																	int num193 = num190;
																	int num194 = num192;
																	int num196;
																	if (LZ4_isLittleEndian_4.Invoke() != 0)
																	{
																		int num195 = num194;
																		if (num195 != 0)
																		{
																			num9 = 31 - llvm_ctlz_i32.Invoke(num195, parameter_1: true);
																		}
																		num196 = unchecked(31 - num9) >>> 3;
																	}
																	else
																	{
																		int num197 = num194;
																		if (num197 != 0)
																		{
																			num10 = llvm_cttz_i32.Invoke(num197, parameter_1: true);
																		}
																		num196 = num10 >>> 3;
																	}
																	num198 = num193 - num196;
																	break;
																}
																num190 -= 4;
																continue;
															}
														}
														for (; num190 > num191 && (byte)((sbyte*)ptr145)[checked(num190 - 1)] == (byte)((sbyte*)ptr144)[checked(num190 - 1)]; num190 = checked(num190 + -1))
														{
														}
														num198 = num190;
														break;
													}
													num199 = num198;
												}
												else
												{
													num199 = 0;
												}
												int num200 = num199;
												num171 = checked(num171 - num200);
												if (num171 > num155)
												{
													num155 = num171;
													num165 = num156 - num170;
													targetLength2 = num200;
												}
												goto IL_39f5;
												IL_360d:
												num171 = checked(num187 + 4);
												if ((byte*)ptr109 + num171 != ptr132 || ptr132 >= ptr107)
												{
													goto IL_37fe;
												}
												void* ptr146 = prefixStart4;
												sbyte* ptr147 = (sbyte*)ptr109 + num171;
												void* ptr148 = ptr107;
												void* ptr149 = ptr146;
												void* ptr150 = ptr147;
												void* ptr151 = ptr150;
												if (ptr150 < (byte*)ptr148 + -7)
												{
													long num201 = LZ4_read_ARCH_5.Invoke(ptr149) ^ LZ4_read_ARCH_5.Invoke(ptr150);
													if (num201 != 0L)
													{
														num189 = LZ4_NbCommonBytes_6.Invoke(num201);
														goto IL_37e9;
													}
													ptr150 = (byte*)ptr150 + 8;
													ptr149 = (byte*)ptr149 + 8;
												}
												while (true)
												{
													if (ptr150 < (byte*)ptr148 + -7)
													{
														long num202 = LZ4_read_ARCH_5.Invoke(ptr149) ^ LZ4_read_ARCH_5.Invoke(ptr150);
														if (num202 == 0L)
														{
															ptr150 = (byte*)ptr150 + 8;
															ptr149 = (byte*)ptr149 + 8;
															continue;
														}
														num189 = (int)((long)((byte*)ptr150 + (uint)LZ4_NbCommonBytes_6.Invoke(num202)) - (long)ptr151);
														break;
													}
													if (ptr150 < (byte*)ptr148 + -3 && LZ4_read32_2.Invoke(ptr149) == LZ4_read32_2.Invoke(ptr150))
													{
														ptr150 = (byte*)ptr150 + 4;
														ptr149 = (byte*)ptr149 + 4;
													}
													if (ptr150 < (byte*)ptr148 + -1 && (ushort)LZ4_read16_3.Invoke(ptr149) == (ushort)LZ4_read16_3.Invoke(ptr150))
													{
														ptr150 = (byte*)ptr150 + 2;
														ptr149 = (byte*)ptr149 + 2;
													}
													if (ptr150 < ptr148 && (byte)(*(sbyte*)ptr149) == (byte)(*(sbyte*)ptr150))
													{
														ptr150 = (byte*)ptr150 + 1;
													}
													num189 = (int)((long)ptr150 - (long)ptr151);
													break;
												}
												goto IL_37e9;
												IL_39f5:
												if (num152 != 0 && num171 == num155 && (uint)(num170 + num155) <= (uint)num156)
												{
													int num203 = 1;
													int num204 = checked(num155 - 4 + 1);
													int num205 = 16;
													int num208;
													for (int num206 = 0; num206 < num204; num206 = checked(num206 + num208))
													{
														int num207 = (ushort)((short*)chainTable3)[(ushort)(short)(num170 + num206)];
														num208 = checked(num205++) >> 4;
														if ((uint)num207 > (uint)num203)
														{
															num203 = num207;
															num161 = num206;
															num205 = 16;
														}
													}
													if ((uint)num203 > 1u)
													{
														if ((uint)num203 > (uint)num170)
														{
															break;
														}
														num170 -= num203;
														continue;
													}
												}
												int num209 = (ushort)((short*)chainTable3)[(ushort)(short)num170];
												if (num153 != 0 && num209 == 1 && num161 == 0)
												{
													int num210 = num170 - 1;
													if (num163 == 0)
													{
														if ((num162 & 0xFFFF) == num162 >>> 16 && (num162 & 0xFF) == num162 >>> 24)
														{
															num163 = 2;
															num164 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr109 + 4, ptr107, num162) + 4L;
														}
														else
														{
															num163 = 1;
														}
													}
													if (num163 == 2 && (uint)num210 >= (uint)num158 && LZ4HC_protectDictEnd.Invoke(dictLimit3, num210) != 0)
													{
														int num211 = (((uint)num210 < (uint)dictLimit3) ? 1 : 0);
														void* ptr152 = ((num211 == 0) ? ((byte*)prefixStart4 + (uint)(num210 - dictLimit3)) : ((byte*)dictStart2 + (uint)(num210 - lowLimit2)));
														if (LZ4_read32_2.Invoke(ptr152) == num162)
														{
															void* ptr153 = ((num211 == 0) ? ptr107 : ptr112);
															long num212 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr152 + 4, ptr153, num162) + 4L;
															if (num211 != 0 && (byte*)ptr152 + num212 == ptr153)
															{
																num212 += (uint)LZ4HC_countPattern.Invoke(prefixStart4, ptr107, LZ4HC_rotatePattern.Invoke(num212, num162));
															}
															long num213 = (uint)LZ4HC_reverseCountPattern.Invoke(ptr152, (num211 == 0) ? prefixStart4 : dictStart2, num162);
															if (num211 == 0 && (byte*)ptr152 + -num213 == prefixStart4 && (uint)lowLimit2 < (uint)dictLimit3)
															{
																num213 += (uint)LZ4HC_reverseCountPattern.Invoke(ptr112, dictStart2, LZ4HC_rotatePattern.Invoke((uint)checked(-unchecked((int)num213)), num162));
															}
															num213 = (uint)(num210 - (((uint)(num210 - (int)num213) <= (uint)num158) ? num158 : (num210 - (int)num213)));
															long num214 = num213 + num212;
															if ((ulong)num214 >= (ulong)num164 && (ulong)num212 <= (ulong)num164)
															{
																int num215 = num210 + (int)num212 - (int)num164;
																num170 = ((LZ4HC_protectDictEnd.Invoke(dictLimit3, num215) == 0) ? dictLimit3 : num215);
																continue;
															}
															int num216 = num210 - (int)num213;
															if (LZ4HC_protectDictEnd.Invoke(dictLimit3, num216) == 0)
															{
																num170 = dictLimit3;
																continue;
															}
															num170 = num216;
															if (num159 != 0)
															{
																continue;
															}
															long num217 = (((ulong)num214 >= (ulong)num164) ? num164 : num214);
															if ((ulong)num155 < (ulong)num217)
															{
																if ((ulong)((long)ptr109 - (long)prefixStart4 + (uint)dictLimit3 - (uint)num170) > 65535uL)
																{
																	break;
																}
																num155 = (int)num217;
																num165 = num156 - num170;
															}
															int num218 = (ushort)((short*)chainTable3)[(ushort)(short)num170];
															if ((uint)num218 > (uint)num170)
															{
																break;
															}
															num170 -= num218;
															continue;
														}
													}
												}
												num170 -= (ushort)((short*)chainTable3)[(ushort)(short)(num170 + num161)];
												continue;
												IL_338b:
												num171 = checked(4 + num184 - num182);
												if (num171 > num155)
												{
													num155 = num171;
													num165 = num156 - num170;
													targetLength2 = num182;
												}
												goto IL_39f5;
											}
											if (num151 == 1 && num160 > 0 && num157 != 0)
											{
												long num219 = (long)((LZ4HC_CCtx_internal*)dictCtx2)->end - (long)((LZ4HC_CCtx_internal*)dictCtx2)->prefixStart + (uint)((LZ4HC_CCtx_internal*)dictCtx2)->dictLimit;
												int num220 = ((int*)dictCtx2)[(uint)LZ4HC_hashPtr.Invoke(ptr109)];
												num170 = num220 + num158 - (int)num219;
												if (num220 == 0)
												{
												}
												int num237;
												for (; (uint)(num156 - num170) <= 65535u; num237 = (ushort)((short*)(&((LZ4HC_CCtx_internal*)dictCtx2)->chainTable))[(ushort)(short)num220], num220 -= num237, num170 -= num237)
												{
													int num221 = num160;
													num160 = checked(num221 + -1);
													if (num221 == 0)
													{
														break;
													}
													void* ptr154 = (byte*)((LZ4HC_CCtx_internal*)dictCtx2)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx2)->dictLimit) + (uint)num220;
													if (LZ4_read32_2.Invoke(ptr154) != num162)
													{
														continue;
													}
													void* ptr155 = (byte*)ptr109 + (num219 - (uint)num220);
													if (ptr155 > ptr107)
													{
														ptr155 = ptr107;
													}
													void* intPtr5 = ptr155;
													sbyte* ptr156 = (sbyte*)ptr154 + 4;
													sbyte* ptr157 = (sbyte*)ptr109 + 4;
													void* ptr158 = intPtr5;
													void* ptr159 = ptr156;
													void* ptr160 = ptr157;
													void* ptr161 = ptr160;
													int num223;
													if (ptr160 < (byte*)ptr158 + -7)
													{
														long num222 = LZ4_read_ARCH_5.Invoke(ptr159) ^ LZ4_read_ARCH_5.Invoke(ptr160);
														if (num222 != 0L)
														{
															num223 = LZ4_NbCommonBytes_6.Invoke(num222);
															goto IL_4305;
														}
														ptr160 = (byte*)ptr160 + 8;
														ptr159 = (byte*)ptr159 + 8;
													}
													while (true)
													{
														if (ptr160 < (byte*)ptr158 + -7)
														{
															long num224 = LZ4_read_ARCH_5.Invoke(ptr159) ^ LZ4_read_ARCH_5.Invoke(ptr160);
															if (num224 == 0L)
															{
																ptr160 = (byte*)ptr160 + 8;
																ptr159 = (byte*)ptr159 + 8;
																continue;
															}
															num223 = (int)((long)((byte*)ptr160 + (uint)LZ4_NbCommonBytes_6.Invoke(num224)) - (long)ptr161);
															break;
														}
														if (ptr160 < (byte*)ptr158 + -3 && LZ4_read32_2.Invoke(ptr159) == LZ4_read32_2.Invoke(ptr160))
														{
															ptr160 = (byte*)ptr160 + 4;
															ptr159 = (byte*)ptr159 + 4;
														}
														if (ptr160 < (byte*)ptr158 + -1 && (ushort)LZ4_read16_3.Invoke(ptr159) == (ushort)LZ4_read16_3.Invoke(ptr160))
														{
															ptr160 = (byte*)ptr160 + 2;
															ptr159 = (byte*)ptr159 + 2;
														}
														if (ptr160 < ptr158 && (byte)(*(sbyte*)ptr159) == (byte)(*(sbyte*)ptr160))
														{
															ptr160 = (byte*)ptr160 + 1;
														}
														num223 = (int)((long)ptr160 - (long)ptr161);
														break;
													}
													goto IL_4305;
													IL_4305:
													int num225 = checked(num223 + 4);
													int num235;
													if (num159 != 0)
													{
														void* prefixStart6 = ((LZ4HC_CCtx_internal*)dictCtx2)->prefixStart;
														void* ptr162 = ptr108;
														void* ptr163 = ptr154;
														void* ptr164 = ptr109;
														void* ptr165 = prefixStart6;
														void* ptr166 = ptr162;
														void* ptr167 = ptr163;
														void* ptr168 = ptr164;
														int num226 = 0;
														int num227 = (int)(((long)ptr166 - (long)ptr168 <= (long)ptr165 - (long)ptr167) ? ((long)ptr165 - (long)ptr167) : ((long)ptr166 - (long)ptr168));
														int num234;
														while (true)
														{
															checked
															{
																if (num226 - num227 > 3)
																{
																	int num228 = unchecked(LZ4_read32_2.Invoke((byte*)ptr168 + num226 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr167 + num226 + -4));
																	if (num228 != 0)
																	{
																		int num229 = num226;
																		int num230 = num228;
																		int num232;
																		if (LZ4_isLittleEndian_4.Invoke() != 0)
																		{
																			int num231 = num230;
																			if (num231 != 0)
																			{
																				num7 = 31 - llvm_ctlz_i32.Invoke(num231, parameter_1: true);
																			}
																			num232 = unchecked(31 - num7) >>> 3;
																		}
																		else
																		{
																			int num233 = num230;
																			if (num233 != 0)
																			{
																				num8 = llvm_cttz_i32.Invoke(num233, parameter_1: true);
																			}
																			num232 = num8 >>> 3;
																		}
																		num234 = num229 - num232;
																		break;
																	}
																	num226 -= 4;
																	continue;
																}
															}
															for (; num226 > num227 && (byte)((sbyte*)ptr168)[checked(num226 - 1)] == (byte)((sbyte*)ptr167)[checked(num226 - 1)]; num226 = checked(num226 + -1))
															{
															}
															num234 = num226;
															break;
														}
														num235 = num234;
													}
													else
													{
														num235 = 0;
													}
													int num236 = num235;
													num225 = checked(num225 - num236);
													if (num225 > num155)
													{
														num155 = num225;
														num165 = num156 - num170;
														targetLength2 = num236;
													}
												}
											}
											lZ4HC_match_t4.nbSearches = num155;
											*(int*)(&lZ4HC_match_t4) = num165;
											lZ4HC_match_t4.targetLength = targetLength2;
											if (lZ4HC_match_t4.nbSearches <= num146)
											{
												llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t9, &lZ4HC_match_t3, 12L, isVolatile: false);
											}
											else
											{
												if (num143 != 0 && ((lZ4HC_match_t4.nbSearches > 18) & (lZ4HC_match_t4.nbSearches <= 36)))
												{
													lZ4HC_match_t4.nbSearches = 18;
												}
												llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t9, &lZ4HC_match_t4, 12L, isVolatile: false);
											}
											llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t8, &lZ4HC_match_t9, 12L, isVolatile: false);
										}
										else
										{
											int num238 = dict;
											int num239 = nbSearches;
											int num240 = checked(num136 - num140);
											void* ptr169 = ptr7;
											void* ptr170 = ptr96;
											void* ptr171 = ctx;
											llvm_experimental_noalias_scope_decl.Invoke(null);
											int num241 = favorDecSpeed;
											int num242 = num238;
											int num243 = num239;
											int num244 = num240;
											void* ptr172 = ptr169;
											void* ptr173 = ptr170;
											void* ptr174 = ptr171;
											llvm_memset_p0_i64.Invoke(&lZ4HC_match_t5, 0, 12L, isVolatile: false);
											int num245 = num242;
											int num246 = num243;
											int num247 = num244;
											void* ptr175 = ptr172;
											void* ptr176 = ptr173;
											void* ptr177 = ptr173;
											void* ptr178 = ptr174;
											llvm_experimental_noalias_scope_decl.Invoke(null);
											int num248 = num241;
											int num249 = num245;
											int num250 = 1;
											int num251 = 1;
											int num252 = num246;
											int num253 = num247;
											void* ptr179 = ptr175;
											void* ptr180 = ptr176;
											void* ptr181 = ptr177;
											void* ptr182 = ptr178;
											void* chainTable5 = &((LZ4HC_CCtx_internal*)ptr182)->chainTable;
											void* ptr183 = ptr182;
											void* dictCtx3 = ((LZ4HC_CCtx_internal*)ptr182)->dictCtx;
											void* prefixStart7 = ((LZ4HC_CCtx_internal*)ptr182)->prefixStart;
											int dictLimit5 = ((LZ4HC_CCtx_internal*)ptr182)->dictLimit;
											int num254 = (int)((long)ptr181 - (long)prefixStart7) + dictLimit5;
											int num255 = (((uint)(((LZ4HC_CCtx_internal*)ptr182)->lowLimit + 65536) > (uint)num254) ? 1 : 0);
											int num256 = ((num255 == 0) ? (num254 - 65535) : ((LZ4HC_CCtx_internal*)ptr182)->lowLimit);
											void* dictStart3 = ((LZ4HC_CCtx_internal*)ptr182)->dictStart;
											int lowLimit3 = ((LZ4HC_CCtx_internal*)ptr182)->lowLimit;
											void* ptr184 = (byte*)dictStart3 + (uint)dictLimit5 + (0L - (long)(uint)lowLimit3);
											int num257 = (int)((long)ptr181 - (long)ptr180);
											int num258 = num252;
											int num259 = 0;
											int num260 = LZ4_read32_2.Invoke(ptr181);
											int num261 = 0;
											long num262 = 0L;
											int num263 = 0;
											int targetLength3 = 0;
											void* ptr185 = ptr182;
											void* ptr186 = ptr181;
											void* ptr187 = ptr185;
											void* chainTable6 = &((LZ4HC_CCtx_internal*)ptr187)->chainTable;
											void* ptr188 = ptr187;
											void* prefixStart8 = ((LZ4HC_CCtx_internal*)ptr187)->prefixStart;
											int dictLimit6 = ((LZ4HC_CCtx_internal*)ptr187)->dictLimit;
											int num264 = (int)((long)ptr186 - (long)prefixStart8) + dictLimit6;
											for (int num265 = ((LZ4HC_CCtx_internal*)ptr187)->nextToUpdate; (uint)num265 < (uint)num264; num265++)
											{
												int num266 = LZ4HC_hashPtr.Invoke((byte*)prefixStart8 + (uint)num265 + (0L - (long)(uint)dictLimit6));
												long num267 = (uint)(num265 - ((int*)ptr188)[(uint)num266]);
												if ((ulong)num267 > 65535uL)
												{
													num267 = 65535L;
												}
												((short*)chainTable6)[(ushort)(short)num265] = (short)num267;
												((int*)ptr188)[(uint)num266] = num265;
											}
											((LZ4HC_CCtx_internal*)ptr187)->nextToUpdate = num264;
											int num268 = ((int*)ptr183)[(uint)LZ4HC_hashPtr.Invoke(ptr181)];
											while ((uint)num268 >= (uint)num256 && num258 > 0)
											{
												int num269 = 0;
												num258 = checked(num258 + -1);
												int num280;
												int num282;
												void* ptr203;
												void* ptr204;
												int num285;
												if (num248 == 0 || (uint)(num254 - num268) >= 8u)
												{
													if ((uint)num268 >= (uint)dictLimit5)
													{
														void* ptr189 = (byte*)prefixStart7 + (uint)(num268 - dictLimit5);
														if ((ushort)LZ4_read16_3.Invoke((byte*)ptr180 + num253 + -1) == (ushort)LZ4_read16_3.Invoke((byte*)ptr189 + -num257 + num253 + -1) && LZ4_read32_2.Invoke(ptr189) == num260)
														{
															int num279;
															if (num257 != 0)
															{
																void* ptr190 = ptr180;
																void* ptr191 = ptr189;
																void* ptr192 = ptr181;
																void* ptr193 = prefixStart7;
																void* ptr194 = ptr190;
																void* ptr195 = ptr191;
																void* ptr196 = ptr192;
																int num270 = 0;
																int num271 = (int)(((long)ptr194 - (long)ptr196 <= (long)ptr193 - (long)ptr195) ? ((long)ptr193 - (long)ptr195) : ((long)ptr194 - (long)ptr196));
																int num278;
																while (true)
																{
																	checked
																	{
																		if (num270 - num271 > 3)
																		{
																			int num272 = unchecked(LZ4_read32_2.Invoke((byte*)ptr196 + num270 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr195 + num270 + -4));
																			if (num272 != 0)
																			{
																				int num273 = num270;
																				int num274 = num272;
																				int num276;
																				if (LZ4_isLittleEndian_4.Invoke() != 0)
																				{
																					int num275 = num274;
																					if (num275 != 0)
																					{
																						num17 = 31 - llvm_ctlz_i32.Invoke(num275, parameter_1: true);
																					}
																					num276 = unchecked(31 - num17) >>> 3;
																				}
																				else
																				{
																					int num277 = num274;
																					if (num277 != 0)
																					{
																						num18 = llvm_cttz_i32.Invoke(num277, parameter_1: true);
																					}
																					num276 = num18 >>> 3;
																				}
																				num278 = num273 - num276;
																				break;
																			}
																			num270 -= 4;
																			continue;
																		}
																	}
																	for (; num270 > num271 && (byte)((sbyte*)ptr196)[checked(num270 - 1)] == (byte)((sbyte*)ptr195)[checked(num270 - 1)]; num270 = checked(num270 + -1))
																	{
																	}
																	num278 = num270;
																	break;
																}
																num279 = num278;
															}
															else
															{
																num279 = 0;
															}
															num280 = num279;
															sbyte* ptr197 = (sbyte*)ptr189 + 4;
															sbyte* ptr198 = (sbyte*)ptr181 + 4;
															void* ptr199 = ptr179;
															void* ptr200 = ptr197;
															void* ptr201 = ptr198;
															void* ptr202 = ptr201;
															if (ptr201 < (byte*)ptr199 + -7)
															{
																long num281 = LZ4_read_ARCH_5.Invoke(ptr200) ^ LZ4_read_ARCH_5.Invoke(ptr201);
																if (num281 != 0L)
																{
																	num282 = LZ4_NbCommonBytes_6.Invoke(num281);
																	goto IL_4eef;
																}
																ptr201 = (byte*)ptr201 + 8;
																ptr200 = (byte*)ptr200 + 8;
															}
															while (true)
															{
																if (ptr201 < (byte*)ptr199 + -7)
																{
																	long num283 = LZ4_read_ARCH_5.Invoke(ptr200) ^ LZ4_read_ARCH_5.Invoke(ptr201);
																	if (num283 == 0L)
																	{
																		ptr201 = (byte*)ptr201 + 8;
																		ptr200 = (byte*)ptr200 + 8;
																		continue;
																	}
																	num282 = (int)((long)((byte*)ptr201 + (uint)LZ4_NbCommonBytes_6.Invoke(num283)) - (long)ptr202);
																	break;
																}
																if (ptr201 < (byte*)ptr199 + -3 && LZ4_read32_2.Invoke(ptr200) == LZ4_read32_2.Invoke(ptr201))
																{
																	ptr201 = (byte*)ptr201 + 4;
																	ptr200 = (byte*)ptr200 + 4;
																}
																if (ptr201 < (byte*)ptr199 + -1 && (ushort)LZ4_read16_3.Invoke(ptr200) == (ushort)LZ4_read16_3.Invoke(ptr201))
																{
																	ptr201 = (byte*)ptr201 + 2;
																	ptr200 = (byte*)ptr200 + 2;
																}
																if (ptr201 < ptr199 && (byte)(*(sbyte*)ptr200) == (byte)(*(sbyte*)ptr201))
																{
																	ptr201 = (byte*)ptr201 + 1;
																}
																num282 = (int)((long)ptr201 - (long)ptr202);
																break;
															}
															goto IL_4eef;
														}
													}
													else
													{
														ptr203 = (byte*)dictStart3 + (uint)(num268 - lowLimit3);
														if ((uint)num268 <= (uint)(dictLimit5 - 4) && LZ4_read32_2.Invoke(ptr203) == num260)
														{
															ptr204 = (byte*)ptr181 + (uint)(dictLimit5 - num268);
															if (ptr204 > ptr179)
															{
																ptr204 = ptr179;
															}
															void* intPtr6 = ptr204;
															sbyte* ptr205 = (sbyte*)ptr203 + 4;
															sbyte* ptr206 = (sbyte*)ptr181 + 4;
															void* ptr207 = intPtr6;
															void* ptr208 = ptr205;
															void* ptr209 = ptr206;
															void* ptr210 = ptr209;
															if (ptr209 < (byte*)ptr207 + -7)
															{
																long num284 = LZ4_read_ARCH_5.Invoke(ptr208) ^ LZ4_read_ARCH_5.Invoke(ptr209);
																if (num284 != 0L)
																{
																	num285 = LZ4_NbCommonBytes_6.Invoke(num284);
																	goto IL_51f6;
																}
																ptr209 = (byte*)ptr209 + 8;
																ptr208 = (byte*)ptr208 + 8;
															}
															while (true)
															{
																if (ptr209 < (byte*)ptr207 + -7)
																{
																	long num286 = LZ4_read_ARCH_5.Invoke(ptr208) ^ LZ4_read_ARCH_5.Invoke(ptr209);
																	if (num286 == 0L)
																	{
																		ptr209 = (byte*)ptr209 + 8;
																		ptr208 = (byte*)ptr208 + 8;
																		continue;
																	}
																	num285 = (int)((long)((byte*)ptr209 + (uint)LZ4_NbCommonBytes_6.Invoke(num286)) - (long)ptr210);
																	break;
																}
																if (ptr209 < (byte*)ptr207 + -3 && LZ4_read32_2.Invoke(ptr208) == LZ4_read32_2.Invoke(ptr209))
																{
																	ptr209 = (byte*)ptr209 + 4;
																	ptr208 = (byte*)ptr208 + 4;
																}
																if (ptr209 < (byte*)ptr207 + -1 && (ushort)LZ4_read16_3.Invoke(ptr208) == (ushort)LZ4_read16_3.Invoke(ptr209))
																{
																	ptr209 = (byte*)ptr209 + 2;
																	ptr208 = (byte*)ptr208 + 2;
																}
																if (ptr209 < ptr207 && (byte)(*(sbyte*)ptr208) == (byte)(*(sbyte*)ptr209))
																{
																	ptr209 = (byte*)ptr209 + 1;
																}
																num285 = (int)((long)ptr209 - (long)ptr210);
																break;
															}
															goto IL_51f6;
														}
													}
												}
												goto IL_56c9;
												IL_5453:
												int num287;
												num269 += num287;
												goto IL_546a;
												IL_546a:
												int num297;
												if (num257 != 0)
												{
													void* ptr211 = ptr180;
													void* ptr212 = ptr203;
													void* ptr213 = ptr181;
													void* ptr214 = dictStart3;
													void* ptr215 = ptr211;
													void* ptr216 = ptr212;
													void* ptr217 = ptr213;
													int num288 = 0;
													int num289 = (int)(((long)ptr215 - (long)ptr217 <= (long)ptr214 - (long)ptr216) ? ((long)ptr214 - (long)ptr216) : ((long)ptr215 - (long)ptr217));
													int num296;
													while (true)
													{
														checked
														{
															if (num288 - num289 > 3)
															{
																int num290 = unchecked(LZ4_read32_2.Invoke((byte*)ptr217 + num288 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr216 + num288 + -4));
																if (num290 != 0)
																{
																	int num291 = num288;
																	int num292 = num290;
																	int num294;
																	if (LZ4_isLittleEndian_4.Invoke() != 0)
																	{
																		int num293 = num292;
																		if (num293 != 0)
																		{
																			num15 = 31 - llvm_ctlz_i32.Invoke(num293, parameter_1: true);
																		}
																		num294 = unchecked(31 - num15) >>> 3;
																	}
																	else
																	{
																		int num295 = num292;
																		if (num295 != 0)
																		{
																			num16 = llvm_cttz_i32.Invoke(num295, parameter_1: true);
																		}
																		num294 = num16 >>> 3;
																	}
																	num296 = num291 - num294;
																	break;
																}
																num288 -= 4;
																continue;
															}
														}
														for (; num288 > num289 && (byte)((sbyte*)ptr217)[checked(num288 - 1)] == (byte)((sbyte*)ptr216)[checked(num288 - 1)]; num288 = checked(num288 + -1))
														{
														}
														num296 = num288;
														break;
													}
													num297 = num296;
												}
												else
												{
													num297 = 0;
												}
												int num298 = num297;
												num269 = checked(num269 - num298);
												if (num269 > num253)
												{
													num253 = num269;
													num263 = num254 - num268;
													targetLength3 = num298;
												}
												goto IL_56c9;
												IL_51f6:
												num269 = checked(num285 + 4);
												if ((byte*)ptr181 + num269 != ptr204 || ptr204 >= ptr179)
												{
													goto IL_546a;
												}
												void* ptr218 = prefixStart7;
												sbyte* ptr219 = (sbyte*)ptr181 + num269;
												void* ptr220 = ptr179;
												void* ptr221 = ptr218;
												void* ptr222 = ptr219;
												void* ptr223 = ptr222;
												if (ptr222 < (byte*)ptr220 + -7)
												{
													long num299 = LZ4_read_ARCH_5.Invoke(ptr221) ^ LZ4_read_ARCH_5.Invoke(ptr222);
													if (num299 != 0L)
													{
														num287 = LZ4_NbCommonBytes_6.Invoke(num299);
														goto IL_5453;
													}
													ptr222 = (byte*)ptr222 + 8;
													ptr221 = (byte*)ptr221 + 8;
												}
												while (true)
												{
													if (ptr222 < (byte*)ptr220 + -7)
													{
														long num300 = LZ4_read_ARCH_5.Invoke(ptr221) ^ LZ4_read_ARCH_5.Invoke(ptr222);
														if (num300 == 0L)
														{
															ptr222 = (byte*)ptr222 + 8;
															ptr221 = (byte*)ptr221 + 8;
															continue;
														}
														num287 = (int)((long)((byte*)ptr222 + (uint)LZ4_NbCommonBytes_6.Invoke(num300)) - (long)ptr223);
														break;
													}
													if (ptr222 < (byte*)ptr220 + -3 && LZ4_read32_2.Invoke(ptr221) == LZ4_read32_2.Invoke(ptr222))
													{
														ptr222 = (byte*)ptr222 + 4;
														ptr221 = (byte*)ptr221 + 4;
													}
													if (ptr222 < (byte*)ptr220 + -1 && (ushort)LZ4_read16_3.Invoke(ptr221) == (ushort)LZ4_read16_3.Invoke(ptr222))
													{
														ptr222 = (byte*)ptr222 + 2;
														ptr221 = (byte*)ptr221 + 2;
													}
													if (ptr222 < ptr220 && (byte)(*(sbyte*)ptr221) == (byte)(*(sbyte*)ptr222))
													{
														ptr222 = (byte*)ptr222 + 1;
													}
													num287 = (int)((long)ptr222 - (long)ptr223);
													break;
												}
												goto IL_5453;
												IL_56c9:
												if (num250 != 0 && num269 == num253 && (uint)(num268 + num253) <= (uint)num254)
												{
													int num301 = 1;
													int num302 = checked(num253 - 4 + 1);
													int num303 = 16;
													int num306;
													for (int num304 = 0; num304 < num302; num304 = checked(num304 + num306))
													{
														int num305 = (ushort)((short*)chainTable5)[(ushort)(short)(num268 + num304)];
														num306 = checked(num303++) >> 4;
														if ((uint)num305 > (uint)num301)
														{
															num301 = num305;
															num259 = num304;
															num303 = 16;
														}
													}
													if ((uint)num301 > 1u)
													{
														if ((uint)num301 > (uint)num268)
														{
															break;
														}
														num268 -= num301;
														continue;
													}
												}
												int num307 = (ushort)((short*)chainTable5)[(ushort)(short)num268];
												if (num251 != 0 && num307 == 1 && num259 == 0)
												{
													int num308 = num268 - 1;
													if (num261 == 0)
													{
														if ((num260 & 0xFFFF) == num260 >>> 16 && (num260 & 0xFF) == num260 >>> 24)
														{
															num261 = 2;
															num262 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr181 + 4, ptr179, num260) + 4L;
														}
														else
														{
															num261 = 1;
														}
													}
													if (num261 == 2 && (uint)num308 >= (uint)num256 && LZ4HC_protectDictEnd.Invoke(dictLimit5, num308) != 0)
													{
														int num309 = (((uint)num308 < (uint)dictLimit5) ? 1 : 0);
														void* ptr224 = ((num309 == 0) ? ((byte*)prefixStart7 + (uint)(num308 - dictLimit5)) : ((byte*)dictStart3 + (uint)(num308 - lowLimit3)));
														if (LZ4_read32_2.Invoke(ptr224) == num260)
														{
															void* ptr225 = ((num309 == 0) ? ptr179 : ptr184);
															long num310 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr224 + 4, ptr225, num260) + 4L;
															if (num309 != 0 && (byte*)ptr224 + num310 == ptr225)
															{
																num310 += (uint)LZ4HC_countPattern.Invoke(prefixStart7, ptr179, LZ4HC_rotatePattern.Invoke(num310, num260));
															}
															long num311 = (uint)LZ4HC_reverseCountPattern.Invoke(ptr224, (num309 == 0) ? prefixStart7 : dictStart3, num260);
															if (num309 == 0 && (byte*)ptr224 + -num311 == prefixStart7 && (uint)lowLimit3 < (uint)dictLimit5)
															{
																num311 += (uint)LZ4HC_reverseCountPattern.Invoke(ptr184, dictStart3, LZ4HC_rotatePattern.Invoke((uint)checked(-unchecked((int)num311)), num260));
															}
															num311 = (uint)(num308 - (((uint)(num308 - (int)num311) <= (uint)num256) ? num256 : (num308 - (int)num311)));
															long num312 = num311 + num310;
															if ((ulong)num312 >= (ulong)num262 && (ulong)num310 <= (ulong)num262)
															{
																int num313 = num308 + (int)num310 - (int)num262;
																num268 = ((LZ4HC_protectDictEnd.Invoke(dictLimit5, num313) == 0) ? dictLimit5 : num313);
																continue;
															}
															int num314 = num308 - (int)num311;
															if (LZ4HC_protectDictEnd.Invoke(dictLimit5, num314) == 0)
															{
																num268 = dictLimit5;
																continue;
															}
															num268 = num314;
															if (num257 != 0)
															{
																continue;
															}
															long num315 = (((ulong)num312 >= (ulong)num262) ? num262 : num312);
															if ((ulong)num253 < (ulong)num315)
															{
																if ((ulong)((long)ptr181 - (long)prefixStart7 + (uint)dictLimit5 - (uint)num268) > 65535uL)
																{
																	break;
																}
																num253 = (int)num315;
																num263 = num254 - num268;
															}
															int num316 = (ushort)((short*)chainTable5)[(ushort)(short)num268];
															if ((uint)num316 > (uint)num268)
															{
																break;
															}
															num268 -= num316;
															continue;
														}
													}
												}
												num268 -= (ushort)((short*)chainTable5)[(ushort)(short)(num268 + num259)];
												continue;
												IL_4eef:
												num269 = checked(4 + num282 - num280);
												if (num269 > num253)
												{
													num253 = num269;
													num263 = num254 - num268;
													targetLength3 = num280;
												}
												goto IL_56c9;
											}
											if (num249 == 1 && num258 > 0 && num255 != 0)
											{
												long num317 = (long)((LZ4HC_CCtx_internal*)dictCtx3)->end - (long)((LZ4HC_CCtx_internal*)dictCtx3)->prefixStart + (uint)((LZ4HC_CCtx_internal*)dictCtx3)->dictLimit;
												int num318 = ((int*)dictCtx3)[(uint)LZ4HC_hashPtr.Invoke(ptr181)];
												num268 = num318 + num256 - (int)num317;
												if (num318 == 0)
												{
												}
												int num335;
												for (; (uint)(num254 - num268) <= 65535u; num335 = (ushort)((short*)(&((LZ4HC_CCtx_internal*)dictCtx3)->chainTable))[(ushort)(short)num318], num318 -= num335, num268 -= num335)
												{
													int num319 = num258;
													num258 = checked(num319 + -1);
													if (num319 == 0)
													{
														break;
													}
													void* ptr226 = (byte*)((LZ4HC_CCtx_internal*)dictCtx3)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx3)->dictLimit) + (uint)num318;
													if (LZ4_read32_2.Invoke(ptr226) != num260)
													{
														continue;
													}
													void* ptr227 = (byte*)ptr181 + (num317 - (uint)num318);
													if (ptr227 > ptr179)
													{
														ptr227 = ptr179;
													}
													void* intPtr7 = ptr227;
													sbyte* ptr228 = (sbyte*)ptr226 + 4;
													sbyte* ptr229 = (sbyte*)ptr181 + 4;
													void* ptr230 = intPtr7;
													void* ptr231 = ptr228;
													void* ptr232 = ptr229;
													void* ptr233 = ptr232;
													int num321;
													if (ptr232 < (byte*)ptr230 + -7)
													{
														long num320 = LZ4_read_ARCH_5.Invoke(ptr231) ^ LZ4_read_ARCH_5.Invoke(ptr232);
														if (num320 != 0L)
														{
															num321 = LZ4_NbCommonBytes_6.Invoke(num320);
															goto IL_6074;
														}
														ptr232 = (byte*)ptr232 + 8;
														ptr231 = (byte*)ptr231 + 8;
													}
													while (true)
													{
														if (ptr232 < (byte*)ptr230 + -7)
														{
															long num322 = LZ4_read_ARCH_5.Invoke(ptr231) ^ LZ4_read_ARCH_5.Invoke(ptr232);
															if (num322 == 0L)
															{
																ptr232 = (byte*)ptr232 + 8;
																ptr231 = (byte*)ptr231 + 8;
																continue;
															}
															num321 = (int)((long)((byte*)ptr232 + (uint)LZ4_NbCommonBytes_6.Invoke(num322)) - (long)ptr233);
															break;
														}
														if (ptr232 < (byte*)ptr230 + -3 && LZ4_read32_2.Invoke(ptr231) == LZ4_read32_2.Invoke(ptr232))
														{
															ptr232 = (byte*)ptr232 + 4;
															ptr231 = (byte*)ptr231 + 4;
														}
														if (ptr232 < (byte*)ptr230 + -1 && (ushort)LZ4_read16_3.Invoke(ptr231) == (ushort)LZ4_read16_3.Invoke(ptr232))
														{
															ptr232 = (byte*)ptr232 + 2;
															ptr231 = (byte*)ptr231 + 2;
														}
														if (ptr232 < ptr230 && (byte)(*(sbyte*)ptr231) == (byte)(*(sbyte*)ptr232))
														{
															ptr232 = (byte*)ptr232 + 1;
														}
														num321 = (int)((long)ptr232 - (long)ptr233);
														break;
													}
													goto IL_6074;
													IL_6074:
													int num323 = checked(num321 + 4);
													int num333;
													if (num257 != 0)
													{
														void* prefixStart9 = ((LZ4HC_CCtx_internal*)dictCtx3)->prefixStart;
														void* ptr234 = ptr180;
														void* ptr235 = ptr226;
														void* ptr236 = ptr181;
														void* ptr237 = prefixStart9;
														void* ptr238 = ptr234;
														void* ptr239 = ptr235;
														void* ptr240 = ptr236;
														int num324 = 0;
														int num325 = (int)(((long)ptr238 - (long)ptr240 <= (long)ptr237 - (long)ptr239) ? ((long)ptr237 - (long)ptr239) : ((long)ptr238 - (long)ptr240));
														int num332;
														while (true)
														{
															checked
															{
																if (num324 - num325 > 3)
																{
																	int num326 = unchecked(LZ4_read32_2.Invoke((byte*)ptr240 + num324 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr239 + num324 + -4));
																	if (num326 != 0)
																	{
																		int num327 = num324;
																		int num328 = num326;
																		int num330;
																		if (LZ4_isLittleEndian_4.Invoke() != 0)
																		{
																			int num329 = num328;
																			if (num329 != 0)
																			{
																				num13 = 31 - llvm_ctlz_i32.Invoke(num329, parameter_1: true);
																			}
																			num330 = unchecked(31 - num13) >>> 3;
																		}
																		else
																		{
																			int num331 = num328;
																			if (num331 != 0)
																			{
																				num14 = llvm_cttz_i32.Invoke(num331, parameter_1: true);
																			}
																			num330 = num14 >>> 3;
																		}
																		num332 = num327 - num330;
																		break;
																	}
																	num324 -= 4;
																	continue;
																}
															}
															for (; num324 > num325 && (byte)((sbyte*)ptr240)[checked(num324 - 1)] == (byte)((sbyte*)ptr239)[checked(num324 - 1)]; num324 = checked(num324 + -1))
															{
															}
															num332 = num324;
															break;
														}
														num333 = num332;
													}
													else
													{
														num333 = 0;
													}
													int num334 = num333;
													num323 = checked(num323 - num334);
													if (num323 > num253)
													{
														num253 = num323;
														num263 = num254 - num268;
														targetLength3 = num334;
													}
												}
											}
											lZ4HC_match_t6.nbSearches = num253;
											*(int*)(&lZ4HC_match_t6) = num263;
											lZ4HC_match_t6.targetLength = targetLength3;
											if (lZ4HC_match_t6.nbSearches <= num244)
											{
												llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t10, &lZ4HC_match_t5, 12L, isVolatile: false);
											}
											else
											{
												if (num241 != 0 && ((lZ4HC_match_t6.nbSearches > 18) & (lZ4HC_match_t6.nbSearches <= 36)))
												{
													lZ4HC_match_t6.nbSearches = 18;
												}
												llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t10, &lZ4HC_match_t6, 12L, isVolatile: false);
											}
											llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t8, &lZ4HC_match_t10, 12L, isVolatile: false);
										}
										checked
										{
											if (lZ4HC_match_t8.nbSearches != 0)
											{
												if (unchecked((ulong)lZ4HC_match_t8.nbSearches > (ulong)num19) || lZ4HC_match_t8.nbSearches + num140 >= 4096)
												{
													num336 = lZ4HC_match_t8.nbSearches;
													num337 = lZ4HC_match_t8.strat;
													num136 = num140 + 1;
													break;
												}
												int litlen = unchecked((LZ4HC_optimal_t*)ptr4)[num140].litlen;
												for (int num338 = 1; num338 < 4; num338++)
												{
													int price5 = unchecked((LZ4HC_optimal_t*)ptr4)[num140].price;
													int num339 = litlen;
													int num340 = num339;
													if (num339 >= 15)
													{
														num340 += 1 + unchecked(checked(num339 - 15) / 255);
													}
													int num341 = price5 - num340;
													int num342 = litlen + num338;
													int num343 = num342;
													if (num342 >= 15)
													{
														num343 += 1 + unchecked(checked(num342 - 15) / 255);
													}
													int num344 = num341 + num343;
													int num345 = num140 + num338;
													unchecked
													{
														if (num344 < ((LZ4HC_optimal_t*)ptr4)[num345].price)
														{
															((LZ4HC_optimal_t*)ptr4)[num345].mlen = 1;
															((LZ4HC_optimal_t*)ptr4)[num345].off = 0;
															((LZ4HC_optimal_t*)ptr4)[num345].litlen = checked(litlen + num338);
															((LZ4HC_optimal_t*)ptr4)[num345].price = num344;
														}
													}
												}
												int nbSearches4 = lZ4HC_match_t8.nbSearches;
												for (int num346 = 4; num346 <= nbSearches4; num346++)
												{
													int num347 = num140 + num346;
													int strat3 = lZ4HC_match_t8.strat;
													int num348;
													int num357;
													if (unchecked((LZ4HC_optimal_t*)ptr4)[num140].mlen == 1)
													{
														num348 = unchecked((LZ4HC_optimal_t*)ptr4)[num140].litlen;
														int num349 = ((num140 > num348) ? unchecked((LZ4HC_optimal_t*)ptr4)[num140 - num348].price : 0);
														int num350 = num346;
														int num351 = num348;
														int num352 = num350;
														int num353 = num351;
														int num354 = 3;
														int num355 = num353;
														int num356 = num355;
														if (num355 >= 15)
														{
															num356 += 1 + unchecked(checked(num355 - 15) / 255);
														}
														num354 += num356;
														if (num352 >= 19)
														{
															num354 += 1 + unchecked(checked(num352 - 19) / 255);
														}
														num357 = num349 + num354;
													}
													else
													{
														num348 = 0;
														int price6 = unchecked((LZ4HC_optimal_t*)ptr4)[num140].price;
														int num358 = num346;
														int num359 = 0;
														int num360 = 3;
														int num361 = num359;
														int num362 = num361;
														if (num361 >= 15)
														{
															num362 += 1 + unchecked(checked(num361 - 15) / 255);
														}
														num360 += num362;
														if (num358 >= 19)
														{
															num360 += 1 + unchecked(checked(num358 - 19) / 255);
														}
														num357 = price6 + num360;
													}
													if (num347 > num136 + 3 || num357 <= unchecked((LZ4HC_optimal_t*)ptr4)[num347].price - favorDecSpeed)
													{
														if (num346 == nbSearches4 && num136 < num347)
														{
															num136 = num347;
														}
														unchecked
														{
															((LZ4HC_optimal_t*)ptr4)[num347].mlen = num346;
															((LZ4HC_optimal_t*)ptr4)[num347].off = strat3;
															((LZ4HC_optimal_t*)ptr4)[num347].litlen = num348;
															((LZ4HC_optimal_t*)ptr4)[num347].price = num357;
														}
													}
												}
												for (int num363 = 1; num363 <= 3; num363++)
												{
													unchecked((LZ4HC_optimal_t*)ptr4)[num136 + num363].mlen = 1;
													unchecked((LZ4HC_optimal_t*)ptr4)[num136 + num363].off = 0;
													unchecked((LZ4HC_optimal_t*)ptr4)[num136 + num363].litlen = num363;
													int price7 = unchecked((LZ4HC_optimal_t*)ptr4)[num136].price;
													int num364 = num363;
													int num365 = num364;
													if (num364 >= 15)
													{
														num365 += 1 + unchecked(checked(num364 - 15) / 255);
													}
													int price8 = price7 + num365;
													unchecked((LZ4HC_optimal_t*)ptr4)[num136 + num363].price = price8;
												}
											}
											goto IL_6a50;
										}
									}
								}
								num336 = ((LZ4HC_optimal_t*)ptr4)[num136].mlen;
								num337 = ((LZ4HC_optimal_t*)ptr4)[num136].off;
							}
							num140 = num136 - num336;
							break;
							IL_6a50:
							num140++;
						}
						num366 = num140;
						mlen = num336;
						off = num337;
					}
					while (true)
					{
						int mlen2 = ((LZ4HC_optimal_t*)ptr4)[num366].mlen;
						int off2 = ((LZ4HC_optimal_t*)ptr4)[num366].off;
						((LZ4HC_optimal_t*)ptr4)[num366].mlen = mlen;
						((LZ4HC_optimal_t*)ptr4)[num366].off = off;
						mlen = mlen2;
						off = off2;
						if (mlen2 > num366)
						{
							break;
						}
						num366 = checked(num366 - mlen2);
					}
					int num367 = 0;
					int mlen3;
					int off3;
					while (num367 < num136)
					{
						mlen3 = ((LZ4HC_optimal_t*)ptr4)[num367].mlen;
						off3 = ((LZ4HC_optimal_t*)ptr4)[num367].off;
						if (mlen3 == 1)
						{
							ptr = (byte*)ptr + 1;
							num367 = checked(num367 + 1);
							continue;
						}
						num367 = checked(num367 + mlen3);
						ptr81 = ptr3;
						void* intPtr8 = ptr8;
						int num368 = limit;
						int num369 = off3;
						int num370 = mlen3;
						void* ptr241 = intPtr8;
						int num371 = num368;
						int num372 = num369;
						int num373 = num370;
						void* ptr242 = &ptr2;
						void* ptr243 = &ptr3;
						void* ptr244 = &ptr;
						void* ptr245 = (void*)(*(IntPtr*)ptr243)++;
						long num374 = (long)(nuint)(*(nint*)ptr244) - (long)(nuint)(*(nint*)ptr242);
						int num375;
						if (num371 != 0 && (nuint)((nint)(*(IntPtr*)ptr243) + (nint)((ulong)num374 / 255uL) + (nint)num374 + 8) > (nuint)ptr241)
						{
							num375 = 1;
						}
						else
						{
							if ((ulong)num374 >= 15uL)
							{
								long num376 = num374 - 15L;
								*(sbyte*)ptr245 = -16;
								while ((ulong)num376 >= 255uL)
								{
									*(sbyte*)(*(IntPtr*)ptr243)++ = -1;
									num376 -= 255L;
								}
								*(sbyte*)(*(IntPtr*)ptr243)++ = (sbyte)num376;
							}
							else
							{
								*(sbyte*)ptr245 = (sbyte)(num374 << 4);
							}
							nint num377 = (nint)(*(IntPtr*)ptr243) + (nint)num374;
							void* ptr246 = *(void**)ptr242;
							void* ptr247 = *(void**)ptr243;
							void* ptr248 = (void*)num377;
							void* ptr249 = ptr246;
							void* ptr250 = ptr247;
							void* ptr251 = ptr249;
							void* ptr252 = ptr248;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr250, ptr251, 8L, isVolatile: false);
								ptr250 = (byte*)ptr250 + 8;
								ptr251 = (byte*)ptr251 + 8;
							}
							while (ptr250 < ptr252);
							*(IntPtr*)ptr243 += (nint)num374;
							LZ4_writeLE16_7.Invoke(*(void**)ptr243, (short)num372);
							*(IntPtr*)ptr243 += (nint)2;
							long num378 = num373 - 4L;
							if (num371 != 0 && (nuint)((nint)(*(IntPtr*)ptr243) + (nint)((ulong)num378 / 255uL) + 6) > (nuint)ptr241)
							{
								num375 = 1;
							}
							else
							{
								if ((ulong)num378 >= 15uL)
								{
									void* ptr253 = ptr245;
									*(sbyte*)ptr253 = (sbyte)((byte)(*(sbyte*)ptr253) + 15);
									num378 -= 15L;
									while ((ulong)num378 >= 510uL)
									{
										*(sbyte*)(*(IntPtr*)ptr243)++ = -1;
										*(sbyte*)(*(IntPtr*)ptr243)++ = -1;
										num378 -= 510L;
									}
									if ((ulong)num378 >= 255uL)
									{
										num378 -= 255L;
										*(sbyte*)(*(IntPtr*)ptr243)++ = -1;
									}
									*(sbyte*)(*(IntPtr*)ptr243)++ = (sbyte)num378;
								}
								else
								{
									int num379 = (byte)(sbyte)num378;
									void* ptr254 = ptr245;
									*(sbyte*)ptr254 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr254)) + num379);
								}
								*(IntPtr*)ptr244 += (nint)num373;
								*(IntPtr*)ptr242 = *(IntPtr*)ptr244;
								num375 = 0;
							}
						}
						if (num375 == 0)
						{
							continue;
						}
						goto IL_70cb;
					}
					continue;
					IL_7350:
					if (limit != 2)
					{
						break;
					}
					long num380 = (long)ptr - (long)ptr2;
					long num381 = (long)(1L + (ulong)(num380 + 240L) / 255uL) + num380;
					void* ptr255 = (byte*)ptr8 + -3;
					ptr3 = ptr81;
					if ((byte*)ptr3 + num381 <= ptr255)
					{
						long num382 = 18L + ((long)ptr255 - (long)((byte*)ptr3 + num381)) * 255L;
						if ((ulong)num124 > (ulong)num382)
						{
							num124 = (int)num382;
						}
						if (checked(unchecked((long)((byte*)ptr8 + 5) - (long)((byte*)ptr3 + num381 + 2)) - 1L + num124) >= 12L)
						{
							void* intPtr9 = ptr8;
							int num383 = num125;
							int num384 = num124;
							void* ptr256 = intPtr9;
							int num385 = 0;
							int num386 = num383;
							int num387 = num384;
							void* ptr257 = &ptr2;
							void* ptr258 = &ptr3;
							void* ptr259 = &ptr;
							void* ptr260 = (void*)(*(IntPtr*)ptr258)++;
							long num388 = (long)(nuint)(*(nint*)ptr259) - (long)(nuint)(*(nint*)ptr257);
							if (num385 == 0 || (nuint)((nint)(*(IntPtr*)ptr258) + (nint)((ulong)num388 / 255uL) + (nint)num388 + 8) <= (nuint)ptr256)
							{
								if ((ulong)num388 >= 15uL)
								{
									long num389 = num388 - 15L;
									*(sbyte*)ptr260 = -16;
									while ((ulong)num389 >= 255uL)
									{
										*(sbyte*)(*(IntPtr*)ptr258)++ = -1;
										num389 -= 255L;
									}
									*(sbyte*)(*(IntPtr*)ptr258)++ = (sbyte)num389;
								}
								else
								{
									*(sbyte*)ptr260 = (sbyte)(num388 << 4);
								}
								nint num390 = (nint)(*(IntPtr*)ptr258) + (nint)num388;
								void* ptr261 = *(void**)ptr257;
								void* ptr262 = *(void**)ptr258;
								void* ptr263 = (void*)num390;
								void* ptr264 = ptr261;
								void* ptr265 = ptr262;
								void* ptr266 = ptr264;
								void* ptr267 = ptr263;
								do
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr265, ptr266, 8L, isVolatile: false);
									ptr265 = (byte*)ptr265 + 8;
									ptr266 = (byte*)ptr266 + 8;
								}
								while (ptr265 < ptr267);
								*(IntPtr*)ptr258 += (nint)num388;
								LZ4_writeLE16_7.Invoke(*(void**)ptr258, (short)num386);
								*(IntPtr*)ptr258 += (nint)2;
								long num391 = num387 - 4L;
								if (num385 == 0 || (nuint)((nint)(*(IntPtr*)ptr258) + (nint)((ulong)num391 / 255uL) + 6) <= (nuint)ptr256)
								{
									if ((ulong)num391 >= 15uL)
									{
										void* ptr268 = ptr260;
										*(sbyte*)ptr268 = (sbyte)((byte)(*(sbyte*)ptr268) + 15);
										num391 -= 15L;
										while ((ulong)num391 >= 510uL)
										{
											*(sbyte*)(*(IntPtr*)ptr258)++ = -1;
											*(sbyte*)(*(IntPtr*)ptr258)++ = -1;
											num391 -= 510L;
										}
										if ((ulong)num391 >= 255uL)
										{
											num391 -= 255L;
											*(sbyte*)(*(IntPtr*)ptr258)++ = -1;
										}
										*(sbyte*)(*(IntPtr*)ptr258)++ = (sbyte)num391;
									}
									else
									{
										int num392 = (byte)(sbyte)num391;
										void* ptr269 = ptr260;
										*(sbyte*)ptr269 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr269)) + num392);
									}
									*(IntPtr*)ptr259 += (nint)num387;
									*(IntPtr*)ptr257 = *(IntPtr*)ptr259;
								}
							}
						}
					}
					goto IL_70ec;
					IL_70ec:
					long num393 = (long)ptr5 - (long)ptr2;
					long num394 = (long)(1L + (ulong)(num393 + 255L - 15L) / 255uL) + num393;
					if (limit == 2)
					{
						ptr8 = (byte*)ptr8 + 5;
					}
					if (limit != 0 && (byte*)ptr3 + num394 > ptr8)
					{
						if (limit == 1)
						{
							result = 0;
							break;
						}
						num393 = (long)ptr8 - (long)ptr3 - 1L;
						num393 -= (long)((ulong)(num393 + 256L - 15L) / 256uL);
					}
					ptr = (byte*)ptr2 + num393;
					if ((ulong)num393 >= 15uL)
					{
						long num395 = num393 - 15L;
						void* ptr270 = ptr3;
						ptr3 = (byte*)ptr270 + 1;
						*(sbyte*)ptr270 = -16;
						while ((ulong)num395 >= 255uL)
						{
							void* ptr271 = ptr3;
							ptr3 = (byte*)ptr271 + 1;
							*(sbyte*)ptr271 = -1;
							num395 -= 255L;
						}
						sbyte b = (sbyte)num395;
						void* ptr272 = ptr3;
						ptr3 = (byte*)ptr272 + 1;
						*(sbyte*)ptr272 = b;
					}
					else
					{
						sbyte b2 = (sbyte)(num393 << 4);
						void* ptr273 = ptr3;
						ptr3 = (byte*)ptr273 + 1;
						*(sbyte*)ptr273 = b2;
					}
					llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr2, num393, isVolatile: false);
					ptr3 = (byte*)ptr3 + num393;
					*(int*)srcSizePtr = (int)((long)ptr - (long)source);
					result = (int)((long)ptr3 - (long)dst);
					break;
					IL_70cb:
					num124 = mlen3;
					num125 = off3;
					goto IL_7350;
				}
			}
			if (ptr4 != null)
			{
				free.Invoke(ptr4);
			}
			return result;
		}
	}
}
