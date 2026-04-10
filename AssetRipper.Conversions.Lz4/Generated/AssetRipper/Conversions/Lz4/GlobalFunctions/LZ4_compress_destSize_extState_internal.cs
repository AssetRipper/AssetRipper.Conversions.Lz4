using System;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_destSize_extState_internal
{
	public unsafe static int Invoke(void* state, void* src, void* dst, void* srcSizePtr, int targetDstSize, int acceleration)
	{
		LZ4_initStream.Invoke(state, 16416L);
		int result;
		int num28;
		int result2;
		int num213;
		unchecked
		{
			if (targetDstSize >= LZ4_compressBound.Invoke(*(int*)srcSizePtr))
			{
				return LZ4_compress_fast_extState.Invoke(state, src, dst, *(int*)srcSizePtr, targetDstSize, acceleration);
			}
			if (*(int*)srcSizePtr < 65547)
			{
				int num = targetDstSize;
				void* ptr = srcSizePtr;
				int num2 = *(int*)srcSizePtr;
				void* ptr2 = dst;
				void* ptr3 = src;
				void* ptr4 = state;
				int num3 = acceleration;
				int num4 = 0;
				int num5 = 0;
				int num6 = 3;
				int num7 = 2;
				int num8 = num;
				void* ptr5 = ptr;
				int num9 = num2;
				void* ptr6 = ptr2;
				void* ptr7 = ptr3;
				void* ptr8 = ptr4;
				if ((uint)num9 > 2113929216u)
				{
					result = 0;
				}
				else
				{
					if (num9 != 0)
					{
						int num10 = num4;
						int num11 = num5;
						int num12 = num6;
						int num13 = num7;
						int num14 = num8;
						void* ptr9 = ptr5;
						int num15 = num9;
						void* ptr10 = ptr6;
						void* ptr11 = ptr7;
						void* ptr12 = ptr8;
						int num16 = num3;
						int num17 = num10;
						int num18 = num11;
						int num19 = num12;
						int num20 = num13;
						int num21 = num14;
						void* ptr13 = ptr9;
						int num22 = num15;
						void* ptr14 = ptr10;
						void* ptr15 = ptr11;
						void* ptr16 = ptr12;
						void* ptr17 = ptr15;
						int currentOffset = ((LZ4_stream_t_internal*)ptr16)->currentOffset;
						void* ptr18 = (byte*)ptr15 + (0L - (long)(uint)currentOffset);
						void* dictCtx = ((LZ4_stream_t_internal*)ptr16)->dictCtx;
						void* ptr19 = ((num18 != 3) ? ((LZ4_stream_t_internal*)ptr16)->dictionary : ((LZ4_stream_t_internal*)dictCtx)->dictionary);
						int num23 = ((num18 != 3) ? ((LZ4_stream_t_internal*)ptr16)->dictSize : ((LZ4_stream_t_internal*)dictCtx)->dictSize);
						int num24 = ((num18 == 3) ? (currentOffset - ((LZ4_stream_t_internal*)dictCtx)->currentOffset) : 0);
						int num25 = ((num18 != 2) ? ((num18 == 3) ? 1 : 0) : (-1));
						int num26 = currentOffset - num23;
						void* ptr20 = ((ptr19 == null) ? ptr19 : ((byte*)ptr19 + (uint)num23));
						void* ptr21 = ptr15;
						void* ptr22 = (byte*)ptr17 + num22;
						void* ptr23 = (byte*)ptr22 + -12 + 1;
						void* ptr24 = (byte*)ptr22 + -5;
						void* ptr25 = ((ptr19 != null) ? ((num18 != 3) ? ((byte*)ptr19 + (uint)num23 + (0L - (long)(uint)currentOffset)) : ((byte*)ptr19 + (uint)num23 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx)->currentOffset))) : null);
						void* ptr26 = ptr14;
						void* ptr27 = (byte*)ptr26 + num21;
						int num27 = 0;
						if (num19 != 3)
						{
						}
						if (num19 != 1)
						{
						}
						if (num20 == 2 && num21 < 1)
						{
							num28 = 0;
						}
						else
						{
							void* ptr28 = (byte*)ptr15 + (0L - (long)(uint)((num18 == 1) ? num23 : 0));
							if (num18 == 3)
							{
								((LZ4_stream_t_internal*)ptr16)->dictCtx = null;
								((LZ4_stream_t_internal*)ptr16)->dictSize = num22;
							}
							else
							{
								((LZ4_stream_t_internal*)ptr16)->dictSize += num22;
							}
							((LZ4_stream_t_internal*)ptr16)->currentOffset += num22;
							((LZ4_stream_t_internal*)ptr16)->tableType = num19;
							if (num22 >= 13)
							{
								void* ptr29 = ptr17;
								int num29 = num19;
								void* memPtr = ptr29;
								int num34;
								if (num29 != 3)
								{
									long num30 = LZ4_read_ARCH.Invoke(memPtr);
									int num31 = num29;
									long num32 = num30;
									int num33 = InstructionHelper.Select(num31 == 3, 13, 12);
									num34 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num32 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num33)) : ((num32 << 24) * 889523592379L >>> (int)(uint)(64 - num33)));
								}
								else
								{
									int num35 = LZ4_read32.Invoke(memPtr);
									int num36 = num29;
									int num37 = num35;
									num34 = ((num36 != 3) ? (num37 * -1640531535 >>> 20) : (num37 * -1640531535 >>> 19));
								}
								int num38 = num34;
								if (num19 == 1)
								{
									*(void**)((byte*)ptr16 + (nint)(uint)num38 * (nint)sizeof(void*)) = ptr17;
								}
								else
								{
									void* ptr30 = ptr16;
									int num39 = num38;
									int num40 = currentOffset;
									int num41 = num19;
									void* ptr31 = ptr30;
									int num42 = num39;
									int num43 = num40;
									switch (num41)
									{
									case 2:
										((int*)ptr31)[(uint)num42] = num43;
										break;
									case 3:
										((short*)ptr31)[(uint)num42] = (short)num43;
										break;
									}
								}
								ptr17 = (byte*)ptr17 + 1;
								void* ptr32 = ptr17;
								int num44 = num19;
								void* memPtr2 = ptr32;
								int num49;
								if (num44 != 3)
								{
									long num45 = LZ4_read_ARCH.Invoke(memPtr2);
									int num46 = num44;
									long num47 = num45;
									int num48 = InstructionHelper.Select(num46 == 3, 13, 12);
									num49 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num47 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num48)) : ((num47 << 24) * 889523592379L >>> (int)(uint)(64 - num48)));
								}
								else
								{
									int num50 = LZ4_read32.Invoke(memPtr2);
									int num51 = num44;
									int num52 = num50;
									num49 = ((num51 != 3) ? (num52 * -1640531535 >>> 20) : (num52 * -1640531535 >>> 19));
								}
								int num53 = num49;
								while (true)
								{
									void* ptr34;
									if (num19 == 1)
									{
										void* ptr33 = ptr17;
										int num54 = 1;
										int num55 = num16 << 6;
										while (true)
										{
											int num56 = num53;
											ptr17 = ptr33;
											ptr33 = (byte*)ptr33 + num54;
											num54 = checked(num55++) >> 6;
											if (ptr33 > ptr23)
											{
												break;
											}
											ptr34 = LZ4_getPositionOnHash.Invoke(num56, ptr16, num19);
											void* ptr35 = ptr33;
											int num57 = num19;
											void* memPtr3 = ptr35;
											int num62;
											if (num57 != 3)
											{
												long num58 = LZ4_read_ARCH.Invoke(memPtr3);
												int num59 = num57;
												long num60 = num58;
												int num61 = InstructionHelper.Select(num59 == 3, 13, 12);
												num62 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num60 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num61)) : ((num60 << 24) * 889523592379L >>> (int)(uint)(64 - num61)));
											}
											else
											{
												int num63 = LZ4_read32.Invoke(memPtr3);
												int num64 = num57;
												int num65 = num63;
												num62 = ((num64 != 3) ? (num65 * -1640531535 >>> 20) : (num65 * -1640531535 >>> 19));
											}
											num53 = num62;
											*(void**)((byte*)ptr16 + (nint)(uint)num56 * (nint)sizeof(void*)) = ptr17;
											if (((byte*)ptr34 + 65535 >= ptr17) ? (LZ4_read32.Invoke(ptr34) != LZ4_read32.Invoke(ptr17)) : true)
											{
												continue;
											}
											goto IL_193f;
										}
										break;
									}
									void* ptr36 = ptr17;
									int num66 = 1;
									int num67 = num16 << 6;
									int num69;
									int num73;
									while (true)
									{
										int num68 = num53;
										num69 = (int)((long)ptr36 - (long)ptr18);
										void* ptr37 = ptr16;
										int num70 = num68;
										int num71 = num19;
										void* ptr38 = ptr37;
										int num72 = num70;
										num73 = num71 switch
										{
											2 => ((int*)ptr38)[(uint)num72], 
											3 => (ushort)((short*)ptr38)[(uint)num72], 
											_ => 0, 
										};
										ptr17 = ptr36;
										ptr36 = (byte*)ptr36 + num66;
										num66 = checked(num67++) >> 6;
										if (ptr36 > ptr23)
										{
											break;
										}
										switch (num18)
										{
										case 3:
											if ((uint)num73 < (uint)currentOffset)
											{
												int num74 = num68;
												int num75 = 2;
												void* ptr39 = dictCtx;
												int num76 = num74;
												num73 = num75 switch
												{
													2 => ((int*)ptr39)[(uint)num76], 
													3 => (ushort)((short*)ptr39)[(uint)num76], 
													_ => 0, 
												};
												ptr34 = (byte*)ptr25 + (uint)num73;
												num73 += num24;
												ptr28 = ptr19;
											}
											else
											{
												ptr34 = (byte*)ptr18 + (uint)num73;
												ptr28 = ptr15;
											}
											break;
										case 2:
											if ((uint)num73 < (uint)currentOffset)
											{
												ptr34 = (byte*)ptr25 + (uint)num73;
												ptr28 = ptr19;
											}
											else
											{
												ptr34 = (byte*)ptr18 + (uint)num73;
												ptr28 = ptr15;
											}
											break;
										default:
											ptr34 = (byte*)ptr18 + (uint)num73;
											break;
										}
										void* ptr40 = ptr36;
										int num77 = num19;
										void* memPtr4 = ptr40;
										int num82;
										if (num77 != 3)
										{
											long num78 = LZ4_read_ARCH.Invoke(memPtr4);
											int num79 = num77;
											long num80 = num78;
											int num81 = InstructionHelper.Select(num79 == 3, 13, 12);
											num82 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num80 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num81)) : ((num80 << 24) * 889523592379L >>> (int)(uint)(64 - num81)));
										}
										else
										{
											int num83 = LZ4_read32.Invoke(memPtr4);
											int num84 = num77;
											int num85 = num83;
											num82 = ((num84 != 3) ? (num85 * -1640531535 >>> 20) : (num85 * -1640531535 >>> 19));
										}
										num53 = num82;
										void* ptr41 = ptr16;
										int num86 = num68;
										int num87 = num69;
										int num88 = num19;
										void* ptr42 = ptr41;
										int num89 = num86;
										int num90 = num87;
										switch (num88)
										{
										case 2:
											((int*)ptr42)[(uint)num89] = num90;
											break;
										case 3:
											((short*)ptr42)[(uint)num89] = (short)num90;
											break;
										}
										if ((num17 == 1 && (uint)num73 < (uint)num26) || (num19 != 3 && (uint)(num73 + 65535) < (uint)num69) || LZ4_read32.Invoke(ptr34) != LZ4_read32.Invoke(ptr17))
										{
											continue;
										}
										goto IL_1919;
									}
									break;
									IL_193f:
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
									int num91 = (int)((long)ptr17 - (long)ptr21);
									void* ptr44 = ptr26;
									ptr26 = (byte*)ptr44 + 1;
									void* ptr45 = ptr44;
									if (num20 == 1 && (byte*)ptr26 + (uint)num91 + 8 + (uint)num91 / 255u > ptr27)
									{
										goto IL_1a59;
									}
									if (num20 == 2 && (byte*)ptr26 + (uint)(num91 + 240) / 255u + (uint)num91 + 2 + 1 + 12 + -4 > ptr27)
									{
										ptr26 = (byte*)ptr26 + -1;
										break;
									}
									if ((uint)num91 >= 15u)
									{
										int num92 = num91 - 15;
										*(sbyte*)ptr45 = -16;
										while ((uint)num92 >= 255u)
										{
											void* ptr46 = ptr26;
											ptr26 = (byte*)ptr46 + 1;
											*(sbyte*)ptr46 = -1;
											num92 -= 255;
										}
										sbyte b = (sbyte)num92;
										void* ptr47 = ptr26;
										ptr26 = (byte*)ptr47 + 1;
										*(sbyte*)ptr47 = b;
									}
									else
									{
										*(sbyte*)ptr45 = (sbyte)(num91 << 4);
									}
									byte* num93 = (byte*)ptr26 + (uint)num91;
									void* ptr48 = ptr21;
									void* ptr49 = ptr26;
									void* ptr50 = num93;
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
									ptr26 = (byte*)ptr26 + (uint)num91;
									while (true)
									{
										if (num20 == 2 && (byte*)ptr26 + 2 + 1 + 12 + -4 > ptr27)
										{
											ptr26 = ptr45;
											goto end_IL_1247;
										}
										if (num25 != 0)
										{
											LZ4_writeLE16.Invoke(ptr26, (short)num27);
											ptr26 = (byte*)ptr26 + 2;
										}
										else
										{
											LZ4_writeLE16.Invoke(ptr26, (short)((long)ptr17 - (long)ptr34));
											ptr26 = (byte*)ptr26 + 2;
										}
										void* ptr55;
										int num95;
										if ((num18 == 2 || num18 == 3) && ptr28 == ptr19)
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
												long num94 = LZ4_read_ARCH.Invoke(ptr59) ^ LZ4_read_ARCH.Invoke(ptr60);
												if (num94 != 0L)
												{
													num95 = LZ4_NbCommonBytes.Invoke(num94);
													goto IL_1e8c;
												}
												ptr60 = (byte*)ptr60 + 8;
												ptr59 = (byte*)ptr59 + 8;
											}
											while (true)
											{
												if (ptr60 < (byte*)ptr58 + -7)
												{
													long num96 = LZ4_read_ARCH.Invoke(ptr59) ^ LZ4_read_ARCH.Invoke(ptr60);
													if (num96 == 0L)
													{
														ptr60 = (byte*)ptr60 + 8;
														ptr59 = (byte*)ptr59 + 8;
														continue;
													}
													num95 = (int)((long)((byte*)ptr60 + (uint)LZ4_NbCommonBytes.Invoke(num96)) - (long)ptr61);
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
												num95 = (int)((long)ptr60 - (long)ptr61);
												break;
											}
											goto IL_1e8c;
										}
										sbyte* ptr62 = (sbyte*)ptr34 + 4;
										sbyte* ptr63 = (sbyte*)ptr17 + 4;
										void* ptr64 = ptr24;
										void* ptr65 = ptr62;
										void* ptr66 = ptr63;
										void* ptr67 = ptr66;
										int num98;
										if (ptr66 < (byte*)ptr64 + -7)
										{
											long num97 = LZ4_read_ARCH.Invoke(ptr65) ^ LZ4_read_ARCH.Invoke(ptr66);
											if (num97 != 0L)
											{
												num98 = LZ4_NbCommonBytes.Invoke(num97);
												goto IL_2265;
											}
											ptr66 = (byte*)ptr66 + 8;
											ptr65 = (byte*)ptr65 + 8;
										}
										while (true)
										{
											if (ptr66 < (byte*)ptr64 + -7)
											{
												long num99 = LZ4_read_ARCH.Invoke(ptr65) ^ LZ4_read_ARCH.Invoke(ptr66);
												if (num99 == 0L)
												{
													ptr66 = (byte*)ptr66 + 8;
													ptr65 = (byte*)ptr65 + 8;
													continue;
												}
												num98 = (int)((long)((byte*)ptr66 + (uint)LZ4_NbCommonBytes.Invoke(num99)) - (long)ptr67);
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
											num98 = (int)((long)ptr66 - (long)ptr67);
											break;
										}
										goto IL_2265;
										IL_2265:
										int num100 = num98;
										ptr17 = (byte*)ptr17 + ((long)(uint)num100 + 4L);
										goto IL_228f;
										IL_1e8c:
										num100 = num95;
										ptr17 = (byte*)ptr17 + ((long)(uint)num100 + 4L);
										if (ptr17 != ptr55)
										{
											goto IL_228f;
										}
										void* ptr68 = ptr15;
										void* ptr69 = ptr55;
										void* ptr70 = ptr24;
										void* ptr71 = ptr68;
										void* ptr72 = ptr69;
										void* ptr73 = ptr72;
										int num102;
										if (ptr72 < (byte*)ptr70 + -7)
										{
											long num101 = LZ4_read_ARCH.Invoke(ptr71) ^ LZ4_read_ARCH.Invoke(ptr72);
											if (num101 != 0L)
											{
												num102 = LZ4_NbCommonBytes.Invoke(num101);
												goto IL_2071;
											}
											ptr72 = (byte*)ptr72 + 8;
											ptr71 = (byte*)ptr71 + 8;
										}
										while (true)
										{
											if (ptr72 < (byte*)ptr70 + -7)
											{
												long num103 = LZ4_read_ARCH.Invoke(ptr71) ^ LZ4_read_ARCH.Invoke(ptr72);
												if (num103 == 0L)
												{
													ptr72 = (byte*)ptr72 + 8;
													ptr71 = (byte*)ptr71 + 8;
													continue;
												}
												num102 = (int)((long)((byte*)ptr72 + (uint)LZ4_NbCommonBytes.Invoke(num103)) - (long)ptr73);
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
											num102 = (int)((long)ptr72 - (long)ptr73);
											break;
										}
										goto IL_2071;
										IL_2071:
										int num104 = num102;
										num100 += num104;
										ptr17 = (byte*)ptr17 + (uint)num104;
										goto IL_228f;
										IL_228f:
										if (num20 != 0 && (byte*)ptr26 + 6 + (uint)(num100 + 240) / 255u > ptr27)
										{
											if (num20 != 2)
											{
												break;
											}
											int num105 = 14 + ((int)((long)ptr27 - (long)ptr26) - 1 - 5) * 255;
											ptr17 = (byte*)ptr17 + (0L - (long)(uint)(num100 - num105));
											num100 = num105;
											if (ptr17 <= ptr43)
											{
												for (void* ptr74 = ptr17; ptr74 <= ptr43; ptr74 = (byte*)ptr74 + 1)
												{
													void* ptr75 = ptr74;
													int num106 = num19;
													void* memPtr5 = ptr75;
													int num111;
													if (num106 != 3)
													{
														long num107 = LZ4_read_ARCH.Invoke(memPtr5);
														int num108 = num106;
														long num109 = num107;
														int num110 = InstructionHelper.Select(num108 == 3, 13, 12);
														num111 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num109 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num110)) : ((num109 << 24) * 889523592379L >>> (int)(uint)(64 - num110)));
													}
													else
													{
														int num112 = LZ4_read32.Invoke(memPtr5);
														int num113 = num106;
														int num114 = num112;
														num111 = ((num113 != 3) ? (num114 * -1640531535 >>> 20) : (num114 * -1640531535 >>> 19));
													}
													int num115 = num111;
													void* ptr76 = ptr16;
													int num116 = num115;
													int num117 = num19;
													void* ptr77 = ptr76;
													int num118 = num116;
													switch (num117)
													{
													case 1:
														*(IntPtr*)((byte*)ptr77 + (nint)(uint)num118 * (nint)sizeof(void*)) = (nint)0;
														break;
													case 2:
														((int*)ptr77)[(uint)num118] = 0;
														break;
													case 3:
														((short*)ptr77)[(uint)num118] = 0;
														break;
													}
												}
											}
										}
										if ((uint)num100 >= 15u)
										{
											void* ptr78 = ptr45;
											*(sbyte*)ptr78 = (sbyte)((byte)(*(sbyte*)ptr78) + 15);
											num100 -= 15;
											LZ4_write32.Invoke(ptr26, -1);
											while ((uint)num100 >= 1020u)
											{
												ptr26 = (byte*)ptr26 + 4;
												LZ4_write32.Invoke(ptr26, -1);
												num100 -= 1020;
											}
											ptr26 = (byte*)ptr26 + (uint)num100 / 255u;
											sbyte b2 = (sbyte)((uint)num100 % 255u);
											void* ptr79 = ptr26;
											ptr26 = (byte*)ptr79 + 1;
											*(sbyte*)ptr79 = b2;
										}
										else
										{
											int num119 = (byte)(sbyte)num100;
											void* ptr80 = ptr45;
											*(sbyte*)ptr80 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr80)) + num119);
										}
										ptr21 = ptr17;
										if (ptr17 >= ptr23)
										{
											goto end_IL_1247;
										}
										sbyte* ptr81 = (sbyte*)ptr17 + -2;
										int num120 = num19;
										void* memPtr6 = ptr81;
										int num125;
										if (num120 != 3)
										{
											long num121 = LZ4_read_ARCH.Invoke(memPtr6);
											int num122 = num120;
											long num123 = num121;
											int num124 = InstructionHelper.Select(num122 == 3, 13, 12);
											num125 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num123 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num124)) : ((num123 << 24) * 889523592379L >>> (int)(uint)(64 - num124)));
										}
										else
										{
											int num126 = LZ4_read32.Invoke(memPtr6);
											int num127 = num120;
											int num128 = num126;
											num125 = ((num127 != 3) ? (num128 * -1640531535 >>> 20) : (num128 * -1640531535 >>> 19));
										}
										int num129 = num125;
										if (num19 == 1)
										{
											*(byte**)((byte*)ptr16 + (nint)(uint)num129 * (nint)sizeof(void*)) = (byte*)ptr17 + -2;
										}
										else
										{
											int num130 = (int)((long)((byte*)ptr17 + -2) - (long)ptr18);
											void* ptr82 = ptr16;
											int num131 = num129;
											int num132 = num130;
											int num133 = num19;
											void* ptr83 = ptr82;
											int num134 = num131;
											int num135 = num132;
											switch (num133)
											{
											case 2:
												((int*)ptr83)[(uint)num134] = num135;
												break;
											case 3:
												((short*)ptr83)[(uint)num134] = (short)num135;
												break;
											}
										}
										if (num19 == 1)
										{
											void* ptr84 = ptr16;
											void* ptr85 = ptr17;
											int num136 = num19;
											void* tableBase = ptr84;
											void* ptr86 = ptr85;
											void* ptr87 = ptr86;
											int num137 = num136;
											void* memPtr7 = ptr87;
											int h;
											if (num137 != 3)
											{
												long num138 = LZ4_read_ARCH.Invoke(memPtr7);
												int num139 = num137;
												long num140 = num138;
												int num141 = InstructionHelper.Select(num139 == 3, 13, 12);
												h = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num140 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num141)) : ((num140 << 24) * 889523592379L >>> (int)(uint)(64 - num141)));
											}
											else
											{
												int num142 = LZ4_read32.Invoke(memPtr7);
												int num143 = num137;
												int num144 = num142;
												h = ((num143 != 3) ? (num144 * -1640531535 >>> 20) : (num144 * -1640531535 >>> 19));
											}
											ptr34 = LZ4_getPositionOnHash.Invoke(h, tableBase, num136);
											void* ptr88 = ptr16;
											void* ptr89 = ptr17;
											int num145 = num19;
											void* ptr90 = ptr88;
											void* ptr91 = ptr89;
											void* ptr92 = ptr91;
											int num146 = num145;
											void* memPtr8 = ptr92;
											int num151;
											if (num146 != 3)
											{
												long num147 = LZ4_read_ARCH.Invoke(memPtr8);
												int num148 = num146;
												long num149 = num147;
												int num150 = InstructionHelper.Select(num148 == 3, 13, 12);
												num151 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num149 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num150)) : ((num149 << 24) * 889523592379L >>> (int)(uint)(64 - num150)));
											}
											else
											{
												int num152 = LZ4_read32.Invoke(memPtr8);
												int num153 = num146;
												int num154 = num152;
												num151 = ((num153 != 3) ? (num154 * -1640531535 >>> 20) : (num154 * -1640531535 >>> 19));
											}
											*(void**)((byte*)ptr90 + (nint)(uint)num151 * (nint)sizeof(void*)) = ptr91;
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
											int num155 = num19;
											void* memPtr9 = ptr94;
											int num160;
											if (num155 != 3)
											{
												long num156 = LZ4_read_ARCH.Invoke(memPtr9);
												int num157 = num155;
												long num158 = num156;
												int num159 = InstructionHelper.Select(num157 == 3, 13, 12);
												num160 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num158 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num159)) : ((num158 << 24) * 889523592379L >>> (int)(uint)(64 - num159)));
											}
											else
											{
												int num161 = LZ4_read32.Invoke(memPtr9);
												int num162 = num155;
												int num163 = num161;
												num160 = ((num162 != 3) ? (num163 * -1640531535 >>> 20) : (num163 * -1640531535 >>> 19));
											}
											int num164 = num160;
											int num165 = (int)((long)ptr17 - (long)ptr18);
											void* ptr95 = ptr16;
											int num166 = num164;
											int num167 = num19;
											void* ptr96 = ptr95;
											int num168 = num166;
											int num169 = num167 switch
											{
												2 => ((int*)ptr96)[(uint)num168], 
												3 => (ushort)((short*)ptr96)[(uint)num168], 
												_ => 0, 
											};
											switch (num18)
											{
											case 3:
												if ((uint)num169 < (uint)currentOffset)
												{
													int num170 = num164;
													int num171 = 2;
													void* ptr97 = dictCtx;
													int num172 = num170;
													num169 = num171 switch
													{
														2 => ((int*)ptr97)[(uint)num172], 
														3 => (ushort)((short*)ptr97)[(uint)num172], 
														_ => 0, 
													};
													ptr34 = (byte*)ptr25 + (uint)num169;
													ptr28 = ptr19;
													num169 += num24;
												}
												else
												{
													ptr34 = (byte*)ptr18 + (uint)num169;
													ptr28 = ptr15;
												}
												break;
											case 2:
												if ((uint)num169 < (uint)currentOffset)
												{
													ptr34 = (byte*)ptr25 + (uint)num169;
													ptr28 = ptr19;
												}
												else
												{
													ptr34 = (byte*)ptr18 + (uint)num169;
													ptr28 = ptr15;
												}
												break;
											default:
												ptr34 = (byte*)ptr18 + (uint)num169;
												break;
											}
											void* ptr98 = ptr16;
											int num173 = num164;
											int num174 = num165;
											int num175 = num19;
											void* ptr99 = ptr98;
											int num176 = num173;
											int num177 = num174;
											switch (num175)
											{
											case 2:
												((int*)ptr99)[(uint)num176] = num177;
												break;
											case 3:
												((short*)ptr99)[(uint)num176] = (short)num177;
												break;
											}
											if ((num17 != 1 || (uint)num169 >= (uint)num26) && (num19 == 3 || (uint)(num169 + 65535) >= (uint)num165) && LZ4_read32.Invoke(ptr34) == LZ4_read32.Invoke(ptr17))
											{
												void* ptr100 = ptr26;
												ptr26 = (byte*)ptr100 + 1;
												ptr45 = ptr100;
												*(sbyte*)ptr45 = 0;
												if (num25 != 0)
												{
													num27 = num165 - num169;
												}
												continue;
											}
										}
										goto IL_2fdf;
									}
									goto IL_253c;
									IL_2fdf:
									sbyte* ptr101 = (sbyte*)ptr17 + 1;
									ptr17 = ptr101;
									int num178 = num19;
									void* memPtr10 = ptr101;
									int num183;
									if (num178 != 3)
									{
										long num179 = LZ4_read_ARCH.Invoke(memPtr10);
										int num180 = num178;
										long num181 = num179;
										int num182 = InstructionHelper.Select(num180 == 3, 13, 12);
										num183 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num181 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num182)) : ((num181 << 24) * 889523592379L >>> (int)(uint)(64 - num182)));
									}
									else
									{
										int num184 = LZ4_read32.Invoke(memPtr10);
										int num185 = num178;
										int num186 = num184;
										num183 = ((num185 != 3) ? (num186 * -1640531535 >>> 20) : (num186 * -1640531535 >>> 19));
									}
									num53 = num183;
									continue;
									IL_1919:
									if (num25 != 0)
									{
										num27 = num69 - num73;
									}
									goto IL_193f;
									continue;
									end_IL_1247:
									break;
								}
							}
							long num187 = (long)ptr22 - (long)ptr21;
							if (num20 != 0 && (byte*)ptr26 + num187 + 1 + (ulong)(num187 + 255L - 15L) / 255uL > ptr27)
							{
								if (num20 != 2)
								{
									num28 = 0;
									goto IL_3342;
								}
								num187 = (long)ptr27 - (long)ptr26 - 1L;
								num187 -= (long)((ulong)(num187 + 256L - 15L) / 256uL);
							}
							if ((ulong)num187 >= 15uL)
							{
								long num188 = num187 - 15L;
								void* ptr102 = ptr26;
								ptr26 = (byte*)ptr102 + 1;
								*(sbyte*)ptr102 = -16;
								while ((ulong)num188 >= 255uL)
								{
									void* ptr103 = ptr26;
									ptr26 = (byte*)ptr103 + 1;
									*(sbyte*)ptr103 = -1;
									num188 -= 255L;
								}
								sbyte b3 = (sbyte)num188;
								void* ptr104 = ptr26;
								ptr26 = (byte*)ptr104 + 1;
								*(sbyte*)ptr104 = b3;
							}
							else
							{
								sbyte b4 = (sbyte)(num187 << 4);
								void* ptr105 = ptr26;
								ptr26 = (byte*)ptr105 + 1;
								*(sbyte*)ptr105 = b4;
							}
							llvm_memcpy_p0_p0_i64.Invoke(ptr26, ptr21, num187, isVolatile: false);
							ptr17 = (byte*)ptr21 + num187;
							ptr26 = (byte*)ptr26 + num187;
							if (num20 == 2)
							{
								*(int*)ptr13 = (int)((long)ptr17 - (long)ptr15);
							}
							num28 = (int)((long)ptr26 - (long)ptr14);
						}
						goto IL_3342;
					}
					if (num7 != 0 && num8 <= 0)
					{
						result = 0;
					}
					else
					{
						*(sbyte*)ptr6 = 0;
						if (num7 == 2)
						{
							*(int*)ptr5 = 0;
						}
						result = 1;
					}
				}
				goto IL_334c;
			}
			int num189 = *(int*)srcSizePtr;
			int num190 = 0;
			int num191 = 0;
			int num192 = 2;
			int num193 = 2;
			int num194 = num189;
			if ((uint)num194 > 2113929216u)
			{
				result2 = 0;
			}
			else
			{
				if (num194 != 0)
				{
					int num195 = num190;
					int num196 = num191;
					int num197 = num192;
					int num198 = num193;
					int num199 = targetDstSize;
					void* ptr106 = srcSizePtr;
					int num200 = num194;
					void* ptr107 = dst;
					void* ptr108 = src;
					void* ptr109 = state;
					int num201 = acceleration;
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
										goto IL_4233;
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
									goto IL_420d;
								}
								break;
								IL_4233:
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
									goto IL_434d;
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
										goto end_IL_3b21;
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
												goto IL_4780;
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
										goto IL_4780;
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
											goto IL_4b59;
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
									goto IL_4b59;
									IL_4b59:
									int num285 = num283;
									ptr114 = (byte*)ptr114 + ((long)(uint)num285 + 4L);
									goto IL_4b83;
									IL_4780:
									num285 = num280;
									ptr114 = (byte*)ptr114 + ((long)(uint)num285 + 4L);
									if (ptr114 != ptr152)
									{
										goto IL_4b83;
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
											goto IL_4965;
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
									goto IL_4965;
									IL_4965:
									int num289 = num287;
									num285 += num289;
									ptr114 = (byte*)ptr114 + (uint)num289;
									goto IL_4b83;
									IL_4b83:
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
										goto end_IL_3b21;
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
									goto IL_5900;
								}
								goto IL_4e2d;
								IL_5900:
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
								IL_420d:
								if (num210 != 0)
								{
									num212 = num254 - num258;
								}
								goto IL_4233;
								continue;
								end_IL_3b21:
								break;
							}
						}
						long num372 = (long)ptr119 - (long)ptr118;
						if (num205 != 0 && (byte*)ptr123 + num372 + 1 + (ulong)(num372 + 255L - 15L) / 255uL > ptr124)
						{
							if (num205 != 2)
							{
								num213 = 0;
								goto IL_5c63;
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
					goto IL_5c63;
				}
				if (num193 != 0 && targetDstSize <= 0)
				{
					result2 = 0;
				}
				else
				{
					*(sbyte*)dst = 0;
					if (num193 == 2)
					{
						*(int*)srcSizePtr = 0;
					}
					result2 = 1;
				}
			}
			goto IL_5c6d;
		}
		IL_5c63:
		result2 = num213;
		goto IL_5c6d;
		IL_1a59:
		num28 = 0;
		goto IL_3342;
		IL_253c:
		num28 = 0;
		goto IL_3342;
		IL_5c6d:
		return result2;
		IL_434d:
		num213 = 0;
		goto IL_5c63;
		IL_334c:
		return result;
		IL_3342:
		result = num28;
		goto IL_334c;
		IL_4e2d:
		num213 = 0;
		goto IL_5c63;
	}
}
