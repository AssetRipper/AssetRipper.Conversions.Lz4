using System;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_fast_continue
{
	public unsafe static int Invoke(void* LZ4_stream, void* source, void* dest, int inputSize, int maxOutputSize, int acceleration)
	{
		int num = acceleration;
		int result;
		int num30;
		int result2;
		int num219;
		int num390;
		int num409;
		int num580;
		int num599;
		int num770;
		int num789;
		int num955;
		int num974;
		unchecked
		{
			void* ptr = ((((LZ4_stream_t_internal*)LZ4_stream)->dictSize == 0) ? null : ((byte*)((LZ4_stream_t_internal*)LZ4_stream)->dictionary + (uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize));
			LZ4_renormDictT.Invoke(LZ4_stream, inputSize);
			if (num < 1)
			{
				num = 1;
			}
			if (num > 65537)
			{
				num = 65537;
			}
			if ((uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize < 4u && ptr != source && inputSize > 0 && ((LZ4_stream_t_internal*)LZ4_stream)->dictCtx == null)
			{
				((LZ4_stream_t_internal*)LZ4_stream)->dictSize = 0;
				((LZ4_stream_t_internal*)LZ4_stream)->dictionary = source;
				ptr = source;
			}
			void* ptr2 = (byte*)source + inputSize;
			if (ptr2 > ((LZ4_stream_t_internal*)LZ4_stream)->dictionary && ptr2 < ptr)
			{
				((LZ4_stream_t_internal*)LZ4_stream)->dictSize = (int)((long)ptr - (long)ptr2);
				if ((uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize > 65536u)
				{
					((LZ4_stream_t_internal*)LZ4_stream)->dictSize = 65536;
				}
				if ((uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize < 4u)
				{
					((LZ4_stream_t_internal*)LZ4_stream)->dictSize = 0;
				}
				((LZ4_stream_t_internal*)LZ4_stream)->dictionary = (byte*)ptr + (0L - (long)(uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize);
			}
			if (ptr == source)
			{
				if ((uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize < 65536u && (uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize < (uint)((LZ4_stream_t_internal*)LZ4_stream)->currentOffset)
				{
					int num2 = num;
					int num3 = maxOutputSize;
					int num4 = inputSize;
					void* ptr3 = dest;
					void* ptr4 = source;
					void* ptr5 = LZ4_stream;
					int num5 = num2;
					int num6 = 1;
					int num7 = 1;
					int num8 = 2;
					int num9 = 1;
					int num10 = num3;
					void* ptr6 = null;
					int num11 = num4;
					void* ptr7 = ptr3;
					void* ptr8 = ptr4;
					void* ptr9 = ptr5;
					if ((uint)num11 > 2113929216u)
					{
						result = 0;
					}
					else
					{
						if (num11 != 0)
						{
							int num12 = num6;
							int num13 = num7;
							int num14 = num8;
							int num15 = num9;
							int num16 = num10;
							void* ptr10 = ptr6;
							int num17 = num11;
							void* ptr11 = ptr7;
							void* ptr12 = ptr8;
							void* ptr13 = ptr9;
							int num18 = num5;
							int num19 = num12;
							int num20 = num13;
							int num21 = num14;
							int num22 = num15;
							int num23 = num16;
							void* ptr14 = ptr10;
							int num24 = num17;
							void* ptr15 = ptr11;
							void* ptr16 = ptr12;
							void* ptr17 = ptr13;
							void* ptr18 = ptr16;
							int currentOffset = ((LZ4_stream_t_internal*)ptr17)->currentOffset;
							void* ptr19 = (byte*)ptr16 + (0L - (long)(uint)currentOffset);
							void* dictCtx = ((LZ4_stream_t_internal*)ptr17)->dictCtx;
							void* ptr20 = ((num20 != 3) ? ((LZ4_stream_t_internal*)ptr17)->dictionary : ((LZ4_stream_t_internal*)dictCtx)->dictionary);
							int num25 = ((num20 != 3) ? ((LZ4_stream_t_internal*)ptr17)->dictSize : ((LZ4_stream_t_internal*)dictCtx)->dictSize);
							int num26 = ((num20 == 3) ? (currentOffset - ((LZ4_stream_t_internal*)dictCtx)->currentOffset) : 0);
							int num27 = ((num20 != 2) ? ((num20 == 3) ? 1 : 0) : (-1));
							int num28 = currentOffset - num25;
							void* ptr21 = ((ptr20 == null) ? ptr20 : ((byte*)ptr20 + (uint)num25));
							void* ptr22 = ptr16;
							void* ptr23 = (byte*)ptr18 + num24;
							void* ptr24 = (byte*)ptr23 + -12 + 1;
							void* ptr25 = (byte*)ptr23 + -5;
							void* ptr26 = ((ptr20 != null) ? ((num20 != 3) ? ((byte*)ptr20 + (uint)num25 + (0L - (long)(uint)currentOffset)) : ((byte*)ptr20 + (uint)num25 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx)->currentOffset))) : null);
							void* ptr27 = ptr15;
							void* ptr28 = (byte*)ptr27 + num23;
							int num29 = 0;
							if (num21 != 3)
							{
							}
							if (num21 != 1)
							{
							}
							if (num22 == 2 && num23 < 1)
							{
								num30 = 0;
							}
							else
							{
								void* ptr29 = (byte*)ptr16 + (0L - (long)(uint)((num20 == 1) ? num25 : 0));
								if (num20 == 3)
								{
									((LZ4_stream_t_internal*)ptr17)->dictCtx = null;
									((LZ4_stream_t_internal*)ptr17)->dictSize = num24;
								}
								else
								{
									((LZ4_stream_t_internal*)ptr17)->dictSize += num24;
								}
								((LZ4_stream_t_internal*)ptr17)->currentOffset += num24;
								((LZ4_stream_t_internal*)ptr17)->tableType = num21;
								if (num24 >= 13)
								{
									void* ptr30 = ptr18;
									int num31 = num21;
									void* memPtr = ptr30;
									int num36;
									if (num31 != 3)
									{
										long num32 = LZ4_read_ARCH.Invoke(memPtr);
										int num33 = num31;
										long num34 = num32;
										int num35 = InstructionHelper.Select(num33 == 3, 13, 12);
										num36 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num34 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num35)) : ((num34 << 24) * 889523592379L >>> (int)(uint)(64 - num35)));
									}
									else
									{
										int num37 = LZ4_read32.Invoke(memPtr);
										int num38 = num31;
										int num39 = num37;
										num36 = ((num38 != 3) ? (num39 * -1640531535 >>> 20) : (num39 * -1640531535 >>> 19));
									}
									int num40 = num36;
									if (num21 == 1)
									{
										*(void**)((byte*)ptr17 + (nint)(uint)num40 * (nint)sizeof(void*)) = ptr18;
									}
									else
									{
										void* ptr31 = ptr17;
										int num41 = num40;
										int num42 = currentOffset;
										int num43 = num21;
										void* ptr32 = ptr31;
										int num44 = num41;
										int num45 = num42;
										switch (num43)
										{
										case 2:
											((int*)ptr32)[(uint)num44] = num45;
											break;
										case 3:
											((short*)ptr32)[(uint)num44] = (short)num45;
											break;
										}
									}
									ptr18 = (byte*)ptr18 + 1;
									void* ptr33 = ptr18;
									int num46 = num21;
									void* memPtr2 = ptr33;
									int num51;
									if (num46 != 3)
									{
										long num47 = LZ4_read_ARCH.Invoke(memPtr2);
										int num48 = num46;
										long num49 = num47;
										int num50 = InstructionHelper.Select(num48 == 3, 13, 12);
										num51 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num49 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num50)) : ((num49 << 24) * 889523592379L >>> (int)(uint)(64 - num50)));
									}
									else
									{
										int num52 = LZ4_read32.Invoke(memPtr2);
										int num53 = num46;
										int num54 = num52;
										num51 = ((num53 != 3) ? (num54 * -1640531535 >>> 20) : (num54 * -1640531535 >>> 19));
									}
									int num55 = num51;
									while (true)
									{
										void* ptr35;
										if (num21 == 1)
										{
											void* ptr34 = ptr18;
											int num56 = 1;
											int num57 = num18 << 6;
											while (true)
											{
												int num58 = num55;
												ptr18 = ptr34;
												ptr34 = (byte*)ptr34 + num56;
												num56 = checked(num57++) >> 6;
												if (ptr34 > ptr24)
												{
													break;
												}
												ptr35 = LZ4_getPositionOnHash.Invoke(num58, ptr17, num21);
												void* ptr36 = ptr34;
												int num59 = num21;
												void* memPtr3 = ptr36;
												int num64;
												if (num59 != 3)
												{
													long num60 = LZ4_read_ARCH.Invoke(memPtr3);
													int num61 = num59;
													long num62 = num60;
													int num63 = InstructionHelper.Select(num61 == 3, 13, 12);
													num64 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num62 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num63)) : ((num62 << 24) * 889523592379L >>> (int)(uint)(64 - num63)));
												}
												else
												{
													int num65 = LZ4_read32.Invoke(memPtr3);
													int num66 = num59;
													int num67 = num65;
													num64 = ((num66 != 3) ? (num67 * -1640531535 >>> 20) : (num67 * -1640531535 >>> 19));
												}
												num55 = num64;
												*(void**)((byte*)ptr17 + (nint)(uint)num58 * (nint)sizeof(void*)) = ptr18;
												if (((byte*)ptr35 + 65535 >= ptr18) ? (LZ4_read32.Invoke(ptr35) != LZ4_read32.Invoke(ptr18)) : true)
												{
													continue;
												}
												goto IL_32c5;
											}
											break;
										}
										void* ptr37 = ptr18;
										int num68 = 1;
										int num69 = num18 << 6;
										int num71;
										int num75;
										while (true)
										{
											int num70 = num55;
											num71 = (int)((long)ptr37 - (long)ptr19);
											void* ptr38 = ptr17;
											int num72 = num70;
											int num73 = num21;
											void* ptr39 = ptr38;
											int num74 = num72;
											num75 = num73 switch
											{
												2 => ((int*)ptr39)[(uint)num74], 
												3 => (ushort)((short*)ptr39)[(uint)num74], 
												_ => 0, 
											};
											ptr18 = ptr37;
											ptr37 = (byte*)ptr37 + num68;
											num68 = checked(num69++) >> 6;
											if (ptr37 > ptr24)
											{
												break;
											}
											switch (num20)
											{
											case 3:
												if ((uint)num75 < (uint)currentOffset)
												{
													int num76 = num70;
													int num77 = 2;
													void* ptr40 = dictCtx;
													int num78 = num76;
													num75 = num77 switch
													{
														2 => ((int*)ptr40)[(uint)num78], 
														3 => (ushort)((short*)ptr40)[(uint)num78], 
														_ => 0, 
													};
													ptr35 = (byte*)ptr26 + (uint)num75;
													num75 += num26;
													ptr29 = ptr20;
												}
												else
												{
													ptr35 = (byte*)ptr19 + (uint)num75;
													ptr29 = ptr16;
												}
												break;
											case 2:
												if ((uint)num75 < (uint)currentOffset)
												{
													ptr35 = (byte*)ptr26 + (uint)num75;
													ptr29 = ptr20;
												}
												else
												{
													ptr35 = (byte*)ptr19 + (uint)num75;
													ptr29 = ptr16;
												}
												break;
											default:
												ptr35 = (byte*)ptr19 + (uint)num75;
												break;
											}
											void* ptr41 = ptr37;
											int num79 = num21;
											void* memPtr4 = ptr41;
											int num84;
											if (num79 != 3)
											{
												long num80 = LZ4_read_ARCH.Invoke(memPtr4);
												int num81 = num79;
												long num82 = num80;
												int num83 = InstructionHelper.Select(num81 == 3, 13, 12);
												num84 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num82 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num83)) : ((num82 << 24) * 889523592379L >>> (int)(uint)(64 - num83)));
											}
											else
											{
												int num85 = LZ4_read32.Invoke(memPtr4);
												int num86 = num79;
												int num87 = num85;
												num84 = ((num86 != 3) ? (num87 * -1640531535 >>> 20) : (num87 * -1640531535 >>> 19));
											}
											num55 = num84;
											void* ptr42 = ptr17;
											int num88 = num70;
											int num89 = num71;
											int num90 = num21;
											void* ptr43 = ptr42;
											int num91 = num88;
											int num92 = num89;
											switch (num90)
											{
											case 2:
												((int*)ptr43)[(uint)num91] = num92;
												break;
											case 3:
												((short*)ptr43)[(uint)num91] = (short)num92;
												break;
											}
											if ((num19 == 1 && (uint)num75 < (uint)num28) || (num21 != 3 && (uint)(num75 + 65535) < (uint)num71) || LZ4_read32.Invoke(ptr35) != LZ4_read32.Invoke(ptr18))
											{
												continue;
											}
											goto IL_329f;
										}
										break;
										IL_32c5:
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
										int num93 = (int)((long)ptr18 - (long)ptr22);
										void* ptr45 = ptr27;
										ptr27 = (byte*)ptr45 + 1;
										void* ptr46 = ptr45;
										if (num22 == 1 && (byte*)ptr27 + (uint)num93 + 8 + (uint)num93 / 255u > ptr28)
										{
											goto IL_33df;
										}
										if (num22 == 2 && (byte*)ptr27 + (uint)(num93 + 240) / 255u + (uint)num93 + 2 + 1 + 12 + -4 > ptr28)
										{
											ptr27 = (byte*)ptr27 + -1;
											break;
										}
										if ((uint)num93 >= 15u)
										{
											int num94 = num93 - 15;
											*(sbyte*)ptr46 = -16;
											while ((uint)num94 >= 255u)
											{
												void* ptr47 = ptr27;
												ptr27 = (byte*)ptr47 + 1;
												*(sbyte*)ptr47 = -1;
												num94 -= 255;
											}
											sbyte b = (sbyte)num94;
											void* ptr48 = ptr27;
											ptr27 = (byte*)ptr48 + 1;
											*(sbyte*)ptr48 = b;
										}
										else
										{
											*(sbyte*)ptr46 = (sbyte)(num93 << 4);
										}
										byte* num95 = (byte*)ptr27 + (uint)num93;
										void* ptr49 = ptr22;
										void* ptr50 = ptr27;
										void* ptr51 = num95;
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
										ptr27 = (byte*)ptr27 + (uint)num93;
										while (true)
										{
											if (num22 == 2 && (byte*)ptr27 + 2 + 1 + 12 + -4 > ptr28)
											{
												ptr27 = ptr46;
												goto end_IL_2b7f;
											}
											if (num27 != 0)
											{
												LZ4_writeLE16.Invoke(ptr27, (short)num29);
												ptr27 = (byte*)ptr27 + 2;
											}
											else
											{
												LZ4_writeLE16.Invoke(ptr27, (short)((long)ptr18 - (long)ptr35));
												ptr27 = (byte*)ptr27 + 2;
											}
											void* ptr56;
											int num97;
											if ((num20 == 2 || num20 == 3) && ptr29 == ptr20)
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
													long num96 = LZ4_read_ARCH.Invoke(ptr60) ^ LZ4_read_ARCH.Invoke(ptr61);
													if (num96 != 0L)
													{
														num97 = LZ4_NbCommonBytes.Invoke(num96);
														goto IL_38ab;
													}
													ptr61 = (byte*)ptr61 + 8;
													ptr60 = (byte*)ptr60 + 8;
												}
												while (true)
												{
													if (ptr61 < (byte*)ptr59 + -7)
													{
														long num98 = LZ4_read_ARCH.Invoke(ptr60) ^ LZ4_read_ARCH.Invoke(ptr61);
														if (num98 == 0L)
														{
															ptr61 = (byte*)ptr61 + 8;
															ptr60 = (byte*)ptr60 + 8;
															continue;
														}
														num97 = (int)((long)((byte*)ptr61 + (uint)LZ4_NbCommonBytes.Invoke(num98)) - (long)ptr62);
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
													num97 = (int)((long)ptr61 - (long)ptr62);
													break;
												}
												goto IL_38ab;
											}
											sbyte* ptr63 = (sbyte*)ptr35 + 4;
											sbyte* ptr64 = (sbyte*)ptr18 + 4;
											void* ptr65 = ptr25;
											void* ptr66 = ptr63;
											void* ptr67 = ptr64;
											void* ptr68 = ptr67;
											int num100;
											if (ptr67 < (byte*)ptr65 + -7)
											{
												long num99 = LZ4_read_ARCH.Invoke(ptr66) ^ LZ4_read_ARCH.Invoke(ptr67);
												if (num99 != 0L)
												{
													num100 = LZ4_NbCommonBytes.Invoke(num99);
													goto IL_3d76;
												}
												ptr67 = (byte*)ptr67 + 8;
												ptr66 = (byte*)ptr66 + 8;
											}
											while (true)
											{
												if (ptr67 < (byte*)ptr65 + -7)
												{
													long num101 = LZ4_read_ARCH.Invoke(ptr66) ^ LZ4_read_ARCH.Invoke(ptr67);
													if (num101 == 0L)
													{
														ptr67 = (byte*)ptr67 + 8;
														ptr66 = (byte*)ptr66 + 8;
														continue;
													}
													num100 = (int)((long)((byte*)ptr67 + (uint)LZ4_NbCommonBytes.Invoke(num101)) - (long)ptr68);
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
												num100 = (int)((long)ptr67 - (long)ptr68);
												break;
											}
											goto IL_3d76;
											IL_3d76:
											int num102 = num100;
											ptr18 = (byte*)ptr18 + ((long)(uint)num102 + 4L);
											goto IL_3da2;
											IL_38ab:
											num102 = num97;
											ptr18 = (byte*)ptr18 + ((long)(uint)num102 + 4L);
											if (ptr18 != ptr56)
											{
												goto IL_3da2;
											}
											void* ptr69 = ptr16;
											void* ptr70 = ptr56;
											void* ptr71 = ptr25;
											void* ptr72 = ptr69;
											void* ptr73 = ptr70;
											void* ptr74 = ptr73;
											int num104;
											if (ptr73 < (byte*)ptr71 + -7)
											{
												long num103 = LZ4_read_ARCH.Invoke(ptr72) ^ LZ4_read_ARCH.Invoke(ptr73);
												if (num103 != 0L)
												{
													num104 = LZ4_NbCommonBytes.Invoke(num103);
													goto IL_3b09;
												}
												ptr73 = (byte*)ptr73 + 8;
												ptr72 = (byte*)ptr72 + 8;
											}
											while (true)
											{
												if (ptr73 < (byte*)ptr71 + -7)
												{
													long num105 = LZ4_read_ARCH.Invoke(ptr72) ^ LZ4_read_ARCH.Invoke(ptr73);
													if (num105 == 0L)
													{
														ptr73 = (byte*)ptr73 + 8;
														ptr72 = (byte*)ptr72 + 8;
														continue;
													}
													num104 = (int)((long)((byte*)ptr73 + (uint)LZ4_NbCommonBytes.Invoke(num105)) - (long)ptr74);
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
												num104 = (int)((long)ptr73 - (long)ptr74);
												break;
											}
											goto IL_3b09;
											IL_3b09:
											int num106 = num104;
											num102 += num106;
											ptr18 = (byte*)ptr18 + (uint)num106;
											goto IL_3da2;
											IL_3da2:
											if (num22 != 0 && (byte*)ptr27 + 6 + (uint)(num102 + 240) / 255u > ptr28)
											{
												if (num22 != 2)
												{
													break;
												}
												int num107 = 14 + ((int)((long)ptr28 - (long)ptr27) - 1 - 5) * 255;
												ptr18 = (byte*)ptr18 + (0L - (long)(uint)(num102 - num107));
												num102 = num107;
												if (ptr18 <= ptr44)
												{
													for (void* ptr75 = ptr18; ptr75 <= ptr44; ptr75 = (byte*)ptr75 + 1)
													{
														void* ptr76 = ptr75;
														int num108 = num21;
														void* memPtr5 = ptr76;
														int num113;
														if (num108 != 3)
														{
															long num109 = LZ4_read_ARCH.Invoke(memPtr5);
															int num110 = num108;
															long num111 = num109;
															int num112 = InstructionHelper.Select(num110 == 3, 13, 12);
															num113 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num111 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num112)) : ((num111 << 24) * 889523592379L >>> (int)(uint)(64 - num112)));
														}
														else
														{
															int num114 = LZ4_read32.Invoke(memPtr5);
															int num115 = num108;
															int num116 = num114;
															num113 = ((num115 != 3) ? (num116 * -1640531535 >>> 20) : (num116 * -1640531535 >>> 19));
														}
														int num117 = num113;
														void* ptr77 = ptr17;
														int num118 = num117;
														int num119 = num21;
														void* ptr78 = ptr77;
														int num120 = num118;
														switch (num119)
														{
														case 1:
															*(IntPtr*)((byte*)ptr78 + (nint)(uint)num120 * (nint)sizeof(void*)) = (nint)0;
															break;
														case 2:
															((int*)ptr78)[(uint)num120] = 0;
															break;
														case 3:
															((short*)ptr78)[(uint)num120] = 0;
															break;
														}
													}
												}
											}
											if ((uint)num102 >= 15u)
											{
												void* ptr79 = ptr46;
												*(sbyte*)ptr79 = (sbyte)((byte)(*(sbyte*)ptr79) + 15);
												num102 -= 15;
												LZ4_write32.Invoke(ptr27, -1);
												while ((uint)num102 >= 1020u)
												{
													ptr27 = (byte*)ptr27 + 4;
													LZ4_write32.Invoke(ptr27, -1);
													num102 -= 1020;
												}
												ptr27 = (byte*)ptr27 + (uint)num102 / 255u;
												sbyte b2 = (sbyte)((uint)num102 % 255u);
												void* ptr80 = ptr27;
												ptr27 = (byte*)ptr80 + 1;
												*(sbyte*)ptr80 = b2;
											}
											else
											{
												int num121 = (byte)(sbyte)num102;
												void* ptr81 = ptr46;
												*(sbyte*)ptr81 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr81)) + num121);
											}
											ptr22 = ptr18;
											if (ptr18 >= ptr24)
											{
												goto end_IL_2b7f;
											}
											sbyte* ptr82 = (sbyte*)ptr18 + -2;
											int num122 = num21;
											void* memPtr6 = ptr82;
											int num127;
											if (num122 != 3)
											{
												long num123 = LZ4_read_ARCH.Invoke(memPtr6);
												int num124 = num122;
												long num125 = num123;
												int num126 = InstructionHelper.Select(num124 == 3, 13, 12);
												num127 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num125 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num126)) : ((num125 << 24) * 889523592379L >>> (int)(uint)(64 - num126)));
											}
											else
											{
												int num128 = LZ4_read32.Invoke(memPtr6);
												int num129 = num122;
												int num130 = num128;
												num127 = ((num129 != 3) ? (num130 * -1640531535 >>> 20) : (num130 * -1640531535 >>> 19));
											}
											int num131 = num127;
											if (num21 == 1)
											{
												*(byte**)((byte*)ptr17 + (nint)(uint)num131 * (nint)sizeof(void*)) = (byte*)ptr18 + -2;
											}
											else
											{
												int num132 = (int)((long)((byte*)ptr18 + -2) - (long)ptr19);
												void* ptr83 = ptr17;
												int num133 = num131;
												int num134 = num132;
												int num135 = num21;
												void* ptr84 = ptr83;
												int num136 = num133;
												int num137 = num134;
												switch (num135)
												{
												case 2:
													((int*)ptr84)[(uint)num136] = num137;
													break;
												case 3:
													((short*)ptr84)[(uint)num136] = (short)num137;
													break;
												}
											}
											if (num21 == 1)
											{
												void* ptr85 = ptr17;
												void* ptr86 = ptr18;
												int num138 = num21;
												void* tableBase = ptr85;
												void* ptr87 = ptr86;
												void* ptr88 = ptr87;
												int num139 = num138;
												void* memPtr7 = ptr88;
												int h;
												if (num139 != 3)
												{
													long num140 = LZ4_read_ARCH.Invoke(memPtr7);
													int num141 = num139;
													long num142 = num140;
													int num143 = InstructionHelper.Select(num141 == 3, 13, 12);
													h = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num142 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num143)) : ((num142 << 24) * 889523592379L >>> (int)(uint)(64 - num143)));
												}
												else
												{
													int num144 = LZ4_read32.Invoke(memPtr7);
													int num145 = num139;
													int num146 = num144;
													h = ((num145 != 3) ? (num146 * -1640531535 >>> 20) : (num146 * -1640531535 >>> 19));
												}
												ptr35 = LZ4_getPositionOnHash.Invoke(h, tableBase, num138);
												void* ptr89 = ptr17;
												void* ptr90 = ptr18;
												int num147 = num21;
												void* ptr91 = ptr89;
												void* ptr92 = ptr90;
												void* ptr93 = ptr92;
												int num148 = num147;
												void* memPtr8 = ptr93;
												int num153;
												if (num148 != 3)
												{
													long num149 = LZ4_read_ARCH.Invoke(memPtr8);
													int num150 = num148;
													long num151 = num149;
													int num152 = InstructionHelper.Select(num150 == 3, 13, 12);
													num153 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num151 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num152)) : ((num151 << 24) * 889523592379L >>> (int)(uint)(64 - num152)));
												}
												else
												{
													int num154 = LZ4_read32.Invoke(memPtr8);
													int num155 = num148;
													int num156 = num154;
													num153 = ((num155 != 3) ? (num156 * -1640531535 >>> 20) : (num156 * -1640531535 >>> 19));
												}
												*(void**)((byte*)ptr91 + (nint)(uint)num153 * (nint)sizeof(void*)) = ptr92;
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
												int num157 = num21;
												void* memPtr9 = ptr95;
												int num162;
												if (num157 != 3)
												{
													long num158 = LZ4_read_ARCH.Invoke(memPtr9);
													int num159 = num157;
													long num160 = num158;
													int num161 = InstructionHelper.Select(num159 == 3, 13, 12);
													num162 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num160 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num161)) : ((num160 << 24) * 889523592379L >>> (int)(uint)(64 - num161)));
												}
												else
												{
													int num163 = LZ4_read32.Invoke(memPtr9);
													int num164 = num157;
													int num165 = num163;
													num162 = ((num164 != 3) ? (num165 * -1640531535 >>> 20) : (num165 * -1640531535 >>> 19));
												}
												int num166 = num162;
												int num167 = (int)((long)ptr18 - (long)ptr19);
												void* ptr96 = ptr17;
												int num168 = num166;
												int num169 = num21;
												void* ptr97 = ptr96;
												int num170 = num168;
												int num171 = num169 switch
												{
													2 => ((int*)ptr97)[(uint)num170], 
													3 => (ushort)((short*)ptr97)[(uint)num170], 
													_ => 0, 
												};
												switch (num20)
												{
												case 3:
													if ((uint)num171 < (uint)currentOffset)
													{
														int num172 = num166;
														int num173 = 2;
														void* ptr98 = dictCtx;
														int num174 = num172;
														num171 = num173 switch
														{
															2 => ((int*)ptr98)[(uint)num174], 
															3 => (ushort)((short*)ptr98)[(uint)num174], 
															_ => 0, 
														};
														ptr35 = (byte*)ptr26 + (uint)num171;
														ptr29 = ptr20;
														num171 += num26;
													}
													else
													{
														ptr35 = (byte*)ptr19 + (uint)num171;
														ptr29 = ptr16;
													}
													break;
												case 2:
													if ((uint)num171 < (uint)currentOffset)
													{
														ptr35 = (byte*)ptr26 + (uint)num171;
														ptr29 = ptr20;
													}
													else
													{
														ptr35 = (byte*)ptr19 + (uint)num171;
														ptr29 = ptr16;
													}
													break;
												default:
													ptr35 = (byte*)ptr19 + (uint)num171;
													break;
												}
												void* ptr99 = ptr17;
												int num175 = num166;
												int num176 = num167;
												int num177 = num21;
												void* ptr100 = ptr99;
												int num178 = num175;
												int num179 = num176;
												switch (num177)
												{
												case 2:
													((int*)ptr100)[(uint)num178] = num179;
													break;
												case 3:
													((short*)ptr100)[(uint)num178] = (short)num179;
													break;
												}
												if ((num19 != 1 || (uint)num171 >= (uint)num28) && (num21 == 3 || (uint)(num171 + 65535) >= (uint)num167) && LZ4_read32.Invoke(ptr35) == LZ4_read32.Invoke(ptr18))
												{
													void* ptr101 = ptr27;
													ptr27 = (byte*)ptr101 + 1;
													ptr46 = ptr101;
													*(sbyte*)ptr46 = 0;
													if (num27 != 0)
													{
														num29 = num167 - num171;
													}
													continue;
												}
											}
											goto IL_4c0e;
										}
										goto IL_4085;
										IL_4c0e:
										sbyte* ptr102 = (sbyte*)ptr18 + 1;
										ptr18 = ptr102;
										int num180 = num21;
										void* memPtr10 = ptr102;
										int num185;
										if (num180 != 3)
										{
											long num181 = LZ4_read_ARCH.Invoke(memPtr10);
											int num182 = num180;
											long num183 = num181;
											int num184 = InstructionHelper.Select(num182 == 3, 13, 12);
											num185 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num183 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num184)) : ((num183 << 24) * 889523592379L >>> (int)(uint)(64 - num184)));
										}
										else
										{
											int num186 = LZ4_read32.Invoke(memPtr10);
											int num187 = num180;
											int num188 = num186;
											num185 = ((num187 != 3) ? (num188 * -1640531535 >>> 20) : (num188 * -1640531535 >>> 19));
										}
										num55 = num185;
										continue;
										IL_329f:
										if (num27 != 0)
										{
											num29 = num71 - num75;
										}
										goto IL_32c5;
										continue;
										end_IL_2b7f:
										break;
									}
								}
								long num189 = (long)ptr23 - (long)ptr22;
								if (num22 != 0 && (byte*)ptr27 + num189 + 1 + (ulong)(num189 + 255L - 15L) / 255uL > ptr28)
								{
									if (num22 != 2)
									{
										num30 = 0;
										goto IL_4f87;
									}
									num189 = (long)ptr28 - (long)ptr27 - 1L;
									num189 -= (long)((ulong)(num189 + 256L - 15L) / 256uL);
								}
								if ((ulong)num189 >= 15uL)
								{
									long num190 = num189 - 15L;
									void* ptr103 = ptr27;
									ptr27 = (byte*)ptr103 + 1;
									*(sbyte*)ptr103 = -16;
									while ((ulong)num190 >= 255uL)
									{
										void* ptr104 = ptr27;
										ptr27 = (byte*)ptr104 + 1;
										*(sbyte*)ptr104 = -1;
										num190 -= 255L;
									}
									sbyte b3 = (sbyte)num190;
									void* ptr105 = ptr27;
									ptr27 = (byte*)ptr105 + 1;
									*(sbyte*)ptr105 = b3;
								}
								else
								{
									sbyte b4 = (sbyte)(num189 << 4);
									void* ptr106 = ptr27;
									ptr27 = (byte*)ptr106 + 1;
									*(sbyte*)ptr106 = b4;
								}
								llvm_memcpy_p0_p0_i64.Invoke(ptr27, ptr22, num189, isVolatile: false);
								ptr18 = (byte*)ptr22 + num189;
								ptr27 = (byte*)ptr27 + num189;
								if (num22 == 2)
								{
									*(int*)ptr14 = (int)((long)ptr18 - (long)ptr16);
								}
								num30 = (int)((long)ptr27 - (long)ptr15);
							}
							goto IL_4f87;
						}
						if (num9 != 0 && num10 <= 0)
						{
							result = 0;
						}
						else
						{
							*(sbyte*)ptr7 = 0;
							if (num9 == 2)
							{
								*(int*)ptr6 = 0;
							}
							result = 1;
						}
					}
					goto IL_4f91;
				}
				int num191 = num;
				int num192 = maxOutputSize;
				int num193 = inputSize;
				void* ptr107 = dest;
				void* ptr108 = source;
				void* ptr109 = LZ4_stream;
				int num194 = num191;
				int num195 = 0;
				int num196 = 1;
				int num197 = 2;
				int num198 = 1;
				int num199 = num192;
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
											goto IL_5ecd;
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
										goto IL_5ea7;
									}
									break;
									IL_5ecd:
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
										goto IL_5fe7;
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
											goto end_IL_5787;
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
													goto IL_64b3;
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
											goto IL_64b3;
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
												goto IL_697e;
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
										goto IL_697e;
										IL_697e:
										int num291 = num289;
										ptr122 = (byte*)ptr122 + ((long)(uint)num291 + 4L);
										goto IL_69aa;
										IL_64b3:
										num291 = num286;
										ptr122 = (byte*)ptr122 + ((long)(uint)num291 + 4L);
										if (ptr122 != ptr160)
										{
											goto IL_69aa;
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
												goto IL_6711;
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
										goto IL_6711;
										IL_6711:
										int num295 = num293;
										num291 += num295;
										ptr122 = (byte*)ptr122 + (uint)num295;
										goto IL_69aa;
										IL_69aa:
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
											goto end_IL_5787;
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
										goto IL_7816;
									}
									goto IL_6c8d;
									IL_7816:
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
									IL_5ea7:
									if (num216 != 0)
									{
										num218 = num260 - num264;
									}
									goto IL_5ecd;
									continue;
									end_IL_5787:
									break;
								}
							}
							long num378 = (long)ptr127 - (long)ptr126;
							if (num211 != 0 && (byte*)ptr131 + num378 + 1 + (ulong)(num378 + 255L - 15L) / 255uL > ptr132)
							{
								if (num211 != 2)
								{
									num219 = 0;
									goto IL_7b8f;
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
						goto IL_7b8f;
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
				goto IL_7b99;
			}
			if (((LZ4_stream_t_internal*)LZ4_stream)->dictCtx != null)
			{
				if (inputSize > 4096)
				{
					llvm_memcpy_p0_p0_i64.Invoke(LZ4_stream, ((LZ4_stream_t_internal*)LZ4_stream)->dictCtx, 16416L, isVolatile: false);
					int num380 = num;
					int num381 = maxOutputSize;
					int num382 = inputSize;
					void* ptr211 = dest;
					void* ptr212 = source;
					void* ptr213 = LZ4_stream;
					int num383 = num380;
					int num384 = 0;
					int num385 = 2;
					int num386 = 2;
					int num387 = 1;
					int num388 = num381;
					void* ptr214 = null;
					int num389 = num382;
					void* ptr215 = ptr211;
					void* ptr216 = ptr212;
					void* ptr217 = ptr213;
					if ((uint)num389 > 2113929216u)
					{
						num390 = 0;
					}
					else
					{
						if (num389 != 0)
						{
							int num391 = num384;
							int num392 = num385;
							int num393 = num386;
							int num394 = num387;
							int num395 = num388;
							void* ptr218 = ptr214;
							int num396 = num389;
							void* ptr219 = ptr215;
							void* ptr220 = ptr216;
							void* ptr221 = ptr217;
							int num397 = num383;
							int num398 = num391;
							int num399 = num392;
							int num400 = num393;
							int num401 = num394;
							int num402 = num395;
							void* ptr222 = ptr218;
							int num403 = num396;
							void* ptr223 = ptr219;
							void* ptr224 = ptr220;
							void* ptr225 = ptr221;
							void* ptr226 = ptr224;
							int currentOffset3 = ((LZ4_stream_t_internal*)ptr225)->currentOffset;
							void* ptr227 = (byte*)ptr224 + (0L - (long)(uint)currentOffset3);
							void* dictCtx3 = ((LZ4_stream_t_internal*)ptr225)->dictCtx;
							void* ptr228 = ((num399 != 3) ? ((LZ4_stream_t_internal*)ptr225)->dictionary : ((LZ4_stream_t_internal*)dictCtx3)->dictionary);
							int num404 = ((num399 != 3) ? ((LZ4_stream_t_internal*)ptr225)->dictSize : ((LZ4_stream_t_internal*)dictCtx3)->dictSize);
							int num405 = ((num399 == 3) ? (currentOffset3 - ((LZ4_stream_t_internal*)dictCtx3)->currentOffset) : 0);
							int num406 = ((num399 != 2) ? ((num399 == 3) ? 1 : 0) : (-1));
							int num407 = currentOffset3 - num404;
							void* ptr229 = ((ptr228 == null) ? ptr228 : ((byte*)ptr228 + (uint)num404));
							void* ptr230 = ptr224;
							void* ptr231 = (byte*)ptr226 + num403;
							void* ptr232 = (byte*)ptr231 + -12 + 1;
							void* ptr233 = (byte*)ptr231 + -5;
							void* ptr234 = ((ptr228 != null) ? ((num399 != 3) ? ((byte*)ptr228 + (uint)num404 + (0L - (long)(uint)currentOffset3)) : ((byte*)ptr228 + (uint)num404 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx3)->currentOffset))) : null);
							void* ptr235 = ptr223;
							void* ptr236 = (byte*)ptr235 + num402;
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
								void* ptr237 = (byte*)ptr224 + (0L - (long)(uint)((num399 == 1) ? num404 : 0));
								if (num399 == 3)
								{
									((LZ4_stream_t_internal*)ptr225)->dictCtx = null;
									((LZ4_stream_t_internal*)ptr225)->dictSize = num403;
								}
								else
								{
									((LZ4_stream_t_internal*)ptr225)->dictSize += num403;
								}
								((LZ4_stream_t_internal*)ptr225)->currentOffset += num403;
								((LZ4_stream_t_internal*)ptr225)->tableType = num400;
								if (num403 >= 13)
								{
									void* ptr238 = ptr226;
									int num410 = num400;
									void* memPtr21 = ptr238;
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
										*(void**)((byte*)ptr225 + (nint)(uint)num419 * (nint)sizeof(void*)) = ptr226;
									}
									else
									{
										void* ptr239 = ptr225;
										int num420 = num419;
										int num421 = currentOffset3;
										int num422 = num400;
										void* ptr240 = ptr239;
										int num423 = num420;
										int num424 = num421;
										switch (num422)
										{
										case 2:
											((int*)ptr240)[(uint)num423] = num424;
											break;
										case 3:
											((short*)ptr240)[(uint)num423] = (short)num424;
											break;
										}
									}
									ptr226 = (byte*)ptr226 + 1;
									void* ptr241 = ptr226;
									int num425 = num400;
									void* memPtr22 = ptr241;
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
										void* ptr243;
										if (num400 == 1)
										{
											void* ptr242 = ptr226;
											int num435 = 1;
											int num436 = num397 << 6;
											while (true)
											{
												int num437 = num434;
												ptr226 = ptr242;
												ptr242 = (byte*)ptr242 + num435;
												num435 = checked(num436++) >> 6;
												if (ptr242 > ptr232)
												{
													break;
												}
												ptr243 = LZ4_getPositionOnHash.Invoke(num437, ptr225, num400);
												void* ptr244 = ptr242;
												int num438 = num400;
												void* memPtr23 = ptr244;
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
												*(void**)((byte*)ptr225 + (nint)(uint)num437 * (nint)sizeof(void*)) = ptr226;
												if (((byte*)ptr243 + 65535 >= ptr226) ? (LZ4_read32.Invoke(ptr243) != LZ4_read32.Invoke(ptr226)) : true)
												{
													continue;
												}
												goto IL_8b1a;
											}
											break;
										}
										void* ptr245 = ptr226;
										int num447 = 1;
										int num448 = num397 << 6;
										int num450;
										int num454;
										while (true)
										{
											int num449 = num434;
											num450 = (int)((long)ptr245 - (long)ptr227);
											void* ptr246 = ptr225;
											int num451 = num449;
											int num452 = num400;
											void* ptr247 = ptr246;
											int num453 = num451;
											num454 = num452 switch
											{
												2 => ((int*)ptr247)[(uint)num453], 
												3 => (ushort)((short*)ptr247)[(uint)num453], 
												_ => 0, 
											};
											ptr226 = ptr245;
											ptr245 = (byte*)ptr245 + num447;
											num447 = checked(num448++) >> 6;
											if (ptr245 > ptr232)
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
													void* ptr248 = dictCtx3;
													int num457 = num455;
													num454 = num456 switch
													{
														2 => ((int*)ptr248)[(uint)num457], 
														3 => (ushort)((short*)ptr248)[(uint)num457], 
														_ => 0, 
													};
													ptr243 = (byte*)ptr234 + (uint)num454;
													num454 += num405;
													ptr237 = ptr228;
												}
												else
												{
													ptr243 = (byte*)ptr227 + (uint)num454;
													ptr237 = ptr224;
												}
												break;
											case 2:
												if ((uint)num454 < (uint)currentOffset3)
												{
													ptr243 = (byte*)ptr234 + (uint)num454;
													ptr237 = ptr228;
												}
												else
												{
													ptr243 = (byte*)ptr227 + (uint)num454;
													ptr237 = ptr224;
												}
												break;
											default:
												ptr243 = (byte*)ptr227 + (uint)num454;
												break;
											}
											void* ptr249 = ptr245;
											int num458 = num400;
											void* memPtr24 = ptr249;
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
											void* ptr250 = ptr225;
											int num467 = num449;
											int num468 = num450;
											int num469 = num400;
											void* ptr251 = ptr250;
											int num470 = num467;
											int num471 = num468;
											switch (num469)
											{
											case 2:
												((int*)ptr251)[(uint)num470] = num471;
												break;
											case 3:
												((short*)ptr251)[(uint)num470] = (short)num471;
												break;
											}
											if ((num398 == 1 && (uint)num454 < (uint)num407) || (num400 != 3 && (uint)(num454 + 65535) < (uint)num450) || LZ4_read32.Invoke(ptr243) != LZ4_read32.Invoke(ptr226))
											{
												continue;
											}
											goto IL_8af4;
										}
										break;
										IL_8b1a:
										void* ptr252 = ptr226;
										if (ptr243 > ptr237 && (byte)((sbyte*)ptr226)[-1] == (byte)((sbyte*)ptr243)[-1])
										{
											do
											{
												ptr226 = (byte*)ptr226 + -1;
												ptr243 = (byte*)ptr243 + -1;
											}
											while (ptr226 > ptr230 && ptr243 > ptr237 && (byte)((sbyte*)ptr226)[-1] == (byte)((sbyte*)ptr243)[-1]);
										}
										int num472 = (int)((long)ptr226 - (long)ptr230);
										void* ptr253 = ptr235;
										ptr235 = (byte*)ptr253 + 1;
										void* ptr254 = ptr253;
										if (num401 == 1 && (byte*)ptr235 + (uint)num472 + 8 + (uint)num472 / 255u > ptr236)
										{
											goto IL_8c34;
										}
										if (num401 == 2 && (byte*)ptr235 + (uint)(num472 + 240) / 255u + (uint)num472 + 2 + 1 + 12 + -4 > ptr236)
										{
											ptr235 = (byte*)ptr235 + -1;
											break;
										}
										if ((uint)num472 >= 15u)
										{
											int num473 = num472 - 15;
											*(sbyte*)ptr254 = -16;
											while ((uint)num473 >= 255u)
											{
												void* ptr255 = ptr235;
												ptr235 = (byte*)ptr255 + 1;
												*(sbyte*)ptr255 = -1;
												num473 -= 255;
											}
											sbyte b9 = (sbyte)num473;
											void* ptr256 = ptr235;
											ptr235 = (byte*)ptr256 + 1;
											*(sbyte*)ptr256 = b9;
										}
										else
										{
											*(sbyte*)ptr254 = (sbyte)(num472 << 4);
										}
										byte* num474 = (byte*)ptr235 + (uint)num472;
										void* ptr257 = ptr230;
										void* ptr258 = ptr235;
										void* ptr259 = num474;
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
										ptr235 = (byte*)ptr235 + (uint)num472;
										while (true)
										{
											if (num401 == 2 && (byte*)ptr235 + 2 + 1 + 12 + -4 > ptr236)
											{
												ptr235 = ptr254;
												goto end_IL_83d4;
											}
											if (num406 != 0)
											{
												LZ4_writeLE16.Invoke(ptr235, (short)num408);
												ptr235 = (byte*)ptr235 + 2;
											}
											else
											{
												LZ4_writeLE16.Invoke(ptr235, (short)((long)ptr226 - (long)ptr243));
												ptr235 = (byte*)ptr235 + 2;
											}
											void* ptr264;
											int num476;
											if ((num399 == 2 || num399 == 3) && ptr237 == ptr228)
											{
												ptr264 = (byte*)ptr226 + ((long)ptr229 - (long)ptr243);
												if (ptr264 > ptr233)
												{
													ptr264 = ptr233;
												}
												void* intPtr3 = ptr264;
												sbyte* ptr265 = (sbyte*)ptr243 + 4;
												sbyte* ptr266 = (sbyte*)ptr226 + 4;
												void* ptr267 = intPtr3;
												void* ptr268 = ptr265;
												void* ptr269 = ptr266;
												void* ptr270 = ptr269;
												if (ptr269 < (byte*)ptr267 + -7)
												{
													long num475 = LZ4_read_ARCH.Invoke(ptr268) ^ LZ4_read_ARCH.Invoke(ptr269);
													if (num475 != 0L)
													{
														num476 = LZ4_NbCommonBytes.Invoke(num475);
														goto IL_9100;
													}
													ptr269 = (byte*)ptr269 + 8;
													ptr268 = (byte*)ptr268 + 8;
												}
												while (true)
												{
													if (ptr269 < (byte*)ptr267 + -7)
													{
														long num477 = LZ4_read_ARCH.Invoke(ptr268) ^ LZ4_read_ARCH.Invoke(ptr269);
														if (num477 == 0L)
														{
															ptr269 = (byte*)ptr269 + 8;
															ptr268 = (byte*)ptr268 + 8;
															continue;
														}
														num476 = (int)((long)((byte*)ptr269 + (uint)LZ4_NbCommonBytes.Invoke(num477)) - (long)ptr270);
														break;
													}
													if (ptr269 < (byte*)ptr267 + -3 && LZ4_read32.Invoke(ptr268) == LZ4_read32.Invoke(ptr269))
													{
														ptr269 = (byte*)ptr269 + 4;
														ptr268 = (byte*)ptr268 + 4;
													}
													if (ptr269 < (byte*)ptr267 + -1 && (ushort)LZ4_read16.Invoke(ptr268) == (ushort)LZ4_read16.Invoke(ptr269))
													{
														ptr269 = (byte*)ptr269 + 2;
														ptr268 = (byte*)ptr268 + 2;
													}
													if (ptr269 < ptr267 && (byte)(*(sbyte*)ptr268) == (byte)(*(sbyte*)ptr269))
													{
														ptr269 = (byte*)ptr269 + 1;
													}
													num476 = (int)((long)ptr269 - (long)ptr270);
													break;
												}
												goto IL_9100;
											}
											sbyte* ptr271 = (sbyte*)ptr243 + 4;
											sbyte* ptr272 = (sbyte*)ptr226 + 4;
											void* ptr273 = ptr233;
											void* ptr274 = ptr271;
											void* ptr275 = ptr272;
											void* ptr276 = ptr275;
											int num479;
											if (ptr275 < (byte*)ptr273 + -7)
											{
												long num478 = LZ4_read_ARCH.Invoke(ptr274) ^ LZ4_read_ARCH.Invoke(ptr275);
												if (num478 != 0L)
												{
													num479 = LZ4_NbCommonBytes.Invoke(num478);
													goto IL_95cb;
												}
												ptr275 = (byte*)ptr275 + 8;
												ptr274 = (byte*)ptr274 + 8;
											}
											while (true)
											{
												if (ptr275 < (byte*)ptr273 + -7)
												{
													long num480 = LZ4_read_ARCH.Invoke(ptr274) ^ LZ4_read_ARCH.Invoke(ptr275);
													if (num480 == 0L)
													{
														ptr275 = (byte*)ptr275 + 8;
														ptr274 = (byte*)ptr274 + 8;
														continue;
													}
													num479 = (int)((long)((byte*)ptr275 + (uint)LZ4_NbCommonBytes.Invoke(num480)) - (long)ptr276);
													break;
												}
												if (ptr275 < (byte*)ptr273 + -3 && LZ4_read32.Invoke(ptr274) == LZ4_read32.Invoke(ptr275))
												{
													ptr275 = (byte*)ptr275 + 4;
													ptr274 = (byte*)ptr274 + 4;
												}
												if (ptr275 < (byte*)ptr273 + -1 && (ushort)LZ4_read16.Invoke(ptr274) == (ushort)LZ4_read16.Invoke(ptr275))
												{
													ptr275 = (byte*)ptr275 + 2;
													ptr274 = (byte*)ptr274 + 2;
												}
												if (ptr275 < ptr273 && (byte)(*(sbyte*)ptr274) == (byte)(*(sbyte*)ptr275))
												{
													ptr275 = (byte*)ptr275 + 1;
												}
												num479 = (int)((long)ptr275 - (long)ptr276);
												break;
											}
											goto IL_95cb;
											IL_95cb:
											int num481 = num479;
											ptr226 = (byte*)ptr226 + ((long)(uint)num481 + 4L);
											goto IL_95f7;
											IL_9100:
											num481 = num476;
											ptr226 = (byte*)ptr226 + ((long)(uint)num481 + 4L);
											if (ptr226 != ptr264)
											{
												goto IL_95f7;
											}
											void* ptr277 = ptr224;
											void* ptr278 = ptr264;
											void* ptr279 = ptr233;
											void* ptr280 = ptr277;
											void* ptr281 = ptr278;
											void* ptr282 = ptr281;
											int num483;
											if (ptr281 < (byte*)ptr279 + -7)
											{
												long num482 = LZ4_read_ARCH.Invoke(ptr280) ^ LZ4_read_ARCH.Invoke(ptr281);
												if (num482 != 0L)
												{
													num483 = LZ4_NbCommonBytes.Invoke(num482);
													goto IL_935e;
												}
												ptr281 = (byte*)ptr281 + 8;
												ptr280 = (byte*)ptr280 + 8;
											}
											while (true)
											{
												if (ptr281 < (byte*)ptr279 + -7)
												{
													long num484 = LZ4_read_ARCH.Invoke(ptr280) ^ LZ4_read_ARCH.Invoke(ptr281);
													if (num484 == 0L)
													{
														ptr281 = (byte*)ptr281 + 8;
														ptr280 = (byte*)ptr280 + 8;
														continue;
													}
													num483 = (int)((long)((byte*)ptr281 + (uint)LZ4_NbCommonBytes.Invoke(num484)) - (long)ptr282);
													break;
												}
												if (ptr281 < (byte*)ptr279 + -3 && LZ4_read32.Invoke(ptr280) == LZ4_read32.Invoke(ptr281))
												{
													ptr281 = (byte*)ptr281 + 4;
													ptr280 = (byte*)ptr280 + 4;
												}
												if (ptr281 < (byte*)ptr279 + -1 && (ushort)LZ4_read16.Invoke(ptr280) == (ushort)LZ4_read16.Invoke(ptr281))
												{
													ptr281 = (byte*)ptr281 + 2;
													ptr280 = (byte*)ptr280 + 2;
												}
												if (ptr281 < ptr279 && (byte)(*(sbyte*)ptr280) == (byte)(*(sbyte*)ptr281))
												{
													ptr281 = (byte*)ptr281 + 1;
												}
												num483 = (int)((long)ptr281 - (long)ptr282);
												break;
											}
											goto IL_935e;
											IL_935e:
											int num485 = num483;
											num481 += num485;
											ptr226 = (byte*)ptr226 + (uint)num485;
											goto IL_95f7;
											IL_95f7:
											if (num401 != 0 && (byte*)ptr235 + 6 + (uint)(num481 + 240) / 255u > ptr236)
											{
												if (num401 != 2)
												{
													break;
												}
												int num486 = 14 + ((int)((long)ptr236 - (long)ptr235) - 1 - 5) * 255;
												ptr226 = (byte*)ptr226 + (0L - (long)(uint)(num481 - num486));
												num481 = num486;
												if (ptr226 <= ptr252)
												{
													for (void* ptr283 = ptr226; ptr283 <= ptr252; ptr283 = (byte*)ptr283 + 1)
													{
														void* ptr284 = ptr283;
														int num487 = num400;
														void* memPtr25 = ptr284;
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
														void* ptr285 = ptr225;
														int num497 = num496;
														int num498 = num400;
														void* ptr286 = ptr285;
														int num499 = num497;
														switch (num498)
														{
														case 1:
															*(IntPtr*)((byte*)ptr286 + (nint)(uint)num499 * (nint)sizeof(void*)) = (nint)0;
															break;
														case 2:
															((int*)ptr286)[(uint)num499] = 0;
															break;
														case 3:
															((short*)ptr286)[(uint)num499] = 0;
															break;
														}
													}
												}
											}
											if ((uint)num481 >= 15u)
											{
												void* ptr287 = ptr254;
												*(sbyte*)ptr287 = (sbyte)((byte)(*(sbyte*)ptr287) + 15);
												num481 -= 15;
												LZ4_write32.Invoke(ptr235, -1);
												while ((uint)num481 >= 1020u)
												{
													ptr235 = (byte*)ptr235 + 4;
													LZ4_write32.Invoke(ptr235, -1);
													num481 -= 1020;
												}
												ptr235 = (byte*)ptr235 + (uint)num481 / 255u;
												sbyte b10 = (sbyte)((uint)num481 % 255u);
												void* ptr288 = ptr235;
												ptr235 = (byte*)ptr288 + 1;
												*(sbyte*)ptr288 = b10;
											}
											else
											{
												int num500 = (byte)(sbyte)num481;
												void* ptr289 = ptr254;
												*(sbyte*)ptr289 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr289)) + num500);
											}
											ptr230 = ptr226;
											if (ptr226 >= ptr232)
											{
												goto end_IL_83d4;
											}
											sbyte* ptr290 = (sbyte*)ptr226 + -2;
											int num501 = num400;
											void* memPtr26 = ptr290;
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
												*(byte**)((byte*)ptr225 + (nint)(uint)num510 * (nint)sizeof(void*)) = (byte*)ptr226 + -2;
											}
											else
											{
												int num511 = (int)((long)((byte*)ptr226 + -2) - (long)ptr227);
												void* ptr291 = ptr225;
												int num512 = num510;
												int num513 = num511;
												int num514 = num400;
												void* ptr292 = ptr291;
												int num515 = num512;
												int num516 = num513;
												switch (num514)
												{
												case 2:
													((int*)ptr292)[(uint)num515] = num516;
													break;
												case 3:
													((short*)ptr292)[(uint)num515] = (short)num516;
													break;
												}
											}
											if (num400 == 1)
											{
												void* ptr293 = ptr225;
												void* ptr294 = ptr226;
												int num517 = num400;
												void* tableBase3 = ptr293;
												void* ptr295 = ptr294;
												void* ptr296 = ptr295;
												int num518 = num517;
												void* memPtr27 = ptr296;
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
												ptr243 = LZ4_getPositionOnHash.Invoke(h3, tableBase3, num517);
												void* ptr297 = ptr225;
												void* ptr298 = ptr226;
												int num526 = num400;
												void* ptr299 = ptr297;
												void* ptr300 = ptr298;
												void* ptr301 = ptr300;
												int num527 = num526;
												void* memPtr28 = ptr301;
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
												*(void**)((byte*)ptr299 + (nint)(uint)num532 * (nint)sizeof(void*)) = ptr300;
												if ((byte*)ptr243 + 65535 >= ptr226 && LZ4_read32.Invoke(ptr243) == LZ4_read32.Invoke(ptr226))
												{
													void* ptr302 = ptr235;
													ptr235 = (byte*)ptr302 + 1;
													ptr254 = ptr302;
													*(sbyte*)ptr254 = 0;
													continue;
												}
											}
											else
											{
												void* ptr303 = ptr226;
												int num536 = num400;
												void* memPtr29 = ptr303;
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
												int num546 = (int)((long)ptr226 - (long)ptr227);
												void* ptr304 = ptr225;
												int num547 = num545;
												int num548 = num400;
												void* ptr305 = ptr304;
												int num549 = num547;
												int num550 = num548 switch
												{
													2 => ((int*)ptr305)[(uint)num549], 
													3 => (ushort)((short*)ptr305)[(uint)num549], 
													_ => 0, 
												};
												switch (num399)
												{
												case 3:
													if ((uint)num550 < (uint)currentOffset3)
													{
														int num551 = num545;
														int num552 = 2;
														void* ptr306 = dictCtx3;
														int num553 = num551;
														num550 = num552 switch
														{
															2 => ((int*)ptr306)[(uint)num553], 
															3 => (ushort)((short*)ptr306)[(uint)num553], 
															_ => 0, 
														};
														ptr243 = (byte*)ptr234 + (uint)num550;
														ptr237 = ptr228;
														num550 += num405;
													}
													else
													{
														ptr243 = (byte*)ptr227 + (uint)num550;
														ptr237 = ptr224;
													}
													break;
												case 2:
													if ((uint)num550 < (uint)currentOffset3)
													{
														ptr243 = (byte*)ptr234 + (uint)num550;
														ptr237 = ptr228;
													}
													else
													{
														ptr243 = (byte*)ptr227 + (uint)num550;
														ptr237 = ptr224;
													}
													break;
												default:
													ptr243 = (byte*)ptr227 + (uint)num550;
													break;
												}
												void* ptr307 = ptr225;
												int num554 = num545;
												int num555 = num546;
												int num556 = num400;
												void* ptr308 = ptr307;
												int num557 = num554;
												int num558 = num555;
												switch (num556)
												{
												case 2:
													((int*)ptr308)[(uint)num557] = num558;
													break;
												case 3:
													((short*)ptr308)[(uint)num557] = (short)num558;
													break;
												}
												if ((num398 != 1 || (uint)num550 >= (uint)num407) && (num400 == 3 || (uint)(num550 + 65535) >= (uint)num546) && LZ4_read32.Invoke(ptr243) == LZ4_read32.Invoke(ptr226))
												{
													void* ptr309 = ptr235;
													ptr235 = (byte*)ptr309 + 1;
													ptr254 = ptr309;
													*(sbyte*)ptr254 = 0;
													if (num406 != 0)
													{
														num408 = num546 - num550;
													}
													continue;
												}
											}
											goto IL_a463;
										}
										goto IL_98da;
										IL_a463:
										sbyte* ptr310 = (sbyte*)ptr226 + 1;
										ptr226 = ptr310;
										int num559 = num400;
										void* memPtr30 = ptr310;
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
										IL_8af4:
										if (num406 != 0)
										{
											num408 = num450 - num454;
										}
										goto IL_8b1a;
										continue;
										end_IL_83d4:
										break;
									}
								}
								long num568 = (long)ptr231 - (long)ptr230;
								if (num401 != 0 && (byte*)ptr235 + num568 + 1 + (ulong)(num568 + 255L - 15L) / 255uL > ptr236)
								{
									if (num401 != 2)
									{
										num409 = 0;
										goto IL_a7dc;
									}
									num568 = (long)ptr236 - (long)ptr235 - 1L;
									num568 -= (long)((ulong)(num568 + 256L - 15L) / 256uL);
								}
								if ((ulong)num568 >= 15uL)
								{
									long num569 = num568 - 15L;
									void* ptr311 = ptr235;
									ptr235 = (byte*)ptr311 + 1;
									*(sbyte*)ptr311 = -16;
									while ((ulong)num569 >= 255uL)
									{
										void* ptr312 = ptr235;
										ptr235 = (byte*)ptr312 + 1;
										*(sbyte*)ptr312 = -1;
										num569 -= 255L;
									}
									sbyte b11 = (sbyte)num569;
									void* ptr313 = ptr235;
									ptr235 = (byte*)ptr313 + 1;
									*(sbyte*)ptr313 = b11;
								}
								else
								{
									sbyte b12 = (sbyte)(num568 << 4);
									void* ptr314 = ptr235;
									ptr235 = (byte*)ptr314 + 1;
									*(sbyte*)ptr314 = b12;
								}
								llvm_memcpy_p0_p0_i64.Invoke(ptr235, ptr230, num568, isVolatile: false);
								ptr226 = (byte*)ptr230 + num568;
								ptr235 = (byte*)ptr235 + num568;
								if (num401 == 2)
								{
									*(int*)ptr222 = (int)((long)ptr226 - (long)ptr224);
								}
								num409 = (int)((long)ptr235 - (long)ptr223);
							}
							goto IL_a7dc;
						}
						if (num387 != 0 && num388 <= 0)
						{
							num390 = 0;
						}
						else
						{
							*(sbyte*)ptr215 = 0;
							if (num387 == 2)
							{
								*(int*)ptr214 = 0;
							}
							num390 = 1;
						}
					}
					goto IL_a7e6;
				}
				int num570 = num;
				int num571 = maxOutputSize;
				int num572 = inputSize;
				void* ptr315 = dest;
				void* ptr316 = source;
				void* ptr317 = LZ4_stream;
				int num573 = num570;
				int num574 = 0;
				int num575 = 3;
				int num576 = 2;
				int num577 = 1;
				int num578 = num571;
				void* ptr318 = null;
				int num579 = num572;
				void* ptr319 = ptr315;
				void* ptr320 = ptr316;
				void* ptr321 = ptr317;
				if ((uint)num579 > 2113929216u)
				{
					num580 = 0;
				}
				else
				{
					if (num579 != 0)
					{
						int num581 = num574;
						int num582 = num575;
						int num583 = num576;
						int num584 = num577;
						int num585 = num578;
						void* ptr322 = ptr318;
						int num586 = num579;
						void* ptr323 = ptr319;
						void* ptr324 = ptr320;
						void* ptr325 = ptr321;
						int num587 = num573;
						int num588 = num581;
						int num589 = num582;
						int num590 = num583;
						int num591 = num584;
						int num592 = num585;
						void* ptr326 = ptr322;
						int num593 = num586;
						void* ptr327 = ptr323;
						void* ptr328 = ptr324;
						void* ptr329 = ptr325;
						void* ptr330 = ptr328;
						int currentOffset4 = ((LZ4_stream_t_internal*)ptr329)->currentOffset;
						void* ptr331 = (byte*)ptr328 + (0L - (long)(uint)currentOffset4);
						void* dictCtx4 = ((LZ4_stream_t_internal*)ptr329)->dictCtx;
						void* ptr332 = ((num589 != 3) ? ((LZ4_stream_t_internal*)ptr329)->dictionary : ((LZ4_stream_t_internal*)dictCtx4)->dictionary);
						int num594 = ((num589 != 3) ? ((LZ4_stream_t_internal*)ptr329)->dictSize : ((LZ4_stream_t_internal*)dictCtx4)->dictSize);
						int num595 = ((num589 == 3) ? (currentOffset4 - ((LZ4_stream_t_internal*)dictCtx4)->currentOffset) : 0);
						int num596 = ((num589 != 2) ? ((num589 == 3) ? 1 : 0) : (-1));
						int num597 = currentOffset4 - num594;
						void* ptr333 = ((ptr332 == null) ? ptr332 : ((byte*)ptr332 + (uint)num594));
						void* ptr334 = ptr328;
						void* ptr335 = (byte*)ptr330 + num593;
						void* ptr336 = (byte*)ptr335 + -12 + 1;
						void* ptr337 = (byte*)ptr335 + -5;
						void* ptr338 = ((ptr332 != null) ? ((num589 != 3) ? ((byte*)ptr332 + (uint)num594 + (0L - (long)(uint)currentOffset4)) : ((byte*)ptr332 + (uint)num594 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx4)->currentOffset))) : null);
						void* ptr339 = ptr327;
						void* ptr340 = (byte*)ptr339 + num592;
						int num598 = 0;
						if (num590 != 3)
						{
						}
						if (num590 != 1)
						{
						}
						if (num591 == 2 && num592 < 1)
						{
							num599 = 0;
						}
						else
						{
							void* ptr341 = (byte*)ptr328 + (0L - (long)(uint)((num589 == 1) ? num594 : 0));
							if (num589 == 3)
							{
								((LZ4_stream_t_internal*)ptr329)->dictCtx = null;
								((LZ4_stream_t_internal*)ptr329)->dictSize = num593;
							}
							else
							{
								((LZ4_stream_t_internal*)ptr329)->dictSize += num593;
							}
							((LZ4_stream_t_internal*)ptr329)->currentOffset += num593;
							((LZ4_stream_t_internal*)ptr329)->tableType = num590;
							if (num593 >= 13)
							{
								void* ptr342 = ptr330;
								int num600 = num590;
								void* memPtr31 = ptr342;
								int num605;
								if (num600 != 3)
								{
									long num601 = LZ4_read_ARCH.Invoke(memPtr31);
									int num602 = num600;
									long num603 = num601;
									int num604 = InstructionHelper.Select(num602 == 3, 13, 12);
									num605 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num603 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num604)) : ((num603 << 24) * 889523592379L >>> (int)(uint)(64 - num604)));
								}
								else
								{
									int num606 = LZ4_read32.Invoke(memPtr31);
									int num607 = num600;
									int num608 = num606;
									num605 = ((num607 != 3) ? (num608 * -1640531535 >>> 20) : (num608 * -1640531535 >>> 19));
								}
								int num609 = num605;
								if (num590 == 1)
								{
									*(void**)((byte*)ptr329 + (nint)(uint)num609 * (nint)sizeof(void*)) = ptr330;
								}
								else
								{
									void* ptr343 = ptr329;
									int num610 = num609;
									int num611 = currentOffset4;
									int num612 = num590;
									void* ptr344 = ptr343;
									int num613 = num610;
									int num614 = num611;
									switch (num612)
									{
									case 2:
										((int*)ptr344)[(uint)num613] = num614;
										break;
									case 3:
										((short*)ptr344)[(uint)num613] = (short)num614;
										break;
									}
								}
								ptr330 = (byte*)ptr330 + 1;
								void* ptr345 = ptr330;
								int num615 = num590;
								void* memPtr32 = ptr345;
								int num620;
								if (num615 != 3)
								{
									long num616 = LZ4_read_ARCH.Invoke(memPtr32);
									int num617 = num615;
									long num618 = num616;
									int num619 = InstructionHelper.Select(num617 == 3, 13, 12);
									num620 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num618 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num619)) : ((num618 << 24) * 889523592379L >>> (int)(uint)(64 - num619)));
								}
								else
								{
									int num621 = LZ4_read32.Invoke(memPtr32);
									int num622 = num615;
									int num623 = num621;
									num620 = ((num622 != 3) ? (num623 * -1640531535 >>> 20) : (num623 * -1640531535 >>> 19));
								}
								int num624 = num620;
								while (true)
								{
									void* ptr347;
									if (num590 == 1)
									{
										void* ptr346 = ptr330;
										int num625 = 1;
										int num626 = num587 << 6;
										while (true)
										{
											int num627 = num624;
											ptr330 = ptr346;
											ptr346 = (byte*)ptr346 + num625;
											num625 = checked(num626++) >> 6;
											if (ptr346 > ptr336)
											{
												break;
											}
											ptr347 = LZ4_getPositionOnHash.Invoke(num627, ptr329, num590);
											void* ptr348 = ptr346;
											int num628 = num590;
											void* memPtr33 = ptr348;
											int num633;
											if (num628 != 3)
											{
												long num629 = LZ4_read_ARCH.Invoke(memPtr33);
												int num630 = num628;
												long num631 = num629;
												int num632 = InstructionHelper.Select(num630 == 3, 13, 12);
												num633 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num631 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num632)) : ((num631 << 24) * 889523592379L >>> (int)(uint)(64 - num632)));
											}
											else
											{
												int num634 = LZ4_read32.Invoke(memPtr33);
												int num635 = num628;
												int num636 = num634;
												num633 = ((num635 != 3) ? (num636 * -1640531535 >>> 20) : (num636 * -1640531535 >>> 19));
											}
											num624 = num633;
											*(void**)((byte*)ptr329 + (nint)(uint)num627 * (nint)sizeof(void*)) = ptr330;
											if (((byte*)ptr347 + 65535 >= ptr330) ? (LZ4_read32.Invoke(ptr347) != LZ4_read32.Invoke(ptr330)) : true)
											{
												continue;
											}
											goto IL_b70c;
										}
										break;
									}
									void* ptr349 = ptr330;
									int num637 = 1;
									int num638 = num587 << 6;
									int num640;
									int num644;
									while (true)
									{
										int num639 = num624;
										num640 = (int)((long)ptr349 - (long)ptr331);
										void* ptr350 = ptr329;
										int num641 = num639;
										int num642 = num590;
										void* ptr351 = ptr350;
										int num643 = num641;
										num644 = num642 switch
										{
											2 => ((int*)ptr351)[(uint)num643], 
											3 => (ushort)((short*)ptr351)[(uint)num643], 
											_ => 0, 
										};
										ptr330 = ptr349;
										ptr349 = (byte*)ptr349 + num637;
										num637 = checked(num638++) >> 6;
										if (ptr349 > ptr336)
										{
											break;
										}
										switch (num589)
										{
										case 3:
											if ((uint)num644 < (uint)currentOffset4)
											{
												int num645 = num639;
												int num646 = 2;
												void* ptr352 = dictCtx4;
												int num647 = num645;
												num644 = num646 switch
												{
													2 => ((int*)ptr352)[(uint)num647], 
													3 => (ushort)((short*)ptr352)[(uint)num647], 
													_ => 0, 
												};
												ptr347 = (byte*)ptr338 + (uint)num644;
												num644 += num595;
												ptr341 = ptr332;
											}
											else
											{
												ptr347 = (byte*)ptr331 + (uint)num644;
												ptr341 = ptr328;
											}
											break;
										case 2:
											if ((uint)num644 < (uint)currentOffset4)
											{
												ptr347 = (byte*)ptr338 + (uint)num644;
												ptr341 = ptr332;
											}
											else
											{
												ptr347 = (byte*)ptr331 + (uint)num644;
												ptr341 = ptr328;
											}
											break;
										default:
											ptr347 = (byte*)ptr331 + (uint)num644;
											break;
										}
										void* ptr353 = ptr349;
										int num648 = num590;
										void* memPtr34 = ptr353;
										int num653;
										if (num648 != 3)
										{
											long num649 = LZ4_read_ARCH.Invoke(memPtr34);
											int num650 = num648;
											long num651 = num649;
											int num652 = InstructionHelper.Select(num650 == 3, 13, 12);
											num653 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num651 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num652)) : ((num651 << 24) * 889523592379L >>> (int)(uint)(64 - num652)));
										}
										else
										{
											int num654 = LZ4_read32.Invoke(memPtr34);
											int num655 = num648;
											int num656 = num654;
											num653 = ((num655 != 3) ? (num656 * -1640531535 >>> 20) : (num656 * -1640531535 >>> 19));
										}
										num624 = num653;
										void* ptr354 = ptr329;
										int num657 = num639;
										int num658 = num640;
										int num659 = num590;
										void* ptr355 = ptr354;
										int num660 = num657;
										int num661 = num658;
										switch (num659)
										{
										case 2:
											((int*)ptr355)[(uint)num660] = num661;
											break;
										case 3:
											((short*)ptr355)[(uint)num660] = (short)num661;
											break;
										}
										if ((num588 == 1 && (uint)num644 < (uint)num597) || (num590 != 3 && (uint)(num644 + 65535) < (uint)num640) || LZ4_read32.Invoke(ptr347) != LZ4_read32.Invoke(ptr330))
										{
											continue;
										}
										goto IL_b6e6;
									}
									break;
									IL_b70c:
									void* ptr356 = ptr330;
									if (ptr347 > ptr341 && (byte)((sbyte*)ptr330)[-1] == (byte)((sbyte*)ptr347)[-1])
									{
										do
										{
											ptr330 = (byte*)ptr330 + -1;
											ptr347 = (byte*)ptr347 + -1;
										}
										while (ptr330 > ptr334 && ptr347 > ptr341 && (byte)((sbyte*)ptr330)[-1] == (byte)((sbyte*)ptr347)[-1]);
									}
									int num662 = (int)((long)ptr330 - (long)ptr334);
									void* ptr357 = ptr339;
									ptr339 = (byte*)ptr357 + 1;
									void* ptr358 = ptr357;
									if (num591 == 1 && (byte*)ptr339 + (uint)num662 + 8 + (uint)num662 / 255u > ptr340)
									{
										goto IL_b826;
									}
									if (num591 == 2 && (byte*)ptr339 + (uint)(num662 + 240) / 255u + (uint)num662 + 2 + 1 + 12 + -4 > ptr340)
									{
										ptr339 = (byte*)ptr339 + -1;
										break;
									}
									if ((uint)num662 >= 15u)
									{
										int num663 = num662 - 15;
										*(sbyte*)ptr358 = -16;
										while ((uint)num663 >= 255u)
										{
											void* ptr359 = ptr339;
											ptr339 = (byte*)ptr359 + 1;
											*(sbyte*)ptr359 = -1;
											num663 -= 255;
										}
										sbyte b13 = (sbyte)num663;
										void* ptr360 = ptr339;
										ptr339 = (byte*)ptr360 + 1;
										*(sbyte*)ptr360 = b13;
									}
									else
									{
										*(sbyte*)ptr358 = (sbyte)(num662 << 4);
									}
									byte* num664 = (byte*)ptr339 + (uint)num662;
									void* ptr361 = ptr334;
									void* ptr362 = ptr339;
									void* ptr363 = num664;
									void* ptr364 = ptr361;
									void* ptr365 = ptr362;
									void* ptr366 = ptr364;
									void* ptr367 = ptr363;
									do
									{
										llvm_memcpy_p0_p0_i64.Invoke(ptr365, ptr366, 8L, isVolatile: false);
										ptr365 = (byte*)ptr365 + 8;
										ptr366 = (byte*)ptr366 + 8;
									}
									while (ptr365 < ptr367);
									ptr339 = (byte*)ptr339 + (uint)num662;
									while (true)
									{
										if (num591 == 2 && (byte*)ptr339 + 2 + 1 + 12 + -4 > ptr340)
										{
											ptr339 = ptr358;
											goto end_IL_afdc;
										}
										if (num596 != 0)
										{
											LZ4_writeLE16.Invoke(ptr339, (short)num598);
											ptr339 = (byte*)ptr339 + 2;
										}
										else
										{
											LZ4_writeLE16.Invoke(ptr339, (short)((long)ptr330 - (long)ptr347));
											ptr339 = (byte*)ptr339 + 2;
										}
										void* ptr368;
										int num666;
										if ((num589 == 2 || num589 == 3) && ptr341 == ptr332)
										{
											ptr368 = (byte*)ptr330 + ((long)ptr333 - (long)ptr347);
											if (ptr368 > ptr337)
											{
												ptr368 = ptr337;
											}
											void* intPtr4 = ptr368;
											sbyte* ptr369 = (sbyte*)ptr347 + 4;
											sbyte* ptr370 = (sbyte*)ptr330 + 4;
											void* ptr371 = intPtr4;
											void* ptr372 = ptr369;
											void* ptr373 = ptr370;
											void* ptr374 = ptr373;
											if (ptr373 < (byte*)ptr371 + -7)
											{
												long num665 = LZ4_read_ARCH.Invoke(ptr372) ^ LZ4_read_ARCH.Invoke(ptr373);
												if (num665 != 0L)
												{
													num666 = LZ4_NbCommonBytes.Invoke(num665);
													goto IL_bcf2;
												}
												ptr373 = (byte*)ptr373 + 8;
												ptr372 = (byte*)ptr372 + 8;
											}
											while (true)
											{
												if (ptr373 < (byte*)ptr371 + -7)
												{
													long num667 = LZ4_read_ARCH.Invoke(ptr372) ^ LZ4_read_ARCH.Invoke(ptr373);
													if (num667 == 0L)
													{
														ptr373 = (byte*)ptr373 + 8;
														ptr372 = (byte*)ptr372 + 8;
														continue;
													}
													num666 = (int)((long)((byte*)ptr373 + (uint)LZ4_NbCommonBytes.Invoke(num667)) - (long)ptr374);
													break;
												}
												if (ptr373 < (byte*)ptr371 + -3 && LZ4_read32.Invoke(ptr372) == LZ4_read32.Invoke(ptr373))
												{
													ptr373 = (byte*)ptr373 + 4;
													ptr372 = (byte*)ptr372 + 4;
												}
												if (ptr373 < (byte*)ptr371 + -1 && (ushort)LZ4_read16.Invoke(ptr372) == (ushort)LZ4_read16.Invoke(ptr373))
												{
													ptr373 = (byte*)ptr373 + 2;
													ptr372 = (byte*)ptr372 + 2;
												}
												if (ptr373 < ptr371 && (byte)(*(sbyte*)ptr372) == (byte)(*(sbyte*)ptr373))
												{
													ptr373 = (byte*)ptr373 + 1;
												}
												num666 = (int)((long)ptr373 - (long)ptr374);
												break;
											}
											goto IL_bcf2;
										}
										sbyte* ptr375 = (sbyte*)ptr347 + 4;
										sbyte* ptr376 = (sbyte*)ptr330 + 4;
										void* ptr377 = ptr337;
										void* ptr378 = ptr375;
										void* ptr379 = ptr376;
										void* ptr380 = ptr379;
										int num669;
										if (ptr379 < (byte*)ptr377 + -7)
										{
											long num668 = LZ4_read_ARCH.Invoke(ptr378) ^ LZ4_read_ARCH.Invoke(ptr379);
											if (num668 != 0L)
											{
												num669 = LZ4_NbCommonBytes.Invoke(num668);
												goto IL_c1bd;
											}
											ptr379 = (byte*)ptr379 + 8;
											ptr378 = (byte*)ptr378 + 8;
										}
										while (true)
										{
											if (ptr379 < (byte*)ptr377 + -7)
											{
												long num670 = LZ4_read_ARCH.Invoke(ptr378) ^ LZ4_read_ARCH.Invoke(ptr379);
												if (num670 == 0L)
												{
													ptr379 = (byte*)ptr379 + 8;
													ptr378 = (byte*)ptr378 + 8;
													continue;
												}
												num669 = (int)((long)((byte*)ptr379 + (uint)LZ4_NbCommonBytes.Invoke(num670)) - (long)ptr380);
												break;
											}
											if (ptr379 < (byte*)ptr377 + -3 && LZ4_read32.Invoke(ptr378) == LZ4_read32.Invoke(ptr379))
											{
												ptr379 = (byte*)ptr379 + 4;
												ptr378 = (byte*)ptr378 + 4;
											}
											if (ptr379 < (byte*)ptr377 + -1 && (ushort)LZ4_read16.Invoke(ptr378) == (ushort)LZ4_read16.Invoke(ptr379))
											{
												ptr379 = (byte*)ptr379 + 2;
												ptr378 = (byte*)ptr378 + 2;
											}
											if (ptr379 < ptr377 && (byte)(*(sbyte*)ptr378) == (byte)(*(sbyte*)ptr379))
											{
												ptr379 = (byte*)ptr379 + 1;
											}
											num669 = (int)((long)ptr379 - (long)ptr380);
											break;
										}
										goto IL_c1bd;
										IL_c1bd:
										int num671 = num669;
										ptr330 = (byte*)ptr330 + ((long)(uint)num671 + 4L);
										goto IL_c1e9;
										IL_bcf2:
										num671 = num666;
										ptr330 = (byte*)ptr330 + ((long)(uint)num671 + 4L);
										if (ptr330 != ptr368)
										{
											goto IL_c1e9;
										}
										void* ptr381 = ptr328;
										void* ptr382 = ptr368;
										void* ptr383 = ptr337;
										void* ptr384 = ptr381;
										void* ptr385 = ptr382;
										void* ptr386 = ptr385;
										int num673;
										if (ptr385 < (byte*)ptr383 + -7)
										{
											long num672 = LZ4_read_ARCH.Invoke(ptr384) ^ LZ4_read_ARCH.Invoke(ptr385);
											if (num672 != 0L)
											{
												num673 = LZ4_NbCommonBytes.Invoke(num672);
												goto IL_bf50;
											}
											ptr385 = (byte*)ptr385 + 8;
											ptr384 = (byte*)ptr384 + 8;
										}
										while (true)
										{
											if (ptr385 < (byte*)ptr383 + -7)
											{
												long num674 = LZ4_read_ARCH.Invoke(ptr384) ^ LZ4_read_ARCH.Invoke(ptr385);
												if (num674 == 0L)
												{
													ptr385 = (byte*)ptr385 + 8;
													ptr384 = (byte*)ptr384 + 8;
													continue;
												}
												num673 = (int)((long)((byte*)ptr385 + (uint)LZ4_NbCommonBytes.Invoke(num674)) - (long)ptr386);
												break;
											}
											if (ptr385 < (byte*)ptr383 + -3 && LZ4_read32.Invoke(ptr384) == LZ4_read32.Invoke(ptr385))
											{
												ptr385 = (byte*)ptr385 + 4;
												ptr384 = (byte*)ptr384 + 4;
											}
											if (ptr385 < (byte*)ptr383 + -1 && (ushort)LZ4_read16.Invoke(ptr384) == (ushort)LZ4_read16.Invoke(ptr385))
											{
												ptr385 = (byte*)ptr385 + 2;
												ptr384 = (byte*)ptr384 + 2;
											}
											if (ptr385 < ptr383 && (byte)(*(sbyte*)ptr384) == (byte)(*(sbyte*)ptr385))
											{
												ptr385 = (byte*)ptr385 + 1;
											}
											num673 = (int)((long)ptr385 - (long)ptr386);
											break;
										}
										goto IL_bf50;
										IL_bf50:
										int num675 = num673;
										num671 += num675;
										ptr330 = (byte*)ptr330 + (uint)num675;
										goto IL_c1e9;
										IL_c1e9:
										if (num591 != 0 && (byte*)ptr339 + 6 + (uint)(num671 + 240) / 255u > ptr340)
										{
											if (num591 != 2)
											{
												break;
											}
											int num676 = 14 + ((int)((long)ptr340 - (long)ptr339) - 1 - 5) * 255;
											ptr330 = (byte*)ptr330 + (0L - (long)(uint)(num671 - num676));
											num671 = num676;
											if (ptr330 <= ptr356)
											{
												for (void* ptr387 = ptr330; ptr387 <= ptr356; ptr387 = (byte*)ptr387 + 1)
												{
													void* ptr388 = ptr387;
													int num677 = num590;
													void* memPtr35 = ptr388;
													int num682;
													if (num677 != 3)
													{
														long num678 = LZ4_read_ARCH.Invoke(memPtr35);
														int num679 = num677;
														long num680 = num678;
														int num681 = InstructionHelper.Select(num679 == 3, 13, 12);
														num682 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num680 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num681)) : ((num680 << 24) * 889523592379L >>> (int)(uint)(64 - num681)));
													}
													else
													{
														int num683 = LZ4_read32.Invoke(memPtr35);
														int num684 = num677;
														int num685 = num683;
														num682 = ((num684 != 3) ? (num685 * -1640531535 >>> 20) : (num685 * -1640531535 >>> 19));
													}
													int num686 = num682;
													void* ptr389 = ptr329;
													int num687 = num686;
													int num688 = num590;
													void* ptr390 = ptr389;
													int num689 = num687;
													switch (num688)
													{
													case 1:
														*(IntPtr*)((byte*)ptr390 + (nint)(uint)num689 * (nint)sizeof(void*)) = (nint)0;
														break;
													case 2:
														((int*)ptr390)[(uint)num689] = 0;
														break;
													case 3:
														((short*)ptr390)[(uint)num689] = 0;
														break;
													}
												}
											}
										}
										if ((uint)num671 >= 15u)
										{
											void* ptr391 = ptr358;
											*(sbyte*)ptr391 = (sbyte)((byte)(*(sbyte*)ptr391) + 15);
											num671 -= 15;
											LZ4_write32.Invoke(ptr339, -1);
											while ((uint)num671 >= 1020u)
											{
												ptr339 = (byte*)ptr339 + 4;
												LZ4_write32.Invoke(ptr339, -1);
												num671 -= 1020;
											}
											ptr339 = (byte*)ptr339 + (uint)num671 / 255u;
											sbyte b14 = (sbyte)((uint)num671 % 255u);
											void* ptr392 = ptr339;
											ptr339 = (byte*)ptr392 + 1;
											*(sbyte*)ptr392 = b14;
										}
										else
										{
											int num690 = (byte)(sbyte)num671;
											void* ptr393 = ptr358;
											*(sbyte*)ptr393 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr393)) + num690);
										}
										ptr334 = ptr330;
										if (ptr330 >= ptr336)
										{
											goto end_IL_afdc;
										}
										sbyte* ptr394 = (sbyte*)ptr330 + -2;
										int num691 = num590;
										void* memPtr36 = ptr394;
										int num696;
										if (num691 != 3)
										{
											long num692 = LZ4_read_ARCH.Invoke(memPtr36);
											int num693 = num691;
											long num694 = num692;
											int num695 = InstructionHelper.Select(num693 == 3, 13, 12);
											num696 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num694 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num695)) : ((num694 << 24) * 889523592379L >>> (int)(uint)(64 - num695)));
										}
										else
										{
											int num697 = LZ4_read32.Invoke(memPtr36);
											int num698 = num691;
											int num699 = num697;
											num696 = ((num698 != 3) ? (num699 * -1640531535 >>> 20) : (num699 * -1640531535 >>> 19));
										}
										int num700 = num696;
										if (num590 == 1)
										{
											*(byte**)((byte*)ptr329 + (nint)(uint)num700 * (nint)sizeof(void*)) = (byte*)ptr330 + -2;
										}
										else
										{
											int num701 = (int)((long)((byte*)ptr330 + -2) - (long)ptr331);
											void* ptr395 = ptr329;
											int num702 = num700;
											int num703 = num701;
											int num704 = num590;
											void* ptr396 = ptr395;
											int num705 = num702;
											int num706 = num703;
											switch (num704)
											{
											case 2:
												((int*)ptr396)[(uint)num705] = num706;
												break;
											case 3:
												((short*)ptr396)[(uint)num705] = (short)num706;
												break;
											}
										}
										if (num590 == 1)
										{
											void* ptr397 = ptr329;
											void* ptr398 = ptr330;
											int num707 = num590;
											void* tableBase4 = ptr397;
											void* ptr399 = ptr398;
											void* ptr400 = ptr399;
											int num708 = num707;
											void* memPtr37 = ptr400;
											int h4;
											if (num708 != 3)
											{
												long num709 = LZ4_read_ARCH.Invoke(memPtr37);
												int num710 = num708;
												long num711 = num709;
												int num712 = InstructionHelper.Select(num710 == 3, 13, 12);
												h4 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num711 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num712)) : ((num711 << 24) * 889523592379L >>> (int)(uint)(64 - num712)));
											}
											else
											{
												int num713 = LZ4_read32.Invoke(memPtr37);
												int num714 = num708;
												int num715 = num713;
												h4 = ((num714 != 3) ? (num715 * -1640531535 >>> 20) : (num715 * -1640531535 >>> 19));
											}
											ptr347 = LZ4_getPositionOnHash.Invoke(h4, tableBase4, num707);
											void* ptr401 = ptr329;
											void* ptr402 = ptr330;
											int num716 = num590;
											void* ptr403 = ptr401;
											void* ptr404 = ptr402;
											void* ptr405 = ptr404;
											int num717 = num716;
											void* memPtr38 = ptr405;
											int num722;
											if (num717 != 3)
											{
												long num718 = LZ4_read_ARCH.Invoke(memPtr38);
												int num719 = num717;
												long num720 = num718;
												int num721 = InstructionHelper.Select(num719 == 3, 13, 12);
												num722 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num720 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num721)) : ((num720 << 24) * 889523592379L >>> (int)(uint)(64 - num721)));
											}
											else
											{
												int num723 = LZ4_read32.Invoke(memPtr38);
												int num724 = num717;
												int num725 = num723;
												num722 = ((num724 != 3) ? (num725 * -1640531535 >>> 20) : (num725 * -1640531535 >>> 19));
											}
											*(void**)((byte*)ptr403 + (nint)(uint)num722 * (nint)sizeof(void*)) = ptr404;
											if ((byte*)ptr347 + 65535 >= ptr330 && LZ4_read32.Invoke(ptr347) == LZ4_read32.Invoke(ptr330))
											{
												void* ptr406 = ptr339;
												ptr339 = (byte*)ptr406 + 1;
												ptr358 = ptr406;
												*(sbyte*)ptr358 = 0;
												continue;
											}
										}
										else
										{
											void* ptr407 = ptr330;
											int num726 = num590;
											void* memPtr39 = ptr407;
											int num731;
											if (num726 != 3)
											{
												long num727 = LZ4_read_ARCH.Invoke(memPtr39);
												int num728 = num726;
												long num729 = num727;
												int num730 = InstructionHelper.Select(num728 == 3, 13, 12);
												num731 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num729 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num730)) : ((num729 << 24) * 889523592379L >>> (int)(uint)(64 - num730)));
											}
											else
											{
												int num732 = LZ4_read32.Invoke(memPtr39);
												int num733 = num726;
												int num734 = num732;
												num731 = ((num733 != 3) ? (num734 * -1640531535 >>> 20) : (num734 * -1640531535 >>> 19));
											}
											int num735 = num731;
											int num736 = (int)((long)ptr330 - (long)ptr331);
											void* ptr408 = ptr329;
											int num737 = num735;
											int num738 = num590;
											void* ptr409 = ptr408;
											int num739 = num737;
											int num740 = num738 switch
											{
												2 => ((int*)ptr409)[(uint)num739], 
												3 => (ushort)((short*)ptr409)[(uint)num739], 
												_ => 0, 
											};
											switch (num589)
											{
											case 3:
												if ((uint)num740 < (uint)currentOffset4)
												{
													int num741 = num735;
													int num742 = 2;
													void* ptr410 = dictCtx4;
													int num743 = num741;
													num740 = num742 switch
													{
														2 => ((int*)ptr410)[(uint)num743], 
														3 => (ushort)((short*)ptr410)[(uint)num743], 
														_ => 0, 
													};
													ptr347 = (byte*)ptr338 + (uint)num740;
													ptr341 = ptr332;
													num740 += num595;
												}
												else
												{
													ptr347 = (byte*)ptr331 + (uint)num740;
													ptr341 = ptr328;
												}
												break;
											case 2:
												if ((uint)num740 < (uint)currentOffset4)
												{
													ptr347 = (byte*)ptr338 + (uint)num740;
													ptr341 = ptr332;
												}
												else
												{
													ptr347 = (byte*)ptr331 + (uint)num740;
													ptr341 = ptr328;
												}
												break;
											default:
												ptr347 = (byte*)ptr331 + (uint)num740;
												break;
											}
											void* ptr411 = ptr329;
											int num744 = num735;
											int num745 = num736;
											int num746 = num590;
											void* ptr412 = ptr411;
											int num747 = num744;
											int num748 = num745;
											switch (num746)
											{
											case 2:
												((int*)ptr412)[(uint)num747] = num748;
												break;
											case 3:
												((short*)ptr412)[(uint)num747] = (short)num748;
												break;
											}
											if ((num588 != 1 || (uint)num740 >= (uint)num597) && (num590 == 3 || (uint)(num740 + 65535) >= (uint)num736) && LZ4_read32.Invoke(ptr347) == LZ4_read32.Invoke(ptr330))
											{
												void* ptr413 = ptr339;
												ptr339 = (byte*)ptr413 + 1;
												ptr358 = ptr413;
												*(sbyte*)ptr358 = 0;
												if (num596 != 0)
												{
													num598 = num736 - num740;
												}
												continue;
											}
										}
										goto IL_d03f;
									}
									goto IL_c4b6;
									IL_d03f:
									sbyte* ptr414 = (sbyte*)ptr330 + 1;
									ptr330 = ptr414;
									int num749 = num590;
									void* memPtr40 = ptr414;
									int num754;
									if (num749 != 3)
									{
										long num750 = LZ4_read_ARCH.Invoke(memPtr40);
										int num751 = num749;
										long num752 = num750;
										int num753 = InstructionHelper.Select(num751 == 3, 13, 12);
										num754 = (int)((LZ4_isLittleEndian.Invoke() == 0) ? ((num752 >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num753)) : ((num752 << 24) * 889523592379L >>> (int)(uint)(64 - num753)));
									}
									else
									{
										int num755 = LZ4_read32.Invoke(memPtr40);
										int num756 = num749;
										int num757 = num755;
										num754 = ((num756 != 3) ? (num757 * -1640531535 >>> 20) : (num757 * -1640531535 >>> 19));
									}
									num624 = num754;
									continue;
									IL_b6e6:
									if (num596 != 0)
									{
										num598 = num640 - num644;
									}
									goto IL_b70c;
									continue;
									end_IL_afdc:
									break;
								}
							}
							long num758 = (long)ptr335 - (long)ptr334;
							if (num591 != 0 && (byte*)ptr339 + num758 + 1 + (ulong)(num758 + 255L - 15L) / 255uL > ptr340)
							{
								if (num591 != 2)
								{
									num599 = 0;
									goto IL_d3a2;
								}
								num758 = (long)ptr340 - (long)ptr339 - 1L;
								num758 -= (long)((ulong)(num758 + 256L - 15L) / 256uL);
							}
							if ((ulong)num758 >= 15uL)
							{
								long num759 = num758 - 15L;
								void* ptr415 = ptr339;
								ptr339 = (byte*)ptr415 + 1;
								*(sbyte*)ptr415 = -16;
								while ((ulong)num759 >= 255uL)
								{
									void* ptr416 = ptr339;
									ptr339 = (byte*)ptr416 + 1;
									*(sbyte*)ptr416 = -1;
									num759 -= 255L;
								}
								sbyte b15 = (sbyte)num759;
								void* ptr417 = ptr339;
								ptr339 = (byte*)ptr417 + 1;
								*(sbyte*)ptr417 = b15;
							}
							else
							{
								sbyte b16 = (sbyte)(num758 << 4);
								void* ptr418 = ptr339;
								ptr339 = (byte*)ptr418 + 1;
								*(sbyte*)ptr418 = b16;
							}
							llvm_memcpy_p0_p0_i64.Invoke(ptr339, ptr334, num758, isVolatile: false);
							ptr330 = (byte*)ptr334 + num758;
							ptr339 = (byte*)ptr339 + num758;
							if (num591 == 2)
							{
								*(int*)ptr326 = (int)((long)ptr330 - (long)ptr328);
							}
							num599 = (int)((long)ptr339 - (long)ptr327);
						}
						goto IL_d3a2;
					}
					if (num577 != 0 && num578 <= 0)
					{
						num580 = 0;
					}
					else
					{
						*(sbyte*)ptr319 = 0;
						if (num577 == 2)
						{
							*(int*)ptr318 = 0;
						}
						num580 = 1;
					}
				}
				goto IL_d3ac;
			}
			if ((uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize < 65536u && (uint)((LZ4_stream_t_internal*)LZ4_stream)->dictSize < (uint)((LZ4_stream_t_internal*)LZ4_stream)->currentOffset)
			{
				int num760 = num;
				int num761 = maxOutputSize;
				int num762 = inputSize;
				void* ptr419 = dest;
				void* ptr420 = source;
				void* ptr421 = LZ4_stream;
				int num763 = num760;
				int num764 = 1;
				int num765 = 2;
				int num766 = 2;
				int num767 = 1;
				int num768 = num761;
				void* ptr422 = null;
				int num769 = num762;
				void* ptr423 = ptr419;
				void* ptr424 = ptr420;
				void* ptr425 = ptr421;
				if ((uint)num769 > 2113929216u)
				{
					num770 = 0;
				}
				else
				{
					if (num769 != 0)
					{
						int num771 = num764;
						int num772 = num765;
						int num773 = num766;
						int num774 = num767;
						int num775 = num768;
						void* ptr426 = ptr422;
						int num776 = num769;
						void* ptr427 = ptr423;
						void* ptr428 = ptr424;
						void* ptr429 = ptr425;
						int num777 = num763;
						int num778 = num771;
						int num779 = num772;
						int num780 = num773;
						int num781 = num774;
						int num782 = num775;
						void* ptr430 = ptr426;
						int num783 = num776;
						void* ptr431 = ptr427;
						void* ptr432 = ptr428;
						void* ptr433 = ptr429;
						void* ptr434 = ptr432;
						int currentOffset5 = ((LZ4_stream_t_internal*)ptr433)->currentOffset;
						void* ptr435 = (byte*)ptr432 + (0L - (long)(uint)currentOffset5);
						void* dictCtx5 = ((LZ4_stream_t_internal*)ptr433)->dictCtx;
						void* ptr436 = ((num779 != 3) ? ((LZ4_stream_t_internal*)ptr433)->dictionary : ((LZ4_stream_t_internal*)dictCtx5)->dictionary);
						int num784 = ((num779 != 3) ? ((LZ4_stream_t_internal*)ptr433)->dictSize : ((LZ4_stream_t_internal*)dictCtx5)->dictSize);
						int num785 = ((num779 == 3) ? (currentOffset5 - ((LZ4_stream_t_internal*)dictCtx5)->currentOffset) : 0);
						int num786 = ((num779 != 2) ? ((num779 == 3) ? 1 : 0) : (-1));
						int num787 = currentOffset5 - num784;
						void* ptr437 = ((ptr436 == null) ? ptr436 : ((byte*)ptr436 + (uint)num784));
						void* ptr438 = ptr432;
						void* ptr439 = (byte*)ptr434 + num783;
						void* ptr440 = (byte*)ptr439 + -12 + 1;
						void* ptr441 = (byte*)ptr439 + -5;
						void* ptr442 = ((ptr436 != null) ? ((num779 != 3) ? ((byte*)ptr436 + (uint)num784 + (0L - (long)(uint)currentOffset5)) : ((byte*)ptr436 + (uint)num784 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx5)->currentOffset))) : null);
						void* ptr443 = ptr431;
						void* ptr444 = (byte*)ptr443 + num782;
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
							void* ptr445 = (byte*)ptr432 + (0L - (long)(uint)((num779 == 1) ? num784 : 0));
							if (num779 == 3)
							{
								((LZ4_stream_t_internal*)ptr433)->dictCtx = null;
								((LZ4_stream_t_internal*)ptr433)->dictSize = num783;
							}
							else
							{
								((LZ4_stream_t_internal*)ptr433)->dictSize += num783;
							}
							((LZ4_stream_t_internal*)ptr433)->currentOffset += num783;
							((LZ4_stream_t_internal*)ptr433)->tableType = num780;
							if (num783 >= 13)
							{
								void* ptr446 = ptr434;
								int num790 = num780;
								void* memPtr41 = ptr446;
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
									*(void**)((byte*)ptr433 + (nint)(uint)num799 * (nint)sizeof(void*)) = ptr434;
								}
								else
								{
									void* ptr447 = ptr433;
									int num800 = num799;
									int num801 = currentOffset5;
									int num802 = num780;
									void* ptr448 = ptr447;
									int num803 = num800;
									int num804 = num801;
									switch (num802)
									{
									case 2:
										((int*)ptr448)[(uint)num803] = num804;
										break;
									case 3:
										((short*)ptr448)[(uint)num803] = (short)num804;
										break;
									}
								}
								ptr434 = (byte*)ptr434 + 1;
								void* ptr449 = ptr434;
								int num805 = num780;
								void* memPtr42 = ptr449;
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
									void* ptr451;
									if (num780 == 1)
									{
										void* ptr450 = ptr434;
										int num815 = 1;
										int num816 = num777 << 6;
										while (true)
										{
											int num817 = num814;
											ptr434 = ptr450;
											ptr450 = (byte*)ptr450 + num815;
											num815 = checked(num816++) >> 6;
											if (ptr450 > ptr440)
											{
												break;
											}
											ptr451 = LZ4_getPositionOnHash.Invoke(num817, ptr433, num780);
											void* ptr452 = ptr450;
											int num818 = num780;
											void* memPtr43 = ptr452;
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
											*(void**)((byte*)ptr433 + (nint)(uint)num817 * (nint)sizeof(void*)) = ptr434;
											if (((byte*)ptr451 + 65535 >= ptr434) ? (LZ4_read32.Invoke(ptr451) != LZ4_read32.Invoke(ptr434)) : true)
											{
												continue;
											}
											goto IL_e2c4;
										}
										break;
									}
									void* ptr453 = ptr434;
									int num827 = 1;
									int num828 = num777 << 6;
									int num830;
									int num834;
									while (true)
									{
										int num829 = num814;
										num830 = (int)((long)ptr453 - (long)ptr435);
										void* ptr454 = ptr433;
										int num831 = num829;
										int num832 = num780;
										void* ptr455 = ptr454;
										int num833 = num831;
										num834 = num832 switch
										{
											2 => ((int*)ptr455)[(uint)num833], 
											3 => (ushort)((short*)ptr455)[(uint)num833], 
											_ => 0, 
										};
										ptr434 = ptr453;
										ptr453 = (byte*)ptr453 + num827;
										num827 = checked(num828++) >> 6;
										if (ptr453 > ptr440)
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
												void* ptr456 = dictCtx5;
												int num837 = num835;
												num834 = num836 switch
												{
													2 => ((int*)ptr456)[(uint)num837], 
													3 => (ushort)((short*)ptr456)[(uint)num837], 
													_ => 0, 
												};
												ptr451 = (byte*)ptr442 + (uint)num834;
												num834 += num785;
												ptr445 = ptr436;
											}
											else
											{
												ptr451 = (byte*)ptr435 + (uint)num834;
												ptr445 = ptr432;
											}
											break;
										case 2:
											if ((uint)num834 < (uint)currentOffset5)
											{
												ptr451 = (byte*)ptr442 + (uint)num834;
												ptr445 = ptr436;
											}
											else
											{
												ptr451 = (byte*)ptr435 + (uint)num834;
												ptr445 = ptr432;
											}
											break;
										default:
											ptr451 = (byte*)ptr435 + (uint)num834;
											break;
										}
										void* ptr457 = ptr453;
										int num838 = num780;
										void* memPtr44 = ptr457;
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
										void* ptr458 = ptr433;
										int num847 = num829;
										int num848 = num830;
										int num849 = num780;
										void* ptr459 = ptr458;
										int num850 = num847;
										int num851 = num848;
										switch (num849)
										{
										case 2:
											((int*)ptr459)[(uint)num850] = num851;
											break;
										case 3:
											((short*)ptr459)[(uint)num850] = (short)num851;
											break;
										}
										if ((num778 == 1 && (uint)num834 < (uint)num787) || (num780 != 3 && (uint)(num834 + 65535) < (uint)num830) || LZ4_read32.Invoke(ptr451) != LZ4_read32.Invoke(ptr434))
										{
											continue;
										}
										goto IL_e29e;
									}
									break;
									IL_e2c4:
									void* ptr460 = ptr434;
									if (ptr451 > ptr445 && (byte)((sbyte*)ptr434)[-1] == (byte)((sbyte*)ptr451)[-1])
									{
										do
										{
											ptr434 = (byte*)ptr434 + -1;
											ptr451 = (byte*)ptr451 + -1;
										}
										while (ptr434 > ptr438 && ptr451 > ptr445 && (byte)((sbyte*)ptr434)[-1] == (byte)((sbyte*)ptr451)[-1]);
									}
									int num852 = (int)((long)ptr434 - (long)ptr438);
									void* ptr461 = ptr443;
									ptr443 = (byte*)ptr461 + 1;
									void* ptr462 = ptr461;
									if (num781 == 1 && (byte*)ptr443 + (uint)num852 + 8 + (uint)num852 / 255u > ptr444)
									{
										goto IL_e3de;
									}
									if (num781 == 2 && (byte*)ptr443 + (uint)(num852 + 240) / 255u + (uint)num852 + 2 + 1 + 12 + -4 > ptr444)
									{
										ptr443 = (byte*)ptr443 + -1;
										break;
									}
									if ((uint)num852 >= 15u)
									{
										int num853 = num852 - 15;
										*(sbyte*)ptr462 = -16;
										while ((uint)num853 >= 255u)
										{
											void* ptr463 = ptr443;
											ptr443 = (byte*)ptr463 + 1;
											*(sbyte*)ptr463 = -1;
											num853 -= 255;
										}
										sbyte b17 = (sbyte)num853;
										void* ptr464 = ptr443;
										ptr443 = (byte*)ptr464 + 1;
										*(sbyte*)ptr464 = b17;
									}
									else
									{
										*(sbyte*)ptr462 = (sbyte)(num852 << 4);
									}
									byte* num854 = (byte*)ptr443 + (uint)num852;
									void* ptr465 = ptr438;
									void* ptr466 = ptr443;
									void* ptr467 = num854;
									void* ptr468 = ptr465;
									void* ptr469 = ptr466;
									void* ptr470 = ptr468;
									void* ptr471 = ptr467;
									do
									{
										llvm_memcpy_p0_p0_i64.Invoke(ptr469, ptr470, 8L, isVolatile: false);
										ptr469 = (byte*)ptr469 + 8;
										ptr470 = (byte*)ptr470 + 8;
									}
									while (ptr469 < ptr471);
									ptr443 = (byte*)ptr443 + (uint)num852;
									while (true)
									{
										if (num781 == 2 && (byte*)ptr443 + 2 + 1 + 12 + -4 > ptr444)
										{
											ptr443 = ptr462;
											goto end_IL_dbaa;
										}
										if (num786 != 0)
										{
											LZ4_writeLE16.Invoke(ptr443, (short)num788);
											ptr443 = (byte*)ptr443 + 2;
										}
										else
										{
											LZ4_writeLE16.Invoke(ptr443, (short)((long)ptr434 - (long)ptr451));
											ptr443 = (byte*)ptr443 + 2;
										}
										void* ptr472;
										int num856;
										if ((num779 == 2 || num779 == 3) && ptr445 == ptr436)
										{
											ptr472 = (byte*)ptr434 + ((long)ptr437 - (long)ptr451);
											if (ptr472 > ptr441)
											{
												ptr472 = ptr441;
											}
											void* intPtr5 = ptr472;
											sbyte* ptr473 = (sbyte*)ptr451 + 4;
											sbyte* ptr474 = (sbyte*)ptr434 + 4;
											void* ptr475 = intPtr5;
											void* ptr476 = ptr473;
											void* ptr477 = ptr474;
											void* ptr478 = ptr477;
											if (ptr477 < (byte*)ptr475 + -7)
											{
												long num855 = LZ4_read_ARCH.Invoke(ptr476) ^ LZ4_read_ARCH.Invoke(ptr477);
												if (num855 != 0L)
												{
													num856 = LZ4_NbCommonBytes.Invoke(num855);
													goto IL_e8aa;
												}
												ptr477 = (byte*)ptr477 + 8;
												ptr476 = (byte*)ptr476 + 8;
											}
											while (true)
											{
												if (ptr477 < (byte*)ptr475 + -7)
												{
													long num857 = LZ4_read_ARCH.Invoke(ptr476) ^ LZ4_read_ARCH.Invoke(ptr477);
													if (num857 == 0L)
													{
														ptr477 = (byte*)ptr477 + 8;
														ptr476 = (byte*)ptr476 + 8;
														continue;
													}
													num856 = (int)((long)((byte*)ptr477 + (uint)LZ4_NbCommonBytes.Invoke(num857)) - (long)ptr478);
													break;
												}
												if (ptr477 < (byte*)ptr475 + -3 && LZ4_read32.Invoke(ptr476) == LZ4_read32.Invoke(ptr477))
												{
													ptr477 = (byte*)ptr477 + 4;
													ptr476 = (byte*)ptr476 + 4;
												}
												if (ptr477 < (byte*)ptr475 + -1 && (ushort)LZ4_read16.Invoke(ptr476) == (ushort)LZ4_read16.Invoke(ptr477))
												{
													ptr477 = (byte*)ptr477 + 2;
													ptr476 = (byte*)ptr476 + 2;
												}
												if (ptr477 < ptr475 && (byte)(*(sbyte*)ptr476) == (byte)(*(sbyte*)ptr477))
												{
													ptr477 = (byte*)ptr477 + 1;
												}
												num856 = (int)((long)ptr477 - (long)ptr478);
												break;
											}
											goto IL_e8aa;
										}
										sbyte* ptr479 = (sbyte*)ptr451 + 4;
										sbyte* ptr480 = (sbyte*)ptr434 + 4;
										void* ptr481 = ptr441;
										void* ptr482 = ptr479;
										void* ptr483 = ptr480;
										void* ptr484 = ptr483;
										int num859;
										if (ptr483 < (byte*)ptr481 + -7)
										{
											long num858 = LZ4_read_ARCH.Invoke(ptr482) ^ LZ4_read_ARCH.Invoke(ptr483);
											if (num858 != 0L)
											{
												num859 = LZ4_NbCommonBytes.Invoke(num858);
												goto IL_ed75;
											}
											ptr483 = (byte*)ptr483 + 8;
											ptr482 = (byte*)ptr482 + 8;
										}
										while (true)
										{
											if (ptr483 < (byte*)ptr481 + -7)
											{
												long num860 = LZ4_read_ARCH.Invoke(ptr482) ^ LZ4_read_ARCH.Invoke(ptr483);
												if (num860 == 0L)
												{
													ptr483 = (byte*)ptr483 + 8;
													ptr482 = (byte*)ptr482 + 8;
													continue;
												}
												num859 = (int)((long)((byte*)ptr483 + (uint)LZ4_NbCommonBytes.Invoke(num860)) - (long)ptr484);
												break;
											}
											if (ptr483 < (byte*)ptr481 + -3 && LZ4_read32.Invoke(ptr482) == LZ4_read32.Invoke(ptr483))
											{
												ptr483 = (byte*)ptr483 + 4;
												ptr482 = (byte*)ptr482 + 4;
											}
											if (ptr483 < (byte*)ptr481 + -1 && (ushort)LZ4_read16.Invoke(ptr482) == (ushort)LZ4_read16.Invoke(ptr483))
											{
												ptr483 = (byte*)ptr483 + 2;
												ptr482 = (byte*)ptr482 + 2;
											}
											if (ptr483 < ptr481 && (byte)(*(sbyte*)ptr482) == (byte)(*(sbyte*)ptr483))
											{
												ptr483 = (byte*)ptr483 + 1;
											}
											num859 = (int)((long)ptr483 - (long)ptr484);
											break;
										}
										goto IL_ed75;
										IL_ed75:
										int num861 = num859;
										ptr434 = (byte*)ptr434 + ((long)(uint)num861 + 4L);
										goto IL_eda1;
										IL_e8aa:
										num861 = num856;
										ptr434 = (byte*)ptr434 + ((long)(uint)num861 + 4L);
										if (ptr434 != ptr472)
										{
											goto IL_eda1;
										}
										void* ptr485 = ptr432;
										void* ptr486 = ptr472;
										void* ptr487 = ptr441;
										void* ptr488 = ptr485;
										void* ptr489 = ptr486;
										void* ptr490 = ptr489;
										int num863;
										if (ptr489 < (byte*)ptr487 + -7)
										{
											long num862 = LZ4_read_ARCH.Invoke(ptr488) ^ LZ4_read_ARCH.Invoke(ptr489);
											if (num862 != 0L)
											{
												num863 = LZ4_NbCommonBytes.Invoke(num862);
												goto IL_eb08;
											}
											ptr489 = (byte*)ptr489 + 8;
											ptr488 = (byte*)ptr488 + 8;
										}
										while (true)
										{
											if (ptr489 < (byte*)ptr487 + -7)
											{
												long num864 = LZ4_read_ARCH.Invoke(ptr488) ^ LZ4_read_ARCH.Invoke(ptr489);
												if (num864 == 0L)
												{
													ptr489 = (byte*)ptr489 + 8;
													ptr488 = (byte*)ptr488 + 8;
													continue;
												}
												num863 = (int)((long)((byte*)ptr489 + (uint)LZ4_NbCommonBytes.Invoke(num864)) - (long)ptr490);
												break;
											}
											if (ptr489 < (byte*)ptr487 + -3 && LZ4_read32.Invoke(ptr488) == LZ4_read32.Invoke(ptr489))
											{
												ptr489 = (byte*)ptr489 + 4;
												ptr488 = (byte*)ptr488 + 4;
											}
											if (ptr489 < (byte*)ptr487 + -1 && (ushort)LZ4_read16.Invoke(ptr488) == (ushort)LZ4_read16.Invoke(ptr489))
											{
												ptr489 = (byte*)ptr489 + 2;
												ptr488 = (byte*)ptr488 + 2;
											}
											if (ptr489 < ptr487 && (byte)(*(sbyte*)ptr488) == (byte)(*(sbyte*)ptr489))
											{
												ptr489 = (byte*)ptr489 + 1;
											}
											num863 = (int)((long)ptr489 - (long)ptr490);
											break;
										}
										goto IL_eb08;
										IL_eb08:
										int num865 = num863;
										num861 += num865;
										ptr434 = (byte*)ptr434 + (uint)num865;
										goto IL_eda1;
										IL_eda1:
										if (num781 != 0 && (byte*)ptr443 + 6 + (uint)(num861 + 240) / 255u > ptr444)
										{
											if (num781 != 2)
											{
												break;
											}
											int num866 = 14 + ((int)((long)ptr444 - (long)ptr443) - 1 - 5) * 255;
											ptr434 = (byte*)ptr434 + (0L - (long)(uint)(num861 - num866));
											num861 = num866;
											if (ptr434 <= ptr460)
											{
												for (void* ptr491 = ptr434; ptr491 <= ptr460; ptr491 = (byte*)ptr491 + 1)
												{
													void* ptr492 = ptr491;
													int num867 = num780;
													void* memPtr45 = ptr492;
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
													void* ptr493 = ptr433;
													int num877 = num876;
													int num878 = num780;
													void* ptr494 = ptr493;
													int num879 = num877;
													switch (num878)
													{
													case 1:
														*(IntPtr*)((byte*)ptr494 + (nint)(uint)num879 * (nint)sizeof(void*)) = (nint)0;
														break;
													case 2:
														((int*)ptr494)[(uint)num879] = 0;
														break;
													case 3:
														((short*)ptr494)[(uint)num879] = 0;
														break;
													}
												}
											}
										}
										if ((uint)num861 >= 15u)
										{
											void* ptr495 = ptr462;
											*(sbyte*)ptr495 = (sbyte)((byte)(*(sbyte*)ptr495) + 15);
											num861 -= 15;
											LZ4_write32.Invoke(ptr443, -1);
											while ((uint)num861 >= 1020u)
											{
												ptr443 = (byte*)ptr443 + 4;
												LZ4_write32.Invoke(ptr443, -1);
												num861 -= 1020;
											}
											ptr443 = (byte*)ptr443 + (uint)num861 / 255u;
											sbyte b18 = (sbyte)((uint)num861 % 255u);
											void* ptr496 = ptr443;
											ptr443 = (byte*)ptr496 + 1;
											*(sbyte*)ptr496 = b18;
										}
										else
										{
											int num880 = (byte)(sbyte)num861;
											void* ptr497 = ptr462;
											*(sbyte*)ptr497 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr497)) + num880);
										}
										ptr438 = ptr434;
										if (ptr434 >= ptr440)
										{
											goto end_IL_dbaa;
										}
										sbyte* ptr498 = (sbyte*)ptr434 + -2;
										int num881 = num780;
										void* memPtr46 = ptr498;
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
											*(byte**)((byte*)ptr433 + (nint)(uint)num890 * (nint)sizeof(void*)) = (byte*)ptr434 + -2;
										}
										else
										{
											int num891 = (int)((long)((byte*)ptr434 + -2) - (long)ptr435);
											void* ptr499 = ptr433;
											int num892 = num890;
											int num893 = num891;
											int num894 = num780;
											void* ptr500 = ptr499;
											int num895 = num892;
											int num896 = num893;
											switch (num894)
											{
											case 2:
												((int*)ptr500)[(uint)num895] = num896;
												break;
											case 3:
												((short*)ptr500)[(uint)num895] = (short)num896;
												break;
											}
										}
										if (num780 == 1)
										{
											void* ptr501 = ptr433;
											void* ptr502 = ptr434;
											int num897 = num780;
											void* tableBase5 = ptr501;
											void* ptr503 = ptr502;
											void* ptr504 = ptr503;
											int num898 = num897;
											void* memPtr47 = ptr504;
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
											ptr451 = LZ4_getPositionOnHash.Invoke(h5, tableBase5, num897);
											void* ptr505 = ptr433;
											void* ptr506 = ptr434;
											int num906 = num780;
											void* ptr507 = ptr505;
											void* ptr508 = ptr506;
											void* ptr509 = ptr508;
											int num907 = num906;
											void* memPtr48 = ptr509;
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
											*(void**)((byte*)ptr507 + (nint)(uint)num912 * (nint)sizeof(void*)) = ptr508;
											if ((byte*)ptr451 + 65535 >= ptr434 && LZ4_read32.Invoke(ptr451) == LZ4_read32.Invoke(ptr434))
											{
												void* ptr510 = ptr443;
												ptr443 = (byte*)ptr510 + 1;
												ptr462 = ptr510;
												*(sbyte*)ptr462 = 0;
												continue;
											}
										}
										else
										{
											void* ptr511 = ptr434;
											int num916 = num780;
											void* memPtr49 = ptr511;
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
											int num926 = (int)((long)ptr434 - (long)ptr435);
											void* ptr512 = ptr433;
											int num927 = num925;
											int num928 = num780;
											void* ptr513 = ptr512;
											int num929 = num927;
											int num930 = num928 switch
											{
												2 => ((int*)ptr513)[(uint)num929], 
												3 => (ushort)((short*)ptr513)[(uint)num929], 
												_ => 0, 
											};
											switch (num779)
											{
											case 3:
												if ((uint)num930 < (uint)currentOffset5)
												{
													int num931 = num925;
													int num932 = 2;
													void* ptr514 = dictCtx5;
													int num933 = num931;
													num930 = num932 switch
													{
														2 => ((int*)ptr514)[(uint)num933], 
														3 => (ushort)((short*)ptr514)[(uint)num933], 
														_ => 0, 
													};
													ptr451 = (byte*)ptr442 + (uint)num930;
													ptr445 = ptr436;
													num930 += num785;
												}
												else
												{
													ptr451 = (byte*)ptr435 + (uint)num930;
													ptr445 = ptr432;
												}
												break;
											case 2:
												if ((uint)num930 < (uint)currentOffset5)
												{
													ptr451 = (byte*)ptr442 + (uint)num930;
													ptr445 = ptr436;
												}
												else
												{
													ptr451 = (byte*)ptr435 + (uint)num930;
													ptr445 = ptr432;
												}
												break;
											default:
												ptr451 = (byte*)ptr435 + (uint)num930;
												break;
											}
											void* ptr515 = ptr433;
											int num934 = num925;
											int num935 = num926;
											int num936 = num780;
											void* ptr516 = ptr515;
											int num937 = num934;
											int num938 = num935;
											switch (num936)
											{
											case 2:
												((int*)ptr516)[(uint)num937] = num938;
												break;
											case 3:
												((short*)ptr516)[(uint)num937] = (short)num938;
												break;
											}
											if ((num778 != 1 || (uint)num930 >= (uint)num787) && (num780 == 3 || (uint)(num930 + 65535) >= (uint)num926) && LZ4_read32.Invoke(ptr451) == LZ4_read32.Invoke(ptr434))
											{
												void* ptr517 = ptr443;
												ptr443 = (byte*)ptr517 + 1;
												ptr462 = ptr517;
												*(sbyte*)ptr462 = 0;
												if (num786 != 0)
												{
													num788 = num926 - num930;
												}
												continue;
											}
										}
										goto IL_fbcb;
									}
									goto IL_f06e;
									IL_fbcb:
									sbyte* ptr518 = (sbyte*)ptr434 + 1;
									ptr434 = ptr518;
									int num939 = num780;
									void* memPtr50 = ptr518;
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
									IL_e29e:
									if (num786 != 0)
									{
										num788 = num830 - num834;
									}
									goto IL_e2c4;
									continue;
									end_IL_dbaa:
									break;
								}
							}
							long num948 = (long)ptr439 - (long)ptr438;
							if (num781 != 0 && (byte*)ptr443 + num948 + 1 + (ulong)(num948 + 255L - 15L) / 255uL > ptr444)
							{
								if (num781 != 2)
								{
									num789 = 0;
									goto IL_ff2e;
								}
								num948 = (long)ptr444 - (long)ptr443 - 1L;
								num948 -= (long)((ulong)(num948 + 256L - 15L) / 256uL);
							}
							if ((ulong)num948 >= 15uL)
							{
								long num949 = num948 - 15L;
								void* ptr519 = ptr443;
								ptr443 = (byte*)ptr519 + 1;
								*(sbyte*)ptr519 = -16;
								while ((ulong)num949 >= 255uL)
								{
									void* ptr520 = ptr443;
									ptr443 = (byte*)ptr520 + 1;
									*(sbyte*)ptr520 = -1;
									num949 -= 255L;
								}
								sbyte b19 = (sbyte)num949;
								void* ptr521 = ptr443;
								ptr443 = (byte*)ptr521 + 1;
								*(sbyte*)ptr521 = b19;
							}
							else
							{
								sbyte b20 = (sbyte)(num948 << 4);
								void* ptr522 = ptr443;
								ptr443 = (byte*)ptr522 + 1;
								*(sbyte*)ptr522 = b20;
							}
							llvm_memcpy_p0_p0_i64.Invoke(ptr443, ptr438, num948, isVolatile: false);
							ptr434 = (byte*)ptr438 + num948;
							ptr443 = (byte*)ptr443 + num948;
							if (num781 == 2)
							{
								*(int*)ptr430 = (int)((long)ptr434 - (long)ptr432);
							}
							num789 = (int)((long)ptr443 - (long)ptr431);
						}
						goto IL_ff2e;
					}
					if (num767 != 0 && num768 <= 0)
					{
						num770 = 0;
					}
					else
					{
						*(sbyte*)ptr423 = 0;
						if (num767 == 2)
						{
							*(int*)ptr422 = 0;
						}
						num770 = 1;
					}
				}
				goto IL_ff38;
			}
			int num950 = num;
			int num951 = 0;
			int num952 = 2;
			int num953 = 2;
			int num954 = 1;
			void* ptr523 = null;
			if ((uint)inputSize > 2113929216u)
			{
				num955 = 0;
			}
			else
			{
				if (inputSize != 0)
				{
					int num956 = num951;
					int num957 = num952;
					int num958 = num953;
					int num959 = num954;
					int num960 = maxOutputSize;
					void* ptr524 = ptr523;
					int num961 = inputSize;
					void* ptr525 = dest;
					void* ptr526 = source;
					void* ptr527 = LZ4_stream;
					int num962 = num950;
					int num963 = num956;
					int num964 = num957;
					int num965 = num958;
					int num966 = num959;
					int num967 = num960;
					void* ptr528 = ptr524;
					int num968 = num961;
					void* ptr529 = ptr525;
					void* ptr530 = ptr526;
					void* ptr531 = ptr527;
					void* ptr532 = ptr530;
					int currentOffset6 = ((LZ4_stream_t_internal*)ptr531)->currentOffset;
					void* ptr533 = (byte*)ptr530 + (0L - (long)(uint)currentOffset6);
					void* dictCtx6 = ((LZ4_stream_t_internal*)ptr531)->dictCtx;
					void* ptr534 = ((num964 != 3) ? ((LZ4_stream_t_internal*)ptr531)->dictionary : ((LZ4_stream_t_internal*)dictCtx6)->dictionary);
					int num969 = ((num964 != 3) ? ((LZ4_stream_t_internal*)ptr531)->dictSize : ((LZ4_stream_t_internal*)dictCtx6)->dictSize);
					int num970 = ((num964 == 3) ? (currentOffset6 - ((LZ4_stream_t_internal*)dictCtx6)->currentOffset) : 0);
					int num971 = ((num964 != 2) ? ((num964 == 3) ? 1 : 0) : (-1));
					int num972 = currentOffset6 - num969;
					void* ptr535 = ((ptr534 == null) ? ptr534 : ((byte*)ptr534 + (uint)num969));
					void* ptr536 = ptr530;
					void* ptr537 = (byte*)ptr532 + num968;
					void* ptr538 = (byte*)ptr537 + -12 + 1;
					void* ptr539 = (byte*)ptr537 + -5;
					void* ptr540 = ((ptr534 != null) ? ((num964 != 3) ? ((byte*)ptr534 + (uint)num969 + (0L - (long)(uint)currentOffset6)) : ((byte*)ptr534 + (uint)num969 + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx6)->currentOffset))) : null);
					void* ptr541 = ptr529;
					void* ptr542 = (byte*)ptr541 + num967;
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
						void* ptr543 = (byte*)ptr530 + (0L - (long)(uint)((num964 == 1) ? num969 : 0));
						if (num964 == 3)
						{
							((LZ4_stream_t_internal*)ptr531)->dictCtx = null;
							((LZ4_stream_t_internal*)ptr531)->dictSize = num968;
						}
						else
						{
							((LZ4_stream_t_internal*)ptr531)->dictSize += num968;
						}
						((LZ4_stream_t_internal*)ptr531)->currentOffset += num968;
						((LZ4_stream_t_internal*)ptr531)->tableType = num965;
						if (num968 >= 13)
						{
							void* ptr544 = ptr532;
							int num975 = num965;
							void* memPtr51 = ptr544;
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
								*(void**)((byte*)ptr531 + (nint)(uint)num984 * (nint)sizeof(void*)) = ptr532;
							}
							else
							{
								void* ptr545 = ptr531;
								int num985 = num984;
								int num986 = currentOffset6;
								int num987 = num965;
								void* ptr546 = ptr545;
								int num988 = num985;
								int num989 = num986;
								switch (num987)
								{
								case 2:
									((int*)ptr546)[(uint)num988] = num989;
									break;
								case 3:
									((short*)ptr546)[(uint)num988] = (short)num989;
									break;
								}
							}
							ptr532 = (byte*)ptr532 + 1;
							void* ptr547 = ptr532;
							int num990 = num965;
							void* memPtr52 = ptr547;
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
								void* ptr549;
								if (num965 == 1)
								{
									void* ptr548 = ptr532;
									int num1000 = 1;
									int num1001 = num962 << 6;
									while (true)
									{
										int num1002 = num999;
										ptr532 = ptr548;
										ptr548 = (byte*)ptr548 + num1000;
										num1000 = checked(num1001++) >> 6;
										if (ptr548 > ptr538)
										{
											break;
										}
										ptr549 = LZ4_getPositionOnHash.Invoke(num1002, ptr531, num965);
										void* ptr550 = ptr548;
										int num1003 = num965;
										void* memPtr53 = ptr550;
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
										*(void**)((byte*)ptr531 + (nint)(uint)num1002 * (nint)sizeof(void*)) = ptr532;
										if (((byte*)ptr549 + 65535 >= ptr532) ? (LZ4_read32.Invoke(ptr549) != LZ4_read32.Invoke(ptr532)) : true)
										{
											continue;
										}
										goto IL_10e14;
									}
									break;
								}
								void* ptr551 = ptr532;
								int num1012 = 1;
								int num1013 = num962 << 6;
								int num1015;
								int num1019;
								while (true)
								{
									int num1014 = num999;
									num1015 = (int)((long)ptr551 - (long)ptr533);
									void* ptr552 = ptr531;
									int num1016 = num1014;
									int num1017 = num965;
									void* ptr553 = ptr552;
									int num1018 = num1016;
									num1019 = num1017 switch
									{
										2 => ((int*)ptr553)[(uint)num1018], 
										3 => (ushort)((short*)ptr553)[(uint)num1018], 
										_ => 0, 
									};
									ptr532 = ptr551;
									ptr551 = (byte*)ptr551 + num1012;
									num1012 = checked(num1013++) >> 6;
									if (ptr551 > ptr538)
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
											void* ptr554 = dictCtx6;
											int num1022 = num1020;
											num1019 = num1021 switch
											{
												2 => ((int*)ptr554)[(uint)num1022], 
												3 => (ushort)((short*)ptr554)[(uint)num1022], 
												_ => 0, 
											};
											ptr549 = (byte*)ptr540 + (uint)num1019;
											num1019 += num970;
											ptr543 = ptr534;
										}
										else
										{
											ptr549 = (byte*)ptr533 + (uint)num1019;
											ptr543 = ptr530;
										}
										break;
									case 2:
										if ((uint)num1019 < (uint)currentOffset6)
										{
											ptr549 = (byte*)ptr540 + (uint)num1019;
											ptr543 = ptr534;
										}
										else
										{
											ptr549 = (byte*)ptr533 + (uint)num1019;
											ptr543 = ptr530;
										}
										break;
									default:
										ptr549 = (byte*)ptr533 + (uint)num1019;
										break;
									}
									void* ptr555 = ptr551;
									int num1023 = num965;
									void* memPtr54 = ptr555;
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
									void* ptr556 = ptr531;
									int num1032 = num1014;
									int num1033 = num1015;
									int num1034 = num965;
									void* ptr557 = ptr556;
									int num1035 = num1032;
									int num1036 = num1033;
									switch (num1034)
									{
									case 2:
										((int*)ptr557)[(uint)num1035] = num1036;
										break;
									case 3:
										((short*)ptr557)[(uint)num1035] = (short)num1036;
										break;
									}
									if ((num963 == 1 && (uint)num1019 < (uint)num972) || (num965 != 3 && (uint)(num1019 + 65535) < (uint)num1015) || LZ4_read32.Invoke(ptr549) != LZ4_read32.Invoke(ptr532))
									{
										continue;
									}
									goto IL_10dee;
								}
								break;
								IL_10e14:
								void* ptr558 = ptr532;
								if (ptr549 > ptr543 && (byte)((sbyte*)ptr532)[-1] == (byte)((sbyte*)ptr549)[-1])
								{
									do
									{
										ptr532 = (byte*)ptr532 + -1;
										ptr549 = (byte*)ptr549 + -1;
									}
									while (ptr532 > ptr536 && ptr549 > ptr543 && (byte)((sbyte*)ptr532)[-1] == (byte)((sbyte*)ptr549)[-1]);
								}
								int num1037 = (int)((long)ptr532 - (long)ptr536);
								void* ptr559 = ptr541;
								ptr541 = (byte*)ptr559 + 1;
								void* ptr560 = ptr559;
								if (num966 == 1 && (byte*)ptr541 + (uint)num1037 + 8 + (uint)num1037 / 255u > ptr542)
								{
									goto IL_10f2e;
								}
								if (num966 == 2 && (byte*)ptr541 + (uint)(num1037 + 240) / 255u + (uint)num1037 + 2 + 1 + 12 + -4 > ptr542)
								{
									ptr541 = (byte*)ptr541 + -1;
									break;
								}
								if ((uint)num1037 >= 15u)
								{
									int num1038 = num1037 - 15;
									*(sbyte*)ptr560 = -16;
									while ((uint)num1038 >= 255u)
									{
										void* ptr561 = ptr541;
										ptr541 = (byte*)ptr561 + 1;
										*(sbyte*)ptr561 = -1;
										num1038 -= 255;
									}
									sbyte b21 = (sbyte)num1038;
									void* ptr562 = ptr541;
									ptr541 = (byte*)ptr562 + 1;
									*(sbyte*)ptr562 = b21;
								}
								else
								{
									*(sbyte*)ptr560 = (sbyte)(num1037 << 4);
								}
								byte* num1039 = (byte*)ptr541 + (uint)num1037;
								void* ptr563 = ptr536;
								void* ptr564 = ptr541;
								void* ptr565 = num1039;
								void* ptr566 = ptr563;
								void* ptr567 = ptr564;
								void* ptr568 = ptr566;
								void* ptr569 = ptr565;
								do
								{
									llvm_memcpy_p0_p0_i64.Invoke(ptr567, ptr568, 8L, isVolatile: false);
									ptr567 = (byte*)ptr567 + 8;
									ptr568 = (byte*)ptr568 + 8;
								}
								while (ptr567 < ptr569);
								ptr541 = (byte*)ptr541 + (uint)num1037;
								while (true)
								{
									if (num966 == 2 && (byte*)ptr541 + 2 + 1 + 12 + -4 > ptr542)
									{
										ptr541 = ptr560;
										goto end_IL_10702;
									}
									if (num971 != 0)
									{
										LZ4_writeLE16.Invoke(ptr541, (short)num973);
										ptr541 = (byte*)ptr541 + 2;
									}
									else
									{
										LZ4_writeLE16.Invoke(ptr541, (short)((long)ptr532 - (long)ptr549));
										ptr541 = (byte*)ptr541 + 2;
									}
									void* ptr570;
									int num1041;
									if ((num964 == 2 || num964 == 3) && ptr543 == ptr534)
									{
										ptr570 = (byte*)ptr532 + ((long)ptr535 - (long)ptr549);
										if (ptr570 > ptr539)
										{
											ptr570 = ptr539;
										}
										void* intPtr6 = ptr570;
										sbyte* ptr571 = (sbyte*)ptr549 + 4;
										sbyte* ptr572 = (sbyte*)ptr532 + 4;
										void* ptr573 = intPtr6;
										void* ptr574 = ptr571;
										void* ptr575 = ptr572;
										void* ptr576 = ptr575;
										if (ptr575 < (byte*)ptr573 + -7)
										{
											long num1040 = LZ4_read_ARCH.Invoke(ptr574) ^ LZ4_read_ARCH.Invoke(ptr575);
											if (num1040 != 0L)
											{
												num1041 = LZ4_NbCommonBytes.Invoke(num1040);
												goto IL_113fa;
											}
											ptr575 = (byte*)ptr575 + 8;
											ptr574 = (byte*)ptr574 + 8;
										}
										while (true)
										{
											if (ptr575 < (byte*)ptr573 + -7)
											{
												long num1042 = LZ4_read_ARCH.Invoke(ptr574) ^ LZ4_read_ARCH.Invoke(ptr575);
												if (num1042 == 0L)
												{
													ptr575 = (byte*)ptr575 + 8;
													ptr574 = (byte*)ptr574 + 8;
													continue;
												}
												num1041 = (int)((long)((byte*)ptr575 + (uint)LZ4_NbCommonBytes.Invoke(num1042)) - (long)ptr576);
												break;
											}
											if (ptr575 < (byte*)ptr573 + -3 && LZ4_read32.Invoke(ptr574) == LZ4_read32.Invoke(ptr575))
											{
												ptr575 = (byte*)ptr575 + 4;
												ptr574 = (byte*)ptr574 + 4;
											}
											if (ptr575 < (byte*)ptr573 + -1 && (ushort)LZ4_read16.Invoke(ptr574) == (ushort)LZ4_read16.Invoke(ptr575))
											{
												ptr575 = (byte*)ptr575 + 2;
												ptr574 = (byte*)ptr574 + 2;
											}
											if (ptr575 < ptr573 && (byte)(*(sbyte*)ptr574) == (byte)(*(sbyte*)ptr575))
											{
												ptr575 = (byte*)ptr575 + 1;
											}
											num1041 = (int)((long)ptr575 - (long)ptr576);
											break;
										}
										goto IL_113fa;
									}
									sbyte* ptr577 = (sbyte*)ptr549 + 4;
									sbyte* ptr578 = (sbyte*)ptr532 + 4;
									void* ptr579 = ptr539;
									void* ptr580 = ptr577;
									void* ptr581 = ptr578;
									void* ptr582 = ptr581;
									int num1044;
									if (ptr581 < (byte*)ptr579 + -7)
									{
										long num1043 = LZ4_read_ARCH.Invoke(ptr580) ^ LZ4_read_ARCH.Invoke(ptr581);
										if (num1043 != 0L)
										{
											num1044 = LZ4_NbCommonBytes.Invoke(num1043);
											goto IL_118c5;
										}
										ptr581 = (byte*)ptr581 + 8;
										ptr580 = (byte*)ptr580 + 8;
									}
									while (true)
									{
										if (ptr581 < (byte*)ptr579 + -7)
										{
											long num1045 = LZ4_read_ARCH.Invoke(ptr580) ^ LZ4_read_ARCH.Invoke(ptr581);
											if (num1045 == 0L)
											{
												ptr581 = (byte*)ptr581 + 8;
												ptr580 = (byte*)ptr580 + 8;
												continue;
											}
											num1044 = (int)((long)((byte*)ptr581 + (uint)LZ4_NbCommonBytes.Invoke(num1045)) - (long)ptr582);
											break;
										}
										if (ptr581 < (byte*)ptr579 + -3 && LZ4_read32.Invoke(ptr580) == LZ4_read32.Invoke(ptr581))
										{
											ptr581 = (byte*)ptr581 + 4;
											ptr580 = (byte*)ptr580 + 4;
										}
										if (ptr581 < (byte*)ptr579 + -1 && (ushort)LZ4_read16.Invoke(ptr580) == (ushort)LZ4_read16.Invoke(ptr581))
										{
											ptr581 = (byte*)ptr581 + 2;
											ptr580 = (byte*)ptr580 + 2;
										}
										if (ptr581 < ptr579 && (byte)(*(sbyte*)ptr580) == (byte)(*(sbyte*)ptr581))
										{
											ptr581 = (byte*)ptr581 + 1;
										}
										num1044 = (int)((long)ptr581 - (long)ptr582);
										break;
									}
									goto IL_118c5;
									IL_118c5:
									int num1046 = num1044;
									ptr532 = (byte*)ptr532 + ((long)(uint)num1046 + 4L);
									goto IL_118f1;
									IL_113fa:
									num1046 = num1041;
									ptr532 = (byte*)ptr532 + ((long)(uint)num1046 + 4L);
									if (ptr532 != ptr570)
									{
										goto IL_118f1;
									}
									void* ptr583 = ptr530;
									void* ptr584 = ptr570;
									void* ptr585 = ptr539;
									void* ptr586 = ptr583;
									void* ptr587 = ptr584;
									void* ptr588 = ptr587;
									int num1048;
									if (ptr587 < (byte*)ptr585 + -7)
									{
										long num1047 = LZ4_read_ARCH.Invoke(ptr586) ^ LZ4_read_ARCH.Invoke(ptr587);
										if (num1047 != 0L)
										{
											num1048 = LZ4_NbCommonBytes.Invoke(num1047);
											goto IL_11658;
										}
										ptr587 = (byte*)ptr587 + 8;
										ptr586 = (byte*)ptr586 + 8;
									}
									while (true)
									{
										if (ptr587 < (byte*)ptr585 + -7)
										{
											long num1049 = LZ4_read_ARCH.Invoke(ptr586) ^ LZ4_read_ARCH.Invoke(ptr587);
											if (num1049 == 0L)
											{
												ptr587 = (byte*)ptr587 + 8;
												ptr586 = (byte*)ptr586 + 8;
												continue;
											}
											num1048 = (int)((long)((byte*)ptr587 + (uint)LZ4_NbCommonBytes.Invoke(num1049)) - (long)ptr588);
											break;
										}
										if (ptr587 < (byte*)ptr585 + -3 && LZ4_read32.Invoke(ptr586) == LZ4_read32.Invoke(ptr587))
										{
											ptr587 = (byte*)ptr587 + 4;
											ptr586 = (byte*)ptr586 + 4;
										}
										if (ptr587 < (byte*)ptr585 + -1 && (ushort)LZ4_read16.Invoke(ptr586) == (ushort)LZ4_read16.Invoke(ptr587))
										{
											ptr587 = (byte*)ptr587 + 2;
											ptr586 = (byte*)ptr586 + 2;
										}
										if (ptr587 < ptr585 && (byte)(*(sbyte*)ptr586) == (byte)(*(sbyte*)ptr587))
										{
											ptr587 = (byte*)ptr587 + 1;
										}
										num1048 = (int)((long)ptr587 - (long)ptr588);
										break;
									}
									goto IL_11658;
									IL_11658:
									int num1050 = num1048;
									num1046 += num1050;
									ptr532 = (byte*)ptr532 + (uint)num1050;
									goto IL_118f1;
									IL_118f1:
									if (num966 != 0 && (byte*)ptr541 + 6 + (uint)(num1046 + 240) / 255u > ptr542)
									{
										if (num966 != 2)
										{
											break;
										}
										int num1051 = 14 + ((int)((long)ptr542 - (long)ptr541) - 1 - 5) * 255;
										ptr532 = (byte*)ptr532 + (0L - (long)(uint)(num1046 - num1051));
										num1046 = num1051;
										if (ptr532 <= ptr558)
										{
											for (void* ptr589 = ptr532; ptr589 <= ptr558; ptr589 = (byte*)ptr589 + 1)
											{
												void* ptr590 = ptr589;
												int num1052 = num965;
												void* memPtr55 = ptr590;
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
												void* ptr591 = ptr531;
												int num1062 = num1061;
												int num1063 = num965;
												void* ptr592 = ptr591;
												int num1064 = num1062;
												switch (num1063)
												{
												case 1:
													*(IntPtr*)((byte*)ptr592 + (nint)(uint)num1064 * (nint)sizeof(void*)) = (nint)0;
													break;
												case 2:
													((int*)ptr592)[(uint)num1064] = 0;
													break;
												case 3:
													((short*)ptr592)[(uint)num1064] = 0;
													break;
												}
											}
										}
									}
									if ((uint)num1046 >= 15u)
									{
										void* ptr593 = ptr560;
										*(sbyte*)ptr593 = (sbyte)((byte)(*(sbyte*)ptr593) + 15);
										num1046 -= 15;
										LZ4_write32.Invoke(ptr541, -1);
										while ((uint)num1046 >= 1020u)
										{
											ptr541 = (byte*)ptr541 + 4;
											LZ4_write32.Invoke(ptr541, -1);
											num1046 -= 1020;
										}
										ptr541 = (byte*)ptr541 + (uint)num1046 / 255u;
										sbyte b22 = (sbyte)((uint)num1046 % 255u);
										void* ptr594 = ptr541;
										ptr541 = (byte*)ptr594 + 1;
										*(sbyte*)ptr594 = b22;
									}
									else
									{
										int num1065 = (byte)(sbyte)num1046;
										void* ptr595 = ptr560;
										*(sbyte*)ptr595 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr595)) + num1065);
									}
									ptr536 = ptr532;
									if (ptr532 >= ptr538)
									{
										goto end_IL_10702;
									}
									sbyte* ptr596 = (sbyte*)ptr532 + -2;
									int num1066 = num965;
									void* memPtr56 = ptr596;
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
										*(byte**)((byte*)ptr531 + (nint)(uint)num1075 * (nint)sizeof(void*)) = (byte*)ptr532 + -2;
									}
									else
									{
										int num1076 = (int)((long)((byte*)ptr532 + -2) - (long)ptr533);
										void* ptr597 = ptr531;
										int num1077 = num1075;
										int num1078 = num1076;
										int num1079 = num965;
										void* ptr598 = ptr597;
										int num1080 = num1077;
										int num1081 = num1078;
										switch (num1079)
										{
										case 2:
											((int*)ptr598)[(uint)num1080] = num1081;
											break;
										case 3:
											((short*)ptr598)[(uint)num1080] = (short)num1081;
											break;
										}
									}
									if (num965 == 1)
									{
										void* ptr599 = ptr531;
										void* ptr600 = ptr532;
										int num1082 = num965;
										void* tableBase6 = ptr599;
										void* ptr601 = ptr600;
										void* ptr602 = ptr601;
										int num1083 = num1082;
										void* memPtr57 = ptr602;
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
										ptr549 = LZ4_getPositionOnHash.Invoke(h6, tableBase6, num1082);
										void* ptr603 = ptr531;
										void* ptr604 = ptr532;
										int num1091 = num965;
										void* ptr605 = ptr603;
										void* ptr606 = ptr604;
										void* ptr607 = ptr606;
										int num1092 = num1091;
										void* memPtr58 = ptr607;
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
										*(void**)((byte*)ptr605 + (nint)(uint)num1097 * (nint)sizeof(void*)) = ptr606;
										if ((byte*)ptr549 + 65535 >= ptr532 && LZ4_read32.Invoke(ptr549) == LZ4_read32.Invoke(ptr532))
										{
											void* ptr608 = ptr541;
											ptr541 = (byte*)ptr608 + 1;
											ptr560 = ptr608;
											*(sbyte*)ptr560 = 0;
											continue;
										}
									}
									else
									{
										void* ptr609 = ptr532;
										int num1101 = num965;
										void* memPtr59 = ptr609;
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
										int num1111 = (int)((long)ptr532 - (long)ptr533);
										void* ptr610 = ptr531;
										int num1112 = num1110;
										int num1113 = num965;
										void* ptr611 = ptr610;
										int num1114 = num1112;
										int num1115 = num1113 switch
										{
											2 => ((int*)ptr611)[(uint)num1114], 
											3 => (ushort)((short*)ptr611)[(uint)num1114], 
											_ => 0, 
										};
										switch (num964)
										{
										case 3:
											if ((uint)num1115 < (uint)currentOffset6)
											{
												int num1116 = num1110;
												int num1117 = 2;
												void* ptr612 = dictCtx6;
												int num1118 = num1116;
												num1115 = num1117 switch
												{
													2 => ((int*)ptr612)[(uint)num1118], 
													3 => (ushort)((short*)ptr612)[(uint)num1118], 
													_ => 0, 
												};
												ptr549 = (byte*)ptr540 + (uint)num1115;
												ptr543 = ptr534;
												num1115 += num970;
											}
											else
											{
												ptr549 = (byte*)ptr533 + (uint)num1115;
												ptr543 = ptr530;
											}
											break;
										case 2:
											if ((uint)num1115 < (uint)currentOffset6)
											{
												ptr549 = (byte*)ptr540 + (uint)num1115;
												ptr543 = ptr534;
											}
											else
											{
												ptr549 = (byte*)ptr533 + (uint)num1115;
												ptr543 = ptr530;
											}
											break;
										default:
											ptr549 = (byte*)ptr533 + (uint)num1115;
											break;
										}
										void* ptr613 = ptr531;
										int num1119 = num1110;
										int num1120 = num1111;
										int num1121 = num965;
										void* ptr614 = ptr613;
										int num1122 = num1119;
										int num1123 = num1120;
										switch (num1121)
										{
										case 2:
											((int*)ptr614)[(uint)num1122] = num1123;
											break;
										case 3:
											((short*)ptr614)[(uint)num1122] = (short)num1123;
											break;
										}
										if ((num963 != 1 || (uint)num1115 >= (uint)num972) && (num965 == 3 || (uint)(num1115 + 65535) >= (uint)num1111) && LZ4_read32.Invoke(ptr549) == LZ4_read32.Invoke(ptr532))
										{
											void* ptr615 = ptr541;
											ptr541 = (byte*)ptr615 + 1;
											ptr560 = ptr615;
											*(sbyte*)ptr560 = 0;
											if (num971 != 0)
											{
												num973 = num1111 - num1115;
											}
											continue;
										}
									}
									goto IL_12718;
								}
								goto IL_11bbb;
								IL_12718:
								sbyte* ptr616 = (sbyte*)ptr532 + 1;
								ptr532 = ptr616;
								int num1124 = num965;
								void* memPtr60 = ptr616;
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
								IL_10dee:
								if (num971 != 0)
								{
									num973 = num1015 - num1019;
								}
								goto IL_10e14;
								continue;
								end_IL_10702:
								break;
							}
						}
						long num1133 = (long)ptr537 - (long)ptr536;
						if (num966 != 0 && (byte*)ptr541 + num1133 + 1 + (ulong)(num1133 + 255L - 15L) / 255uL > ptr542)
						{
							if (num966 != 2)
							{
								num974 = 0;
								goto IL_12a7b;
							}
							num1133 = (long)ptr542 - (long)ptr541 - 1L;
							num1133 -= (long)((ulong)(num1133 + 256L - 15L) / 256uL);
						}
						if ((ulong)num1133 >= 15uL)
						{
							long num1134 = num1133 - 15L;
							void* ptr617 = ptr541;
							ptr541 = (byte*)ptr617 + 1;
							*(sbyte*)ptr617 = -16;
							while ((ulong)num1134 >= 255uL)
							{
								void* ptr618 = ptr541;
								ptr541 = (byte*)ptr618 + 1;
								*(sbyte*)ptr618 = -1;
								num1134 -= 255L;
							}
							sbyte b23 = (sbyte)num1134;
							void* ptr619 = ptr541;
							ptr541 = (byte*)ptr619 + 1;
							*(sbyte*)ptr619 = b23;
						}
						else
						{
							sbyte b24 = (sbyte)(num1133 << 4);
							void* ptr620 = ptr541;
							ptr541 = (byte*)ptr620 + 1;
							*(sbyte*)ptr620 = b24;
						}
						llvm_memcpy_p0_p0_i64.Invoke(ptr541, ptr536, num1133, isVolatile: false);
						ptr532 = (byte*)ptr536 + num1133;
						ptr541 = (byte*)ptr541 + num1133;
						if (num966 == 2)
						{
							*(int*)ptr528 = (int)((long)ptr532 - (long)ptr530);
						}
						num974 = (int)((long)ptr541 - (long)ptr529);
					}
					goto IL_12a7b;
				}
				if (num954 != 0 && maxOutputSize <= 0)
				{
					num955 = 0;
				}
				else
				{
					*(sbyte*)dest = 0;
					if (num954 == 2)
					{
						*(int*)ptr523 = 0;
					}
					num955 = 1;
				}
			}
			goto IL_12a85;
		}
		IL_ff2e:
		num770 = num789;
		goto IL_ff38;
		IL_d3ac:
		int result3 = num580;
		goto IL_12a91;
		IL_4085:
		num30 = 0;
		goto IL_4f87;
		IL_d3a2:
		num580 = num599;
		goto IL_d3ac;
		IL_12a85:
		result3 = num955;
		goto IL_12a91;
		IL_8c34:
		num409 = 0;
		goto IL_a7dc;
		IL_a7dc:
		num390 = num409;
		goto IL_a7e6;
		IL_6c8d:
		num219 = 0;
		goto IL_7b8f;
		IL_12a7b:
		num955 = num974;
		goto IL_12a85;
		IL_f06e:
		num789 = 0;
		goto IL_ff2e;
		IL_ff38:
		result3 = num770;
		goto IL_12a91;
		IL_33df:
		num30 = 0;
		goto IL_4f87;
		IL_b826:
		num599 = 0;
		goto IL_d3a2;
		IL_5fe7:
		num219 = 0;
		goto IL_7b8f;
		IL_98da:
		num409 = 0;
		goto IL_a7dc;
		IL_10f2e:
		num974 = 0;
		goto IL_12a7b;
		IL_7b99:
		return result2;
		IL_12a91:
		unchecked
		{
			((LZ4_stream_t_internal*)LZ4_stream)->dictionary = source;
			((LZ4_stream_t_internal*)LZ4_stream)->dictSize = inputSize;
			return result3;
		}
		IL_a7e6:
		result3 = num390;
		goto IL_12a91;
		IL_c4b6:
		num599 = 0;
		goto IL_d3a2;
		IL_e3de:
		num789 = 0;
		goto IL_ff2e;
		IL_7b8f:
		result2 = num219;
		goto IL_7b99;
		IL_4f91:
		return result;
		IL_4f87:
		result = num30;
		goto IL_4f91;
		IL_11bbb:
		num974 = 0;
		goto IL_12a7b;
	}
}
