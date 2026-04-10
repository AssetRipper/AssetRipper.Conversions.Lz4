using System;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_forceExtDict
{
	public unsafe static int Invoke(void* LZ4_dict, void* source, void* dest, int srcSize)
	{
		LZ4_renormDictT.Invoke(LZ4_dict, srcSize);
		int num8;
		int num27;
		int num194;
		int num213;
		unchecked
		{
			if ((uint)((LZ4_stream_t_internal*)LZ4_dict)->dictSize < 65536u && (uint)((LZ4_stream_t_internal*)LZ4_dict)->dictSize < (uint)((LZ4_stream_t_internal*)LZ4_dict)->currentOffset)
			{
				void* ptr = dest;
				void* ptr2 = source;
				void* ptr3 = LZ4_dict;
				int num = 1;
				int num2 = 1;
				int num3 = 2;
				int num4 = 2;
				int num5 = 0;
				int num6 = 0;
				void* ptr4 = null;
				int num7 = srcSize;
				void* ptr5 = ptr;
				void* ptr6 = ptr2;
				void* ptr7 = ptr3;
				if ((uint)num7 > 2113929216u)
				{
					num8 = 0;
				}
				else
				{
					if (num7 != 0)
					{
						int num9 = num2;
						int num10 = num3;
						int num11 = num4;
						int num12 = num5;
						int num13 = num6;
						void* ptr8 = ptr4;
						int num14 = num7;
						void* ptr9 = ptr5;
						void* ptr10 = ptr6;
						void* ptr11 = ptr7;
						int num15 = num;
						int num16 = num9;
						int num17 = num10;
						int num18 = num11;
						int num19 = num12;
						int num20 = num13;
						void* ptr12 = ptr8;
						int num21 = num14;
						void* ptr13 = ptr9;
						void* ptr14 = ptr10;
						void* ptr15 = ptr11;
						void* ptr16 = ptr14;
						int currentOffset = ((LZ4_stream_t_internal*)ptr15)->currentOffset;
						void* ptr17 = (byte*)ptr14 + (0L - (long)(uint)currentOffset);
						void* dictCtx = ((LZ4_stream_t_internal*)ptr15)->dictCtx;
						void* ptr18 = ((num17 != 3) ? ((LZ4_stream_t_internal*)ptr15)->dictionary : ((LZ4_stream_t_internal*)dictCtx)->dictionary);
						int num22 = ((num17 != 3) ? ((LZ4_stream_t_internal*)ptr15)->dictSize : ((LZ4_stream_t_internal*)dictCtx)->dictSize);
						int num23 = ((num17 == 3) ? (currentOffset - ((LZ4_stream_t_internal*)dictCtx)->currentOffset) : 0);
						int num24 = ((num17 != 2) ? ((num17 == 3) ? 1 : 0) : (-1));
						int num25 = currentOffset - num22;
						void* ptr19 = ((ptr18 == null) ? ptr18 : ((byte*)ptr18 + (uint)num22));
						void* ptr20 = ptr14;
						void* ptr21 = (byte*)ptr16 + num21;
						void* ptr22 = (byte*)ptr21 + -12 + 1;
						void* ptr23 = (byte*)ptr21 + -5;
						void* ptr24 = ((ptr18 != null) ? ((num17 != 3) ? ((byte*)ptr18 + (uint)num22 + (0L - (long)(uint)currentOffset)) : ((byte*)ptr18 + (uint)num22 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx)->currentOffset))) : null);
						void* ptr25 = ptr13;
						void* ptr26 = (byte*)ptr25 + num20;
						int num26 = 0;
						if (num18 != 3)
						{
						}
						if (num18 != 1)
						{
						}
						if (num19 == 2 && num20 < 1)
						{
							num27 = 0;
						}
						else
						{
							void* ptr27 = (byte*)ptr14 + (0L - (long)(uint)((num17 == 1) ? num22 : 0));
							if (num17 == 3)
							{
								((LZ4_stream_t_internal*)ptr15)->dictCtx = null;
								((LZ4_stream_t_internal*)ptr15)->dictSize = num21;
							}
							else
							{
								((LZ4_stream_t_internal*)ptr15)->dictSize += num21;
							}
							((LZ4_stream_t_internal*)ptr15)->currentOffset += num21;
							((LZ4_stream_t_internal*)ptr15)->tableType = num18;
							if (num21 >= 13)
							{
								void* ptr28 = ptr16;
								int num28 = num18;
								void* memPtr = ptr28;
								int num33;
								if (num28 != 3)
								{
									long num29 = LZ4_read_ARCH.Invoke(memPtr);
									int num30 = num28;
									long num31 = num29;
									int num32 = InstructionHelper.Select(num30 == 3, 13, 12);
									num33 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num31 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num32)) : ((num31 << 24) * 889523592379L >>> (int)(uint)(64 - num32)));
								}
								else
								{
									int num34 = LZ4_read32.Invoke(memPtr);
									int num35 = num28;
									int num36 = num34;
									num33 = ((num35 != 3) ? (num36 * -1640531535 >>> 20) : (num36 * -1640531535 >>> 19));
								}
								int num37 = num33;
								if (num18 == 1)
								{
									*(void**)((byte*)ptr15 + (nint)(uint)num37 * (nint)sizeof(void*)) = ptr16;
								}
								else
								{
									void* ptr29 = ptr15;
									int num38 = num37;
									int num39 = currentOffset;
									int num40 = num18;
									void* ptr30 = ptr29;
									int num41 = num38;
									int num42 = num39;
									switch (num40)
									{
									case 2:
										((int*)ptr30)[(uint)num41] = num42;
										break;
									case 3:
										((short*)ptr30)[(uint)num41] = (short)num42;
										break;
									}
								}
								ptr16 = (byte*)ptr16 + 1;
								void* ptr31 = ptr16;
								int num43 = num18;
								void* memPtr2 = ptr31;
								int num48;
								if (num43 != 3)
								{
									long num44 = LZ4_read_ARCH.Invoke(memPtr2);
									int num45 = num43;
									long num46 = num44;
									int num47 = InstructionHelper.Select(num45 == 3, 13, 12);
									num48 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num46 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num47)) : ((num46 << 24) * 889523592379L >>> (int)(uint)(64 - num47)));
								}
								else
								{
									int num49 = LZ4_read32.Invoke(memPtr2);
									int num50 = num43;
									int num51 = num49;
									num48 = ((num50 != 3) ? (num51 * -1640531535 >>> 20) : (num51 * -1640531535 >>> 19));
								}
								int num52 = num48;
								while (true)
								{
									void* ptr33;
									if (num18 == 1)
									{
										void* ptr32 = ptr16;
										int num53 = 1;
										int num54 = num15 << 6;
										while (true)
										{
											int num55 = num52;
											ptr16 = ptr32;
											ptr32 = (byte*)ptr32 + num53;
											num53 = checked(num54++) >> 6;
											if (ptr32 > ptr22)
											{
												break;
											}
											ptr33 = LZ4_getPositionOnHash.Invoke(num55, ptr15, num18);
											void* ptr34 = ptr32;
											int num56 = num18;
											void* memPtr3 = ptr34;
											int num61;
											if (num56 != 3)
											{
												long num57 = LZ4_read_ARCH.Invoke(memPtr3);
												int num58 = num56;
												long num59 = num57;
												int num60 = InstructionHelper.Select(num58 == 3, 13, 12);
												num61 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num59 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num60)) : ((num59 << 24) * 889523592379L >>> (int)(uint)(64 - num60)));
											}
											else
											{
												int num62 = LZ4_read32.Invoke(memPtr3);
												int num63 = num56;
												int num64 = num62;
												num61 = ((num63 != 3) ? (num64 * -1640531535 >>> 20) : (num64 * -1640531535 >>> 19));
											}
											num52 = num61;
											*(void**)((byte*)ptr15 + (nint)(uint)num55 * (nint)sizeof(void*)) = ptr16;
											if (((byte*)ptr33 + 65535 >= ptr16) ? (LZ4_read32.Invoke(ptr33) != LZ4_read32.Invoke(ptr16)) : true)
											{
												continue;
											}
											goto IL_18cd;
										}
										break;
									}
									void* ptr35 = ptr16;
									int num65 = 1;
									int num66 = num15 << 6;
									int num68;
									int num72;
									while (true)
									{
										int num67 = num52;
										num68 = (int)((long)ptr35 - (long)ptr17);
										void* ptr36 = ptr15;
										int num69 = num67;
										int num70 = num18;
										void* ptr37 = ptr36;
										int num71 = num69;
										num72 = num70 switch
										{
											2 => ((int*)ptr37)[(uint)num71], 
											3 => (ushort)((short*)ptr37)[(uint)num71], 
											_ => 0, 
										};
										ptr16 = ptr35;
										ptr35 = (byte*)ptr35 + num65;
										num65 = checked(num66++) >> 6;
										if (ptr35 > ptr22)
										{
											break;
										}
										switch (num17)
										{
										case 3:
											if ((uint)num72 < (uint)currentOffset)
											{
												int num73 = num67;
												int num74 = 2;
												void* ptr38 = dictCtx;
												int num75 = num73;
												num72 = num74 switch
												{
													2 => ((int*)ptr38)[(uint)num75], 
													3 => (ushort)((short*)ptr38)[(uint)num75], 
													_ => 0, 
												};
												ptr33 = (byte*)ptr24 + (uint)num72;
												num72 += num23;
												ptr27 = ptr18;
											}
											else
											{
												ptr33 = (byte*)ptr17 + (uint)num72;
												ptr27 = ptr14;
											}
											break;
										case 2:
											if ((uint)num72 < (uint)currentOffset)
											{
												ptr33 = (byte*)ptr24 + (uint)num72;
												ptr27 = ptr18;
											}
											else
											{
												ptr33 = (byte*)ptr17 + (uint)num72;
												ptr27 = ptr14;
											}
											break;
										default:
											ptr33 = (byte*)ptr17 + (uint)num72;
											break;
										}
										void* ptr39 = ptr35;
										int num76 = num18;
										void* memPtr4 = ptr39;
										int num81;
										if (num76 != 3)
										{
											long num77 = LZ4_read_ARCH.Invoke(memPtr4);
											int num78 = num76;
											long num79 = num77;
											int num80 = InstructionHelper.Select(num78 == 3, 13, 12);
											num81 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num79 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num80)) : ((num79 << 24) * 889523592379L >>> (int)(uint)(64 - num80)));
										}
										else
										{
											int num82 = LZ4_read32.Invoke(memPtr4);
											int num83 = num76;
											int num84 = num82;
											num81 = ((num83 != 3) ? (num84 * -1640531535 >>> 20) : (num84 * -1640531535 >>> 19));
										}
										num52 = num81;
										void* ptr40 = ptr15;
										int num85 = num67;
										int num86 = num68;
										int num87 = num18;
										void* ptr41 = ptr40;
										int num88 = num85;
										int num89 = num86;
										switch (num87)
										{
										case 2:
											((int*)ptr41)[(uint)num88] = num89;
											break;
										case 3:
											((short*)ptr41)[(uint)num88] = (short)num89;
											break;
										}
										if ((num16 == 1 && (uint)num72 < (uint)num25) || (num18 != 3 && (uint)(num72 + 65535) < (uint)num68) || LZ4_read32.Invoke(ptr33) != LZ4_read32.Invoke(ptr16))
										{
											continue;
										}
										goto IL_18a7;
									}
									break;
									IL_18cd:
									void* ptr42 = ptr16;
									if (ptr33 > ptr27 && (byte)((sbyte*)ptr16)[-1] == (byte)((sbyte*)ptr33)[-1])
									{
										do
										{
											ptr16 = (byte*)ptr16 + -1;
											ptr33 = (byte*)ptr33 + -1;
										}
										while (ptr16 > ptr20 && ptr33 > ptr27 && (byte)((sbyte*)ptr16)[-1] == (byte)((sbyte*)ptr33)[-1]);
									}
									int num90 = (int)((long)ptr16 - (long)ptr20);
									void* ptr43 = ptr25;
									ptr25 = (byte*)ptr43 + 1;
									void* ptr44 = ptr43;
									if (num19 == 1 && (byte*)ptr25 + (uint)num90 + 8 + (uint)num90 / 255u > ptr26)
									{
										goto IL_19e7;
									}
									if (num19 == 2 && (byte*)ptr25 + (uint)(num90 + 240) / 255u + (uint)num90 + 2 + 1 + 12 + -4 > ptr26)
									{
										ptr25 = (byte*)ptr25 + -1;
										break;
									}
									if ((uint)num90 >= 15u)
									{
										int num91 = num90 - 15;
										*(sbyte*)ptr44 = -16;
										while ((uint)num91 >= 255u)
										{
											void* ptr45 = ptr25;
											ptr25 = (byte*)ptr45 + 1;
											*(sbyte*)ptr45 = -1;
											num91 -= 255;
										}
										sbyte b = (sbyte)num91;
										void* ptr46 = ptr25;
										ptr25 = (byte*)ptr46 + 1;
										*(sbyte*)ptr46 = b;
									}
									else
									{
										*(sbyte*)ptr44 = (sbyte)(num90 << 4);
									}
									byte* num92 = (byte*)ptr25 + (uint)num90;
									void* ptr47 = ptr20;
									void* ptr48 = ptr25;
									void* ptr49 = num92;
									void* ptr50 = ptr47;
									void* ptr51 = ptr48;
									void* ptr52 = ptr50;
									void* ptr53 = ptr49;
									do
									{
										llvm_memcpy_p0_p0_i64.Invoke(ptr51, ptr52, 8L, isVolatile: false);
										ptr51 = (byte*)ptr51 + 8;
										ptr52 = (byte*)ptr52 + 8;
									}
									while (ptr51 < ptr53);
									ptr25 = (byte*)ptr25 + (uint)num90;
									while (true)
									{
										if (num19 == 2 && (byte*)ptr25 + 2 + 1 + 12 + -4 > ptr26)
										{
											ptr25 = ptr44;
											goto end_IL_11d5;
										}
										if (num24 != 0)
										{
											LZ4_writeLE16.Invoke(ptr25, (short)num26);
											ptr25 = (byte*)ptr25 + 2;
										}
										else
										{
											LZ4_writeLE16.Invoke(ptr25, (short)((long)ptr16 - (long)ptr33));
											ptr25 = (byte*)ptr25 + 2;
										}
										void* ptr54;
										int num94;
										if ((num17 == 2 || num17 == 3) && ptr27 == ptr18)
										{
											ptr54 = (byte*)ptr16 + ((long)ptr19 - (long)ptr33);
											if (ptr54 > ptr23)
											{
												ptr54 = ptr23;
											}
											void* intPtr = ptr54;
											sbyte* ptr55 = (sbyte*)ptr33 + 4;
											sbyte* ptr56 = (sbyte*)ptr16 + 4;
											void* ptr57 = intPtr;
											void* ptr58 = ptr55;
											void* ptr59 = ptr56;
											void* ptr60 = ptr59;
											if (ptr59 < (byte*)ptr57 + -7)
											{
												long num93 = LZ4_read_ARCH.Invoke(ptr58) ^ LZ4_read_ARCH.Invoke(ptr59);
												if (num93 != 0L)
												{
													num94 = LZ4_NbCommonBytes.Invoke(num93);
													goto IL_1e1a;
												}
												ptr59 = (byte*)ptr59 + 8;
												ptr58 = (byte*)ptr58 + 8;
											}
											while (true)
											{
												if (ptr59 < (byte*)ptr57 + -7)
												{
													long num95 = LZ4_read_ARCH.Invoke(ptr58) ^ LZ4_read_ARCH.Invoke(ptr59);
													if (num95 == 0L)
													{
														ptr59 = (byte*)ptr59 + 8;
														ptr58 = (byte*)ptr58 + 8;
														continue;
													}
													num94 = (int)((long)((byte*)ptr59 + (uint)LZ4_NbCommonBytes.Invoke(num95)) - (long)ptr60);
													break;
												}
												if (ptr59 < (byte*)ptr57 + -3 && LZ4_read32.Invoke(ptr58) == LZ4_read32.Invoke(ptr59))
												{
													ptr59 = (byte*)ptr59 + 4;
													ptr58 = (byte*)ptr58 + 4;
												}
												if (ptr59 < (byte*)ptr57 + -1 && (ushort)LZ4_read16.Invoke(ptr58) == (ushort)LZ4_read16.Invoke(ptr59))
												{
													ptr59 = (byte*)ptr59 + 2;
													ptr58 = (byte*)ptr58 + 2;
												}
												if (ptr59 < ptr57 && (byte)(*(sbyte*)ptr58) == (byte)(*(sbyte*)ptr59))
												{
													ptr59 = (byte*)ptr59 + 1;
												}
												num94 = (int)((long)ptr59 - (long)ptr60);
												break;
											}
											goto IL_1e1a;
										}
										sbyte* ptr61 = (sbyte*)ptr33 + 4;
										sbyte* ptr62 = (sbyte*)ptr16 + 4;
										void* ptr63 = ptr23;
										void* ptr64 = ptr61;
										void* ptr65 = ptr62;
										void* ptr66 = ptr65;
										int num97;
										if (ptr65 < (byte*)ptr63 + -7)
										{
											long num96 = LZ4_read_ARCH.Invoke(ptr64) ^ LZ4_read_ARCH.Invoke(ptr65);
											if (num96 != 0L)
											{
												num97 = LZ4_NbCommonBytes.Invoke(num96);
												goto IL_21f3;
											}
											ptr65 = (byte*)ptr65 + 8;
											ptr64 = (byte*)ptr64 + 8;
										}
										while (true)
										{
											if (ptr65 < (byte*)ptr63 + -7)
											{
												long num98 = LZ4_read_ARCH.Invoke(ptr64) ^ LZ4_read_ARCH.Invoke(ptr65);
												if (num98 == 0L)
												{
													ptr65 = (byte*)ptr65 + 8;
													ptr64 = (byte*)ptr64 + 8;
													continue;
												}
												num97 = (int)((long)((byte*)ptr65 + (uint)LZ4_NbCommonBytes.Invoke(num98)) - (long)ptr66);
												break;
											}
											if (ptr65 < (byte*)ptr63 + -3 && LZ4_read32.Invoke(ptr64) == LZ4_read32.Invoke(ptr65))
											{
												ptr65 = (byte*)ptr65 + 4;
												ptr64 = (byte*)ptr64 + 4;
											}
											if (ptr65 < (byte*)ptr63 + -1 && (ushort)LZ4_read16.Invoke(ptr64) == (ushort)LZ4_read16.Invoke(ptr65))
											{
												ptr65 = (byte*)ptr65 + 2;
												ptr64 = (byte*)ptr64 + 2;
											}
											if (ptr65 < ptr63 && (byte)(*(sbyte*)ptr64) == (byte)(*(sbyte*)ptr65))
											{
												ptr65 = (byte*)ptr65 + 1;
											}
											num97 = (int)((long)ptr65 - (long)ptr66);
											break;
										}
										goto IL_21f3;
										IL_21f3:
										int num99 = num97;
										ptr16 = (byte*)ptr16 + ((long)(uint)num99 + 4L);
										goto IL_221d;
										IL_1e1a:
										num99 = num94;
										ptr16 = (byte*)ptr16 + ((long)(uint)num99 + 4L);
										if (ptr16 != ptr54)
										{
											goto IL_221d;
										}
										void* ptr67 = ptr14;
										void* ptr68 = ptr54;
										void* ptr69 = ptr23;
										void* ptr70 = ptr67;
										void* ptr71 = ptr68;
										void* ptr72 = ptr71;
										int num101;
										if (ptr71 < (byte*)ptr69 + -7)
										{
											long num100 = LZ4_read_ARCH.Invoke(ptr70) ^ LZ4_read_ARCH.Invoke(ptr71);
											if (num100 != 0L)
											{
												num101 = LZ4_NbCommonBytes.Invoke(num100);
												goto IL_1fff;
											}
											ptr71 = (byte*)ptr71 + 8;
											ptr70 = (byte*)ptr70 + 8;
										}
										while (true)
										{
											if (ptr71 < (byte*)ptr69 + -7)
											{
												long num102 = LZ4_read_ARCH.Invoke(ptr70) ^ LZ4_read_ARCH.Invoke(ptr71);
												if (num102 == 0L)
												{
													ptr71 = (byte*)ptr71 + 8;
													ptr70 = (byte*)ptr70 + 8;
													continue;
												}
												num101 = (int)((long)((byte*)ptr71 + (uint)LZ4_NbCommonBytes.Invoke(num102)) - (long)ptr72);
												break;
											}
											if (ptr71 < (byte*)ptr69 + -3 && LZ4_read32.Invoke(ptr70) == LZ4_read32.Invoke(ptr71))
											{
												ptr71 = (byte*)ptr71 + 4;
												ptr70 = (byte*)ptr70 + 4;
											}
											if (ptr71 < (byte*)ptr69 + -1 && (ushort)LZ4_read16.Invoke(ptr70) == (ushort)LZ4_read16.Invoke(ptr71))
											{
												ptr71 = (byte*)ptr71 + 2;
												ptr70 = (byte*)ptr70 + 2;
											}
											if (ptr71 < ptr69 && (byte)(*(sbyte*)ptr70) == (byte)(*(sbyte*)ptr71))
											{
												ptr71 = (byte*)ptr71 + 1;
											}
											num101 = (int)((long)ptr71 - (long)ptr72);
											break;
										}
										goto IL_1fff;
										IL_1fff:
										int num103 = num101;
										num99 += num103;
										ptr16 = (byte*)ptr16 + (uint)num103;
										goto IL_221d;
										IL_221d:
										if (num19 != 0 && (byte*)ptr25 + 6 + (uint)(num99 + 240) / 255u > ptr26)
										{
											if (num19 != 2)
											{
												break;
											}
											int num104 = 14 + ((int)((long)ptr26 - (long)ptr25) - 1 - 5) * 255;
											ptr16 = (byte*)ptr16 + (0L - (long)(uint)(num99 - num104));
											num99 = num104;
											if (ptr16 <= ptr42)
											{
												for (void* ptr73 = ptr16; ptr73 <= ptr42; ptr73 = (byte*)ptr73 + 1)
												{
													void* ptr74 = ptr73;
													int num105 = num18;
													void* memPtr5 = ptr74;
													int num110;
													if (num105 != 3)
													{
														long num106 = LZ4_read_ARCH.Invoke(memPtr5);
														int num107 = num105;
														long num108 = num106;
														int num109 = InstructionHelper.Select(num107 == 3, 13, 12);
														num110 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num108 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num109)) : ((num108 << 24) * 889523592379L >>> (int)(uint)(64 - num109)));
													}
													else
													{
														int num111 = LZ4_read32.Invoke(memPtr5);
														int num112 = num105;
														int num113 = num111;
														num110 = ((num112 != 3) ? (num113 * -1640531535 >>> 20) : (num113 * -1640531535 >>> 19));
													}
													int num114 = num110;
													void* ptr75 = ptr15;
													int num115 = num114;
													int num116 = num18;
													void* ptr76 = ptr75;
													int num117 = num115;
													switch (num116)
													{
													case 1:
														*(IntPtr*)((byte*)ptr76 + (nint)(uint)num117 * (nint)sizeof(void*)) = (nint)0;
														break;
													case 2:
														((int*)ptr76)[(uint)num117] = 0;
														break;
													case 3:
														((short*)ptr76)[(uint)num117] = 0;
														break;
													}
												}
											}
										}
										if ((uint)num99 >= 15u)
										{
											void* ptr77 = ptr44;
											*(sbyte*)ptr77 = (sbyte)((byte)(*(sbyte*)ptr77) + 15);
											num99 -= 15;
											LZ4_write32.Invoke(ptr25, -1);
											while ((uint)num99 >= 1020u)
											{
												ptr25 = (byte*)ptr25 + 4;
												LZ4_write32.Invoke(ptr25, -1);
												num99 -= 1020;
											}
											ptr25 = (byte*)ptr25 + (uint)num99 / 255u;
											sbyte b2 = (sbyte)((uint)num99 % 255u);
											void* ptr78 = ptr25;
											ptr25 = (byte*)ptr78 + 1;
											*(sbyte*)ptr78 = b2;
										}
										else
										{
											int num118 = (byte)(sbyte)num99;
											void* ptr79 = ptr44;
											*(sbyte*)ptr79 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr79)) + num118);
										}
										ptr20 = ptr16;
										if (ptr16 >= ptr22)
										{
											goto end_IL_11d5;
										}
										sbyte* ptr80 = (sbyte*)ptr16 + -2;
										int num119 = num18;
										void* memPtr6 = ptr80;
										int num124;
										if (num119 != 3)
										{
											long num120 = LZ4_read_ARCH.Invoke(memPtr6);
											int num121 = num119;
											long num122 = num120;
											int num123 = InstructionHelper.Select(num121 == 3, 13, 12);
											num124 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num122 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num123)) : ((num122 << 24) * 889523592379L >>> (int)(uint)(64 - num123)));
										}
										else
										{
											int num125 = LZ4_read32.Invoke(memPtr6);
											int num126 = num119;
											int num127 = num125;
											num124 = ((num126 != 3) ? (num127 * -1640531535 >>> 20) : (num127 * -1640531535 >>> 19));
										}
										int num128 = num124;
										if (num18 == 1)
										{
											*(byte**)((byte*)ptr15 + (nint)(uint)num128 * (nint)sizeof(void*)) = (byte*)ptr16 + -2;
										}
										else
										{
											int num129 = (int)((long)((byte*)ptr16 + -2) - (long)ptr17);
											void* ptr81 = ptr15;
											int num130 = num128;
											int num131 = num129;
											int num132 = num18;
											void* ptr82 = ptr81;
											int num133 = num130;
											int num134 = num131;
											switch (num132)
											{
											case 2:
												((int*)ptr82)[(uint)num133] = num134;
												break;
											case 3:
												((short*)ptr82)[(uint)num133] = (short)num134;
												break;
											}
										}
										if (num18 == 1)
										{
											void* ptr83 = ptr15;
											void* ptr84 = ptr16;
											int num135 = num18;
											void* tableBase = ptr83;
											void* ptr85 = ptr84;
											void* ptr86 = ptr85;
											int num136 = num135;
											void* memPtr7 = ptr86;
											int h;
											if (num136 != 3)
											{
												long num137 = LZ4_read_ARCH.Invoke(memPtr7);
												int num138 = num136;
												long num139 = num137;
												int num140 = InstructionHelper.Select(num138 == 3, 13, 12);
												h = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num139 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num140)) : ((num139 << 24) * 889523592379L >>> (int)(uint)(64 - num140)));
											}
											else
											{
												int num141 = LZ4_read32.Invoke(memPtr7);
												int num142 = num136;
												int num143 = num141;
												h = ((num142 != 3) ? (num143 * -1640531535 >>> 20) : (num143 * -1640531535 >>> 19));
											}
											ptr33 = LZ4_getPositionOnHash.Invoke(h, tableBase, num135);
											void* ptr87 = ptr15;
											void* ptr88 = ptr16;
											int num144 = num18;
											void* ptr89 = ptr87;
											void* ptr90 = ptr88;
											void* ptr91 = ptr90;
											int num145 = num144;
											void* memPtr8 = ptr91;
											int num150;
											if (num145 != 3)
											{
												long num146 = LZ4_read_ARCH.Invoke(memPtr8);
												int num147 = num145;
												long num148 = num146;
												int num149 = InstructionHelper.Select(num147 == 3, 13, 12);
												num150 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num148 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num149)) : ((num148 << 24) * 889523592379L >>> (int)(uint)(64 - num149)));
											}
											else
											{
												int num151 = LZ4_read32.Invoke(memPtr8);
												int num152 = num145;
												int num153 = num151;
												num150 = ((num152 != 3) ? (num153 * -1640531535 >>> 20) : (num153 * -1640531535 >>> 19));
											}
											*(void**)((byte*)ptr89 + (nint)(uint)num150 * (nint)sizeof(void*)) = ptr90;
											if ((byte*)ptr33 + 65535 >= ptr16 && LZ4_read32.Invoke(ptr33) == LZ4_read32.Invoke(ptr16))
											{
												void* ptr92 = ptr25;
												ptr25 = (byte*)ptr92 + 1;
												ptr44 = ptr92;
												*(sbyte*)ptr44 = 0;
												continue;
											}
										}
										else
										{
											void* ptr93 = ptr16;
											int num154 = num18;
											void* memPtr9 = ptr93;
											int num159;
											if (num154 != 3)
											{
												long num155 = LZ4_read_ARCH.Invoke(memPtr9);
												int num156 = num154;
												long num157 = num155;
												int num158 = InstructionHelper.Select(num156 == 3, 13, 12);
												num159 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num157 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num158)) : ((num157 << 24) * 889523592379L >>> (int)(uint)(64 - num158)));
											}
											else
											{
												int num160 = LZ4_read32.Invoke(memPtr9);
												int num161 = num154;
												int num162 = num160;
												num159 = ((num161 != 3) ? (num162 * -1640531535 >>> 20) : (num162 * -1640531535 >>> 19));
											}
											int num163 = num159;
											int num164 = (int)((long)ptr16 - (long)ptr17);
											void* ptr94 = ptr15;
											int num165 = num163;
											int num166 = num18;
											void* ptr95 = ptr94;
											int num167 = num165;
											int num168 = num166 switch
											{
												2 => ((int*)ptr95)[(uint)num167], 
												3 => (ushort)((short*)ptr95)[(uint)num167], 
												_ => 0, 
											};
											switch (num17)
											{
											case 3:
												if ((uint)num168 < (uint)currentOffset)
												{
													int num169 = num163;
													int num170 = 2;
													void* ptr96 = dictCtx;
													int num171 = num169;
													num168 = num170 switch
													{
														2 => ((int*)ptr96)[(uint)num171], 
														3 => (ushort)((short*)ptr96)[(uint)num171], 
														_ => 0, 
													};
													ptr33 = (byte*)ptr24 + (uint)num168;
													ptr27 = ptr18;
													num168 += num23;
												}
												else
												{
													ptr33 = (byte*)ptr17 + (uint)num168;
													ptr27 = ptr14;
												}
												break;
											case 2:
												if ((uint)num168 < (uint)currentOffset)
												{
													ptr33 = (byte*)ptr24 + (uint)num168;
													ptr27 = ptr18;
												}
												else
												{
													ptr33 = (byte*)ptr17 + (uint)num168;
													ptr27 = ptr14;
												}
												break;
											default:
												ptr33 = (byte*)ptr17 + (uint)num168;
												break;
											}
											void* ptr97 = ptr15;
											int num172 = num163;
											int num173 = num164;
											int num174 = num18;
											void* ptr98 = ptr97;
											int num175 = num172;
											int num176 = num173;
											switch (num174)
											{
											case 2:
												((int*)ptr98)[(uint)num175] = num176;
												break;
											case 3:
												((short*)ptr98)[(uint)num175] = (short)num176;
												break;
											}
											if ((num16 != 1 || (uint)num168 >= (uint)num25) && (num18 == 3 || (uint)(num168 + 65535) >= (uint)num164) && LZ4_read32.Invoke(ptr33) == LZ4_read32.Invoke(ptr16))
											{
												void* ptr99 = ptr25;
												ptr25 = (byte*)ptr99 + 1;
												ptr44 = ptr99;
												*(sbyte*)ptr44 = 0;
												if (num24 != 0)
												{
													num26 = num164 - num168;
												}
												continue;
											}
										}
										goto IL_2f6d;
									}
									goto IL_24ca;
									IL_2f6d:
									sbyte* ptr100 = (sbyte*)ptr16 + 1;
									ptr16 = ptr100;
									int num177 = num18;
									void* memPtr10 = ptr100;
									int num182;
									if (num177 != 3)
									{
										long num178 = LZ4_read_ARCH.Invoke(memPtr10);
										int num179 = num177;
										long num180 = num178;
										int num181 = InstructionHelper.Select(num179 == 3, 13, 12);
										num182 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num180 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num181)) : ((num180 << 24) * 889523592379L >>> (int)(uint)(64 - num181)));
									}
									else
									{
										int num183 = LZ4_read32.Invoke(memPtr10);
										int num184 = num177;
										int num185 = num183;
										num182 = ((num184 != 3) ? (num185 * -1640531535 >>> 20) : (num185 * -1640531535 >>> 19));
									}
									num52 = num182;
									continue;
									IL_18a7:
									if (num24 != 0)
									{
										num26 = num68 - num72;
									}
									goto IL_18cd;
									continue;
									end_IL_11d5:
									break;
								}
							}
							long num186 = (long)ptr21 - (long)ptr20;
							if (num19 != 0 && (byte*)ptr25 + num186 + 1 + (ulong)(num186 + 255L - 15L) / 255uL > ptr26)
							{
								if (num19 != 2)
								{
									num27 = 0;
									goto IL_32d0;
								}
								num186 = (long)ptr26 - (long)ptr25 - 1L;
								num186 -= (long)((ulong)(num186 + 256L - 15L) / 256uL);
							}
							if ((ulong)num186 >= 15uL)
							{
								long num187 = num186 - 15L;
								void* ptr101 = ptr25;
								ptr25 = (byte*)ptr101 + 1;
								*(sbyte*)ptr101 = -16;
								while ((ulong)num187 >= 255uL)
								{
									void* ptr102 = ptr25;
									ptr25 = (byte*)ptr102 + 1;
									*(sbyte*)ptr102 = -1;
									num187 -= 255L;
								}
								sbyte b3 = (sbyte)num187;
								void* ptr103 = ptr25;
								ptr25 = (byte*)ptr103 + 1;
								*(sbyte*)ptr103 = b3;
							}
							else
							{
								sbyte b4 = (sbyte)(num186 << 4);
								void* ptr104 = ptr25;
								ptr25 = (byte*)ptr104 + 1;
								*(sbyte*)ptr104 = b4;
							}
							llvm_memcpy_p0_p0_i64.Invoke(ptr25, ptr20, num186, isVolatile: false);
							ptr16 = (byte*)ptr20 + num186;
							ptr25 = (byte*)ptr25 + num186;
							if (num19 == 2)
							{
								*(int*)ptr12 = (int)((long)ptr16 - (long)ptr14);
							}
							num27 = (int)((long)ptr25 - (long)ptr13);
						}
						goto IL_32d0;
					}
					if (num5 != 0 && num6 <= 0)
					{
						num8 = 0;
					}
					else
					{
						*(sbyte*)ptr5 = 0;
						if (num5 == 2)
						{
							*(int*)ptr4 = 0;
						}
						num8 = 1;
					}
				}
				goto IL_32da;
			}
			int num188 = 1;
			int num189 = 0;
			int num190 = 2;
			int num191 = 2;
			int num192 = 0;
			int num193 = 0;
			void* ptr105 = null;
			if ((uint)srcSize > 2113929216u)
			{
				num194 = 0;
			}
			else
			{
				if (srcSize != 0)
				{
					int num195 = num189;
					int num196 = num190;
					int num197 = num191;
					int num198 = num192;
					int num199 = num193;
					void* ptr106 = ptr105;
					int num200 = srcSize;
					void* ptr107 = dest;
					void* ptr108 = source;
					void* ptr109 = LZ4_dict;
					int num201 = num188;
					int num202 = num195;
					int num203 = num196;
					int num204 = num197;
					int num205 = num198;
					int num206 = num199;
					void* ptr110 = ptr106;
					int num207 = num200;
					void* ptr111 = ptr107;
					void* ptr112 = ptr108;
					void* ptr113 = ptr109;
					void* ptr114 = ptr112;
					int currentOffset2 = ((LZ4_stream_t_internal*)ptr113)->currentOffset;
					void* ptr115 = (byte*)ptr112 + (0L - (long)(uint)currentOffset2);
					void* dictCtx2 = ((LZ4_stream_t_internal*)ptr113)->dictCtx;
					void* ptr116 = ((num203 != 3) ? ((LZ4_stream_t_internal*)ptr113)->dictionary : ((LZ4_stream_t_internal*)dictCtx2)->dictionary);
					int num208 = ((num203 != 3) ? ((LZ4_stream_t_internal*)ptr113)->dictSize : ((LZ4_stream_t_internal*)dictCtx2)->dictSize);
					int num209 = ((num203 == 3) ? (currentOffset2 - ((LZ4_stream_t_internal*)dictCtx2)->currentOffset) : 0);
					int num210 = ((num203 != 2) ? ((num203 == 3) ? 1 : 0) : (-1));
					int num211 = currentOffset2 - num208;
					void* ptr117 = ((ptr116 == null) ? ptr116 : ((byte*)ptr116 + (uint)num208));
					void* ptr118 = ptr112;
					void* ptr119 = (byte*)ptr114 + num207;
					void* ptr120 = (byte*)ptr119 + -12 + 1;
					void* ptr121 = (byte*)ptr119 + -5;
					void* ptr122 = ((ptr116 != null) ? ((num203 != 3) ? ((byte*)ptr116 + (uint)num208 + (0L - (long)(uint)currentOffset2)) : ((byte*)ptr116 + (uint)num208 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx2)->currentOffset))) : null);
					void* ptr123 = ptr111;
					void* ptr124 = (byte*)ptr123 + num206;
					int num212 = 0;
					if (num204 != 3)
					{
					}
					if (num204 != 1)
					{
					}
					if (num205 == 2 && num206 < 1)
					{
						num213 = 0;
					}
					else
					{
						void* ptr125 = (byte*)ptr112 + (0L - (long)(uint)((num203 == 1) ? num208 : 0));
						if (num203 == 3)
						{
							((LZ4_stream_t_internal*)ptr113)->dictCtx = null;
							((LZ4_stream_t_internal*)ptr113)->dictSize = num207;
						}
						else
						{
							((LZ4_stream_t_internal*)ptr113)->dictSize += num207;
						}
						((LZ4_stream_t_internal*)ptr113)->currentOffset += num207;
						((LZ4_stream_t_internal*)ptr113)->tableType = num204;
						if (num207 >= 13)
						{
							void* ptr126 = ptr114;
							int num214 = num204;
							void* memPtr11 = ptr126;
							int num219;
							if (num214 != 3)
							{
								long num215 = LZ4_read_ARCH.Invoke(memPtr11);
								int num216 = num214;
								long num217 = num215;
								int num218 = InstructionHelper.Select(num216 == 3, 13, 12);
								num219 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num217 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num218)) : ((num217 << 24) * 889523592379L >>> (int)(uint)(64 - num218)));
							}
							else
							{
								int num220 = LZ4_read32.Invoke(memPtr11);
								int num221 = num214;
								int num222 = num220;
								num219 = ((num221 != 3) ? (num222 * -1640531535 >>> 20) : (num222 * -1640531535 >>> 19));
							}
							int num223 = num219;
							if (num204 == 1)
							{
								*(void**)((byte*)ptr113 + (nint)(uint)num223 * (nint)sizeof(void*)) = ptr114;
							}
							else
							{
								void* ptr127 = ptr113;
								int num224 = num223;
								int num225 = currentOffset2;
								int num226 = num204;
								void* ptr128 = ptr127;
								int num227 = num224;
								int num228 = num225;
								switch (num226)
								{
								case 2:
									((int*)ptr128)[(uint)num227] = num228;
									break;
								case 3:
									((short*)ptr128)[(uint)num227] = (short)num228;
									break;
								}
							}
							ptr114 = (byte*)ptr114 + 1;
							void* ptr129 = ptr114;
							int num229 = num204;
							void* memPtr12 = ptr129;
							int num234;
							if (num229 != 3)
							{
								long num230 = LZ4_read_ARCH.Invoke(memPtr12);
								int num231 = num229;
								long num232 = num230;
								int num233 = InstructionHelper.Select(num231 == 3, 13, 12);
								num234 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num232 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num233)) : ((num232 << 24) * 889523592379L >>> (int)(uint)(64 - num233)));
							}
							else
							{
								int num235 = LZ4_read32.Invoke(memPtr12);
								int num236 = num229;
								int num237 = num235;
								num234 = ((num236 != 3) ? (num237 * -1640531535 >>> 20) : (num237 * -1640531535 >>> 19));
							}
							int num238 = num234;
							while (true)
							{
								void* ptr131;
								if (num204 == 1)
								{
									void* ptr130 = ptr114;
									int num239 = 1;
									int num240 = num201 << 6;
									while (true)
									{
										int num241 = num238;
										ptr114 = ptr130;
										ptr130 = (byte*)ptr130 + num239;
										num239 = checked(num240++) >> 6;
										if (ptr130 > ptr120)
										{
											break;
										}
										ptr131 = LZ4_getPositionOnHash.Invoke(num241, ptr113, num204);
										void* ptr132 = ptr130;
										int num242 = num204;
										void* memPtr13 = ptr132;
										int num247;
										if (num242 != 3)
										{
											long num243 = LZ4_read_ARCH.Invoke(memPtr13);
											int num244 = num242;
											long num245 = num243;
											int num246 = InstructionHelper.Select(num244 == 3, 13, 12);
											num247 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num245 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num246)) : ((num245 << 24) * 889523592379L >>> (int)(uint)(64 - num246)));
										}
										else
										{
											int num248 = LZ4_read32.Invoke(memPtr13);
											int num249 = num242;
											int num250 = num248;
											num247 = ((num249 != 3) ? (num250 * -1640531535 >>> 20) : (num250 * -1640531535 >>> 19));
										}
										num238 = num247;
										*(void**)((byte*)ptr113 + (nint)(uint)num241 * (nint)sizeof(void*)) = ptr114;
										if (((byte*)ptr131 + 65535 >= ptr114) ? (LZ4_read32.Invoke(ptr131) != LZ4_read32.Invoke(ptr114)) : true)
										{
											continue;
										}
										goto IL_41a0;
									}
									break;
								}
								void* ptr133 = ptr114;
								int num251 = 1;
								int num252 = num201 << 6;
								int num254;
								int num258;
								while (true)
								{
									int num253 = num238;
									num254 = (int)((long)ptr133 - (long)ptr115);
									void* ptr134 = ptr113;
									int num255 = num253;
									int num256 = num204;
									void* ptr135 = ptr134;
									int num257 = num255;
									num258 = num256 switch
									{
										2 => ((int*)ptr135)[(uint)num257], 
										3 => (ushort)((short*)ptr135)[(uint)num257], 
										_ => 0, 
									};
									ptr114 = ptr133;
									ptr133 = (byte*)ptr133 + num251;
									num251 = checked(num252++) >> 6;
									if (ptr133 > ptr120)
									{
										break;
									}
									switch (num203)
									{
									case 3:
										if ((uint)num258 < (uint)currentOffset2)
										{
											int num259 = num253;
											int num260 = 2;
											void* ptr136 = dictCtx2;
											int num261 = num259;
											num258 = num260 switch
											{
												2 => ((int*)ptr136)[(uint)num261], 
												3 => (ushort)((short*)ptr136)[(uint)num261], 
												_ => 0, 
											};
											ptr131 = (byte*)ptr122 + (uint)num258;
											num258 += num209;
											ptr125 = ptr116;
										}
										else
										{
											ptr131 = (byte*)ptr115 + (uint)num258;
											ptr125 = ptr112;
										}
										break;
									case 2:
										if ((uint)num258 < (uint)currentOffset2)
										{
											ptr131 = (byte*)ptr122 + (uint)num258;
											ptr125 = ptr116;
										}
										else
										{
											ptr131 = (byte*)ptr115 + (uint)num258;
											ptr125 = ptr112;
										}
										break;
									default:
										ptr131 = (byte*)ptr115 + (uint)num258;
										break;
									}
									void* ptr137 = ptr133;
									int num262 = num204;
									void* memPtr14 = ptr137;
									int num267;
									if (num262 != 3)
									{
										long num263 = LZ4_read_ARCH.Invoke(memPtr14);
										int num264 = num262;
										long num265 = num263;
										int num266 = InstructionHelper.Select(num264 == 3, 13, 12);
										num267 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num265 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num266)) : ((num265 << 24) * 889523592379L >>> (int)(uint)(64 - num266)));
									}
									else
									{
										int num268 = LZ4_read32.Invoke(memPtr14);
										int num269 = num262;
										int num270 = num268;
										num267 = ((num269 != 3) ? (num270 * -1640531535 >>> 20) : (num270 * -1640531535 >>> 19));
									}
									num238 = num267;
									void* ptr138 = ptr113;
									int num271 = num253;
									int num272 = num254;
									int num273 = num204;
									void* ptr139 = ptr138;
									int num274 = num271;
									int num275 = num272;
									switch (num273)
									{
									case 2:
										((int*)ptr139)[(uint)num274] = num275;
										break;
									case 3:
										((short*)ptr139)[(uint)num274] = (short)num275;
										break;
									}
									if ((num202 == 1 && (uint)num258 < (uint)num211) || (num204 != 3 && (uint)(num258 + 65535) < (uint)num254) || LZ4_read32.Invoke(ptr131) != LZ4_read32.Invoke(ptr114))
									{
										continue;
									}
									goto IL_417a;
								}
								break;
								IL_41a0:
								void* ptr140 = ptr114;
								if (ptr131 > ptr125 && (byte)((sbyte*)ptr114)[-1] == (byte)((sbyte*)ptr131)[-1])
								{
									do
									{
										ptr114 = (byte*)ptr114 + -1;
										ptr131 = (byte*)ptr131 + -1;
									}
									while (ptr114 > ptr118 && ptr131 > ptr125 && (byte)((sbyte*)ptr114)[-1] == (byte)((sbyte*)ptr131)[-1]);
								}
								int num276 = (int)((long)ptr114 - (long)ptr118);
								void* ptr141 = ptr123;
								ptr123 = (byte*)ptr141 + 1;
								void* ptr142 = ptr141;
								if (num205 == 1 && (byte*)ptr123 + (uint)num276 + 8 + (uint)num276 / 255u > ptr124)
								{
									goto IL_42ba;
								}
								if (num205 == 2 && (byte*)ptr123 + (uint)(num276 + 240) / 255u + (uint)num276 + 2 + 1 + 12 + -4 > ptr124)
								{
									ptr123 = (byte*)ptr123 + -1;
									break;
								}
								if ((uint)num276 >= 15u)
								{
									int num277 = num276 - 15;
									*(sbyte*)ptr142 = -16;
									while ((uint)num277 >= 255u)
									{
										void* ptr143 = ptr123;
										ptr123 = (byte*)ptr143 + 1;
										*(sbyte*)ptr143 = -1;
										num277 -= 255;
									}
									sbyte b5 = (sbyte)num277;
									void* ptr144 = ptr123;
									ptr123 = (byte*)ptr144 + 1;
									*(sbyte*)ptr144 = b5;
								}
								else
								{
									*(sbyte*)ptr142 = (sbyte)(num276 << 4);
								}
								byte* num278 = (byte*)ptr123 + (uint)num276;
								void* ptr145 = ptr118;
								void* ptr146 = ptr123;
								void* ptr147 = num278;
								void* ptr148 = ptr145;
								void* ptr149 = ptr146;
								void* ptr150 = ptr148;
								void* ptr151 = ptr147;
								do
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr149, ptr150, 8L, isVolatile: false);
									ptr149 = (byte*)ptr149 + 8;
									ptr150 = (byte*)ptr150 + 8;
								}
								while (ptr149 < ptr151);
								ptr123 = (byte*)ptr123 + (uint)num276;
								while (true)
								{
									if (num205 == 2 && (byte*)ptr123 + 2 + 1 + 12 + -4 > ptr124)
									{
										ptr123 = ptr142;
										goto end_IL_3a8e;
									}
									if (num210 != 0)
									{
										LZ4_writeLE16.Invoke(ptr123, (short)num212);
										ptr123 = (byte*)ptr123 + 2;
									}
									else
									{
										LZ4_writeLE16.Invoke(ptr123, (short)((long)ptr114 - (long)ptr131));
										ptr123 = (byte*)ptr123 + 2;
									}
									void* ptr152;
									int num280;
									if ((num203 == 2 || num203 == 3) && ptr125 == ptr116)
									{
										ptr152 = (byte*)ptr114 + ((long)ptr117 - (long)ptr131);
										if (ptr152 > ptr121)
										{
											ptr152 = ptr121;
										}
										void* intPtr2 = ptr152;
										sbyte* ptr153 = (sbyte*)ptr131 + 4;
										sbyte* ptr154 = (sbyte*)ptr114 + 4;
										void* ptr155 = intPtr2;
										void* ptr156 = ptr153;
										void* ptr157 = ptr154;
										void* ptr158 = ptr157;
										if (ptr157 < (byte*)ptr155 + -7)
										{
											long num279 = LZ4_read_ARCH.Invoke(ptr156) ^ LZ4_read_ARCH.Invoke(ptr157);
											if (num279 != 0L)
											{
												num280 = LZ4_NbCommonBytes.Invoke(num279);
												goto IL_46ed;
											}
											ptr157 = (byte*)ptr157 + 8;
											ptr156 = (byte*)ptr156 + 8;
										}
										while (true)
										{
											if (ptr157 < (byte*)ptr155 + -7)
											{
												long num281 = LZ4_read_ARCH.Invoke(ptr156) ^ LZ4_read_ARCH.Invoke(ptr157);
												if (num281 == 0L)
												{
													ptr157 = (byte*)ptr157 + 8;
													ptr156 = (byte*)ptr156 + 8;
													continue;
												}
												num280 = (int)((long)((byte*)ptr157 + (uint)LZ4_NbCommonBytes.Invoke(num281)) - (long)ptr158);
												break;
											}
											if (ptr157 < (byte*)ptr155 + -3 && LZ4_read32.Invoke(ptr156) == LZ4_read32.Invoke(ptr157))
											{
												ptr157 = (byte*)ptr157 + 4;
												ptr156 = (byte*)ptr156 + 4;
											}
											if (ptr157 < (byte*)ptr155 + -1 && (ushort)LZ4_read16.Invoke(ptr156) == (ushort)LZ4_read16.Invoke(ptr157))
											{
												ptr157 = (byte*)ptr157 + 2;
												ptr156 = (byte*)ptr156 + 2;
											}
											if (ptr157 < ptr155 && (byte)(*(sbyte*)ptr156) == (byte)(*(sbyte*)ptr157))
											{
												ptr157 = (byte*)ptr157 + 1;
											}
											num280 = (int)((long)ptr157 - (long)ptr158);
											break;
										}
										goto IL_46ed;
									}
									sbyte* ptr159 = (sbyte*)ptr131 + 4;
									sbyte* ptr160 = (sbyte*)ptr114 + 4;
									void* ptr161 = ptr121;
									void* ptr162 = ptr159;
									void* ptr163 = ptr160;
									void* ptr164 = ptr163;
									int num283;
									if (ptr163 < (byte*)ptr161 + -7)
									{
										long num282 = LZ4_read_ARCH.Invoke(ptr162) ^ LZ4_read_ARCH.Invoke(ptr163);
										if (num282 != 0L)
										{
											num283 = LZ4_NbCommonBytes.Invoke(num282);
											goto IL_4ac6;
										}
										ptr163 = (byte*)ptr163 + 8;
										ptr162 = (byte*)ptr162 + 8;
									}
									while (true)
									{
										if (ptr163 < (byte*)ptr161 + -7)
										{
											long num284 = LZ4_read_ARCH.Invoke(ptr162) ^ LZ4_read_ARCH.Invoke(ptr163);
											if (num284 == 0L)
											{
												ptr163 = (byte*)ptr163 + 8;
												ptr162 = (byte*)ptr162 + 8;
												continue;
											}
											num283 = (int)((long)((byte*)ptr163 + (uint)LZ4_NbCommonBytes.Invoke(num284)) - (long)ptr164);
											break;
										}
										if (ptr163 < (byte*)ptr161 + -3 && LZ4_read32.Invoke(ptr162) == LZ4_read32.Invoke(ptr163))
										{
											ptr163 = (byte*)ptr163 + 4;
											ptr162 = (byte*)ptr162 + 4;
										}
										if (ptr163 < (byte*)ptr161 + -1 && (ushort)LZ4_read16.Invoke(ptr162) == (ushort)LZ4_read16.Invoke(ptr163))
										{
											ptr163 = (byte*)ptr163 + 2;
											ptr162 = (byte*)ptr162 + 2;
										}
										if (ptr163 < ptr161 && (byte)(*(sbyte*)ptr162) == (byte)(*(sbyte*)ptr163))
										{
											ptr163 = (byte*)ptr163 + 1;
										}
										num283 = (int)((long)ptr163 - (long)ptr164);
										break;
									}
									goto IL_4ac6;
									IL_4ac6:
									int num285 = num283;
									ptr114 = (byte*)ptr114 + ((long)(uint)num285 + 4L);
									goto IL_4af0;
									IL_46ed:
									num285 = num280;
									ptr114 = (byte*)ptr114 + ((long)(uint)num285 + 4L);
									if (ptr114 != ptr152)
									{
										goto IL_4af0;
									}
									void* ptr165 = ptr112;
									void* ptr166 = ptr152;
									void* ptr167 = ptr121;
									void* ptr168 = ptr165;
									void* ptr169 = ptr166;
									void* ptr170 = ptr169;
									int num287;
									if (ptr169 < (byte*)ptr167 + -7)
									{
										long num286 = LZ4_read_ARCH.Invoke(ptr168) ^ LZ4_read_ARCH.Invoke(ptr169);
										if (num286 != 0L)
										{
											num287 = LZ4_NbCommonBytes.Invoke(num286);
											goto IL_48d2;
										}
										ptr169 = (byte*)ptr169 + 8;
										ptr168 = (byte*)ptr168 + 8;
									}
									while (true)
									{
										if (ptr169 < (byte*)ptr167 + -7)
										{
											long num288 = LZ4_read_ARCH.Invoke(ptr168) ^ LZ4_read_ARCH.Invoke(ptr169);
											if (num288 == 0L)
											{
												ptr169 = (byte*)ptr169 + 8;
												ptr168 = (byte*)ptr168 + 8;
												continue;
											}
											num287 = (int)((long)((byte*)ptr169 + (uint)LZ4_NbCommonBytes.Invoke(num288)) - (long)ptr170);
											break;
										}
										if (ptr169 < (byte*)ptr167 + -3 && LZ4_read32.Invoke(ptr168) == LZ4_read32.Invoke(ptr169))
										{
											ptr169 = (byte*)ptr169 + 4;
											ptr168 = (byte*)ptr168 + 4;
										}
										if (ptr169 < (byte*)ptr167 + -1 && (ushort)LZ4_read16.Invoke(ptr168) == (ushort)LZ4_read16.Invoke(ptr169))
										{
											ptr169 = (byte*)ptr169 + 2;
											ptr168 = (byte*)ptr168 + 2;
										}
										if (ptr169 < ptr167 && (byte)(*(sbyte*)ptr168) == (byte)(*(sbyte*)ptr169))
										{
											ptr169 = (byte*)ptr169 + 1;
										}
										num287 = (int)((long)ptr169 - (long)ptr170);
										break;
									}
									goto IL_48d2;
									IL_48d2:
									int num289 = num287;
									num285 += num289;
									ptr114 = (byte*)ptr114 + (uint)num289;
									goto IL_4af0;
									IL_4af0:
									if (num205 != 0 && (byte*)ptr123 + 6 + (uint)(num285 + 240) / 255u > ptr124)
									{
										if (num205 != 2)
										{
											break;
										}
										int num290 = 14 + ((int)((long)ptr124 - (long)ptr123) - 1 - 5) * 255;
										ptr114 = (byte*)ptr114 + (0L - (long)(uint)(num285 - num290));
										num285 = num290;
										if (ptr114 <= ptr140)
										{
											for (void* ptr171 = ptr114; ptr171 <= ptr140; ptr171 = (byte*)ptr171 + 1)
											{
												void* ptr172 = ptr171;
												int num291 = num204;
												void* memPtr15 = ptr172;
												int num296;
												if (num291 != 3)
												{
													long num292 = LZ4_read_ARCH.Invoke(memPtr15);
													int num293 = num291;
													long num294 = num292;
													int num295 = InstructionHelper.Select(num293 == 3, 13, 12);
													num296 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num294 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num295)) : ((num294 << 24) * 889523592379L >>> (int)(uint)(64 - num295)));
												}
												else
												{
													int num297 = LZ4_read32.Invoke(memPtr15);
													int num298 = num291;
													int num299 = num297;
													num296 = ((num298 != 3) ? (num299 * -1640531535 >>> 20) : (num299 * -1640531535 >>> 19));
												}
												int num300 = num296;
												void* ptr173 = ptr113;
												int num301 = num300;
												int num302 = num204;
												void* ptr174 = ptr173;
												int num303 = num301;
												switch (num302)
												{
												case 1:
													*(IntPtr*)((byte*)ptr174 + (nint)(uint)num303 * (nint)sizeof(void*)) = (nint)0;
													break;
												case 2:
													((int*)ptr174)[(uint)num303] = 0;
													break;
												case 3:
													((short*)ptr174)[(uint)num303] = 0;
													break;
												}
											}
										}
									}
									if ((uint)num285 >= 15u)
									{
										void* ptr175 = ptr142;
										*(sbyte*)ptr175 = (sbyte)((byte)(*(sbyte*)ptr175) + 15);
										num285 -= 15;
										LZ4_write32.Invoke(ptr123, -1);
										while ((uint)num285 >= 1020u)
										{
											ptr123 = (byte*)ptr123 + 4;
											LZ4_write32.Invoke(ptr123, -1);
											num285 -= 1020;
										}
										ptr123 = (byte*)ptr123 + (uint)num285 / 255u;
										sbyte b6 = (sbyte)((uint)num285 % 255u);
										void* ptr176 = ptr123;
										ptr123 = (byte*)ptr176 + 1;
										*(sbyte*)ptr176 = b6;
									}
									else
									{
										int num304 = (byte)(sbyte)num285;
										void* ptr177 = ptr142;
										*(sbyte*)ptr177 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr177)) + num304);
									}
									ptr118 = ptr114;
									if (ptr114 >= ptr120)
									{
										goto end_IL_3a8e;
									}
									sbyte* ptr178 = (sbyte*)ptr114 + -2;
									int num305 = num204;
									void* memPtr16 = ptr178;
									int num310;
									if (num305 != 3)
									{
										long num306 = LZ4_read_ARCH.Invoke(memPtr16);
										int num307 = num305;
										long num308 = num306;
										int num309 = InstructionHelper.Select(num307 == 3, 13, 12);
										num310 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num308 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num309)) : ((num308 << 24) * 889523592379L >>> (int)(uint)(64 - num309)));
									}
									else
									{
										int num311 = LZ4_read32.Invoke(memPtr16);
										int num312 = num305;
										int num313 = num311;
										num310 = ((num312 != 3) ? (num313 * -1640531535 >>> 20) : (num313 * -1640531535 >>> 19));
									}
									int num314 = num310;
									if (num204 == 1)
									{
										*(byte**)((byte*)ptr113 + (nint)(uint)num314 * (nint)sizeof(void*)) = (byte*)ptr114 + -2;
									}
									else
									{
										int num315 = (int)((long)((byte*)ptr114 + -2) - (long)ptr115);
										void* ptr179 = ptr113;
										int num316 = num314;
										int num317 = num315;
										int num318 = num204;
										void* ptr180 = ptr179;
										int num319 = num316;
										int num320 = num317;
										switch (num318)
										{
										case 2:
											((int*)ptr180)[(uint)num319] = num320;
											break;
										case 3:
											((short*)ptr180)[(uint)num319] = (short)num320;
											break;
										}
									}
									if (num204 == 1)
									{
										void* ptr181 = ptr113;
										void* ptr182 = ptr114;
										int num321 = num204;
										void* tableBase2 = ptr181;
										void* ptr183 = ptr182;
										void* ptr184 = ptr183;
										int num322 = num321;
										void* memPtr17 = ptr184;
										int h2;
										if (num322 != 3)
										{
											long num323 = LZ4_read_ARCH.Invoke(memPtr17);
											int num324 = num322;
											long num325 = num323;
											int num326 = InstructionHelper.Select(num324 == 3, 13, 12);
											h2 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num325 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num326)) : ((num325 << 24) * 889523592379L >>> (int)(uint)(64 - num326)));
										}
										else
										{
											int num327 = LZ4_read32.Invoke(memPtr17);
											int num328 = num322;
											int num329 = num327;
											h2 = ((num328 != 3) ? (num329 * -1640531535 >>> 20) : (num329 * -1640531535 >>> 19));
										}
										ptr131 = LZ4_getPositionOnHash.Invoke(h2, tableBase2, num321);
										void* ptr185 = ptr113;
										void* ptr186 = ptr114;
										int num330 = num204;
										void* ptr187 = ptr185;
										void* ptr188 = ptr186;
										void* ptr189 = ptr188;
										int num331 = num330;
										void* memPtr18 = ptr189;
										int num336;
										if (num331 != 3)
										{
											long num332 = LZ4_read_ARCH.Invoke(memPtr18);
											int num333 = num331;
											long num334 = num332;
											int num335 = InstructionHelper.Select(num333 == 3, 13, 12);
											num336 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num334 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num335)) : ((num334 << 24) * 889523592379L >>> (int)(uint)(64 - num335)));
										}
										else
										{
											int num337 = LZ4_read32.Invoke(memPtr18);
											int num338 = num331;
											int num339 = num337;
											num336 = ((num338 != 3) ? (num339 * -1640531535 >>> 20) : (num339 * -1640531535 >>> 19));
										}
										*(void**)((byte*)ptr187 + (nint)(uint)num336 * (nint)sizeof(void*)) = ptr188;
										if ((byte*)ptr131 + 65535 >= ptr114 && LZ4_read32.Invoke(ptr131) == LZ4_read32.Invoke(ptr114))
										{
											void* ptr190 = ptr123;
											ptr123 = (byte*)ptr190 + 1;
											ptr142 = ptr190;
											*(sbyte*)ptr142 = 0;
											continue;
										}
									}
									else
									{
										void* ptr191 = ptr114;
										int num340 = num204;
										void* memPtr19 = ptr191;
										int num345;
										if (num340 != 3)
										{
											long num341 = LZ4_read_ARCH.Invoke(memPtr19);
											int num342 = num340;
											long num343 = num341;
											int num344 = InstructionHelper.Select(num342 == 3, 13, 12);
											num345 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num343 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num344)) : ((num343 << 24) * 889523592379L >>> (int)(uint)(64 - num344)));
										}
										else
										{
											int num346 = LZ4_read32.Invoke(memPtr19);
											int num347 = num340;
											int num348 = num346;
											num345 = ((num347 != 3) ? (num348 * -1640531535 >>> 20) : (num348 * -1640531535 >>> 19));
										}
										int num349 = num345;
										int num350 = (int)((long)ptr114 - (long)ptr115);
										void* ptr192 = ptr113;
										int num351 = num349;
										int num352 = num204;
										void* ptr193 = ptr192;
										int num353 = num351;
										int num354 = num352 switch
										{
											2 => ((int*)ptr193)[(uint)num353], 
											3 => (ushort)((short*)ptr193)[(uint)num353], 
											_ => 0, 
										};
										switch (num203)
										{
										case 3:
											if ((uint)num354 < (uint)currentOffset2)
											{
												int num355 = num349;
												int num356 = 2;
												void* ptr194 = dictCtx2;
												int num357 = num355;
												num354 = num356 switch
												{
													2 => ((int*)ptr194)[(uint)num357], 
													3 => (ushort)((short*)ptr194)[(uint)num357], 
													_ => 0, 
												};
												ptr131 = (byte*)ptr122 + (uint)num354;
												ptr125 = ptr116;
												num354 += num209;
											}
											else
											{
												ptr131 = (byte*)ptr115 + (uint)num354;
												ptr125 = ptr112;
											}
											break;
										case 2:
											if ((uint)num354 < (uint)currentOffset2)
											{
												ptr131 = (byte*)ptr122 + (uint)num354;
												ptr125 = ptr116;
											}
											else
											{
												ptr131 = (byte*)ptr115 + (uint)num354;
												ptr125 = ptr112;
											}
											break;
										default:
											ptr131 = (byte*)ptr115 + (uint)num354;
											break;
										}
										void* ptr195 = ptr113;
										int num358 = num349;
										int num359 = num350;
										int num360 = num204;
										void* ptr196 = ptr195;
										int num361 = num358;
										int num362 = num359;
										switch (num360)
										{
										case 2:
											((int*)ptr196)[(uint)num361] = num362;
											break;
										case 3:
											((short*)ptr196)[(uint)num361] = (short)num362;
											break;
										}
										if ((num202 != 1 || (uint)num354 >= (uint)num211) && (num204 == 3 || (uint)(num354 + 65535) >= (uint)num350) && LZ4_read32.Invoke(ptr131) == LZ4_read32.Invoke(ptr114))
										{
											void* ptr197 = ptr123;
											ptr123 = (byte*)ptr197 + 1;
											ptr142 = ptr197;
											*(sbyte*)ptr142 = 0;
											if (num210 != 0)
											{
												num212 = num350 - num354;
											}
											continue;
										}
									}
									goto IL_586d;
								}
								goto IL_4d9a;
								IL_586d:
								sbyte* ptr198 = (sbyte*)ptr114 + 1;
								ptr114 = ptr198;
								int num363 = num204;
								void* memPtr20 = ptr198;
								int num368;
								if (num363 != 3)
								{
									long num364 = LZ4_read_ARCH.Invoke(memPtr20);
									int num365 = num363;
									long num366 = num364;
									int num367 = InstructionHelper.Select(num365 == 3, 13, 12);
									num368 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num366 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num367)) : ((num366 << 24) * 889523592379L >>> (int)(uint)(64 - num367)));
								}
								else
								{
									int num369 = LZ4_read32.Invoke(memPtr20);
									int num370 = num363;
									int num371 = num369;
									num368 = ((num370 != 3) ? (num371 * -1640531535 >>> 20) : (num371 * -1640531535 >>> 19));
								}
								num238 = num368;
								continue;
								IL_417a:
								if (num210 != 0)
								{
									num212 = num254 - num258;
								}
								goto IL_41a0;
								continue;
								end_IL_3a8e:
								break;
							}
						}
						long num372 = (long)ptr119 - (long)ptr118;
						if (num205 != 0 && (byte*)ptr123 + num372 + 1 + (ulong)(num372 + 255L - 15L) / 255uL > ptr124)
						{
							if (num205 != 2)
							{
								num213 = 0;
								goto IL_5bd0;
							}
							num372 = (long)ptr124 - (long)ptr123 - 1L;
							num372 -= (long)((ulong)(num372 + 256L - 15L) / 256uL);
						}
						if ((ulong)num372 >= 15uL)
						{
							long num373 = num372 - 15L;
							void* ptr199 = ptr123;
							ptr123 = (byte*)ptr199 + 1;
							*(sbyte*)ptr199 = -16;
							while ((ulong)num373 >= 255uL)
							{
								void* ptr200 = ptr123;
								ptr123 = (byte*)ptr200 + 1;
								*(sbyte*)ptr200 = -1;
								num373 -= 255L;
							}
							sbyte b7 = (sbyte)num373;
							void* ptr201 = ptr123;
							ptr123 = (byte*)ptr201 + 1;
							*(sbyte*)ptr201 = b7;
						}
						else
						{
							sbyte b8 = (sbyte)(num372 << 4);
							void* ptr202 = ptr123;
							ptr123 = (byte*)ptr202 + 1;
							*(sbyte*)ptr202 = b8;
						}
						llvm_memcpy_p0_p0_i64.Invoke(ptr123, ptr118, num372, isVolatile: false);
						ptr114 = (byte*)ptr118 + num372;
						ptr123 = (byte*)ptr123 + num372;
						if (num205 == 2)
						{
							*(int*)ptr110 = (int)((long)ptr114 - (long)ptr112);
						}
						num213 = (int)((long)ptr123 - (long)ptr111);
					}
					goto IL_5bd0;
				}
				if (num192 != 0 && num193 <= 0)
				{
					num194 = 0;
				}
				else
				{
					*(sbyte*)dest = 0;
					if (num192 == 2)
					{
						*(int*)ptr105 = 0;
					}
					num194 = 1;
				}
			}
			goto IL_5bda;
		}
		IL_24ca:
		num27 = 0;
		goto IL_32d0;
		IL_32d0:
		num8 = num27;
		goto IL_32da;
		IL_32da:
		int result = num8;
		goto IL_5be4;
		IL_42ba:
		num213 = 0;
		goto IL_5bd0;
		IL_4d9a:
		num213 = 0;
		goto IL_5bd0;
		IL_19e7:
		num27 = 0;
		goto IL_32d0;
		IL_5be4:
		unchecked
		{
			((LZ4_stream_t_internal*)LZ4_dict)->dictionary = source;
			((LZ4_stream_t_internal*)LZ4_dict)->dictSize = srcSize;
			return result;
		}
		IL_5bd0:
		num194 = num213;
		goto IL_5bda;
		IL_5bda:
		result = num194;
		goto IL_5be4;
	}
}
