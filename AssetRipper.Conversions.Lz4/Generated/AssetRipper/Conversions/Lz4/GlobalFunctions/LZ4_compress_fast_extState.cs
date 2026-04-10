using System;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_fast_extState
{
	public unsafe static int Invoke(void* state, void* source, void* dest, int inputSize, int maxOutputSize, int acceleration)
	{
		int num = acceleration;
		void* ptr = LZ4_initStream.Invoke(state, 16416L);
		if (num < 1)
		{
			num = 1;
		}
		if (num > 65537)
		{
			num = 65537;
		}
		int result;
		int num29;
		int result2;
		int num217;
		int result3;
		int num406;
		int result4;
		int num591;
		unchecked
		{
			if (maxOutputSize >= LZ4_compressBound.Invoke(inputSize))
			{
				if (inputSize < 65547)
				{
					int num2 = num;
					int num3 = inputSize;
					void* ptr2 = dest;
					void* ptr3 = source;
					void* ptr4 = ptr;
					int num4 = num2;
					int num5 = 0;
					int num6 = 0;
					int num7 = 3;
					int num8 = 0;
					int num9 = 0;
					void* ptr5 = null;
					int num10 = num3;
					void* ptr6 = ptr2;
					void* ptr7 = ptr3;
					void* ptr8 = ptr4;
					if ((uint)num10 > 2113929216u)
					{
						result = 0;
					}
					else
					{
						if (num10 != 0)
						{
							int num11 = num5;
							int num12 = num6;
							int num13 = num7;
							int num14 = num8;
							int num15 = num9;
							void* ptr9 = ptr5;
							int num16 = num10;
							void* ptr10 = ptr6;
							void* ptr11 = ptr7;
							void* ptr12 = ptr8;
							int num17 = num4;
							int num18 = num11;
							int num19 = num12;
							int num20 = num13;
							int num21 = num14;
							int num22 = num15;
							void* ptr13 = ptr9;
							int num23 = num16;
							void* ptr14 = ptr10;
							void* ptr15 = ptr11;
							void* ptr16 = ptr12;
							void* ptr17 = ptr15;
							int currentOffset = ((LZ4_stream_t_internal*)ptr16)->currentOffset;
							void* ptr18 = (byte*)ptr15 + (0L - (long)(uint)currentOffset);
							void* dictCtx = ((LZ4_stream_t_internal*)ptr16)->dictCtx;
							void* ptr19 = ((num19 != 3) ? ((LZ4_stream_t_internal*)ptr16)->dictionary : ((LZ4_stream_t_internal*)dictCtx)->dictionary);
							int num24 = ((num19 != 3) ? ((LZ4_stream_t_internal*)ptr16)->dictSize : ((LZ4_stream_t_internal*)dictCtx)->dictSize);
							int num25 = ((num19 == 3) ? (currentOffset - ((LZ4_stream_t_internal*)dictCtx)->currentOffset) : 0);
							int num26 = ((num19 != 2) ? ((num19 == 3) ? 1 : 0) : (-1));
							int num27 = currentOffset - num24;
							void* ptr20 = ((ptr19 == null) ? ptr19 : ((byte*)ptr19 + (uint)num24));
							void* ptr21 = ptr15;
							void* ptr22 = (byte*)ptr17 + num23;
							void* ptr23 = (byte*)ptr22 + -12 + 1;
							void* ptr24 = (byte*)ptr22 + -5;
							void* ptr25 = ((ptr19 != null) ? ((num19 != 3) ? ((byte*)ptr19 + (uint)num24 + (0L - (long)(uint)currentOffset)) : ((byte*)ptr19 + (uint)num24 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx)->currentOffset))) : null);
							void* ptr26 = ptr14;
							void* ptr27 = (byte*)ptr26 + num22;
							int num28 = 0;
							if (num20 != 3)
							{
							}
							if (num20 != 1)
							{
							}
							if (num21 == 2 && num22 < 1)
							{
								num29 = 0;
							}
							else
							{
								void* ptr28 = (byte*)ptr15 + (0L - (long)(uint)((num19 == 1) ? num24 : 0));
								if (num19 == 3)
								{
									((LZ4_stream_t_internal*)ptr16)->dictCtx = null;
									((LZ4_stream_t_internal*)ptr16)->dictSize = num23;
								}
								else
								{
									((LZ4_stream_t_internal*)ptr16)->dictSize += num23;
								}
								((LZ4_stream_t_internal*)ptr16)->currentOffset += num23;
								((LZ4_stream_t_internal*)ptr16)->tableType = num20;
								if (num23 >= 13)
								{
									void* ptr29 = ptr17;
									int num30 = num20;
									void* memPtr = ptr29;
									int num35;
									if (num30 != 3)
									{
										long num31 = LZ4_read_ARCH.Invoke(memPtr);
										int num32 = num30;
										long num33 = num31;
										int num34 = InstructionHelper.Select(num32 == 3, 13, 12);
										num35 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num33 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num34)) : ((num33 << 24) * 889523592379L >>> (int)(uint)(64 - num34)));
									}
									else
									{
										int num36 = LZ4_read32.Invoke(memPtr);
										int num37 = num30;
										int num38 = num36;
										num35 = ((num37 != 3) ? (num38 * -1640531535 >>> 20) : (num38 * -1640531535 >>> 19));
									}
									int num39 = num35;
									if (num20 == 1)
									{
										*(void**)((byte*)ptr16 + (nint)(uint)num39 * (nint)sizeof(void*)) = ptr17;
									}
									else
									{
										void* ptr30 = ptr16;
										int num40 = num39;
										int num41 = currentOffset;
										int num42 = num20;
										void* ptr31 = ptr30;
										int num43 = num40;
										int num44 = num41;
										switch (num42)
										{
										case 2:
											((int*)ptr31)[(uint)num43] = num44;
											break;
										case 3:
											((short*)ptr31)[(uint)num43] = (short)num44;
											break;
										}
									}
									ptr17 = (byte*)ptr17 + 1;
									void* ptr32 = ptr17;
									int num45 = num20;
									void* memPtr2 = ptr32;
									int num50;
									if (num45 != 3)
									{
										long num46 = LZ4_read_ARCH.Invoke(memPtr2);
										int num47 = num45;
										long num48 = num46;
										int num49 = InstructionHelper.Select(num47 == 3, 13, 12);
										num50 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num48 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num49)) : ((num48 << 24) * 889523592379L >>> (int)(uint)(64 - num49)));
									}
									else
									{
										int num51 = LZ4_read32.Invoke(memPtr2);
										int num52 = num45;
										int num53 = num51;
										num50 = ((num52 != 3) ? (num53 * -1640531535 >>> 20) : (num53 * -1640531535 >>> 19));
									}
									int num54 = num50;
									while (true)
									{
										void* ptr34;
										if (num20 == 1)
										{
											void* ptr33 = ptr17;
											int num55 = 1;
											int num56 = num17 << 6;
											while (true)
											{
												int num57 = num54;
												ptr17 = ptr33;
												ptr33 = (byte*)ptr33 + num55;
												num55 = checked(num56++) >> 6;
												if (ptr33 > ptr23)
												{
													break;
												}
												ptr34 = LZ4_getPositionOnHash.Invoke(num57, ptr16, num20);
												void* ptr35 = ptr33;
												int num58 = num20;
												void* memPtr3 = ptr35;
												int num63;
												if (num58 != 3)
												{
													long num59 = LZ4_read_ARCH.Invoke(memPtr3);
													int num60 = num58;
													long num61 = num59;
													int num62 = InstructionHelper.Select(num60 == 3, 13, 12);
													num63 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num61 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num62)) : ((num61 << 24) * 889523592379L >>> (int)(uint)(64 - num62)));
												}
												else
												{
													int num64 = LZ4_read32.Invoke(memPtr3);
													int num65 = num58;
													int num66 = num64;
													num63 = ((num65 != 3) ? (num66 * -1640531535 >>> 20) : (num66 * -1640531535 >>> 19));
												}
												num54 = num63;
												*(void**)((byte*)ptr16 + (nint)(uint)num57 * (nint)sizeof(void*)) = ptr17;
												if (((byte*)ptr34 + 65535 >= ptr17) ? (LZ4_read32.Invoke(ptr34) != LZ4_read32.Invoke(ptr17)) : true)
												{
													continue;
												}
												goto IL_24f6;
											}
											break;
										}
										void* ptr36 = ptr17;
										int num67 = 1;
										int num68 = num17 << 6;
										int num70;
										int num74;
										while (true)
										{
											int num69 = num54;
											num70 = (int)((long)ptr36 - (long)ptr18);
											void* ptr37 = ptr16;
											int num71 = num69;
											int num72 = num20;
											void* ptr38 = ptr37;
											int num73 = num71;
											num74 = num72 switch
											{
												2 => ((int*)ptr38)[(uint)num73], 
												3 => (ushort)((short*)ptr38)[(uint)num73], 
												_ => 0, 
											};
											ptr17 = ptr36;
											ptr36 = (byte*)ptr36 + num67;
											num67 = checked(num68++) >> 6;
											if (ptr36 > ptr23)
											{
												break;
											}
											switch (num19)
											{
											case 3:
												if ((uint)num74 < (uint)currentOffset)
												{
													int num75 = num69;
													int num76 = 2;
													void* ptr39 = dictCtx;
													int num77 = num75;
													num74 = num76 switch
													{
														2 => ((int*)ptr39)[(uint)num77], 
														3 => (ushort)((short*)ptr39)[(uint)num77], 
														_ => 0, 
													};
													ptr34 = (byte*)ptr25 + (uint)num74;
													num74 += num25;
													ptr28 = ptr19;
												}
												else
												{
													ptr34 = (byte*)ptr18 + (uint)num74;
													ptr28 = ptr15;
												}
												break;
											case 2:
												if ((uint)num74 < (uint)currentOffset)
												{
													ptr34 = (byte*)ptr25 + (uint)num74;
													ptr28 = ptr19;
												}
												else
												{
													ptr34 = (byte*)ptr18 + (uint)num74;
													ptr28 = ptr15;
												}
												break;
											default:
												ptr34 = (byte*)ptr18 + (uint)num74;
												break;
											}
											void* ptr40 = ptr36;
											int num78 = num20;
											void* memPtr4 = ptr40;
											int num83;
											if (num78 != 3)
											{
												long num79 = LZ4_read_ARCH.Invoke(memPtr4);
												int num80 = num78;
												long num81 = num79;
												int num82 = InstructionHelper.Select(num80 == 3, 13, 12);
												num83 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num81 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num82)) : ((num81 << 24) * 889523592379L >>> (int)(uint)(64 - num82)));
											}
											else
											{
												int num84 = LZ4_read32.Invoke(memPtr4);
												int num85 = num78;
												int num86 = num84;
												num83 = ((num85 != 3) ? (num86 * -1640531535 >>> 20) : (num86 * -1640531535 >>> 19));
											}
											num54 = num83;
											void* ptr41 = ptr16;
											int num87 = num69;
											int num88 = num70;
											int num89 = num20;
											void* ptr42 = ptr41;
											int num90 = num87;
											int num91 = num88;
											switch (num89)
											{
											case 2:
												((int*)ptr42)[(uint)num90] = num91;
												break;
											case 3:
												((short*)ptr42)[(uint)num90] = (short)num91;
												break;
											}
											if ((num18 == 1 && (uint)num74 < (uint)num27) || (num20 != 3 && (uint)(num74 + 65535) < (uint)num70) || LZ4_read32.Invoke(ptr34) != LZ4_read32.Invoke(ptr17))
											{
												continue;
											}
											goto IL_24d0;
										}
										break;
										IL_24f6:
										void* ptr43 = ptr17;
										if (ptr34 > ptr28 && (byte)((sbyte*)ptr17)[-1] == (byte)((sbyte*)ptr34)[-1])
										{
											do
											{
												ptr17 = (byte*)ptr17 + -1;
												ptr34 = (byte*)ptr34 + -1;
											}
											while (ptr17 > ptr21 && ptr34 > ptr28 && (byte)((sbyte*)ptr17)[-1] == (byte)((sbyte*)ptr34)[-1]);
										}
										int num92 = (int)((long)ptr17 - (long)ptr21);
										void* ptr44 = ptr26;
										ptr26 = (byte*)ptr44 + 1;
										void* ptr45 = ptr44;
										if (num21 == 1 && (byte*)ptr26 + (uint)num92 + 8 + (uint)num92 / 255u > ptr27)
										{
											goto IL_2610;
										}
										if (num21 == 2 && (byte*)ptr26 + (uint)(num92 + 240) / 255u + (uint)num92 + 2 + 1 + 12 + -4 > ptr27)
										{
											ptr26 = (byte*)ptr26 + -1;
											break;
										}
										if ((uint)num92 >= 15u)
										{
											int num93 = num92 - 15;
											*(sbyte*)ptr45 = -16;
											while ((uint)num93 >= 255u)
											{
												void* ptr46 = ptr26;
												ptr26 = (byte*)ptr46 + 1;
												*(sbyte*)ptr46 = -1;
												num93 -= 255;
											}
											sbyte b = (sbyte)num93;
											void* ptr47 = ptr26;
											ptr26 = (byte*)ptr47 + 1;
											*(sbyte*)ptr47 = b;
										}
										else
										{
											*(sbyte*)ptr45 = (sbyte)(num92 << 4);
										}
										byte* num94 = (byte*)ptr26 + (uint)num92;
										void* ptr48 = ptr21;
										void* ptr49 = ptr26;
										void* ptr50 = num94;
										void* ptr51 = ptr48;
										void* ptr52 = ptr49;
										void* ptr53 = ptr51;
										void* ptr54 = ptr50;
										do
										{
											llvm_memcpy_p0_p0_i64.Invoke(ptr52, ptr53, 8L, isVolatile: false);
											ptr52 = (byte*)ptr52 + 8;
											ptr53 = (byte*)ptr53 + 8;
										}
										while (ptr52 < ptr54);
										ptr26 = (byte*)ptr26 + (uint)num92;
										while (true)
										{
											if (num21 == 2 && (byte*)ptr26 + 2 + 1 + 12 + -4 > ptr27)
											{
												ptr26 = ptr45;
												goto end_IL_1ddc;
											}
											if (num26 != 0)
											{
												LZ4_writeLE16.Invoke(ptr26, (short)num28);
												ptr26 = (byte*)ptr26 + 2;
											}
											else
											{
												LZ4_writeLE16.Invoke(ptr26, (short)((long)ptr17 - (long)ptr34));
												ptr26 = (byte*)ptr26 + 2;
											}
											void* ptr55;
											int num96;
											if ((num19 == 2 || num19 == 3) && ptr28 == ptr19)
											{
												ptr55 = (byte*)ptr17 + ((long)ptr20 - (long)ptr34);
												if (ptr55 > ptr24)
												{
													ptr55 = ptr24;
												}
												void* intPtr = ptr55;
												sbyte* ptr56 = (sbyte*)ptr34 + 4;
												sbyte* ptr57 = (sbyte*)ptr17 + 4;
												void* ptr58 = intPtr;
												void* ptr59 = ptr56;
												void* ptr60 = ptr57;
												void* ptr61 = ptr60;
												if (ptr60 < (byte*)ptr58 + -7)
												{
													long num95 = LZ4_read_ARCH.Invoke(ptr59) ^ LZ4_read_ARCH.Invoke(ptr60);
													if (num95 != 0L)
													{
														num96 = LZ4_NbCommonBytes.Invoke(num95);
														goto IL_2adc;
													}
													ptr60 = (byte*)ptr60 + 8;
													ptr59 = (byte*)ptr59 + 8;
												}
												while (true)
												{
													if (ptr60 < (byte*)ptr58 + -7)
													{
														long num97 = LZ4_read_ARCH.Invoke(ptr59) ^ LZ4_read_ARCH.Invoke(ptr60);
														if (num97 == 0L)
														{
															ptr60 = (byte*)ptr60 + 8;
															ptr59 = (byte*)ptr59 + 8;
															continue;
														}
														num96 = (int)((long)((byte*)ptr60 + (uint)LZ4_NbCommonBytes.Invoke(num97)) - (long)ptr61);
														break;
													}
													if (ptr60 < (byte*)ptr58 + -3 && LZ4_read32.Invoke(ptr59) == LZ4_read32.Invoke(ptr60))
													{
														ptr60 = (byte*)ptr60 + 4;
														ptr59 = (byte*)ptr59 + 4;
													}
													if (ptr60 < (byte*)ptr58 + -1 && (ushort)LZ4_read16.Invoke(ptr59) == (ushort)LZ4_read16.Invoke(ptr60))
													{
														ptr60 = (byte*)ptr60 + 2;
														ptr59 = (byte*)ptr59 + 2;
													}
													if (ptr60 < ptr58 && (byte)(*(sbyte*)ptr59) == (byte)(*(sbyte*)ptr60))
													{
														ptr60 = (byte*)ptr60 + 1;
													}
													num96 = (int)((long)ptr60 - (long)ptr61);
													break;
												}
												goto IL_2adc;
											}
											sbyte* ptr62 = (sbyte*)ptr34 + 4;
											sbyte* ptr63 = (sbyte*)ptr17 + 4;
											void* ptr64 = ptr24;
											void* ptr65 = ptr62;
											void* ptr66 = ptr63;
											void* ptr67 = ptr66;
											int num99;
											if (ptr66 < (byte*)ptr64 + -7)
											{
												long num98 = LZ4_read_ARCH.Invoke(ptr65) ^ LZ4_read_ARCH.Invoke(ptr66);
												if (num98 != 0L)
												{
													num99 = LZ4_NbCommonBytes.Invoke(num98);
													goto IL_2fa7;
												}
												ptr66 = (byte*)ptr66 + 8;
												ptr65 = (byte*)ptr65 + 8;
											}
											while (true)
											{
												if (ptr66 < (byte*)ptr64 + -7)
												{
													long num100 = LZ4_read_ARCH.Invoke(ptr65) ^ LZ4_read_ARCH.Invoke(ptr66);
													if (num100 == 0L)
													{
														ptr66 = (byte*)ptr66 + 8;
														ptr65 = (byte*)ptr65 + 8;
														continue;
													}
													num99 = (int)((long)((byte*)ptr66 + (uint)LZ4_NbCommonBytes.Invoke(num100)) - (long)ptr67);
													break;
												}
												if (ptr66 < (byte*)ptr64 + -3 && LZ4_read32.Invoke(ptr65) == LZ4_read32.Invoke(ptr66))
												{
													ptr66 = (byte*)ptr66 + 4;
													ptr65 = (byte*)ptr65 + 4;
												}
												if (ptr66 < (byte*)ptr64 + -1 && (ushort)LZ4_read16.Invoke(ptr65) == (ushort)LZ4_read16.Invoke(ptr66))
												{
													ptr66 = (byte*)ptr66 + 2;
													ptr65 = (byte*)ptr65 + 2;
												}
												if (ptr66 < ptr64 && (byte)(*(sbyte*)ptr65) == (byte)(*(sbyte*)ptr66))
												{
													ptr66 = (byte*)ptr66 + 1;
												}
												num99 = (int)((long)ptr66 - (long)ptr67);
												break;
											}
											goto IL_2fa7;
											IL_2fa7:
											int num101 = num99;
											ptr17 = (byte*)ptr17 + ((long)(uint)num101 + 4L);
											goto IL_2fd3;
											IL_2adc:
											num101 = num96;
											ptr17 = (byte*)ptr17 + ((long)(uint)num101 + 4L);
											if (ptr17 != ptr55)
											{
												goto IL_2fd3;
											}
											void* ptr68 = ptr15;
											void* ptr69 = ptr55;
											void* ptr70 = ptr24;
											void* ptr71 = ptr68;
											void* ptr72 = ptr69;
											void* ptr73 = ptr72;
											int num103;
											if (ptr72 < (byte*)ptr70 + -7)
											{
												long num102 = LZ4_read_ARCH.Invoke(ptr71) ^ LZ4_read_ARCH.Invoke(ptr72);
												if (num102 != 0L)
												{
													num103 = LZ4_NbCommonBytes.Invoke(num102);
													goto IL_2d3a;
												}
												ptr72 = (byte*)ptr72 + 8;
												ptr71 = (byte*)ptr71 + 8;
											}
											while (true)
											{
												if (ptr72 < (byte*)ptr70 + -7)
												{
													long num104 = LZ4_read_ARCH.Invoke(ptr71) ^ LZ4_read_ARCH.Invoke(ptr72);
													if (num104 == 0L)
													{
														ptr72 = (byte*)ptr72 + 8;
														ptr71 = (byte*)ptr71 + 8;
														continue;
													}
													num103 = (int)((long)((byte*)ptr72 + (uint)LZ4_NbCommonBytes.Invoke(num104)) - (long)ptr73);
													break;
												}
												if (ptr72 < (byte*)ptr70 + -3 && LZ4_read32.Invoke(ptr71) == LZ4_read32.Invoke(ptr72))
												{
													ptr72 = (byte*)ptr72 + 4;
													ptr71 = (byte*)ptr71 + 4;
												}
												if (ptr72 < (byte*)ptr70 + -1 && (ushort)LZ4_read16.Invoke(ptr71) == (ushort)LZ4_read16.Invoke(ptr72))
												{
													ptr72 = (byte*)ptr72 + 2;
													ptr71 = (byte*)ptr71 + 2;
												}
												if (ptr72 < ptr70 && (byte)(*(sbyte*)ptr71) == (byte)(*(sbyte*)ptr72))
												{
													ptr72 = (byte*)ptr72 + 1;
												}
												num103 = (int)((long)ptr72 - (long)ptr73);
												break;
											}
											goto IL_2d3a;
											IL_2d3a:
											int num105 = num103;
											num101 += num105;
											ptr17 = (byte*)ptr17 + (uint)num105;
											goto IL_2fd3;
											IL_2fd3:
											if (num21 != 0 && (byte*)ptr26 + 6 + (uint)(num101 + 240) / 255u > ptr27)
											{
												if (num21 != 2)
												{
													break;
												}
												int num106 = 14 + ((int)((long)ptr27 - (long)ptr26) - 1 - 5) * 255;
												ptr17 = (byte*)ptr17 + (0L - (long)(uint)(num101 - num106));
												num101 = num106;
												if (ptr17 <= ptr43)
												{
													for (void* ptr74 = ptr17; ptr74 <= ptr43; ptr74 = (byte*)ptr74 + 1)
													{
														void* ptr75 = ptr74;
														int num107 = num20;
														void* memPtr5 = ptr75;
														int num112;
														if (num107 != 3)
														{
															long num108 = LZ4_read_ARCH.Invoke(memPtr5);
															int num109 = num107;
															long num110 = num108;
															int num111 = InstructionHelper.Select(num109 == 3, 13, 12);
															num112 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num110 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num111)) : ((num110 << 24) * 889523592379L >>> (int)(uint)(64 - num111)));
														}
														else
														{
															int num113 = LZ4_read32.Invoke(memPtr5);
															int num114 = num107;
															int num115 = num113;
															num112 = ((num114 != 3) ? (num115 * -1640531535 >>> 20) : (num115 * -1640531535 >>> 19));
														}
														int num116 = num112;
														void* ptr76 = ptr16;
														int num117 = num116;
														int num118 = num20;
														void* ptr77 = ptr76;
														int num119 = num117;
														switch (num118)
														{
														case 1:
															*(IntPtr*)((byte*)ptr77 + (nint)(uint)num119 * (nint)sizeof(void*)) = (nint)0;
															break;
														case 2:
															((int*)ptr77)[(uint)num119] = 0;
															break;
														case 3:
															((short*)ptr77)[(uint)num119] = 0;
															break;
														}
													}
												}
											}
											if ((uint)num101 >= 15u)
											{
												void* ptr78 = ptr45;
												*(sbyte*)ptr78 = (sbyte)((byte)(*(sbyte*)ptr78) + 15);
												num101 -= 15;
												LZ4_write32.Invoke(ptr26, -1);
												while ((uint)num101 >= 1020u)
												{
													ptr26 = (byte*)ptr26 + 4;
													LZ4_write32.Invoke(ptr26, -1);
													num101 -= 1020;
												}
												ptr26 = (byte*)ptr26 + (uint)num101 / 255u;
												sbyte b2 = (sbyte)((uint)num101 % 255u);
												void* ptr79 = ptr26;
												ptr26 = (byte*)ptr79 + 1;
												*(sbyte*)ptr79 = b2;
											}
											else
											{
												int num120 = (byte)(sbyte)num101;
												void* ptr80 = ptr45;
												*(sbyte*)ptr80 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr80)) + num120);
											}
											ptr21 = ptr17;
											if (ptr17 >= ptr23)
											{
												goto end_IL_1ddc;
											}
											sbyte* ptr81 = (sbyte*)ptr17 + -2;
											int num121 = num20;
											void* memPtr6 = ptr81;
											int num126;
											if (num121 != 3)
											{
												long num122 = LZ4_read_ARCH.Invoke(memPtr6);
												int num123 = num121;
												long num124 = num122;
												int num125 = InstructionHelper.Select(num123 == 3, 13, 12);
												num126 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num124 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num125)) : ((num124 << 24) * 889523592379L >>> (int)(uint)(64 - num125)));
											}
											else
											{
												int num127 = LZ4_read32.Invoke(memPtr6);
												int num128 = num121;
												int num129 = num127;
												num126 = ((num128 != 3) ? (num129 * -1640531535 >>> 20) : (num129 * -1640531535 >>> 19));
											}
											int num130 = num126;
											if (num20 == 1)
											{
												*(byte**)((byte*)ptr16 + (nint)(uint)num130 * (nint)sizeof(void*)) = (byte*)ptr17 + -2;
											}
											else
											{
												int num131 = (int)((long)((byte*)ptr17 + -2) - (long)ptr18);
												void* ptr82 = ptr16;
												int num132 = num130;
												int num133 = num131;
												int num134 = num20;
												void* ptr83 = ptr82;
												int num135 = num132;
												int num136 = num133;
												switch (num134)
												{
												case 2:
													((int*)ptr83)[(uint)num135] = num136;
													break;
												case 3:
													((short*)ptr83)[(uint)num135] = (short)num136;
													break;
												}
											}
											if (num20 == 1)
											{
												void* ptr84 = ptr16;
												void* ptr85 = ptr17;
												int num137 = num20;
												void* tableBase = ptr84;
												void* ptr86 = ptr85;
												void* ptr87 = ptr86;
												int num138 = num137;
												void* memPtr7 = ptr87;
												int h;
												if (num138 != 3)
												{
													long num139 = LZ4_read_ARCH.Invoke(memPtr7);
													int num140 = num138;
													long num141 = num139;
													int num142 = InstructionHelper.Select(num140 == 3, 13, 12);
													h = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num141 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num142)) : ((num141 << 24) * 889523592379L >>> (int)(uint)(64 - num142)));
												}
												else
												{
													int num143 = LZ4_read32.Invoke(memPtr7);
													int num144 = num138;
													int num145 = num143;
													h = ((num144 != 3) ? (num145 * -1640531535 >>> 20) : (num145 * -1640531535 >>> 19));
												}
												ptr34 = LZ4_getPositionOnHash.Invoke(h, tableBase, num137);
												void* ptr88 = ptr16;
												void* ptr89 = ptr17;
												int num146 = num20;
												void* ptr90 = ptr88;
												void* ptr91 = ptr89;
												void* ptr92 = ptr91;
												int num147 = num146;
												void* memPtr8 = ptr92;
												int num152;
												if (num147 != 3)
												{
													long num148 = LZ4_read_ARCH.Invoke(memPtr8);
													int num149 = num147;
													long num150 = num148;
													int num151 = InstructionHelper.Select(num149 == 3, 13, 12);
													num152 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num150 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num151)) : ((num150 << 24) * 889523592379L >>> (int)(uint)(64 - num151)));
												}
												else
												{
													int num153 = LZ4_read32.Invoke(memPtr8);
													int num154 = num147;
													int num155 = num153;
													num152 = ((num154 != 3) ? (num155 * -1640531535 >>> 20) : (num155 * -1640531535 >>> 19));
												}
												*(void**)((byte*)ptr90 + (nint)(uint)num152 * (nint)sizeof(void*)) = ptr91;
												if ((byte*)ptr34 + 65535 >= ptr17 && LZ4_read32.Invoke(ptr34) == LZ4_read32.Invoke(ptr17))
												{
													void* ptr93 = ptr26;
													ptr26 = (byte*)ptr93 + 1;
													ptr45 = ptr93;
													*(sbyte*)ptr45 = 0;
													continue;
												}
											}
											else
											{
												void* ptr94 = ptr17;
												int num156 = num20;
												void* memPtr9 = ptr94;
												int num161;
												if (num156 != 3)
												{
													long num157 = LZ4_read_ARCH.Invoke(memPtr9);
													int num158 = num156;
													long num159 = num157;
													int num160 = InstructionHelper.Select(num158 == 3, 13, 12);
													num161 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num159 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num160)) : ((num159 << 24) * 889523592379L >>> (int)(uint)(64 - num160)));
												}
												else
												{
													int num162 = LZ4_read32.Invoke(memPtr9);
													int num163 = num156;
													int num164 = num162;
													num161 = ((num163 != 3) ? (num164 * -1640531535 >>> 20) : (num164 * -1640531535 >>> 19));
												}
												int num165 = num161;
												int num166 = (int)((long)ptr17 - (long)ptr18);
												void* ptr95 = ptr16;
												int num167 = num165;
												int num168 = num20;
												void* ptr96 = ptr95;
												int num169 = num167;
												int num170 = num168 switch
												{
													2 => ((int*)ptr96)[(uint)num169], 
													3 => (ushort)((short*)ptr96)[(uint)num169], 
													_ => 0, 
												};
												switch (num19)
												{
												case 3:
													if ((uint)num170 < (uint)currentOffset)
													{
														int num171 = num165;
														int num172 = 2;
														void* ptr97 = dictCtx;
														int num173 = num171;
														num170 = num172 switch
														{
															2 => ((int*)ptr97)[(uint)num173], 
															3 => (ushort)((short*)ptr97)[(uint)num173], 
															_ => 0, 
														};
														ptr34 = (byte*)ptr25 + (uint)num170;
														ptr28 = ptr19;
														num170 += num25;
													}
													else
													{
														ptr34 = (byte*)ptr18 + (uint)num170;
														ptr28 = ptr15;
													}
													break;
												case 2:
													if ((uint)num170 < (uint)currentOffset)
													{
														ptr34 = (byte*)ptr25 + (uint)num170;
														ptr28 = ptr19;
													}
													else
													{
														ptr34 = (byte*)ptr18 + (uint)num170;
														ptr28 = ptr15;
													}
													break;
												default:
													ptr34 = (byte*)ptr18 + (uint)num170;
													break;
												}
												void* ptr98 = ptr16;
												int num174 = num165;
												int num175 = num166;
												int num176 = num20;
												void* ptr99 = ptr98;
												int num177 = num174;
												int num178 = num175;
												switch (num176)
												{
												case 2:
													((int*)ptr99)[(uint)num177] = num178;
													break;
												case 3:
													((short*)ptr99)[(uint)num177] = (short)num178;
													break;
												}
												if ((num18 != 1 || (uint)num170 >= (uint)num27) && (num20 == 3 || (uint)(num170 + 65535) >= (uint)num166) && LZ4_read32.Invoke(ptr34) == LZ4_read32.Invoke(ptr17))
												{
													void* ptr100 = ptr26;
													ptr26 = (byte*)ptr100 + 1;
													ptr45 = ptr100;
													*(sbyte*)ptr45 = 0;
													if (num26 != 0)
													{
														num28 = num166 - num170;
													}
													continue;
												}
											}
											goto IL_3dfd;
										}
										goto IL_32a0;
										IL_3dfd:
										sbyte* ptr101 = (sbyte*)ptr17 + 1;
										ptr17 = ptr101;
										int num179 = num20;
										void* memPtr10 = ptr101;
										int num184;
										if (num179 != 3)
										{
											long num180 = LZ4_read_ARCH.Invoke(memPtr10);
											int num181 = num179;
											long num182 = num180;
											int num183 = InstructionHelper.Select(num181 == 3, 13, 12);
											num184 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num182 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num183)) : ((num182 << 24) * 889523592379L >>> (int)(uint)(64 - num183)));
										}
										else
										{
											int num185 = LZ4_read32.Invoke(memPtr10);
											int num186 = num179;
											int num187 = num185;
											num184 = ((num186 != 3) ? (num187 * -1640531535 >>> 20) : (num187 * -1640531535 >>> 19));
										}
										num54 = num184;
										continue;
										IL_24d0:
										if (num26 != 0)
										{
											num28 = num70 - num74;
										}
										goto IL_24f6;
										continue;
										end_IL_1ddc:
										break;
									}
								}
								long num188 = (long)ptr22 - (long)ptr21;
								if (num21 != 0 && (byte*)ptr26 + num188 + 1 + (ulong)(num188 + 255L - 15L) / 255uL > ptr27)
								{
									if (num21 != 2)
									{
										num29 = 0;
										goto IL_4160;
									}
									num188 = (long)ptr27 - (long)ptr26 - 1L;
									num188 -= (long)((ulong)(num188 + 256L - 15L) / 256uL);
								}
								if ((ulong)num188 >= 15uL)
								{
									long num189 = num188 - 15L;
									void* ptr102 = ptr26;
									ptr26 = (byte*)ptr102 + 1;
									*(sbyte*)ptr102 = -16;
									while ((ulong)num189 >= 255uL)
									{
										void* ptr103 = ptr26;
										ptr26 = (byte*)ptr103 + 1;
										*(sbyte*)ptr103 = -1;
										num189 -= 255L;
									}
									sbyte b3 = (sbyte)num189;
									void* ptr104 = ptr26;
									ptr26 = (byte*)ptr104 + 1;
									*(sbyte*)ptr104 = b3;
								}
								else
								{
									sbyte b4 = (sbyte)(num188 << 4);
									void* ptr105 = ptr26;
									ptr26 = (byte*)ptr105 + 1;
									*(sbyte*)ptr105 = b4;
								}
								llvm_memcpy_p0_p0_i64.Invoke(ptr26, ptr21, num188, isVolatile: false);
								ptr17 = (byte*)ptr21 + num188;
								ptr26 = (byte*)ptr26 + num188;
								if (num21 == 2)
								{
									*(int*)ptr13 = (int)((long)ptr17 - (long)ptr15);
								}
								num29 = (int)((long)ptr26 - (long)ptr14);
							}
							goto IL_4160;
						}
						if (num8 != 0 && num9 <= 0)
						{
							result = 0;
						}
						else
						{
							*(sbyte*)ptr6 = 0;
							if (num8 == 2)
							{
								*(int*)ptr5 = 0;
							}
							result = 1;
						}
					}
					goto IL_416a;
				}
				int num190 = num;
				int num191 = inputSize;
				void* ptr106 = dest;
				void* ptr107 = source;
				void* ptr108 = ptr;
				int num192 = num190;
				int num193 = 0;
				int num194 = 0;
				int num195 = 2;
				int num196 = 0;
				int num197 = 0;
				void* ptr109 = null;
				int num198 = num191;
				void* ptr110 = ptr106;
				void* ptr111 = ptr107;
				void* ptr112 = ptr108;
				if ((uint)num198 > 2113929216u)
				{
					result2 = 0;
				}
				else
				{
					if (num198 != 0)
					{
						int num199 = num193;
						int num200 = num194;
						int num201 = num195;
						int num202 = num196;
						int num203 = num197;
						void* ptr113 = ptr109;
						int num204 = num198;
						void* ptr114 = ptr110;
						void* ptr115 = ptr111;
						void* ptr116 = ptr112;
						int num205 = num192;
						int num206 = num199;
						int num207 = num200;
						int num208 = num201;
						int num209 = num202;
						int num210 = num203;
						void* ptr117 = ptr113;
						int num211 = num204;
						void* ptr118 = ptr114;
						void* ptr119 = ptr115;
						void* ptr120 = ptr116;
						void* ptr121 = ptr119;
						int currentOffset2 = ((LZ4_stream_t_internal*)ptr120)->currentOffset;
						void* ptr122 = (byte*)ptr119 + (0L - (long)(uint)currentOffset2);
						void* dictCtx2 = ((LZ4_stream_t_internal*)ptr120)->dictCtx;
						void* ptr123 = ((num207 != 3) ? ((LZ4_stream_t_internal*)ptr120)->dictionary : ((LZ4_stream_t_internal*)dictCtx2)->dictionary);
						int num212 = ((num207 != 3) ? ((LZ4_stream_t_internal*)ptr120)->dictSize : ((LZ4_stream_t_internal*)dictCtx2)->dictSize);
						int num213 = ((num207 == 3) ? (currentOffset2 - ((LZ4_stream_t_internal*)dictCtx2)->currentOffset) : 0);
						int num214 = ((num207 != 2) ? ((num207 == 3) ? 1 : 0) : (-1));
						int num215 = currentOffset2 - num212;
						void* ptr124 = ((ptr123 == null) ? ptr123 : ((byte*)ptr123 + (uint)num212));
						void* ptr125 = ptr119;
						void* ptr126 = (byte*)ptr121 + num211;
						void* ptr127 = (byte*)ptr126 + -12 + 1;
						void* ptr128 = (byte*)ptr126 + -5;
						void* ptr129 = ((ptr123 != null) ? ((num207 != 3) ? ((byte*)ptr123 + (uint)num212 + (0L - (long)(uint)currentOffset2)) : ((byte*)ptr123 + (uint)num212 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx2)->currentOffset))) : null);
						void* ptr130 = ptr118;
						void* ptr131 = (byte*)ptr130 + num210;
						int num216 = 0;
						if (num208 != 3)
						{
						}
						if (num208 != 1)
						{
						}
						if (num209 == 2 && num210 < 1)
						{
							num217 = 0;
						}
						else
						{
							void* ptr132 = (byte*)ptr119 + (0L - (long)(uint)((num207 == 1) ? num212 : 0));
							if (num207 == 3)
							{
								((LZ4_stream_t_internal*)ptr120)->dictCtx = null;
								((LZ4_stream_t_internal*)ptr120)->dictSize = num211;
							}
							else
							{
								((LZ4_stream_t_internal*)ptr120)->dictSize += num211;
							}
							((LZ4_stream_t_internal*)ptr120)->currentOffset += num211;
							((LZ4_stream_t_internal*)ptr120)->tableType = num208;
							if (num211 >= 13)
							{
								void* ptr133 = ptr121;
								int num218 = num208;
								void* memPtr11 = ptr133;
								int num223;
								if (num218 != 3)
								{
									long num219 = LZ4_read_ARCH.Invoke(memPtr11);
									int num220 = num218;
									long num221 = num219;
									int num222 = InstructionHelper.Select(num220 == 3, 13, 12);
									num223 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num221 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num222)) : ((num221 << 24) * 889523592379L >>> (int)(uint)(64 - num222)));
								}
								else
								{
									int num224 = LZ4_read32.Invoke(memPtr11);
									int num225 = num218;
									int num226 = num224;
									num223 = ((num225 != 3) ? (num226 * -1640531535 >>> 20) : (num226 * -1640531535 >>> 19));
								}
								int num227 = num223;
								if (num208 == 1)
								{
									*(void**)((byte*)ptr120 + (nint)(uint)num227 * (nint)sizeof(void*)) = ptr121;
								}
								else
								{
									void* ptr134 = ptr120;
									int num228 = num227;
									int num229 = currentOffset2;
									int num230 = num208;
									void* ptr135 = ptr134;
									int num231 = num228;
									int num232 = num229;
									switch (num230)
									{
									case 2:
										((int*)ptr135)[(uint)num231] = num232;
										break;
									case 3:
										((short*)ptr135)[(uint)num231] = (short)num232;
										break;
									}
								}
								ptr121 = (byte*)ptr121 + 1;
								void* ptr136 = ptr121;
								int num233 = num208;
								void* memPtr12 = ptr136;
								int num238;
								if (num233 != 3)
								{
									long num234 = LZ4_read_ARCH.Invoke(memPtr12);
									int num235 = num233;
									long num236 = num234;
									int num237 = InstructionHelper.Select(num235 == 3, 13, 12);
									num238 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num236 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num237)) : ((num236 << 24) * 889523592379L >>> (int)(uint)(64 - num237)));
								}
								else
								{
									int num239 = LZ4_read32.Invoke(memPtr12);
									int num240 = num233;
									int num241 = num239;
									num238 = ((num240 != 3) ? (num241 * -1640531535 >>> 20) : (num241 * -1640531535 >>> 19));
								}
								int num242 = num238;
								while (true)
								{
									void* ptr138;
									if (num208 == 1)
									{
										void* ptr137 = ptr121;
										int num243 = 1;
										int num244 = num205 << 6;
										while (true)
										{
											int num245 = num242;
											ptr121 = ptr137;
											ptr137 = (byte*)ptr137 + num243;
											num243 = checked(num244++) >> 6;
											if (ptr137 > ptr127)
											{
												break;
											}
											ptr138 = LZ4_getPositionOnHash.Invoke(num245, ptr120, num208);
											void* ptr139 = ptr137;
											int num246 = num208;
											void* memPtr13 = ptr139;
											int num251;
											if (num246 != 3)
											{
												long num247 = LZ4_read_ARCH.Invoke(memPtr13);
												int num248 = num246;
												long num249 = num247;
												int num250 = InstructionHelper.Select(num248 == 3, 13, 12);
												num251 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num249 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num250)) : ((num249 << 24) * 889523592379L >>> (int)(uint)(64 - num250)));
											}
											else
											{
												int num252 = LZ4_read32.Invoke(memPtr13);
												int num253 = num246;
												int num254 = num252;
												num251 = ((num253 != 3) ? (num254 * -1640531535 >>> 20) : (num254 * -1640531535 >>> 19));
											}
											num242 = num251;
											*(void**)((byte*)ptr120 + (nint)(uint)num245 * (nint)sizeof(void*)) = ptr121;
											if (((byte*)ptr138 + 65535 >= ptr121) ? (LZ4_read32.Invoke(ptr138) != LZ4_read32.Invoke(ptr121)) : true)
											{
												continue;
											}
											goto IL_5043;
										}
										break;
									}
									void* ptr140 = ptr121;
									int num255 = 1;
									int num256 = num205 << 6;
									int num258;
									int num262;
									while (true)
									{
										int num257 = num242;
										num258 = (int)((long)ptr140 - (long)ptr122);
										void* ptr141 = ptr120;
										int num259 = num257;
										int num260 = num208;
										void* ptr142 = ptr141;
										int num261 = num259;
										num262 = num260 switch
										{
											2 => ((int*)ptr142)[(uint)num261], 
											3 => (ushort)((short*)ptr142)[(uint)num261], 
											_ => 0, 
										};
										ptr121 = ptr140;
										ptr140 = (byte*)ptr140 + num255;
										num255 = checked(num256++) >> 6;
										if (ptr140 > ptr127)
										{
											break;
										}
										switch (num207)
										{
										case 3:
											if ((uint)num262 < (uint)currentOffset2)
											{
												int num263 = num257;
												int num264 = 2;
												void* ptr143 = dictCtx2;
												int num265 = num263;
												num262 = num264 switch
												{
													2 => ((int*)ptr143)[(uint)num265], 
													3 => (ushort)((short*)ptr143)[(uint)num265], 
													_ => 0, 
												};
												ptr138 = (byte*)ptr129 + (uint)num262;
												num262 += num213;
												ptr132 = ptr123;
											}
											else
											{
												ptr138 = (byte*)ptr122 + (uint)num262;
												ptr132 = ptr119;
											}
											break;
										case 2:
											if ((uint)num262 < (uint)currentOffset2)
											{
												ptr138 = (byte*)ptr129 + (uint)num262;
												ptr132 = ptr123;
											}
											else
											{
												ptr138 = (byte*)ptr122 + (uint)num262;
												ptr132 = ptr119;
											}
											break;
										default:
											ptr138 = (byte*)ptr122 + (uint)num262;
											break;
										}
										void* ptr144 = ptr140;
										int num266 = num208;
										void* memPtr14 = ptr144;
										int num271;
										if (num266 != 3)
										{
											long num267 = LZ4_read_ARCH.Invoke(memPtr14);
											int num268 = num266;
											long num269 = num267;
											int num270 = InstructionHelper.Select(num268 == 3, 13, 12);
											num271 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num269 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num270)) : ((num269 << 24) * 889523592379L >>> (int)(uint)(64 - num270)));
										}
										else
										{
											int num272 = LZ4_read32.Invoke(memPtr14);
											int num273 = num266;
											int num274 = num272;
											num271 = ((num273 != 3) ? (num274 * -1640531535 >>> 20) : (num274 * -1640531535 >>> 19));
										}
										num242 = num271;
										void* ptr145 = ptr120;
										int num275 = num257;
										int num276 = num258;
										int num277 = num208;
										void* ptr146 = ptr145;
										int num278 = num275;
										int num279 = num276;
										switch (num277)
										{
										case 2:
											((int*)ptr146)[(uint)num278] = num279;
											break;
										case 3:
											((short*)ptr146)[(uint)num278] = (short)num279;
											break;
										}
										if ((num206 == 1 && (uint)num262 < (uint)num215) || (num208 != 3 && (uint)(num262 + 65535) < (uint)num258) || LZ4_read32.Invoke(ptr138) != LZ4_read32.Invoke(ptr121))
										{
											continue;
										}
										goto IL_501d;
									}
									break;
									IL_5043:
									void* ptr147 = ptr121;
									if (ptr138 > ptr132 && (byte)((sbyte*)ptr121)[-1] == (byte)((sbyte*)ptr138)[-1])
									{
										do
										{
											ptr121 = (byte*)ptr121 + -1;
											ptr138 = (byte*)ptr138 + -1;
										}
										while (ptr121 > ptr125 && ptr138 > ptr132 && (byte)((sbyte*)ptr121)[-1] == (byte)((sbyte*)ptr138)[-1]);
									}
									int num280 = (int)((long)ptr121 - (long)ptr125);
									void* ptr148 = ptr130;
									ptr130 = (byte*)ptr148 + 1;
									void* ptr149 = ptr148;
									if (num209 == 1 && (byte*)ptr130 + (uint)num280 + 8 + (uint)num280 / 255u > ptr131)
									{
										goto IL_515d;
									}
									if (num209 == 2 && (byte*)ptr130 + (uint)(num280 + 240) / 255u + (uint)num280 + 2 + 1 + 12 + -4 > ptr131)
									{
										ptr130 = (byte*)ptr130 + -1;
										break;
									}
									if ((uint)num280 >= 15u)
									{
										int num281 = num280 - 15;
										*(sbyte*)ptr149 = -16;
										while ((uint)num281 >= 255u)
										{
											void* ptr150 = ptr130;
											ptr130 = (byte*)ptr150 + 1;
											*(sbyte*)ptr150 = -1;
											num281 -= 255;
										}
										sbyte b5 = (sbyte)num281;
										void* ptr151 = ptr130;
										ptr130 = (byte*)ptr151 + 1;
										*(sbyte*)ptr151 = b5;
									}
									else
									{
										*(sbyte*)ptr149 = (sbyte)(num280 << 4);
									}
									byte* num282 = (byte*)ptr130 + (uint)num280;
									void* ptr152 = ptr125;
									void* ptr153 = ptr130;
									void* ptr154 = num282;
									void* ptr155 = ptr152;
									void* ptr156 = ptr153;
									void* ptr157 = ptr155;
									void* ptr158 = ptr154;
									do
									{
										llvm_memcpy_p0_p0_i64.Invoke(ptr156, ptr157, 8L, isVolatile: false);
										ptr156 = (byte*)ptr156 + 8;
										ptr157 = (byte*)ptr157 + 8;
									}
									while (ptr156 < ptr158);
									ptr130 = (byte*)ptr130 + (uint)num280;
									while (true)
									{
										if (num209 == 2 && (byte*)ptr130 + 2 + 1 + 12 + -4 > ptr131)
										{
											ptr130 = ptr149;
											goto end_IL_4929;
										}
										if (num214 != 0)
										{
											LZ4_writeLE16.Invoke(ptr130, (short)num216);
											ptr130 = (byte*)ptr130 + 2;
										}
										else
										{
											LZ4_writeLE16.Invoke(ptr130, (short)((long)ptr121 - (long)ptr138));
											ptr130 = (byte*)ptr130 + 2;
										}
										void* ptr159;
										int num284;
										if ((num207 == 2 || num207 == 3) && ptr132 == ptr123)
										{
											ptr159 = (byte*)ptr121 + ((long)ptr124 - (long)ptr138);
											if (ptr159 > ptr128)
											{
												ptr159 = ptr128;
											}
											void* intPtr2 = ptr159;
											sbyte* ptr160 = (sbyte*)ptr138 + 4;
											sbyte* ptr161 = (sbyte*)ptr121 + 4;
											void* ptr162 = intPtr2;
											void* ptr163 = ptr160;
											void* ptr164 = ptr161;
											void* ptr165 = ptr164;
											if (ptr164 < (byte*)ptr162 + -7)
											{
												long num283 = LZ4_read_ARCH.Invoke(ptr163) ^ LZ4_read_ARCH.Invoke(ptr164);
												if (num283 != 0L)
												{
													num284 = LZ4_NbCommonBytes.Invoke(num283);
													goto IL_5629;
												}
												ptr164 = (byte*)ptr164 + 8;
												ptr163 = (byte*)ptr163 + 8;
											}
											while (true)
											{
												if (ptr164 < (byte*)ptr162 + -7)
												{
													long num285 = LZ4_read_ARCH.Invoke(ptr163) ^ LZ4_read_ARCH.Invoke(ptr164);
													if (num285 == 0L)
													{
														ptr164 = (byte*)ptr164 + 8;
														ptr163 = (byte*)ptr163 + 8;
														continue;
													}
													num284 = (int)((long)((byte*)ptr164 + (uint)LZ4_NbCommonBytes.Invoke(num285)) - (long)ptr165);
													break;
												}
												if (ptr164 < (byte*)ptr162 + -3 && LZ4_read32.Invoke(ptr163) == LZ4_read32.Invoke(ptr164))
												{
													ptr164 = (byte*)ptr164 + 4;
													ptr163 = (byte*)ptr163 + 4;
												}
												if (ptr164 < (byte*)ptr162 + -1 && (ushort)LZ4_read16.Invoke(ptr163) == (ushort)LZ4_read16.Invoke(ptr164))
												{
													ptr164 = (byte*)ptr164 + 2;
													ptr163 = (byte*)ptr163 + 2;
												}
												if (ptr164 < ptr162 && (byte)(*(sbyte*)ptr163) == (byte)(*(sbyte*)ptr164))
												{
													ptr164 = (byte*)ptr164 + 1;
												}
												num284 = (int)((long)ptr164 - (long)ptr165);
												break;
											}
											goto IL_5629;
										}
										sbyte* ptr166 = (sbyte*)ptr138 + 4;
										sbyte* ptr167 = (sbyte*)ptr121 + 4;
										void* ptr168 = ptr128;
										void* ptr169 = ptr166;
										void* ptr170 = ptr167;
										void* ptr171 = ptr170;
										int num287;
										if (ptr170 < (byte*)ptr168 + -7)
										{
											long num286 = LZ4_read_ARCH.Invoke(ptr169) ^ LZ4_read_ARCH.Invoke(ptr170);
											if (num286 != 0L)
											{
												num287 = LZ4_NbCommonBytes.Invoke(num286);
												goto IL_5af4;
											}
											ptr170 = (byte*)ptr170 + 8;
											ptr169 = (byte*)ptr169 + 8;
										}
										while (true)
										{
											if (ptr170 < (byte*)ptr168 + -7)
											{
												long num288 = LZ4_read_ARCH.Invoke(ptr169) ^ LZ4_read_ARCH.Invoke(ptr170);
												if (num288 == 0L)
												{
													ptr170 = (byte*)ptr170 + 8;
													ptr169 = (byte*)ptr169 + 8;
													continue;
												}
												num287 = (int)((long)((byte*)ptr170 + (uint)LZ4_NbCommonBytes.Invoke(num288)) - (long)ptr171);
												break;
											}
											if (ptr170 < (byte*)ptr168 + -3 && LZ4_read32.Invoke(ptr169) == LZ4_read32.Invoke(ptr170))
											{
												ptr170 = (byte*)ptr170 + 4;
												ptr169 = (byte*)ptr169 + 4;
											}
											if (ptr170 < (byte*)ptr168 + -1 && (ushort)LZ4_read16.Invoke(ptr169) == (ushort)LZ4_read16.Invoke(ptr170))
											{
												ptr170 = (byte*)ptr170 + 2;
												ptr169 = (byte*)ptr169 + 2;
											}
											if (ptr170 < ptr168 && (byte)(*(sbyte*)ptr169) == (byte)(*(sbyte*)ptr170))
											{
												ptr170 = (byte*)ptr170 + 1;
											}
											num287 = (int)((long)ptr170 - (long)ptr171);
											break;
										}
										goto IL_5af4;
										IL_5af4:
										int num289 = num287;
										ptr121 = (byte*)ptr121 + ((long)(uint)num289 + 4L);
										goto IL_5b20;
										IL_5629:
										num289 = num284;
										ptr121 = (byte*)ptr121 + ((long)(uint)num289 + 4L);
										if (ptr121 != ptr159)
										{
											goto IL_5b20;
										}
										void* ptr172 = ptr119;
										void* ptr173 = ptr159;
										void* ptr174 = ptr128;
										void* ptr175 = ptr172;
										void* ptr176 = ptr173;
										void* ptr177 = ptr176;
										int num291;
										if (ptr176 < (byte*)ptr174 + -7)
										{
											long num290 = LZ4_read_ARCH.Invoke(ptr175) ^ LZ4_read_ARCH.Invoke(ptr176);
											if (num290 != 0L)
											{
												num291 = LZ4_NbCommonBytes.Invoke(num290);
												goto IL_5887;
											}
											ptr176 = (byte*)ptr176 + 8;
											ptr175 = (byte*)ptr175 + 8;
										}
										while (true)
										{
											if (ptr176 < (byte*)ptr174 + -7)
											{
												long num292 = LZ4_read_ARCH.Invoke(ptr175) ^ LZ4_read_ARCH.Invoke(ptr176);
												if (num292 == 0L)
												{
													ptr176 = (byte*)ptr176 + 8;
													ptr175 = (byte*)ptr175 + 8;
													continue;
												}
												num291 = (int)((long)((byte*)ptr176 + (uint)LZ4_NbCommonBytes.Invoke(num292)) - (long)ptr177);
												break;
											}
											if (ptr176 < (byte*)ptr174 + -3 && LZ4_read32.Invoke(ptr175) == LZ4_read32.Invoke(ptr176))
											{
												ptr176 = (byte*)ptr176 + 4;
												ptr175 = (byte*)ptr175 + 4;
											}
											if (ptr176 < (byte*)ptr174 + -1 && (ushort)LZ4_read16.Invoke(ptr175) == (ushort)LZ4_read16.Invoke(ptr176))
											{
												ptr176 = (byte*)ptr176 + 2;
												ptr175 = (byte*)ptr175 + 2;
											}
											if (ptr176 < ptr174 && (byte)(*(sbyte*)ptr175) == (byte)(*(sbyte*)ptr176))
											{
												ptr176 = (byte*)ptr176 + 1;
											}
											num291 = (int)((long)ptr176 - (long)ptr177);
											break;
										}
										goto IL_5887;
										IL_5887:
										int num293 = num291;
										num289 += num293;
										ptr121 = (byte*)ptr121 + (uint)num293;
										goto IL_5b20;
										IL_5b20:
										if (num209 != 0 && (byte*)ptr130 + 6 + (uint)(num289 + 240) / 255u > ptr131)
										{
											if (num209 != 2)
											{
												break;
											}
											int num294 = 14 + ((int)((long)ptr131 - (long)ptr130) - 1 - 5) * 255;
											ptr121 = (byte*)ptr121 + (0L - (long)(uint)(num289 - num294));
											num289 = num294;
											if (ptr121 <= ptr147)
											{
												for (void* ptr178 = ptr121; ptr178 <= ptr147; ptr178 = (byte*)ptr178 + 1)
												{
													void* ptr179 = ptr178;
													int num295 = num208;
													void* memPtr15 = ptr179;
													int num300;
													if (num295 != 3)
													{
														long num296 = LZ4_read_ARCH.Invoke(memPtr15);
														int num297 = num295;
														long num298 = num296;
														int num299 = InstructionHelper.Select(num297 == 3, 13, 12);
														num300 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num298 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num299)) : ((num298 << 24) * 889523592379L >>> (int)(uint)(64 - num299)));
													}
													else
													{
														int num301 = LZ4_read32.Invoke(memPtr15);
														int num302 = num295;
														int num303 = num301;
														num300 = ((num302 != 3) ? (num303 * -1640531535 >>> 20) : (num303 * -1640531535 >>> 19));
													}
													int num304 = num300;
													void* ptr180 = ptr120;
													int num305 = num304;
													int num306 = num208;
													void* ptr181 = ptr180;
													int num307 = num305;
													switch (num306)
													{
													case 1:
														*(IntPtr*)((byte*)ptr181 + (nint)(uint)num307 * (nint)sizeof(void*)) = (nint)0;
														break;
													case 2:
														((int*)ptr181)[(uint)num307] = 0;
														break;
													case 3:
														((short*)ptr181)[(uint)num307] = 0;
														break;
													}
												}
											}
										}
										if ((uint)num289 >= 15u)
										{
											void* ptr182 = ptr149;
											*(sbyte*)ptr182 = (sbyte)((byte)(*(sbyte*)ptr182) + 15);
											num289 -= 15;
											LZ4_write32.Invoke(ptr130, -1);
											while ((uint)num289 >= 1020u)
											{
												ptr130 = (byte*)ptr130 + 4;
												LZ4_write32.Invoke(ptr130, -1);
												num289 -= 1020;
											}
											ptr130 = (byte*)ptr130 + (uint)num289 / 255u;
											sbyte b6 = (sbyte)((uint)num289 % 255u);
											void* ptr183 = ptr130;
											ptr130 = (byte*)ptr183 + 1;
											*(sbyte*)ptr183 = b6;
										}
										else
										{
											int num308 = (byte)(sbyte)num289;
											void* ptr184 = ptr149;
											*(sbyte*)ptr184 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr184)) + num308);
										}
										ptr125 = ptr121;
										if (ptr121 >= ptr127)
										{
											goto end_IL_4929;
										}
										sbyte* ptr185 = (sbyte*)ptr121 + -2;
										int num309 = num208;
										void* memPtr16 = ptr185;
										int num314;
										if (num309 != 3)
										{
											long num310 = LZ4_read_ARCH.Invoke(memPtr16);
											int num311 = num309;
											long num312 = num310;
											int num313 = InstructionHelper.Select(num311 == 3, 13, 12);
											num314 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num312 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num313)) : ((num312 << 24) * 889523592379L >>> (int)(uint)(64 - num313)));
										}
										else
										{
											int num315 = LZ4_read32.Invoke(memPtr16);
											int num316 = num309;
											int num317 = num315;
											num314 = ((num316 != 3) ? (num317 * -1640531535 >>> 20) : (num317 * -1640531535 >>> 19));
										}
										int num318 = num314;
										if (num208 == 1)
										{
											*(byte**)((byte*)ptr120 + (nint)(uint)num318 * (nint)sizeof(void*)) = (byte*)ptr121 + -2;
										}
										else
										{
											int num319 = (int)((long)((byte*)ptr121 + -2) - (long)ptr122);
											void* ptr186 = ptr120;
											int num320 = num318;
											int num321 = num319;
											int num322 = num208;
											void* ptr187 = ptr186;
											int num323 = num320;
											int num324 = num321;
											switch (num322)
											{
											case 2:
												((int*)ptr187)[(uint)num323] = num324;
												break;
											case 3:
												((short*)ptr187)[(uint)num323] = (short)num324;
												break;
											}
										}
										if (num208 == 1)
										{
											void* ptr188 = ptr120;
											void* ptr189 = ptr121;
											int num325 = num208;
											void* tableBase2 = ptr188;
											void* ptr190 = ptr189;
											void* ptr191 = ptr190;
											int num326 = num325;
											void* memPtr17 = ptr191;
											int h2;
											if (num326 != 3)
											{
												long num327 = LZ4_read_ARCH.Invoke(memPtr17);
												int num328 = num326;
												long num329 = num327;
												int num330 = InstructionHelper.Select(num328 == 3, 13, 12);
												h2 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num329 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num330)) : ((num329 << 24) * 889523592379L >>> (int)(uint)(64 - num330)));
											}
											else
											{
												int num331 = LZ4_read32.Invoke(memPtr17);
												int num332 = num326;
												int num333 = num331;
												h2 = ((num332 != 3) ? (num333 * -1640531535 >>> 20) : (num333 * -1640531535 >>> 19));
											}
											ptr138 = LZ4_getPositionOnHash.Invoke(h2, tableBase2, num325);
											void* ptr192 = ptr120;
											void* ptr193 = ptr121;
											int num334 = num208;
											void* ptr194 = ptr192;
											void* ptr195 = ptr193;
											void* ptr196 = ptr195;
											int num335 = num334;
											void* memPtr18 = ptr196;
											int num340;
											if (num335 != 3)
											{
												long num336 = LZ4_read_ARCH.Invoke(memPtr18);
												int num337 = num335;
												long num338 = num336;
												int num339 = InstructionHelper.Select(num337 == 3, 13, 12);
												num340 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num338 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num339)) : ((num338 << 24) * 889523592379L >>> (int)(uint)(64 - num339)));
											}
											else
											{
												int num341 = LZ4_read32.Invoke(memPtr18);
												int num342 = num335;
												int num343 = num341;
												num340 = ((num342 != 3) ? (num343 * -1640531535 >>> 20) : (num343 * -1640531535 >>> 19));
											}
											*(void**)((byte*)ptr194 + (nint)(uint)num340 * (nint)sizeof(void*)) = ptr195;
											if ((byte*)ptr138 + 65535 >= ptr121 && LZ4_read32.Invoke(ptr138) == LZ4_read32.Invoke(ptr121))
											{
												void* ptr197 = ptr130;
												ptr130 = (byte*)ptr197 + 1;
												ptr149 = ptr197;
												*(sbyte*)ptr149 = 0;
												continue;
											}
										}
										else
										{
											void* ptr198 = ptr121;
											int num344 = num208;
											void* memPtr19 = ptr198;
											int num349;
											if (num344 != 3)
											{
												long num345 = LZ4_read_ARCH.Invoke(memPtr19);
												int num346 = num344;
												long num347 = num345;
												int num348 = InstructionHelper.Select(num346 == 3, 13, 12);
												num349 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num347 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num348)) : ((num347 << 24) * 889523592379L >>> (int)(uint)(64 - num348)));
											}
											else
											{
												int num350 = LZ4_read32.Invoke(memPtr19);
												int num351 = num344;
												int num352 = num350;
												num349 = ((num351 != 3) ? (num352 * -1640531535 >>> 20) : (num352 * -1640531535 >>> 19));
											}
											int num353 = num349;
											int num354 = (int)((long)ptr121 - (long)ptr122);
											void* ptr199 = ptr120;
											int num355 = num353;
											int num356 = num208;
											void* ptr200 = ptr199;
											int num357 = num355;
											int num358 = num356 switch
											{
												2 => ((int*)ptr200)[(uint)num357], 
												3 => (ushort)((short*)ptr200)[(uint)num357], 
												_ => 0, 
											};
											switch (num207)
											{
											case 3:
												if ((uint)num358 < (uint)currentOffset2)
												{
													int num359 = num353;
													int num360 = 2;
													void* ptr201 = dictCtx2;
													int num361 = num359;
													num358 = num360 switch
													{
														2 => ((int*)ptr201)[(uint)num361], 
														3 => (ushort)((short*)ptr201)[(uint)num361], 
														_ => 0, 
													};
													ptr138 = (byte*)ptr129 + (uint)num358;
													ptr132 = ptr123;
													num358 += num213;
												}
												else
												{
													ptr138 = (byte*)ptr122 + (uint)num358;
													ptr132 = ptr119;
												}
												break;
											case 2:
												if ((uint)num358 < (uint)currentOffset2)
												{
													ptr138 = (byte*)ptr129 + (uint)num358;
													ptr132 = ptr123;
												}
												else
												{
													ptr138 = (byte*)ptr122 + (uint)num358;
													ptr132 = ptr119;
												}
												break;
											default:
												ptr138 = (byte*)ptr122 + (uint)num358;
												break;
											}
											void* ptr202 = ptr120;
											int num362 = num353;
											int num363 = num354;
											int num364 = num208;
											void* ptr203 = ptr202;
											int num365 = num362;
											int num366 = num363;
											switch (num364)
											{
											case 2:
												((int*)ptr203)[(uint)num365] = num366;
												break;
											case 3:
												((short*)ptr203)[(uint)num365] = (short)num366;
												break;
											}
											if ((num206 != 1 || (uint)num358 >= (uint)num215) && (num208 == 3 || (uint)(num358 + 65535) >= (uint)num354) && LZ4_read32.Invoke(ptr138) == LZ4_read32.Invoke(ptr121))
											{
												void* ptr204 = ptr130;
												ptr130 = (byte*)ptr204 + 1;
												ptr149 = ptr204;
												*(sbyte*)ptr149 = 0;
												if (num214 != 0)
												{
													num216 = num354 - num358;
												}
												continue;
											}
										}
										goto IL_694a;
									}
									goto IL_5ded;
									IL_694a:
									sbyte* ptr205 = (sbyte*)ptr121 + 1;
									ptr121 = ptr205;
									int num367 = num208;
									void* memPtr20 = ptr205;
									int num372;
									if (num367 != 3)
									{
										long num368 = LZ4_read_ARCH.Invoke(memPtr20);
										int num369 = num367;
										long num370 = num368;
										int num371 = InstructionHelper.Select(num369 == 3, 13, 12);
										num372 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num370 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num371)) : ((num370 << 24) * 889523592379L >>> (int)(uint)(64 - num371)));
									}
									else
									{
										int num373 = LZ4_read32.Invoke(memPtr20);
										int num374 = num367;
										int num375 = num373;
										num372 = ((num374 != 3) ? (num375 * -1640531535 >>> 20) : (num375 * -1640531535 >>> 19));
									}
									num242 = num372;
									continue;
									IL_501d:
									if (num214 != 0)
									{
										num216 = num258 - num262;
									}
									goto IL_5043;
									continue;
									end_IL_4929:
									break;
								}
							}
							long num376 = (long)ptr126 - (long)ptr125;
							if (num209 != 0 && (byte*)ptr130 + num376 + 1 + (ulong)(num376 + 255L - 15L) / 255uL > ptr131)
							{
								if (num209 != 2)
								{
									num217 = 0;
									goto IL_6cad;
								}
								num376 = (long)ptr131 - (long)ptr130 - 1L;
								num376 -= (long)((ulong)(num376 + 256L - 15L) / 256uL);
							}
							if ((ulong)num376 >= 15uL)
							{
								long num377 = num376 - 15L;
								void* ptr206 = ptr130;
								ptr130 = (byte*)ptr206 + 1;
								*(sbyte*)ptr206 = -16;
								while ((ulong)num377 >= 255uL)
								{
									void* ptr207 = ptr130;
									ptr130 = (byte*)ptr207 + 1;
									*(sbyte*)ptr207 = -1;
									num377 -= 255L;
								}
								sbyte b7 = (sbyte)num377;
								void* ptr208 = ptr130;
								ptr130 = (byte*)ptr208 + 1;
								*(sbyte*)ptr208 = b7;
							}
							else
							{
								sbyte b8 = (sbyte)(num376 << 4);
								void* ptr209 = ptr130;
								ptr130 = (byte*)ptr209 + 1;
								*(sbyte*)ptr209 = b8;
							}
							llvm_memcpy_p0_p0_i64.Invoke(ptr130, ptr125, num376, isVolatile: false);
							ptr121 = (byte*)ptr125 + num376;
							ptr130 = (byte*)ptr130 + num376;
							if (num209 == 2)
							{
								*(int*)ptr117 = (int)((long)ptr121 - (long)ptr119);
							}
							num217 = (int)((long)ptr130 - (long)ptr118);
						}
						goto IL_6cad;
					}
					if (num196 != 0 && num197 <= 0)
					{
						result2 = 0;
					}
					else
					{
						*(sbyte*)ptr110 = 0;
						if (num196 == 2)
						{
							*(int*)ptr109 = 0;
						}
						result2 = 1;
					}
				}
				goto IL_6cb7;
			}
			if (inputSize < 65547)
			{
				int num378 = num;
				int num379 = maxOutputSize;
				int num380 = inputSize;
				void* ptr210 = dest;
				void* ptr211 = source;
				void* ptr212 = ptr;
				int num381 = num378;
				int num382 = 0;
				int num383 = 0;
				int num384 = 3;
				int num385 = 1;
				int num386 = num379;
				void* ptr213 = null;
				int num387 = num380;
				void* ptr214 = ptr210;
				void* ptr215 = ptr211;
				void* ptr216 = ptr212;
				if ((uint)num387 > 2113929216u)
				{
					result3 = 0;
				}
				else
				{
					if (num387 != 0)
					{
						int num388 = num382;
						int num389 = num383;
						int num390 = num384;
						int num391 = num385;
						int num392 = num386;
						void* ptr217 = ptr213;
						int num393 = num387;
						void* ptr218 = ptr214;
						void* ptr219 = ptr215;
						void* ptr220 = ptr216;
						int num394 = num381;
						int num395 = num388;
						int num396 = num389;
						int num397 = num390;
						int num398 = num391;
						int num399 = num392;
						void* ptr221 = ptr217;
						int num400 = num393;
						void* ptr222 = ptr218;
						void* ptr223 = ptr219;
						void* ptr224 = ptr220;
						void* ptr225 = ptr223;
						int currentOffset3 = ((LZ4_stream_t_internal*)ptr224)->currentOffset;
						void* ptr226 = (byte*)ptr223 + (0L - (long)(uint)currentOffset3);
						void* dictCtx3 = ((LZ4_stream_t_internal*)ptr224)->dictCtx;
						void* ptr227 = ((num396 != 3) ? ((LZ4_stream_t_internal*)ptr224)->dictionary : ((LZ4_stream_t_internal*)dictCtx3)->dictionary);
						int num401 = ((num396 != 3) ? ((LZ4_stream_t_internal*)ptr224)->dictSize : ((LZ4_stream_t_internal*)dictCtx3)->dictSize);
						int num402 = ((num396 == 3) ? (currentOffset3 - ((LZ4_stream_t_internal*)dictCtx3)->currentOffset) : 0);
						int num403 = ((num396 != 2) ? ((num396 == 3) ? 1 : 0) : (-1));
						int num404 = currentOffset3 - num401;
						void* ptr228 = ((ptr227 == null) ? ptr227 : ((byte*)ptr227 + (uint)num401));
						void* ptr229 = ptr223;
						void* ptr230 = (byte*)ptr225 + num400;
						void* ptr231 = (byte*)ptr230 + -12 + 1;
						void* ptr232 = (byte*)ptr230 + -5;
						void* ptr233 = ((ptr227 != null) ? ((num396 != 3) ? ((byte*)ptr227 + (uint)num401 + (0L - (long)(uint)currentOffset3)) : ((byte*)ptr227 + (uint)num401 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx3)->currentOffset))) : null);
						void* ptr234 = ptr222;
						void* ptr235 = (byte*)ptr234 + num399;
						int num405 = 0;
						if (num397 != 3)
						{
						}
						if (num397 != 1)
						{
						}
						if (num398 == 2 && num399 < 1)
						{
							num406 = 0;
						}
						else
						{
							void* ptr236 = (byte*)ptr223 + (0L - (long)(uint)((num396 == 1) ? num401 : 0));
							if (num396 == 3)
							{
								((LZ4_stream_t_internal*)ptr224)->dictCtx = null;
								((LZ4_stream_t_internal*)ptr224)->dictSize = num400;
							}
							else
							{
								((LZ4_stream_t_internal*)ptr224)->dictSize += num400;
							}
							((LZ4_stream_t_internal*)ptr224)->currentOffset += num400;
							((LZ4_stream_t_internal*)ptr224)->tableType = num397;
							if (num400 >= 13)
							{
								void* ptr237 = ptr225;
								int num407 = num397;
								void* memPtr21 = ptr237;
								int num412;
								if (num407 != 3)
								{
									long num408 = LZ4_read_ARCH.Invoke(memPtr21);
									int num409 = num407;
									long num410 = num408;
									int num411 = InstructionHelper.Select(num409 == 3, 13, 12);
									num412 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num410 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num411)) : ((num410 << 24) * 889523592379L >>> (int)(uint)(64 - num411)));
								}
								else
								{
									int num413 = LZ4_read32.Invoke(memPtr21);
									int num414 = num407;
									int num415 = num413;
									num412 = ((num414 != 3) ? (num415 * -1640531535 >>> 20) : (num415 * -1640531535 >>> 19));
								}
								int num416 = num412;
								if (num397 == 1)
								{
									*(void**)((byte*)ptr224 + (nint)(uint)num416 * (nint)sizeof(void*)) = ptr225;
								}
								else
								{
									void* ptr238 = ptr224;
									int num417 = num416;
									int num418 = currentOffset3;
									int num419 = num397;
									void* ptr239 = ptr238;
									int num420 = num417;
									int num421 = num418;
									switch (num419)
									{
									case 2:
										((int*)ptr239)[(uint)num420] = num421;
										break;
									case 3:
										((short*)ptr239)[(uint)num420] = (short)num421;
										break;
									}
								}
								ptr225 = (byte*)ptr225 + 1;
								void* ptr240 = ptr225;
								int num422 = num397;
								void* memPtr22 = ptr240;
								int num427;
								if (num422 != 3)
								{
									long num423 = LZ4_read_ARCH.Invoke(memPtr22);
									int num424 = num422;
									long num425 = num423;
									int num426 = InstructionHelper.Select(num424 == 3, 13, 12);
									num427 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num425 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num426)) : ((num425 << 24) * 889523592379L >>> (int)(uint)(64 - num426)));
								}
								else
								{
									int num428 = LZ4_read32.Invoke(memPtr22);
									int num429 = num422;
									int num430 = num428;
									num427 = ((num429 != 3) ? (num430 * -1640531535 >>> 20) : (num430 * -1640531535 >>> 19));
								}
								int num431 = num427;
								while (true)
								{
									void* ptr242;
									if (num397 == 1)
									{
										void* ptr241 = ptr225;
										int num432 = 1;
										int num433 = num394 << 6;
										while (true)
										{
											int num434 = num431;
											ptr225 = ptr241;
											ptr241 = (byte*)ptr241 + num432;
											num432 = checked(num433++) >> 6;
											if (ptr241 > ptr231)
											{
												break;
											}
											ptr242 = LZ4_getPositionOnHash.Invoke(num434, ptr224, num397);
											void* ptr243 = ptr241;
											int num435 = num397;
											void* memPtr23 = ptr243;
											int num440;
											if (num435 != 3)
											{
												long num436 = LZ4_read_ARCH.Invoke(memPtr23);
												int num437 = num435;
												long num438 = num436;
												int num439 = InstructionHelper.Select(num437 == 3, 13, 12);
												num440 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num438 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num439)) : ((num438 << 24) * 889523592379L >>> (int)(uint)(64 - num439)));
											}
											else
											{
												int num441 = LZ4_read32.Invoke(memPtr23);
												int num442 = num435;
												int num443 = num441;
												num440 = ((num442 != 3) ? (num443 * -1640531535 >>> 20) : (num443 * -1640531535 >>> 19));
											}
											num431 = num440;
											*(void**)((byte*)ptr224 + (nint)(uint)num434 * (nint)sizeof(void*)) = ptr225;
											if (((byte*)ptr242 + 65535 >= ptr225) ? (LZ4_read32.Invoke(ptr242) != LZ4_read32.Invoke(ptr225)) : true)
											{
												continue;
											}
											goto IL_7bad;
										}
										break;
									}
									void* ptr244 = ptr225;
									int num444 = 1;
									int num445 = num394 << 6;
									int num447;
									int num451;
									while (true)
									{
										int num446 = num431;
										num447 = (int)((long)ptr244 - (long)ptr226);
										void* ptr245 = ptr224;
										int num448 = num446;
										int num449 = num397;
										void* ptr246 = ptr245;
										int num450 = num448;
										num451 = num449 switch
										{
											2 => ((int*)ptr246)[(uint)num450], 
											3 => (ushort)((short*)ptr246)[(uint)num450], 
											_ => 0, 
										};
										ptr225 = ptr244;
										ptr244 = (byte*)ptr244 + num444;
										num444 = checked(num445++) >> 6;
										if (ptr244 > ptr231)
										{
											break;
										}
										switch (num396)
										{
										case 3:
											if ((uint)num451 < (uint)currentOffset3)
											{
												int num452 = num446;
												int num453 = 2;
												void* ptr247 = dictCtx3;
												int num454 = num452;
												num451 = num453 switch
												{
													2 => ((int*)ptr247)[(uint)num454], 
													3 => (ushort)((short*)ptr247)[(uint)num454], 
													_ => 0, 
												};
												ptr242 = (byte*)ptr233 + (uint)num451;
												num451 += num402;
												ptr236 = ptr227;
											}
											else
											{
												ptr242 = (byte*)ptr226 + (uint)num451;
												ptr236 = ptr223;
											}
											break;
										case 2:
											if ((uint)num451 < (uint)currentOffset3)
											{
												ptr242 = (byte*)ptr233 + (uint)num451;
												ptr236 = ptr227;
											}
											else
											{
												ptr242 = (byte*)ptr226 + (uint)num451;
												ptr236 = ptr223;
											}
											break;
										default:
											ptr242 = (byte*)ptr226 + (uint)num451;
											break;
										}
										void* ptr248 = ptr244;
										int num455 = num397;
										void* memPtr24 = ptr248;
										int num460;
										if (num455 != 3)
										{
											long num456 = LZ4_read_ARCH.Invoke(memPtr24);
											int num457 = num455;
											long num458 = num456;
											int num459 = InstructionHelper.Select(num457 == 3, 13, 12);
											num460 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num458 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num459)) : ((num458 << 24) * 889523592379L >>> (int)(uint)(64 - num459)));
										}
										else
										{
											int num461 = LZ4_read32.Invoke(memPtr24);
											int num462 = num455;
											int num463 = num461;
											num460 = ((num462 != 3) ? (num463 * -1640531535 >>> 20) : (num463 * -1640531535 >>> 19));
										}
										num431 = num460;
										void* ptr249 = ptr224;
										int num464 = num446;
										int num465 = num447;
										int num466 = num397;
										void* ptr250 = ptr249;
										int num467 = num464;
										int num468 = num465;
										switch (num466)
										{
										case 2:
											((int*)ptr250)[(uint)num467] = num468;
											break;
										case 3:
											((short*)ptr250)[(uint)num467] = (short)num468;
											break;
										}
										if ((num395 == 1 && (uint)num451 < (uint)num404) || (num397 != 3 && (uint)(num451 + 65535) < (uint)num447) || LZ4_read32.Invoke(ptr242) != LZ4_read32.Invoke(ptr225))
										{
											continue;
										}
										goto IL_7b87;
									}
									break;
									IL_7bad:
									void* ptr251 = ptr225;
									if (ptr242 > ptr236 && (byte)((sbyte*)ptr225)[-1] == (byte)((sbyte*)ptr242)[-1])
									{
										do
										{
											ptr225 = (byte*)ptr225 + -1;
											ptr242 = (byte*)ptr242 + -1;
										}
										while (ptr225 > ptr229 && ptr242 > ptr236 && (byte)((sbyte*)ptr225)[-1] == (byte)((sbyte*)ptr242)[-1]);
									}
									int num469 = (int)((long)ptr225 - (long)ptr229);
									void* ptr252 = ptr234;
									ptr234 = (byte*)ptr252 + 1;
									void* ptr253 = ptr252;
									if (num398 == 1 && (byte*)ptr234 + (uint)num469 + 8 + (uint)num469 / 255u > ptr235)
									{
										goto IL_7cc7;
									}
									if (num398 == 2 && (byte*)ptr234 + (uint)(num469 + 240) / 255u + (uint)num469 + 2 + 1 + 12 + -4 > ptr235)
									{
										ptr234 = (byte*)ptr234 + -1;
										break;
									}
									if ((uint)num469 >= 15u)
									{
										int num470 = num469 - 15;
										*(sbyte*)ptr253 = -16;
										while ((uint)num470 >= 255u)
										{
											void* ptr254 = ptr234;
											ptr234 = (byte*)ptr254 + 1;
											*(sbyte*)ptr254 = -1;
											num470 -= 255;
										}
										sbyte b9 = (sbyte)num470;
										void* ptr255 = ptr234;
										ptr234 = (byte*)ptr255 + 1;
										*(sbyte*)ptr255 = b9;
									}
									else
									{
										*(sbyte*)ptr253 = (sbyte)(num469 << 4);
									}
									byte* num471 = (byte*)ptr234 + (uint)num469;
									void* ptr256 = ptr229;
									void* ptr257 = ptr234;
									void* ptr258 = num471;
									void* ptr259 = ptr256;
									void* ptr260 = ptr257;
									void* ptr261 = ptr259;
									void* ptr262 = ptr258;
									do
									{
										llvm_memcpy_p0_p0_i64.Invoke(ptr260, ptr261, 8L, isVolatile: false);
										ptr260 = (byte*)ptr260 + 8;
										ptr261 = (byte*)ptr261 + 8;
									}
									while (ptr260 < ptr262);
									ptr234 = (byte*)ptr234 + (uint)num469;
									while (true)
									{
										if (num398 == 2 && (byte*)ptr234 + 2 + 1 + 12 + -4 > ptr235)
										{
											ptr234 = ptr253;
											goto end_IL_7493;
										}
										if (num403 != 0)
										{
											LZ4_writeLE16.Invoke(ptr234, (short)num405);
											ptr234 = (byte*)ptr234 + 2;
										}
										else
										{
											LZ4_writeLE16.Invoke(ptr234, (short)((long)ptr225 - (long)ptr242));
											ptr234 = (byte*)ptr234 + 2;
										}
										void* ptr263;
										int num473;
										if ((num396 == 2 || num396 == 3) && ptr236 == ptr227)
										{
											ptr263 = (byte*)ptr225 + ((long)ptr228 - (long)ptr242);
											if (ptr263 > ptr232)
											{
												ptr263 = ptr232;
											}
											void* intPtr3 = ptr263;
											sbyte* ptr264 = (sbyte*)ptr242 + 4;
											sbyte* ptr265 = (sbyte*)ptr225 + 4;
											void* ptr266 = intPtr3;
											void* ptr267 = ptr264;
											void* ptr268 = ptr265;
											void* ptr269 = ptr268;
											if (ptr268 < (byte*)ptr266 + -7)
											{
												long num472 = LZ4_read_ARCH.Invoke(ptr267) ^ LZ4_read_ARCH.Invoke(ptr268);
												if (num472 != 0L)
												{
													num473 = LZ4_NbCommonBytes.Invoke(num472);
													goto IL_8193;
												}
												ptr268 = (byte*)ptr268 + 8;
												ptr267 = (byte*)ptr267 + 8;
											}
											while (true)
											{
												if (ptr268 < (byte*)ptr266 + -7)
												{
													long num474 = LZ4_read_ARCH.Invoke(ptr267) ^ LZ4_read_ARCH.Invoke(ptr268);
													if (num474 == 0L)
													{
														ptr268 = (byte*)ptr268 + 8;
														ptr267 = (byte*)ptr267 + 8;
														continue;
													}
													num473 = (int)((long)((byte*)ptr268 + (uint)LZ4_NbCommonBytes.Invoke(num474)) - (long)ptr269);
													break;
												}
												if (ptr268 < (byte*)ptr266 + -3 && LZ4_read32.Invoke(ptr267) == LZ4_read32.Invoke(ptr268))
												{
													ptr268 = (byte*)ptr268 + 4;
													ptr267 = (byte*)ptr267 + 4;
												}
												if (ptr268 < (byte*)ptr266 + -1 && (ushort)LZ4_read16.Invoke(ptr267) == (ushort)LZ4_read16.Invoke(ptr268))
												{
													ptr268 = (byte*)ptr268 + 2;
													ptr267 = (byte*)ptr267 + 2;
												}
												if (ptr268 < ptr266 && (byte)(*(sbyte*)ptr267) == (byte)(*(sbyte*)ptr268))
												{
													ptr268 = (byte*)ptr268 + 1;
												}
												num473 = (int)((long)ptr268 - (long)ptr269);
												break;
											}
											goto IL_8193;
										}
										sbyte* ptr270 = (sbyte*)ptr242 + 4;
										sbyte* ptr271 = (sbyte*)ptr225 + 4;
										void* ptr272 = ptr232;
										void* ptr273 = ptr270;
										void* ptr274 = ptr271;
										void* ptr275 = ptr274;
										int num476;
										if (ptr274 < (byte*)ptr272 + -7)
										{
											long num475 = LZ4_read_ARCH.Invoke(ptr273) ^ LZ4_read_ARCH.Invoke(ptr274);
											if (num475 != 0L)
											{
												num476 = LZ4_NbCommonBytes.Invoke(num475);
												goto IL_865e;
											}
											ptr274 = (byte*)ptr274 + 8;
											ptr273 = (byte*)ptr273 + 8;
										}
										while (true)
										{
											if (ptr274 < (byte*)ptr272 + -7)
											{
												long num477 = LZ4_read_ARCH.Invoke(ptr273) ^ LZ4_read_ARCH.Invoke(ptr274);
												if (num477 == 0L)
												{
													ptr274 = (byte*)ptr274 + 8;
													ptr273 = (byte*)ptr273 + 8;
													continue;
												}
												num476 = (int)((long)((byte*)ptr274 + (uint)LZ4_NbCommonBytes.Invoke(num477)) - (long)ptr275);
												break;
											}
											if (ptr274 < (byte*)ptr272 + -3 && LZ4_read32.Invoke(ptr273) == LZ4_read32.Invoke(ptr274))
											{
												ptr274 = (byte*)ptr274 + 4;
												ptr273 = (byte*)ptr273 + 4;
											}
											if (ptr274 < (byte*)ptr272 + -1 && (ushort)LZ4_read16.Invoke(ptr273) == (ushort)LZ4_read16.Invoke(ptr274))
											{
												ptr274 = (byte*)ptr274 + 2;
												ptr273 = (byte*)ptr273 + 2;
											}
											if (ptr274 < ptr272 && (byte)(*(sbyte*)ptr273) == (byte)(*(sbyte*)ptr274))
											{
												ptr274 = (byte*)ptr274 + 1;
											}
											num476 = (int)((long)ptr274 - (long)ptr275);
											break;
										}
										goto IL_865e;
										IL_865e:
										int num478 = num476;
										ptr225 = (byte*)ptr225 + ((long)(uint)num478 + 4L);
										goto IL_868a;
										IL_8193:
										num478 = num473;
										ptr225 = (byte*)ptr225 + ((long)(uint)num478 + 4L);
										if (ptr225 != ptr263)
										{
											goto IL_868a;
										}
										void* ptr276 = ptr223;
										void* ptr277 = ptr263;
										void* ptr278 = ptr232;
										void* ptr279 = ptr276;
										void* ptr280 = ptr277;
										void* ptr281 = ptr280;
										int num480;
										if (ptr280 < (byte*)ptr278 + -7)
										{
											long num479 = LZ4_read_ARCH.Invoke(ptr279) ^ LZ4_read_ARCH.Invoke(ptr280);
											if (num479 != 0L)
											{
												num480 = LZ4_NbCommonBytes.Invoke(num479);
												goto IL_83f1;
											}
											ptr280 = (byte*)ptr280 + 8;
											ptr279 = (byte*)ptr279 + 8;
										}
										while (true)
										{
											if (ptr280 < (byte*)ptr278 + -7)
											{
												long num481 = LZ4_read_ARCH.Invoke(ptr279) ^ LZ4_read_ARCH.Invoke(ptr280);
												if (num481 == 0L)
												{
													ptr280 = (byte*)ptr280 + 8;
													ptr279 = (byte*)ptr279 + 8;
													continue;
												}
												num480 = (int)((long)((byte*)ptr280 + (uint)LZ4_NbCommonBytes.Invoke(num481)) - (long)ptr281);
												break;
											}
											if (ptr280 < (byte*)ptr278 + -3 && LZ4_read32.Invoke(ptr279) == LZ4_read32.Invoke(ptr280))
											{
												ptr280 = (byte*)ptr280 + 4;
												ptr279 = (byte*)ptr279 + 4;
											}
											if (ptr280 < (byte*)ptr278 + -1 && (ushort)LZ4_read16.Invoke(ptr279) == (ushort)LZ4_read16.Invoke(ptr280))
											{
												ptr280 = (byte*)ptr280 + 2;
												ptr279 = (byte*)ptr279 + 2;
											}
											if (ptr280 < ptr278 && (byte)(*(sbyte*)ptr279) == (byte)(*(sbyte*)ptr280))
											{
												ptr280 = (byte*)ptr280 + 1;
											}
											num480 = (int)((long)ptr280 - (long)ptr281);
											break;
										}
										goto IL_83f1;
										IL_83f1:
										int num482 = num480;
										num478 += num482;
										ptr225 = (byte*)ptr225 + (uint)num482;
										goto IL_868a;
										IL_868a:
										if (num398 != 0 && (byte*)ptr234 + 6 + (uint)(num478 + 240) / 255u > ptr235)
										{
											if (num398 != 2)
											{
												break;
											}
											int num483 = 14 + ((int)((long)ptr235 - (long)ptr234) - 1 - 5) * 255;
											ptr225 = (byte*)ptr225 + (0L - (long)(uint)(num478 - num483));
											num478 = num483;
											if (ptr225 <= ptr251)
											{
												for (void* ptr282 = ptr225; ptr282 <= ptr251; ptr282 = (byte*)ptr282 + 1)
												{
													void* ptr283 = ptr282;
													int num484 = num397;
													void* memPtr25 = ptr283;
													int num489;
													if (num484 != 3)
													{
														long num485 = LZ4_read_ARCH.Invoke(memPtr25);
														int num486 = num484;
														long num487 = num485;
														int num488 = InstructionHelper.Select(num486 == 3, 13, 12);
														num489 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num487 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num488)) : ((num487 << 24) * 889523592379L >>> (int)(uint)(64 - num488)));
													}
													else
													{
														int num490 = LZ4_read32.Invoke(memPtr25);
														int num491 = num484;
														int num492 = num490;
														num489 = ((num491 != 3) ? (num492 * -1640531535 >>> 20) : (num492 * -1640531535 >>> 19));
													}
													int num493 = num489;
													void* ptr284 = ptr224;
													int num494 = num493;
													int num495 = num397;
													void* ptr285 = ptr284;
													int num496 = num494;
													switch (num495)
													{
													case 1:
														*(IntPtr*)((byte*)ptr285 + (nint)(uint)num496 * (nint)sizeof(void*)) = (nint)0;
														break;
													case 2:
														((int*)ptr285)[(uint)num496] = 0;
														break;
													case 3:
														((short*)ptr285)[(uint)num496] = 0;
														break;
													}
												}
											}
										}
										if ((uint)num478 >= 15u)
										{
											void* ptr286 = ptr253;
											*(sbyte*)ptr286 = (sbyte)((byte)(*(sbyte*)ptr286) + 15);
											num478 -= 15;
											LZ4_write32.Invoke(ptr234, -1);
											while ((uint)num478 >= 1020u)
											{
												ptr234 = (byte*)ptr234 + 4;
												LZ4_write32.Invoke(ptr234, -1);
												num478 -= 1020;
											}
											ptr234 = (byte*)ptr234 + (uint)num478 / 255u;
											sbyte b10 = (sbyte)((uint)num478 % 255u);
											void* ptr287 = ptr234;
											ptr234 = (byte*)ptr287 + 1;
											*(sbyte*)ptr287 = b10;
										}
										else
										{
											int num497 = (byte)(sbyte)num478;
											void* ptr288 = ptr253;
											*(sbyte*)ptr288 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr288)) + num497);
										}
										ptr229 = ptr225;
										if (ptr225 >= ptr231)
										{
											goto end_IL_7493;
										}
										sbyte* ptr289 = (sbyte*)ptr225 + -2;
										int num498 = num397;
										void* memPtr26 = ptr289;
										int num503;
										if (num498 != 3)
										{
											long num499 = LZ4_read_ARCH.Invoke(memPtr26);
											int num500 = num498;
											long num501 = num499;
											int num502 = InstructionHelper.Select(num500 == 3, 13, 12);
											num503 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num501 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num502)) : ((num501 << 24) * 889523592379L >>> (int)(uint)(64 - num502)));
										}
										else
										{
											int num504 = LZ4_read32.Invoke(memPtr26);
											int num505 = num498;
											int num506 = num504;
											num503 = ((num505 != 3) ? (num506 * -1640531535 >>> 20) : (num506 * -1640531535 >>> 19));
										}
										int num507 = num503;
										if (num397 == 1)
										{
											*(byte**)((byte*)ptr224 + (nint)(uint)num507 * (nint)sizeof(void*)) = (byte*)ptr225 + -2;
										}
										else
										{
											int num508 = (int)((long)((byte*)ptr225 + -2) - (long)ptr226);
											void* ptr290 = ptr224;
											int num509 = num507;
											int num510 = num508;
											int num511 = num397;
											void* ptr291 = ptr290;
											int num512 = num509;
											int num513 = num510;
											switch (num511)
											{
											case 2:
												((int*)ptr291)[(uint)num512] = num513;
												break;
											case 3:
												((short*)ptr291)[(uint)num512] = (short)num513;
												break;
											}
										}
										if (num397 == 1)
										{
											void* ptr292 = ptr224;
											void* ptr293 = ptr225;
											int num514 = num397;
											void* tableBase3 = ptr292;
											void* ptr294 = ptr293;
											void* ptr295 = ptr294;
											int num515 = num514;
											void* memPtr27 = ptr295;
											int h3;
											if (num515 != 3)
											{
												long num516 = LZ4_read_ARCH.Invoke(memPtr27);
												int num517 = num515;
												long num518 = num516;
												int num519 = InstructionHelper.Select(num517 == 3, 13, 12);
												h3 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num518 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num519)) : ((num518 << 24) * 889523592379L >>> (int)(uint)(64 - num519)));
											}
											else
											{
												int num520 = LZ4_read32.Invoke(memPtr27);
												int num521 = num515;
												int num522 = num520;
												h3 = ((num521 != 3) ? (num522 * -1640531535 >>> 20) : (num522 * -1640531535 >>> 19));
											}
											ptr242 = LZ4_getPositionOnHash.Invoke(h3, tableBase3, num514);
											void* ptr296 = ptr224;
											void* ptr297 = ptr225;
											int num523 = num397;
											void* ptr298 = ptr296;
											void* ptr299 = ptr297;
											void* ptr300 = ptr299;
											int num524 = num523;
											void* memPtr28 = ptr300;
											int num529;
											if (num524 != 3)
											{
												long num525 = LZ4_read_ARCH.Invoke(memPtr28);
												int num526 = num524;
												long num527 = num525;
												int num528 = InstructionHelper.Select(num526 == 3, 13, 12);
												num529 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num527 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num528)) : ((num527 << 24) * 889523592379L >>> (int)(uint)(64 - num528)));
											}
											else
											{
												int num530 = LZ4_read32.Invoke(memPtr28);
												int num531 = num524;
												int num532 = num530;
												num529 = ((num531 != 3) ? (num532 * -1640531535 >>> 20) : (num532 * -1640531535 >>> 19));
											}
											*(void**)((byte*)ptr298 + (nint)(uint)num529 * (nint)sizeof(void*)) = ptr299;
											if ((byte*)ptr242 + 65535 >= ptr225 && LZ4_read32.Invoke(ptr242) == LZ4_read32.Invoke(ptr225))
											{
												void* ptr301 = ptr234;
												ptr234 = (byte*)ptr301 + 1;
												ptr253 = ptr301;
												*(sbyte*)ptr253 = 0;
												continue;
											}
										}
										else
										{
											void* ptr302 = ptr225;
											int num533 = num397;
											void* memPtr29 = ptr302;
											int num538;
											if (num533 != 3)
											{
												long num534 = LZ4_read_ARCH.Invoke(memPtr29);
												int num535 = num533;
												long num536 = num534;
												int num537 = InstructionHelper.Select(num535 == 3, 13, 12);
												num538 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num536 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num537)) : ((num536 << 24) * 889523592379L >>> (int)(uint)(64 - num537)));
											}
											else
											{
												int num539 = LZ4_read32.Invoke(memPtr29);
												int num540 = num533;
												int num541 = num539;
												num538 = ((num540 != 3) ? (num541 * -1640531535 >>> 20) : (num541 * -1640531535 >>> 19));
											}
											int num542 = num538;
											int num543 = (int)((long)ptr225 - (long)ptr226);
											void* ptr303 = ptr224;
											int num544 = num542;
											int num545 = num397;
											void* ptr304 = ptr303;
											int num546 = num544;
											int num547 = num545 switch
											{
												2 => ((int*)ptr304)[(uint)num546], 
												3 => (ushort)((short*)ptr304)[(uint)num546], 
												_ => 0, 
											};
											switch (num396)
											{
											case 3:
												if ((uint)num547 < (uint)currentOffset3)
												{
													int num548 = num542;
													int num549 = 2;
													void* ptr305 = dictCtx3;
													int num550 = num548;
													num547 = num549 switch
													{
														2 => ((int*)ptr305)[(uint)num550], 
														3 => (ushort)((short*)ptr305)[(uint)num550], 
														_ => 0, 
													};
													ptr242 = (byte*)ptr233 + (uint)num547;
													ptr236 = ptr227;
													num547 += num402;
												}
												else
												{
													ptr242 = (byte*)ptr226 + (uint)num547;
													ptr236 = ptr223;
												}
												break;
											case 2:
												if ((uint)num547 < (uint)currentOffset3)
												{
													ptr242 = (byte*)ptr233 + (uint)num547;
													ptr236 = ptr227;
												}
												else
												{
													ptr242 = (byte*)ptr226 + (uint)num547;
													ptr236 = ptr223;
												}
												break;
											default:
												ptr242 = (byte*)ptr226 + (uint)num547;
												break;
											}
											void* ptr306 = ptr224;
											int num551 = num542;
											int num552 = num543;
											int num553 = num397;
											void* ptr307 = ptr306;
											int num554 = num551;
											int num555 = num552;
											switch (num553)
											{
											case 2:
												((int*)ptr307)[(uint)num554] = num555;
												break;
											case 3:
												((short*)ptr307)[(uint)num554] = (short)num555;
												break;
											}
											if ((num395 != 1 || (uint)num547 >= (uint)num404) && (num397 == 3 || (uint)(num547 + 65535) >= (uint)num543) && LZ4_read32.Invoke(ptr242) == LZ4_read32.Invoke(ptr225))
											{
												void* ptr308 = ptr234;
												ptr234 = (byte*)ptr308 + 1;
												ptr253 = ptr308;
												*(sbyte*)ptr253 = 0;
												if (num403 != 0)
												{
													num405 = num543 - num547;
												}
												continue;
											}
										}
										goto IL_949e;
									}
									goto IL_8957;
									IL_949e:
									sbyte* ptr309 = (sbyte*)ptr225 + 1;
									ptr225 = ptr309;
									int num556 = num397;
									void* memPtr30 = ptr309;
									int num561;
									if (num556 != 3)
									{
										long num557 = LZ4_read_ARCH.Invoke(memPtr30);
										int num558 = num556;
										long num559 = num557;
										int num560 = InstructionHelper.Select(num558 == 3, 13, 12);
										num561 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num559 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num560)) : ((num559 << 24) * 889523592379L >>> (int)(uint)(64 - num560)));
									}
									else
									{
										int num562 = LZ4_read32.Invoke(memPtr30);
										int num563 = num556;
										int num564 = num562;
										num561 = ((num563 != 3) ? (num564 * -1640531535 >>> 20) : (num564 * -1640531535 >>> 19));
									}
									num431 = num561;
									continue;
									IL_7b87:
									if (num403 != 0)
									{
										num405 = num447 - num451;
									}
									goto IL_7bad;
									continue;
									end_IL_7493:
									break;
								}
							}
							long num565 = (long)ptr230 - (long)ptr229;
							if (num398 != 0 && (byte*)ptr234 + num565 + 1 + (ulong)(num565 + 255L - 15L) / 255uL > ptr235)
							{
								if (num398 != 2)
								{
									num406 = 0;
									goto IL_9801;
								}
								num565 = (long)ptr235 - (long)ptr234 - 1L;
								num565 -= (long)((ulong)(num565 + 256L - 15L) / 256uL);
							}
							if ((ulong)num565 >= 15uL)
							{
								long num566 = num565 - 15L;
								void* ptr310 = ptr234;
								ptr234 = (byte*)ptr310 + 1;
								*(sbyte*)ptr310 = -16;
								while ((ulong)num566 >= 255uL)
								{
									void* ptr311 = ptr234;
									ptr234 = (byte*)ptr311 + 1;
									*(sbyte*)ptr311 = -1;
									num566 -= 255L;
								}
								sbyte b11 = (sbyte)num566;
								void* ptr312 = ptr234;
								ptr234 = (byte*)ptr312 + 1;
								*(sbyte*)ptr312 = b11;
							}
							else
							{
								sbyte b12 = (sbyte)(num565 << 4);
								void* ptr313 = ptr234;
								ptr234 = (byte*)ptr313 + 1;
								*(sbyte*)ptr313 = b12;
							}
							llvm_memcpy_p0_p0_i64.Invoke(ptr234, ptr229, num565, isVolatile: false);
							ptr225 = (byte*)ptr229 + num565;
							ptr234 = (byte*)ptr234 + num565;
							if (num398 == 2)
							{
								*(int*)ptr221 = (int)((long)ptr225 - (long)ptr223);
							}
							num406 = (int)((long)ptr234 - (long)ptr222);
						}
						goto IL_9801;
					}
					if (num385 != 0 && num386 <= 0)
					{
						result3 = 0;
					}
					else
					{
						*(sbyte*)ptr214 = 0;
						if (num385 == 2)
						{
							*(int*)ptr213 = 0;
						}
						result3 = 1;
					}
				}
				goto IL_980b;
			}
			int num567 = num;
			void* ptr314 = ptr;
			int num568 = num567;
			int num569 = 0;
			int num570 = 0;
			int num571 = 2;
			int num572 = 1;
			void* ptr315 = null;
			void* ptr316 = ptr314;
			if ((uint)inputSize > 2113929216u)
			{
				result4 = 0;
			}
			else
			{
				if (inputSize != 0)
				{
					int num573 = num569;
					int num574 = num570;
					int num575 = num571;
					int num576 = num572;
					int num577 = maxOutputSize;
					void* ptr317 = ptr315;
					int num578 = inputSize;
					void* ptr318 = dest;
					void* ptr319 = source;
					void* ptr320 = ptr316;
					int num579 = num568;
					int num580 = num573;
					int num581 = num574;
					int num582 = num575;
					int num583 = num576;
					int num584 = num577;
					void* ptr321 = ptr317;
					int num585 = num578;
					void* ptr322 = ptr318;
					void* ptr323 = ptr319;
					void* ptr324 = ptr320;
					void* ptr325 = ptr323;
					int currentOffset4 = ((LZ4_stream_t_internal*)ptr324)->currentOffset;
					void* ptr326 = (byte*)ptr323 + (0L - (long)(uint)currentOffset4);
					void* dictCtx4 = ((LZ4_stream_t_internal*)ptr324)->dictCtx;
					void* ptr327 = ((num581 != 3) ? ((LZ4_stream_t_internal*)ptr324)->dictionary : ((LZ4_stream_t_internal*)dictCtx4)->dictionary);
					int num586 = ((num581 != 3) ? ((LZ4_stream_t_internal*)ptr324)->dictSize : ((LZ4_stream_t_internal*)dictCtx4)->dictSize);
					int num587 = ((num581 == 3) ? (currentOffset4 - ((LZ4_stream_t_internal*)dictCtx4)->currentOffset) : 0);
					int num588 = ((num581 != 2) ? ((num581 == 3) ? 1 : 0) : (-1));
					int num589 = currentOffset4 - num586;
					void* ptr328 = ((ptr327 == null) ? ptr327 : ((byte*)ptr327 + (uint)num586));
					void* ptr329 = ptr323;
					void* ptr330 = (byte*)ptr325 + num585;
					void* ptr331 = (byte*)ptr330 + -12 + 1;
					void* ptr332 = (byte*)ptr330 + -5;
					void* ptr333 = ((ptr327 != null) ? ((num581 != 3) ? ((byte*)ptr327 + (uint)num586 + (0L - (long)(uint)currentOffset4)) : ((byte*)ptr327 + (uint)num586 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx4)->currentOffset))) : null);
					void* ptr334 = ptr322;
					void* ptr335 = (byte*)ptr334 + num584;
					int num590 = 0;
					if (num582 != 3)
					{
					}
					if (num582 != 1)
					{
					}
					if (num583 == 2 && num584 < 1)
					{
						num591 = 0;
					}
					else
					{
						void* ptr336 = (byte*)ptr323 + (0L - (long)(uint)((num581 == 1) ? num586 : 0));
						if (num581 == 3)
						{
							((LZ4_stream_t_internal*)ptr324)->dictCtx = null;
							((LZ4_stream_t_internal*)ptr324)->dictSize = num585;
						}
						else
						{
							((LZ4_stream_t_internal*)ptr324)->dictSize += num585;
						}
						((LZ4_stream_t_internal*)ptr324)->currentOffset += num585;
						((LZ4_stream_t_internal*)ptr324)->tableType = num582;
						if (num585 >= 13)
						{
							void* ptr337 = ptr325;
							int num592 = num582;
							void* memPtr31 = ptr337;
							int num597;
							if (num592 != 3)
							{
								long num593 = LZ4_read_ARCH.Invoke(memPtr31);
								int num594 = num592;
								long num595 = num593;
								int num596 = InstructionHelper.Select(num594 == 3, 13, 12);
								num597 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num595 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num596)) : ((num595 << 24) * 889523592379L >>> (int)(uint)(64 - num596)));
							}
							else
							{
								int num598 = LZ4_read32.Invoke(memPtr31);
								int num599 = num592;
								int num600 = num598;
								num597 = ((num599 != 3) ? (num600 * -1640531535 >>> 20) : (num600 * -1640531535 >>> 19));
							}
							int num601 = num597;
							if (num582 == 1)
							{
								*(void**)((byte*)ptr324 + (nint)(uint)num601 * (nint)sizeof(void*)) = ptr325;
							}
							else
							{
								void* ptr338 = ptr324;
								int num602 = num601;
								int num603 = currentOffset4;
								int num604 = num582;
								void* ptr339 = ptr338;
								int num605 = num602;
								int num606 = num603;
								switch (num604)
								{
								case 2:
									((int*)ptr339)[(uint)num605] = num606;
									break;
								case 3:
									((short*)ptr339)[(uint)num605] = (short)num606;
									break;
								}
							}
							ptr325 = (byte*)ptr325 + 1;
							void* ptr340 = ptr325;
							int num607 = num582;
							void* memPtr32 = ptr340;
							int num612;
							if (num607 != 3)
							{
								long num608 = LZ4_read_ARCH.Invoke(memPtr32);
								int num609 = num607;
								long num610 = num608;
								int num611 = InstructionHelper.Select(num609 == 3, 13, 12);
								num612 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num610 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num611)) : ((num610 << 24) * 889523592379L >>> (int)(uint)(64 - num611)));
							}
							else
							{
								int num613 = LZ4_read32.Invoke(memPtr32);
								int num614 = num607;
								int num615 = num613;
								num612 = ((num614 != 3) ? (num615 * -1640531535 >>> 20) : (num615 * -1640531535 >>> 19));
							}
							int num616 = num612;
							while (true)
							{
								void* ptr342;
								if (num582 == 1)
								{
									void* ptr341 = ptr325;
									int num617 = 1;
									int num618 = num579 << 6;
									while (true)
									{
										int num619 = num616;
										ptr325 = ptr341;
										ptr341 = (byte*)ptr341 + num617;
										num617 = checked(num618++) >> 6;
										if (ptr341 > ptr331)
										{
											break;
										}
										ptr342 = LZ4_getPositionOnHash.Invoke(num619, ptr324, num582);
										void* ptr343 = ptr341;
										int num620 = num582;
										void* memPtr33 = ptr343;
										int num625;
										if (num620 != 3)
										{
											long num621 = LZ4_read_ARCH.Invoke(memPtr33);
											int num622 = num620;
											long num623 = num621;
											int num624 = InstructionHelper.Select(num622 == 3, 13, 12);
											num625 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num623 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num624)) : ((num623 << 24) * 889523592379L >>> (int)(uint)(64 - num624)));
										}
										else
										{
											int num626 = LZ4_read32.Invoke(memPtr33);
											int num627 = num620;
											int num628 = num626;
											num625 = ((num627 != 3) ? (num628 * -1640531535 >>> 20) : (num628 * -1640531535 >>> 19));
										}
										num616 = num625;
										*(void**)((byte*)ptr324 + (nint)(uint)num619 * (nint)sizeof(void*)) = ptr325;
										if (((byte*)ptr342 + 65535 >= ptr325) ? (LZ4_read32.Invoke(ptr342) != LZ4_read32.Invoke(ptr325)) : true)
										{
											continue;
										}
										goto IL_a6e7;
									}
									break;
								}
								void* ptr344 = ptr325;
								int num629 = 1;
								int num630 = num579 << 6;
								int num632;
								int num636;
								while (true)
								{
									int num631 = num616;
									num632 = (int)((long)ptr344 - (long)ptr326);
									void* ptr345 = ptr324;
									int num633 = num631;
									int num634 = num582;
									void* ptr346 = ptr345;
									int num635 = num633;
									num636 = num634 switch
									{
										2 => ((int*)ptr346)[(uint)num635], 
										3 => (ushort)((short*)ptr346)[(uint)num635], 
										_ => 0, 
									};
									ptr325 = ptr344;
									ptr344 = (byte*)ptr344 + num629;
									num629 = checked(num630++) >> 6;
									if (ptr344 > ptr331)
									{
										break;
									}
									switch (num581)
									{
									case 3:
										if ((uint)num636 < (uint)currentOffset4)
										{
											int num637 = num631;
											int num638 = 2;
											void* ptr347 = dictCtx4;
											int num639 = num637;
											num636 = num638 switch
											{
												2 => ((int*)ptr347)[(uint)num639], 
												3 => (ushort)((short*)ptr347)[(uint)num639], 
												_ => 0, 
											};
											ptr342 = (byte*)ptr333 + (uint)num636;
											num636 += num587;
											ptr336 = ptr327;
										}
										else
										{
											ptr342 = (byte*)ptr326 + (uint)num636;
											ptr336 = ptr323;
										}
										break;
									case 2:
										if ((uint)num636 < (uint)currentOffset4)
										{
											ptr342 = (byte*)ptr333 + (uint)num636;
											ptr336 = ptr327;
										}
										else
										{
											ptr342 = (byte*)ptr326 + (uint)num636;
											ptr336 = ptr323;
										}
										break;
									default:
										ptr342 = (byte*)ptr326 + (uint)num636;
										break;
									}
									void* ptr348 = ptr344;
									int num640 = num582;
									void* memPtr34 = ptr348;
									int num645;
									if (num640 != 3)
									{
										long num641 = LZ4_read_ARCH.Invoke(memPtr34);
										int num642 = num640;
										long num643 = num641;
										int num644 = InstructionHelper.Select(num642 == 3, 13, 12);
										num645 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num643 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num644)) : ((num643 << 24) * 889523592379L >>> (int)(uint)(64 - num644)));
									}
									else
									{
										int num646 = LZ4_read32.Invoke(memPtr34);
										int num647 = num640;
										int num648 = num646;
										num645 = ((num647 != 3) ? (num648 * -1640531535 >>> 20) : (num648 * -1640531535 >>> 19));
									}
									num616 = num645;
									void* ptr349 = ptr324;
									int num649 = num631;
									int num650 = num632;
									int num651 = num582;
									void* ptr350 = ptr349;
									int num652 = num649;
									int num653 = num650;
									switch (num651)
									{
									case 2:
										((int*)ptr350)[(uint)num652] = num653;
										break;
									case 3:
										((short*)ptr350)[(uint)num652] = (short)num653;
										break;
									}
									if ((num580 == 1 && (uint)num636 < (uint)num589) || (num582 != 3 && (uint)(num636 + 65535) < (uint)num632) || LZ4_read32.Invoke(ptr342) != LZ4_read32.Invoke(ptr325))
									{
										continue;
									}
									goto IL_a6c1;
								}
								break;
								IL_a6e7:
								void* ptr351 = ptr325;
								if (ptr342 > ptr336 && (byte)((sbyte*)ptr325)[-1] == (byte)((sbyte*)ptr342)[-1])
								{
									do
									{
										ptr325 = (byte*)ptr325 + -1;
										ptr342 = (byte*)ptr342 + -1;
									}
									while (ptr325 > ptr329 && ptr342 > ptr336 && (byte)((sbyte*)ptr325)[-1] == (byte)((sbyte*)ptr342)[-1]);
								}
								int num654 = (int)((long)ptr325 - (long)ptr329);
								void* ptr352 = ptr334;
								ptr334 = (byte*)ptr352 + 1;
								void* ptr353 = ptr352;
								if (num583 == 1 && (byte*)ptr334 + (uint)num654 + 8 + (uint)num654 / 255u > ptr335)
								{
									goto IL_a801;
								}
								if (num583 == 2 && (byte*)ptr334 + (uint)(num654 + 240) / 255u + (uint)num654 + 2 + 1 + 12 + -4 > ptr335)
								{
									ptr334 = (byte*)ptr334 + -1;
									break;
								}
								if ((uint)num654 >= 15u)
								{
									int num655 = num654 - 15;
									*(sbyte*)ptr353 = -16;
									while ((uint)num655 >= 255u)
									{
										void* ptr354 = ptr334;
										ptr334 = (byte*)ptr354 + 1;
										*(sbyte*)ptr354 = -1;
										num655 -= 255;
									}
									sbyte b13 = (sbyte)num655;
									void* ptr355 = ptr334;
									ptr334 = (byte*)ptr355 + 1;
									*(sbyte*)ptr355 = b13;
								}
								else
								{
									*(sbyte*)ptr353 = (sbyte)(num654 << 4);
								}
								byte* num656 = (byte*)ptr334 + (uint)num654;
								void* ptr356 = ptr329;
								void* ptr357 = ptr334;
								void* ptr358 = num656;
								void* ptr359 = ptr356;
								void* ptr360 = ptr357;
								void* ptr361 = ptr359;
								void* ptr362 = ptr358;
								do
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr360, ptr361, 8L, isVolatile: false);
									ptr360 = (byte*)ptr360 + 8;
									ptr361 = (byte*)ptr361 + 8;
								}
								while (ptr360 < ptr362);
								ptr334 = (byte*)ptr334 + (uint)num654;
								while (true)
								{
									if (num583 == 2 && (byte*)ptr334 + 2 + 1 + 12 + -4 > ptr335)
									{
										ptr334 = ptr353;
										goto end_IL_9fd5;
									}
									if (num588 != 0)
									{
										LZ4_writeLE16.Invoke(ptr334, (short)num590);
										ptr334 = (byte*)ptr334 + 2;
									}
									else
									{
										LZ4_writeLE16.Invoke(ptr334, (short)((long)ptr325 - (long)ptr342));
										ptr334 = (byte*)ptr334 + 2;
									}
									void* ptr363;
									int num658;
									if ((num581 == 2 || num581 == 3) && ptr336 == ptr327)
									{
										ptr363 = (byte*)ptr325 + ((long)ptr328 - (long)ptr342);
										if (ptr363 > ptr332)
										{
											ptr363 = ptr332;
										}
										void* intPtr4 = ptr363;
										sbyte* ptr364 = (sbyte*)ptr342 + 4;
										sbyte* ptr365 = (sbyte*)ptr325 + 4;
										void* ptr366 = intPtr4;
										void* ptr367 = ptr364;
										void* ptr368 = ptr365;
										void* ptr369 = ptr368;
										if (ptr368 < (byte*)ptr366 + -7)
										{
											long num657 = LZ4_read_ARCH.Invoke(ptr367) ^ LZ4_read_ARCH.Invoke(ptr368);
											if (num657 != 0L)
											{
												num658 = LZ4_NbCommonBytes.Invoke(num657);
												goto IL_accd;
											}
											ptr368 = (byte*)ptr368 + 8;
											ptr367 = (byte*)ptr367 + 8;
										}
										while (true)
										{
											if (ptr368 < (byte*)ptr366 + -7)
											{
												long num659 = LZ4_read_ARCH.Invoke(ptr367) ^ LZ4_read_ARCH.Invoke(ptr368);
												if (num659 == 0L)
												{
													ptr368 = (byte*)ptr368 + 8;
													ptr367 = (byte*)ptr367 + 8;
													continue;
												}
												num658 = (int)((long)((byte*)ptr368 + (uint)LZ4_NbCommonBytes.Invoke(num659)) - (long)ptr369);
												break;
											}
											if (ptr368 < (byte*)ptr366 + -3 && LZ4_read32.Invoke(ptr367) == LZ4_read32.Invoke(ptr368))
											{
												ptr368 = (byte*)ptr368 + 4;
												ptr367 = (byte*)ptr367 + 4;
											}
											if (ptr368 < (byte*)ptr366 + -1 && (ushort)LZ4_read16.Invoke(ptr367) == (ushort)LZ4_read16.Invoke(ptr368))
											{
												ptr368 = (byte*)ptr368 + 2;
												ptr367 = (byte*)ptr367 + 2;
											}
											if (ptr368 < ptr366 && (byte)(*(sbyte*)ptr367) == (byte)(*(sbyte*)ptr368))
											{
												ptr368 = (byte*)ptr368 + 1;
											}
											num658 = (int)((long)ptr368 - (long)ptr369);
											break;
										}
										goto IL_accd;
									}
									sbyte* ptr370 = (sbyte*)ptr342 + 4;
									sbyte* ptr371 = (sbyte*)ptr325 + 4;
									void* ptr372 = ptr332;
									void* ptr373 = ptr370;
									void* ptr374 = ptr371;
									void* ptr375 = ptr374;
									int num661;
									if (ptr374 < (byte*)ptr372 + -7)
									{
										long num660 = LZ4_read_ARCH.Invoke(ptr373) ^ LZ4_read_ARCH.Invoke(ptr374);
										if (num660 != 0L)
										{
											num661 = LZ4_NbCommonBytes.Invoke(num660);
											goto IL_b198;
										}
										ptr374 = (byte*)ptr374 + 8;
										ptr373 = (byte*)ptr373 + 8;
									}
									while (true)
									{
										if (ptr374 < (byte*)ptr372 + -7)
										{
											long num662 = LZ4_read_ARCH.Invoke(ptr373) ^ LZ4_read_ARCH.Invoke(ptr374);
											if (num662 == 0L)
											{
												ptr374 = (byte*)ptr374 + 8;
												ptr373 = (byte*)ptr373 + 8;
												continue;
											}
											num661 = (int)((long)((byte*)ptr374 + (uint)LZ4_NbCommonBytes.Invoke(num662)) - (long)ptr375);
											break;
										}
										if (ptr374 < (byte*)ptr372 + -3 && LZ4_read32.Invoke(ptr373) == LZ4_read32.Invoke(ptr374))
										{
											ptr374 = (byte*)ptr374 + 4;
											ptr373 = (byte*)ptr373 + 4;
										}
										if (ptr374 < (byte*)ptr372 + -1 && (ushort)LZ4_read16.Invoke(ptr373) == (ushort)LZ4_read16.Invoke(ptr374))
										{
											ptr374 = (byte*)ptr374 + 2;
											ptr373 = (byte*)ptr373 + 2;
										}
										if (ptr374 < ptr372 && (byte)(*(sbyte*)ptr373) == (byte)(*(sbyte*)ptr374))
										{
											ptr374 = (byte*)ptr374 + 1;
										}
										num661 = (int)((long)ptr374 - (long)ptr375);
										break;
									}
									goto IL_b198;
									IL_b198:
									int num663 = num661;
									ptr325 = (byte*)ptr325 + ((long)(uint)num663 + 4L);
									goto IL_b1c4;
									IL_accd:
									num663 = num658;
									ptr325 = (byte*)ptr325 + ((long)(uint)num663 + 4L);
									if (ptr325 != ptr363)
									{
										goto IL_b1c4;
									}
									void* ptr376 = ptr323;
									void* ptr377 = ptr363;
									void* ptr378 = ptr332;
									void* ptr379 = ptr376;
									void* ptr380 = ptr377;
									void* ptr381 = ptr380;
									int num665;
									if (ptr380 < (byte*)ptr378 + -7)
									{
										long num664 = LZ4_read_ARCH.Invoke(ptr379) ^ LZ4_read_ARCH.Invoke(ptr380);
										if (num664 != 0L)
										{
											num665 = LZ4_NbCommonBytes.Invoke(num664);
											goto IL_af2b;
										}
										ptr380 = (byte*)ptr380 + 8;
										ptr379 = (byte*)ptr379 + 8;
									}
									while (true)
									{
										if (ptr380 < (byte*)ptr378 + -7)
										{
											long num666 = LZ4_read_ARCH.Invoke(ptr379) ^ LZ4_read_ARCH.Invoke(ptr380);
											if (num666 == 0L)
											{
												ptr380 = (byte*)ptr380 + 8;
												ptr379 = (byte*)ptr379 + 8;
												continue;
											}
											num665 = (int)((long)((byte*)ptr380 + (uint)LZ4_NbCommonBytes.Invoke(num666)) - (long)ptr381);
											break;
										}
										if (ptr380 < (byte*)ptr378 + -3 && LZ4_read32.Invoke(ptr379) == LZ4_read32.Invoke(ptr380))
										{
											ptr380 = (byte*)ptr380 + 4;
											ptr379 = (byte*)ptr379 + 4;
										}
										if (ptr380 < (byte*)ptr378 + -1 && (ushort)LZ4_read16.Invoke(ptr379) == (ushort)LZ4_read16.Invoke(ptr380))
										{
											ptr380 = (byte*)ptr380 + 2;
											ptr379 = (byte*)ptr379 + 2;
										}
										if (ptr380 < ptr378 && (byte)(*(sbyte*)ptr379) == (byte)(*(sbyte*)ptr380))
										{
											ptr380 = (byte*)ptr380 + 1;
										}
										num665 = (int)((long)ptr380 - (long)ptr381);
										break;
									}
									goto IL_af2b;
									IL_af2b:
									int num667 = num665;
									num663 += num667;
									ptr325 = (byte*)ptr325 + (uint)num667;
									goto IL_b1c4;
									IL_b1c4:
									if (num583 != 0 && (byte*)ptr334 + 6 + (uint)(num663 + 240) / 255u > ptr335)
									{
										if (num583 != 2)
										{
											break;
										}
										int num668 = 14 + ((int)((long)ptr335 - (long)ptr334) - 1 - 5) * 255;
										ptr325 = (byte*)ptr325 + (0L - (long)(uint)(num663 - num668));
										num663 = num668;
										if (ptr325 <= ptr351)
										{
											for (void* ptr382 = ptr325; ptr382 <= ptr351; ptr382 = (byte*)ptr382 + 1)
											{
												void* ptr383 = ptr382;
												int num669 = num582;
												void* memPtr35 = ptr383;
												int num674;
												if (num669 != 3)
												{
													long num670 = LZ4_read_ARCH.Invoke(memPtr35);
													int num671 = num669;
													long num672 = num670;
													int num673 = InstructionHelper.Select(num671 == 3, 13, 12);
													num674 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num672 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num673)) : ((num672 << 24) * 889523592379L >>> (int)(uint)(64 - num673)));
												}
												else
												{
													int num675 = LZ4_read32.Invoke(memPtr35);
													int num676 = num669;
													int num677 = num675;
													num674 = ((num676 != 3) ? (num677 * -1640531535 >>> 20) : (num677 * -1640531535 >>> 19));
												}
												int num678 = num674;
												void* ptr384 = ptr324;
												int num679 = num678;
												int num680 = num582;
												void* ptr385 = ptr384;
												int num681 = num679;
												switch (num680)
												{
												case 1:
													*(IntPtr*)((byte*)ptr385 + (nint)(uint)num681 * (nint)sizeof(void*)) = (nint)0;
													break;
												case 2:
													((int*)ptr385)[(uint)num681] = 0;
													break;
												case 3:
													((short*)ptr385)[(uint)num681] = 0;
													break;
												}
											}
										}
									}
									if ((uint)num663 >= 15u)
									{
										void* ptr386 = ptr353;
										*(sbyte*)ptr386 = (sbyte)((byte)(*(sbyte*)ptr386) + 15);
										num663 -= 15;
										LZ4_write32.Invoke(ptr334, -1);
										while ((uint)num663 >= 1020u)
										{
											ptr334 = (byte*)ptr334 + 4;
											LZ4_write32.Invoke(ptr334, -1);
											num663 -= 1020;
										}
										ptr334 = (byte*)ptr334 + (uint)num663 / 255u;
										sbyte b14 = (sbyte)((uint)num663 % 255u);
										void* ptr387 = ptr334;
										ptr334 = (byte*)ptr387 + 1;
										*(sbyte*)ptr387 = b14;
									}
									else
									{
										int num682 = (byte)(sbyte)num663;
										void* ptr388 = ptr353;
										*(sbyte*)ptr388 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr388)) + num682);
									}
									ptr329 = ptr325;
									if (ptr325 >= ptr331)
									{
										goto end_IL_9fd5;
									}
									sbyte* ptr389 = (sbyte*)ptr325 + -2;
									int num683 = num582;
									void* memPtr36 = ptr389;
									int num688;
									if (num683 != 3)
									{
										long num684 = LZ4_read_ARCH.Invoke(memPtr36);
										int num685 = num683;
										long num686 = num684;
										int num687 = InstructionHelper.Select(num685 == 3, 13, 12);
										num688 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num686 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num687)) : ((num686 << 24) * 889523592379L >>> (int)(uint)(64 - num687)));
									}
									else
									{
										int num689 = LZ4_read32.Invoke(memPtr36);
										int num690 = num683;
										int num691 = num689;
										num688 = ((num690 != 3) ? (num691 * -1640531535 >>> 20) : (num691 * -1640531535 >>> 19));
									}
									int num692 = num688;
									if (num582 == 1)
									{
										*(byte**)((byte*)ptr324 + (nint)(uint)num692 * (nint)sizeof(void*)) = (byte*)ptr325 + -2;
									}
									else
									{
										int num693 = (int)((long)((byte*)ptr325 + -2) - (long)ptr326);
										void* ptr390 = ptr324;
										int num694 = num692;
										int num695 = num693;
										int num696 = num582;
										void* ptr391 = ptr390;
										int num697 = num694;
										int num698 = num695;
										switch (num696)
										{
										case 2:
											((int*)ptr391)[(uint)num697] = num698;
											break;
										case 3:
											((short*)ptr391)[(uint)num697] = (short)num698;
											break;
										}
									}
									if (num582 == 1)
									{
										void* ptr392 = ptr324;
										void* ptr393 = ptr325;
										int num699 = num582;
										void* tableBase4 = ptr392;
										void* ptr394 = ptr393;
										void* ptr395 = ptr394;
										int num700 = num699;
										void* memPtr37 = ptr395;
										int h4;
										if (num700 != 3)
										{
											long num701 = LZ4_read_ARCH.Invoke(memPtr37);
											int num702 = num700;
											long num703 = num701;
											int num704 = InstructionHelper.Select(num702 == 3, 13, 12);
											h4 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num703 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num704)) : ((num703 << 24) * 889523592379L >>> (int)(uint)(64 - num704)));
										}
										else
										{
											int num705 = LZ4_read32.Invoke(memPtr37);
											int num706 = num700;
											int num707 = num705;
											h4 = ((num706 != 3) ? (num707 * -1640531535 >>> 20) : (num707 * -1640531535 >>> 19));
										}
										ptr342 = LZ4_getPositionOnHash.Invoke(h4, tableBase4, num699);
										void* ptr396 = ptr324;
										void* ptr397 = ptr325;
										int num708 = num582;
										void* ptr398 = ptr396;
										void* ptr399 = ptr397;
										void* ptr400 = ptr399;
										int num709 = num708;
										void* memPtr38 = ptr400;
										int num714;
										if (num709 != 3)
										{
											long num710 = LZ4_read_ARCH.Invoke(memPtr38);
											int num711 = num709;
											long num712 = num710;
											int num713 = InstructionHelper.Select(num711 == 3, 13, 12);
											num714 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num712 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num713)) : ((num712 << 24) * 889523592379L >>> (int)(uint)(64 - num713)));
										}
										else
										{
											int num715 = LZ4_read32.Invoke(memPtr38);
											int num716 = num709;
											int num717 = num715;
											num714 = ((num716 != 3) ? (num717 * -1640531535 >>> 20) : (num717 * -1640531535 >>> 19));
										}
										*(void**)((byte*)ptr398 + (nint)(uint)num714 * (nint)sizeof(void*)) = ptr399;
										if ((byte*)ptr342 + 65535 >= ptr325 && LZ4_read32.Invoke(ptr342) == LZ4_read32.Invoke(ptr325))
										{
											void* ptr401 = ptr334;
											ptr334 = (byte*)ptr401 + 1;
											ptr353 = ptr401;
											*(sbyte*)ptr353 = 0;
											continue;
										}
									}
									else
									{
										void* ptr402 = ptr325;
										int num718 = num582;
										void* memPtr39 = ptr402;
										int num723;
										if (num718 != 3)
										{
											long num719 = LZ4_read_ARCH.Invoke(memPtr39);
											int num720 = num718;
											long num721 = num719;
											int num722 = InstructionHelper.Select(num720 == 3, 13, 12);
											num723 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num721 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num722)) : ((num721 << 24) * 889523592379L >>> (int)(uint)(64 - num722)));
										}
										else
										{
											int num724 = LZ4_read32.Invoke(memPtr39);
											int num725 = num718;
											int num726 = num724;
											num723 = ((num725 != 3) ? (num726 * -1640531535 >>> 20) : (num726 * -1640531535 >>> 19));
										}
										int num727 = num723;
										int num728 = (int)((long)ptr325 - (long)ptr326);
										void* ptr403 = ptr324;
										int num729 = num727;
										int num730 = num582;
										void* ptr404 = ptr403;
										int num731 = num729;
										int num732 = num730 switch
										{
											2 => ((int*)ptr404)[(uint)num731], 
											3 => (ushort)((short*)ptr404)[(uint)num731], 
											_ => 0, 
										};
										switch (num581)
										{
										case 3:
											if ((uint)num732 < (uint)currentOffset4)
											{
												int num733 = num727;
												int num734 = 2;
												void* ptr405 = dictCtx4;
												int num735 = num733;
												num732 = num734 switch
												{
													2 => ((int*)ptr405)[(uint)num735], 
													3 => (ushort)((short*)ptr405)[(uint)num735], 
													_ => 0, 
												};
												ptr342 = (byte*)ptr333 + (uint)num732;
												ptr336 = ptr327;
												num732 += num587;
											}
											else
											{
												ptr342 = (byte*)ptr326 + (uint)num732;
												ptr336 = ptr323;
											}
											break;
										case 2:
											if ((uint)num732 < (uint)currentOffset4)
											{
												ptr342 = (byte*)ptr333 + (uint)num732;
												ptr336 = ptr327;
											}
											else
											{
												ptr342 = (byte*)ptr326 + (uint)num732;
												ptr336 = ptr323;
											}
											break;
										default:
											ptr342 = (byte*)ptr326 + (uint)num732;
											break;
										}
										void* ptr406 = ptr324;
										int num736 = num727;
										int num737 = num728;
										int num738 = num582;
										void* ptr407 = ptr406;
										int num739 = num736;
										int num740 = num737;
										switch (num738)
										{
										case 2:
											((int*)ptr407)[(uint)num739] = num740;
											break;
										case 3:
											((short*)ptr407)[(uint)num739] = (short)num740;
											break;
										}
										if ((num580 != 1 || (uint)num732 >= (uint)num589) && (num582 == 3 || (uint)(num732 + 65535) >= (uint)num728) && LZ4_read32.Invoke(ptr342) == LZ4_read32.Invoke(ptr325))
										{
											void* ptr408 = ptr334;
											ptr334 = (byte*)ptr408 + 1;
											ptr353 = ptr408;
											*(sbyte*)ptr353 = 0;
											if (num588 != 0)
											{
												num590 = num728 - num732;
											}
											continue;
										}
									}
									goto IL_bfd5;
								}
								goto IL_b48e;
								IL_bfd5:
								sbyte* ptr409 = (sbyte*)ptr325 + 1;
								ptr325 = ptr409;
								int num741 = num582;
								void* memPtr40 = ptr409;
								int num746;
								if (num741 != 3)
								{
									long num742 = LZ4_read_ARCH.Invoke(memPtr40);
									int num743 = num741;
									long num744 = num742;
									int num745 = InstructionHelper.Select(num743 == 3, 13, 12);
									num746 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num744 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num745)) : ((num744 << 24) * 889523592379L >>> (int)(uint)(64 - num745)));
								}
								else
								{
									int num747 = LZ4_read32.Invoke(memPtr40);
									int num748 = num741;
									int num749 = num747;
									num746 = ((num748 != 3) ? (num749 * -1640531535 >>> 20) : (num749 * -1640531535 >>> 19));
								}
								num616 = num746;
								continue;
								IL_a6c1:
								if (num588 != 0)
								{
									num590 = num632 - num636;
								}
								goto IL_a6e7;
								continue;
								end_IL_9fd5:
								break;
							}
						}
						long num750 = (long)ptr330 - (long)ptr329;
						if (num583 != 0 && (byte*)ptr334 + num750 + 1 + (ulong)(num750 + 255L - 15L) / 255uL > ptr335)
						{
							if (num583 != 2)
							{
								num591 = 0;
								goto IL_c338;
							}
							num750 = (long)ptr335 - (long)ptr334 - 1L;
							num750 -= (long)((ulong)(num750 + 256L - 15L) / 256uL);
						}
						if ((ulong)num750 >= 15uL)
						{
							long num751 = num750 - 15L;
							void* ptr410 = ptr334;
							ptr334 = (byte*)ptr410 + 1;
							*(sbyte*)ptr410 = -16;
							while ((ulong)num751 >= 255uL)
							{
								void* ptr411 = ptr334;
								ptr334 = (byte*)ptr411 + 1;
								*(sbyte*)ptr411 = -1;
								num751 -= 255L;
							}
							sbyte b15 = (sbyte)num751;
							void* ptr412 = ptr334;
							ptr334 = (byte*)ptr412 + 1;
							*(sbyte*)ptr412 = b15;
						}
						else
						{
							sbyte b16 = (sbyte)(num750 << 4);
							void* ptr413 = ptr334;
							ptr334 = (byte*)ptr413 + 1;
							*(sbyte*)ptr413 = b16;
						}
						llvm_memcpy_p0_p0_i64.Invoke(ptr334, ptr329, num750, isVolatile: false);
						ptr325 = (byte*)ptr329 + num750;
						ptr334 = (byte*)ptr334 + num750;
						if (num583 == 2)
						{
							*(int*)ptr321 = (int)((long)ptr325 - (long)ptr323);
						}
						num591 = (int)((long)ptr334 - (long)ptr322);
					}
					goto IL_c338;
				}
				if (num572 != 0 && maxOutputSize <= 0)
				{
					result4 = 0;
				}
				else
				{
					*(sbyte*)dest = 0;
					if (num572 == 2)
					{
						*(int*)ptr315 = 0;
					}
					result4 = 1;
				}
			}
			goto IL_c342;
		}
		IL_9801:
		result3 = num406;
		goto IL_980b;
		IL_c342:
		return result4;
		IL_416a:
		return result;
		IL_8957:
		num406 = 0;
		goto IL_9801;
		IL_32a0:
		num29 = 0;
		goto IL_4160;
		IL_c338:
		result4 = num591;
		goto IL_c342;
		IL_b48e:
		num591 = 0;
		goto IL_c338;
		IL_6cad:
		result2 = num217;
		goto IL_6cb7;
		IL_a801:
		num591 = 0;
		goto IL_c338;
		IL_4160:
		result = num29;
		goto IL_416a;
		IL_515d:
		num217 = 0;
		goto IL_6cad;
		IL_5ded:
		num217 = 0;
		goto IL_6cad;
		IL_2610:
		num29 = 0;
		goto IL_4160;
		IL_6cb7:
		return result2;
		IL_980b:
		return result3;
		IL_7cc7:
		num406 = 0;
		goto IL_9801;
	}
}
