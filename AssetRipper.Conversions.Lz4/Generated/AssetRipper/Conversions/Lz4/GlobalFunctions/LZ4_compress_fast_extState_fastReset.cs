using System;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_fast_extState_fastReset
{
	public unsafe static int Invoke(void* state, void* src, void* dst, int srcSize, int dstCapacity, int acceleration)
	{
		int num = acceleration;
		if (num < 1)
		{
			num = 1;
		}
		if (num > 65537)
		{
			num = 65537;
		}
		int result;
		int num31;
		int result2;
		int num219;
		int result3;
		int num409;
		int result4;
		int num600;
		int result5;
		int num789;
		int result6;
		int num974;
		unchecked
		{
			if (dstCapacity >= LZ4_compressBound.Invoke(srcSize))
			{
				if (srcSize < 65547)
				{
					void* ptr = state;
					int num2 = 3;
					int num3 = srcSize;
					void* ptr2 = ptr;
					if (((LZ4_stream_t_internal*)ptr2)->tableType != 0 && (((LZ4_stream_t_internal*)ptr2)->tableType != num2 || (num2 == 3 && (uint)(((LZ4_stream_t_internal*)ptr2)->currentOffset + num3) >= 65535u) || (num2 == 2 && (uint)((LZ4_stream_t_internal*)ptr2)->currentOffset > 1073741824u) || num2 == 1 || num3 >= 4096))
					{
						llvm_memset_p0_i64.Invoke(ptr2, 0, 16384L, isVolatile: false);
						((LZ4_stream_t_internal*)ptr2)->currentOffset = 0;
						((LZ4_stream_t_internal*)ptr2)->tableType = 0;
					}
					if (((LZ4_stream_t_internal*)ptr2)->currentOffset != 0 && num2 == 2)
					{
						((LZ4_stream_t_internal*)ptr2)->currentOffset += 65536;
					}
					((LZ4_stream_t_internal*)ptr2)->dictCtx = null;
					((LZ4_stream_t_internal*)ptr2)->dictionary = null;
					((LZ4_stream_t_internal*)ptr2)->dictSize = 0;
					if (((LZ4_stream_t_internal*)state)->currentOffset != 0)
					{
						int num4 = num;
						int num5 = srcSize;
						void* ptr3 = dst;
						void* ptr4 = src;
						void* ptr5 = state;
						int num6 = num4;
						int num7 = 1;
						int num8 = 0;
						int num9 = 3;
						int num10 = 0;
						int num11 = 0;
						void* ptr6 = null;
						int num12 = num5;
						void* ptr7 = ptr3;
						void* ptr8 = ptr4;
						void* ptr9 = ptr5;
						if ((uint)num12 > 2113929216u)
						{
							result = 0;
						}
						else
						{
							if (num12 != 0)
							{
								int num13 = num7;
								int num14 = num8;
								int num15 = num9;
								int num16 = num10;
								int num17 = num11;
								void* ptr10 = ptr6;
								int num18 = num12;
								void* ptr11 = ptr7;
								void* ptr12 = ptr8;
								void* ptr13 = ptr9;
								int num19 = num6;
								int num20 = num13;
								int num21 = num14;
								int num22 = num15;
								int num23 = num16;
								int num24 = num17;
								void* ptr14 = ptr10;
								int num25 = num18;
								void* ptr15 = ptr11;
								void* ptr16 = ptr12;
								void* ptr17 = ptr13;
								void* ptr18 = ptr16;
								int currentOffset = ((LZ4_stream_t_internal*)ptr17)->currentOffset;
								void* ptr19 = (byte*)ptr16 + (0L - (long)(uint)currentOffset);
								void* dictCtx = ((LZ4_stream_t_internal*)ptr17)->dictCtx;
								void* ptr20 = ((num21 != 3) ? ((LZ4_stream_t_internal*)ptr17)->dictionary : ((LZ4_stream_t_internal*)dictCtx)->dictionary);
								int num26 = ((num21 != 3) ? ((LZ4_stream_t_internal*)ptr17)->dictSize : ((LZ4_stream_t_internal*)dictCtx)->dictSize);
								int num27 = ((num21 == 3) ? (currentOffset - ((LZ4_stream_t_internal*)dictCtx)->currentOffset) : 0);
								int num28 = ((num21 != 2) ? ((num21 == 3) ? 1 : 0) : (-1));
								int num29 = currentOffset - num26;
								void* ptr21 = ((ptr20 == null) ? ptr20 : ((byte*)ptr20 + (uint)num26));
								void* ptr22 = ptr16;
								void* ptr23 = (byte*)ptr18 + num25;
								void* ptr24 = (byte*)ptr23 + -12 + 1;
								void* ptr25 = (byte*)ptr23 + -5;
								void* ptr26 = ((ptr20 != null) ? ((num21 != 3) ? ((byte*)ptr20 + (uint)num26 + (0L - (long)(uint)currentOffset)) : ((byte*)ptr20 + (uint)num26 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx)->currentOffset))) : null);
								void* ptr27 = ptr15;
								void* ptr28 = (byte*)ptr27 + num24;
								int num30 = 0;
								if (num22 != 3)
								{
								}
								if (num22 != 1)
								{
								}
								if (num23 == 2 && num24 < 1)
								{
									num31 = 0;
								}
								else
								{
									void* ptr29 = (byte*)ptr16 + (0L - (long)(uint)((num21 == 1) ? num26 : 0));
									if (num21 == 3)
									{
										((LZ4_stream_t_internal*)ptr17)->dictCtx = null;
										((LZ4_stream_t_internal*)ptr17)->dictSize = num25;
									}
									else
									{
										((LZ4_stream_t_internal*)ptr17)->dictSize += num25;
									}
									((LZ4_stream_t_internal*)ptr17)->currentOffset += num25;
									((LZ4_stream_t_internal*)ptr17)->tableType = num22;
									if (num25 >= 13)
									{
										void* ptr30 = ptr18;
										int num32 = num22;
										void* memPtr = ptr30;
										int num37;
										if (num32 != 3)
										{
											long num33 = LZ4_read_ARCH.Invoke(memPtr);
											int num34 = num32;
											long num35 = num33;
											int num36 = InstructionHelper.Select(num34 == 3, 13, 12);
											num37 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num35 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num36)) : ((num35 << 24) * 889523592379L >>> (int)(uint)(64 - num36)));
										}
										else
										{
											int num38 = LZ4_read32.Invoke(memPtr);
											int num39 = num32;
											int num40 = num38;
											num37 = ((num39 != 3) ? (num40 * -1640531535 >>> 20) : (num40 * -1640531535 >>> 19));
										}
										int num41 = num37;
										if (num22 == 1)
										{
											*(void**)((byte*)ptr17 + (nint)(uint)num41 * (nint)sizeof(void*)) = ptr18;
										}
										else
										{
											void* ptr31 = ptr17;
											int num42 = num41;
											int num43 = currentOffset;
											int num44 = num22;
											void* ptr32 = ptr31;
											int num45 = num42;
											int num46 = num43;
											switch (num44)
											{
											case 2:
												((int*)ptr32)[(uint)num45] = num46;
												break;
											case 3:
												((short*)ptr32)[(uint)num45] = (short)num46;
												break;
											}
										}
										ptr18 = (byte*)ptr18 + 1;
										void* ptr33 = ptr18;
										int num47 = num22;
										void* memPtr2 = ptr33;
										int num52;
										if (num47 != 3)
										{
											long num48 = LZ4_read_ARCH.Invoke(memPtr2);
											int num49 = num47;
											long num50 = num48;
											int num51 = InstructionHelper.Select(num49 == 3, 13, 12);
											num52 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num50 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num51)) : ((num50 << 24) * 889523592379L >>> (int)(uint)(64 - num51)));
										}
										else
										{
											int num53 = LZ4_read32.Invoke(memPtr2);
											int num54 = num47;
											int num55 = num53;
											num52 = ((num54 != 3) ? (num55 * -1640531535 >>> 20) : (num55 * -1640531535 >>> 19));
										}
										int num56 = num52;
										while (true)
										{
											void* ptr35;
											if (num22 == 1)
											{
												void* ptr34 = ptr18;
												int num57 = 1;
												int num58 = num19 << 6;
												while (true)
												{
													int num59 = num56;
													ptr18 = ptr34;
													ptr34 = (byte*)ptr34 + num57;
													num57 = checked(num58++) >> 6;
													if (ptr34 > ptr24)
													{
														break;
													}
													ptr35 = LZ4_getPositionOnHash.Invoke(num59, ptr17, num22);
													void* ptr36 = ptr34;
													int num60 = num22;
													void* memPtr3 = ptr36;
													int num65;
													if (num60 != 3)
													{
														long num61 = LZ4_read_ARCH.Invoke(memPtr3);
														int num62 = num60;
														long num63 = num61;
														int num64 = InstructionHelper.Select(num62 == 3, 13, 12);
														num65 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num63 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num64)) : ((num63 << 24) * 889523592379L >>> (int)(uint)(64 - num64)));
													}
													else
													{
														int num66 = LZ4_read32.Invoke(memPtr3);
														int num67 = num60;
														int num68 = num66;
														num65 = ((num67 != 3) ? (num68 * -1640531535 >>> 20) : (num68 * -1640531535 >>> 19));
													}
													num56 = num65;
													*(void**)((byte*)ptr17 + (nint)(uint)num59 * (nint)sizeof(void*)) = ptr18;
													if (((byte*)ptr35 + 65535 >= ptr18) ? (LZ4_read32.Invoke(ptr35) != LZ4_read32.Invoke(ptr18)) : true)
													{
														continue;
													}
													goto IL_32a7;
												}
												break;
											}
											void* ptr37 = ptr18;
											int num69 = 1;
											int num70 = num19 << 6;
											int num72;
											int num76;
											while (true)
											{
												int num71 = num56;
												num72 = (int)((long)ptr37 - (long)ptr19);
												void* ptr38 = ptr17;
												int num73 = num71;
												int num74 = num22;
												void* ptr39 = ptr38;
												int num75 = num73;
												num76 = num74 switch
												{
													2 => ((int*)ptr39)[(uint)num75], 
													3 => (ushort)((short*)ptr39)[(uint)num75], 
													_ => 0, 
												};
												ptr18 = ptr37;
												ptr37 = (byte*)ptr37 + num69;
												num69 = checked(num70++) >> 6;
												if (ptr37 > ptr24)
												{
													break;
												}
												switch (num21)
												{
												case 3:
													if ((uint)num76 < (uint)currentOffset)
													{
														int num77 = num71;
														int num78 = 2;
														void* ptr40 = dictCtx;
														int num79 = num77;
														num76 = num78 switch
														{
															2 => ((int*)ptr40)[(uint)num79], 
															3 => (ushort)((short*)ptr40)[(uint)num79], 
															_ => 0, 
														};
														ptr35 = (byte*)ptr26 + (uint)num76;
														num76 += num27;
														ptr29 = ptr20;
													}
													else
													{
														ptr35 = (byte*)ptr19 + (uint)num76;
														ptr29 = ptr16;
													}
													break;
												case 2:
													if ((uint)num76 < (uint)currentOffset)
													{
														ptr35 = (byte*)ptr26 + (uint)num76;
														ptr29 = ptr20;
													}
													else
													{
														ptr35 = (byte*)ptr19 + (uint)num76;
														ptr29 = ptr16;
													}
													break;
												default:
													ptr35 = (byte*)ptr19 + (uint)num76;
													break;
												}
												void* ptr41 = ptr37;
												int num80 = num22;
												void* memPtr4 = ptr41;
												int num85;
												if (num80 != 3)
												{
													long num81 = LZ4_read_ARCH.Invoke(memPtr4);
													int num82 = num80;
													long num83 = num81;
													int num84 = InstructionHelper.Select(num82 == 3, 13, 12);
													num85 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num83 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num84)) : ((num83 << 24) * 889523592379L >>> (int)(uint)(64 - num84)));
												}
												else
												{
													int num86 = LZ4_read32.Invoke(memPtr4);
													int num87 = num80;
													int num88 = num86;
													num85 = ((num87 != 3) ? (num88 * -1640531535 >>> 20) : (num88 * -1640531535 >>> 19));
												}
												num56 = num85;
												void* ptr42 = ptr17;
												int num89 = num71;
												int num90 = num72;
												int num91 = num22;
												void* ptr43 = ptr42;
												int num92 = num89;
												int num93 = num90;
												switch (num91)
												{
												case 2:
													((int*)ptr43)[(uint)num92] = num93;
													break;
												case 3:
													((short*)ptr43)[(uint)num92] = (short)num93;
													break;
												}
												if ((num20 == 1 && (uint)num76 < (uint)num29) || (num22 != 3 && (uint)(num76 + 65535) < (uint)num72) || LZ4_read32.Invoke(ptr35) != LZ4_read32.Invoke(ptr18))
												{
													continue;
												}
												goto IL_3281;
											}
											break;
											IL_32a7:
											void* ptr44 = ptr18;
											if (ptr35 > ptr29 && (byte)((sbyte*)ptr18)[-1] == (byte)((sbyte*)ptr35)[-1])
											{
												do
												{
													ptr18 = (byte*)ptr18 + -1;
													ptr35 = (byte*)ptr35 + -1;
												}
												while (ptr18 > ptr22 && ptr35 > ptr29 && (byte)((sbyte*)ptr18)[-1] == (byte)((sbyte*)ptr35)[-1]);
											}
											int num94 = (int)((long)ptr18 - (long)ptr22);
											void* ptr45 = ptr27;
											ptr27 = (byte*)ptr45 + 1;
											void* ptr46 = ptr45;
											if (num23 == 1 && (byte*)ptr27 + (uint)num94 + 8 + (uint)num94 / 255u > ptr28)
											{
												goto IL_33c1;
											}
											if (num23 == 2 && (byte*)ptr27 + (uint)(num94 + 240) / 255u + (uint)num94 + 2 + 1 + 12 + -4 > ptr28)
											{
												ptr27 = (byte*)ptr27 + -1;
												break;
											}
											if ((uint)num94 >= 15u)
											{
												int num95 = num94 - 15;
												*(sbyte*)ptr46 = -16;
												while ((uint)num95 >= 255u)
												{
													void* ptr47 = ptr27;
													ptr27 = (byte*)ptr47 + 1;
													*(sbyte*)ptr47 = -1;
													num95 -= 255;
												}
												sbyte b = (sbyte)num95;
												void* ptr48 = ptr27;
												ptr27 = (byte*)ptr48 + 1;
												*(sbyte*)ptr48 = b;
											}
											else
											{
												*(sbyte*)ptr46 = (sbyte)(num94 << 4);
											}
											byte* num96 = (byte*)ptr27 + (uint)num94;
											void* ptr49 = ptr22;
											void* ptr50 = ptr27;
											void* ptr51 = num96;
											void* ptr52 = ptr49;
											void* ptr53 = ptr50;
											void* ptr54 = ptr52;
											void* ptr55 = ptr51;
											do
											{
												llvm_memcpy_p0_p0_i64.Invoke(ptr53, ptr54, 8L, isVolatile: false);
												ptr53 = (byte*)ptr53 + 8;
												ptr54 = (byte*)ptr54 + 8;
											}
											while (ptr53 < ptr55);
											ptr27 = (byte*)ptr27 + (uint)num94;
											while (true)
											{
												if (num23 == 2 && (byte*)ptr27 + 2 + 1 + 12 + -4 > ptr28)
												{
													ptr27 = ptr46;
													goto end_IL_2b61;
												}
												if (num28 != 0)
												{
													LZ4_writeLE16.Invoke(ptr27, (short)num30);
													ptr27 = (byte*)ptr27 + 2;
												}
												else
												{
													LZ4_writeLE16.Invoke(ptr27, (short)((long)ptr18 - (long)ptr35));
													ptr27 = (byte*)ptr27 + 2;
												}
												void* ptr56;
												int num98;
												if ((num21 == 2 || num21 == 3) && ptr29 == ptr20)
												{
													ptr56 = (byte*)ptr18 + ((long)ptr21 - (long)ptr35);
													if (ptr56 > ptr25)
													{
														ptr56 = ptr25;
													}
													void* intPtr = ptr56;
													sbyte* ptr57 = (sbyte*)ptr35 + 4;
													sbyte* ptr58 = (sbyte*)ptr18 + 4;
													void* ptr59 = intPtr;
													void* ptr60 = ptr57;
													void* ptr61 = ptr58;
													void* ptr62 = ptr61;
													if (ptr61 < (byte*)ptr59 + -7)
													{
														long num97 = LZ4_read_ARCH.Invoke(ptr60) ^ LZ4_read_ARCH.Invoke(ptr61);
														if (num97 != 0L)
														{
															num98 = LZ4_NbCommonBytes.Invoke(num97);
															goto IL_388d;
														}
														ptr61 = (byte*)ptr61 + 8;
														ptr60 = (byte*)ptr60 + 8;
													}
													while (true)
													{
														if (ptr61 < (byte*)ptr59 + -7)
														{
															long num99 = LZ4_read_ARCH.Invoke(ptr60) ^ LZ4_read_ARCH.Invoke(ptr61);
															if (num99 == 0L)
															{
																ptr61 = (byte*)ptr61 + 8;
																ptr60 = (byte*)ptr60 + 8;
																continue;
															}
															num98 = (int)((long)((byte*)ptr61 + (uint)LZ4_NbCommonBytes.Invoke(num99)) - (long)ptr62);
															break;
														}
														if (ptr61 < (byte*)ptr59 + -3 && LZ4_read32.Invoke(ptr60) == LZ4_read32.Invoke(ptr61))
														{
															ptr61 = (byte*)ptr61 + 4;
															ptr60 = (byte*)ptr60 + 4;
														}
														if (ptr61 < (byte*)ptr59 + -1 && (ushort)LZ4_read16.Invoke(ptr60) == (ushort)LZ4_read16.Invoke(ptr61))
														{
															ptr61 = (byte*)ptr61 + 2;
															ptr60 = (byte*)ptr60 + 2;
														}
														if (ptr61 < ptr59 && (byte)(*(sbyte*)ptr60) == (byte)(*(sbyte*)ptr61))
														{
															ptr61 = (byte*)ptr61 + 1;
														}
														num98 = (int)((long)ptr61 - (long)ptr62);
														break;
													}
													goto IL_388d;
												}
												sbyte* ptr63 = (sbyte*)ptr35 + 4;
												sbyte* ptr64 = (sbyte*)ptr18 + 4;
												void* ptr65 = ptr25;
												void* ptr66 = ptr63;
												void* ptr67 = ptr64;
												void* ptr68 = ptr67;
												int num101;
												if (ptr67 < (byte*)ptr65 + -7)
												{
													long num100 = LZ4_read_ARCH.Invoke(ptr66) ^ LZ4_read_ARCH.Invoke(ptr67);
													if (num100 != 0L)
													{
														num101 = LZ4_NbCommonBytes.Invoke(num100);
														goto IL_3d58;
													}
													ptr67 = (byte*)ptr67 + 8;
													ptr66 = (byte*)ptr66 + 8;
												}
												while (true)
												{
													if (ptr67 < (byte*)ptr65 + -7)
													{
														long num102 = LZ4_read_ARCH.Invoke(ptr66) ^ LZ4_read_ARCH.Invoke(ptr67);
														if (num102 == 0L)
														{
															ptr67 = (byte*)ptr67 + 8;
															ptr66 = (byte*)ptr66 + 8;
															continue;
														}
														num101 = (int)((long)((byte*)ptr67 + (uint)LZ4_NbCommonBytes.Invoke(num102)) - (long)ptr68);
														break;
													}
													if (ptr67 < (byte*)ptr65 + -3 && LZ4_read32.Invoke(ptr66) == LZ4_read32.Invoke(ptr67))
													{
														ptr67 = (byte*)ptr67 + 4;
														ptr66 = (byte*)ptr66 + 4;
													}
													if (ptr67 < (byte*)ptr65 + -1 && (ushort)LZ4_read16.Invoke(ptr66) == (ushort)LZ4_read16.Invoke(ptr67))
													{
														ptr67 = (byte*)ptr67 + 2;
														ptr66 = (byte*)ptr66 + 2;
													}
													if (ptr67 < ptr65 && (byte)(*(sbyte*)ptr66) == (byte)(*(sbyte*)ptr67))
													{
														ptr67 = (byte*)ptr67 + 1;
													}
													num101 = (int)((long)ptr67 - (long)ptr68);
													break;
												}
												goto IL_3d58;
												IL_3d58:
												int num103 = num101;
												ptr18 = (byte*)ptr18 + ((long)(uint)num103 + 4L);
												goto IL_3d84;
												IL_388d:
												num103 = num98;
												ptr18 = (byte*)ptr18 + ((long)(uint)num103 + 4L);
												if (ptr18 != ptr56)
												{
													goto IL_3d84;
												}
												void* ptr69 = ptr16;
												void* ptr70 = ptr56;
												void* ptr71 = ptr25;
												void* ptr72 = ptr69;
												void* ptr73 = ptr70;
												void* ptr74 = ptr73;
												int num105;
												if (ptr73 < (byte*)ptr71 + -7)
												{
													long num104 = LZ4_read_ARCH.Invoke(ptr72) ^ LZ4_read_ARCH.Invoke(ptr73);
													if (num104 != 0L)
													{
														num105 = LZ4_NbCommonBytes.Invoke(num104);
														goto IL_3aeb;
													}
													ptr73 = (byte*)ptr73 + 8;
													ptr72 = (byte*)ptr72 + 8;
												}
												while (true)
												{
													if (ptr73 < (byte*)ptr71 + -7)
													{
														long num106 = LZ4_read_ARCH.Invoke(ptr72) ^ LZ4_read_ARCH.Invoke(ptr73);
														if (num106 == 0L)
														{
															ptr73 = (byte*)ptr73 + 8;
															ptr72 = (byte*)ptr72 + 8;
															continue;
														}
														num105 = (int)((long)((byte*)ptr73 + (uint)LZ4_NbCommonBytes.Invoke(num106)) - (long)ptr74);
														break;
													}
													if (ptr73 < (byte*)ptr71 + -3 && LZ4_read32.Invoke(ptr72) == LZ4_read32.Invoke(ptr73))
													{
														ptr73 = (byte*)ptr73 + 4;
														ptr72 = (byte*)ptr72 + 4;
													}
													if (ptr73 < (byte*)ptr71 + -1 && (ushort)LZ4_read16.Invoke(ptr72) == (ushort)LZ4_read16.Invoke(ptr73))
													{
														ptr73 = (byte*)ptr73 + 2;
														ptr72 = (byte*)ptr72 + 2;
													}
													if (ptr73 < ptr71 && (byte)(*(sbyte*)ptr72) == (byte)(*(sbyte*)ptr73))
													{
														ptr73 = (byte*)ptr73 + 1;
													}
													num105 = (int)((long)ptr73 - (long)ptr74);
													break;
												}
												goto IL_3aeb;
												IL_3aeb:
												int num107 = num105;
												num103 += num107;
												ptr18 = (byte*)ptr18 + (uint)num107;
												goto IL_3d84;
												IL_3d84:
												if (num23 != 0 && (byte*)ptr27 + 6 + (uint)(num103 + 240) / 255u > ptr28)
												{
													if (num23 != 2)
													{
														break;
													}
													int num108 = 14 + ((int)((long)ptr28 - (long)ptr27) - 1 - 5) * 255;
													ptr18 = (byte*)ptr18 + (0L - (long)(uint)(num103 - num108));
													num103 = num108;
													if (ptr18 <= ptr44)
													{
														for (void* ptr75 = ptr18; ptr75 <= ptr44; ptr75 = (byte*)ptr75 + 1)
														{
															void* ptr76 = ptr75;
															int num109 = num22;
															void* memPtr5 = ptr76;
															int num114;
															if (num109 != 3)
															{
																long num110 = LZ4_read_ARCH.Invoke(memPtr5);
																int num111 = num109;
																long num112 = num110;
																int num113 = InstructionHelper.Select(num111 == 3, 13, 12);
																num114 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num112 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num113)) : ((num112 << 24) * 889523592379L >>> (int)(uint)(64 - num113)));
															}
															else
															{
																int num115 = LZ4_read32.Invoke(memPtr5);
																int num116 = num109;
																int num117 = num115;
																num114 = ((num116 != 3) ? (num117 * -1640531535 >>> 20) : (num117 * -1640531535 >>> 19));
															}
															int num118 = num114;
															void* ptr77 = ptr17;
															int num119 = num118;
															int num120 = num22;
															void* ptr78 = ptr77;
															int num121 = num119;
															switch (num120)
															{
															case 1:
																*(IntPtr*)((byte*)ptr78 + (nint)(uint)num121 * (nint)sizeof(void*)) = (nint)0;
																break;
															case 2:
																((int*)ptr78)[(uint)num121] = 0;
																break;
															case 3:
																((short*)ptr78)[(uint)num121] = 0;
																break;
															}
														}
													}
												}
												if ((uint)num103 >= 15u)
												{
													void* ptr79 = ptr46;
													*(sbyte*)ptr79 = (sbyte)((byte)(*(sbyte*)ptr79) + 15);
													num103 -= 15;
													LZ4_write32.Invoke(ptr27, -1);
													while ((uint)num103 >= 1020u)
													{
														ptr27 = (byte*)ptr27 + 4;
														LZ4_write32.Invoke(ptr27, -1);
														num103 -= 1020;
													}
													ptr27 = (byte*)ptr27 + (uint)num103 / 255u;
													sbyte b2 = (sbyte)((uint)num103 % 255u);
													void* ptr80 = ptr27;
													ptr27 = (byte*)ptr80 + 1;
													*(sbyte*)ptr80 = b2;
												}
												else
												{
													int num122 = (byte)(sbyte)num103;
													void* ptr81 = ptr46;
													*(sbyte*)ptr81 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr81)) + num122);
												}
												ptr22 = ptr18;
												if (ptr18 >= ptr24)
												{
													goto end_IL_2b61;
												}
												sbyte* ptr82 = (sbyte*)ptr18 + -2;
												int num123 = num22;
												void* memPtr6 = ptr82;
												int num128;
												if (num123 != 3)
												{
													long num124 = LZ4_read_ARCH.Invoke(memPtr6);
													int num125 = num123;
													long num126 = num124;
													int num127 = InstructionHelper.Select(num125 == 3, 13, 12);
													num128 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num126 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num127)) : ((num126 << 24) * 889523592379L >>> (int)(uint)(64 - num127)));
												}
												else
												{
													int num129 = LZ4_read32.Invoke(memPtr6);
													int num130 = num123;
													int num131 = num129;
													num128 = ((num130 != 3) ? (num131 * -1640531535 >>> 20) : (num131 * -1640531535 >>> 19));
												}
												int num132 = num128;
												if (num22 == 1)
												{
													*(byte**)((byte*)ptr17 + (nint)(uint)num132 * (nint)sizeof(void*)) = (byte*)ptr18 + -2;
												}
												else
												{
													int num133 = (int)((long)((byte*)ptr18 + -2) - (long)ptr19);
													void* ptr83 = ptr17;
													int num134 = num132;
													int num135 = num133;
													int num136 = num22;
													void* ptr84 = ptr83;
													int num137 = num134;
													int num138 = num135;
													switch (num136)
													{
													case 2:
														((int*)ptr84)[(uint)num137] = num138;
														break;
													case 3:
														((short*)ptr84)[(uint)num137] = (short)num138;
														break;
													}
												}
												if (num22 == 1)
												{
													void* ptr85 = ptr17;
													void* ptr86 = ptr18;
													int num139 = num22;
													void* tableBase = ptr85;
													void* ptr87 = ptr86;
													void* ptr88 = ptr87;
													int num140 = num139;
													void* memPtr7 = ptr88;
													int h;
													if (num140 != 3)
													{
														long num141 = LZ4_read_ARCH.Invoke(memPtr7);
														int num142 = num140;
														long num143 = num141;
														int num144 = InstructionHelper.Select(num142 == 3, 13, 12);
														h = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num143 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num144)) : ((num143 << 24) * 889523592379L >>> (int)(uint)(64 - num144)));
													}
													else
													{
														int num145 = LZ4_read32.Invoke(memPtr7);
														int num146 = num140;
														int num147 = num145;
														h = ((num146 != 3) ? (num147 * -1640531535 >>> 20) : (num147 * -1640531535 >>> 19));
													}
													ptr35 = LZ4_getPositionOnHash.Invoke(h, tableBase, num139);
													void* ptr89 = ptr17;
													void* ptr90 = ptr18;
													int num148 = num22;
													void* ptr91 = ptr89;
													void* ptr92 = ptr90;
													void* ptr93 = ptr92;
													int num149 = num148;
													void* memPtr8 = ptr93;
													int num154;
													if (num149 != 3)
													{
														long num150 = LZ4_read_ARCH.Invoke(memPtr8);
														int num151 = num149;
														long num152 = num150;
														int num153 = InstructionHelper.Select(num151 == 3, 13, 12);
														num154 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num152 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num153)) : ((num152 << 24) * 889523592379L >>> (int)(uint)(64 - num153)));
													}
													else
													{
														int num155 = LZ4_read32.Invoke(memPtr8);
														int num156 = num149;
														int num157 = num155;
														num154 = ((num156 != 3) ? (num157 * -1640531535 >>> 20) : (num157 * -1640531535 >>> 19));
													}
													*(void**)((byte*)ptr91 + (nint)(uint)num154 * (nint)sizeof(void*)) = ptr92;
													if ((byte*)ptr35 + 65535 >= ptr18 && LZ4_read32.Invoke(ptr35) == LZ4_read32.Invoke(ptr18))
													{
														void* ptr94 = ptr27;
														ptr27 = (byte*)ptr94 + 1;
														ptr46 = ptr94;
														*(sbyte*)ptr46 = 0;
														continue;
													}
												}
												else
												{
													void* ptr95 = ptr18;
													int num158 = num22;
													void* memPtr9 = ptr95;
													int num163;
													if (num158 != 3)
													{
														long num159 = LZ4_read_ARCH.Invoke(memPtr9);
														int num160 = num158;
														long num161 = num159;
														int num162 = InstructionHelper.Select(num160 == 3, 13, 12);
														num163 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num161 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num162)) : ((num161 << 24) * 889523592379L >>> (int)(uint)(64 - num162)));
													}
													else
													{
														int num164 = LZ4_read32.Invoke(memPtr9);
														int num165 = num158;
														int num166 = num164;
														num163 = ((num165 != 3) ? (num166 * -1640531535 >>> 20) : (num166 * -1640531535 >>> 19));
													}
													int num167 = num163;
													int num168 = (int)((long)ptr18 - (long)ptr19);
													void* ptr96 = ptr17;
													int num169 = num167;
													int num170 = num22;
													void* ptr97 = ptr96;
													int num171 = num169;
													int num172 = num170 switch
													{
														2 => ((int*)ptr97)[(uint)num171], 
														3 => (ushort)((short*)ptr97)[(uint)num171], 
														_ => 0, 
													};
													switch (num21)
													{
													case 3:
														if ((uint)num172 < (uint)currentOffset)
														{
															int num173 = num167;
															int num174 = 2;
															void* ptr98 = dictCtx;
															int num175 = num173;
															num172 = num174 switch
															{
																2 => ((int*)ptr98)[(uint)num175], 
																3 => (ushort)((short*)ptr98)[(uint)num175], 
																_ => 0, 
															};
															ptr35 = (byte*)ptr26 + (uint)num172;
															ptr29 = ptr20;
															num172 += num27;
														}
														else
														{
															ptr35 = (byte*)ptr19 + (uint)num172;
															ptr29 = ptr16;
														}
														break;
													case 2:
														if ((uint)num172 < (uint)currentOffset)
														{
															ptr35 = (byte*)ptr26 + (uint)num172;
															ptr29 = ptr20;
														}
														else
														{
															ptr35 = (byte*)ptr19 + (uint)num172;
															ptr29 = ptr16;
														}
														break;
													default:
														ptr35 = (byte*)ptr19 + (uint)num172;
														break;
													}
													void* ptr99 = ptr17;
													int num176 = num167;
													int num177 = num168;
													int num178 = num22;
													void* ptr100 = ptr99;
													int num179 = num176;
													int num180 = num177;
													switch (num178)
													{
													case 2:
														((int*)ptr100)[(uint)num179] = num180;
														break;
													case 3:
														((short*)ptr100)[(uint)num179] = (short)num180;
														break;
													}
													if ((num20 != 1 || (uint)num172 >= (uint)num29) && (num22 == 3 || (uint)(num172 + 65535) >= (uint)num168) && LZ4_read32.Invoke(ptr35) == LZ4_read32.Invoke(ptr18))
													{
														void* ptr101 = ptr27;
														ptr27 = (byte*)ptr101 + 1;
														ptr46 = ptr101;
														*(sbyte*)ptr46 = 0;
														if (num28 != 0)
														{
															num30 = num168 - num172;
														}
														continue;
													}
												}
												goto IL_4bf0;
											}
											goto IL_4067;
											IL_4bf0:
											sbyte* ptr102 = (sbyte*)ptr18 + 1;
											ptr18 = ptr102;
											int num181 = num22;
											void* memPtr10 = ptr102;
											int num186;
											if (num181 != 3)
											{
												long num182 = LZ4_read_ARCH.Invoke(memPtr10);
												int num183 = num181;
												long num184 = num182;
												int num185 = InstructionHelper.Select(num183 == 3, 13, 12);
												num186 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num184 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num185)) : ((num184 << 24) * 889523592379L >>> (int)(uint)(64 - num185)));
											}
											else
											{
												int num187 = LZ4_read32.Invoke(memPtr10);
												int num188 = num181;
												int num189 = num187;
												num186 = ((num188 != 3) ? (num189 * -1640531535 >>> 20) : (num189 * -1640531535 >>> 19));
											}
											num56 = num186;
											continue;
											IL_3281:
											if (num28 != 0)
											{
												num30 = num72 - num76;
											}
											goto IL_32a7;
											continue;
											end_IL_2b61:
											break;
										}
									}
									long num190 = (long)ptr23 - (long)ptr22;
									if (num23 != 0 && (byte*)ptr27 + num190 + 1 + (ulong)(num190 + 255L - 15L) / 255uL > ptr28)
									{
										if (num23 != 2)
										{
											num31 = 0;
											goto IL_4f69;
										}
										num190 = (long)ptr28 - (long)ptr27 - 1L;
										num190 -= (long)((ulong)(num190 + 256L - 15L) / 256uL);
									}
									if ((ulong)num190 >= 15uL)
									{
										long num191 = num190 - 15L;
										void* ptr103 = ptr27;
										ptr27 = (byte*)ptr103 + 1;
										*(sbyte*)ptr103 = -16;
										while ((ulong)num191 >= 255uL)
										{
											void* ptr104 = ptr27;
											ptr27 = (byte*)ptr104 + 1;
											*(sbyte*)ptr104 = -1;
											num191 -= 255L;
										}
										sbyte b3 = (sbyte)num191;
										void* ptr105 = ptr27;
										ptr27 = (byte*)ptr105 + 1;
										*(sbyte*)ptr105 = b3;
									}
									else
									{
										sbyte b4 = (sbyte)(num190 << 4);
										void* ptr106 = ptr27;
										ptr27 = (byte*)ptr106 + 1;
										*(sbyte*)ptr106 = b4;
									}
									llvm_memcpy_p0_p0_i64.Invoke(ptr27, ptr22, num190, isVolatile: false);
									ptr18 = (byte*)ptr22 + num190;
									ptr27 = (byte*)ptr27 + num190;
									if (num23 == 2)
									{
										*(int*)ptr14 = (int)((long)ptr18 - (long)ptr16);
									}
									num31 = (int)((long)ptr27 - (long)ptr15);
								}
								goto IL_4f69;
							}
							if (num10 != 0 && num11 <= 0)
							{
								result = 0;
							}
							else
							{
								*(sbyte*)ptr7 = 0;
								if (num10 == 2)
								{
									*(int*)ptr6 = 0;
								}
								result = 1;
							}
						}
						goto IL_4f73;
					}
					int num192 = num;
					int num193 = srcSize;
					void* ptr107 = dst;
					void* ptr108 = src;
					void* ptr109 = state;
					int num194 = num192;
					int num195 = 0;
					int num196 = 0;
					int num197 = 3;
					int num198 = 0;
					int num199 = 0;
					void* ptr110 = null;
					int num200 = num193;
					void* ptr111 = ptr107;
					void* ptr112 = ptr108;
					void* ptr113 = ptr109;
					if ((uint)num200 > 2113929216u)
					{
						result2 = 0;
					}
					else
					{
						if (num200 != 0)
						{
							int num201 = num195;
							int num202 = num196;
							int num203 = num197;
							int num204 = num198;
							int num205 = num199;
							void* ptr114 = ptr110;
							int num206 = num200;
							void* ptr115 = ptr111;
							void* ptr116 = ptr112;
							void* ptr117 = ptr113;
							int num207 = num194;
							int num208 = num201;
							int num209 = num202;
							int num210 = num203;
							int num211 = num204;
							int num212 = num205;
							void* ptr118 = ptr114;
							int num213 = num206;
							void* ptr119 = ptr115;
							void* ptr120 = ptr116;
							void* ptr121 = ptr117;
							void* ptr122 = ptr120;
							int currentOffset2 = ((LZ4_stream_t_internal*)ptr121)->currentOffset;
							void* ptr123 = (byte*)ptr120 + (0L - (long)(uint)currentOffset2);
							void* dictCtx2 = ((LZ4_stream_t_internal*)ptr121)->dictCtx;
							void* ptr124 = ((num209 != 3) ? ((LZ4_stream_t_internal*)ptr121)->dictionary : ((LZ4_stream_t_internal*)dictCtx2)->dictionary);
							int num214 = ((num209 != 3) ? ((LZ4_stream_t_internal*)ptr121)->dictSize : ((LZ4_stream_t_internal*)dictCtx2)->dictSize);
							int num215 = ((num209 == 3) ? (currentOffset2 - ((LZ4_stream_t_internal*)dictCtx2)->currentOffset) : 0);
							int num216 = ((num209 != 2) ? ((num209 == 3) ? 1 : 0) : (-1));
							int num217 = currentOffset2 - num214;
							void* ptr125 = ((ptr124 == null) ? ptr124 : ((byte*)ptr124 + (uint)num214));
							void* ptr126 = ptr120;
							void* ptr127 = (byte*)ptr122 + num213;
							void* ptr128 = (byte*)ptr127 + -12 + 1;
							void* ptr129 = (byte*)ptr127 + -5;
							void* ptr130 = ((ptr124 != null) ? ((num209 != 3) ? ((byte*)ptr124 + (uint)num214 + (0L - (long)(uint)currentOffset2)) : ((byte*)ptr124 + (uint)num214 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx2)->currentOffset))) : null);
							void* ptr131 = ptr119;
							void* ptr132 = (byte*)ptr131 + num212;
							int num218 = 0;
							if (num210 != 3)
							{
							}
							if (num210 != 1)
							{
							}
							if (num211 == 2 && num212 < 1)
							{
								num219 = 0;
							}
							else
							{
								void* ptr133 = (byte*)ptr120 + (0L - (long)(uint)((num209 == 1) ? num214 : 0));
								if (num209 == 3)
								{
									((LZ4_stream_t_internal*)ptr121)->dictCtx = null;
									((LZ4_stream_t_internal*)ptr121)->dictSize = num213;
								}
								else
								{
									((LZ4_stream_t_internal*)ptr121)->dictSize += num213;
								}
								((LZ4_stream_t_internal*)ptr121)->currentOffset += num213;
								((LZ4_stream_t_internal*)ptr121)->tableType = num210;
								if (num213 >= 13)
								{
									void* ptr134 = ptr122;
									int num220 = num210;
									void* memPtr11 = ptr134;
									int num225;
									if (num220 != 3)
									{
										long num221 = LZ4_read_ARCH.Invoke(memPtr11);
										int num222 = num220;
										long num223 = num221;
										int num224 = InstructionHelper.Select(num222 == 3, 13, 12);
										num225 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num223 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num224)) : ((num223 << 24) * 889523592379L >>> (int)(uint)(64 - num224)));
									}
									else
									{
										int num226 = LZ4_read32.Invoke(memPtr11);
										int num227 = num220;
										int num228 = num226;
										num225 = ((num227 != 3) ? (num228 * -1640531535 >>> 20) : (num228 * -1640531535 >>> 19));
									}
									int num229 = num225;
									if (num210 == 1)
									{
										*(void**)((byte*)ptr121 + (nint)(uint)num229 * (nint)sizeof(void*)) = ptr122;
									}
									else
									{
										void* ptr135 = ptr121;
										int num230 = num229;
										int num231 = currentOffset2;
										int num232 = num210;
										void* ptr136 = ptr135;
										int num233 = num230;
										int num234 = num231;
										switch (num232)
										{
										case 2:
											((int*)ptr136)[(uint)num233] = num234;
											break;
										case 3:
											((short*)ptr136)[(uint)num233] = (short)num234;
											break;
										}
									}
									ptr122 = (byte*)ptr122 + 1;
									void* ptr137 = ptr122;
									int num235 = num210;
									void* memPtr12 = ptr137;
									int num240;
									if (num235 != 3)
									{
										long num236 = LZ4_read_ARCH.Invoke(memPtr12);
										int num237 = num235;
										long num238 = num236;
										int num239 = InstructionHelper.Select(num237 == 3, 13, 12);
										num240 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num238 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num239)) : ((num238 << 24) * 889523592379L >>> (int)(uint)(64 - num239)));
									}
									else
									{
										int num241 = LZ4_read32.Invoke(memPtr12);
										int num242 = num235;
										int num243 = num241;
										num240 = ((num242 != 3) ? (num243 * -1640531535 >>> 20) : (num243 * -1640531535 >>> 19));
									}
									int num244 = num240;
									while (true)
									{
										void* ptr139;
										if (num210 == 1)
										{
											void* ptr138 = ptr122;
											int num245 = 1;
											int num246 = num207 << 6;
											while (true)
											{
												int num247 = num244;
												ptr122 = ptr138;
												ptr138 = (byte*)ptr138 + num245;
												num245 = checked(num246++) >> 6;
												if (ptr138 > ptr128)
												{
													break;
												}
												ptr139 = LZ4_getPositionOnHash.Invoke(num247, ptr121, num210);
												void* ptr140 = ptr138;
												int num248 = num210;
												void* memPtr13 = ptr140;
												int num253;
												if (num248 != 3)
												{
													long num249 = LZ4_read_ARCH.Invoke(memPtr13);
													int num250 = num248;
													long num251 = num249;
													int num252 = InstructionHelper.Select(num250 == 3, 13, 12);
													num253 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num251 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num252)) : ((num251 << 24) * 889523592379L >>> (int)(uint)(64 - num252)));
												}
												else
												{
													int num254 = LZ4_read32.Invoke(memPtr13);
													int num255 = num248;
													int num256 = num254;
													num253 = ((num255 != 3) ? (num256 * -1640531535 >>> 20) : (num256 * -1640531535 >>> 19));
												}
												num244 = num253;
												*(void**)((byte*)ptr121 + (nint)(uint)num247 * (nint)sizeof(void*)) = ptr122;
												if (((byte*)ptr139 + 65535 >= ptr122) ? (LZ4_read32.Invoke(ptr139) != LZ4_read32.Invoke(ptr122)) : true)
												{
													continue;
												}
												goto IL_5ea4;
											}
											break;
										}
										void* ptr141 = ptr122;
										int num257 = 1;
										int num258 = num207 << 6;
										int num260;
										int num264;
										while (true)
										{
											int num259 = num244;
											num260 = (int)((long)ptr141 - (long)ptr123);
											void* ptr142 = ptr121;
											int num261 = num259;
											int num262 = num210;
											void* ptr143 = ptr142;
											int num263 = num261;
											num264 = num262 switch
											{
												2 => ((int*)ptr143)[(uint)num263], 
												3 => (ushort)((short*)ptr143)[(uint)num263], 
												_ => 0, 
											};
											ptr122 = ptr141;
											ptr141 = (byte*)ptr141 + num257;
											num257 = checked(num258++) >> 6;
											if (ptr141 > ptr128)
											{
												break;
											}
											switch (num209)
											{
											case 3:
												if ((uint)num264 < (uint)currentOffset2)
												{
													int num265 = num259;
													int num266 = 2;
													void* ptr144 = dictCtx2;
													int num267 = num265;
													num264 = num266 switch
													{
														2 => ((int*)ptr144)[(uint)num267], 
														3 => (ushort)((short*)ptr144)[(uint)num267], 
														_ => 0, 
													};
													ptr139 = (byte*)ptr130 + (uint)num264;
													num264 += num215;
													ptr133 = ptr124;
												}
												else
												{
													ptr139 = (byte*)ptr123 + (uint)num264;
													ptr133 = ptr120;
												}
												break;
											case 2:
												if ((uint)num264 < (uint)currentOffset2)
												{
													ptr139 = (byte*)ptr130 + (uint)num264;
													ptr133 = ptr124;
												}
												else
												{
													ptr139 = (byte*)ptr123 + (uint)num264;
													ptr133 = ptr120;
												}
												break;
											default:
												ptr139 = (byte*)ptr123 + (uint)num264;
												break;
											}
											void* ptr145 = ptr141;
											int num268 = num210;
											void* memPtr14 = ptr145;
											int num273;
											if (num268 != 3)
											{
												long num269 = LZ4_read_ARCH.Invoke(memPtr14);
												int num270 = num268;
												long num271 = num269;
												int num272 = InstructionHelper.Select(num270 == 3, 13, 12);
												num273 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num271 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num272)) : ((num271 << 24) * 889523592379L >>> (int)(uint)(64 - num272)));
											}
											else
											{
												int num274 = LZ4_read32.Invoke(memPtr14);
												int num275 = num268;
												int num276 = num274;
												num273 = ((num275 != 3) ? (num276 * -1640531535 >>> 20) : (num276 * -1640531535 >>> 19));
											}
											num244 = num273;
											void* ptr146 = ptr121;
											int num277 = num259;
											int num278 = num260;
											int num279 = num210;
											void* ptr147 = ptr146;
											int num280 = num277;
											int num281 = num278;
											switch (num279)
											{
											case 2:
												((int*)ptr147)[(uint)num280] = num281;
												break;
											case 3:
												((short*)ptr147)[(uint)num280] = (short)num281;
												break;
											}
											if ((num208 == 1 && (uint)num264 < (uint)num217) || (num210 != 3 && (uint)(num264 + 65535) < (uint)num260) || LZ4_read32.Invoke(ptr139) != LZ4_read32.Invoke(ptr122))
											{
												continue;
											}
											goto IL_5e7e;
										}
										break;
										IL_5ea4:
										void* ptr148 = ptr122;
										if (ptr139 > ptr133 && (byte)((sbyte*)ptr122)[-1] == (byte)((sbyte*)ptr139)[-1])
										{
											do
											{
												ptr122 = (byte*)ptr122 + -1;
												ptr139 = (byte*)ptr139 + -1;
											}
											while (ptr122 > ptr126 && ptr139 > ptr133 && (byte)((sbyte*)ptr122)[-1] == (byte)((sbyte*)ptr139)[-1]);
										}
										int num282 = (int)((long)ptr122 - (long)ptr126);
										void* ptr149 = ptr131;
										ptr131 = (byte*)ptr149 + 1;
										void* ptr150 = ptr149;
										if (num211 == 1 && (byte*)ptr131 + (uint)num282 + 8 + (uint)num282 / 255u > ptr132)
										{
											goto IL_5fbe;
										}
										if (num211 == 2 && (byte*)ptr131 + (uint)(num282 + 240) / 255u + (uint)num282 + 2 + 1 + 12 + -4 > ptr132)
										{
											ptr131 = (byte*)ptr131 + -1;
											break;
										}
										if ((uint)num282 >= 15u)
										{
											int num283 = num282 - 15;
											*(sbyte*)ptr150 = -16;
											while ((uint)num283 >= 255u)
											{
												void* ptr151 = ptr131;
												ptr131 = (byte*)ptr151 + 1;
												*(sbyte*)ptr151 = -1;
												num283 -= 255;
											}
											sbyte b5 = (sbyte)num283;
											void* ptr152 = ptr131;
											ptr131 = (byte*)ptr152 + 1;
											*(sbyte*)ptr152 = b5;
										}
										else
										{
											*(sbyte*)ptr150 = (sbyte)(num282 << 4);
										}
										byte* num284 = (byte*)ptr131 + (uint)num282;
										void* ptr153 = ptr126;
										void* ptr154 = ptr131;
										void* ptr155 = num284;
										void* ptr156 = ptr153;
										void* ptr157 = ptr154;
										void* ptr158 = ptr156;
										void* ptr159 = ptr155;
										do
										{
											llvm_memcpy_p0_p0_i64.Invoke(ptr157, ptr158, 8L, isVolatile: false);
											ptr157 = (byte*)ptr157 + 8;
											ptr158 = (byte*)ptr158 + 8;
										}
										while (ptr157 < ptr159);
										ptr131 = (byte*)ptr131 + (uint)num282;
										while (true)
										{
											if (num211 == 2 && (byte*)ptr131 + 2 + 1 + 12 + -4 > ptr132)
											{
												ptr131 = ptr150;
												goto end_IL_575e;
											}
											if (num216 != 0)
											{
												LZ4_writeLE16.Invoke(ptr131, (short)num218);
												ptr131 = (byte*)ptr131 + 2;
											}
											else
											{
												LZ4_writeLE16.Invoke(ptr131, (short)((long)ptr122 - (long)ptr139));
												ptr131 = (byte*)ptr131 + 2;
											}
											void* ptr160;
											int num286;
											if ((num209 == 2 || num209 == 3) && ptr133 == ptr124)
											{
												ptr160 = (byte*)ptr122 + ((long)ptr125 - (long)ptr139);
												if (ptr160 > ptr129)
												{
													ptr160 = ptr129;
												}
												void* intPtr2 = ptr160;
												sbyte* ptr161 = (sbyte*)ptr139 + 4;
												sbyte* ptr162 = (sbyte*)ptr122 + 4;
												void* ptr163 = intPtr2;
												void* ptr164 = ptr161;
												void* ptr165 = ptr162;
												void* ptr166 = ptr165;
												if (ptr165 < (byte*)ptr163 + -7)
												{
													long num285 = LZ4_read_ARCH.Invoke(ptr164) ^ LZ4_read_ARCH.Invoke(ptr165);
													if (num285 != 0L)
													{
														num286 = LZ4_NbCommonBytes.Invoke(num285);
														goto IL_648a;
													}
													ptr165 = (byte*)ptr165 + 8;
													ptr164 = (byte*)ptr164 + 8;
												}
												while (true)
												{
													if (ptr165 < (byte*)ptr163 + -7)
													{
														long num287 = LZ4_read_ARCH.Invoke(ptr164) ^ LZ4_read_ARCH.Invoke(ptr165);
														if (num287 == 0L)
														{
															ptr165 = (byte*)ptr165 + 8;
															ptr164 = (byte*)ptr164 + 8;
															continue;
														}
														num286 = (int)((long)((byte*)ptr165 + (uint)LZ4_NbCommonBytes.Invoke(num287)) - (long)ptr166);
														break;
													}
													if (ptr165 < (byte*)ptr163 + -3 && LZ4_read32.Invoke(ptr164) == LZ4_read32.Invoke(ptr165))
													{
														ptr165 = (byte*)ptr165 + 4;
														ptr164 = (byte*)ptr164 + 4;
													}
													if (ptr165 < (byte*)ptr163 + -1 && (ushort)LZ4_read16.Invoke(ptr164) == (ushort)LZ4_read16.Invoke(ptr165))
													{
														ptr165 = (byte*)ptr165 + 2;
														ptr164 = (byte*)ptr164 + 2;
													}
													if (ptr165 < ptr163 && (byte)(*(sbyte*)ptr164) == (byte)(*(sbyte*)ptr165))
													{
														ptr165 = (byte*)ptr165 + 1;
													}
													num286 = (int)((long)ptr165 - (long)ptr166);
													break;
												}
												goto IL_648a;
											}
											sbyte* ptr167 = (sbyte*)ptr139 + 4;
											sbyte* ptr168 = (sbyte*)ptr122 + 4;
											void* ptr169 = ptr129;
											void* ptr170 = ptr167;
											void* ptr171 = ptr168;
											void* ptr172 = ptr171;
											int num289;
											if (ptr171 < (byte*)ptr169 + -7)
											{
												long num288 = LZ4_read_ARCH.Invoke(ptr170) ^ LZ4_read_ARCH.Invoke(ptr171);
												if (num288 != 0L)
												{
													num289 = LZ4_NbCommonBytes.Invoke(num288);
													goto IL_6955;
												}
												ptr171 = (byte*)ptr171 + 8;
												ptr170 = (byte*)ptr170 + 8;
											}
											while (true)
											{
												if (ptr171 < (byte*)ptr169 + -7)
												{
													long num290 = LZ4_read_ARCH.Invoke(ptr170) ^ LZ4_read_ARCH.Invoke(ptr171);
													if (num290 == 0L)
													{
														ptr171 = (byte*)ptr171 + 8;
														ptr170 = (byte*)ptr170 + 8;
														continue;
													}
													num289 = (int)((long)((byte*)ptr171 + (uint)LZ4_NbCommonBytes.Invoke(num290)) - (long)ptr172);
													break;
												}
												if (ptr171 < (byte*)ptr169 + -3 && LZ4_read32.Invoke(ptr170) == LZ4_read32.Invoke(ptr171))
												{
													ptr171 = (byte*)ptr171 + 4;
													ptr170 = (byte*)ptr170 + 4;
												}
												if (ptr171 < (byte*)ptr169 + -1 && (ushort)LZ4_read16.Invoke(ptr170) == (ushort)LZ4_read16.Invoke(ptr171))
												{
													ptr171 = (byte*)ptr171 + 2;
													ptr170 = (byte*)ptr170 + 2;
												}
												if (ptr171 < ptr169 && (byte)(*(sbyte*)ptr170) == (byte)(*(sbyte*)ptr171))
												{
													ptr171 = (byte*)ptr171 + 1;
												}
												num289 = (int)((long)ptr171 - (long)ptr172);
												break;
											}
											goto IL_6955;
											IL_6955:
											int num291 = num289;
											ptr122 = (byte*)ptr122 + ((long)(uint)num291 + 4L);
											goto IL_6981;
											IL_648a:
											num291 = num286;
											ptr122 = (byte*)ptr122 + ((long)(uint)num291 + 4L);
											if (ptr122 != ptr160)
											{
												goto IL_6981;
											}
											void* ptr173 = ptr120;
											void* ptr174 = ptr160;
											void* ptr175 = ptr129;
											void* ptr176 = ptr173;
											void* ptr177 = ptr174;
											void* ptr178 = ptr177;
											int num293;
											if (ptr177 < (byte*)ptr175 + -7)
											{
												long num292 = LZ4_read_ARCH.Invoke(ptr176) ^ LZ4_read_ARCH.Invoke(ptr177);
												if (num292 != 0L)
												{
													num293 = LZ4_NbCommonBytes.Invoke(num292);
													goto IL_66e8;
												}
												ptr177 = (byte*)ptr177 + 8;
												ptr176 = (byte*)ptr176 + 8;
											}
											while (true)
											{
												if (ptr177 < (byte*)ptr175 + -7)
												{
													long num294 = LZ4_read_ARCH.Invoke(ptr176) ^ LZ4_read_ARCH.Invoke(ptr177);
													if (num294 == 0L)
													{
														ptr177 = (byte*)ptr177 + 8;
														ptr176 = (byte*)ptr176 + 8;
														continue;
													}
													num293 = (int)((long)((byte*)ptr177 + (uint)LZ4_NbCommonBytes.Invoke(num294)) - (long)ptr178);
													break;
												}
												if (ptr177 < (byte*)ptr175 + -3 && LZ4_read32.Invoke(ptr176) == LZ4_read32.Invoke(ptr177))
												{
													ptr177 = (byte*)ptr177 + 4;
													ptr176 = (byte*)ptr176 + 4;
												}
												if (ptr177 < (byte*)ptr175 + -1 && (ushort)LZ4_read16.Invoke(ptr176) == (ushort)LZ4_read16.Invoke(ptr177))
												{
													ptr177 = (byte*)ptr177 + 2;
													ptr176 = (byte*)ptr176 + 2;
												}
												if (ptr177 < ptr175 && (byte)(*(sbyte*)ptr176) == (byte)(*(sbyte*)ptr177))
												{
													ptr177 = (byte*)ptr177 + 1;
												}
												num293 = (int)((long)ptr177 - (long)ptr178);
												break;
											}
											goto IL_66e8;
											IL_66e8:
											int num295 = num293;
											num291 += num295;
											ptr122 = (byte*)ptr122 + (uint)num295;
											goto IL_6981;
											IL_6981:
											if (num211 != 0 && (byte*)ptr131 + 6 + (uint)(num291 + 240) / 255u > ptr132)
											{
												if (num211 != 2)
												{
													break;
												}
												int num296 = 14 + ((int)((long)ptr132 - (long)ptr131) - 1 - 5) * 255;
												ptr122 = (byte*)ptr122 + (0L - (long)(uint)(num291 - num296));
												num291 = num296;
												if (ptr122 <= ptr148)
												{
													for (void* ptr179 = ptr122; ptr179 <= ptr148; ptr179 = (byte*)ptr179 + 1)
													{
														void* ptr180 = ptr179;
														int num297 = num210;
														void* memPtr15 = ptr180;
														int num302;
														if (num297 != 3)
														{
															long num298 = LZ4_read_ARCH.Invoke(memPtr15);
															int num299 = num297;
															long num300 = num298;
															int num301 = InstructionHelper.Select(num299 == 3, 13, 12);
															num302 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num300 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num301)) : ((num300 << 24) * 889523592379L >>> (int)(uint)(64 - num301)));
														}
														else
														{
															int num303 = LZ4_read32.Invoke(memPtr15);
															int num304 = num297;
															int num305 = num303;
															num302 = ((num304 != 3) ? (num305 * -1640531535 >>> 20) : (num305 * -1640531535 >>> 19));
														}
														int num306 = num302;
														void* ptr181 = ptr121;
														int num307 = num306;
														int num308 = num210;
														void* ptr182 = ptr181;
														int num309 = num307;
														switch (num308)
														{
														case 1:
															*(IntPtr*)((byte*)ptr182 + (nint)(uint)num309 * (nint)sizeof(void*)) = (nint)0;
															break;
														case 2:
															((int*)ptr182)[(uint)num309] = 0;
															break;
														case 3:
															((short*)ptr182)[(uint)num309] = 0;
															break;
														}
													}
												}
											}
											if ((uint)num291 >= 15u)
											{
												void* ptr183 = ptr150;
												*(sbyte*)ptr183 = (sbyte)((byte)(*(sbyte*)ptr183) + 15);
												num291 -= 15;
												LZ4_write32.Invoke(ptr131, -1);
												while ((uint)num291 >= 1020u)
												{
													ptr131 = (byte*)ptr131 + 4;
													LZ4_write32.Invoke(ptr131, -1);
													num291 -= 1020;
												}
												ptr131 = (byte*)ptr131 + (uint)num291 / 255u;
												sbyte b6 = (sbyte)((uint)num291 % 255u);
												void* ptr184 = ptr131;
												ptr131 = (byte*)ptr184 + 1;
												*(sbyte*)ptr184 = b6;
											}
											else
											{
												int num310 = (byte)(sbyte)num291;
												void* ptr185 = ptr150;
												*(sbyte*)ptr185 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr185)) + num310);
											}
											ptr126 = ptr122;
											if (ptr122 >= ptr128)
											{
												goto end_IL_575e;
											}
											sbyte* ptr186 = (sbyte*)ptr122 + -2;
											int num311 = num210;
											void* memPtr16 = ptr186;
											int num316;
											if (num311 != 3)
											{
												long num312 = LZ4_read_ARCH.Invoke(memPtr16);
												int num313 = num311;
												long num314 = num312;
												int num315 = InstructionHelper.Select(num313 == 3, 13, 12);
												num316 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num314 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num315)) : ((num314 << 24) * 889523592379L >>> (int)(uint)(64 - num315)));
											}
											else
											{
												int num317 = LZ4_read32.Invoke(memPtr16);
												int num318 = num311;
												int num319 = num317;
												num316 = ((num318 != 3) ? (num319 * -1640531535 >>> 20) : (num319 * -1640531535 >>> 19));
											}
											int num320 = num316;
											if (num210 == 1)
											{
												*(byte**)((byte*)ptr121 + (nint)(uint)num320 * (nint)sizeof(void*)) = (byte*)ptr122 + -2;
											}
											else
											{
												int num321 = (int)((long)((byte*)ptr122 + -2) - (long)ptr123);
												void* ptr187 = ptr121;
												int num322 = num320;
												int num323 = num321;
												int num324 = num210;
												void* ptr188 = ptr187;
												int num325 = num322;
												int num326 = num323;
												switch (num324)
												{
												case 2:
													((int*)ptr188)[(uint)num325] = num326;
													break;
												case 3:
													((short*)ptr188)[(uint)num325] = (short)num326;
													break;
												}
											}
											if (num210 == 1)
											{
												void* ptr189 = ptr121;
												void* ptr190 = ptr122;
												int num327 = num210;
												void* tableBase2 = ptr189;
												void* ptr191 = ptr190;
												void* ptr192 = ptr191;
												int num328 = num327;
												void* memPtr17 = ptr192;
												int h2;
												if (num328 != 3)
												{
													long num329 = LZ4_read_ARCH.Invoke(memPtr17);
													int num330 = num328;
													long num331 = num329;
													int num332 = InstructionHelper.Select(num330 == 3, 13, 12);
													h2 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num331 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num332)) : ((num331 << 24) * 889523592379L >>> (int)(uint)(64 - num332)));
												}
												else
												{
													int num333 = LZ4_read32.Invoke(memPtr17);
													int num334 = num328;
													int num335 = num333;
													h2 = ((num334 != 3) ? (num335 * -1640531535 >>> 20) : (num335 * -1640531535 >>> 19));
												}
												ptr139 = LZ4_getPositionOnHash.Invoke(h2, tableBase2, num327);
												void* ptr193 = ptr121;
												void* ptr194 = ptr122;
												int num336 = num210;
												void* ptr195 = ptr193;
												void* ptr196 = ptr194;
												void* ptr197 = ptr196;
												int num337 = num336;
												void* memPtr18 = ptr197;
												int num342;
												if (num337 != 3)
												{
													long num338 = LZ4_read_ARCH.Invoke(memPtr18);
													int num339 = num337;
													long num340 = num338;
													int num341 = InstructionHelper.Select(num339 == 3, 13, 12);
													num342 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num340 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num341)) : ((num340 << 24) * 889523592379L >>> (int)(uint)(64 - num341)));
												}
												else
												{
													int num343 = LZ4_read32.Invoke(memPtr18);
													int num344 = num337;
													int num345 = num343;
													num342 = ((num344 != 3) ? (num345 * -1640531535 >>> 20) : (num345 * -1640531535 >>> 19));
												}
												*(void**)((byte*)ptr195 + (nint)(uint)num342 * (nint)sizeof(void*)) = ptr196;
												if ((byte*)ptr139 + 65535 >= ptr122 && LZ4_read32.Invoke(ptr139) == LZ4_read32.Invoke(ptr122))
												{
													void* ptr198 = ptr131;
													ptr131 = (byte*)ptr198 + 1;
													ptr150 = ptr198;
													*(sbyte*)ptr150 = 0;
													continue;
												}
											}
											else
											{
												void* ptr199 = ptr122;
												int num346 = num210;
												void* memPtr19 = ptr199;
												int num351;
												if (num346 != 3)
												{
													long num347 = LZ4_read_ARCH.Invoke(memPtr19);
													int num348 = num346;
													long num349 = num347;
													int num350 = InstructionHelper.Select(num348 == 3, 13, 12);
													num351 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num349 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num350)) : ((num349 << 24) * 889523592379L >>> (int)(uint)(64 - num350)));
												}
												else
												{
													int num352 = LZ4_read32.Invoke(memPtr19);
													int num353 = num346;
													int num354 = num352;
													num351 = ((num353 != 3) ? (num354 * -1640531535 >>> 20) : (num354 * -1640531535 >>> 19));
												}
												int num355 = num351;
												int num356 = (int)((long)ptr122 - (long)ptr123);
												void* ptr200 = ptr121;
												int num357 = num355;
												int num358 = num210;
												void* ptr201 = ptr200;
												int num359 = num357;
												int num360 = num358 switch
												{
													2 => ((int*)ptr201)[(uint)num359], 
													3 => (ushort)((short*)ptr201)[(uint)num359], 
													_ => 0, 
												};
												switch (num209)
												{
												case 3:
													if ((uint)num360 < (uint)currentOffset2)
													{
														int num361 = num355;
														int num362 = 2;
														void* ptr202 = dictCtx2;
														int num363 = num361;
														num360 = num362 switch
														{
															2 => ((int*)ptr202)[(uint)num363], 
															3 => (ushort)((short*)ptr202)[(uint)num363], 
															_ => 0, 
														};
														ptr139 = (byte*)ptr130 + (uint)num360;
														ptr133 = ptr124;
														num360 += num215;
													}
													else
													{
														ptr139 = (byte*)ptr123 + (uint)num360;
														ptr133 = ptr120;
													}
													break;
												case 2:
													if ((uint)num360 < (uint)currentOffset2)
													{
														ptr139 = (byte*)ptr130 + (uint)num360;
														ptr133 = ptr124;
													}
													else
													{
														ptr139 = (byte*)ptr123 + (uint)num360;
														ptr133 = ptr120;
													}
													break;
												default:
													ptr139 = (byte*)ptr123 + (uint)num360;
													break;
												}
												void* ptr203 = ptr121;
												int num364 = num355;
												int num365 = num356;
												int num366 = num210;
												void* ptr204 = ptr203;
												int num367 = num364;
												int num368 = num365;
												switch (num366)
												{
												case 2:
													((int*)ptr204)[(uint)num367] = num368;
													break;
												case 3:
													((short*)ptr204)[(uint)num367] = (short)num368;
													break;
												}
												if ((num208 != 1 || (uint)num360 >= (uint)num217) && (num210 == 3 || (uint)(num360 + 65535) >= (uint)num356) && LZ4_read32.Invoke(ptr139) == LZ4_read32.Invoke(ptr122))
												{
													void* ptr205 = ptr131;
													ptr131 = (byte*)ptr205 + 1;
													ptr150 = ptr205;
													*(sbyte*)ptr150 = 0;
													if (num216 != 0)
													{
														num218 = num356 - num360;
													}
													continue;
												}
											}
											goto IL_77ed;
										}
										goto IL_6c64;
										IL_77ed:
										sbyte* ptr206 = (sbyte*)ptr122 + 1;
										ptr122 = ptr206;
										int num369 = num210;
										void* memPtr20 = ptr206;
										int num374;
										if (num369 != 3)
										{
											long num370 = LZ4_read_ARCH.Invoke(memPtr20);
											int num371 = num369;
											long num372 = num370;
											int num373 = InstructionHelper.Select(num371 == 3, 13, 12);
											num374 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num372 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num373)) : ((num372 << 24) * 889523592379L >>> (int)(uint)(64 - num373)));
										}
										else
										{
											int num375 = LZ4_read32.Invoke(memPtr20);
											int num376 = num369;
											int num377 = num375;
											num374 = ((num376 != 3) ? (num377 * -1640531535 >>> 20) : (num377 * -1640531535 >>> 19));
										}
										num244 = num374;
										continue;
										IL_5e7e:
										if (num216 != 0)
										{
											num218 = num260 - num264;
										}
										goto IL_5ea4;
										continue;
										end_IL_575e:
										break;
									}
								}
								long num378 = (long)ptr127 - (long)ptr126;
								if (num211 != 0 && (byte*)ptr131 + num378 + 1 + (ulong)(num378 + 255L - 15L) / 255uL > ptr132)
								{
									if (num211 != 2)
									{
										num219 = 0;
										goto IL_7b66;
									}
									num378 = (long)ptr132 - (long)ptr131 - 1L;
									num378 -= (long)((ulong)(num378 + 256L - 15L) / 256uL);
								}
								if ((ulong)num378 >= 15uL)
								{
									long num379 = num378 - 15L;
									void* ptr207 = ptr131;
									ptr131 = (byte*)ptr207 + 1;
									*(sbyte*)ptr207 = -16;
									while ((ulong)num379 >= 255uL)
									{
										void* ptr208 = ptr131;
										ptr131 = (byte*)ptr208 + 1;
										*(sbyte*)ptr208 = -1;
										num379 -= 255L;
									}
									sbyte b7 = (sbyte)num379;
									void* ptr209 = ptr131;
									ptr131 = (byte*)ptr209 + 1;
									*(sbyte*)ptr209 = b7;
								}
								else
								{
									sbyte b8 = (sbyte)(num378 << 4);
									void* ptr210 = ptr131;
									ptr131 = (byte*)ptr210 + 1;
									*(sbyte*)ptr210 = b8;
								}
								llvm_memcpy_p0_p0_i64.Invoke(ptr131, ptr126, num378, isVolatile: false);
								ptr122 = (byte*)ptr126 + num378;
								ptr131 = (byte*)ptr131 + num378;
								if (num211 == 2)
								{
									*(int*)ptr118 = (int)((long)ptr122 - (long)ptr120);
								}
								num219 = (int)((long)ptr131 - (long)ptr119);
							}
							goto IL_7b66;
						}
						if (num198 != 0 && num199 <= 0)
						{
							result2 = 0;
						}
						else
						{
							*(sbyte*)ptr111 = 0;
							if (num198 == 2)
							{
								*(int*)ptr110 = 0;
							}
							result2 = 1;
						}
					}
					goto IL_7b70;
				}
				void* ptr211 = state;
				int num380 = 2;
				int num381 = srcSize;
				void* ptr212 = ptr211;
				if (((LZ4_stream_t_internal*)ptr212)->tableType != 0 && (((LZ4_stream_t_internal*)ptr212)->tableType != num380 || (num380 == 3 && (uint)(((LZ4_stream_t_internal*)ptr212)->currentOffset + num381) >= 65535u) || (num380 == 2 && (uint)((LZ4_stream_t_internal*)ptr212)->currentOffset > 1073741824u) || num380 == 1 || num381 >= 4096))
				{
					llvm_memset_p0_i64.Invoke(ptr212, 0, 16384L, isVolatile: false);
					((LZ4_stream_t_internal*)ptr212)->currentOffset = 0;
					((LZ4_stream_t_internal*)ptr212)->tableType = 0;
				}
				if (((LZ4_stream_t_internal*)ptr212)->currentOffset != 0 && num380 == 2)
				{
					((LZ4_stream_t_internal*)ptr212)->currentOffset += 65536;
				}
				((LZ4_stream_t_internal*)ptr212)->dictCtx = null;
				((LZ4_stream_t_internal*)ptr212)->dictionary = null;
				((LZ4_stream_t_internal*)ptr212)->dictSize = 0;
				int num382 = num;
				int num383 = srcSize;
				void* ptr213 = dst;
				void* ptr214 = src;
				void* ptr215 = state;
				int num384 = num382;
				int num385 = 0;
				int num386 = 0;
				int num387 = 2;
				int num388 = 0;
				int num389 = 0;
				void* ptr216 = null;
				int num390 = num383;
				void* ptr217 = ptr213;
				void* ptr218 = ptr214;
				void* ptr219 = ptr215;
				if ((uint)num390 > 2113929216u)
				{
					result3 = 0;
				}
				else
				{
					if (num390 != 0)
					{
						int num391 = num385;
						int num392 = num386;
						int num393 = num387;
						int num394 = num388;
						int num395 = num389;
						void* ptr220 = ptr216;
						int num396 = num390;
						void* ptr221 = ptr217;
						void* ptr222 = ptr218;
						void* ptr223 = ptr219;
						int num397 = num384;
						int num398 = num391;
						int num399 = num392;
						int num400 = num393;
						int num401 = num394;
						int num402 = num395;
						void* ptr224 = ptr220;
						int num403 = num396;
						void* ptr225 = ptr221;
						void* ptr226 = ptr222;
						void* ptr227 = ptr223;
						void* ptr228 = ptr226;
						int currentOffset3 = ((LZ4_stream_t_internal*)ptr227)->currentOffset;
						void* ptr229 = (byte*)ptr226 + (0L - (long)(uint)currentOffset3);
						void* dictCtx3 = ((LZ4_stream_t_internal*)ptr227)->dictCtx;
						void* ptr230 = ((num399 != 3) ? ((LZ4_stream_t_internal*)ptr227)->dictionary : ((LZ4_stream_t_internal*)dictCtx3)->dictionary);
						int num404 = ((num399 != 3) ? ((LZ4_stream_t_internal*)ptr227)->dictSize : ((LZ4_stream_t_internal*)dictCtx3)->dictSize);
						int num405 = ((num399 == 3) ? (currentOffset3 - ((LZ4_stream_t_internal*)dictCtx3)->currentOffset) : 0);
						int num406 = ((num399 != 2) ? ((num399 == 3) ? 1 : 0) : (-1));
						int num407 = currentOffset3 - num404;
						void* ptr231 = ((ptr230 == null) ? ptr230 : ((byte*)ptr230 + (uint)num404));
						void* ptr232 = ptr226;
						void* ptr233 = (byte*)ptr228 + num403;
						void* ptr234 = (byte*)ptr233 + -12 + 1;
						void* ptr235 = (byte*)ptr233 + -5;
						void* ptr236 = ((ptr230 != null) ? ((num399 != 3) ? ((byte*)ptr230 + (uint)num404 + (0L - (long)(uint)currentOffset3)) : ((byte*)ptr230 + (uint)num404 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx3)->currentOffset))) : null);
						void* ptr237 = ptr225;
						void* ptr238 = (byte*)ptr237 + num402;
						int num408 = 0;
						if (num400 != 3)
						{
						}
						if (num400 != 1)
						{
						}
						if (num401 == 2 && num402 < 1)
						{
							num409 = 0;
						}
						else
						{
							void* ptr239 = (byte*)ptr226 + (0L - (long)(uint)((num399 == 1) ? num404 : 0));
							if (num399 == 3)
							{
								((LZ4_stream_t_internal*)ptr227)->dictCtx = null;
								((LZ4_stream_t_internal*)ptr227)->dictSize = num403;
							}
							else
							{
								((LZ4_stream_t_internal*)ptr227)->dictSize += num403;
							}
							((LZ4_stream_t_internal*)ptr227)->currentOffset += num403;
							((LZ4_stream_t_internal*)ptr227)->tableType = num400;
							if (num403 >= 13)
							{
								void* ptr240 = ptr228;
								int num410 = num400;
								void* memPtr21 = ptr240;
								int num415;
								if (num410 != 3)
								{
									long num411 = LZ4_read_ARCH.Invoke(memPtr21);
									int num412 = num410;
									long num413 = num411;
									int num414 = InstructionHelper.Select(num412 == 3, 13, 12);
									num415 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num413 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num414)) : ((num413 << 24) * 889523592379L >>> (int)(uint)(64 - num414)));
								}
								else
								{
									int num416 = LZ4_read32.Invoke(memPtr21);
									int num417 = num410;
									int num418 = num416;
									num415 = ((num417 != 3) ? (num418 * -1640531535 >>> 20) : (num418 * -1640531535 >>> 19));
								}
								int num419 = num415;
								if (num400 == 1)
								{
									*(void**)((byte*)ptr227 + (nint)(uint)num419 * (nint)sizeof(void*)) = ptr228;
								}
								else
								{
									void* ptr241 = ptr227;
									int num420 = num419;
									int num421 = currentOffset3;
									int num422 = num400;
									void* ptr242 = ptr241;
									int num423 = num420;
									int num424 = num421;
									switch (num422)
									{
									case 2:
										((int*)ptr242)[(uint)num423] = num424;
										break;
									case 3:
										((short*)ptr242)[(uint)num423] = (short)num424;
										break;
									}
								}
								ptr228 = (byte*)ptr228 + 1;
								void* ptr243 = ptr228;
								int num425 = num400;
								void* memPtr22 = ptr243;
								int num430;
								if (num425 != 3)
								{
									long num426 = LZ4_read_ARCH.Invoke(memPtr22);
									int num427 = num425;
									long num428 = num426;
									int num429 = InstructionHelper.Select(num427 == 3, 13, 12);
									num430 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num428 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num429)) : ((num428 << 24) * 889523592379L >>> (int)(uint)(64 - num429)));
								}
								else
								{
									int num431 = LZ4_read32.Invoke(memPtr22);
									int num432 = num425;
									int num433 = num431;
									num430 = ((num432 != 3) ? (num433 * -1640531535 >>> 20) : (num433 * -1640531535 >>> 19));
								}
								int num434 = num430;
								while (true)
								{
									void* ptr245;
									if (num400 == 1)
									{
										void* ptr244 = ptr228;
										int num435 = 1;
										int num436 = num397 << 6;
										while (true)
										{
											int num437 = num434;
											ptr228 = ptr244;
											ptr244 = (byte*)ptr244 + num435;
											num435 = checked(num436++) >> 6;
											if (ptr244 > ptr234)
											{
												break;
											}
											ptr245 = LZ4_getPositionOnHash.Invoke(num437, ptr227, num400);
											void* ptr246 = ptr244;
											int num438 = num400;
											void* memPtr23 = ptr246;
											int num443;
											if (num438 != 3)
											{
												long num439 = LZ4_read_ARCH.Invoke(memPtr23);
												int num440 = num438;
												long num441 = num439;
												int num442 = InstructionHelper.Select(num440 == 3, 13, 12);
												num443 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num441 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num442)) : ((num441 << 24) * 889523592379L >>> (int)(uint)(64 - num442)));
											}
											else
											{
												int num444 = LZ4_read32.Invoke(memPtr23);
												int num445 = num438;
												int num446 = num444;
												num443 = ((num445 != 3) ? (num446 * -1640531535 >>> 20) : (num446 * -1640531535 >>> 19));
											}
											num434 = num443;
											*(void**)((byte*)ptr227 + (nint)(uint)num437 * (nint)sizeof(void*)) = ptr228;
											if (((byte*)ptr245 + 65535 >= ptr228) ? (LZ4_read32.Invoke(ptr245) != LZ4_read32.Invoke(ptr228)) : true)
											{
												continue;
											}
											goto IL_8be0;
										}
										break;
									}
									void* ptr247 = ptr228;
									int num447 = 1;
									int num448 = num397 << 6;
									int num450;
									int num454;
									while (true)
									{
										int num449 = num434;
										num450 = (int)((long)ptr247 - (long)ptr229);
										void* ptr248 = ptr227;
										int num451 = num449;
										int num452 = num400;
										void* ptr249 = ptr248;
										int num453 = num451;
										num454 = num452 switch
										{
											2 => ((int*)ptr249)[(uint)num453], 
											3 => (ushort)((short*)ptr249)[(uint)num453], 
											_ => 0, 
										};
										ptr228 = ptr247;
										ptr247 = (byte*)ptr247 + num447;
										num447 = checked(num448++) >> 6;
										if (ptr247 > ptr234)
										{
											break;
										}
										switch (num399)
										{
										case 3:
											if ((uint)num454 < (uint)currentOffset3)
											{
												int num455 = num449;
												int num456 = 2;
												void* ptr250 = dictCtx3;
												int num457 = num455;
												num454 = num456 switch
												{
													2 => ((int*)ptr250)[(uint)num457], 
													3 => (ushort)((short*)ptr250)[(uint)num457], 
													_ => 0, 
												};
												ptr245 = (byte*)ptr236 + (uint)num454;
												num454 += num405;
												ptr239 = ptr230;
											}
											else
											{
												ptr245 = (byte*)ptr229 + (uint)num454;
												ptr239 = ptr226;
											}
											break;
										case 2:
											if ((uint)num454 < (uint)currentOffset3)
											{
												ptr245 = (byte*)ptr236 + (uint)num454;
												ptr239 = ptr230;
											}
											else
											{
												ptr245 = (byte*)ptr229 + (uint)num454;
												ptr239 = ptr226;
											}
											break;
										default:
											ptr245 = (byte*)ptr229 + (uint)num454;
											break;
										}
										void* ptr251 = ptr247;
										int num458 = num400;
										void* memPtr24 = ptr251;
										int num463;
										if (num458 != 3)
										{
											long num459 = LZ4_read_ARCH.Invoke(memPtr24);
											int num460 = num458;
											long num461 = num459;
											int num462 = InstructionHelper.Select(num460 == 3, 13, 12);
											num463 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num461 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num462)) : ((num461 << 24) * 889523592379L >>> (int)(uint)(64 - num462)));
										}
										else
										{
											int num464 = LZ4_read32.Invoke(memPtr24);
											int num465 = num458;
											int num466 = num464;
											num463 = ((num465 != 3) ? (num466 * -1640531535 >>> 20) : (num466 * -1640531535 >>> 19));
										}
										num434 = num463;
										void* ptr252 = ptr227;
										int num467 = num449;
										int num468 = num450;
										int num469 = num400;
										void* ptr253 = ptr252;
										int num470 = num467;
										int num471 = num468;
										switch (num469)
										{
										case 2:
											((int*)ptr253)[(uint)num470] = num471;
											break;
										case 3:
											((short*)ptr253)[(uint)num470] = (short)num471;
											break;
										}
										if ((num398 == 1 && (uint)num454 < (uint)num407) || (num400 != 3 && (uint)(num454 + 65535) < (uint)num450) || LZ4_read32.Invoke(ptr245) != LZ4_read32.Invoke(ptr228))
										{
											continue;
										}
										goto IL_8bba;
									}
									break;
									IL_8be0:
									void* ptr254 = ptr228;
									if (ptr245 > ptr239 && (byte)((sbyte*)ptr228)[-1] == (byte)((sbyte*)ptr245)[-1])
									{
										do
										{
											ptr228 = (byte*)ptr228 + -1;
											ptr245 = (byte*)ptr245 + -1;
										}
										while (ptr228 > ptr232 && ptr245 > ptr239 && (byte)((sbyte*)ptr228)[-1] == (byte)((sbyte*)ptr245)[-1]);
									}
									int num472 = (int)((long)ptr228 - (long)ptr232);
									void* ptr255 = ptr237;
									ptr237 = (byte*)ptr255 + 1;
									void* ptr256 = ptr255;
									if (num401 == 1 && (byte*)ptr237 + (uint)num472 + 8 + (uint)num472 / 255u > ptr238)
									{
										goto IL_8cfa;
									}
									if (num401 == 2 && (byte*)ptr237 + (uint)(num472 + 240) / 255u + (uint)num472 + 2 + 1 + 12 + -4 > ptr238)
									{
										ptr237 = (byte*)ptr237 + -1;
										break;
									}
									if ((uint)num472 >= 15u)
									{
										int num473 = num472 - 15;
										*(sbyte*)ptr256 = -16;
										while ((uint)num473 >= 255u)
										{
											void* ptr257 = ptr237;
											ptr237 = (byte*)ptr257 + 1;
											*(sbyte*)ptr257 = -1;
											num473 -= 255;
										}
										sbyte b9 = (sbyte)num473;
										void* ptr258 = ptr237;
										ptr237 = (byte*)ptr258 + 1;
										*(sbyte*)ptr258 = b9;
									}
									else
									{
										*(sbyte*)ptr256 = (sbyte)(num472 << 4);
									}
									byte* num474 = (byte*)ptr237 + (uint)num472;
									void* ptr259 = ptr232;
									void* ptr260 = ptr237;
									void* ptr261 = num474;
									void* ptr262 = ptr259;
									void* ptr263 = ptr260;
									void* ptr264 = ptr262;
									void* ptr265 = ptr261;
									do
									{
										llvm_memcpy_p0_p0_i64.Invoke(ptr263, ptr264, 8L, isVolatile: false);
										ptr263 = (byte*)ptr263 + 8;
										ptr264 = (byte*)ptr264 + 8;
									}
									while (ptr263 < ptr265);
									ptr237 = (byte*)ptr237 + (uint)num472;
									while (true)
									{
										if (num401 == 2 && (byte*)ptr237 + 2 + 1 + 12 + -4 > ptr238)
										{
											ptr237 = ptr256;
											goto end_IL_849a;
										}
										if (num406 != 0)
										{
											LZ4_writeLE16.Invoke(ptr237, (short)num408);
											ptr237 = (byte*)ptr237 + 2;
										}
										else
										{
											LZ4_writeLE16.Invoke(ptr237, (short)((long)ptr228 - (long)ptr245));
											ptr237 = (byte*)ptr237 + 2;
										}
										void* ptr266;
										int num476;
										if ((num399 == 2 || num399 == 3) && ptr239 == ptr230)
										{
											ptr266 = (byte*)ptr228 + ((long)ptr231 - (long)ptr245);
											if (ptr266 > ptr235)
											{
												ptr266 = ptr235;
											}
											void* intPtr3 = ptr266;
											sbyte* ptr267 = (sbyte*)ptr245 + 4;
											sbyte* ptr268 = (sbyte*)ptr228 + 4;
											void* ptr269 = intPtr3;
											void* ptr270 = ptr267;
											void* ptr271 = ptr268;
											void* ptr272 = ptr271;
											if (ptr271 < (byte*)ptr269 + -7)
											{
												long num475 = LZ4_read_ARCH.Invoke(ptr270) ^ LZ4_read_ARCH.Invoke(ptr271);
												if (num475 != 0L)
												{
													num476 = LZ4_NbCommonBytes.Invoke(num475);
													goto IL_91c6;
												}
												ptr271 = (byte*)ptr271 + 8;
												ptr270 = (byte*)ptr270 + 8;
											}
											while (true)
											{
												if (ptr271 < (byte*)ptr269 + -7)
												{
													long num477 = LZ4_read_ARCH.Invoke(ptr270) ^ LZ4_read_ARCH.Invoke(ptr271);
													if (num477 == 0L)
													{
														ptr271 = (byte*)ptr271 + 8;
														ptr270 = (byte*)ptr270 + 8;
														continue;
													}
													num476 = (int)((long)((byte*)ptr271 + (uint)LZ4_NbCommonBytes.Invoke(num477)) - (long)ptr272);
													break;
												}
												if (ptr271 < (byte*)ptr269 + -3 && LZ4_read32.Invoke(ptr270) == LZ4_read32.Invoke(ptr271))
												{
													ptr271 = (byte*)ptr271 + 4;
													ptr270 = (byte*)ptr270 + 4;
												}
												if (ptr271 < (byte*)ptr269 + -1 && (ushort)LZ4_read16.Invoke(ptr270) == (ushort)LZ4_read16.Invoke(ptr271))
												{
													ptr271 = (byte*)ptr271 + 2;
													ptr270 = (byte*)ptr270 + 2;
												}
												if (ptr271 < ptr269 && (byte)(*(sbyte*)ptr270) == (byte)(*(sbyte*)ptr271))
												{
													ptr271 = (byte*)ptr271 + 1;
												}
												num476 = (int)((long)ptr271 - (long)ptr272);
												break;
											}
											goto IL_91c6;
										}
										sbyte* ptr273 = (sbyte*)ptr245 + 4;
										sbyte* ptr274 = (sbyte*)ptr228 + 4;
										void* ptr275 = ptr235;
										void* ptr276 = ptr273;
										void* ptr277 = ptr274;
										void* ptr278 = ptr277;
										int num479;
										if (ptr277 < (byte*)ptr275 + -7)
										{
											long num478 = LZ4_read_ARCH.Invoke(ptr276) ^ LZ4_read_ARCH.Invoke(ptr277);
											if (num478 != 0L)
											{
												num479 = LZ4_NbCommonBytes.Invoke(num478);
												goto IL_9691;
											}
											ptr277 = (byte*)ptr277 + 8;
											ptr276 = (byte*)ptr276 + 8;
										}
										while (true)
										{
											if (ptr277 < (byte*)ptr275 + -7)
											{
												long num480 = LZ4_read_ARCH.Invoke(ptr276) ^ LZ4_read_ARCH.Invoke(ptr277);
												if (num480 == 0L)
												{
													ptr277 = (byte*)ptr277 + 8;
													ptr276 = (byte*)ptr276 + 8;
													continue;
												}
												num479 = (int)((long)((byte*)ptr277 + (uint)LZ4_NbCommonBytes.Invoke(num480)) - (long)ptr278);
												break;
											}
											if (ptr277 < (byte*)ptr275 + -3 && LZ4_read32.Invoke(ptr276) == LZ4_read32.Invoke(ptr277))
											{
												ptr277 = (byte*)ptr277 + 4;
												ptr276 = (byte*)ptr276 + 4;
											}
											if (ptr277 < (byte*)ptr275 + -1 && (ushort)LZ4_read16.Invoke(ptr276) == (ushort)LZ4_read16.Invoke(ptr277))
											{
												ptr277 = (byte*)ptr277 + 2;
												ptr276 = (byte*)ptr276 + 2;
											}
											if (ptr277 < ptr275 && (byte)(*(sbyte*)ptr276) == (byte)(*(sbyte*)ptr277))
											{
												ptr277 = (byte*)ptr277 + 1;
											}
											num479 = (int)((long)ptr277 - (long)ptr278);
											break;
										}
										goto IL_9691;
										IL_9691:
										int num481 = num479;
										ptr228 = (byte*)ptr228 + ((long)(uint)num481 + 4L);
										goto IL_96bd;
										IL_91c6:
										num481 = num476;
										ptr228 = (byte*)ptr228 + ((long)(uint)num481 + 4L);
										if (ptr228 != ptr266)
										{
											goto IL_96bd;
										}
										void* ptr279 = ptr226;
										void* ptr280 = ptr266;
										void* ptr281 = ptr235;
										void* ptr282 = ptr279;
										void* ptr283 = ptr280;
										void* ptr284 = ptr283;
										int num483;
										if (ptr283 < (byte*)ptr281 + -7)
										{
											long num482 = LZ4_read_ARCH.Invoke(ptr282) ^ LZ4_read_ARCH.Invoke(ptr283);
											if (num482 != 0L)
											{
												num483 = LZ4_NbCommonBytes.Invoke(num482);
												goto IL_9424;
											}
											ptr283 = (byte*)ptr283 + 8;
											ptr282 = (byte*)ptr282 + 8;
										}
										while (true)
										{
											if (ptr283 < (byte*)ptr281 + -7)
											{
												long num484 = LZ4_read_ARCH.Invoke(ptr282) ^ LZ4_read_ARCH.Invoke(ptr283);
												if (num484 == 0L)
												{
													ptr283 = (byte*)ptr283 + 8;
													ptr282 = (byte*)ptr282 + 8;
													continue;
												}
												num483 = (int)((long)((byte*)ptr283 + (uint)LZ4_NbCommonBytes.Invoke(num484)) - (long)ptr284);
												break;
											}
											if (ptr283 < (byte*)ptr281 + -3 && LZ4_read32.Invoke(ptr282) == LZ4_read32.Invoke(ptr283))
											{
												ptr283 = (byte*)ptr283 + 4;
												ptr282 = (byte*)ptr282 + 4;
											}
											if (ptr283 < (byte*)ptr281 + -1 && (ushort)LZ4_read16.Invoke(ptr282) == (ushort)LZ4_read16.Invoke(ptr283))
											{
												ptr283 = (byte*)ptr283 + 2;
												ptr282 = (byte*)ptr282 + 2;
											}
											if (ptr283 < ptr281 && (byte)(*(sbyte*)ptr282) == (byte)(*(sbyte*)ptr283))
											{
												ptr283 = (byte*)ptr283 + 1;
											}
											num483 = (int)((long)ptr283 - (long)ptr284);
											break;
										}
										goto IL_9424;
										IL_9424:
										int num485 = num483;
										num481 += num485;
										ptr228 = (byte*)ptr228 + (uint)num485;
										goto IL_96bd;
										IL_96bd:
										if (num401 != 0 && (byte*)ptr237 + 6 + (uint)(num481 + 240) / 255u > ptr238)
										{
											if (num401 != 2)
											{
												break;
											}
											int num486 = 14 + ((int)((long)ptr238 - (long)ptr237) - 1 - 5) * 255;
											ptr228 = (byte*)ptr228 + (0L - (long)(uint)(num481 - num486));
											num481 = num486;
											if (ptr228 <= ptr254)
											{
												for (void* ptr285 = ptr228; ptr285 <= ptr254; ptr285 = (byte*)ptr285 + 1)
												{
													void* ptr286 = ptr285;
													int num487 = num400;
													void* memPtr25 = ptr286;
													int num492;
													if (num487 != 3)
													{
														long num488 = LZ4_read_ARCH.Invoke(memPtr25);
														int num489 = num487;
														long num490 = num488;
														int num491 = InstructionHelper.Select(num489 == 3, 13, 12);
														num492 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num490 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num491)) : ((num490 << 24) * 889523592379L >>> (int)(uint)(64 - num491)));
													}
													else
													{
														int num493 = LZ4_read32.Invoke(memPtr25);
														int num494 = num487;
														int num495 = num493;
														num492 = ((num494 != 3) ? (num495 * -1640531535 >>> 20) : (num495 * -1640531535 >>> 19));
													}
													int num496 = num492;
													void* ptr287 = ptr227;
													int num497 = num496;
													int num498 = num400;
													void* ptr288 = ptr287;
													int num499 = num497;
													switch (num498)
													{
													case 1:
														*(IntPtr*)((byte*)ptr288 + (nint)(uint)num499 * (nint)sizeof(void*)) = (nint)0;
														break;
													case 2:
														((int*)ptr288)[(uint)num499] = 0;
														break;
													case 3:
														((short*)ptr288)[(uint)num499] = 0;
														break;
													}
												}
											}
										}
										if ((uint)num481 >= 15u)
										{
											void* ptr289 = ptr256;
											*(sbyte*)ptr289 = (sbyte)((byte)(*(sbyte*)ptr289) + 15);
											num481 -= 15;
											LZ4_write32.Invoke(ptr237, -1);
											while ((uint)num481 >= 1020u)
											{
												ptr237 = (byte*)ptr237 + 4;
												LZ4_write32.Invoke(ptr237, -1);
												num481 -= 1020;
											}
											ptr237 = (byte*)ptr237 + (uint)num481 / 255u;
											sbyte b10 = (sbyte)((uint)num481 % 255u);
											void* ptr290 = ptr237;
											ptr237 = (byte*)ptr290 + 1;
											*(sbyte*)ptr290 = b10;
										}
										else
										{
											int num500 = (byte)(sbyte)num481;
											void* ptr291 = ptr256;
											*(sbyte*)ptr291 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr291)) + num500);
										}
										ptr232 = ptr228;
										if (ptr228 >= ptr234)
										{
											goto end_IL_849a;
										}
										sbyte* ptr292 = (sbyte*)ptr228 + -2;
										int num501 = num400;
										void* memPtr26 = ptr292;
										int num506;
										if (num501 != 3)
										{
											long num502 = LZ4_read_ARCH.Invoke(memPtr26);
											int num503 = num501;
											long num504 = num502;
											int num505 = InstructionHelper.Select(num503 == 3, 13, 12);
											num506 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num504 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num505)) : ((num504 << 24) * 889523592379L >>> (int)(uint)(64 - num505)));
										}
										else
										{
											int num507 = LZ4_read32.Invoke(memPtr26);
											int num508 = num501;
											int num509 = num507;
											num506 = ((num508 != 3) ? (num509 * -1640531535 >>> 20) : (num509 * -1640531535 >>> 19));
										}
										int num510 = num506;
										if (num400 == 1)
										{
											*(byte**)((byte*)ptr227 + (nint)(uint)num510 * (nint)sizeof(void*)) = (byte*)ptr228 + -2;
										}
										else
										{
											int num511 = (int)((long)((byte*)ptr228 + -2) - (long)ptr229);
											void* ptr293 = ptr227;
											int num512 = num510;
											int num513 = num511;
											int num514 = num400;
											void* ptr294 = ptr293;
											int num515 = num512;
											int num516 = num513;
											switch (num514)
											{
											case 2:
												((int*)ptr294)[(uint)num515] = num516;
												break;
											case 3:
												((short*)ptr294)[(uint)num515] = (short)num516;
												break;
											}
										}
										if (num400 == 1)
										{
											void* ptr295 = ptr227;
											void* ptr296 = ptr228;
											int num517 = num400;
											void* tableBase3 = ptr295;
											void* ptr297 = ptr296;
											void* ptr298 = ptr297;
											int num518 = num517;
											void* memPtr27 = ptr298;
											int h3;
											if (num518 != 3)
											{
												long num519 = LZ4_read_ARCH.Invoke(memPtr27);
												int num520 = num518;
												long num521 = num519;
												int num522 = InstructionHelper.Select(num520 == 3, 13, 12);
												h3 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num521 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num522)) : ((num521 << 24) * 889523592379L >>> (int)(uint)(64 - num522)));
											}
											else
											{
												int num523 = LZ4_read32.Invoke(memPtr27);
												int num524 = num518;
												int num525 = num523;
												h3 = ((num524 != 3) ? (num525 * -1640531535 >>> 20) : (num525 * -1640531535 >>> 19));
											}
											ptr245 = LZ4_getPositionOnHash.Invoke(h3, tableBase3, num517);
											void* ptr299 = ptr227;
											void* ptr300 = ptr228;
											int num526 = num400;
											void* ptr301 = ptr299;
											void* ptr302 = ptr300;
											void* ptr303 = ptr302;
											int num527 = num526;
											void* memPtr28 = ptr303;
											int num532;
											if (num527 != 3)
											{
												long num528 = LZ4_read_ARCH.Invoke(memPtr28);
												int num529 = num527;
												long num530 = num528;
												int num531 = InstructionHelper.Select(num529 == 3, 13, 12);
												num532 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num530 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num531)) : ((num530 << 24) * 889523592379L >>> (int)(uint)(64 - num531)));
											}
											else
											{
												int num533 = LZ4_read32.Invoke(memPtr28);
												int num534 = num527;
												int num535 = num533;
												num532 = ((num534 != 3) ? (num535 * -1640531535 >>> 20) : (num535 * -1640531535 >>> 19));
											}
											*(void**)((byte*)ptr301 + (nint)(uint)num532 * (nint)sizeof(void*)) = ptr302;
											if ((byte*)ptr245 + 65535 >= ptr228 && LZ4_read32.Invoke(ptr245) == LZ4_read32.Invoke(ptr228))
											{
												void* ptr304 = ptr237;
												ptr237 = (byte*)ptr304 + 1;
												ptr256 = ptr304;
												*(sbyte*)ptr256 = 0;
												continue;
											}
										}
										else
										{
											void* ptr305 = ptr228;
											int num536 = num400;
											void* memPtr29 = ptr305;
											int num541;
											if (num536 != 3)
											{
												long num537 = LZ4_read_ARCH.Invoke(memPtr29);
												int num538 = num536;
												long num539 = num537;
												int num540 = InstructionHelper.Select(num538 == 3, 13, 12);
												num541 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num539 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num540)) : ((num539 << 24) * 889523592379L >>> (int)(uint)(64 - num540)));
											}
											else
											{
												int num542 = LZ4_read32.Invoke(memPtr29);
												int num543 = num536;
												int num544 = num542;
												num541 = ((num543 != 3) ? (num544 * -1640531535 >>> 20) : (num544 * -1640531535 >>> 19));
											}
											int num545 = num541;
											int num546 = (int)((long)ptr228 - (long)ptr229);
											void* ptr306 = ptr227;
											int num547 = num545;
											int num548 = num400;
											void* ptr307 = ptr306;
											int num549 = num547;
											int num550 = num548 switch
											{
												2 => ((int*)ptr307)[(uint)num549], 
												3 => (ushort)((short*)ptr307)[(uint)num549], 
												_ => 0, 
											};
											switch (num399)
											{
											case 3:
												if ((uint)num550 < (uint)currentOffset3)
												{
													int num551 = num545;
													int num552 = 2;
													void* ptr308 = dictCtx3;
													int num553 = num551;
													num550 = num552 switch
													{
														2 => ((int*)ptr308)[(uint)num553], 
														3 => (ushort)((short*)ptr308)[(uint)num553], 
														_ => 0, 
													};
													ptr245 = (byte*)ptr236 + (uint)num550;
													ptr239 = ptr230;
													num550 += num405;
												}
												else
												{
													ptr245 = (byte*)ptr229 + (uint)num550;
													ptr239 = ptr226;
												}
												break;
											case 2:
												if ((uint)num550 < (uint)currentOffset3)
												{
													ptr245 = (byte*)ptr236 + (uint)num550;
													ptr239 = ptr230;
												}
												else
												{
													ptr245 = (byte*)ptr229 + (uint)num550;
													ptr239 = ptr226;
												}
												break;
											default:
												ptr245 = (byte*)ptr229 + (uint)num550;
												break;
											}
											void* ptr309 = ptr227;
											int num554 = num545;
											int num555 = num546;
											int num556 = num400;
											void* ptr310 = ptr309;
											int num557 = num554;
											int num558 = num555;
											switch (num556)
											{
											case 2:
												((int*)ptr310)[(uint)num557] = num558;
												break;
											case 3:
												((short*)ptr310)[(uint)num557] = (short)num558;
												break;
											}
											if ((num398 != 1 || (uint)num550 >= (uint)num407) && (num400 == 3 || (uint)(num550 + 65535) >= (uint)num546) && LZ4_read32.Invoke(ptr245) == LZ4_read32.Invoke(ptr228))
											{
												void* ptr311 = ptr237;
												ptr237 = (byte*)ptr311 + 1;
												ptr256 = ptr311;
												*(sbyte*)ptr256 = 0;
												if (num406 != 0)
												{
													num408 = num546 - num550;
												}
												continue;
											}
										}
										goto IL_a529;
									}
									goto IL_99a0;
									IL_a529:
									sbyte* ptr312 = (sbyte*)ptr228 + 1;
									ptr228 = ptr312;
									int num559 = num400;
									void* memPtr30 = ptr312;
									int num564;
									if (num559 != 3)
									{
										long num560 = LZ4_read_ARCH.Invoke(memPtr30);
										int num561 = num559;
										long num562 = num560;
										int num563 = InstructionHelper.Select(num561 == 3, 13, 12);
										num564 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num562 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num563)) : ((num562 << 24) * 889523592379L >>> (int)(uint)(64 - num563)));
									}
									else
									{
										int num565 = LZ4_read32.Invoke(memPtr30);
										int num566 = num559;
										int num567 = num565;
										num564 = ((num566 != 3) ? (num567 * -1640531535 >>> 20) : (num567 * -1640531535 >>> 19));
									}
									num434 = num564;
									continue;
									IL_8bba:
									if (num406 != 0)
									{
										num408 = num450 - num454;
									}
									goto IL_8be0;
									continue;
									end_IL_849a:
									break;
								}
							}
							long num568 = (long)ptr233 - (long)ptr232;
							if (num401 != 0 && (byte*)ptr237 + num568 + 1 + (ulong)(num568 + 255L - 15L) / 255uL > ptr238)
							{
								if (num401 != 2)
								{
									num409 = 0;
									goto IL_a8a2;
								}
								num568 = (long)ptr238 - (long)ptr237 - 1L;
								num568 -= (long)((ulong)(num568 + 256L - 15L) / 256uL);
							}
							if ((ulong)num568 >= 15uL)
							{
								long num569 = num568 - 15L;
								void* ptr313 = ptr237;
								ptr237 = (byte*)ptr313 + 1;
								*(sbyte*)ptr313 = -16;
								while ((ulong)num569 >= 255uL)
								{
									void* ptr314 = ptr237;
									ptr237 = (byte*)ptr314 + 1;
									*(sbyte*)ptr314 = -1;
									num569 -= 255L;
								}
								sbyte b11 = (sbyte)num569;
								void* ptr315 = ptr237;
								ptr237 = (byte*)ptr315 + 1;
								*(sbyte*)ptr315 = b11;
							}
							else
							{
								sbyte b12 = (sbyte)(num568 << 4);
								void* ptr316 = ptr237;
								ptr237 = (byte*)ptr316 + 1;
								*(sbyte*)ptr316 = b12;
							}
							llvm_memcpy_p0_p0_i64.Invoke(ptr237, ptr232, num568, isVolatile: false);
							ptr228 = (byte*)ptr232 + num568;
							ptr237 = (byte*)ptr237 + num568;
							if (num401 == 2)
							{
								*(int*)ptr224 = (int)((long)ptr228 - (long)ptr226);
							}
							num409 = (int)((long)ptr237 - (long)ptr225);
						}
						goto IL_a8a2;
					}
					if (num388 != 0 && num389 <= 0)
					{
						result3 = 0;
					}
					else
					{
						*(sbyte*)ptr217 = 0;
						if (num388 == 2)
						{
							*(int*)ptr216 = 0;
						}
						result3 = 1;
					}
				}
				goto IL_a8ac;
			}
			if (srcSize < 65547)
			{
				void* ptr317 = state;
				int num570 = 3;
				int num571 = srcSize;
				void* ptr318 = ptr317;
				if (((LZ4_stream_t_internal*)ptr318)->tableType != 0 && (((LZ4_stream_t_internal*)ptr318)->tableType != num570 || (num570 == 3 && (uint)(((LZ4_stream_t_internal*)ptr318)->currentOffset + num571) >= 65535u) || (num570 == 2 && (uint)((LZ4_stream_t_internal*)ptr318)->currentOffset > 1073741824u) || num570 == 1 || num571 >= 4096))
				{
					llvm_memset_p0_i64.Invoke(ptr318, 0, 16384L, isVolatile: false);
					((LZ4_stream_t_internal*)ptr318)->currentOffset = 0;
					((LZ4_stream_t_internal*)ptr318)->tableType = 0;
				}
				if (((LZ4_stream_t_internal*)ptr318)->currentOffset != 0 && num570 == 2)
				{
					((LZ4_stream_t_internal*)ptr318)->currentOffset += 65536;
				}
				((LZ4_stream_t_internal*)ptr318)->dictCtx = null;
				((LZ4_stream_t_internal*)ptr318)->dictionary = null;
				((LZ4_stream_t_internal*)ptr318)->dictSize = 0;
				if (((LZ4_stream_t_internal*)state)->currentOffset != 0)
				{
					int num572 = num;
					int num573 = dstCapacity;
					int num574 = srcSize;
					void* ptr319 = dst;
					void* ptr320 = src;
					void* ptr321 = state;
					int num575 = num572;
					int num576 = 1;
					int num577 = 0;
					int num578 = 3;
					int num579 = 1;
					int num580 = num573;
					void* ptr322 = null;
					int num581 = num574;
					void* ptr323 = ptr319;
					void* ptr324 = ptr320;
					void* ptr325 = ptr321;
					if ((uint)num581 > 2113929216u)
					{
						result4 = 0;
					}
					else
					{
						if (num581 != 0)
						{
							int num582 = num576;
							int num583 = num577;
							int num584 = num578;
							int num585 = num579;
							int num586 = num580;
							void* ptr326 = ptr322;
							int num587 = num581;
							void* ptr327 = ptr323;
							void* ptr328 = ptr324;
							void* ptr329 = ptr325;
							int num588 = num575;
							int num589 = num582;
							int num590 = num583;
							int num591 = num584;
							int num592 = num585;
							int num593 = num586;
							void* ptr330 = ptr326;
							int num594 = num587;
							void* ptr331 = ptr327;
							void* ptr332 = ptr328;
							void* ptr333 = ptr329;
							void* ptr334 = ptr332;
							int currentOffset4 = ((LZ4_stream_t_internal*)ptr333)->currentOffset;
							void* ptr335 = (byte*)ptr332 + (0L - (long)(uint)currentOffset4);
							void* dictCtx4 = ((LZ4_stream_t_internal*)ptr333)->dictCtx;
							void* ptr336 = ((num590 != 3) ? ((LZ4_stream_t_internal*)ptr333)->dictionary : ((LZ4_stream_t_internal*)dictCtx4)->dictionary);
							int num595 = ((num590 != 3) ? ((LZ4_stream_t_internal*)ptr333)->dictSize : ((LZ4_stream_t_internal*)dictCtx4)->dictSize);
							int num596 = ((num590 == 3) ? (currentOffset4 - ((LZ4_stream_t_internal*)dictCtx4)->currentOffset) : 0);
							int num597 = ((num590 != 2) ? ((num590 == 3) ? 1 : 0) : (-1));
							int num598 = currentOffset4 - num595;
							void* ptr337 = ((ptr336 == null) ? ptr336 : ((byte*)ptr336 + (uint)num595));
							void* ptr338 = ptr332;
							void* ptr339 = (byte*)ptr334 + num594;
							void* ptr340 = (byte*)ptr339 + -12 + 1;
							void* ptr341 = (byte*)ptr339 + -5;
							void* ptr342 = ((ptr336 != null) ? ((num590 != 3) ? ((byte*)ptr336 + (uint)num595 + (0L - (long)(uint)currentOffset4)) : ((byte*)ptr336 + (uint)num595 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx4)->currentOffset))) : null);
							void* ptr343 = ptr331;
							void* ptr344 = (byte*)ptr343 + num593;
							int num599 = 0;
							if (num591 != 3)
							{
							}
							if (num591 != 1)
							{
							}
							if (num592 == 2 && num593 < 1)
							{
								num600 = 0;
							}
							else
							{
								void* ptr345 = (byte*)ptr332 + (0L - (long)(uint)((num590 == 1) ? num595 : 0));
								if (num590 == 3)
								{
									((LZ4_stream_t_internal*)ptr333)->dictCtx = null;
									((LZ4_stream_t_internal*)ptr333)->dictSize = num594;
								}
								else
								{
									((LZ4_stream_t_internal*)ptr333)->dictSize += num594;
								}
								((LZ4_stream_t_internal*)ptr333)->currentOffset += num594;
								((LZ4_stream_t_internal*)ptr333)->tableType = num591;
								if (num594 >= 13)
								{
									void* ptr346 = ptr334;
									int num601 = num591;
									void* memPtr31 = ptr346;
									int num606;
									if (num601 != 3)
									{
										long num602 = LZ4_read_ARCH.Invoke(memPtr31);
										int num603 = num601;
										long num604 = num602;
										int num605 = InstructionHelper.Select(num603 == 3, 13, 12);
										num606 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num604 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num605)) : ((num604 << 24) * 889523592379L >>> (int)(uint)(64 - num605)));
									}
									else
									{
										int num607 = LZ4_read32.Invoke(memPtr31);
										int num608 = num601;
										int num609 = num607;
										num606 = ((num608 != 3) ? (num609 * -1640531535 >>> 20) : (num609 * -1640531535 >>> 19));
									}
									int num610 = num606;
									if (num591 == 1)
									{
										*(void**)((byte*)ptr333 + (nint)(uint)num610 * (nint)sizeof(void*)) = ptr334;
									}
									else
									{
										void* ptr347 = ptr333;
										int num611 = num610;
										int num612 = currentOffset4;
										int num613 = num591;
										void* ptr348 = ptr347;
										int num614 = num611;
										int num615 = num612;
										switch (num613)
										{
										case 2:
											((int*)ptr348)[(uint)num614] = num615;
											break;
										case 3:
											((short*)ptr348)[(uint)num614] = (short)num615;
											break;
										}
									}
									ptr334 = (byte*)ptr334 + 1;
									void* ptr349 = ptr334;
									int num616 = num591;
									void* memPtr32 = ptr349;
									int num621;
									if (num616 != 3)
									{
										long num617 = LZ4_read_ARCH.Invoke(memPtr32);
										int num618 = num616;
										long num619 = num617;
										int num620 = InstructionHelper.Select(num618 == 3, 13, 12);
										num621 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num619 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num620)) : ((num619 << 24) * 889523592379L >>> (int)(uint)(64 - num620)));
									}
									else
									{
										int num622 = LZ4_read32.Invoke(memPtr32);
										int num623 = num616;
										int num624 = num622;
										num621 = ((num623 != 3) ? (num624 * -1640531535 >>> 20) : (num624 * -1640531535 >>> 19));
									}
									int num625 = num621;
									while (true)
									{
										void* ptr351;
										if (num591 == 1)
										{
											void* ptr350 = ptr334;
											int num626 = 1;
											int num627 = num588 << 6;
											while (true)
											{
												int num628 = num625;
												ptr334 = ptr350;
												ptr350 = (byte*)ptr350 + num626;
												num626 = checked(num627++) >> 6;
												if (ptr350 > ptr340)
												{
													break;
												}
												ptr351 = LZ4_getPositionOnHash.Invoke(num628, ptr333, num591);
												void* ptr352 = ptr350;
												int num629 = num591;
												void* memPtr33 = ptr352;
												int num634;
												if (num629 != 3)
												{
													long num630 = LZ4_read_ARCH.Invoke(memPtr33);
													int num631 = num629;
													long num632 = num630;
													int num633 = InstructionHelper.Select(num631 == 3, 13, 12);
													num634 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num632 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num633)) : ((num632 << 24) * 889523592379L >>> (int)(uint)(64 - num633)));
												}
												else
												{
													int num635 = LZ4_read32.Invoke(memPtr33);
													int num636 = num629;
													int num637 = num635;
													num634 = ((num636 != 3) ? (num637 * -1640531535 >>> 20) : (num637 * -1640531535 >>> 19));
												}
												num625 = num634;
												*(void**)((byte*)ptr333 + (nint)(uint)num628 * (nint)sizeof(void*)) = ptr334;
												if (((byte*)ptr351 + 65535 >= ptr334) ? (LZ4_read32.Invoke(ptr351) != LZ4_read32.Invoke(ptr334)) : true)
												{
													continue;
												}
												goto IL_b939;
											}
											break;
										}
										void* ptr353 = ptr334;
										int num638 = 1;
										int num639 = num588 << 6;
										int num641;
										int num645;
										while (true)
										{
											int num640 = num625;
											num641 = (int)((long)ptr353 - (long)ptr335);
											void* ptr354 = ptr333;
											int num642 = num640;
											int num643 = num591;
											void* ptr355 = ptr354;
											int num644 = num642;
											num645 = num643 switch
											{
												2 => ((int*)ptr355)[(uint)num644], 
												3 => (ushort)((short*)ptr355)[(uint)num644], 
												_ => 0, 
											};
											ptr334 = ptr353;
											ptr353 = (byte*)ptr353 + num638;
											num638 = checked(num639++) >> 6;
											if (ptr353 > ptr340)
											{
												break;
											}
											switch (num590)
											{
											case 3:
												if ((uint)num645 < (uint)currentOffset4)
												{
													int num646 = num640;
													int num647 = 2;
													void* ptr356 = dictCtx4;
													int num648 = num646;
													num645 = num647 switch
													{
														2 => ((int*)ptr356)[(uint)num648], 
														3 => (ushort)((short*)ptr356)[(uint)num648], 
														_ => 0, 
													};
													ptr351 = (byte*)ptr342 + (uint)num645;
													num645 += num596;
													ptr345 = ptr336;
												}
												else
												{
													ptr351 = (byte*)ptr335 + (uint)num645;
													ptr345 = ptr332;
												}
												break;
											case 2:
												if ((uint)num645 < (uint)currentOffset4)
												{
													ptr351 = (byte*)ptr342 + (uint)num645;
													ptr345 = ptr336;
												}
												else
												{
													ptr351 = (byte*)ptr335 + (uint)num645;
													ptr345 = ptr332;
												}
												break;
											default:
												ptr351 = (byte*)ptr335 + (uint)num645;
												break;
											}
											void* ptr357 = ptr353;
											int num649 = num591;
											void* memPtr34 = ptr357;
											int num654;
											if (num649 != 3)
											{
												long num650 = LZ4_read_ARCH.Invoke(memPtr34);
												int num651 = num649;
												long num652 = num650;
												int num653 = InstructionHelper.Select(num651 == 3, 13, 12);
												num654 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num652 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num653)) : ((num652 << 24) * 889523592379L >>> (int)(uint)(64 - num653)));
											}
											else
											{
												int num655 = LZ4_read32.Invoke(memPtr34);
												int num656 = num649;
												int num657 = num655;
												num654 = ((num656 != 3) ? (num657 * -1640531535 >>> 20) : (num657 * -1640531535 >>> 19));
											}
											num625 = num654;
											void* ptr358 = ptr333;
											int num658 = num640;
											int num659 = num641;
											int num660 = num591;
											void* ptr359 = ptr358;
											int num661 = num658;
											int num662 = num659;
											switch (num660)
											{
											case 2:
												((int*)ptr359)[(uint)num661] = num662;
												break;
											case 3:
												((short*)ptr359)[(uint)num661] = (short)num662;
												break;
											}
											if ((num589 == 1 && (uint)num645 < (uint)num598) || (num591 != 3 && (uint)(num645 + 65535) < (uint)num641) || LZ4_read32.Invoke(ptr351) != LZ4_read32.Invoke(ptr334))
											{
												continue;
											}
											goto IL_b913;
										}
										break;
										IL_b939:
										void* ptr360 = ptr334;
										if (ptr351 > ptr345 && (byte)((sbyte*)ptr334)[-1] == (byte)((sbyte*)ptr351)[-1])
										{
											do
											{
												ptr334 = (byte*)ptr334 + -1;
												ptr351 = (byte*)ptr351 + -1;
											}
											while (ptr334 > ptr338 && ptr351 > ptr345 && (byte)((sbyte*)ptr334)[-1] == (byte)((sbyte*)ptr351)[-1]);
										}
										int num663 = (int)((long)ptr334 - (long)ptr338);
										void* ptr361 = ptr343;
										ptr343 = (byte*)ptr361 + 1;
										void* ptr362 = ptr361;
										if (num592 == 1 && (byte*)ptr343 + (uint)num663 + 8 + (uint)num663 / 255u > ptr344)
										{
											goto IL_ba53;
										}
										if (num592 == 2 && (byte*)ptr343 + (uint)(num663 + 240) / 255u + (uint)num663 + 2 + 1 + 12 + -4 > ptr344)
										{
											ptr343 = (byte*)ptr343 + -1;
											break;
										}
										if ((uint)num663 >= 15u)
										{
											int num664 = num663 - 15;
											*(sbyte*)ptr362 = -16;
											while ((uint)num664 >= 255u)
											{
												void* ptr363 = ptr343;
												ptr343 = (byte*)ptr363 + 1;
												*(sbyte*)ptr363 = -1;
												num664 -= 255;
											}
											sbyte b13 = (sbyte)num664;
											void* ptr364 = ptr343;
											ptr343 = (byte*)ptr364 + 1;
											*(sbyte*)ptr364 = b13;
										}
										else
										{
											*(sbyte*)ptr362 = (sbyte)(num663 << 4);
										}
										byte* num665 = (byte*)ptr343 + (uint)num663;
										void* ptr365 = ptr338;
										void* ptr366 = ptr343;
										void* ptr367 = num665;
										void* ptr368 = ptr365;
										void* ptr369 = ptr366;
										void* ptr370 = ptr368;
										void* ptr371 = ptr367;
										do
										{
											llvm_memcpy_p0_p0_i64.Invoke(ptr369, ptr370, 8L, isVolatile: false);
											ptr369 = (byte*)ptr369 + 8;
											ptr370 = (byte*)ptr370 + 8;
										}
										while (ptr369 < ptr371);
										ptr343 = (byte*)ptr343 + (uint)num663;
										while (true)
										{
											if (num592 == 2 && (byte*)ptr343 + 2 + 1 + 12 + -4 > ptr344)
											{
												ptr343 = ptr362;
												goto end_IL_b209;
											}
											if (num597 != 0)
											{
												LZ4_writeLE16.Invoke(ptr343, (short)num599);
												ptr343 = (byte*)ptr343 + 2;
											}
											else
											{
												LZ4_writeLE16.Invoke(ptr343, (short)((long)ptr334 - (long)ptr351));
												ptr343 = (byte*)ptr343 + 2;
											}
											void* ptr372;
											int num667;
											if ((num590 == 2 || num590 == 3) && ptr345 == ptr336)
											{
												ptr372 = (byte*)ptr334 + ((long)ptr337 - (long)ptr351);
												if (ptr372 > ptr341)
												{
													ptr372 = ptr341;
												}
												void* intPtr4 = ptr372;
												sbyte* ptr373 = (sbyte*)ptr351 + 4;
												sbyte* ptr374 = (sbyte*)ptr334 + 4;
												void* ptr375 = intPtr4;
												void* ptr376 = ptr373;
												void* ptr377 = ptr374;
												void* ptr378 = ptr377;
												if (ptr377 < (byte*)ptr375 + -7)
												{
													long num666 = LZ4_read_ARCH.Invoke(ptr376) ^ LZ4_read_ARCH.Invoke(ptr377);
													if (num666 != 0L)
													{
														num667 = LZ4_NbCommonBytes.Invoke(num666);
														goto IL_bf1f;
													}
													ptr377 = (byte*)ptr377 + 8;
													ptr376 = (byte*)ptr376 + 8;
												}
												while (true)
												{
													if (ptr377 < (byte*)ptr375 + -7)
													{
														long num668 = LZ4_read_ARCH.Invoke(ptr376) ^ LZ4_read_ARCH.Invoke(ptr377);
														if (num668 == 0L)
														{
															ptr377 = (byte*)ptr377 + 8;
															ptr376 = (byte*)ptr376 + 8;
															continue;
														}
														num667 = (int)((long)((byte*)ptr377 + (uint)LZ4_NbCommonBytes.Invoke(num668)) - (long)ptr378);
														break;
													}
													if (ptr377 < (byte*)ptr375 + -3 && LZ4_read32.Invoke(ptr376) == LZ4_read32.Invoke(ptr377))
													{
														ptr377 = (byte*)ptr377 + 4;
														ptr376 = (byte*)ptr376 + 4;
													}
													if (ptr377 < (byte*)ptr375 + -1 && (ushort)LZ4_read16.Invoke(ptr376) == (ushort)LZ4_read16.Invoke(ptr377))
													{
														ptr377 = (byte*)ptr377 + 2;
														ptr376 = (byte*)ptr376 + 2;
													}
													if (ptr377 < ptr375 && (byte)(*(sbyte*)ptr376) == (byte)(*(sbyte*)ptr377))
													{
														ptr377 = (byte*)ptr377 + 1;
													}
													num667 = (int)((long)ptr377 - (long)ptr378);
													break;
												}
												goto IL_bf1f;
											}
											sbyte* ptr379 = (sbyte*)ptr351 + 4;
											sbyte* ptr380 = (sbyte*)ptr334 + 4;
											void* ptr381 = ptr341;
											void* ptr382 = ptr379;
											void* ptr383 = ptr380;
											void* ptr384 = ptr383;
											int num670;
											if (ptr383 < (byte*)ptr381 + -7)
											{
												long num669 = LZ4_read_ARCH.Invoke(ptr382) ^ LZ4_read_ARCH.Invoke(ptr383);
												if (num669 != 0L)
												{
													num670 = LZ4_NbCommonBytes.Invoke(num669);
													goto IL_c3ea;
												}
												ptr383 = (byte*)ptr383 + 8;
												ptr382 = (byte*)ptr382 + 8;
											}
											while (true)
											{
												if (ptr383 < (byte*)ptr381 + -7)
												{
													long num671 = LZ4_read_ARCH.Invoke(ptr382) ^ LZ4_read_ARCH.Invoke(ptr383);
													if (num671 == 0L)
													{
														ptr383 = (byte*)ptr383 + 8;
														ptr382 = (byte*)ptr382 + 8;
														continue;
													}
													num670 = (int)((long)((byte*)ptr383 + (uint)LZ4_NbCommonBytes.Invoke(num671)) - (long)ptr384);
													break;
												}
												if (ptr383 < (byte*)ptr381 + -3 && LZ4_read32.Invoke(ptr382) == LZ4_read32.Invoke(ptr383))
												{
													ptr383 = (byte*)ptr383 + 4;
													ptr382 = (byte*)ptr382 + 4;
												}
												if (ptr383 < (byte*)ptr381 + -1 && (ushort)LZ4_read16.Invoke(ptr382) == (ushort)LZ4_read16.Invoke(ptr383))
												{
													ptr383 = (byte*)ptr383 + 2;
													ptr382 = (byte*)ptr382 + 2;
												}
												if (ptr383 < ptr381 && (byte)(*(sbyte*)ptr382) == (byte)(*(sbyte*)ptr383))
												{
													ptr383 = (byte*)ptr383 + 1;
												}
												num670 = (int)((long)ptr383 - (long)ptr384);
												break;
											}
											goto IL_c3ea;
											IL_c3ea:
											int num672 = num670;
											ptr334 = (byte*)ptr334 + ((long)(uint)num672 + 4L);
											goto IL_c416;
											IL_bf1f:
											num672 = num667;
											ptr334 = (byte*)ptr334 + ((long)(uint)num672 + 4L);
											if (ptr334 != ptr372)
											{
												goto IL_c416;
											}
											void* ptr385 = ptr332;
											void* ptr386 = ptr372;
											void* ptr387 = ptr341;
											void* ptr388 = ptr385;
											void* ptr389 = ptr386;
											void* ptr390 = ptr389;
											int num674;
											if (ptr389 < (byte*)ptr387 + -7)
											{
												long num673 = LZ4_read_ARCH.Invoke(ptr388) ^ LZ4_read_ARCH.Invoke(ptr389);
												if (num673 != 0L)
												{
													num674 = LZ4_NbCommonBytes.Invoke(num673);
													goto IL_c17d;
												}
												ptr389 = (byte*)ptr389 + 8;
												ptr388 = (byte*)ptr388 + 8;
											}
											while (true)
											{
												if (ptr389 < (byte*)ptr387 + -7)
												{
													long num675 = LZ4_read_ARCH.Invoke(ptr388) ^ LZ4_read_ARCH.Invoke(ptr389);
													if (num675 == 0L)
													{
														ptr389 = (byte*)ptr389 + 8;
														ptr388 = (byte*)ptr388 + 8;
														continue;
													}
													num674 = (int)((long)((byte*)ptr389 + (uint)LZ4_NbCommonBytes.Invoke(num675)) - (long)ptr390);
													break;
												}
												if (ptr389 < (byte*)ptr387 + -3 && LZ4_read32.Invoke(ptr388) == LZ4_read32.Invoke(ptr389))
												{
													ptr389 = (byte*)ptr389 + 4;
													ptr388 = (byte*)ptr388 + 4;
												}
												if (ptr389 < (byte*)ptr387 + -1 && (ushort)LZ4_read16.Invoke(ptr388) == (ushort)LZ4_read16.Invoke(ptr389))
												{
													ptr389 = (byte*)ptr389 + 2;
													ptr388 = (byte*)ptr388 + 2;
												}
												if (ptr389 < ptr387 && (byte)(*(sbyte*)ptr388) == (byte)(*(sbyte*)ptr389))
												{
													ptr389 = (byte*)ptr389 + 1;
												}
												num674 = (int)((long)ptr389 - (long)ptr390);
												break;
											}
											goto IL_c17d;
											IL_c17d:
											int num676 = num674;
											num672 += num676;
											ptr334 = (byte*)ptr334 + (uint)num676;
											goto IL_c416;
											IL_c416:
											if (num592 != 0 && (byte*)ptr343 + 6 + (uint)(num672 + 240) / 255u > ptr344)
											{
												if (num592 != 2)
												{
													break;
												}
												int num677 = 14 + ((int)((long)ptr344 - (long)ptr343) - 1 - 5) * 255;
												ptr334 = (byte*)ptr334 + (0L - (long)(uint)(num672 - num677));
												num672 = num677;
												if (ptr334 <= ptr360)
												{
													for (void* ptr391 = ptr334; ptr391 <= ptr360; ptr391 = (byte*)ptr391 + 1)
													{
														void* ptr392 = ptr391;
														int num678 = num591;
														void* memPtr35 = ptr392;
														int num683;
														if (num678 != 3)
														{
															long num679 = LZ4_read_ARCH.Invoke(memPtr35);
															int num680 = num678;
															long num681 = num679;
															int num682 = InstructionHelper.Select(num680 == 3, 13, 12);
															num683 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num681 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num682)) : ((num681 << 24) * 889523592379L >>> (int)(uint)(64 - num682)));
														}
														else
														{
															int num684 = LZ4_read32.Invoke(memPtr35);
															int num685 = num678;
															int num686 = num684;
															num683 = ((num685 != 3) ? (num686 * -1640531535 >>> 20) : (num686 * -1640531535 >>> 19));
														}
														int num687 = num683;
														void* ptr393 = ptr333;
														int num688 = num687;
														int num689 = num591;
														void* ptr394 = ptr393;
														int num690 = num688;
														switch (num689)
														{
														case 1:
															*(IntPtr*)((byte*)ptr394 + (nint)(uint)num690 * (nint)sizeof(void*)) = (nint)0;
															break;
														case 2:
															((int*)ptr394)[(uint)num690] = 0;
															break;
														case 3:
															((short*)ptr394)[(uint)num690] = 0;
															break;
														}
													}
												}
											}
											if ((uint)num672 >= 15u)
											{
												void* ptr395 = ptr362;
												*(sbyte*)ptr395 = (sbyte)((byte)(*(sbyte*)ptr395) + 15);
												num672 -= 15;
												LZ4_write32.Invoke(ptr343, -1);
												while ((uint)num672 >= 1020u)
												{
													ptr343 = (byte*)ptr343 + 4;
													LZ4_write32.Invoke(ptr343, -1);
													num672 -= 1020;
												}
												ptr343 = (byte*)ptr343 + (uint)num672 / 255u;
												sbyte b14 = (sbyte)((uint)num672 % 255u);
												void* ptr396 = ptr343;
												ptr343 = (byte*)ptr396 + 1;
												*(sbyte*)ptr396 = b14;
											}
											else
											{
												int num691 = (byte)(sbyte)num672;
												void* ptr397 = ptr362;
												*(sbyte*)ptr397 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr397)) + num691);
											}
											ptr338 = ptr334;
											if (ptr334 >= ptr340)
											{
												goto end_IL_b209;
											}
											sbyte* ptr398 = (sbyte*)ptr334 + -2;
											int num692 = num591;
											void* memPtr36 = ptr398;
											int num697;
											if (num692 != 3)
											{
												long num693 = LZ4_read_ARCH.Invoke(memPtr36);
												int num694 = num692;
												long num695 = num693;
												int num696 = InstructionHelper.Select(num694 == 3, 13, 12);
												num697 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num695 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num696)) : ((num695 << 24) * 889523592379L >>> (int)(uint)(64 - num696)));
											}
											else
											{
												int num698 = LZ4_read32.Invoke(memPtr36);
												int num699 = num692;
												int num700 = num698;
												num697 = ((num699 != 3) ? (num700 * -1640531535 >>> 20) : (num700 * -1640531535 >>> 19));
											}
											int num701 = num697;
											if (num591 == 1)
											{
												*(byte**)((byte*)ptr333 + (nint)(uint)num701 * (nint)sizeof(void*)) = (byte*)ptr334 + -2;
											}
											else
											{
												int num702 = (int)((long)((byte*)ptr334 + -2) - (long)ptr335);
												void* ptr399 = ptr333;
												int num703 = num701;
												int num704 = num702;
												int num705 = num591;
												void* ptr400 = ptr399;
												int num706 = num703;
												int num707 = num704;
												switch (num705)
												{
												case 2:
													((int*)ptr400)[(uint)num706] = num707;
													break;
												case 3:
													((short*)ptr400)[(uint)num706] = (short)num707;
													break;
												}
											}
											if (num591 == 1)
											{
												void* ptr401 = ptr333;
												void* ptr402 = ptr334;
												int num708 = num591;
												void* tableBase4 = ptr401;
												void* ptr403 = ptr402;
												void* ptr404 = ptr403;
												int num709 = num708;
												void* memPtr37 = ptr404;
												int h4;
												if (num709 != 3)
												{
													long num710 = LZ4_read_ARCH.Invoke(memPtr37);
													int num711 = num709;
													long num712 = num710;
													int num713 = InstructionHelper.Select(num711 == 3, 13, 12);
													h4 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num712 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num713)) : ((num712 << 24) * 889523592379L >>> (int)(uint)(64 - num713)));
												}
												else
												{
													int num714 = LZ4_read32.Invoke(memPtr37);
													int num715 = num709;
													int num716 = num714;
													h4 = ((num715 != 3) ? (num716 * -1640531535 >>> 20) : (num716 * -1640531535 >>> 19));
												}
												ptr351 = LZ4_getPositionOnHash.Invoke(h4, tableBase4, num708);
												void* ptr405 = ptr333;
												void* ptr406 = ptr334;
												int num717 = num591;
												void* ptr407 = ptr405;
												void* ptr408 = ptr406;
												void* ptr409 = ptr408;
												int num718 = num717;
												void* memPtr38 = ptr409;
												int num723;
												if (num718 != 3)
												{
													long num719 = LZ4_read_ARCH.Invoke(memPtr38);
													int num720 = num718;
													long num721 = num719;
													int num722 = InstructionHelper.Select(num720 == 3, 13, 12);
													num723 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num721 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num722)) : ((num721 << 24) * 889523592379L >>> (int)(uint)(64 - num722)));
												}
												else
												{
													int num724 = LZ4_read32.Invoke(memPtr38);
													int num725 = num718;
													int num726 = num724;
													num723 = ((num725 != 3) ? (num726 * -1640531535 >>> 20) : (num726 * -1640531535 >>> 19));
												}
												*(void**)((byte*)ptr407 + (nint)(uint)num723 * (nint)sizeof(void*)) = ptr408;
												if ((byte*)ptr351 + 65535 >= ptr334 && LZ4_read32.Invoke(ptr351) == LZ4_read32.Invoke(ptr334))
												{
													void* ptr410 = ptr343;
													ptr343 = (byte*)ptr410 + 1;
													ptr362 = ptr410;
													*(sbyte*)ptr362 = 0;
													continue;
												}
											}
											else
											{
												void* ptr411 = ptr334;
												int num727 = num591;
												void* memPtr39 = ptr411;
												int num732;
												if (num727 != 3)
												{
													long num728 = LZ4_read_ARCH.Invoke(memPtr39);
													int num729 = num727;
													long num730 = num728;
													int num731 = InstructionHelper.Select(num729 == 3, 13, 12);
													num732 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num730 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num731)) : ((num730 << 24) * 889523592379L >>> (int)(uint)(64 - num731)));
												}
												else
												{
													int num733 = LZ4_read32.Invoke(memPtr39);
													int num734 = num727;
													int num735 = num733;
													num732 = ((num734 != 3) ? (num735 * -1640531535 >>> 20) : (num735 * -1640531535 >>> 19));
												}
												int num736 = num732;
												int num737 = (int)((long)ptr334 - (long)ptr335);
												void* ptr412 = ptr333;
												int num738 = num736;
												int num739 = num591;
												void* ptr413 = ptr412;
												int num740 = num738;
												int num741 = num739 switch
												{
													2 => ((int*)ptr413)[(uint)num740], 
													3 => (ushort)((short*)ptr413)[(uint)num740], 
													_ => 0, 
												};
												switch (num590)
												{
												case 3:
													if ((uint)num741 < (uint)currentOffset4)
													{
														int num742 = num736;
														int num743 = 2;
														void* ptr414 = dictCtx4;
														int num744 = num742;
														num741 = num743 switch
														{
															2 => ((int*)ptr414)[(uint)num744], 
															3 => (ushort)((short*)ptr414)[(uint)num744], 
															_ => 0, 
														};
														ptr351 = (byte*)ptr342 + (uint)num741;
														ptr345 = ptr336;
														num741 += num596;
													}
													else
													{
														ptr351 = (byte*)ptr335 + (uint)num741;
														ptr345 = ptr332;
													}
													break;
												case 2:
													if ((uint)num741 < (uint)currentOffset4)
													{
														ptr351 = (byte*)ptr342 + (uint)num741;
														ptr345 = ptr336;
													}
													else
													{
														ptr351 = (byte*)ptr335 + (uint)num741;
														ptr345 = ptr332;
													}
													break;
												default:
													ptr351 = (byte*)ptr335 + (uint)num741;
													break;
												}
												void* ptr415 = ptr333;
												int num745 = num736;
												int num746 = num737;
												int num747 = num591;
												void* ptr416 = ptr415;
												int num748 = num745;
												int num749 = num746;
												switch (num747)
												{
												case 2:
													((int*)ptr416)[(uint)num748] = num749;
													break;
												case 3:
													((short*)ptr416)[(uint)num748] = (short)num749;
													break;
												}
												if ((num589 != 1 || (uint)num741 >= (uint)num598) && (num591 == 3 || (uint)(num741 + 65535) >= (uint)num737) && LZ4_read32.Invoke(ptr351) == LZ4_read32.Invoke(ptr334))
												{
													void* ptr417 = ptr343;
													ptr343 = (byte*)ptr417 + 1;
													ptr362 = ptr417;
													*(sbyte*)ptr362 = 0;
													if (num597 != 0)
													{
														num599 = num737 - num741;
													}
													continue;
												}
											}
											goto IL_d26c;
										}
										goto IL_c6e3;
										IL_d26c:
										sbyte* ptr418 = (sbyte*)ptr334 + 1;
										ptr334 = ptr418;
										int num750 = num591;
										void* memPtr40 = ptr418;
										int num755;
										if (num750 != 3)
										{
											long num751 = LZ4_read_ARCH.Invoke(memPtr40);
											int num752 = num750;
											long num753 = num751;
											int num754 = InstructionHelper.Select(num752 == 3, 13, 12);
											num755 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num753 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num754)) : ((num753 << 24) * 889523592379L >>> (int)(uint)(64 - num754)));
										}
										else
										{
											int num756 = LZ4_read32.Invoke(memPtr40);
											int num757 = num750;
											int num758 = num756;
											num755 = ((num757 != 3) ? (num758 * -1640531535 >>> 20) : (num758 * -1640531535 >>> 19));
										}
										num625 = num755;
										continue;
										IL_b913:
										if (num597 != 0)
										{
											num599 = num641 - num645;
										}
										goto IL_b939;
										continue;
										end_IL_b209:
										break;
									}
								}
								long num759 = (long)ptr339 - (long)ptr338;
								if (num592 != 0 && (byte*)ptr343 + num759 + 1 + (ulong)(num759 + 255L - 15L) / 255uL > ptr344)
								{
									if (num592 != 2)
									{
										num600 = 0;
										goto IL_d5cf;
									}
									num759 = (long)ptr344 - (long)ptr343 - 1L;
									num759 -= (long)((ulong)(num759 + 256L - 15L) / 256uL);
								}
								if ((ulong)num759 >= 15uL)
								{
									long num760 = num759 - 15L;
									void* ptr419 = ptr343;
									ptr343 = (byte*)ptr419 + 1;
									*(sbyte*)ptr419 = -16;
									while ((ulong)num760 >= 255uL)
									{
										void* ptr420 = ptr343;
										ptr343 = (byte*)ptr420 + 1;
										*(sbyte*)ptr420 = -1;
										num760 -= 255L;
									}
									sbyte b15 = (sbyte)num760;
									void* ptr421 = ptr343;
									ptr343 = (byte*)ptr421 + 1;
									*(sbyte*)ptr421 = b15;
								}
								else
								{
									sbyte b16 = (sbyte)(num759 << 4);
									void* ptr422 = ptr343;
									ptr343 = (byte*)ptr422 + 1;
									*(sbyte*)ptr422 = b16;
								}
								llvm_memcpy_p0_p0_i64.Invoke(ptr343, ptr338, num759, isVolatile: false);
								ptr334 = (byte*)ptr338 + num759;
								ptr343 = (byte*)ptr343 + num759;
								if (num592 == 2)
								{
									*(int*)ptr330 = (int)((long)ptr334 - (long)ptr332);
								}
								num600 = (int)((long)ptr343 - (long)ptr331);
							}
							goto IL_d5cf;
						}
						if (num579 != 0 && num580 <= 0)
						{
							result4 = 0;
						}
						else
						{
							*(sbyte*)ptr323 = 0;
							if (num579 == 2)
							{
								*(int*)ptr322 = 0;
							}
							result4 = 1;
						}
					}
					goto IL_d5d9;
				}
				int num761 = num;
				int num762 = dstCapacity;
				int num763 = srcSize;
				void* ptr423 = dst;
				void* ptr424 = src;
				void* ptr425 = state;
				int num764 = num761;
				int num765 = 0;
				int num766 = 0;
				int num767 = 3;
				int num768 = 1;
				int num769 = num762;
				void* ptr426 = null;
				int num770 = num763;
				void* ptr427 = ptr423;
				void* ptr428 = ptr424;
				void* ptr429 = ptr425;
				if ((uint)num770 > 2113929216u)
				{
					result5 = 0;
				}
				else
				{
					if (num770 != 0)
					{
						int num771 = num765;
						int num772 = num766;
						int num773 = num767;
						int num774 = num768;
						int num775 = num769;
						void* ptr430 = ptr426;
						int num776 = num770;
						void* ptr431 = ptr427;
						void* ptr432 = ptr428;
						void* ptr433 = ptr429;
						int num777 = num764;
						int num778 = num771;
						int num779 = num772;
						int num780 = num773;
						int num781 = num774;
						int num782 = num775;
						void* ptr434 = ptr430;
						int num783 = num776;
						void* ptr435 = ptr431;
						void* ptr436 = ptr432;
						void* ptr437 = ptr433;
						void* ptr438 = ptr436;
						int currentOffset5 = ((LZ4_stream_t_internal*)ptr437)->currentOffset;
						void* ptr439 = (byte*)ptr436 + (0L - (long)(uint)currentOffset5);
						void* dictCtx5 = ((LZ4_stream_t_internal*)ptr437)->dictCtx;
						void* ptr440 = ((num779 != 3) ? ((LZ4_stream_t_internal*)ptr437)->dictionary : ((LZ4_stream_t_internal*)dictCtx5)->dictionary);
						int num784 = ((num779 != 3) ? ((LZ4_stream_t_internal*)ptr437)->dictSize : ((LZ4_stream_t_internal*)dictCtx5)->dictSize);
						int num785 = ((num779 == 3) ? (currentOffset5 - ((LZ4_stream_t_internal*)dictCtx5)->currentOffset) : 0);
						int num786 = ((num779 != 2) ? ((num779 == 3) ? 1 : 0) : (-1));
						int num787 = currentOffset5 - num784;
						void* ptr441 = ((ptr440 == null) ? ptr440 : ((byte*)ptr440 + (uint)num784));
						void* ptr442 = ptr436;
						void* ptr443 = (byte*)ptr438 + num783;
						void* ptr444 = (byte*)ptr443 + -12 + 1;
						void* ptr445 = (byte*)ptr443 + -5;
						void* ptr446 = ((ptr440 != null) ? ((num779 != 3) ? ((byte*)ptr440 + (uint)num784 + (0L - (long)(uint)currentOffset5)) : ((byte*)ptr440 + (uint)num784 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx5)->currentOffset))) : null);
						void* ptr447 = ptr435;
						void* ptr448 = (byte*)ptr447 + num782;
						int num788 = 0;
						if (num780 != 3)
						{
						}
						if (num780 != 1)
						{
						}
						if (num781 == 2 && num782 < 1)
						{
							num789 = 0;
						}
						else
						{
							void* ptr449 = (byte*)ptr436 + (0L - (long)(uint)((num779 == 1) ? num784 : 0));
							if (num779 == 3)
							{
								((LZ4_stream_t_internal*)ptr437)->dictCtx = null;
								((LZ4_stream_t_internal*)ptr437)->dictSize = num783;
							}
							else
							{
								((LZ4_stream_t_internal*)ptr437)->dictSize += num783;
							}
							((LZ4_stream_t_internal*)ptr437)->currentOffset += num783;
							((LZ4_stream_t_internal*)ptr437)->tableType = num780;
							if (num783 >= 13)
							{
								void* ptr450 = ptr438;
								int num790 = num780;
								void* memPtr41 = ptr450;
								int num795;
								if (num790 != 3)
								{
									long num791 = LZ4_read_ARCH.Invoke(memPtr41);
									int num792 = num790;
									long num793 = num791;
									int num794 = InstructionHelper.Select(num792 == 3, 13, 12);
									num795 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num793 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num794)) : ((num793 << 24) * 889523592379L >>> (int)(uint)(64 - num794)));
								}
								else
								{
									int num796 = LZ4_read32.Invoke(memPtr41);
									int num797 = num790;
									int num798 = num796;
									num795 = ((num797 != 3) ? (num798 * -1640531535 >>> 20) : (num798 * -1640531535 >>> 19));
								}
								int num799 = num795;
								if (num780 == 1)
								{
									*(void**)((byte*)ptr437 + (nint)(uint)num799 * (nint)sizeof(void*)) = ptr438;
								}
								else
								{
									void* ptr451 = ptr437;
									int num800 = num799;
									int num801 = currentOffset5;
									int num802 = num780;
									void* ptr452 = ptr451;
									int num803 = num800;
									int num804 = num801;
									switch (num802)
									{
									case 2:
										((int*)ptr452)[(uint)num803] = num804;
										break;
									case 3:
										((short*)ptr452)[(uint)num803] = (short)num804;
										break;
									}
								}
								ptr438 = (byte*)ptr438 + 1;
								void* ptr453 = ptr438;
								int num805 = num780;
								void* memPtr42 = ptr453;
								int num810;
								if (num805 != 3)
								{
									long num806 = LZ4_read_ARCH.Invoke(memPtr42);
									int num807 = num805;
									long num808 = num806;
									int num809 = InstructionHelper.Select(num807 == 3, 13, 12);
									num810 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num808 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num809)) : ((num808 << 24) * 889523592379L >>> (int)(uint)(64 - num809)));
								}
								else
								{
									int num811 = LZ4_read32.Invoke(memPtr42);
									int num812 = num805;
									int num813 = num811;
									num810 = ((num812 != 3) ? (num813 * -1640531535 >>> 20) : (num813 * -1640531535 >>> 19));
								}
								int num814 = num810;
								while (true)
								{
									void* ptr455;
									if (num780 == 1)
									{
										void* ptr454 = ptr438;
										int num815 = 1;
										int num816 = num777 << 6;
										while (true)
										{
											int num817 = num814;
											ptr438 = ptr454;
											ptr454 = (byte*)ptr454 + num815;
											num815 = checked(num816++) >> 6;
											if (ptr454 > ptr444)
											{
												break;
											}
											ptr455 = LZ4_getPositionOnHash.Invoke(num817, ptr437, num780);
											void* ptr456 = ptr454;
											int num818 = num780;
											void* memPtr43 = ptr456;
											int num823;
											if (num818 != 3)
											{
												long num819 = LZ4_read_ARCH.Invoke(memPtr43);
												int num820 = num818;
												long num821 = num819;
												int num822 = InstructionHelper.Select(num820 == 3, 13, 12);
												num823 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num821 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num822)) : ((num821 << 24) * 889523592379L >>> (int)(uint)(64 - num822)));
											}
											else
											{
												int num824 = LZ4_read32.Invoke(memPtr43);
												int num825 = num818;
												int num826 = num824;
												num823 = ((num825 != 3) ? (num826 * -1640531535 >>> 20) : (num826 * -1640531535 >>> 19));
											}
											num814 = num823;
											*(void**)((byte*)ptr437 + (nint)(uint)num817 * (nint)sizeof(void*)) = ptr438;
											if (((byte*)ptr455 + 65535 >= ptr438) ? (LZ4_read32.Invoke(ptr455) != LZ4_read32.Invoke(ptr438)) : true)
											{
												continue;
											}
											goto IL_e4bd;
										}
										break;
									}
									void* ptr457 = ptr438;
									int num827 = 1;
									int num828 = num777 << 6;
									int num830;
									int num834;
									while (true)
									{
										int num829 = num814;
										num830 = (int)((long)ptr457 - (long)ptr439);
										void* ptr458 = ptr437;
										int num831 = num829;
										int num832 = num780;
										void* ptr459 = ptr458;
										int num833 = num831;
										num834 = num832 switch
										{
											2 => ((int*)ptr459)[(uint)num833], 
											3 => (ushort)((short*)ptr459)[(uint)num833], 
											_ => 0, 
										};
										ptr438 = ptr457;
										ptr457 = (byte*)ptr457 + num827;
										num827 = checked(num828++) >> 6;
										if (ptr457 > ptr444)
										{
											break;
										}
										switch (num779)
										{
										case 3:
											if ((uint)num834 < (uint)currentOffset5)
											{
												int num835 = num829;
												int num836 = 2;
												void* ptr460 = dictCtx5;
												int num837 = num835;
												num834 = num836 switch
												{
													2 => ((int*)ptr460)[(uint)num837], 
													3 => (ushort)((short*)ptr460)[(uint)num837], 
													_ => 0, 
												};
												ptr455 = (byte*)ptr446 + (uint)num834;
												num834 += num785;
												ptr449 = ptr440;
											}
											else
											{
												ptr455 = (byte*)ptr439 + (uint)num834;
												ptr449 = ptr436;
											}
											break;
										case 2:
											if ((uint)num834 < (uint)currentOffset5)
											{
												ptr455 = (byte*)ptr446 + (uint)num834;
												ptr449 = ptr440;
											}
											else
											{
												ptr455 = (byte*)ptr439 + (uint)num834;
												ptr449 = ptr436;
											}
											break;
										default:
											ptr455 = (byte*)ptr439 + (uint)num834;
											break;
										}
										void* ptr461 = ptr457;
										int num838 = num780;
										void* memPtr44 = ptr461;
										int num843;
										if (num838 != 3)
										{
											long num839 = LZ4_read_ARCH.Invoke(memPtr44);
											int num840 = num838;
											long num841 = num839;
											int num842 = InstructionHelper.Select(num840 == 3, 13, 12);
											num843 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num841 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num842)) : ((num841 << 24) * 889523592379L >>> (int)(uint)(64 - num842)));
										}
										else
										{
											int num844 = LZ4_read32.Invoke(memPtr44);
											int num845 = num838;
											int num846 = num844;
											num843 = ((num845 != 3) ? (num846 * -1640531535 >>> 20) : (num846 * -1640531535 >>> 19));
										}
										num814 = num843;
										void* ptr462 = ptr437;
										int num847 = num829;
										int num848 = num830;
										int num849 = num780;
										void* ptr463 = ptr462;
										int num850 = num847;
										int num851 = num848;
										switch (num849)
										{
										case 2:
											((int*)ptr463)[(uint)num850] = num851;
											break;
										case 3:
											((short*)ptr463)[(uint)num850] = (short)num851;
											break;
										}
										if ((num778 == 1 && (uint)num834 < (uint)num787) || (num780 != 3 && (uint)(num834 + 65535) < (uint)num830) || LZ4_read32.Invoke(ptr455) != LZ4_read32.Invoke(ptr438))
										{
											continue;
										}
										goto IL_e497;
									}
									break;
									IL_e4bd:
									void* ptr464 = ptr438;
									if (ptr455 > ptr449 && (byte)((sbyte*)ptr438)[-1] == (byte)((sbyte*)ptr455)[-1])
									{
										do
										{
											ptr438 = (byte*)ptr438 + -1;
											ptr455 = (byte*)ptr455 + -1;
										}
										while (ptr438 > ptr442 && ptr455 > ptr449 && (byte)((sbyte*)ptr438)[-1] == (byte)((sbyte*)ptr455)[-1]);
									}
									int num852 = (int)((long)ptr438 - (long)ptr442);
									void* ptr465 = ptr447;
									ptr447 = (byte*)ptr465 + 1;
									void* ptr466 = ptr465;
									if (num781 == 1 && (byte*)ptr447 + (uint)num852 + 8 + (uint)num852 / 255u > ptr448)
									{
										goto IL_e5d7;
									}
									if (num781 == 2 && (byte*)ptr447 + (uint)(num852 + 240) / 255u + (uint)num852 + 2 + 1 + 12 + -4 > ptr448)
									{
										ptr447 = (byte*)ptr447 + -1;
										break;
									}
									if ((uint)num852 >= 15u)
									{
										int num853 = num852 - 15;
										*(sbyte*)ptr466 = -16;
										while ((uint)num853 >= 255u)
										{
											void* ptr467 = ptr447;
											ptr447 = (byte*)ptr467 + 1;
											*(sbyte*)ptr467 = -1;
											num853 -= 255;
										}
										sbyte b17 = (sbyte)num853;
										void* ptr468 = ptr447;
										ptr447 = (byte*)ptr468 + 1;
										*(sbyte*)ptr468 = b17;
									}
									else
									{
										*(sbyte*)ptr466 = (sbyte)(num852 << 4);
									}
									byte* num854 = (byte*)ptr447 + (uint)num852;
									void* ptr469 = ptr442;
									void* ptr470 = ptr447;
									void* ptr471 = num854;
									void* ptr472 = ptr469;
									void* ptr473 = ptr470;
									void* ptr474 = ptr472;
									void* ptr475 = ptr471;
									do
									{
										llvm_memcpy_p0_p0_i64.Invoke(ptr473, ptr474, 8L, isVolatile: false);
										ptr473 = (byte*)ptr473 + 8;
										ptr474 = (byte*)ptr474 + 8;
									}
									while (ptr473 < ptr475);
									ptr447 = (byte*)ptr447 + (uint)num852;
									while (true)
									{
										if (num781 == 2 && (byte*)ptr447 + 2 + 1 + 12 + -4 > ptr448)
										{
											ptr447 = ptr466;
											goto end_IL_dda3;
										}
										if (num786 != 0)
										{
											LZ4_writeLE16.Invoke(ptr447, (short)num788);
											ptr447 = (byte*)ptr447 + 2;
										}
										else
										{
											LZ4_writeLE16.Invoke(ptr447, (short)((long)ptr438 - (long)ptr455));
											ptr447 = (byte*)ptr447 + 2;
										}
										void* ptr476;
										int num856;
										if ((num779 == 2 || num779 == 3) && ptr449 == ptr440)
										{
											ptr476 = (byte*)ptr438 + ((long)ptr441 - (long)ptr455);
											if (ptr476 > ptr445)
											{
												ptr476 = ptr445;
											}
											void* intPtr5 = ptr476;
											sbyte* ptr477 = (sbyte*)ptr455 + 4;
											sbyte* ptr478 = (sbyte*)ptr438 + 4;
											void* ptr479 = intPtr5;
											void* ptr480 = ptr477;
											void* ptr481 = ptr478;
											void* ptr482 = ptr481;
											if (ptr481 < (byte*)ptr479 + -7)
											{
												long num855 = LZ4_read_ARCH.Invoke(ptr480) ^ LZ4_read_ARCH.Invoke(ptr481);
												if (num855 != 0L)
												{
													num856 = LZ4_NbCommonBytes.Invoke(num855);
													goto IL_eaa3;
												}
												ptr481 = (byte*)ptr481 + 8;
												ptr480 = (byte*)ptr480 + 8;
											}
											while (true)
											{
												if (ptr481 < (byte*)ptr479 + -7)
												{
													long num857 = LZ4_read_ARCH.Invoke(ptr480) ^ LZ4_read_ARCH.Invoke(ptr481);
													if (num857 == 0L)
													{
														ptr481 = (byte*)ptr481 + 8;
														ptr480 = (byte*)ptr480 + 8;
														continue;
													}
													num856 = (int)((long)((byte*)ptr481 + (uint)LZ4_NbCommonBytes.Invoke(num857)) - (long)ptr482);
													break;
												}
												if (ptr481 < (byte*)ptr479 + -3 && LZ4_read32.Invoke(ptr480) == LZ4_read32.Invoke(ptr481))
												{
													ptr481 = (byte*)ptr481 + 4;
													ptr480 = (byte*)ptr480 + 4;
												}
												if (ptr481 < (byte*)ptr479 + -1 && (ushort)LZ4_read16.Invoke(ptr480) == (ushort)LZ4_read16.Invoke(ptr481))
												{
													ptr481 = (byte*)ptr481 + 2;
													ptr480 = (byte*)ptr480 + 2;
												}
												if (ptr481 < ptr479 && (byte)(*(sbyte*)ptr480) == (byte)(*(sbyte*)ptr481))
												{
													ptr481 = (byte*)ptr481 + 1;
												}
												num856 = (int)((long)ptr481 - (long)ptr482);
												break;
											}
											goto IL_eaa3;
										}
										sbyte* ptr483 = (sbyte*)ptr455 + 4;
										sbyte* ptr484 = (sbyte*)ptr438 + 4;
										void* ptr485 = ptr445;
										void* ptr486 = ptr483;
										void* ptr487 = ptr484;
										void* ptr488 = ptr487;
										int num859;
										if (ptr487 < (byte*)ptr485 + -7)
										{
											long num858 = LZ4_read_ARCH.Invoke(ptr486) ^ LZ4_read_ARCH.Invoke(ptr487);
											if (num858 != 0L)
											{
												num859 = LZ4_NbCommonBytes.Invoke(num858);
												goto IL_ef6e;
											}
											ptr487 = (byte*)ptr487 + 8;
											ptr486 = (byte*)ptr486 + 8;
										}
										while (true)
										{
											if (ptr487 < (byte*)ptr485 + -7)
											{
												long num860 = LZ4_read_ARCH.Invoke(ptr486) ^ LZ4_read_ARCH.Invoke(ptr487);
												if (num860 == 0L)
												{
													ptr487 = (byte*)ptr487 + 8;
													ptr486 = (byte*)ptr486 + 8;
													continue;
												}
												num859 = (int)((long)((byte*)ptr487 + (uint)LZ4_NbCommonBytes.Invoke(num860)) - (long)ptr488);
												break;
											}
											if (ptr487 < (byte*)ptr485 + -3 && LZ4_read32.Invoke(ptr486) == LZ4_read32.Invoke(ptr487))
											{
												ptr487 = (byte*)ptr487 + 4;
												ptr486 = (byte*)ptr486 + 4;
											}
											if (ptr487 < (byte*)ptr485 + -1 && (ushort)LZ4_read16.Invoke(ptr486) == (ushort)LZ4_read16.Invoke(ptr487))
											{
												ptr487 = (byte*)ptr487 + 2;
												ptr486 = (byte*)ptr486 + 2;
											}
											if (ptr487 < ptr485 && (byte)(*(sbyte*)ptr486) == (byte)(*(sbyte*)ptr487))
											{
												ptr487 = (byte*)ptr487 + 1;
											}
											num859 = (int)((long)ptr487 - (long)ptr488);
											break;
										}
										goto IL_ef6e;
										IL_ef6e:
										int num861 = num859;
										ptr438 = (byte*)ptr438 + ((long)(uint)num861 + 4L);
										goto IL_ef9a;
										IL_eaa3:
										num861 = num856;
										ptr438 = (byte*)ptr438 + ((long)(uint)num861 + 4L);
										if (ptr438 != ptr476)
										{
											goto IL_ef9a;
										}
										void* ptr489 = ptr436;
										void* ptr490 = ptr476;
										void* ptr491 = ptr445;
										void* ptr492 = ptr489;
										void* ptr493 = ptr490;
										void* ptr494 = ptr493;
										int num863;
										if (ptr493 < (byte*)ptr491 + -7)
										{
											long num862 = LZ4_read_ARCH.Invoke(ptr492) ^ LZ4_read_ARCH.Invoke(ptr493);
											if (num862 != 0L)
											{
												num863 = LZ4_NbCommonBytes.Invoke(num862);
												goto IL_ed01;
											}
											ptr493 = (byte*)ptr493 + 8;
											ptr492 = (byte*)ptr492 + 8;
										}
										while (true)
										{
											if (ptr493 < (byte*)ptr491 + -7)
											{
												long num864 = LZ4_read_ARCH.Invoke(ptr492) ^ LZ4_read_ARCH.Invoke(ptr493);
												if (num864 == 0L)
												{
													ptr493 = (byte*)ptr493 + 8;
													ptr492 = (byte*)ptr492 + 8;
													continue;
												}
												num863 = (int)((long)((byte*)ptr493 + (uint)LZ4_NbCommonBytes.Invoke(num864)) - (long)ptr494);
												break;
											}
											if (ptr493 < (byte*)ptr491 + -3 && LZ4_read32.Invoke(ptr492) == LZ4_read32.Invoke(ptr493))
											{
												ptr493 = (byte*)ptr493 + 4;
												ptr492 = (byte*)ptr492 + 4;
											}
											if (ptr493 < (byte*)ptr491 + -1 && (ushort)LZ4_read16.Invoke(ptr492) == (ushort)LZ4_read16.Invoke(ptr493))
											{
												ptr493 = (byte*)ptr493 + 2;
												ptr492 = (byte*)ptr492 + 2;
											}
											if (ptr493 < ptr491 && (byte)(*(sbyte*)ptr492) == (byte)(*(sbyte*)ptr493))
											{
												ptr493 = (byte*)ptr493 + 1;
											}
											num863 = (int)((long)ptr493 - (long)ptr494);
											break;
										}
										goto IL_ed01;
										IL_ed01:
										int num865 = num863;
										num861 += num865;
										ptr438 = (byte*)ptr438 + (uint)num865;
										goto IL_ef9a;
										IL_ef9a:
										if (num781 != 0 && (byte*)ptr447 + 6 + (uint)(num861 + 240) / 255u > ptr448)
										{
											if (num781 != 2)
											{
												break;
											}
											int num866 = 14 + ((int)((long)ptr448 - (long)ptr447) - 1 - 5) * 255;
											ptr438 = (byte*)ptr438 + (0L - (long)(uint)(num861 - num866));
											num861 = num866;
											if (ptr438 <= ptr464)
											{
												for (void* ptr495 = ptr438; ptr495 <= ptr464; ptr495 = (byte*)ptr495 + 1)
												{
													void* ptr496 = ptr495;
													int num867 = num780;
													void* memPtr45 = ptr496;
													int num872;
													if (num867 != 3)
													{
														long num868 = LZ4_read_ARCH.Invoke(memPtr45);
														int num869 = num867;
														long num870 = num868;
														int num871 = InstructionHelper.Select(num869 == 3, 13, 12);
														num872 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num870 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num871)) : ((num870 << 24) * 889523592379L >>> (int)(uint)(64 - num871)));
													}
													else
													{
														int num873 = LZ4_read32.Invoke(memPtr45);
														int num874 = num867;
														int num875 = num873;
														num872 = ((num874 != 3) ? (num875 * -1640531535 >>> 20) : (num875 * -1640531535 >>> 19));
													}
													int num876 = num872;
													void* ptr497 = ptr437;
													int num877 = num876;
													int num878 = num780;
													void* ptr498 = ptr497;
													int num879 = num877;
													switch (num878)
													{
													case 1:
														*(IntPtr*)((byte*)ptr498 + (nint)(uint)num879 * (nint)sizeof(void*)) = (nint)0;
														break;
													case 2:
														((int*)ptr498)[(uint)num879] = 0;
														break;
													case 3:
														((short*)ptr498)[(uint)num879] = 0;
														break;
													}
												}
											}
										}
										if ((uint)num861 >= 15u)
										{
											void* ptr499 = ptr466;
											*(sbyte*)ptr499 = (sbyte)((byte)(*(sbyte*)ptr499) + 15);
											num861 -= 15;
											LZ4_write32.Invoke(ptr447, -1);
											while ((uint)num861 >= 1020u)
											{
												ptr447 = (byte*)ptr447 + 4;
												LZ4_write32.Invoke(ptr447, -1);
												num861 -= 1020;
											}
											ptr447 = (byte*)ptr447 + (uint)num861 / 255u;
											sbyte b18 = (sbyte)((uint)num861 % 255u);
											void* ptr500 = ptr447;
											ptr447 = (byte*)ptr500 + 1;
											*(sbyte*)ptr500 = b18;
										}
										else
										{
											int num880 = (byte)(sbyte)num861;
											void* ptr501 = ptr466;
											*(sbyte*)ptr501 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr501)) + num880);
										}
										ptr442 = ptr438;
										if (ptr438 >= ptr444)
										{
											goto end_IL_dda3;
										}
										sbyte* ptr502 = (sbyte*)ptr438 + -2;
										int num881 = num780;
										void* memPtr46 = ptr502;
										int num886;
										if (num881 != 3)
										{
											long num882 = LZ4_read_ARCH.Invoke(memPtr46);
											int num883 = num881;
											long num884 = num882;
											int num885 = InstructionHelper.Select(num883 == 3, 13, 12);
											num886 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num884 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num885)) : ((num884 << 24) * 889523592379L >>> (int)(uint)(64 - num885)));
										}
										else
										{
											int num887 = LZ4_read32.Invoke(memPtr46);
											int num888 = num881;
											int num889 = num887;
											num886 = ((num888 != 3) ? (num889 * -1640531535 >>> 20) : (num889 * -1640531535 >>> 19));
										}
										int num890 = num886;
										if (num780 == 1)
										{
											*(byte**)((byte*)ptr437 + (nint)(uint)num890 * (nint)sizeof(void*)) = (byte*)ptr438 + -2;
										}
										else
										{
											int num891 = (int)((long)((byte*)ptr438 + -2) - (long)ptr439);
											void* ptr503 = ptr437;
											int num892 = num890;
											int num893 = num891;
											int num894 = num780;
											void* ptr504 = ptr503;
											int num895 = num892;
											int num896 = num893;
											switch (num894)
											{
											case 2:
												((int*)ptr504)[(uint)num895] = num896;
												break;
											case 3:
												((short*)ptr504)[(uint)num895] = (short)num896;
												break;
											}
										}
										if (num780 == 1)
										{
											void* ptr505 = ptr437;
											void* ptr506 = ptr438;
											int num897 = num780;
											void* tableBase5 = ptr505;
											void* ptr507 = ptr506;
											void* ptr508 = ptr507;
											int num898 = num897;
											void* memPtr47 = ptr508;
											int h5;
											if (num898 != 3)
											{
												long num899 = LZ4_read_ARCH.Invoke(memPtr47);
												int num900 = num898;
												long num901 = num899;
												int num902 = InstructionHelper.Select(num900 == 3, 13, 12);
												h5 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num901 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num902)) : ((num901 << 24) * 889523592379L >>> (int)(uint)(64 - num902)));
											}
											else
											{
												int num903 = LZ4_read32.Invoke(memPtr47);
												int num904 = num898;
												int num905 = num903;
												h5 = ((num904 != 3) ? (num905 * -1640531535 >>> 20) : (num905 * -1640531535 >>> 19));
											}
											ptr455 = LZ4_getPositionOnHash.Invoke(h5, tableBase5, num897);
											void* ptr509 = ptr437;
											void* ptr510 = ptr438;
											int num906 = num780;
											void* ptr511 = ptr509;
											void* ptr512 = ptr510;
											void* ptr513 = ptr512;
											int num907 = num906;
											void* memPtr48 = ptr513;
											int num912;
											if (num907 != 3)
											{
												long num908 = LZ4_read_ARCH.Invoke(memPtr48);
												int num909 = num907;
												long num910 = num908;
												int num911 = InstructionHelper.Select(num909 == 3, 13, 12);
												num912 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num910 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num911)) : ((num910 << 24) * 889523592379L >>> (int)(uint)(64 - num911)));
											}
											else
											{
												int num913 = LZ4_read32.Invoke(memPtr48);
												int num914 = num907;
												int num915 = num913;
												num912 = ((num914 != 3) ? (num915 * -1640531535 >>> 20) : (num915 * -1640531535 >>> 19));
											}
											*(void**)((byte*)ptr511 + (nint)(uint)num912 * (nint)sizeof(void*)) = ptr512;
											if ((byte*)ptr455 + 65535 >= ptr438 && LZ4_read32.Invoke(ptr455) == LZ4_read32.Invoke(ptr438))
											{
												void* ptr514 = ptr447;
												ptr447 = (byte*)ptr514 + 1;
												ptr466 = ptr514;
												*(sbyte*)ptr466 = 0;
												continue;
											}
										}
										else
										{
											void* ptr515 = ptr438;
											int num916 = num780;
											void* memPtr49 = ptr515;
											int num921;
											if (num916 != 3)
											{
												long num917 = LZ4_read_ARCH.Invoke(memPtr49);
												int num918 = num916;
												long num919 = num917;
												int num920 = InstructionHelper.Select(num918 == 3, 13, 12);
												num921 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num919 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num920)) : ((num919 << 24) * 889523592379L >>> (int)(uint)(64 - num920)));
											}
											else
											{
												int num922 = LZ4_read32.Invoke(memPtr49);
												int num923 = num916;
												int num924 = num922;
												num921 = ((num923 != 3) ? (num924 * -1640531535 >>> 20) : (num924 * -1640531535 >>> 19));
											}
											int num925 = num921;
											int num926 = (int)((long)ptr438 - (long)ptr439);
											void* ptr516 = ptr437;
											int num927 = num925;
											int num928 = num780;
											void* ptr517 = ptr516;
											int num929 = num927;
											int num930 = num928 switch
											{
												2 => ((int*)ptr517)[(uint)num929], 
												3 => (ushort)((short*)ptr517)[(uint)num929], 
												_ => 0, 
											};
											switch (num779)
											{
											case 3:
												if ((uint)num930 < (uint)currentOffset5)
												{
													int num931 = num925;
													int num932 = 2;
													void* ptr518 = dictCtx5;
													int num933 = num931;
													num930 = num932 switch
													{
														2 => ((int*)ptr518)[(uint)num933], 
														3 => (ushort)((short*)ptr518)[(uint)num933], 
														_ => 0, 
													};
													ptr455 = (byte*)ptr446 + (uint)num930;
													ptr449 = ptr440;
													num930 += num785;
												}
												else
												{
													ptr455 = (byte*)ptr439 + (uint)num930;
													ptr449 = ptr436;
												}
												break;
											case 2:
												if ((uint)num930 < (uint)currentOffset5)
												{
													ptr455 = (byte*)ptr446 + (uint)num930;
													ptr449 = ptr440;
												}
												else
												{
													ptr455 = (byte*)ptr439 + (uint)num930;
													ptr449 = ptr436;
												}
												break;
											default:
												ptr455 = (byte*)ptr439 + (uint)num930;
												break;
											}
											void* ptr519 = ptr437;
											int num934 = num925;
											int num935 = num926;
											int num936 = num780;
											void* ptr520 = ptr519;
											int num937 = num934;
											int num938 = num935;
											switch (num936)
											{
											case 2:
												((int*)ptr520)[(uint)num937] = num938;
												break;
											case 3:
												((short*)ptr520)[(uint)num937] = (short)num938;
												break;
											}
											if ((num778 != 1 || (uint)num930 >= (uint)num787) && (num780 == 3 || (uint)(num930 + 65535) >= (uint)num926) && LZ4_read32.Invoke(ptr455) == LZ4_read32.Invoke(ptr438))
											{
												void* ptr521 = ptr447;
												ptr447 = (byte*)ptr521 + 1;
												ptr466 = ptr521;
												*(sbyte*)ptr466 = 0;
												if (num786 != 0)
												{
													num788 = num926 - num930;
												}
												continue;
											}
										}
										goto IL_fdc4;
									}
									goto IL_f267;
									IL_fdc4:
									sbyte* ptr522 = (sbyte*)ptr438 + 1;
									ptr438 = ptr522;
									int num939 = num780;
									void* memPtr50 = ptr522;
									int num944;
									if (num939 != 3)
									{
										long num940 = LZ4_read_ARCH.Invoke(memPtr50);
										int num941 = num939;
										long num942 = num940;
										int num943 = InstructionHelper.Select(num941 == 3, 13, 12);
										num944 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num942 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num943)) : ((num942 << 24) * 889523592379L >>> (int)(uint)(64 - num943)));
									}
									else
									{
										int num945 = LZ4_read32.Invoke(memPtr50);
										int num946 = num939;
										int num947 = num945;
										num944 = ((num946 != 3) ? (num947 * -1640531535 >>> 20) : (num947 * -1640531535 >>> 19));
									}
									num814 = num944;
									continue;
									IL_e497:
									if (num786 != 0)
									{
										num788 = num830 - num834;
									}
									goto IL_e4bd;
									continue;
									end_IL_dda3:
									break;
								}
							}
							long num948 = (long)ptr443 - (long)ptr442;
							if (num781 != 0 && (byte*)ptr447 + num948 + 1 + (ulong)(num948 + 255L - 15L) / 255uL > ptr448)
							{
								if (num781 != 2)
								{
									num789 = 0;
									goto IL_10127;
								}
								num948 = (long)ptr448 - (long)ptr447 - 1L;
								num948 -= (long)((ulong)(num948 + 256L - 15L) / 256uL);
							}
							if ((ulong)num948 >= 15uL)
							{
								long num949 = num948 - 15L;
								void* ptr523 = ptr447;
								ptr447 = (byte*)ptr523 + 1;
								*(sbyte*)ptr523 = -16;
								while ((ulong)num949 >= 255uL)
								{
									void* ptr524 = ptr447;
									ptr447 = (byte*)ptr524 + 1;
									*(sbyte*)ptr524 = -1;
									num949 -= 255L;
								}
								sbyte b19 = (sbyte)num949;
								void* ptr525 = ptr447;
								ptr447 = (byte*)ptr525 + 1;
								*(sbyte*)ptr525 = b19;
							}
							else
							{
								sbyte b20 = (sbyte)(num948 << 4);
								void* ptr526 = ptr447;
								ptr447 = (byte*)ptr526 + 1;
								*(sbyte*)ptr526 = b20;
							}
							llvm_memcpy_p0_p0_i64.Invoke(ptr447, ptr442, num948, isVolatile: false);
							ptr438 = (byte*)ptr442 + num948;
							ptr447 = (byte*)ptr447 + num948;
							if (num781 == 2)
							{
								*(int*)ptr434 = (int)((long)ptr438 - (long)ptr436);
							}
							num789 = (int)((long)ptr447 - (long)ptr435);
						}
						goto IL_10127;
					}
					if (num768 != 0 && num769 <= 0)
					{
						result5 = 0;
					}
					else
					{
						*(sbyte*)ptr427 = 0;
						if (num768 == 2)
						{
							*(int*)ptr426 = 0;
						}
						result5 = 1;
					}
				}
				goto IL_10131;
			}
			int num950 = 2;
			if (((LZ4_stream_t_internal*)state)->tableType != 0 && (((LZ4_stream_t_internal*)state)->tableType != num950 || (num950 == 3 && (uint)(((LZ4_stream_t_internal*)state)->currentOffset + srcSize) >= 65535u) || (num950 == 2 && (uint)((LZ4_stream_t_internal*)state)->currentOffset > 1073741824u) || num950 == 1 || srcSize >= 4096))
			{
				llvm_memset_p0_i64.Invoke(state, 0, 16384L, isVolatile: false);
				((LZ4_stream_t_internal*)state)->currentOffset = 0;
				((LZ4_stream_t_internal*)state)->tableType = 0;
			}
			if (((LZ4_stream_t_internal*)state)->currentOffset != 0 && num950 == 2)
			{
				((LZ4_stream_t_internal*)state)->currentOffset += 65536;
			}
			((LZ4_stream_t_internal*)state)->dictCtx = null;
			((LZ4_stream_t_internal*)state)->dictionary = null;
			((LZ4_stream_t_internal*)state)->dictSize = 0;
			int num951 = num;
			int num952 = 0;
			int num953 = 0;
			int num954 = 2;
			int num955 = 1;
			void* ptr527 = null;
			if ((uint)srcSize > 2113929216u)
			{
				result6 = 0;
			}
			else
			{
				if (srcSize != 0)
				{
					int num956 = num952;
					int num957 = num953;
					int num958 = num954;
					int num959 = num955;
					int num960 = dstCapacity;
					void* ptr528 = ptr527;
					int num961 = srcSize;
					void* ptr529 = dst;
					void* ptr530 = src;
					void* ptr531 = state;
					int num962 = num951;
					int num963 = num956;
					int num964 = num957;
					int num965 = num958;
					int num966 = num959;
					int num967 = num960;
					void* ptr532 = ptr528;
					int num968 = num961;
					void* ptr533 = ptr529;
					void* ptr534 = ptr530;
					void* ptr535 = ptr531;
					void* ptr536 = ptr534;
					int currentOffset6 = ((LZ4_stream_t_internal*)ptr535)->currentOffset;
					void* ptr537 = (byte*)ptr534 + (0L - (long)(uint)currentOffset6);
					void* dictCtx6 = ((LZ4_stream_t_internal*)ptr535)->dictCtx;
					void* ptr538 = ((num964 != 3) ? ((LZ4_stream_t_internal*)ptr535)->dictionary : ((LZ4_stream_t_internal*)dictCtx6)->dictionary);
					int num969 = ((num964 != 3) ? ((LZ4_stream_t_internal*)ptr535)->dictSize : ((LZ4_stream_t_internal*)dictCtx6)->dictSize);
					int num970 = ((num964 == 3) ? (currentOffset6 - ((LZ4_stream_t_internal*)dictCtx6)->currentOffset) : 0);
					int num971 = ((num964 != 2) ? ((num964 == 3) ? 1 : 0) : (-1));
					int num972 = currentOffset6 - num969;
					void* ptr539 = ((ptr538 == null) ? ptr538 : ((byte*)ptr538 + (uint)num969));
					void* ptr540 = ptr534;
					void* ptr541 = (byte*)ptr536 + num968;
					void* ptr542 = (byte*)ptr541 + -12 + 1;
					void* ptr543 = (byte*)ptr541 + -5;
					void* ptr544 = ((ptr538 != null) ? ((num964 != 3) ? ((byte*)ptr538 + (uint)num969 + (0L - (long)(uint)currentOffset6)) : ((byte*)ptr538 + (uint)num969 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx6)->currentOffset))) : null);
					void* ptr545 = ptr533;
					void* ptr546 = (byte*)ptr545 + num967;
					int num973 = 0;
					if (num965 != 3)
					{
					}
					if (num965 != 1)
					{
					}
					if (num966 == 2 && num967 < 1)
					{
						num974 = 0;
					}
					else
					{
						void* ptr547 = (byte*)ptr534 + (0L - (long)(uint)((num964 == 1) ? num969 : 0));
						if (num964 == 3)
						{
							((LZ4_stream_t_internal*)ptr535)->dictCtx = null;
							((LZ4_stream_t_internal*)ptr535)->dictSize = num968;
						}
						else
						{
							((LZ4_stream_t_internal*)ptr535)->dictSize += num968;
						}
						((LZ4_stream_t_internal*)ptr535)->currentOffset += num968;
						((LZ4_stream_t_internal*)ptr535)->tableType = num965;
						if (num968 >= 13)
						{
							void* ptr548 = ptr536;
							int num975 = num965;
							void* memPtr51 = ptr548;
							int num980;
							if (num975 != 3)
							{
								long num976 = LZ4_read_ARCH.Invoke(memPtr51);
								int num977 = num975;
								long num978 = num976;
								int num979 = InstructionHelper.Select(num977 == 3, 13, 12);
								num980 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num978 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num979)) : ((num978 << 24) * 889523592379L >>> (int)(uint)(64 - num979)));
							}
							else
							{
								int num981 = LZ4_read32.Invoke(memPtr51);
								int num982 = num975;
								int num983 = num981;
								num980 = ((num982 != 3) ? (num983 * -1640531535 >>> 20) : (num983 * -1640531535 >>> 19));
							}
							int num984 = num980;
							if (num965 == 1)
							{
								*(void**)((byte*)ptr535 + (nint)(uint)num984 * (nint)sizeof(void*)) = ptr536;
							}
							else
							{
								void* ptr549 = ptr535;
								int num985 = num984;
								int num986 = currentOffset6;
								int num987 = num965;
								void* ptr550 = ptr549;
								int num988 = num985;
								int num989 = num986;
								switch (num987)
								{
								case 2:
									((int*)ptr550)[(uint)num988] = num989;
									break;
								case 3:
									((short*)ptr550)[(uint)num988] = (short)num989;
									break;
								}
							}
							ptr536 = (byte*)ptr536 + 1;
							void* ptr551 = ptr536;
							int num990 = num965;
							void* memPtr52 = ptr551;
							int num995;
							if (num990 != 3)
							{
								long num991 = LZ4_read_ARCH.Invoke(memPtr52);
								int num992 = num990;
								long num993 = num991;
								int num994 = InstructionHelper.Select(num992 == 3, 13, 12);
								num995 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num993 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num994)) : ((num993 << 24) * 889523592379L >>> (int)(uint)(64 - num994)));
							}
							else
							{
								int num996 = LZ4_read32.Invoke(memPtr52);
								int num997 = num990;
								int num998 = num996;
								num995 = ((num997 != 3) ? (num998 * -1640531535 >>> 20) : (num998 * -1640531535 >>> 19));
							}
							int num999 = num995;
							while (true)
							{
								void* ptr553;
								if (num965 == 1)
								{
									void* ptr552 = ptr536;
									int num1000 = 1;
									int num1001 = num962 << 6;
									while (true)
									{
										int num1002 = num999;
										ptr536 = ptr552;
										ptr552 = (byte*)ptr552 + num1000;
										num1000 = checked(num1001++) >> 6;
										if (ptr552 > ptr542)
										{
											break;
										}
										ptr553 = LZ4_getPositionOnHash.Invoke(num1002, ptr535, num965);
										void* ptr554 = ptr552;
										int num1003 = num965;
										void* memPtr53 = ptr554;
										int num1008;
										if (num1003 != 3)
										{
											long num1004 = LZ4_read_ARCH.Invoke(memPtr53);
											int num1005 = num1003;
											long num1006 = num1004;
											int num1007 = InstructionHelper.Select(num1005 == 3, 13, 12);
											num1008 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num1006 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num1007)) : ((num1006 << 24) * 889523592379L >>> (int)(uint)(64 - num1007)));
										}
										else
										{
											int num1009 = LZ4_read32.Invoke(memPtr53);
											int num1010 = num1003;
											int num1011 = num1009;
											num1008 = ((num1010 != 3) ? (num1011 * -1640531535 >>> 20) : (num1011 * -1640531535 >>> 19));
										}
										num999 = num1008;
										*(void**)((byte*)ptr535 + (nint)(uint)num1002 * (nint)sizeof(void*)) = ptr536;
										if (((byte*)ptr553 + 65535 >= ptr536) ? (LZ4_read32.Invoke(ptr553) != LZ4_read32.Invoke(ptr536)) : true)
										{
											continue;
										}
										goto IL_1114c;
									}
									break;
								}
								void* ptr555 = ptr536;
								int num1012 = 1;
								int num1013 = num962 << 6;
								int num1015;
								int num1019;
								while (true)
								{
									int num1014 = num999;
									num1015 = (int)((long)ptr555 - (long)ptr537);
									void* ptr556 = ptr535;
									int num1016 = num1014;
									int num1017 = num965;
									void* ptr557 = ptr556;
									int num1018 = num1016;
									num1019 = num1017 switch
									{
										2 => ((int*)ptr557)[(uint)num1018], 
										3 => (ushort)((short*)ptr557)[(uint)num1018], 
										_ => 0, 
									};
									ptr536 = ptr555;
									ptr555 = (byte*)ptr555 + num1012;
									num1012 = checked(num1013++) >> 6;
									if (ptr555 > ptr542)
									{
										break;
									}
									switch (num964)
									{
									case 3:
										if ((uint)num1019 < (uint)currentOffset6)
										{
											int num1020 = num1014;
											int num1021 = 2;
											void* ptr558 = dictCtx6;
											int num1022 = num1020;
											num1019 = num1021 switch
											{
												2 => ((int*)ptr558)[(uint)num1022], 
												3 => (ushort)((short*)ptr558)[(uint)num1022], 
												_ => 0, 
											};
											ptr553 = (byte*)ptr544 + (uint)num1019;
											num1019 += num970;
											ptr547 = ptr538;
										}
										else
										{
											ptr553 = (byte*)ptr537 + (uint)num1019;
											ptr547 = ptr534;
										}
										break;
									case 2:
										if ((uint)num1019 < (uint)currentOffset6)
										{
											ptr553 = (byte*)ptr544 + (uint)num1019;
											ptr547 = ptr538;
										}
										else
										{
											ptr553 = (byte*)ptr537 + (uint)num1019;
											ptr547 = ptr534;
										}
										break;
									default:
										ptr553 = (byte*)ptr537 + (uint)num1019;
										break;
									}
									void* ptr559 = ptr555;
									int num1023 = num965;
									void* memPtr54 = ptr559;
									int num1028;
									if (num1023 != 3)
									{
										long num1024 = LZ4_read_ARCH.Invoke(memPtr54);
										int num1025 = num1023;
										long num1026 = num1024;
										int num1027 = InstructionHelper.Select(num1025 == 3, 13, 12);
										num1028 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num1026 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num1027)) : ((num1026 << 24) * 889523592379L >>> (int)(uint)(64 - num1027)));
									}
									else
									{
										int num1029 = LZ4_read32.Invoke(memPtr54);
										int num1030 = num1023;
										int num1031 = num1029;
										num1028 = ((num1030 != 3) ? (num1031 * -1640531535 >>> 20) : (num1031 * -1640531535 >>> 19));
									}
									num999 = num1028;
									void* ptr560 = ptr535;
									int num1032 = num1014;
									int num1033 = num1015;
									int num1034 = num965;
									void* ptr561 = ptr560;
									int num1035 = num1032;
									int num1036 = num1033;
									switch (num1034)
									{
									case 2:
										((int*)ptr561)[(uint)num1035] = num1036;
										break;
									case 3:
										((short*)ptr561)[(uint)num1035] = (short)num1036;
										break;
									}
									if ((num963 == 1 && (uint)num1019 < (uint)num972) || (num965 != 3 && (uint)(num1019 + 65535) < (uint)num1015) || LZ4_read32.Invoke(ptr553) != LZ4_read32.Invoke(ptr536))
									{
										continue;
									}
									goto IL_11126;
								}
								break;
								IL_1114c:
								void* ptr562 = ptr536;
								if (ptr553 > ptr547 && (byte)((sbyte*)ptr536)[-1] == (byte)((sbyte*)ptr553)[-1])
								{
									do
									{
										ptr536 = (byte*)ptr536 + -1;
										ptr553 = (byte*)ptr553 + -1;
									}
									while (ptr536 > ptr540 && ptr553 > ptr547 && (byte)((sbyte*)ptr536)[-1] == (byte)((sbyte*)ptr553)[-1]);
								}
								int num1037 = (int)((long)ptr536 - (long)ptr540);
								void* ptr563 = ptr545;
								ptr545 = (byte*)ptr563 + 1;
								void* ptr564 = ptr563;
								if (num966 == 1 && (byte*)ptr545 + (uint)num1037 + 8 + (uint)num1037 / 255u > ptr546)
								{
									goto IL_11266;
								}
								if (num966 == 2 && (byte*)ptr545 + (uint)(num1037 + 240) / 255u + (uint)num1037 + 2 + 1 + 12 + -4 > ptr546)
								{
									ptr545 = (byte*)ptr545 + -1;
									break;
								}
								if ((uint)num1037 >= 15u)
								{
									int num1038 = num1037 - 15;
									*(sbyte*)ptr564 = -16;
									while ((uint)num1038 >= 255u)
									{
										void* ptr565 = ptr545;
										ptr545 = (byte*)ptr565 + 1;
										*(sbyte*)ptr565 = -1;
										num1038 -= 255;
									}
									sbyte b21 = (sbyte)num1038;
									void* ptr566 = ptr545;
									ptr545 = (byte*)ptr566 + 1;
									*(sbyte*)ptr566 = b21;
								}
								else
								{
									*(sbyte*)ptr564 = (sbyte)(num1037 << 4);
								}
								byte* num1039 = (byte*)ptr545 + (uint)num1037;
								void* ptr567 = ptr540;
								void* ptr568 = ptr545;
								void* ptr569 = num1039;
								void* ptr570 = ptr567;
								void* ptr571 = ptr568;
								void* ptr572 = ptr570;
								void* ptr573 = ptr569;
								do
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr571, ptr572, 8L, isVolatile: false);
									ptr571 = (byte*)ptr571 + 8;
									ptr572 = (byte*)ptr572 + 8;
								}
								while (ptr571 < ptr573);
								ptr545 = (byte*)ptr545 + (uint)num1037;
								while (true)
								{
									if (num966 == 2 && (byte*)ptr545 + 2 + 1 + 12 + -4 > ptr546)
									{
										ptr545 = ptr564;
										goto end_IL_10a3a;
									}
									if (num971 != 0)
									{
										LZ4_writeLE16.Invoke(ptr545, (short)num973);
										ptr545 = (byte*)ptr545 + 2;
									}
									else
									{
										LZ4_writeLE16.Invoke(ptr545, (short)((long)ptr536 - (long)ptr553));
										ptr545 = (byte*)ptr545 + 2;
									}
									void* ptr574;
									int num1041;
									if ((num964 == 2 || num964 == 3) && ptr547 == ptr538)
									{
										ptr574 = (byte*)ptr536 + ((long)ptr539 - (long)ptr553);
										if (ptr574 > ptr543)
										{
											ptr574 = ptr543;
										}
										void* intPtr6 = ptr574;
										sbyte* ptr575 = (sbyte*)ptr553 + 4;
										sbyte* ptr576 = (sbyte*)ptr536 + 4;
										void* ptr577 = intPtr6;
										void* ptr578 = ptr575;
										void* ptr579 = ptr576;
										void* ptr580 = ptr579;
										if (ptr579 < (byte*)ptr577 + -7)
										{
											long num1040 = LZ4_read_ARCH.Invoke(ptr578) ^ LZ4_read_ARCH.Invoke(ptr579);
											if (num1040 != 0L)
											{
												num1041 = LZ4_NbCommonBytes.Invoke(num1040);
												goto IL_11732;
											}
											ptr579 = (byte*)ptr579 + 8;
											ptr578 = (byte*)ptr578 + 8;
										}
										while (true)
										{
											if (ptr579 < (byte*)ptr577 + -7)
											{
												long num1042 = LZ4_read_ARCH.Invoke(ptr578) ^ LZ4_read_ARCH.Invoke(ptr579);
												if (num1042 == 0L)
												{
													ptr579 = (byte*)ptr579 + 8;
													ptr578 = (byte*)ptr578 + 8;
													continue;
												}
												num1041 = (int)((long)((byte*)ptr579 + (uint)LZ4_NbCommonBytes.Invoke(num1042)) - (long)ptr580);
												break;
											}
											if (ptr579 < (byte*)ptr577 + -3 && LZ4_read32.Invoke(ptr578) == LZ4_read32.Invoke(ptr579))
											{
												ptr579 = (byte*)ptr579 + 4;
												ptr578 = (byte*)ptr578 + 4;
											}
											if (ptr579 < (byte*)ptr577 + -1 && (ushort)LZ4_read16.Invoke(ptr578) == (ushort)LZ4_read16.Invoke(ptr579))
											{
												ptr579 = (byte*)ptr579 + 2;
												ptr578 = (byte*)ptr578 + 2;
											}
											if (ptr579 < ptr577 && (byte)(*(sbyte*)ptr578) == (byte)(*(sbyte*)ptr579))
											{
												ptr579 = (byte*)ptr579 + 1;
											}
											num1041 = (int)((long)ptr579 - (long)ptr580);
											break;
										}
										goto IL_11732;
									}
									sbyte* ptr581 = (sbyte*)ptr553 + 4;
									sbyte* ptr582 = (sbyte*)ptr536 + 4;
									void* ptr583 = ptr543;
									void* ptr584 = ptr581;
									void* ptr585 = ptr582;
									void* ptr586 = ptr585;
									int num1044;
									if (ptr585 < (byte*)ptr583 + -7)
									{
										long num1043 = LZ4_read_ARCH.Invoke(ptr584) ^ LZ4_read_ARCH.Invoke(ptr585);
										if (num1043 != 0L)
										{
											num1044 = LZ4_NbCommonBytes.Invoke(num1043);
											goto IL_11bfd;
										}
										ptr585 = (byte*)ptr585 + 8;
										ptr584 = (byte*)ptr584 + 8;
									}
									while (true)
									{
										if (ptr585 < (byte*)ptr583 + -7)
										{
											long num1045 = LZ4_read_ARCH.Invoke(ptr584) ^ LZ4_read_ARCH.Invoke(ptr585);
											if (num1045 == 0L)
											{
												ptr585 = (byte*)ptr585 + 8;
												ptr584 = (byte*)ptr584 + 8;
												continue;
											}
											num1044 = (int)((long)((byte*)ptr585 + (uint)LZ4_NbCommonBytes.Invoke(num1045)) - (long)ptr586);
											break;
										}
										if (ptr585 < (byte*)ptr583 + -3 && LZ4_read32.Invoke(ptr584) == LZ4_read32.Invoke(ptr585))
										{
											ptr585 = (byte*)ptr585 + 4;
											ptr584 = (byte*)ptr584 + 4;
										}
										if (ptr585 < (byte*)ptr583 + -1 && (ushort)LZ4_read16.Invoke(ptr584) == (ushort)LZ4_read16.Invoke(ptr585))
										{
											ptr585 = (byte*)ptr585 + 2;
											ptr584 = (byte*)ptr584 + 2;
										}
										if (ptr585 < ptr583 && (byte)(*(sbyte*)ptr584) == (byte)(*(sbyte*)ptr585))
										{
											ptr585 = (byte*)ptr585 + 1;
										}
										num1044 = (int)((long)ptr585 - (long)ptr586);
										break;
									}
									goto IL_11bfd;
									IL_11bfd:
									int num1046 = num1044;
									ptr536 = (byte*)ptr536 + ((long)(uint)num1046 + 4L);
									goto IL_11c29;
									IL_11732:
									num1046 = num1041;
									ptr536 = (byte*)ptr536 + ((long)(uint)num1046 + 4L);
									if (ptr536 != ptr574)
									{
										goto IL_11c29;
									}
									void* ptr587 = ptr534;
									void* ptr588 = ptr574;
									void* ptr589 = ptr543;
									void* ptr590 = ptr587;
									void* ptr591 = ptr588;
									void* ptr592 = ptr591;
									int num1048;
									if (ptr591 < (byte*)ptr589 + -7)
									{
										long num1047 = LZ4_read_ARCH.Invoke(ptr590) ^ LZ4_read_ARCH.Invoke(ptr591);
										if (num1047 != 0L)
										{
											num1048 = LZ4_NbCommonBytes.Invoke(num1047);
											goto IL_11990;
										}
										ptr591 = (byte*)ptr591 + 8;
										ptr590 = (byte*)ptr590 + 8;
									}
									while (true)
									{
										if (ptr591 < (byte*)ptr589 + -7)
										{
											long num1049 = LZ4_read_ARCH.Invoke(ptr590) ^ LZ4_read_ARCH.Invoke(ptr591);
											if (num1049 == 0L)
											{
												ptr591 = (byte*)ptr591 + 8;
												ptr590 = (byte*)ptr590 + 8;
												continue;
											}
											num1048 = (int)((long)((byte*)ptr591 + (uint)LZ4_NbCommonBytes.Invoke(num1049)) - (long)ptr592);
											break;
										}
										if (ptr591 < (byte*)ptr589 + -3 && LZ4_read32.Invoke(ptr590) == LZ4_read32.Invoke(ptr591))
										{
											ptr591 = (byte*)ptr591 + 4;
											ptr590 = (byte*)ptr590 + 4;
										}
										if (ptr591 < (byte*)ptr589 + -1 && (ushort)LZ4_read16.Invoke(ptr590) == (ushort)LZ4_read16.Invoke(ptr591))
										{
											ptr591 = (byte*)ptr591 + 2;
											ptr590 = (byte*)ptr590 + 2;
										}
										if (ptr591 < ptr589 && (byte)(*(sbyte*)ptr590) == (byte)(*(sbyte*)ptr591))
										{
											ptr591 = (byte*)ptr591 + 1;
										}
										num1048 = (int)((long)ptr591 - (long)ptr592);
										break;
									}
									goto IL_11990;
									IL_11990:
									int num1050 = num1048;
									num1046 += num1050;
									ptr536 = (byte*)ptr536 + (uint)num1050;
									goto IL_11c29;
									IL_11c29:
									if (num966 != 0 && (byte*)ptr545 + 6 + (uint)(num1046 + 240) / 255u > ptr546)
									{
										if (num966 != 2)
										{
											break;
										}
										int num1051 = 14 + ((int)((long)ptr546 - (long)ptr545) - 1 - 5) * 255;
										ptr536 = (byte*)ptr536 + (0L - (long)(uint)(num1046 - num1051));
										num1046 = num1051;
										if (ptr536 <= ptr562)
										{
											for (void* ptr593 = ptr536; ptr593 <= ptr562; ptr593 = (byte*)ptr593 + 1)
											{
												void* ptr594 = ptr593;
												int num1052 = num965;
												void* memPtr55 = ptr594;
												int num1057;
												if (num1052 != 3)
												{
													long num1053 = LZ4_read_ARCH.Invoke(memPtr55);
													int num1054 = num1052;
													long num1055 = num1053;
													int num1056 = InstructionHelper.Select(num1054 == 3, 13, 12);
													num1057 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num1055 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num1056)) : ((num1055 << 24) * 889523592379L >>> (int)(uint)(64 - num1056)));
												}
												else
												{
													int num1058 = LZ4_read32.Invoke(memPtr55);
													int num1059 = num1052;
													int num1060 = num1058;
													num1057 = ((num1059 != 3) ? (num1060 * -1640531535 >>> 20) : (num1060 * -1640531535 >>> 19));
												}
												int num1061 = num1057;
												void* ptr595 = ptr535;
												int num1062 = num1061;
												int num1063 = num965;
												void* ptr596 = ptr595;
												int num1064 = num1062;
												switch (num1063)
												{
												case 1:
													*(IntPtr*)((byte*)ptr596 + (nint)(uint)num1064 * (nint)sizeof(void*)) = (nint)0;
													break;
												case 2:
													((int*)ptr596)[(uint)num1064] = 0;
													break;
												case 3:
													((short*)ptr596)[(uint)num1064] = 0;
													break;
												}
											}
										}
									}
									if ((uint)num1046 >= 15u)
									{
										void* ptr597 = ptr564;
										*(sbyte*)ptr597 = (sbyte)((byte)(*(sbyte*)ptr597) + 15);
										num1046 -= 15;
										LZ4_write32.Invoke(ptr545, -1);
										while ((uint)num1046 >= 1020u)
										{
											ptr545 = (byte*)ptr545 + 4;
											LZ4_write32.Invoke(ptr545, -1);
											num1046 -= 1020;
										}
										ptr545 = (byte*)ptr545 + (uint)num1046 / 255u;
										sbyte b22 = (sbyte)((uint)num1046 % 255u);
										void* ptr598 = ptr545;
										ptr545 = (byte*)ptr598 + 1;
										*(sbyte*)ptr598 = b22;
									}
									else
									{
										int num1065 = (byte)(sbyte)num1046;
										void* ptr599 = ptr564;
										*(sbyte*)ptr599 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr599)) + num1065);
									}
									ptr540 = ptr536;
									if (ptr536 >= ptr542)
									{
										goto end_IL_10a3a;
									}
									sbyte* ptr600 = (sbyte*)ptr536 + -2;
									int num1066 = num965;
									void* memPtr56 = ptr600;
									int num1071;
									if (num1066 != 3)
									{
										long num1067 = LZ4_read_ARCH.Invoke(memPtr56);
										int num1068 = num1066;
										long num1069 = num1067;
										int num1070 = InstructionHelper.Select(num1068 == 3, 13, 12);
										num1071 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num1069 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num1070)) : ((num1069 << 24) * 889523592379L >>> (int)(uint)(64 - num1070)));
									}
									else
									{
										int num1072 = LZ4_read32.Invoke(memPtr56);
										int num1073 = num1066;
										int num1074 = num1072;
										num1071 = ((num1073 != 3) ? (num1074 * -1640531535 >>> 20) : (num1074 * -1640531535 >>> 19));
									}
									int num1075 = num1071;
									if (num965 == 1)
									{
										*(byte**)((byte*)ptr535 + (nint)(uint)num1075 * (nint)sizeof(void*)) = (byte*)ptr536 + -2;
									}
									else
									{
										int num1076 = (int)((long)((byte*)ptr536 + -2) - (long)ptr537);
										void* ptr601 = ptr535;
										int num1077 = num1075;
										int num1078 = num1076;
										int num1079 = num965;
										void* ptr602 = ptr601;
										int num1080 = num1077;
										int num1081 = num1078;
										switch (num1079)
										{
										case 2:
											((int*)ptr602)[(uint)num1080] = num1081;
											break;
										case 3:
											((short*)ptr602)[(uint)num1080] = (short)num1081;
											break;
										}
									}
									if (num965 == 1)
									{
										void* ptr603 = ptr535;
										void* ptr604 = ptr536;
										int num1082 = num965;
										void* tableBase6 = ptr603;
										void* ptr605 = ptr604;
										void* ptr606 = ptr605;
										int num1083 = num1082;
										void* memPtr57 = ptr606;
										int h6;
										if (num1083 != 3)
										{
											long num1084 = LZ4_read_ARCH.Invoke(memPtr57);
											int num1085 = num1083;
											long num1086 = num1084;
											int num1087 = InstructionHelper.Select(num1085 == 3, 13, 12);
											h6 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num1086 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num1087)) : ((num1086 << 24) * 889523592379L >>> (int)(uint)(64 - num1087)));
										}
										else
										{
											int num1088 = LZ4_read32.Invoke(memPtr57);
											int num1089 = num1083;
											int num1090 = num1088;
											h6 = ((num1089 != 3) ? (num1090 * -1640531535 >>> 20) : (num1090 * -1640531535 >>> 19));
										}
										ptr553 = LZ4_getPositionOnHash.Invoke(h6, tableBase6, num1082);
										void* ptr607 = ptr535;
										void* ptr608 = ptr536;
										int num1091 = num965;
										void* ptr609 = ptr607;
										void* ptr610 = ptr608;
										void* ptr611 = ptr610;
										int num1092 = num1091;
										void* memPtr58 = ptr611;
										int num1097;
										if (num1092 != 3)
										{
											long num1093 = LZ4_read_ARCH.Invoke(memPtr58);
											int num1094 = num1092;
											long num1095 = num1093;
											int num1096 = InstructionHelper.Select(num1094 == 3, 13, 12);
											num1097 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num1095 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num1096)) : ((num1095 << 24) * 889523592379L >>> (int)(uint)(64 - num1096)));
										}
										else
										{
											int num1098 = LZ4_read32.Invoke(memPtr58);
											int num1099 = num1092;
											int num1100 = num1098;
											num1097 = ((num1099 != 3) ? (num1100 * -1640531535 >>> 20) : (num1100 * -1640531535 >>> 19));
										}
										*(void**)((byte*)ptr609 + (nint)(uint)num1097 * (nint)sizeof(void*)) = ptr610;
										if ((byte*)ptr553 + 65535 >= ptr536 && LZ4_read32.Invoke(ptr553) == LZ4_read32.Invoke(ptr536))
										{
											void* ptr612 = ptr545;
											ptr545 = (byte*)ptr612 + 1;
											ptr564 = ptr612;
											*(sbyte*)ptr564 = 0;
											continue;
										}
									}
									else
									{
										void* ptr613 = ptr536;
										int num1101 = num965;
										void* memPtr59 = ptr613;
										int num1106;
										if (num1101 != 3)
										{
											long num1102 = LZ4_read_ARCH.Invoke(memPtr59);
											int num1103 = num1101;
											long num1104 = num1102;
											int num1105 = InstructionHelper.Select(num1103 == 3, 13, 12);
											num1106 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num1104 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num1105)) : ((num1104 << 24) * 889523592379L >>> (int)(uint)(64 - num1105)));
										}
										else
										{
											int num1107 = LZ4_read32.Invoke(memPtr59);
											int num1108 = num1101;
											int num1109 = num1107;
											num1106 = ((num1108 != 3) ? (num1109 * -1640531535 >>> 20) : (num1109 * -1640531535 >>> 19));
										}
										int num1110 = num1106;
										int num1111 = (int)((long)ptr536 - (long)ptr537);
										void* ptr614 = ptr535;
										int num1112 = num1110;
										int num1113 = num965;
										void* ptr615 = ptr614;
										int num1114 = num1112;
										int num1115 = num1113 switch
										{
											2 => ((int*)ptr615)[(uint)num1114], 
											3 => (ushort)((short*)ptr615)[(uint)num1114], 
											_ => 0, 
										};
										switch (num964)
										{
										case 3:
											if ((uint)num1115 < (uint)currentOffset6)
											{
												int num1116 = num1110;
												int num1117 = 2;
												void* ptr616 = dictCtx6;
												int num1118 = num1116;
												num1115 = num1117 switch
												{
													2 => ((int*)ptr616)[(uint)num1118], 
													3 => (ushort)((short*)ptr616)[(uint)num1118], 
													_ => 0, 
												};
												ptr553 = (byte*)ptr544 + (uint)num1115;
												ptr547 = ptr538;
												num1115 += num970;
											}
											else
											{
												ptr553 = (byte*)ptr537 + (uint)num1115;
												ptr547 = ptr534;
											}
											break;
										case 2:
											if ((uint)num1115 < (uint)currentOffset6)
											{
												ptr553 = (byte*)ptr544 + (uint)num1115;
												ptr547 = ptr538;
											}
											else
											{
												ptr553 = (byte*)ptr537 + (uint)num1115;
												ptr547 = ptr534;
											}
											break;
										default:
											ptr553 = (byte*)ptr537 + (uint)num1115;
											break;
										}
										void* ptr617 = ptr535;
										int num1119 = num1110;
										int num1120 = num1111;
										int num1121 = num965;
										void* ptr618 = ptr617;
										int num1122 = num1119;
										int num1123 = num1120;
										switch (num1121)
										{
										case 2:
											((int*)ptr618)[(uint)num1122] = num1123;
											break;
										case 3:
											((short*)ptr618)[(uint)num1122] = (short)num1123;
											break;
										}
										if ((num963 != 1 || (uint)num1115 >= (uint)num972) && (num965 == 3 || (uint)(num1115 + 65535) >= (uint)num1111) && LZ4_read32.Invoke(ptr553) == LZ4_read32.Invoke(ptr536))
										{
											void* ptr619 = ptr545;
											ptr545 = (byte*)ptr619 + 1;
											ptr564 = ptr619;
											*(sbyte*)ptr564 = 0;
											if (num971 != 0)
											{
												num973 = num1111 - num1115;
											}
											continue;
										}
									}
									goto IL_12a50;
								}
								goto IL_11ef3;
								IL_12a50:
								sbyte* ptr620 = (sbyte*)ptr536 + 1;
								ptr536 = ptr620;
								int num1124 = num965;
								void* memPtr60 = ptr620;
								int num1129;
								if (num1124 != 3)
								{
									long num1125 = LZ4_read_ARCH.Invoke(memPtr60);
									int num1126 = num1124;
									long num1127 = num1125;
									int num1128 = InstructionHelper.Select(num1126 == 3, 13, 12);
									num1129 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num1127 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num1128)) : ((num1127 << 24) * 889523592379L >>> (int)(uint)(64 - num1128)));
								}
								else
								{
									int num1130 = LZ4_read32.Invoke(memPtr60);
									int num1131 = num1124;
									int num1132 = num1130;
									num1129 = ((num1131 != 3) ? (num1132 * -1640531535 >>> 20) : (num1132 * -1640531535 >>> 19));
								}
								num999 = num1129;
								continue;
								IL_11126:
								if (num971 != 0)
								{
									num973 = num1015 - num1019;
								}
								goto IL_1114c;
								continue;
								end_IL_10a3a:
								break;
							}
						}
						long num1133 = (long)ptr541 - (long)ptr540;
						if (num966 != 0 && (byte*)ptr545 + num1133 + 1 + (ulong)(num1133 + 255L - 15L) / 255uL > ptr546)
						{
							if (num966 != 2)
							{
								num974 = 0;
								goto IL_12db3;
							}
							num1133 = (long)ptr546 - (long)ptr545 - 1L;
							num1133 -= (long)((ulong)(num1133 + 256L - 15L) / 256uL);
						}
						if ((ulong)num1133 >= 15uL)
						{
							long num1134 = num1133 - 15L;
							void* ptr621 = ptr545;
							ptr545 = (byte*)ptr621 + 1;
							*(sbyte*)ptr621 = -16;
							while ((ulong)num1134 >= 255uL)
							{
								void* ptr622 = ptr545;
								ptr545 = (byte*)ptr622 + 1;
								*(sbyte*)ptr622 = -1;
								num1134 -= 255L;
							}
							sbyte b23 = (sbyte)num1134;
							void* ptr623 = ptr545;
							ptr545 = (byte*)ptr623 + 1;
							*(sbyte*)ptr623 = b23;
						}
						else
						{
							sbyte b24 = (sbyte)(num1133 << 4);
							void* ptr624 = ptr545;
							ptr545 = (byte*)ptr624 + 1;
							*(sbyte*)ptr624 = b24;
						}
						llvm_memcpy_p0_p0_i64.Invoke(ptr545, ptr540, num1133, isVolatile: false);
						ptr536 = (byte*)ptr540 + num1133;
						ptr545 = (byte*)ptr545 + num1133;
						if (num966 == 2)
						{
							*(int*)ptr532 = (int)((long)ptr536 - (long)ptr534);
						}
						num974 = (int)((long)ptr545 - (long)ptr533);
					}
					goto IL_12db3;
				}
				if (num955 != 0 && dstCapacity <= 0)
				{
					result6 = 0;
				}
				else
				{
					*(sbyte*)dst = 0;
					if (num955 == 2)
					{
						*(int*)ptr527 = 0;
					}
					result6 = 1;
				}
			}
			goto IL_12dbd;
		}
		IL_11266:
		num974 = 0;
		goto IL_12db3;
		IL_4f69:
		result = num31;
		goto IL_4f73;
		IL_8cfa:
		num409 = 0;
		goto IL_a8a2;
		IL_d5d9:
		return result4;
		IL_11ef3:
		num974 = 0;
		goto IL_12db3;
		IL_d5cf:
		result4 = num600;
		goto IL_d5d9;
		IL_f267:
		num789 = 0;
		goto IL_10127;
		IL_6c64:
		num219 = 0;
		goto IL_7b66;
		IL_10127:
		result5 = num789;
		goto IL_10131;
		IL_12dbd:
		return result6;
		IL_4f73:
		return result;
		IL_a8a2:
		result3 = num409;
		goto IL_a8ac;
		IL_7b66:
		result2 = num219;
		goto IL_7b70;
		IL_c6e3:
		num600 = 0;
		goto IL_d5cf;
		IL_ba53:
		num600 = 0;
		goto IL_d5cf;
		IL_5fbe:
		num219 = 0;
		goto IL_7b66;
		IL_12db3:
		result6 = num974;
		goto IL_12dbd;
		IL_10131:
		return result5;
		IL_4067:
		num31 = 0;
		goto IL_4f69;
		IL_e5d7:
		num789 = 0;
		goto IL_10127;
		IL_99a0:
		num409 = 0;
		goto IL_a8a2;
		IL_a8ac:
		return result3;
		IL_33c1:
		num31 = 0;
		goto IL_4f69;
		IL_7b70:
		return result2;
	}
}
