using System;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_compress_generic_internal
{
	public unsafe static int Invoke(void* ctx, void* src, void* dst, void* srcSizePtr, int dstCapacity, int cLevel, int limit, int dict)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		int num16 = 0;
		int num17 = 0;
		int num18 = 0;
		void* ptr = null;
		void* ptr2 = null;
		void* ptr3 = null;
		LZ4HC_match_t lZ4HC_match_t = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t2 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t3 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t4 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t5 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t6 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t7 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t8 = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t9 = default(LZ4HC_match_t);
		int num21;
		int num372;
		unchecked
		{
			if ((uint)(*(int*)srcSizePtr) > 2113929216u)
			{
				return 0;
			}
			if (dstCapacity < 1)
			{
				return 0;
			}
			if (*(int*)srcSizePtr == 0)
			{
				*(sbyte*)dst = 0;
				return 1;
			}
			int num19 = *(int*)srcSizePtr;
			void** end = &((LZ4HC_CCtx_internal*)ctx)->end;
			*end = (byte*)(*end) + num19;
			LZ4HC_getCLevelParams.Invoke(&lZ4HC_match_t9, cLevel);
			int num20 = InstructionHelper.Select(((LZ4HC_CCtx_internal*)ctx)->favorDecSpeed != 0, 1, 0);
			if (lZ4HC_match_t9.strat == 0)
			{
				num21 = LZ4MID_compress.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, limit, dict);
			}
			else
			{
				if (lZ4HC_match_t9.strat == 1)
				{
					int num22 = limit;
					int nbSearches = lZ4HC_match_t9.nbSearches;
					int num23 = dstCapacity;
					void* ptr4 = srcSizePtr;
					void* ptr5 = dst;
					void* ptr6 = src;
					void* ptr7 = ctx;
					int num24 = dict;
					int num25 = num22;
					int num26 = nbSearches;
					int num27 = num23;
					void* ptr8 = ptr4;
					void* ptr9 = ptr5;
					void* ptr10 = ptr6;
					void* ptr11 = ptr7;
					int num28 = *(int*)ptr8;
					int num29 = ((num26 > 128) ? 1 : 0);
					ptr = ptr10;
					ptr2 = ptr;
					void* ptr12 = (byte*)ptr + num28;
					void* ptr13 = (byte*)ptr12 + -12;
					void* ptr14 = (byte*)ptr12 + -5;
					ptr3 = ptr9;
					void* ptr15 = (byte*)ptr3 + num27;
					void* ptr16 = null;
					void* ptr17 = null;
					llvm_memset_p0_i64.Invoke(&lZ4HC_match_t5, 0, 12L, isVolatile: false);
					*(int*)ptr8 = 0;
					if (num25 == 2)
					{
						ptr15 = (byte*)ptr15 + -5;
					}
					if (num28 >= 13)
					{
						while (ptr <= ptr13)
						{
							int num30 = num29;
							int num31 = num26;
							void* ptr18 = ptr14;
							void* ptr19 = ptr;
							void* ptr20 = ptr11;
							llvm_experimental_noalias_scope_decl.Invoke(null);
							int num32 = num24;
							int num33 = num30;
							int num34 = num31;
							void* ptr21 = ptr18;
							void* ptr22 = ptr19;
							void* ptr23 = ptr20;
							int num35 = num33;
							int num36 = num34;
							void* ptr24 = ptr21;
							void* ptr25 = ptr22;
							void* ptr26 = ptr22;
							void* ptr27 = ptr23;
							llvm_experimental_noalias_scope_decl.Invoke(null);
							int num37 = 0;
							int num38 = num32;
							int num39 = 0;
							int num40 = num35;
							int num41 = num36;
							int num42 = 3;
							void* ptr28 = ptr24;
							void* ptr29 = ptr25;
							void* ptr30 = ptr26;
							void* ptr31 = ptr27;
							void* chainTable = &((LZ4HC_CCtx_internal*)ptr31)->chainTable;
							void* ptr32 = ptr31;
							void* dictCtx = ((LZ4HC_CCtx_internal*)ptr31)->dictCtx;
							void* prefixStart = ((LZ4HC_CCtx_internal*)ptr31)->prefixStart;
							int dictLimit = ((LZ4HC_CCtx_internal*)ptr31)->dictLimit;
							int num43 = (int)((long)ptr30 - (long)prefixStart) + dictLimit;
							int num44 = (((uint)(((LZ4HC_CCtx_internal*)ptr31)->lowLimit + 65536) > (uint)num43) ? 1 : 0);
							int num45 = ((num44 == 0) ? (num43 - 65535) : ((LZ4HC_CCtx_internal*)ptr31)->lowLimit);
							void* dictStart = ((LZ4HC_CCtx_internal*)ptr31)->dictStart;
							int lowLimit = ((LZ4HC_CCtx_internal*)ptr31)->lowLimit;
							void* ptr33 = (byte*)dictStart + (uint)dictLimit + (0L - (long)(uint)lowLimit);
							int num46 = (int)((long)ptr30 - (long)ptr29);
							int num47 = num41;
							int num48 = 0;
							int num49 = LZ4_read32_2.Invoke(ptr30);
							int num50 = 0;
							long num51 = 0L;
							int num52 = 0;
							int targetLength = 0;
							void* ptr34 = ptr31;
							void* ptr35 = ptr30;
							void* ptr36 = ptr34;
							void* chainTable2 = &((LZ4HC_CCtx_internal*)ptr36)->chainTable;
							void* ptr37 = ptr36;
							void* prefixStart2 = ((LZ4HC_CCtx_internal*)ptr36)->prefixStart;
							int dictLimit2 = ((LZ4HC_CCtx_internal*)ptr36)->dictLimit;
							int num53 = (int)((long)ptr35 - (long)prefixStart2) + dictLimit2;
							for (int i = ((LZ4HC_CCtx_internal*)ptr36)->nextToUpdate; (uint)i < (uint)num53; i++)
							{
								int num54 = LZ4HC_hashPtr.Invoke((byte*)prefixStart2 + (uint)i + (0L - (long)(uint)dictLimit2));
								long num55 = (uint)(i - ((int*)ptr37)[(uint)num54]);
								if ((ulong)num55 > 65535uL)
								{
									num55 = 65535L;
								}
								((short*)chainTable2)[(ushort)(short)i] = (short)num55;
								((int*)ptr37)[(uint)num54] = i;
							}
							((LZ4HC_CCtx_internal*)ptr36)->nextToUpdate = num53;
							int num56 = ((int*)ptr32)[(uint)LZ4HC_hashPtr.Invoke(ptr30)];
							while ((uint)num56 >= (uint)num45 && num47 > 0)
							{
								int num57 = 0;
								num47 = checked(num47 + -1);
								int num67;
								int num69;
								void* ptr52;
								void* ptr53;
								int num72;
								if (num37 == 0 || (uint)(num43 - num56) >= 8u)
								{
									if ((uint)num56 >= (uint)dictLimit)
									{
										void* ptr38 = (byte*)prefixStart + (uint)(num56 - dictLimit);
										if ((ushort)LZ4_read16_3.Invoke((byte*)ptr29 + num42 + -1) == (ushort)LZ4_read16_3.Invoke((byte*)ptr38 + -num46 + num42 + -1) && LZ4_read32_2.Invoke(ptr38) == num49)
										{
											int num66;
											if (num46 != 0)
											{
												void* ptr39 = ptr29;
												void* ptr40 = ptr38;
												void* ptr41 = ptr30;
												void* ptr42 = prefixStart;
												void* ptr43 = ptr39;
												void* ptr44 = ptr40;
												void* ptr45 = ptr41;
												int j = 0;
												int num58 = (int)(((long)ptr43 - (long)ptr45 <= (long)ptr42 - (long)ptr44) ? ((long)ptr42 - (long)ptr44) : ((long)ptr43 - (long)ptr45));
												int num65;
												while (true)
												{
													checked
													{
														if (j - num58 > 3)
														{
															int num59 = unchecked(LZ4_read32_2.Invoke((byte*)ptr45 + j + -4) ^ LZ4_read32_2.Invoke((byte*)ptr44 + j + -4));
															if (num59 != 0)
															{
																int num60 = j;
																int num61 = num59;
																int num63;
																if (LZ4_isLittleEndian_4.Invoke() != 0)
																{
																	int num62 = num61;
																	if (num62 != 0)
																	{
																		num17 = 31 - llvm_ctlz_i32.Invoke(num62, parameter_1: true);
																	}
																	num63 = unchecked(31 - num17) >>> 3;
																}
																else
																{
																	int num64 = num61;
																	if (num64 != 0)
																	{
																		num18 = llvm_cttz_i32.Invoke(num64, parameter_1: true);
																	}
																	num63 = num18 >>> 3;
																}
																num65 = num60 - num63;
																break;
															}
															j -= 4;
															continue;
														}
													}
													for (; j > num58 && (byte)((sbyte*)ptr45)[checked(j - 1)] == (byte)((sbyte*)ptr44)[checked(j - 1)]; j = checked(j + -1))
													{
													}
													num65 = j;
													break;
												}
												num66 = num65;
											}
											else
											{
												num66 = 0;
											}
											num67 = num66;
											sbyte* ptr46 = (sbyte*)ptr38 + 4;
											sbyte* ptr47 = (sbyte*)ptr30 + 4;
											void* ptr48 = ptr28;
											void* ptr49 = ptr46;
											void* ptr50 = ptr47;
											void* ptr51 = ptr50;
											if (ptr50 < (byte*)ptr48 + -7)
											{
												long num68 = LZ4_read_ARCH_5.Invoke(ptr49) ^ LZ4_read_ARCH_5.Invoke(ptr50);
												if (num68 != 0L)
												{
													num69 = LZ4_NbCommonBytes_6.Invoke(num68);
													goto IL_15db;
												}
												ptr50 = (byte*)ptr50 + 8;
												ptr49 = (byte*)ptr49 + 8;
											}
											while (true)
											{
												if (ptr50 < (byte*)ptr48 + -7)
												{
													long num70 = LZ4_read_ARCH_5.Invoke(ptr49) ^ LZ4_read_ARCH_5.Invoke(ptr50);
													if (num70 == 0L)
													{
														ptr50 = (byte*)ptr50 + 8;
														ptr49 = (byte*)ptr49 + 8;
														continue;
													}
													num69 = (int)((long)((byte*)ptr50 + (uint)LZ4_NbCommonBytes_6.Invoke(num70)) - (long)ptr51);
													break;
												}
												if (ptr50 < (byte*)ptr48 + -3 && LZ4_read32_2.Invoke(ptr49) == LZ4_read32_2.Invoke(ptr50))
												{
													ptr50 = (byte*)ptr50 + 4;
													ptr49 = (byte*)ptr49 + 4;
												}
												if (ptr50 < (byte*)ptr48 + -1 && (ushort)LZ4_read16_3.Invoke(ptr49) == (ushort)LZ4_read16_3.Invoke(ptr50))
												{
													ptr50 = (byte*)ptr50 + 2;
													ptr49 = (byte*)ptr49 + 2;
												}
												if (ptr50 < ptr48 && (byte)(*(sbyte*)ptr49) == (byte)(*(sbyte*)ptr50))
												{
													ptr50 = (byte*)ptr50 + 1;
												}
												num69 = (int)((long)ptr50 - (long)ptr51);
												break;
											}
											goto IL_15db;
										}
									}
									else
									{
										ptr52 = (byte*)dictStart + (uint)(num56 - lowLimit);
										if ((uint)num56 <= (uint)(dictLimit - 4) && LZ4_read32_2.Invoke(ptr52) == num49)
										{
											ptr53 = (byte*)ptr30 + (uint)(dictLimit - num56);
											if (ptr53 > ptr28)
											{
												ptr53 = ptr28;
											}
											void* intPtr = ptr53;
											sbyte* ptr54 = (sbyte*)ptr52 + 4;
											sbyte* ptr55 = (sbyte*)ptr30 + 4;
											void* ptr56 = intPtr;
											void* ptr57 = ptr54;
											void* ptr58 = ptr55;
											void* ptr59 = ptr58;
											if (ptr58 < (byte*)ptr56 + -7)
											{
												long num71 = LZ4_read_ARCH_5.Invoke(ptr57) ^ LZ4_read_ARCH_5.Invoke(ptr58);
												if (num71 != 0L)
												{
													num72 = LZ4_NbCommonBytes_6.Invoke(num71);
													goto IL_18e2;
												}
												ptr58 = (byte*)ptr58 + 8;
												ptr57 = (byte*)ptr57 + 8;
											}
											while (true)
											{
												if (ptr58 < (byte*)ptr56 + -7)
												{
													long num73 = LZ4_read_ARCH_5.Invoke(ptr57) ^ LZ4_read_ARCH_5.Invoke(ptr58);
													if (num73 == 0L)
													{
														ptr58 = (byte*)ptr58 + 8;
														ptr57 = (byte*)ptr57 + 8;
														continue;
													}
													num72 = (int)((long)((byte*)ptr58 + (uint)LZ4_NbCommonBytes_6.Invoke(num73)) - (long)ptr59);
													break;
												}
												if (ptr58 < (byte*)ptr56 + -3 && LZ4_read32_2.Invoke(ptr57) == LZ4_read32_2.Invoke(ptr58))
												{
													ptr58 = (byte*)ptr58 + 4;
													ptr57 = (byte*)ptr57 + 4;
												}
												if (ptr58 < (byte*)ptr56 + -1 && (ushort)LZ4_read16_3.Invoke(ptr57) == (ushort)LZ4_read16_3.Invoke(ptr58))
												{
													ptr58 = (byte*)ptr58 + 2;
													ptr57 = (byte*)ptr57 + 2;
												}
												if (ptr58 < ptr56 && (byte)(*(sbyte*)ptr57) == (byte)(*(sbyte*)ptr58))
												{
													ptr58 = (byte*)ptr58 + 1;
												}
												num72 = (int)((long)ptr58 - (long)ptr59);
												break;
											}
											goto IL_18e2;
										}
									}
								}
								goto IL_1db5;
								IL_1b3f:
								int num74;
								num57 += num74;
								goto IL_1b56;
								IL_1b56:
								int num83;
								if (num46 != 0)
								{
									void* ptr60 = ptr29;
									void* ptr61 = ptr52;
									void* ptr62 = ptr30;
									void* ptr63 = dictStart;
									void* ptr64 = ptr60;
									void* ptr65 = ptr61;
									void* ptr66 = ptr62;
									int k = 0;
									int num75 = (int)(((long)ptr64 - (long)ptr66 <= (long)ptr63 - (long)ptr65) ? ((long)ptr63 - (long)ptr65) : ((long)ptr64 - (long)ptr66));
									int num82;
									while (true)
									{
										checked
										{
											if (k - num75 > 3)
											{
												int num76 = unchecked(LZ4_read32_2.Invoke((byte*)ptr66 + k + -4) ^ LZ4_read32_2.Invoke((byte*)ptr65 + k + -4));
												if (num76 != 0)
												{
													int num77 = k;
													int num78 = num76;
													int num80;
													if (LZ4_isLittleEndian_4.Invoke() != 0)
													{
														int num79 = num78;
														if (num79 != 0)
														{
															num15 = 31 - llvm_ctlz_i32.Invoke(num79, parameter_1: true);
														}
														num80 = unchecked(31 - num15) >>> 3;
													}
													else
													{
														int num81 = num78;
														if (num81 != 0)
														{
															num16 = llvm_cttz_i32.Invoke(num81, parameter_1: true);
														}
														num80 = num16 >>> 3;
													}
													num82 = num77 - num80;
													break;
												}
												k -= 4;
												continue;
											}
										}
										for (; k > num75 && (byte)((sbyte*)ptr66)[checked(k - 1)] == (byte)((sbyte*)ptr65)[checked(k - 1)]; k = checked(k + -1))
										{
										}
										num82 = k;
										break;
									}
									num83 = num82;
								}
								else
								{
									num83 = 0;
								}
								int num84 = num83;
								num57 = checked(num57 - num84);
								if (num57 > num42)
								{
									num42 = num57;
									num52 = num43 - num56;
									targetLength = num84;
								}
								goto IL_1db5;
								IL_18e2:
								num57 = checked(num72 + 4);
								if ((byte*)ptr30 + num57 != ptr53 || ptr53 >= ptr28)
								{
									goto IL_1b56;
								}
								void* ptr67 = prefixStart;
								sbyte* ptr68 = (sbyte*)ptr30 + num57;
								void* ptr69 = ptr28;
								void* ptr70 = ptr67;
								void* ptr71 = ptr68;
								void* ptr72 = ptr71;
								if (ptr71 < (byte*)ptr69 + -7)
								{
									long num85 = LZ4_read_ARCH_5.Invoke(ptr70) ^ LZ4_read_ARCH_5.Invoke(ptr71);
									if (num85 != 0L)
									{
										num74 = LZ4_NbCommonBytes_6.Invoke(num85);
										goto IL_1b3f;
									}
									ptr71 = (byte*)ptr71 + 8;
									ptr70 = (byte*)ptr70 + 8;
								}
								while (true)
								{
									if (ptr71 < (byte*)ptr69 + -7)
									{
										long num86 = LZ4_read_ARCH_5.Invoke(ptr70) ^ LZ4_read_ARCH_5.Invoke(ptr71);
										if (num86 == 0L)
										{
											ptr71 = (byte*)ptr71 + 8;
											ptr70 = (byte*)ptr70 + 8;
											continue;
										}
										num74 = (int)((long)((byte*)ptr71 + (uint)LZ4_NbCommonBytes_6.Invoke(num86)) - (long)ptr72);
										break;
									}
									if (ptr71 < (byte*)ptr69 + -3 && LZ4_read32_2.Invoke(ptr70) == LZ4_read32_2.Invoke(ptr71))
									{
										ptr71 = (byte*)ptr71 + 4;
										ptr70 = (byte*)ptr70 + 4;
									}
									if (ptr71 < (byte*)ptr69 + -1 && (ushort)LZ4_read16_3.Invoke(ptr70) == (ushort)LZ4_read16_3.Invoke(ptr71))
									{
										ptr71 = (byte*)ptr71 + 2;
										ptr70 = (byte*)ptr70 + 2;
									}
									if (ptr71 < ptr69 && (byte)(*(sbyte*)ptr70) == (byte)(*(sbyte*)ptr71))
									{
										ptr71 = (byte*)ptr71 + 1;
									}
									num74 = (int)((long)ptr71 - (long)ptr72);
									break;
								}
								goto IL_1b3f;
								IL_1db5:
								if (num39 != 0 && num57 == num42 && (uint)(num56 + num42) <= (uint)num43)
								{
									int num87 = 1;
									int num88 = checked(num42 - 4 + 1);
									int num89 = 16;
									int num91;
									for (int l = 0; l < num88; l = checked(l + num91))
									{
										int num90 = (ushort)((short*)chainTable)[(ushort)(short)(num56 + l)];
										num91 = checked(num89++) >> 4;
										if ((uint)num90 > (uint)num87)
										{
											num87 = num90;
											num48 = l;
											num89 = 16;
										}
									}
									if ((uint)num87 > 1u)
									{
										if ((uint)num87 > (uint)num56)
										{
											break;
										}
										num56 -= num87;
										continue;
									}
								}
								int num92 = (ushort)((short*)chainTable)[(ushort)(short)num56];
								if (num40 != 0 && num92 == 1 && num48 == 0)
								{
									int num93 = num56 - 1;
									if (num50 == 0)
									{
										if ((num49 & 0xFFFF) == num49 >>> 16 && (num49 & 0xFF) == num49 >>> 24)
										{
											num50 = 2;
											num51 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr30 + 4, ptr28, num49) + 4L;
										}
										else
										{
											num50 = 1;
										}
									}
									if (num50 == 2 && (uint)num93 >= (uint)num45 && LZ4HC_protectDictEnd.Invoke(dictLimit, num93) != 0)
									{
										int num94 = (((uint)num93 < (uint)dictLimit) ? 1 : 0);
										void* ptr73 = ((num94 == 0) ? ((byte*)prefixStart + (uint)(num93 - dictLimit)) : ((byte*)dictStart + (uint)(num93 - lowLimit)));
										if (LZ4_read32_2.Invoke(ptr73) == num49)
										{
											void* ptr74 = ((num94 == 0) ? ptr28 : ptr33);
											long num95 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr73 + 4, ptr74, num49) + 4L;
											if (num94 != 0 && (byte*)ptr73 + num95 == ptr74)
											{
												num95 += (uint)LZ4HC_countPattern.Invoke(prefixStart, ptr28, LZ4HC_rotatePattern.Invoke(num95, num49));
											}
											long num96 = (uint)LZ4HC_reverseCountPattern.Invoke(ptr73, (num94 == 0) ? prefixStart : dictStart, num49);
											if (num94 == 0 && (byte*)ptr73 + -num96 == prefixStart && (uint)lowLimit < (uint)dictLimit)
											{
												num96 += (uint)LZ4HC_reverseCountPattern.Invoke(ptr33, dictStart, LZ4HC_rotatePattern.Invoke((uint)checked(-unchecked((int)num96)), num49));
											}
											num96 = (uint)(num93 - (((uint)(num93 - (int)num96) <= (uint)num45) ? num45 : (num93 - (int)num96)));
											long num97 = num96 + num95;
											if ((ulong)num97 >= (ulong)num51 && (ulong)num95 <= (ulong)num51)
											{
												int num98 = num93 + (int)num95 - (int)num51;
												num56 = ((LZ4HC_protectDictEnd.Invoke(dictLimit, num98) == 0) ? dictLimit : num98);
												continue;
											}
											int num99 = num93 - (int)num96;
											if (LZ4HC_protectDictEnd.Invoke(dictLimit, num99) == 0)
											{
												num56 = dictLimit;
												continue;
											}
											num56 = num99;
											if (num46 != 0)
											{
												continue;
											}
											long num100 = (((ulong)num97 >= (ulong)num51) ? num51 : num97);
											if ((ulong)num42 < (ulong)num100)
											{
												if ((ulong)((long)ptr30 - (long)prefixStart + (uint)dictLimit - (uint)num56) > 65535uL)
												{
													break;
												}
												num42 = (int)num100;
												num52 = num43 - num56;
											}
											int num101 = (ushort)((short*)chainTable)[(ushort)(short)num56];
											if ((uint)num101 > (uint)num56)
											{
												break;
											}
											num56 -= num101;
											continue;
										}
									}
								}
								num56 -= (ushort)((short*)chainTable)[(ushort)(short)(num56 + num48)];
								continue;
								IL_15db:
								num57 = checked(4 + num69 - num67);
								if (num57 > num42)
								{
									num42 = num57;
									num52 = num43 - num56;
									targetLength = num67;
								}
								goto IL_1db5;
							}
							if (num38 == 1 && num47 > 0 && num44 != 0)
							{
								long num102 = (long)((LZ4HC_CCtx_internal*)dictCtx)->end - (long)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit;
								int num103 = ((int*)dictCtx)[(uint)LZ4HC_hashPtr.Invoke(ptr30)];
								num56 = num103 + num45 - (int)num102;
								if (num103 == 0)
								{
								}
								int num119;
								for (; (uint)(num43 - num56) <= 65535u; num119 = (ushort)((short*)(&((LZ4HC_CCtx_internal*)dictCtx)->chainTable))[(ushort)(short)num103], num103 -= num119, num56 -= num119)
								{
									int num104 = num47;
									num47 = checked(num104 + -1);
									if (num104 == 0)
									{
										break;
									}
									void* ptr75 = (byte*)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit) + (uint)num103;
									if (LZ4_read32_2.Invoke(ptr75) != num49)
									{
										continue;
									}
									void* ptr76 = (byte*)ptr30 + (num102 - (uint)num103);
									if (ptr76 > ptr28)
									{
										ptr76 = ptr28;
									}
									void* intPtr2 = ptr76;
									sbyte* ptr77 = (sbyte*)ptr75 + 4;
									sbyte* ptr78 = (sbyte*)ptr30 + 4;
									void* ptr79 = intPtr2;
									void* ptr80 = ptr77;
									void* ptr81 = ptr78;
									void* ptr82 = ptr81;
									int num106;
									if (ptr81 < (byte*)ptr79 + -7)
									{
										long num105 = LZ4_read_ARCH_5.Invoke(ptr80) ^ LZ4_read_ARCH_5.Invoke(ptr81);
										if (num105 != 0L)
										{
											num106 = LZ4_NbCommonBytes_6.Invoke(num105);
											goto IL_2760;
										}
										ptr81 = (byte*)ptr81 + 8;
										ptr80 = (byte*)ptr80 + 8;
									}
									while (true)
									{
										if (ptr81 < (byte*)ptr79 + -7)
										{
											long num107 = LZ4_read_ARCH_5.Invoke(ptr80) ^ LZ4_read_ARCH_5.Invoke(ptr81);
											if (num107 == 0L)
											{
												ptr81 = (byte*)ptr81 + 8;
												ptr80 = (byte*)ptr80 + 8;
												continue;
											}
											num106 = (int)((long)((byte*)ptr81 + (uint)LZ4_NbCommonBytes_6.Invoke(num107)) - (long)ptr82);
											break;
										}
										if (ptr81 < (byte*)ptr79 + -3 && LZ4_read32_2.Invoke(ptr80) == LZ4_read32_2.Invoke(ptr81))
										{
											ptr81 = (byte*)ptr81 + 4;
											ptr80 = (byte*)ptr80 + 4;
										}
										if (ptr81 < (byte*)ptr79 + -1 && (ushort)LZ4_read16_3.Invoke(ptr80) == (ushort)LZ4_read16_3.Invoke(ptr81))
										{
											ptr81 = (byte*)ptr81 + 2;
											ptr80 = (byte*)ptr80 + 2;
										}
										if (ptr81 < ptr79 && (byte)(*(sbyte*)ptr80) == (byte)(*(sbyte*)ptr81))
										{
											ptr81 = (byte*)ptr81 + 1;
										}
										num106 = (int)((long)ptr81 - (long)ptr82);
										break;
									}
									goto IL_2760;
									IL_2760:
									int num108 = checked(num106 + 4);
									int num117;
									if (num46 != 0)
									{
										void* prefixStart3 = ((LZ4HC_CCtx_internal*)dictCtx)->prefixStart;
										void* ptr83 = ptr29;
										void* ptr84 = ptr75;
										void* ptr85 = ptr30;
										void* ptr86 = prefixStart3;
										void* ptr87 = ptr83;
										void* ptr88 = ptr84;
										void* ptr89 = ptr85;
										int m = 0;
										int num109 = (int)(((long)ptr87 - (long)ptr89 <= (long)ptr86 - (long)ptr88) ? ((long)ptr86 - (long)ptr88) : ((long)ptr87 - (long)ptr89));
										int num116;
										while (true)
										{
											checked
											{
												if (m - num109 > 3)
												{
													int num110 = unchecked(LZ4_read32_2.Invoke((byte*)ptr89 + m + -4) ^ LZ4_read32_2.Invoke((byte*)ptr88 + m + -4));
													if (num110 != 0)
													{
														int num111 = m;
														int num112 = num110;
														int num114;
														if (LZ4_isLittleEndian_4.Invoke() != 0)
														{
															int num113 = num112;
															if (num113 != 0)
															{
																num13 = 31 - llvm_ctlz_i32.Invoke(num113, parameter_1: true);
															}
															num114 = unchecked(31 - num13) >>> 3;
														}
														else
														{
															int num115 = num112;
															if (num115 != 0)
															{
																num14 = llvm_cttz_i32.Invoke(num115, parameter_1: true);
															}
															num114 = num14 >>> 3;
														}
														num116 = num111 - num114;
														break;
													}
													m -= 4;
													continue;
												}
											}
											for (; m > num109 && (byte)((sbyte*)ptr89)[checked(m - 1)] == (byte)((sbyte*)ptr88)[checked(m - 1)]; m = checked(m + -1))
											{
											}
											num116 = m;
											break;
										}
										num117 = num116;
									}
									else
									{
										num117 = 0;
									}
									int num118 = num117;
									num108 = checked(num108 - num118);
									if (num108 > num42)
									{
										num42 = num108;
										num52 = num43 - num56;
										targetLength = num118;
									}
								}
							}
							lZ4HC_match_t6.nbSearches = num42;
							*(int*)(&lZ4HC_match_t6) = num52;
							lZ4HC_match_t6.targetLength = targetLength;
							llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t2, &lZ4HC_match_t6, 12L, isVolatile: false);
							if (lZ4HC_match_t2.nbSearches < 4)
							{
								ptr = (byte*)ptr + 1;
								continue;
							}
							void* ptr90 = ptr;
							llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t, &lZ4HC_match_t2, 12L, isVolatile: false);
							void* ptr223;
							while (true)
							{
								if ((byte*)ptr + lZ4HC_match_t2.nbSearches <= ptr13)
								{
									ptr16 = (byte*)ptr + lZ4HC_match_t2.nbSearches + -2;
									int num120 = num29;
									int num121 = num26;
									int nbSearches2 = lZ4HC_match_t2.nbSearches;
									void* ptr91 = ptr14;
									void* ptr92 = ptr;
									void* ptr93 = ptr16;
									void* ptr94 = ptr11;
									llvm_experimental_noalias_scope_decl.Invoke(null);
									int num122 = 0;
									int num123 = num24;
									int num124 = 0;
									int num125 = num120;
									int num126 = num121;
									int num127 = nbSearches2;
									void* ptr95 = ptr91;
									void* ptr96 = ptr92;
									void* ptr97 = ptr93;
									void* ptr98 = ptr94;
									void* chainTable3 = &((LZ4HC_CCtx_internal*)ptr98)->chainTable;
									void* ptr99 = ptr98;
									void* dictCtx2 = ((LZ4HC_CCtx_internal*)ptr98)->dictCtx;
									void* prefixStart4 = ((LZ4HC_CCtx_internal*)ptr98)->prefixStart;
									int dictLimit3 = ((LZ4HC_CCtx_internal*)ptr98)->dictLimit;
									int num128 = (int)((long)ptr97 - (long)prefixStart4) + dictLimit3;
									int num129 = (((uint)(((LZ4HC_CCtx_internal*)ptr98)->lowLimit + 65536) > (uint)num128) ? 1 : 0);
									int num130 = ((num129 == 0) ? (num128 - 65535) : ((LZ4HC_CCtx_internal*)ptr98)->lowLimit);
									void* dictStart2 = ((LZ4HC_CCtx_internal*)ptr98)->dictStart;
									int lowLimit2 = ((LZ4HC_CCtx_internal*)ptr98)->lowLimit;
									void* ptr100 = (byte*)dictStart2 + (uint)dictLimit3 + (0L - (long)(uint)lowLimit2);
									int num131 = (int)((long)ptr97 - (long)ptr96);
									int num132 = num126;
									int num133 = 0;
									int num134 = LZ4_read32_2.Invoke(ptr97);
									int num135 = 0;
									long num136 = 0L;
									int num137 = 0;
									int targetLength2 = 0;
									void* ptr101 = ptr98;
									void* ptr102 = ptr97;
									void* ptr103 = ptr101;
									void* chainTable4 = &((LZ4HC_CCtx_internal*)ptr103)->chainTable;
									void* ptr104 = ptr103;
									void* prefixStart5 = ((LZ4HC_CCtx_internal*)ptr103)->prefixStart;
									int dictLimit4 = ((LZ4HC_CCtx_internal*)ptr103)->dictLimit;
									int num138 = (int)((long)ptr102 - (long)prefixStart5) + dictLimit4;
									for (int n = ((LZ4HC_CCtx_internal*)ptr103)->nextToUpdate; (uint)n < (uint)num138; n++)
									{
										int num139 = LZ4HC_hashPtr.Invoke((byte*)prefixStart5 + (uint)n + (0L - (long)(uint)dictLimit4));
										long num140 = (uint)(n - ((int*)ptr104)[(uint)num139]);
										if ((ulong)num140 > 65535uL)
										{
											num140 = 65535L;
										}
										((short*)chainTable4)[(ushort)(short)n] = (short)num140;
										((int*)ptr104)[(uint)num139] = n;
									}
									((LZ4HC_CCtx_internal*)ptr103)->nextToUpdate = num138;
									int num141 = ((int*)ptr99)[(uint)LZ4HC_hashPtr.Invoke(ptr97)];
									while ((uint)num141 >= (uint)num130 && num132 > 0)
									{
										int num142 = 0;
										num132 = checked(num132 + -1);
										int num153;
										int num155;
										void* ptr119;
										void* ptr120;
										int num158;
										if (num122 == 0 || (uint)(num128 - num141) >= 8u)
										{
											if ((uint)num141 >= (uint)dictLimit3)
											{
												void* ptr105 = (byte*)prefixStart4 + (uint)(num141 - dictLimit3);
												if ((ushort)LZ4_read16_3.Invoke((byte*)ptr96 + num127 + -1) == (ushort)LZ4_read16_3.Invoke((byte*)ptr105 + -num131 + num127 + -1) && LZ4_read32_2.Invoke(ptr105) == num134)
												{
													int num152;
													if (num131 != 0)
													{
														void* ptr106 = ptr96;
														void* ptr107 = ptr105;
														void* ptr108 = ptr97;
														void* ptr109 = prefixStart4;
														void* ptr110 = ptr106;
														void* ptr111 = ptr107;
														void* ptr112 = ptr108;
														int num143 = 0;
														int num144 = (int)(((long)ptr110 - (long)ptr112 <= (long)ptr109 - (long)ptr111) ? ((long)ptr109 - (long)ptr111) : ((long)ptr110 - (long)ptr112));
														int num151;
														while (true)
														{
															checked
															{
																if (num143 - num144 > 3)
																{
																	int num145 = unchecked(LZ4_read32_2.Invoke((byte*)ptr112 + num143 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr111 + num143 + -4));
																	if (num145 != 0)
																	{
																		int num146 = num143;
																		int num147 = num145;
																		int num149;
																		if (LZ4_isLittleEndian_4.Invoke() != 0)
																		{
																			int num148 = num147;
																			if (num148 != 0)
																			{
																				num11 = 31 - llvm_ctlz_i32.Invoke(num148, parameter_1: true);
																			}
																			num149 = unchecked(31 - num11) >>> 3;
																		}
																		else
																		{
																			int num150 = num147;
																			if (num150 != 0)
																			{
																				num12 = llvm_cttz_i32.Invoke(num150, parameter_1: true);
																			}
																			num149 = num12 >>> 3;
																		}
																		num151 = num146 - num149;
																		break;
																	}
																	num143 -= 4;
																	continue;
																}
															}
															for (; num143 > num144 && (byte)((sbyte*)ptr112)[checked(num143 - 1)] == (byte)((sbyte*)ptr111)[checked(num143 - 1)]; num143 = checked(num143 + -1))
															{
															}
															num151 = num143;
															break;
														}
														num152 = num151;
													}
													else
													{
														num152 = 0;
													}
													num153 = num152;
													sbyte* ptr113 = (sbyte*)ptr105 + 4;
													sbyte* ptr114 = (sbyte*)ptr97 + 4;
													void* ptr115 = ptr95;
													void* ptr116 = ptr113;
													void* ptr117 = ptr114;
													void* ptr118 = ptr117;
													if (ptr117 < (byte*)ptr115 + -7)
													{
														long num154 = LZ4_read_ARCH_5.Invoke(ptr116) ^ LZ4_read_ARCH_5.Invoke(ptr117);
														if (num154 != 0L)
														{
															num155 = LZ4_NbCommonBytes_6.Invoke(num154);
															goto IL_3148;
														}
														ptr117 = (byte*)ptr117 + 8;
														ptr116 = (byte*)ptr116 + 8;
													}
													while (true)
													{
														if (ptr117 < (byte*)ptr115 + -7)
														{
															long num156 = LZ4_read_ARCH_5.Invoke(ptr116) ^ LZ4_read_ARCH_5.Invoke(ptr117);
															if (num156 == 0L)
															{
																ptr117 = (byte*)ptr117 + 8;
																ptr116 = (byte*)ptr116 + 8;
																continue;
															}
															num155 = (int)((long)((byte*)ptr117 + (uint)LZ4_NbCommonBytes_6.Invoke(num156)) - (long)ptr118);
															break;
														}
														if (ptr117 < (byte*)ptr115 + -3 && LZ4_read32_2.Invoke(ptr116) == LZ4_read32_2.Invoke(ptr117))
														{
															ptr117 = (byte*)ptr117 + 4;
															ptr116 = (byte*)ptr116 + 4;
														}
														if (ptr117 < (byte*)ptr115 + -1 && (ushort)LZ4_read16_3.Invoke(ptr116) == (ushort)LZ4_read16_3.Invoke(ptr117))
														{
															ptr117 = (byte*)ptr117 + 2;
															ptr116 = (byte*)ptr116 + 2;
														}
														if (ptr117 < ptr115 && (byte)(*(sbyte*)ptr116) == (byte)(*(sbyte*)ptr117))
														{
															ptr117 = (byte*)ptr117 + 1;
														}
														num155 = (int)((long)ptr117 - (long)ptr118);
														break;
													}
													goto IL_3148;
												}
											}
											else
											{
												ptr119 = (byte*)dictStart2 + (uint)(num141 - lowLimit2);
												if ((uint)num141 <= (uint)(dictLimit3 - 4) && LZ4_read32_2.Invoke(ptr119) == num134)
												{
													ptr120 = (byte*)ptr97 + (uint)(dictLimit3 - num141);
													if (ptr120 > ptr95)
													{
														ptr120 = ptr95;
													}
													void* intPtr3 = ptr120;
													sbyte* ptr121 = (sbyte*)ptr119 + 4;
													sbyte* ptr122 = (sbyte*)ptr97 + 4;
													void* ptr123 = intPtr3;
													void* ptr124 = ptr121;
													void* ptr125 = ptr122;
													void* ptr126 = ptr125;
													if (ptr125 < (byte*)ptr123 + -7)
													{
														long num157 = LZ4_read_ARCH_5.Invoke(ptr124) ^ LZ4_read_ARCH_5.Invoke(ptr125);
														if (num157 != 0L)
														{
															num158 = LZ4_NbCommonBytes_6.Invoke(num157);
															goto IL_3394;
														}
														ptr125 = (byte*)ptr125 + 8;
														ptr124 = (byte*)ptr124 + 8;
													}
													while (true)
													{
														if (ptr125 < (byte*)ptr123 + -7)
														{
															long num159 = LZ4_read_ARCH_5.Invoke(ptr124) ^ LZ4_read_ARCH_5.Invoke(ptr125);
															if (num159 == 0L)
															{
																ptr125 = (byte*)ptr125 + 8;
																ptr124 = (byte*)ptr124 + 8;
																continue;
															}
															num158 = (int)((long)((byte*)ptr125 + (uint)LZ4_NbCommonBytes_6.Invoke(num159)) - (long)ptr126);
															break;
														}
														if (ptr125 < (byte*)ptr123 + -3 && LZ4_read32_2.Invoke(ptr124) == LZ4_read32_2.Invoke(ptr125))
														{
															ptr125 = (byte*)ptr125 + 4;
															ptr124 = (byte*)ptr124 + 4;
														}
														if (ptr125 < (byte*)ptr123 + -1 && (ushort)LZ4_read16_3.Invoke(ptr124) == (ushort)LZ4_read16_3.Invoke(ptr125))
														{
															ptr125 = (byte*)ptr125 + 2;
															ptr124 = (byte*)ptr124 + 2;
														}
														if (ptr125 < ptr123 && (byte)(*(sbyte*)ptr124) == (byte)(*(sbyte*)ptr125))
														{
															ptr125 = (byte*)ptr125 + 1;
														}
														num158 = (int)((long)ptr125 - (long)ptr126);
														break;
													}
													goto IL_3394;
												}
											}
										}
										goto IL_3750;
										IL_3564:
										int num160;
										num142 += num160;
										goto IL_3575;
										IL_3575:
										int num170;
										if (num131 != 0)
										{
											void* ptr127 = ptr96;
											void* ptr128 = ptr119;
											void* ptr129 = ptr97;
											void* ptr130 = dictStart2;
											void* ptr131 = ptr127;
											void* ptr132 = ptr128;
											void* ptr133 = ptr129;
											int num161 = 0;
											int num162 = (int)(((long)ptr131 - (long)ptr133 <= (long)ptr130 - (long)ptr132) ? ((long)ptr130 - (long)ptr132) : ((long)ptr131 - (long)ptr133));
											int num169;
											while (true)
											{
												checked
												{
													if (num161 - num162 > 3)
													{
														int num163 = unchecked(LZ4_read32_2.Invoke((byte*)ptr133 + num161 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr132 + num161 + -4));
														if (num163 != 0)
														{
															int num164 = num161;
															int num165 = num163;
															int num167;
															if (LZ4_isLittleEndian_4.Invoke() != 0)
															{
																int num166 = num165;
																if (num166 != 0)
																{
																	num9 = 31 - llvm_ctlz_i32.Invoke(num166, parameter_1: true);
																}
																num167 = unchecked(31 - num9) >>> 3;
															}
															else
															{
																int num168 = num165;
																if (num168 != 0)
																{
																	num10 = llvm_cttz_i32.Invoke(num168, parameter_1: true);
																}
																num167 = num10 >>> 3;
															}
															num169 = num164 - num167;
															break;
														}
														num161 -= 4;
														continue;
													}
												}
												for (; num161 > num162 && (byte)((sbyte*)ptr133)[checked(num161 - 1)] == (byte)((sbyte*)ptr132)[checked(num161 - 1)]; num161 = checked(num161 + -1))
												{
												}
												num169 = num161;
												break;
											}
											num170 = num169;
										}
										else
										{
											num170 = 0;
										}
										int num171 = num170;
										num142 = checked(num142 - num171);
										if (num142 > num127)
										{
											num127 = num142;
											num137 = num128 - num141;
											targetLength2 = num171;
										}
										goto IL_3750;
										IL_3394:
										num142 = checked(num158 + 4);
										if ((byte*)ptr97 + num142 != ptr120 || ptr120 >= ptr95)
										{
											goto IL_3575;
										}
										void* ptr134 = prefixStart4;
										sbyte* ptr135 = (sbyte*)ptr97 + num142;
										void* ptr136 = ptr95;
										void* ptr137 = ptr134;
										void* ptr138 = ptr135;
										void* ptr139 = ptr138;
										if (ptr138 < (byte*)ptr136 + -7)
										{
											long num172 = LZ4_read_ARCH_5.Invoke(ptr137) ^ LZ4_read_ARCH_5.Invoke(ptr138);
											if (num172 != 0L)
											{
												num160 = LZ4_NbCommonBytes_6.Invoke(num172);
												goto IL_3564;
											}
											ptr138 = (byte*)ptr138 + 8;
											ptr137 = (byte*)ptr137 + 8;
										}
										while (true)
										{
											if (ptr138 < (byte*)ptr136 + -7)
											{
												long num173 = LZ4_read_ARCH_5.Invoke(ptr137) ^ LZ4_read_ARCH_5.Invoke(ptr138);
												if (num173 == 0L)
												{
													ptr138 = (byte*)ptr138 + 8;
													ptr137 = (byte*)ptr137 + 8;
													continue;
												}
												num160 = (int)((long)((byte*)ptr138 + (uint)LZ4_NbCommonBytes_6.Invoke(num173)) - (long)ptr139);
												break;
											}
											if (ptr138 < (byte*)ptr136 + -3 && LZ4_read32_2.Invoke(ptr137) == LZ4_read32_2.Invoke(ptr138))
											{
												ptr138 = (byte*)ptr138 + 4;
												ptr137 = (byte*)ptr137 + 4;
											}
											if (ptr138 < (byte*)ptr136 + -1 && (ushort)LZ4_read16_3.Invoke(ptr137) == (ushort)LZ4_read16_3.Invoke(ptr138))
											{
												ptr138 = (byte*)ptr138 + 2;
												ptr137 = (byte*)ptr137 + 2;
											}
											if (ptr138 < ptr136 && (byte)(*(sbyte*)ptr137) == (byte)(*(sbyte*)ptr138))
											{
												ptr138 = (byte*)ptr138 + 1;
											}
											num160 = (int)((long)ptr138 - (long)ptr139);
											break;
										}
										goto IL_3564;
										IL_3750:
										if (num124 != 0 && num142 == num127 && (uint)(num141 + num127) <= (uint)num128)
										{
											int num174 = 1;
											int num175 = checked(num127 - 4 + 1);
											int num176 = 16;
											int num179;
											for (int num177 = 0; num177 < num175; num177 = checked(num177 + num179))
											{
												int num178 = (ushort)((short*)chainTable3)[(ushort)(short)(num141 + num177)];
												num179 = checked(num176++) >> 4;
												if ((uint)num178 > (uint)num174)
												{
													num174 = num178;
													num133 = num177;
													num176 = 16;
												}
											}
											if ((uint)num174 > 1u)
											{
												if ((uint)num174 > (uint)num141)
												{
													break;
												}
												num141 -= num174;
												continue;
											}
										}
										int num180 = (ushort)((short*)chainTable3)[(ushort)(short)num141];
										if (num125 != 0 && num180 == 1 && num133 == 0)
										{
											int num181 = num141 - 1;
											if (num135 == 0)
											{
												if ((num134 & 0xFFFF) == num134 >>> 16 && (num134 & 0xFF) == num134 >>> 24)
												{
													num135 = 2;
													num136 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr97 + 4, ptr95, num134) + 4L;
												}
												else
												{
													num135 = 1;
												}
											}
											if (num135 == 2 && (uint)num181 >= (uint)num130 && LZ4HC_protectDictEnd.Invoke(dictLimit3, num181) != 0)
											{
												int num182 = (((uint)num181 < (uint)dictLimit3) ? 1 : 0);
												void* ptr140 = ((num182 == 0) ? ((byte*)prefixStart4 + (uint)(num181 - dictLimit3)) : ((byte*)dictStart2 + (uint)(num181 - lowLimit2)));
												if (LZ4_read32_2.Invoke(ptr140) == num134)
												{
													void* ptr141 = ((num182 == 0) ? ptr95 : ptr100);
													long num183 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr140 + 4, ptr141, num134) + 4L;
													if (num182 != 0 && (byte*)ptr140 + num183 == ptr141)
													{
														num183 += (uint)LZ4HC_countPattern.Invoke(prefixStart4, ptr95, LZ4HC_rotatePattern.Invoke(num183, num134));
													}
													long num184 = (uint)LZ4HC_reverseCountPattern.Invoke(ptr140, (num182 == 0) ? prefixStart4 : dictStart2, num134);
													if (num182 == 0 && (byte*)ptr140 + -num184 == prefixStart4 && (uint)lowLimit2 < (uint)dictLimit3)
													{
														num184 += (uint)LZ4HC_reverseCountPattern.Invoke(ptr100, dictStart2, LZ4HC_rotatePattern.Invoke((uint)checked(-unchecked((int)num184)), num134));
													}
													num184 = (uint)(num181 - (((uint)(num181 - (int)num184) <= (uint)num130) ? num130 : (num181 - (int)num184)));
													long num185 = num184 + num183;
													if ((ulong)num185 >= (ulong)num136 && (ulong)num183 <= (ulong)num136)
													{
														int num186 = num181 + (int)num183 - (int)num136;
														num141 = ((LZ4HC_protectDictEnd.Invoke(dictLimit3, num186) == 0) ? dictLimit3 : num186);
														continue;
													}
													int num187 = num181 - (int)num184;
													if (LZ4HC_protectDictEnd.Invoke(dictLimit3, num187) == 0)
													{
														num141 = dictLimit3;
														continue;
													}
													num141 = num187;
													if (num131 != 0)
													{
														continue;
													}
													long num188 = (((ulong)num185 >= (ulong)num136) ? num136 : num185);
													if ((ulong)num127 < (ulong)num188)
													{
														if ((ulong)((long)ptr97 - (long)prefixStart4 + (uint)dictLimit3 - (uint)num141) > 65535uL)
														{
															break;
														}
														num127 = (int)num188;
														num137 = num128 - num141;
													}
													int num189 = (ushort)((short*)chainTable3)[(ushort)(short)num141];
													if ((uint)num189 > (uint)num141)
													{
														break;
													}
													num141 -= num189;
													continue;
												}
											}
										}
										num141 -= (ushort)((short*)chainTable3)[(ushort)(short)(num141 + num133)];
										continue;
										IL_3148:
										num142 = checked(4 + num155 - num153);
										if (num142 > num127)
										{
											num127 = num142;
											num137 = num128 - num141;
											targetLength2 = num153;
										}
										goto IL_3750;
									}
									if (num123 == 1 && num132 > 0 && num129 != 0)
									{
										long num190 = (long)((LZ4HC_CCtx_internal*)dictCtx2)->end - (long)((LZ4HC_CCtx_internal*)dictCtx2)->prefixStart + (uint)((LZ4HC_CCtx_internal*)dictCtx2)->dictLimit;
										int num191 = ((int*)dictCtx2)[(uint)LZ4HC_hashPtr.Invoke(ptr97)];
										num141 = num191 + num130 - (int)num190;
										if (num191 == 0)
										{
										}
										int num208;
										for (; (uint)(num128 - num141) <= 65535u; num208 = (ushort)((short*)(&((LZ4HC_CCtx_internal*)dictCtx2)->chainTable))[(ushort)(short)num191], num191 -= num208, num141 -= num208)
										{
											int num192 = num132;
											num132 = checked(num192 + -1);
											if (num192 == 0)
											{
												break;
											}
											void* ptr142 = (byte*)((LZ4HC_CCtx_internal*)dictCtx2)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx2)->dictLimit) + (uint)num191;
											if (LZ4_read32_2.Invoke(ptr142) != num134)
											{
												continue;
											}
											void* ptr143 = (byte*)ptr97 + (num190 - (uint)num191);
											if (ptr143 > ptr95)
											{
												ptr143 = ptr95;
											}
											void* intPtr4 = ptr143;
											sbyte* ptr144 = (sbyte*)ptr142 + 4;
											sbyte* ptr145 = (sbyte*)ptr97 + 4;
											void* ptr146 = intPtr4;
											void* ptr147 = ptr144;
											void* ptr148 = ptr145;
											void* ptr149 = ptr148;
											int num194;
											if (ptr148 < (byte*)ptr146 + -7)
											{
												long num193 = LZ4_read_ARCH_5.Invoke(ptr147) ^ LZ4_read_ARCH_5.Invoke(ptr148);
												if (num193 != 0L)
												{
													num194 = LZ4_NbCommonBytes_6.Invoke(num193);
													goto IL_3f5a;
												}
												ptr148 = (byte*)ptr148 + 8;
												ptr147 = (byte*)ptr147 + 8;
											}
											while (true)
											{
												if (ptr148 < (byte*)ptr146 + -7)
												{
													long num195 = LZ4_read_ARCH_5.Invoke(ptr147) ^ LZ4_read_ARCH_5.Invoke(ptr148);
													if (num195 == 0L)
													{
														ptr148 = (byte*)ptr148 + 8;
														ptr147 = (byte*)ptr147 + 8;
														continue;
													}
													num194 = (int)((long)((byte*)ptr148 + (uint)LZ4_NbCommonBytes_6.Invoke(num195)) - (long)ptr149);
													break;
												}
												if (ptr148 < (byte*)ptr146 + -3 && LZ4_read32_2.Invoke(ptr147) == LZ4_read32_2.Invoke(ptr148))
												{
													ptr148 = (byte*)ptr148 + 4;
													ptr147 = (byte*)ptr147 + 4;
												}
												if (ptr148 < (byte*)ptr146 + -1 && (ushort)LZ4_read16_3.Invoke(ptr147) == (ushort)LZ4_read16_3.Invoke(ptr148))
												{
													ptr148 = (byte*)ptr148 + 2;
													ptr147 = (byte*)ptr147 + 2;
												}
												if (ptr148 < ptr146 && (byte)(*(sbyte*)ptr147) == (byte)(*(sbyte*)ptr148))
												{
													ptr148 = (byte*)ptr148 + 1;
												}
												num194 = (int)((long)ptr148 - (long)ptr149);
												break;
											}
											goto IL_3f5a;
											IL_3f5a:
											int num196 = checked(num194 + 4);
											int num206;
											if (num131 != 0)
											{
												void* prefixStart6 = ((LZ4HC_CCtx_internal*)dictCtx2)->prefixStart;
												void* ptr150 = ptr96;
												void* ptr151 = ptr142;
												void* ptr152 = ptr97;
												void* ptr153 = prefixStart6;
												void* ptr154 = ptr150;
												void* ptr155 = ptr151;
												void* ptr156 = ptr152;
												int num197 = 0;
												int num198 = (int)(((long)ptr154 - (long)ptr156 <= (long)ptr153 - (long)ptr155) ? ((long)ptr153 - (long)ptr155) : ((long)ptr154 - (long)ptr156));
												int num205;
												while (true)
												{
													checked
													{
														if (num197 - num198 > 3)
														{
															int num199 = unchecked(LZ4_read32_2.Invoke((byte*)ptr156 + num197 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr155 + num197 + -4));
															if (num199 != 0)
															{
																int num200 = num197;
																int num201 = num199;
																int num203;
																if (LZ4_isLittleEndian_4.Invoke() != 0)
																{
																	int num202 = num201;
																	if (num202 != 0)
																	{
																		num7 = 31 - llvm_ctlz_i32.Invoke(num202, parameter_1: true);
																	}
																	num203 = unchecked(31 - num7) >>> 3;
																}
																else
																{
																	int num204 = num201;
																	if (num204 != 0)
																	{
																		num8 = llvm_cttz_i32.Invoke(num204, parameter_1: true);
																	}
																	num203 = num8 >>> 3;
																}
																num205 = num200 - num203;
																break;
															}
															num197 -= 4;
															continue;
														}
													}
													for (; num197 > num198 && (byte)((sbyte*)ptr156)[checked(num197 - 1)] == (byte)((sbyte*)ptr155)[checked(num197 - 1)]; num197 = checked(num197 + -1))
													{
													}
													num205 = num197;
													break;
												}
												num206 = num205;
											}
											else
											{
												num206 = 0;
											}
											int num207 = num206;
											num196 = checked(num196 - num207);
											if (num196 > num127)
											{
												num127 = num196;
												num137 = num128 - num141;
												targetLength2 = num207;
											}
										}
									}
									lZ4HC_match_t7.nbSearches = num127;
									*(int*)(&lZ4HC_match_t7) = num137;
									lZ4HC_match_t7.targetLength = targetLength2;
									llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t3, &lZ4HC_match_t7, 12L, isVolatile: false);
									ptr16 = (byte*)ptr16 + lZ4HC_match_t3.targetLength;
								}
								else
								{
									llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t3, &lZ4HC_match_t5, 12L, isVolatile: false);
								}
								if (lZ4HC_match_t3.nbSearches <= lZ4HC_match_t2.nbSearches)
								{
									break;
								}
								if (ptr90 < ptr && ptr16 < (byte*)ptr + lZ4HC_match_t.nbSearches)
								{
									ptr = ptr90;
									llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t2, &lZ4HC_match_t, 12L, isVolatile: false);
								}
								if ((long)ptr16 - (long)ptr < 3L)
								{
									ptr = ptr16;
									llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t2, &lZ4HC_match_t3, 12L, isVolatile: false);
									continue;
								}
								while (true)
								{
									if ((long)ptr16 - (long)ptr < 18L)
									{
										int num209 = lZ4HC_match_t2.nbSearches;
										if (num209 > 18)
										{
											num209 = 18;
										}
										checked
										{
											if (unchecked((byte*)ptr + num209 > (byte*)ptr16 + lZ4HC_match_t3.nbSearches + -4))
											{
												num209 = unchecked((int)((long)ptr16 - (long)ptr)) + lZ4HC_match_t3.nbSearches - 4;
											}
											int num210 = num209 - unchecked((int)((long)ptr16 - (long)ptr));
											if (num210 > 0)
											{
												ptr16 = unchecked((byte*)ptr16) + num210;
												lZ4HC_match_t3.nbSearches -= num210;
											}
										}
									}
									if ((byte*)ptr16 + lZ4HC_match_t3.nbSearches <= ptr13)
									{
										ptr17 = (byte*)ptr16 + lZ4HC_match_t3.nbSearches + -3;
										int num211 = num29;
										int num212 = num26;
										int nbSearches3 = lZ4HC_match_t3.nbSearches;
										void* ptr157 = ptr14;
										void* ptr158 = ptr16;
										void* ptr159 = ptr17;
										void* ptr160 = ptr11;
										llvm_experimental_noalias_scope_decl.Invoke(null);
										int num213 = 0;
										int num214 = num24;
										int num215 = 0;
										int num216 = num211;
										int num217 = num212;
										int num218 = nbSearches3;
										void* ptr161 = ptr157;
										void* ptr162 = ptr158;
										void* ptr163 = ptr159;
										void* ptr164 = ptr160;
										void* chainTable5 = &((LZ4HC_CCtx_internal*)ptr164)->chainTable;
										void* ptr165 = ptr164;
										void* dictCtx3 = ((LZ4HC_CCtx_internal*)ptr164)->dictCtx;
										void* prefixStart7 = ((LZ4HC_CCtx_internal*)ptr164)->prefixStart;
										int dictLimit5 = ((LZ4HC_CCtx_internal*)ptr164)->dictLimit;
										int num219 = (int)((long)ptr163 - (long)prefixStart7) + dictLimit5;
										int num220 = (((uint)(((LZ4HC_CCtx_internal*)ptr164)->lowLimit + 65536) > (uint)num219) ? 1 : 0);
										int num221 = ((num220 == 0) ? (num219 - 65535) : ((LZ4HC_CCtx_internal*)ptr164)->lowLimit);
										void* dictStart3 = ((LZ4HC_CCtx_internal*)ptr164)->dictStart;
										int lowLimit3 = ((LZ4HC_CCtx_internal*)ptr164)->lowLimit;
										void* ptr166 = (byte*)dictStart3 + (uint)dictLimit5 + (0L - (long)(uint)lowLimit3);
										int num222 = (int)((long)ptr163 - (long)ptr162);
										int num223 = num217;
										int num224 = 0;
										int num225 = LZ4_read32_2.Invoke(ptr163);
										int num226 = 0;
										long num227 = 0L;
										int num228 = 0;
										int targetLength3 = 0;
										void* ptr167 = ptr164;
										void* ptr168 = ptr163;
										void* ptr169 = ptr167;
										void* chainTable6 = &((LZ4HC_CCtx_internal*)ptr169)->chainTable;
										void* ptr170 = ptr169;
										void* prefixStart8 = ((LZ4HC_CCtx_internal*)ptr169)->prefixStart;
										int dictLimit6 = ((LZ4HC_CCtx_internal*)ptr169)->dictLimit;
										int num229 = (int)((long)ptr168 - (long)prefixStart8) + dictLimit6;
										for (int num230 = ((LZ4HC_CCtx_internal*)ptr169)->nextToUpdate; (uint)num230 < (uint)num229; num230++)
										{
											int num231 = LZ4HC_hashPtr.Invoke((byte*)prefixStart8 + (uint)num230 + (0L - (long)(uint)dictLimit6));
											long num232 = (uint)(num230 - ((int*)ptr170)[(uint)num231]);
											if ((ulong)num232 > 65535uL)
											{
												num232 = 65535L;
											}
											((short*)chainTable6)[(ushort)(short)num230] = (short)num232;
											((int*)ptr170)[(uint)num231] = num230;
										}
										((LZ4HC_CCtx_internal*)ptr169)->nextToUpdate = num229;
										int num233 = ((int*)ptr165)[(uint)LZ4HC_hashPtr.Invoke(ptr163)];
										while ((uint)num233 >= (uint)num221 && num223 > 0)
										{
											int num234 = 0;
											num223 = checked(num223 + -1);
											int num245;
											int num247;
											void* ptr185;
											void* ptr186;
											int num250;
											if (num213 == 0 || (uint)(num219 - num233) >= 8u)
											{
												if ((uint)num233 >= (uint)dictLimit5)
												{
													void* ptr171 = (byte*)prefixStart7 + (uint)(num233 - dictLimit5);
													if ((ushort)LZ4_read16_3.Invoke((byte*)ptr162 + num218 + -1) == (ushort)LZ4_read16_3.Invoke((byte*)ptr171 + -num222 + num218 + -1) && LZ4_read32_2.Invoke(ptr171) == num225)
													{
														int num244;
														if (num222 != 0)
														{
															void* ptr172 = ptr162;
															void* ptr173 = ptr171;
															void* ptr174 = ptr163;
															void* ptr175 = prefixStart7;
															void* ptr176 = ptr172;
															void* ptr177 = ptr173;
															void* ptr178 = ptr174;
															int num235 = 0;
															int num236 = (int)(((long)ptr176 - (long)ptr178 <= (long)ptr175 - (long)ptr177) ? ((long)ptr175 - (long)ptr177) : ((long)ptr176 - (long)ptr178));
															int num243;
															while (true)
															{
																checked
																{
																	if (num235 - num236 > 3)
																	{
																		int num237 = unchecked(LZ4_read32_2.Invoke((byte*)ptr178 + num235 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr177 + num235 + -4));
																		if (num237 != 0)
																		{
																			int num238 = num235;
																			int num239 = num237;
																			int num241;
																			if (LZ4_isLittleEndian_4.Invoke() != 0)
																			{
																				int num240 = num239;
																				if (num240 != 0)
																				{
																					num5 = 31 - llvm_ctlz_i32.Invoke(num240, parameter_1: true);
																				}
																				num241 = unchecked(31 - num5) >>> 3;
																			}
																			else
																			{
																				int num242 = num239;
																				if (num242 != 0)
																				{
																					num6 = llvm_cttz_i32.Invoke(num242, parameter_1: true);
																				}
																				num241 = num6 >>> 3;
																			}
																			num243 = num238 - num241;
																			break;
																		}
																		num235 -= 4;
																		continue;
																	}
																}
																for (; num235 > num236 && (byte)((sbyte*)ptr178)[checked(num235 - 1)] == (byte)((sbyte*)ptr177)[checked(num235 - 1)]; num235 = checked(num235 + -1))
																{
																}
																num243 = num235;
																break;
															}
															num244 = num243;
														}
														else
														{
															num244 = 0;
														}
														num245 = num244;
														sbyte* ptr179 = (sbyte*)ptr171 + 4;
														sbyte* ptr180 = (sbyte*)ptr163 + 4;
														void* ptr181 = ptr161;
														void* ptr182 = ptr179;
														void* ptr183 = ptr180;
														void* ptr184 = ptr183;
														if (ptr183 < (byte*)ptr181 + -7)
														{
															long num246 = LZ4_read_ARCH_5.Invoke(ptr182) ^ LZ4_read_ARCH_5.Invoke(ptr183);
															if (num246 != 0L)
															{
																num247 = LZ4_NbCommonBytes_6.Invoke(num246);
																goto IL_4f59;
															}
															ptr183 = (byte*)ptr183 + 8;
															ptr182 = (byte*)ptr182 + 8;
														}
														while (true)
														{
															if (ptr183 < (byte*)ptr181 + -7)
															{
																long num248 = LZ4_read_ARCH_5.Invoke(ptr182) ^ LZ4_read_ARCH_5.Invoke(ptr183);
																if (num248 == 0L)
																{
																	ptr183 = (byte*)ptr183 + 8;
																	ptr182 = (byte*)ptr182 + 8;
																	continue;
																}
																num247 = (int)((long)((byte*)ptr183 + (uint)LZ4_NbCommonBytes_6.Invoke(num248)) - (long)ptr184);
																break;
															}
															if (ptr183 < (byte*)ptr181 + -3 && LZ4_read32_2.Invoke(ptr182) == LZ4_read32_2.Invoke(ptr183))
															{
																ptr183 = (byte*)ptr183 + 4;
																ptr182 = (byte*)ptr182 + 4;
															}
															if (ptr183 < (byte*)ptr181 + -1 && (ushort)LZ4_read16_3.Invoke(ptr182) == (ushort)LZ4_read16_3.Invoke(ptr183))
															{
																ptr183 = (byte*)ptr183 + 2;
																ptr182 = (byte*)ptr182 + 2;
															}
															if (ptr183 < ptr181 && (byte)(*(sbyte*)ptr182) == (byte)(*(sbyte*)ptr183))
															{
																ptr183 = (byte*)ptr183 + 1;
															}
															num247 = (int)((long)ptr183 - (long)ptr184);
															break;
														}
														goto IL_4f59;
													}
												}
												else
												{
													ptr185 = (byte*)dictStart3 + (uint)(num233 - lowLimit3);
													if ((uint)num233 <= (uint)(dictLimit5 - 4) && LZ4_read32_2.Invoke(ptr185) == num225)
													{
														ptr186 = (byte*)ptr163 + (uint)(dictLimit5 - num233);
														if (ptr186 > ptr161)
														{
															ptr186 = ptr161;
														}
														void* intPtr5 = ptr186;
														sbyte* ptr187 = (sbyte*)ptr185 + 4;
														sbyte* ptr188 = (sbyte*)ptr163 + 4;
														void* ptr189 = intPtr5;
														void* ptr190 = ptr187;
														void* ptr191 = ptr188;
														void* ptr192 = ptr191;
														if (ptr191 < (byte*)ptr189 + -7)
														{
															long num249 = LZ4_read_ARCH_5.Invoke(ptr190) ^ LZ4_read_ARCH_5.Invoke(ptr191);
															if (num249 != 0L)
															{
																num250 = LZ4_NbCommonBytes_6.Invoke(num249);
																goto IL_51a5;
															}
															ptr191 = (byte*)ptr191 + 8;
															ptr190 = (byte*)ptr190 + 8;
														}
														while (true)
														{
															if (ptr191 < (byte*)ptr189 + -7)
															{
																long num251 = LZ4_read_ARCH_5.Invoke(ptr190) ^ LZ4_read_ARCH_5.Invoke(ptr191);
																if (num251 == 0L)
																{
																	ptr191 = (byte*)ptr191 + 8;
																	ptr190 = (byte*)ptr190 + 8;
																	continue;
																}
																num250 = (int)((long)((byte*)ptr191 + (uint)LZ4_NbCommonBytes_6.Invoke(num251)) - (long)ptr192);
																break;
															}
															if (ptr191 < (byte*)ptr189 + -3 && LZ4_read32_2.Invoke(ptr190) == LZ4_read32_2.Invoke(ptr191))
															{
																ptr191 = (byte*)ptr191 + 4;
																ptr190 = (byte*)ptr190 + 4;
															}
															if (ptr191 < (byte*)ptr189 + -1 && (ushort)LZ4_read16_3.Invoke(ptr190) == (ushort)LZ4_read16_3.Invoke(ptr191))
															{
																ptr191 = (byte*)ptr191 + 2;
																ptr190 = (byte*)ptr190 + 2;
															}
															if (ptr191 < ptr189 && (byte)(*(sbyte*)ptr190) == (byte)(*(sbyte*)ptr191))
															{
																ptr191 = (byte*)ptr191 + 1;
															}
															num250 = (int)((long)ptr191 - (long)ptr192);
															break;
														}
														goto IL_51a5;
													}
												}
											}
											goto IL_5561;
											IL_5375:
											int num252;
											num234 += num252;
											goto IL_5386;
											IL_5386:
											int num262;
											if (num222 != 0)
											{
												void* ptr193 = ptr162;
												void* ptr194 = ptr185;
												void* ptr195 = ptr163;
												void* ptr196 = dictStart3;
												void* ptr197 = ptr193;
												void* ptr198 = ptr194;
												void* ptr199 = ptr195;
												int num253 = 0;
												int num254 = (int)(((long)ptr197 - (long)ptr199 <= (long)ptr196 - (long)ptr198) ? ((long)ptr196 - (long)ptr198) : ((long)ptr197 - (long)ptr199));
												int num261;
												while (true)
												{
													checked
													{
														if (num253 - num254 > 3)
														{
															int num255 = unchecked(LZ4_read32_2.Invoke((byte*)ptr199 + num253 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr198 + num253 + -4));
															if (num255 != 0)
															{
																int num256 = num253;
																int num257 = num255;
																int num259;
																if (LZ4_isLittleEndian_4.Invoke() != 0)
																{
																	int num258 = num257;
																	if (num258 != 0)
																	{
																		num3 = 31 - llvm_ctlz_i32.Invoke(num258, parameter_1: true);
																	}
																	num259 = unchecked(31 - num3) >>> 3;
																}
																else
																{
																	int num260 = num257;
																	if (num260 != 0)
																	{
																		num4 = llvm_cttz_i32.Invoke(num260, parameter_1: true);
																	}
																	num259 = num4 >>> 3;
																}
																num261 = num256 - num259;
																break;
															}
															num253 -= 4;
															continue;
														}
													}
													for (; num253 > num254 && (byte)((sbyte*)ptr199)[checked(num253 - 1)] == (byte)((sbyte*)ptr198)[checked(num253 - 1)]; num253 = checked(num253 + -1))
													{
													}
													num261 = num253;
													break;
												}
												num262 = num261;
											}
											else
											{
												num262 = 0;
											}
											int num263 = num262;
											num234 = checked(num234 - num263);
											if (num234 > num218)
											{
												num218 = num234;
												num228 = num219 - num233;
												targetLength3 = num263;
											}
											goto IL_5561;
											IL_51a5:
											num234 = checked(num250 + 4);
											if ((byte*)ptr163 + num234 != ptr186 || ptr186 >= ptr161)
											{
												goto IL_5386;
											}
											void* ptr200 = prefixStart7;
											sbyte* ptr201 = (sbyte*)ptr163 + num234;
											void* ptr202 = ptr161;
											void* ptr203 = ptr200;
											void* ptr204 = ptr201;
											void* ptr205 = ptr204;
											if (ptr204 < (byte*)ptr202 + -7)
											{
												long num264 = LZ4_read_ARCH_5.Invoke(ptr203) ^ LZ4_read_ARCH_5.Invoke(ptr204);
												if (num264 != 0L)
												{
													num252 = LZ4_NbCommonBytes_6.Invoke(num264);
													goto IL_5375;
												}
												ptr204 = (byte*)ptr204 + 8;
												ptr203 = (byte*)ptr203 + 8;
											}
											while (true)
											{
												if (ptr204 < (byte*)ptr202 + -7)
												{
													long num265 = LZ4_read_ARCH_5.Invoke(ptr203) ^ LZ4_read_ARCH_5.Invoke(ptr204);
													if (num265 == 0L)
													{
														ptr204 = (byte*)ptr204 + 8;
														ptr203 = (byte*)ptr203 + 8;
														continue;
													}
													num252 = (int)((long)((byte*)ptr204 + (uint)LZ4_NbCommonBytes_6.Invoke(num265)) - (long)ptr205);
													break;
												}
												if (ptr204 < (byte*)ptr202 + -3 && LZ4_read32_2.Invoke(ptr203) == LZ4_read32_2.Invoke(ptr204))
												{
													ptr204 = (byte*)ptr204 + 4;
													ptr203 = (byte*)ptr203 + 4;
												}
												if (ptr204 < (byte*)ptr202 + -1 && (ushort)LZ4_read16_3.Invoke(ptr203) == (ushort)LZ4_read16_3.Invoke(ptr204))
												{
													ptr204 = (byte*)ptr204 + 2;
													ptr203 = (byte*)ptr203 + 2;
												}
												if (ptr204 < ptr202 && (byte)(*(sbyte*)ptr203) == (byte)(*(sbyte*)ptr204))
												{
													ptr204 = (byte*)ptr204 + 1;
												}
												num252 = (int)((long)ptr204 - (long)ptr205);
												break;
											}
											goto IL_5375;
											IL_5561:
											if (num215 != 0 && num234 == num218 && (uint)(num233 + num218) <= (uint)num219)
											{
												int num266 = 1;
												int num267 = checked(num218 - 4 + 1);
												int num268 = 16;
												int num271;
												for (int num269 = 0; num269 < num267; num269 = checked(num269 + num271))
												{
													int num270 = (ushort)((short*)chainTable5)[(ushort)(short)(num233 + num269)];
													num271 = checked(num268++) >> 4;
													if ((uint)num270 > (uint)num266)
													{
														num266 = num270;
														num224 = num269;
														num268 = 16;
													}
												}
												if ((uint)num266 > 1u)
												{
													if ((uint)num266 > (uint)num233)
													{
														break;
													}
													num233 -= num266;
													continue;
												}
											}
											int num272 = (ushort)((short*)chainTable5)[(ushort)(short)num233];
											if (num216 != 0 && num272 == 1 && num224 == 0)
											{
												int num273 = num233 - 1;
												if (num226 == 0)
												{
													if ((num225 & 0xFFFF) == num225 >>> 16 && (num225 & 0xFF) == num225 >>> 24)
													{
														num226 = 2;
														num227 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr163 + 4, ptr161, num225) + 4L;
													}
													else
													{
														num226 = 1;
													}
												}
												if (num226 == 2 && (uint)num273 >= (uint)num221 && LZ4HC_protectDictEnd.Invoke(dictLimit5, num273) != 0)
												{
													int num274 = (((uint)num273 < (uint)dictLimit5) ? 1 : 0);
													void* ptr206 = ((num274 == 0) ? ((byte*)prefixStart7 + (uint)(num273 - dictLimit5)) : ((byte*)dictStart3 + (uint)(num273 - lowLimit3)));
													if (LZ4_read32_2.Invoke(ptr206) == num225)
													{
														void* ptr207 = ((num274 == 0) ? ptr161 : ptr166);
														long num275 = (long)(uint)LZ4HC_countPattern.Invoke((byte*)ptr206 + 4, ptr207, num225) + 4L;
														if (num274 != 0 && (byte*)ptr206 + num275 == ptr207)
														{
															num275 += (uint)LZ4HC_countPattern.Invoke(prefixStart7, ptr161, LZ4HC_rotatePattern.Invoke(num275, num225));
														}
														long num276 = (uint)LZ4HC_reverseCountPattern.Invoke(ptr206, (num274 == 0) ? prefixStart7 : dictStart3, num225);
														if (num274 == 0 && (byte*)ptr206 + -num276 == prefixStart7 && (uint)lowLimit3 < (uint)dictLimit5)
														{
															num276 += (uint)LZ4HC_reverseCountPattern.Invoke(ptr166, dictStart3, LZ4HC_rotatePattern.Invoke((uint)checked(-unchecked((int)num276)), num225));
														}
														num276 = (uint)(num273 - (((uint)(num273 - (int)num276) <= (uint)num221) ? num221 : (num273 - (int)num276)));
														long num277 = num276 + num275;
														if ((ulong)num277 >= (ulong)num227 && (ulong)num275 <= (ulong)num227)
														{
															int num278 = num273 + (int)num275 - (int)num227;
															num233 = ((LZ4HC_protectDictEnd.Invoke(dictLimit5, num278) == 0) ? dictLimit5 : num278);
															continue;
														}
														int num279 = num273 - (int)num276;
														if (LZ4HC_protectDictEnd.Invoke(dictLimit5, num279) == 0)
														{
															num233 = dictLimit5;
															continue;
														}
														num233 = num279;
														if (num222 != 0)
														{
															continue;
														}
														long num280 = (((ulong)num277 >= (ulong)num227) ? num227 : num277);
														if ((ulong)num218 < (ulong)num280)
														{
															if ((ulong)((long)ptr163 - (long)prefixStart7 + (uint)dictLimit5 - (uint)num233) > 65535uL)
															{
																break;
															}
															num218 = (int)num280;
															num228 = num219 - num233;
														}
														int num281 = (ushort)((short*)chainTable5)[(ushort)(short)num233];
														if ((uint)num281 > (uint)num233)
														{
															break;
														}
														num233 -= num281;
														continue;
													}
												}
											}
											num233 -= (ushort)((short*)chainTable5)[(ushort)(short)(num233 + num224)];
											continue;
											IL_4f59:
											num234 = checked(4 + num247 - num245);
											if (num234 > num218)
											{
												num218 = num234;
												num228 = num219 - num233;
												targetLength3 = num245;
											}
											goto IL_5561;
										}
										if (num214 == 1 && num223 > 0 && num220 != 0)
										{
											long num282 = (long)((LZ4HC_CCtx_internal*)dictCtx3)->end - (long)((LZ4HC_CCtx_internal*)dictCtx3)->prefixStart + (uint)((LZ4HC_CCtx_internal*)dictCtx3)->dictLimit;
											int num283 = ((int*)dictCtx3)[(uint)LZ4HC_hashPtr.Invoke(ptr163)];
											num233 = num283 + num221 - (int)num282;
											if (num283 == 0)
											{
											}
											int num300;
											for (; (uint)(num219 - num233) <= 65535u; num300 = (ushort)((short*)(&((LZ4HC_CCtx_internal*)dictCtx3)->chainTable))[(ushort)(short)num283], num283 -= num300, num233 -= num300)
											{
												int num284 = num223;
												num223 = checked(num284 + -1);
												if (num284 == 0)
												{
													break;
												}
												void* ptr208 = (byte*)((LZ4HC_CCtx_internal*)dictCtx3)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx3)->dictLimit) + (uint)num283;
												if (LZ4_read32_2.Invoke(ptr208) != num225)
												{
													continue;
												}
												void* ptr209 = (byte*)ptr163 + (num282 - (uint)num283);
												if (ptr209 > ptr161)
												{
													ptr209 = ptr161;
												}
												void* intPtr6 = ptr209;
												sbyte* ptr210 = (sbyte*)ptr208 + 4;
												sbyte* ptr211 = (sbyte*)ptr163 + 4;
												void* ptr212 = intPtr6;
												void* ptr213 = ptr210;
												void* ptr214 = ptr211;
												void* ptr215 = ptr214;
												int num286;
												if (ptr214 < (byte*)ptr212 + -7)
												{
													long num285 = LZ4_read_ARCH_5.Invoke(ptr213) ^ LZ4_read_ARCH_5.Invoke(ptr214);
													if (num285 != 0L)
													{
														num286 = LZ4_NbCommonBytes_6.Invoke(num285);
														goto IL_5cda;
													}
													ptr214 = (byte*)ptr214 + 8;
													ptr213 = (byte*)ptr213 + 8;
												}
												while (true)
												{
													if (ptr214 < (byte*)ptr212 + -7)
													{
														long num287 = LZ4_read_ARCH_5.Invoke(ptr213) ^ LZ4_read_ARCH_5.Invoke(ptr214);
														if (num287 == 0L)
														{
															ptr214 = (byte*)ptr214 + 8;
															ptr213 = (byte*)ptr213 + 8;
															continue;
														}
														num286 = (int)((long)((byte*)ptr214 + (uint)LZ4_NbCommonBytes_6.Invoke(num287)) - (long)ptr215);
														break;
													}
													if (ptr214 < (byte*)ptr212 + -3 && LZ4_read32_2.Invoke(ptr213) == LZ4_read32_2.Invoke(ptr214))
													{
														ptr214 = (byte*)ptr214 + 4;
														ptr213 = (byte*)ptr213 + 4;
													}
													if (ptr214 < (byte*)ptr212 + -1 && (ushort)LZ4_read16_3.Invoke(ptr213) == (ushort)LZ4_read16_3.Invoke(ptr214))
													{
														ptr214 = (byte*)ptr214 + 2;
														ptr213 = (byte*)ptr213 + 2;
													}
													if (ptr214 < ptr212 && (byte)(*(sbyte*)ptr213) == (byte)(*(sbyte*)ptr214))
													{
														ptr214 = (byte*)ptr214 + 1;
													}
													num286 = (int)((long)ptr214 - (long)ptr215);
													break;
												}
												goto IL_5cda;
												IL_5cda:
												int num288 = checked(num286 + 4);
												int num298;
												if (num222 != 0)
												{
													void* prefixStart9 = ((LZ4HC_CCtx_internal*)dictCtx3)->prefixStart;
													void* ptr216 = ptr162;
													void* ptr217 = ptr208;
													void* ptr218 = ptr163;
													void* ptr219 = prefixStart9;
													void* ptr220 = ptr216;
													void* ptr221 = ptr217;
													void* ptr222 = ptr218;
													int num289 = 0;
													int num290 = (int)(((long)ptr220 - (long)ptr222 <= (long)ptr219 - (long)ptr221) ? ((long)ptr219 - (long)ptr221) : ((long)ptr220 - (long)ptr222));
													int num297;
													while (true)
													{
														checked
														{
															if (num289 - num290 > 3)
															{
																int num291 = unchecked(LZ4_read32_2.Invoke((byte*)ptr222 + num289 + -4) ^ LZ4_read32_2.Invoke((byte*)ptr221 + num289 + -4));
																if (num291 != 0)
																{
																	int num292 = num289;
																	int num293 = num291;
																	int num295;
																	if (LZ4_isLittleEndian_4.Invoke() != 0)
																	{
																		int num294 = num293;
																		if (num294 != 0)
																		{
																			num = 31 - llvm_ctlz_i32.Invoke(num294, parameter_1: true);
																		}
																		num295 = unchecked(31 - num) >>> 3;
																	}
																	else
																	{
																		int num296 = num293;
																		if (num296 != 0)
																		{
																			num2 = llvm_cttz_i32.Invoke(num296, parameter_1: true);
																		}
																		num295 = num2 >>> 3;
																	}
																	num297 = num292 - num295;
																	break;
																}
																num289 -= 4;
																continue;
															}
														}
														for (; num289 > num290 && (byte)((sbyte*)ptr222)[checked(num289 - 1)] == (byte)((sbyte*)ptr221)[checked(num289 - 1)]; num289 = checked(num289 + -1))
														{
														}
														num297 = num289;
														break;
													}
													num298 = num297;
												}
												else
												{
													num298 = 0;
												}
												int num299 = num298;
												num288 = checked(num288 - num299);
												if (num288 > num218)
												{
													num218 = num288;
													num228 = num219 - num233;
													targetLength3 = num299;
												}
											}
										}
										lZ4HC_match_t8.nbSearches = num218;
										*(int*)(&lZ4HC_match_t8) = num228;
										lZ4HC_match_t8.targetLength = targetLength3;
										llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t4, &lZ4HC_match_t8, 12L, isVolatile: false);
										ptr17 = (byte*)ptr17 + lZ4HC_match_t4.targetLength;
									}
									else
									{
										llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t4, &lZ4HC_match_t5, 12L, isVolatile: false);
									}
									if (lZ4HC_match_t4.nbSearches <= lZ4HC_match_t3.nbSearches)
									{
										break;
									}
									if (ptr17 < (byte*)ptr + lZ4HC_match_t2.nbSearches + 3)
									{
										if (ptr17 < (byte*)ptr + lZ4HC_match_t2.nbSearches)
										{
											ptr16 = ptr17;
											llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t3, &lZ4HC_match_t4, 12L, isVolatile: false);
											continue;
										}
										goto IL_69f4;
									}
									if (ptr16 < (byte*)ptr + lZ4HC_match_t2.nbSearches)
									{
										if ((long)ptr16 - (long)ptr < 18L)
										{
											if (lZ4HC_match_t2.nbSearches > 18)
											{
												lZ4HC_match_t2.nbSearches = 18;
											}
											checked
											{
												if (unchecked((byte*)ptr + lZ4HC_match_t2.nbSearches > (byte*)ptr16 + lZ4HC_match_t3.nbSearches + -4))
												{
													lZ4HC_match_t2.nbSearches = unchecked((int)((long)ptr16 - (long)ptr)) + lZ4HC_match_t3.nbSearches - 4;
												}
												int num301 = lZ4HC_match_t2.nbSearches - unchecked((int)((long)ptr16 - (long)ptr));
												if (num301 > 0)
												{
													ptr16 = unchecked((byte*)ptr16) + num301;
													lZ4HC_match_t3.nbSearches -= num301;
												}
											}
										}
										else
										{
											lZ4HC_match_t2.nbSearches = (int)((long)ptr16 - (long)ptr);
										}
									}
									ptr223 = ptr3;
									void* intPtr7 = ptr15;
									int num302 = num25;
									int num303 = *(int*)(&lZ4HC_match_t2);
									int nbSearches4 = lZ4HC_match_t2.nbSearches;
									void* ptr224 = intPtr7;
									int num304 = num302;
									int num305 = num303;
									int num306 = nbSearches4;
									void* ptr225 = &ptr2;
									void* ptr226 = &ptr3;
									void* ptr227 = &ptr;
									void* ptr228 = (void*)(*(IntPtr*)ptr226)++;
									long num307 = (long)(nuint)(*(nint*)ptr227) - (long)(nuint)(*(nint*)ptr225);
									int num308;
									if (num304 != 0 && (nuint)((nint)(*(IntPtr*)ptr226) + (nint)((ulong)num307 / 255uL) + (nint)num307 + 8) > (nuint)ptr224)
									{
										num308 = 1;
									}
									else
									{
										if ((ulong)num307 >= 15uL)
										{
											long num309 = num307 - 15L;
											*(sbyte*)ptr228 = -16;
											while ((ulong)num309 >= 255uL)
											{
												*(sbyte*)(*(IntPtr*)ptr226)++ = -1;
												num309 -= 255L;
											}
											*(sbyte*)(*(IntPtr*)ptr226)++ = (sbyte)num309;
										}
										else
										{
											*(sbyte*)ptr228 = (sbyte)(num307 << 4);
										}
										nint num310 = (nint)(*(IntPtr*)ptr226) + (nint)num307;
										void* ptr229 = *(void**)ptr225;
										void* ptr230 = *(void**)ptr226;
										void* ptr231 = (void*)num310;
										void* ptr232 = ptr229;
										void* ptr233 = ptr230;
										void* ptr234 = ptr232;
										void* ptr235 = ptr231;
										do
										{
											llvm_memcpy_p0_p0_i64.Invoke(ptr233, ptr234, 8L, isVolatile: false);
											ptr233 = (byte*)ptr233 + 8;
											ptr234 = (byte*)ptr234 + 8;
										}
										while (ptr233 < ptr235);
										*(IntPtr*)ptr226 += (nint)num307;
										LZ4_writeLE16_7.Invoke(*(void**)ptr226, (short)num305);
										*(IntPtr*)ptr226 += (nint)2;
										long num311 = num306 - 4L;
										if (num304 != 0 && (nuint)((nint)(*(IntPtr*)ptr226) + (nint)((ulong)num311 / 255uL) + 6) > (nuint)ptr224)
										{
											num308 = 1;
										}
										else
										{
											if ((ulong)num311 >= 15uL)
											{
												void* ptr236 = ptr228;
												*(sbyte*)ptr236 = (sbyte)((byte)(*(sbyte*)ptr236) + 15);
												num311 -= 15L;
												while ((ulong)num311 >= 510uL)
												{
													*(sbyte*)(*(IntPtr*)ptr226)++ = -1;
													*(sbyte*)(*(IntPtr*)ptr226)++ = -1;
													num311 -= 510L;
												}
												if ((ulong)num311 >= 255uL)
												{
													num311 -= 255L;
													*(sbyte*)(*(IntPtr*)ptr226)++ = -1;
												}
												*(sbyte*)(*(IntPtr*)ptr226)++ = (sbyte)num311;
											}
											else
											{
												int num312 = (byte)(sbyte)num311;
												void* ptr237 = ptr228;
												*(sbyte*)ptr237 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr237)) + num312);
											}
											*(IntPtr*)ptr227 += (nint)num306;
											*(IntPtr*)ptr225 = *(IntPtr*)ptr227;
											num308 = 0;
										}
									}
									if (num308 != 0)
									{
										goto IL_78dd;
									}
									ptr = ptr16;
									llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t2, &lZ4HC_match_t3, 12L, isVolatile: false);
									ptr16 = ptr17;
									llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t3, &lZ4HC_match_t4, 12L, isVolatile: false);
								}
								goto IL_5f95;
								IL_69f4:
								if (ptr16 < (byte*)ptr + lZ4HC_match_t2.nbSearches)
								{
									int num313 = (int)((long)((byte*)ptr + lZ4HC_match_t2.nbSearches) - (long)ptr16);
									ptr16 = (byte*)ptr16 + num313;
									checked
									{
										lZ4HC_match_t3.nbSearches -= num313;
										if (lZ4HC_match_t3.nbSearches < 4)
										{
											ptr16 = ptr17;
											llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t3, &lZ4HC_match_t4, 12L, isVolatile: false);
										}
									}
								}
								ptr223 = ptr3;
								void* intPtr8 = ptr15;
								int num314 = num25;
								int num315 = *(int*)(&lZ4HC_match_t2);
								int nbSearches5 = lZ4HC_match_t2.nbSearches;
								void* ptr238 = intPtr8;
								int num316 = num314;
								int num317 = num315;
								int num318 = nbSearches5;
								void* ptr239 = &ptr2;
								void* ptr240 = &ptr3;
								void* ptr241 = &ptr;
								void* ptr242 = (void*)(*(IntPtr*)ptr240)++;
								long num319 = (long)(nuint)(*(nint*)ptr241) - (long)(nuint)(*(nint*)ptr239);
								int num320;
								if (num316 != 0 && (nuint)((nint)(*(IntPtr*)ptr240) + (nint)((ulong)num319 / 255uL) + (nint)num319 + 8) > (nuint)ptr238)
								{
									num320 = 1;
								}
								else
								{
									if ((ulong)num319 >= 15uL)
									{
										long num321 = num319 - 15L;
										*(sbyte*)ptr242 = -16;
										while ((ulong)num321 >= 255uL)
										{
											*(sbyte*)(*(IntPtr*)ptr240)++ = -1;
											num321 -= 255L;
										}
										*(sbyte*)(*(IntPtr*)ptr240)++ = (sbyte)num321;
									}
									else
									{
										*(sbyte*)ptr242 = (sbyte)(num319 << 4);
									}
									nint num322 = (nint)(*(IntPtr*)ptr240) + (nint)num319;
									void* ptr243 = *(void**)ptr239;
									void* ptr244 = *(void**)ptr240;
									void* ptr245 = (void*)num322;
									void* ptr246 = ptr243;
									void* ptr247 = ptr244;
									void* ptr248 = ptr246;
									void* ptr249 = ptr245;
									do
									{
										llvm_memcpy_p0_p0_i64.Invoke(ptr247, ptr248, 8L, isVolatile: false);
										ptr247 = (byte*)ptr247 + 8;
										ptr248 = (byte*)ptr248 + 8;
									}
									while (ptr247 < ptr249);
									*(IntPtr*)ptr240 += (nint)num319;
									LZ4_writeLE16_7.Invoke(*(void**)ptr240, (short)num317);
									*(IntPtr*)ptr240 += (nint)2;
									long num323 = num318 - 4L;
									if (num316 != 0 && (nuint)((nint)(*(IntPtr*)ptr240) + (nint)((ulong)num323 / 255uL) + 6) > (nuint)ptr238)
									{
										num320 = 1;
									}
									else
									{
										if ((ulong)num323 >= 15uL)
										{
											void* ptr250 = ptr242;
											*(sbyte*)ptr250 = (sbyte)((byte)(*(sbyte*)ptr250) + 15);
											num323 -= 15L;
											while ((ulong)num323 >= 510uL)
											{
												*(sbyte*)(*(IntPtr*)ptr240)++ = -1;
												*(sbyte*)(*(IntPtr*)ptr240)++ = -1;
												num323 -= 510L;
											}
											if ((ulong)num323 >= 255uL)
											{
												num323 -= 255L;
												*(sbyte*)(*(IntPtr*)ptr240)++ = -1;
											}
											*(sbyte*)(*(IntPtr*)ptr240)++ = (sbyte)num323;
										}
										else
										{
											int num324 = (byte)(sbyte)num323;
											void* ptr251 = ptr242;
											*(sbyte*)ptr251 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr251)) + num324);
										}
										*(IntPtr*)ptr241 += (nint)num318;
										*(IntPtr*)ptr239 = *(IntPtr*)ptr241;
										num320 = 0;
									}
								}
								if (num320 != 0)
								{
									goto IL_78dd;
								}
								ptr = ptr17;
								llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t2, &lZ4HC_match_t4, 12L, isVolatile: false);
								ptr90 = ptr16;
								llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t, &lZ4HC_match_t3, 12L, isVolatile: false);
							}
							ptr223 = ptr3;
							void* intPtr9 = ptr15;
							int num325 = num25;
							int num326 = *(int*)(&lZ4HC_match_t2);
							int nbSearches6 = lZ4HC_match_t2.nbSearches;
							void* ptr252 = intPtr9;
							int num327 = num325;
							int num328 = num326;
							int num329 = nbSearches6;
							void* ptr253 = &ptr2;
							void* ptr254 = &ptr3;
							void* ptr255 = &ptr;
							void* ptr256 = (void*)(*(IntPtr*)ptr254)++;
							long num330 = (long)(nuint)(*(nint*)ptr255) - (long)(nuint)(*(nint*)ptr253);
							int num331;
							if (num327 != 0 && (nuint)((nint)(*(IntPtr*)ptr254) + (nint)((ulong)num330 / 255uL) + (nint)num330 + 8) > (nuint)ptr252)
							{
								num331 = 1;
							}
							else
							{
								if ((ulong)num330 >= 15uL)
								{
									long num332 = num330 - 15L;
									*(sbyte*)ptr256 = -16;
									while ((ulong)num332 >= 255uL)
									{
										*(sbyte*)(*(IntPtr*)ptr254)++ = -1;
										num332 -= 255L;
									}
									*(sbyte*)(*(IntPtr*)ptr254)++ = (sbyte)num332;
								}
								else
								{
									*(sbyte*)ptr256 = (sbyte)(num330 << 4);
								}
								nint num333 = (nint)(*(IntPtr*)ptr254) + (nint)num330;
								void* ptr257 = *(void**)ptr253;
								void* ptr258 = *(void**)ptr254;
								void* ptr259 = (void*)num333;
								void* ptr260 = ptr257;
								void* ptr261 = ptr258;
								void* ptr262 = ptr260;
								void* ptr263 = ptr259;
								do
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr261, ptr262, 8L, isVolatile: false);
									ptr261 = (byte*)ptr261 + 8;
									ptr262 = (byte*)ptr262 + 8;
								}
								while (ptr261 < ptr263);
								*(IntPtr*)ptr254 += (nint)num330;
								LZ4_writeLE16_7.Invoke(*(void**)ptr254, (short)num328);
								*(IntPtr*)ptr254 += (nint)2;
								long num334 = num329 - 4L;
								if (num327 != 0 && (nuint)((nint)(*(IntPtr*)ptr254) + (nint)((ulong)num334 / 255uL) + 6) > (nuint)ptr252)
								{
									num331 = 1;
								}
								else
								{
									if ((ulong)num334 >= 15uL)
									{
										void* ptr264 = ptr256;
										*(sbyte*)ptr264 = (sbyte)((byte)(*(sbyte*)ptr264) + 15);
										num334 -= 15L;
										while ((ulong)num334 >= 510uL)
										{
											*(sbyte*)(*(IntPtr*)ptr254)++ = -1;
											*(sbyte*)(*(IntPtr*)ptr254)++ = -1;
											num334 -= 510L;
										}
										if ((ulong)num334 >= 255uL)
										{
											num334 -= 255L;
											*(sbyte*)(*(IntPtr*)ptr254)++ = -1;
										}
										*(sbyte*)(*(IntPtr*)ptr254)++ = (sbyte)num334;
									}
									else
									{
										int num335 = (byte)(sbyte)num334;
										void* ptr265 = ptr256;
										*(sbyte*)ptr265 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr265)) + num335);
									}
									*(IntPtr*)ptr255 += (nint)num329;
									*(IntPtr*)ptr253 = *(IntPtr*)ptr255;
									num331 = 0;
								}
							}
							if (num331 == 0)
							{
								continue;
							}
							goto IL_78dd;
							IL_5f95:
							if (ptr16 < (byte*)ptr + lZ4HC_match_t2.nbSearches)
							{
								lZ4HC_match_t2.nbSearches = (int)((long)ptr16 - (long)ptr);
							}
							ptr223 = ptr3;
							void* intPtr10 = ptr15;
							int num336 = num25;
							int num337 = *(int*)(&lZ4HC_match_t2);
							int nbSearches7 = lZ4HC_match_t2.nbSearches;
							void* ptr266 = intPtr10;
							int num338 = num336;
							int num339 = num337;
							int num340 = nbSearches7;
							void* ptr267 = &ptr2;
							void* ptr268 = &ptr3;
							void* ptr269 = &ptr;
							void* ptr270 = (void*)(*(IntPtr*)ptr268)++;
							long num341 = (long)(nuint)(*(nint*)ptr269) - (long)(nuint)(*(nint*)ptr267);
							int num342;
							if (num338 != 0 && (nuint)((nint)(*(IntPtr*)ptr268) + (nint)((ulong)num341 / 255uL) + (nint)num341 + 8) > (nuint)ptr266)
							{
								num342 = 1;
							}
							else
							{
								if ((ulong)num341 >= 15uL)
								{
									long num343 = num341 - 15L;
									*(sbyte*)ptr270 = -16;
									while ((ulong)num343 >= 255uL)
									{
										*(sbyte*)(*(IntPtr*)ptr268)++ = -1;
										num343 -= 255L;
									}
									*(sbyte*)(*(IntPtr*)ptr268)++ = (sbyte)num343;
								}
								else
								{
									*(sbyte*)ptr270 = (sbyte)(num341 << 4);
								}
								nint num344 = (nint)(*(IntPtr*)ptr268) + (nint)num341;
								void* ptr271 = *(void**)ptr267;
								void* ptr272 = *(void**)ptr268;
								void* ptr273 = (void*)num344;
								void* ptr274 = ptr271;
								void* ptr275 = ptr272;
								void* ptr276 = ptr274;
								void* ptr277 = ptr273;
								do
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr275, ptr276, 8L, isVolatile: false);
									ptr275 = (byte*)ptr275 + 8;
									ptr276 = (byte*)ptr276 + 8;
								}
								while (ptr275 < ptr277);
								*(IntPtr*)ptr268 += (nint)num341;
								LZ4_writeLE16_7.Invoke(*(void**)ptr268, (short)num339);
								*(IntPtr*)ptr268 += (nint)2;
								long num345 = num340 - 4L;
								if (num338 != 0 && (nuint)((nint)(*(IntPtr*)ptr268) + (nint)((ulong)num345 / 255uL) + 6) > (nuint)ptr266)
								{
									num342 = 1;
								}
								else
								{
									if ((ulong)num345 >= 15uL)
									{
										void* ptr278 = ptr270;
										*(sbyte*)ptr278 = (sbyte)((byte)(*(sbyte*)ptr278) + 15);
										num345 -= 15L;
										while ((ulong)num345 >= 510uL)
										{
											*(sbyte*)(*(IntPtr*)ptr268)++ = -1;
											*(sbyte*)(*(IntPtr*)ptr268)++ = -1;
											num345 -= 510L;
										}
										if ((ulong)num345 >= 255uL)
										{
											num345 -= 255L;
											*(sbyte*)(*(IntPtr*)ptr268)++ = -1;
										}
										*(sbyte*)(*(IntPtr*)ptr268)++ = (sbyte)num345;
									}
									else
									{
										int num346 = (byte)(sbyte)num345;
										void* ptr279 = ptr270;
										*(sbyte*)ptr279 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr279)) + num346);
									}
									*(IntPtr*)ptr269 += (nint)num340;
									*(IntPtr*)ptr267 = *(IntPtr*)ptr269;
									num342 = 0;
								}
							}
							if (num342 == 0)
							{
								ptr = ptr16;
								ptr223 = ptr3;
								void* intPtr11 = ptr15;
								int num347 = num25;
								int num348 = *(int*)(&lZ4HC_match_t3);
								int nbSearches8 = lZ4HC_match_t3.nbSearches;
								void* ptr280 = intPtr11;
								int num349 = num347;
								int num350 = num348;
								int num351 = nbSearches8;
								void* ptr281 = &ptr2;
								void* ptr282 = &ptr3;
								void* ptr283 = &ptr;
								void* ptr284 = (void*)(*(IntPtr*)ptr282)++;
								long num352 = (long)(nuint)(*(nint*)ptr283) - (long)(nuint)(*(nint*)ptr281);
								int num353;
								if (num349 != 0 && (nuint)((nint)(*(IntPtr*)ptr282) + (nint)((ulong)num352 / 255uL) + (nint)num352 + 8) > (nuint)ptr280)
								{
									num353 = 1;
								}
								else
								{
									if ((ulong)num352 >= 15uL)
									{
										long num354 = num352 - 15L;
										*(sbyte*)ptr284 = -16;
										while ((ulong)num354 >= 255uL)
										{
											*(sbyte*)(*(IntPtr*)ptr282)++ = -1;
											num354 -= 255L;
										}
										*(sbyte*)(*(IntPtr*)ptr282)++ = (sbyte)num354;
									}
									else
									{
										*(sbyte*)ptr284 = (sbyte)(num352 << 4);
									}
									nint num355 = (nint)(*(IntPtr*)ptr282) + (nint)num352;
									void* ptr285 = *(void**)ptr281;
									void* ptr286 = *(void**)ptr282;
									void* ptr287 = (void*)num355;
									void* ptr288 = ptr285;
									void* ptr289 = ptr286;
									void* ptr290 = ptr288;
									void* ptr291 = ptr287;
									do
									{
										llvm_memcpy_p0_p0_i64.Invoke(ptr289, ptr290, 8L, isVolatile: false);
										ptr289 = (byte*)ptr289 + 8;
										ptr290 = (byte*)ptr290 + 8;
									}
									while (ptr289 < ptr291);
									*(IntPtr*)ptr282 += (nint)num352;
									LZ4_writeLE16_7.Invoke(*(void**)ptr282, (short)num350);
									*(IntPtr*)ptr282 += (nint)2;
									long num356 = num351 - 4L;
									if (num349 != 0 && (nuint)((nint)(*(IntPtr*)ptr282) + (nint)((ulong)num356 / 255uL) + 6) > (nuint)ptr280)
									{
										num353 = 1;
									}
									else
									{
										if ((ulong)num356 >= 15uL)
										{
											void* ptr292 = ptr284;
											*(sbyte*)ptr292 = (sbyte)((byte)(*(sbyte*)ptr292) + 15);
											num356 -= 15L;
											while ((ulong)num356 >= 510uL)
											{
												*(sbyte*)(*(IntPtr*)ptr282)++ = -1;
												*(sbyte*)(*(IntPtr*)ptr282)++ = -1;
												num356 -= 510L;
											}
											if ((ulong)num356 >= 255uL)
											{
												num356 -= 255L;
												*(sbyte*)(*(IntPtr*)ptr282)++ = -1;
											}
											*(sbyte*)(*(IntPtr*)ptr282)++ = (sbyte)num356;
										}
										else
										{
											int num357 = (byte)(sbyte)num356;
											void* ptr293 = ptr284;
											*(sbyte*)ptr293 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr293)) + num357);
										}
										*(IntPtr*)ptr283 += (nint)num351;
										*(IntPtr*)ptr281 = *(IntPtr*)ptr283;
										num353 = 0;
									}
								}
								if (num353 == 0)
								{
									continue;
								}
								llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t2, &lZ4HC_match_t3, 12L, isVolatile: false);
							}
							goto IL_78dd;
							IL_78dd:
							if (num25 != 2)
							{
								goto IL_7ed2;
							}
							long num358 = (long)ptr - (long)ptr2;
							long num359 = (long)(1L + (ulong)(num358 + 240L) / 255uL) + num358;
							void* ptr294 = (byte*)ptr15 + -3;
							ptr3 = ptr223;
							if ((byte*)ptr3 + num359 > ptr294)
							{
								break;
							}
							long num360 = 18L + ((long)ptr294 - (long)((byte*)ptr3 + num359)) * 255L;
							if ((ulong)lZ4HC_match_t2.nbSearches > (ulong)num360)
							{
								lZ4HC_match_t2.nbSearches = (int)num360;
							}
							void* intPtr12;
							checked
							{
								if (unchecked((long)((byte*)ptr15 + 5) - (long)((byte*)ptr3 + num359 + 2)) - 1L + lZ4HC_match_t2.nbSearches < 12L)
								{
									break;
								}
								intPtr12 = ptr15;
							}
							int num361 = *(int*)(&lZ4HC_match_t2);
							int nbSearches9 = lZ4HC_match_t2.nbSearches;
							void* ptr295 = intPtr12;
							int num362 = 0;
							int num363 = num361;
							int num364 = nbSearches9;
							void* ptr296 = &ptr2;
							void* ptr297 = &ptr3;
							void* ptr298 = &ptr;
							void* ptr299 = (void*)(*(IntPtr*)ptr297)++;
							long num365 = (long)(nuint)(*(nint*)ptr298) - (long)(nuint)(*(nint*)ptr296);
							if (num362 != 0 && (nuint)((nint)(*(IntPtr*)ptr297) + (nint)((ulong)num365 / 255uL) + (nint)num365 + 8) > (nuint)ptr295)
							{
								break;
							}
							if ((ulong)num365 >= 15uL)
							{
								long num366 = num365 - 15L;
								*(sbyte*)ptr299 = -16;
								while ((ulong)num366 >= 255uL)
								{
									*(sbyte*)(*(IntPtr*)ptr297)++ = -1;
									num366 -= 255L;
								}
								*(sbyte*)(*(IntPtr*)ptr297)++ = (sbyte)num366;
							}
							else
							{
								*(sbyte*)ptr299 = (sbyte)(num365 << 4);
							}
							nint num367 = (nint)(*(IntPtr*)ptr297) + (nint)num365;
							void* ptr300 = *(void**)ptr296;
							void* ptr301 = *(void**)ptr297;
							void* ptr302 = (void*)num367;
							void* ptr303 = ptr300;
							void* ptr304 = ptr301;
							void* ptr305 = ptr303;
							void* ptr306 = ptr302;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr304, ptr305, 8L, isVolatile: false);
								ptr304 = (byte*)ptr304 + 8;
								ptr305 = (byte*)ptr305 + 8;
							}
							while (ptr304 < ptr306);
							*(IntPtr*)ptr297 += (nint)num365;
							LZ4_writeLE16_7.Invoke(*(void**)ptr297, (short)num363);
							*(IntPtr*)ptr297 += (nint)2;
							long num368 = num364 - 4L;
							if (num362 != 0 && (nuint)((nint)(*(IntPtr*)ptr297) + (nint)((ulong)num368 / 255uL) + 6) > (nuint)ptr295)
							{
								break;
							}
							if ((ulong)num368 >= 15uL)
							{
								void* ptr307 = ptr299;
								*(sbyte*)ptr307 = (sbyte)((byte)(*(sbyte*)ptr307) + 15);
								num368 -= 15L;
								while ((ulong)num368 >= 510uL)
								{
									*(sbyte*)(*(IntPtr*)ptr297)++ = -1;
									*(sbyte*)(*(IntPtr*)ptr297)++ = -1;
									num368 -= 510L;
								}
								if ((ulong)num368 >= 255uL)
								{
									num368 -= 255L;
									*(sbyte*)(*(IntPtr*)ptr297)++ = -1;
								}
								*(sbyte*)(*(IntPtr*)ptr297)++ = (sbyte)num368;
							}
							else
							{
								int num369 = (byte)(sbyte)num368;
								void* ptr308 = ptr299;
								*(sbyte*)ptr308 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr308)) + num369);
							}
							*(IntPtr*)ptr298 += (nint)num364;
							*(IntPtr*)ptr296 = *(IntPtr*)ptr298;
							break;
						}
					}
					long num370 = (long)ptr12 - (long)ptr2;
					long num371 = (long)(1L + (ulong)(num370 + 255L - 15L) / 255uL) + num370;
					if (num25 == 2)
					{
						ptr15 = (byte*)ptr15 + 5;
					}
					if (num25 != 0 && (byte*)ptr3 + num371 > ptr15)
					{
						if (num25 == 1)
						{
							num372 = 0;
							goto IL_7ed9;
						}
						num370 = (long)ptr15 - (long)ptr3 - 1L;
						num370 -= (long)((ulong)(num370 + 256L - 15L) / 256uL);
					}
					ptr = (byte*)ptr2 + num370;
					if ((ulong)num370 >= 15uL)
					{
						long num373 = num370 - 15L;
						void* ptr309 = ptr3;
						ptr3 = (byte*)ptr309 + 1;
						*(sbyte*)ptr309 = -16;
						while ((ulong)num373 >= 255uL)
						{
							void* ptr310 = ptr3;
							ptr3 = (byte*)ptr310 + 1;
							*(sbyte*)ptr310 = -1;
							num373 -= 255L;
						}
						sbyte b = (sbyte)num373;
						void* ptr311 = ptr3;
						ptr3 = (byte*)ptr311 + 1;
						*(sbyte*)ptr311 = b;
					}
					else
					{
						sbyte b2 = (sbyte)(num370 << 4);
						void* ptr312 = ptr3;
						ptr3 = (byte*)ptr312 + 1;
						*(sbyte*)ptr312 = b2;
					}
					llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr2, num370, isVolatile: false);
					ptr3 = (byte*)ptr3 + num370;
					*(int*)ptr8 = (int)((long)ptr - (long)ptr10);
					num372 = (int)((long)ptr3 - (long)ptr9);
					goto IL_7ed9;
				}
				num21 = LZ4HC_compress_optimal.Invoke(favorDecSpeed: num20, dict: dict, fullUpdate: (cLevel >= 12) ? 1 : 0, limit: limit, sufficient_len: (uint)lZ4HC_match_t9.targetLength, ctx: ctx, source: src, dst: dst, srcSizePtr: srcSizePtr, dstCapacity: dstCapacity, nbSearches: lZ4HC_match_t9.nbSearches);
			}
			goto IL_7f83;
		}
		IL_7f83:
		if (num21 <= 0)
		{
			unchecked((LZ4HC_CCtx_internal*)ctx)->dirty = 1;
		}
		return num21;
		IL_7ed9:
		num21 = num372;
		goto IL_7f83;
		IL_7ed2:
		num372 = 0;
		goto IL_7ed9;
	}
}
