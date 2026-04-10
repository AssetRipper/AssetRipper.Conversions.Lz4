using System;
using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_continue
{
	public unsafe static int Invoke(void* LZ4_streamDecode, void* source, void* dest, int compressedSize, int maxOutputSize)
	{
		InlineArray8_SByte inlineArray8_SByte = default(InlineArray8_SByte);
		void* ptr = null;
		int num;
		long num10;
		void* ptr12;
		int num11;
		int num12;
		void* ptr13;
		void* ptr14;
		int num15;
		void* ptr15;
		void* ptr17;
		void* ptr18;
		int num16;
		void* ptr19;
		void* ptr20;
		int num17;
		long num28;
		long num18;
		void* ptr31;
		void* ptr16;
		unchecked
		{
			if (((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize == 0L)
			{
				num = LZ4_decompress_safe.Invoke(source, dest, compressedSize, maxOutputSize);
				if (num <= 0)
				{
					return num;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize = num;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd = (byte*)dest + num;
			}
			else
			{
				if (((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd == dest)
				{
					if ((ulong)((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize >= 65535uL)
					{
						num = LZ4_decompress_safe_withPrefix64k.Invoke(source, dest, compressedSize, maxOutputSize);
					}
					else
					{
						if (((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize != 0L)
						{
							long extDictSize = ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize;
							void* externalDict = ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict;
							long prefixSize = ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize;
							int num2 = maxOutputSize;
							int num3 = compressedSize;
							void* ptr2 = dest;
							void* ptr3 = source;
							long num4 = extDictSize;
							void* ptr4 = externalDict;
							long num5 = prefixSize;
							int num6 = num2;
							int num7 = num3;
							void* ptr5 = ptr2;
							void* ptr6 = ptr3;
							void* ptr7 = ptr4;
							sbyte* ptr8 = (sbyte*)ptr5 + -num5;
							int num8 = num6;
							int num9 = num7;
							void* ptr9 = ptr5;
							void* ptr10 = ptr6;
							num10 = num4;
							void* ptr11 = ptr7;
							ptr12 = ptr8;
							num11 = 2;
							num12 = 0;
							int num13 = num8;
							int num14 = num9;
							ptr13 = ptr9;
							ptr14 = ptr10;
							if (ptr14 == null || num13 < 0)
							{
								num15 = -1;
							}
							else
							{
								ptr = ptr14;
								ptr15 = (byte*)ptr + num14;
								ptr16 = ptr13;
								ptr17 = (byte*)ptr16 + num13;
								ptr18 = ((ptr11 != null) ? ((byte*)ptr11 + num10) : null);
								num16 = (((ulong)num10 < 65536uL) ? 1 : 0);
								ptr19 = (byte*)ptr15 + -14 + -2;
								ptr20 = (byte*)ptr17 + -14 + -18;
								if (num13 == 0)
								{
									num15 = ((num12 == 0) ? InstructionHelper.Select(num14 == 1 && (byte)(*(sbyte*)ptr) == 0, 0, -1) : 0);
								}
								else
								{
									if (num14 != 0)
									{
										if ((long)ptr17 - (long)ptr16 < 64L)
										{
											goto IL_0de5;
										}
										while (true)
										{
											void* ptr21 = ptr;
											ptr = (byte*)ptr21 + 1;
											num17 = (byte)(*(sbyte*)ptr21);
											num18 = (uint)(num17 >>> 4);
											if (num18 == 15L)
											{
												byte* num19 = (byte*)ptr15 + -15;
												int num20 = 1;
												void* ptr22 = num19;
												void* ptr23 = &ptr;
												long num21 = 0L;
												long num22;
												if (num20 != 0 && (nuint)(nint)(*(IntPtr*)ptr23) >= (nuint)ptr22)
												{
													num22 = -1L;
												}
												else
												{
													long num23 = (byte)(*(*(sbyte**)ptr23));
													*(IntPtr*)ptr23 += (nint)1;
													num21 += num23;
													if ((nuint)(nint)(*(IntPtr*)ptr23) > (nuint)ptr22)
													{
														num22 = -1L;
													}
													else if (num23 != 255L)
													{
														num22 = num21;
													}
													else
													{
														while (true)
														{
															num23 = (byte)(*(*(sbyte**)ptr23));
															*(IntPtr*)ptr23 += (nint)1;
															num21 += num23;
															if ((nuint)(nint)(*(IntPtr*)ptr23) > (nuint)ptr22)
															{
																num22 = -1L;
																break;
															}
															if (num23 != 255L)
															{
																num22 = num21;
																break;
															}
														}
													}
												}
												long num24 = num22;
												if (num24 != -1L)
												{
													num18 += num24;
													if ((ulong)((long)ptr16 + num18) >= (ulong)ptr16 && (ulong)((long)ptr + num18) >= (ulong)ptr)
													{
														if ((byte*)ptr16 + num18 > (byte*)ptr17 + -32 || (byte*)ptr + num18 > (byte*)ptr15 + -32)
														{
															break;
														}
														byte* num25 = (byte*)ptr16 + num18;
														void* ptr24 = ptr;
														void* ptr25 = ptr16;
														void* ptr26 = num25;
														void* ptr27 = ptr24;
														void* ptr28 = ptr25;
														void* ptr29 = ptr27;
														void* ptr30 = ptr26;
														do
														{
															llvm_memcpy_p0_p0_i64.Invoke(ptr28, ptr29, 16L, isVolatile: false);
															llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr28 + 16, (byte*)ptr29 + 16, 16L, isVolatile: false);
															ptr28 = (byte*)ptr28 + 32;
															ptr29 = (byte*)ptr29 + 32;
														}
														while (ptr28 < ptr30);
														ptr = (byte*)ptr + num18;
														ptr16 = (byte*)ptr16 + num18;
														goto IL_06e0;
													}
												}
												goto IL_193e;
											}
											if (ptr > (byte*)ptr15 + -17)
											{
												break;
											}
											llvm_memcpy_p0_p0_i64.Invoke(ptr16, ptr, 16L, isVolatile: false);
											ptr = (byte*)ptr + num18;
											ptr16 = (byte*)ptr16 + num18;
											goto IL_06e0;
											IL_094c:
											if (num16 != 0 && (byte*)ptr31 + num10 < ptr12)
											{
												goto IL_193e;
											}
											if (num11 == 2 && ptr31 < ptr12)
											{
												if ((byte*)ptr16 + num18 > (byte*)ptr17 + -5)
												{
													if (num12 == 0)
													{
														goto IL_193e;
													}
													num18 = (((ulong)num18 >= (ulong)((long)ptr17 - (long)ptr16)) ? ((long)ptr17 - (long)ptr16) : num18);
												}
												if ((ulong)num18 <= (ulong)((long)ptr12 - (long)ptr31))
												{
													llvm_memmove_p0_p0_i64.Invoke(ptr16, (byte*)ptr18 + -((long)ptr12 - (long)ptr31), num18, isVolatile: false);
													ptr16 = (byte*)ptr16 + num18;
													continue;
												}
												long num26 = (long)ptr12 - (long)ptr31;
												long num27 = num18 - num26;
												llvm_memcpy_p0_p0_i64.Invoke(ptr16, (byte*)ptr18 + -num26, num26, isVolatile: false);
												ptr16 = (byte*)ptr16 + num26;
												if ((ulong)num27 > (ulong)((long)ptr16 - (long)ptr12))
												{
													void* ptr32 = (byte*)ptr16 + num27;
													void* ptr33 = ptr12;
													while (ptr16 < ptr32)
													{
														void* ptr34 = ptr33;
														ptr33 = (byte*)ptr34 + 1;
														sbyte b = *(sbyte*)ptr34;
														void* ptr35 = ptr16;
														ptr16 = (byte*)ptr35 + 1;
														*(sbyte*)ptr35 = b;
													}
												}
												else
												{
													llvm_memcpy_p0_p0_i64.Invoke(ptr16, ptr12, num27, isVolatile: false);
													ptr16 = (byte*)ptr16 + num27;
												}
												continue;
											}
											void* ptr36 = (byte*)ptr16 + num18;
											if ((ulong)num28 < 16uL)
											{
												long num29 = num28;
												void* ptr37 = ptr36;
												void* ptr38 = ptr31;
												void* ptr39 = ptr16;
												long num30 = num29;
												void* ptr40 = ptr37;
												void* ptr41 = ptr38;
												void* ptr42 = ptr39;
												long num31 = num30;
												if (num31 != 1L)
												{
													if (num31 != 2L)
													{
														if (num31 != 4L)
														{
															void* ptr43 = ptr40;
															void* ptr44 = ptr41;
															void* ptr45 = ptr42;
															long num32 = num30;
															void* ptr46 = ptr43;
															void* ptr47 = ptr44;
															void* ptr48 = ptr45;
															if ((ulong)num32 < 8uL)
															{
																LZ4_write32.Invoke(ptr48, 0);
																*(sbyte*)ptr48 = *(sbyte*)ptr47;
																((sbyte*)ptr48)[1] = ((sbyte*)ptr47)[1];
																((sbyte*)ptr48)[2] = ((sbyte*)ptr47)[2];
																((sbyte*)ptr48)[3] = ((sbyte*)ptr47)[3];
																ptr47 = (byte*)ptr47 + (uint)((int*)inc32table.Pointer)[num32];
																llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr48 + 4, ptr47, 4L, isVolatile: false);
																ptr47 = (byte*)ptr47 + -((int*)dec64table.Pointer)[num32];
																ptr48 = (byte*)ptr48 + 8;
															}
															else
															{
																llvm_memcpy_p0_p0_i64.Invoke(ptr48, ptr47, 8L, isVolatile: false);
																ptr48 = (byte*)ptr48 + 8;
																ptr47 = (byte*)ptr47 + 8;
															}
															void* ptr49 = ptr47;
															void* ptr50 = ptr48;
															void* ptr51 = ptr46;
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
															goto IL_0ddc;
														}
														llvm_memcpy_p0_p0_i64.Invoke(&inlineArray8_SByte, ptr41, 4L, isVolatile: false);
														llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 4)), ptr41, 4L, isVolatile: false);
													}
													else
													{
														llvm_memcpy_p0_p0_i64.Invoke(&inlineArray8_SByte, ptr41, 2L, isVolatile: false);
														llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 2)), ptr41, 2L, isVolatile: false);
														llvm_memcpy_p0_p0_i64.Invoke(Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref inlineArray8_SByte, 4)), &inlineArray8_SByte, 4L, isVolatile: false);
													}
												}
												else
												{
													llvm_memset_p0_i64.Invoke(&inlineArray8_SByte, *(sbyte*)ptr41, 8L, isVolatile: false);
												}
												llvm_memcpy_p0_p0_i64.Invoke(ptr42, &inlineArray8_SByte, 8L, isVolatile: false);
												for (ptr42 = (byte*)ptr42 + 8; ptr42 < ptr40; ptr42 = (byte*)ptr42 + 8)
												{
													llvm_memcpy_p0_p0_i64.Invoke(ptr42, &inlineArray8_SByte, 8L, isVolatile: false);
												}
											}
											else
											{
												void* intPtr = ptr36;
												void* ptr56 = ptr31;
												void* ptr57 = ptr16;
												void* ptr58 = intPtr;
												void* ptr59 = ptr56;
												void* ptr60 = ptr57;
												void* ptr61 = ptr59;
												void* ptr62 = ptr58;
												do
												{
													llvm_memcpy_p0_p0_i64.Invoke(ptr60, ptr61, 16L, isVolatile: false);
													llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr60 + 16, (byte*)ptr61 + 16, 16L, isVolatile: false);
													ptr60 = (byte*)ptr60 + 32;
													ptr61 = (byte*)ptr61 + 32;
												}
												while (ptr60 < ptr62);
											}
											goto IL_0ddc;
											IL_06e0:
											num28 = (ushort)LZ4_readLE16.Invoke(ptr);
											ptr = (byte*)ptr + 2;
											ptr31 = (byte*)ptr16 + -num28;
											num18 = (uint)(num17 & 0xF);
											if (num18 == 15L)
											{
												byte* num33 = (byte*)ptr15 + -5 + 1;
												int num34 = 0;
												void* ptr63 = num33;
												void* ptr64 = &ptr;
												long num35 = 0L;
												long num36;
												if (num34 != 0 && (nuint)(nint)(*(IntPtr*)ptr64) >= (nuint)ptr63)
												{
													num36 = -1L;
												}
												else
												{
													long num37 = (byte)(*(*(sbyte**)ptr64));
													*(IntPtr*)ptr64 += (nint)1;
													num35 += num37;
													if ((nuint)(nint)(*(IntPtr*)ptr64) > (nuint)ptr63)
													{
														num36 = -1L;
													}
													else if (num37 != 255L)
													{
														num36 = num35;
													}
													else
													{
														while (true)
														{
															num37 = (byte)(*(*(sbyte**)ptr64));
															*(IntPtr*)ptr64 += (nint)1;
															num35 += num37;
															if ((nuint)(nint)(*(IntPtr*)ptr64) > (nuint)ptr63)
															{
																num36 = -1L;
																break;
															}
															if (num37 != 255L)
															{
																num36 = num35;
																break;
															}
														}
													}
												}
												long num38 = num36;
												if (num38 != -1L)
												{
													num18 = num18 + num38 + 4L;
													if ((ulong)((long)ptr16 + num18) >= (ulong)ptr16)
													{
														if ((byte*)ptr16 + num18 < (byte*)ptr17 + -64)
														{
															goto IL_094c;
														}
														goto IL_13da;
													}
												}
												goto IL_193e;
											}
											num18 += 4L;
											if ((byte*)ptr16 + num18 >= (byte*)ptr17 + -64)
											{
												goto IL_13da;
											}
											if ((num11 != 1 && ptr31 < ptr12) || (ulong)num28 < 8uL)
											{
												goto IL_094c;
											}
											llvm_memcpy_p0_p0_i64.Invoke(ptr16, ptr31, 8L, isVolatile: false);
											llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr16 + 8, (byte*)ptr31 + 8, 8L, isVolatile: false);
											llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr16 + 16, (byte*)ptr31 + 16, 2L, isVolatile: false);
											ptr16 = (byte*)ptr16 + num18;
											continue;
											IL_0ddc:
											ptr16 = ptr36;
										}
										goto IL_10b6;
									}
									num15 = -1;
								}
							}
							goto IL_1966;
						}
						num = LZ4_decompress_safe_withSmallPrefix.Invoke(source, dest, compressedSize, maxOutputSize, ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize);
					}
					goto IL_196e;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize = ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict = (byte*)((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd + -((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize;
				num = LZ4_decompress_safe_forceExtDict.Invoke(dictSize: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize, source: source, dest: dest, compressedSize: compressedSize, maxOutputSize: maxOutputSize, dictStart: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict);
				if (num <= 0)
				{
					return num;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize = num;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd = (byte*)dest + num;
			}
			goto IL_1aad;
		}
		IL_10b6:
		unchecked
		{
			void* ptr36 = (byte*)ptr16 + num18;
			if (ptr36 > (byte*)ptr17 + -12 || (byte*)ptr + num18 > (byte*)ptr15 + -8)
			{
				if (num12 != 0)
				{
					if ((byte*)ptr + num18 > ptr15)
					{
						num18 = (long)ptr15 - (long)ptr;
						ptr36 = (byte*)ptr16 + num18;
					}
					if (ptr36 > ptr17)
					{
						ptr36 = ptr17;
						num18 = (long)ptr17 - (long)ptr16;
					}
				}
				else if ((byte*)ptr + num18 != ptr15 || ptr36 > ptr17)
				{
					goto IL_193e;
				}
				llvm_memmove_p0_p0_i64.Invoke(ptr16, ptr, num18, isVolatile: false);
				ptr = (byte*)ptr + num18;
				ptr16 = (byte*)ptr16 + num18;
				if (num12 == 0 || ptr36 == ptr17 || ptr >= (byte*)ptr15 + -2)
				{
					goto IL_192a;
				}
			}
			else
			{
				void* intPtr2 = ptr36;
				void* ptr65 = ptr;
				void* ptr66 = ptr16;
				void* ptr67 = intPtr2;
				void* ptr68 = ptr65;
				void* ptr69 = ptr66;
				void* ptr70 = ptr68;
				void* ptr71 = ptr67;
				do
				{
					llvm_memcpy_p0_p0_i64.Invoke(ptr69, ptr70, 8L, isVolatile: false);
					ptr69 = (byte*)ptr69 + 8;
					ptr70 = (byte*)ptr70 + 8;
				}
				while (ptr69 < ptr71);
				ptr = (byte*)ptr + num18;
				ptr16 = ptr36;
			}
			num28 = (ushort)LZ4_readLE16.Invoke(ptr);
			ptr = (byte*)ptr + 2;
			ptr31 = (byte*)ptr16 + -num28;
			num18 = (uint)(num17 & 0xF);
			goto IL_1237;
		}
		IL_1aad:
		return num;
		IL_1237:
		if (num18 != 15L)
		{
			goto IL_13ca;
		}
		unchecked
		{
			byte* num39 = (byte*)ptr15 + -5 + 1;
			int num40 = 0;
			void* ptr72 = num39;
			void* ptr73 = &ptr;
			long num41 = 0L;
			long num42;
			if (num40 != 0 && (nuint)(nint)(*(IntPtr*)ptr73) >= (nuint)ptr72)
			{
				num42 = -1L;
			}
			else
			{
				long num43 = (byte)(*(*(sbyte**)ptr73));
				*(IntPtr*)ptr73 += (nint)1;
				num41 += num43;
				if ((nuint)(nint)(*(IntPtr*)ptr73) > (nuint)ptr72)
				{
					num42 = -1L;
				}
				else if (num43 != 255L)
				{
					num42 = num41;
				}
				else
				{
					while (true)
					{
						num43 = (byte)(*(*(sbyte**)ptr73));
						*(IntPtr*)ptr73 += (nint)1;
						num41 += num43;
						if ((nuint)(nint)(*(IntPtr*)ptr73) > (nuint)ptr72)
						{
							num42 = -1L;
							break;
						}
						if (num43 != 255L)
						{
							num42 = num41;
							break;
						}
					}
				}
			}
			long num44 = num42;
			if (num44 != -1L)
			{
				num18 += num44;
				if ((ulong)((long)ptr16 + num18) >= (ulong)ptr16)
				{
					goto IL_13ca;
				}
			}
			goto IL_193e;
		}
		IL_0de5:
		unchecked
		{
			while (true)
			{
				void* ptr74 = ptr;
				ptr = (byte*)ptr74 + 1;
				num17 = (byte)(*(sbyte*)ptr74);
				num18 = (uint)(num17 >>> 4);
				if (num18 == 15L || !(ptr < ptr19 && ptr16 <= ptr20))
				{
					break;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr16, ptr, 16L, isVolatile: false);
				ptr16 = (byte*)ptr16 + num18;
				ptr = (byte*)ptr + num18;
				num18 = (uint)(num17 & 0xF);
				num28 = (ushort)LZ4_readLE16.Invoke(ptr);
				ptr = (byte*)ptr + 2;
				ptr31 = (byte*)ptr16 + -num28;
				if (num18 == 15L || (ulong)num28 < 8uL || (num11 != 1 && ptr31 < ptr12))
				{
					goto IL_1237;
				}
				llvm_memcpy_p0_p0_i64.Invoke(ptr16, ptr31, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr16 + 8, (byte*)ptr31 + 8, 8L, isVolatile: false);
				llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr16 + 16, (byte*)ptr31 + 16, 2L, isVolatile: false);
				ptr16 = (byte*)ptr16 + (num18 + 4L);
			}
			if (num18 != 15L)
			{
				goto IL_10b6;
			}
			byte* num45 = (byte*)ptr15 + -15;
			int num46 = 1;
			void* ptr75 = num45;
			void* ptr76 = &ptr;
			long num47 = 0L;
			long num48;
			if (num46 != 0 && (nuint)(nint)(*(IntPtr*)ptr76) >= (nuint)ptr75)
			{
				num48 = -1L;
			}
			else
			{
				long num49 = (byte)(*(*(sbyte**)ptr76));
				*(IntPtr*)ptr76 += (nint)1;
				num47 += num49;
				if ((nuint)(nint)(*(IntPtr*)ptr76) > (nuint)ptr75)
				{
					num48 = -1L;
				}
				else if (num49 != 255L)
				{
					num48 = num47;
				}
				else
				{
					while (true)
					{
						num49 = (byte)(*(*(sbyte**)ptr76));
						*(IntPtr*)ptr76 += (nint)1;
						num47 += num49;
						if ((nuint)(nint)(*(IntPtr*)ptr76) > (nuint)ptr75)
						{
							num48 = -1L;
							break;
						}
						if (num49 != 255L)
						{
							num48 = num47;
							break;
						}
					}
				}
			}
			long num50 = num48;
			if (num50 != -1L)
			{
				num18 += num50;
				if ((ulong)((long)ptr16 + num18) >= (ulong)ptr16 && (ulong)((long)ptr + num18) >= (ulong)ptr)
				{
					goto IL_10b6;
				}
			}
			goto IL_193e;
		}
		IL_13da:
		unchecked
		{
			if (num16 != 0 && (byte*)ptr31 + num10 < ptr12)
			{
				goto IL_193e;
			}
			if (num11 == 2 && ptr31 < ptr12)
			{
				if ((byte*)ptr16 + num18 > (byte*)ptr17 + -5)
				{
					if (num12 == 0)
					{
						goto IL_193e;
					}
					num18 = (((ulong)num18 >= (ulong)((long)ptr17 - (long)ptr16)) ? ((long)ptr17 - (long)ptr16) : num18);
				}
				if ((ulong)num18 <= (ulong)((long)ptr12 - (long)ptr31))
				{
					llvm_memmove_p0_p0_i64.Invoke(ptr16, (byte*)ptr18 + -((long)ptr12 - (long)ptr31), num18, isVolatile: false);
					ptr16 = (byte*)ptr16 + num18;
				}
				else
				{
					long num51 = (long)ptr12 - (long)ptr31;
					long num52 = num18 - num51;
					llvm_memcpy_p0_p0_i64.Invoke(ptr16, (byte*)ptr18 + -num51, num51, isVolatile: false);
					ptr16 = (byte*)ptr16 + num51;
					if ((ulong)num52 > (ulong)((long)ptr16 - (long)ptr12))
					{
						void* ptr77 = (byte*)ptr16 + num52;
						void* ptr78 = ptr12;
						while (ptr16 < ptr77)
						{
							void* ptr79 = ptr78;
							ptr78 = (byte*)ptr79 + 1;
							sbyte b2 = *(sbyte*)ptr79;
							void* ptr80 = ptr16;
							ptr16 = (byte*)ptr80 + 1;
							*(sbyte*)ptr80 = b2;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr16, ptr12, num52, isVolatile: false);
						ptr16 = (byte*)ptr16 + num52;
					}
				}
			}
			else
			{
				void* ptr36 = (byte*)ptr16 + num18;
				if (num12 != 0 && ptr36 > (byte*)ptr17 + -12)
				{
					long num53 = (((ulong)num18 >= (ulong)((long)ptr17 - (long)ptr16)) ? ((long)ptr17 - (long)ptr16) : num18);
					void* ptr81 = (byte*)ptr31 + num53;
					void* ptr82 = (byte*)ptr16 + num53;
					if (ptr81 > ptr16)
					{
						while (ptr16 < ptr82)
						{
							void* ptr83 = ptr31;
							ptr31 = (byte*)ptr83 + 1;
							sbyte b3 = *(sbyte*)ptr83;
							void* ptr84 = ptr16;
							ptr16 = (byte*)ptr84 + 1;
							*(sbyte*)ptr84 = b3;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr16, ptr31, num53, isVolatile: false);
					}
					ptr16 = ptr82;
					if (ptr16 == ptr17)
					{
						goto IL_192a;
					}
				}
				else
				{
					if ((ulong)num28 < 8uL)
					{
						LZ4_write32.Invoke(ptr16, 0);
						*(sbyte*)ptr16 = *(sbyte*)ptr31;
						((sbyte*)ptr16)[1] = ((sbyte*)ptr31)[1];
						((sbyte*)ptr16)[2] = ((sbyte*)ptr31)[2];
						((sbyte*)ptr16)[3] = ((sbyte*)ptr31)[3];
						ptr31 = (byte*)ptr31 + (uint)((int*)inc32table.Pointer)[num28];
						llvm_memcpy_p0_p0_i64.Invoke((byte*)ptr16 + 4, ptr31, 4L, isVolatile: false);
						ptr31 = (byte*)ptr31 + -((int*)dec64table.Pointer)[num28];
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr16, ptr31, 8L, isVolatile: false);
						ptr31 = (byte*)ptr31 + 8;
					}
					ptr16 = (byte*)ptr16 + 8;
					if (ptr36 > (byte*)ptr17 + -12)
					{
						void* ptr85 = (byte*)ptr17 + -7;
						if (ptr36 > (byte*)ptr17 + -5)
						{
							goto IL_193e;
						}
						if (ptr16 < ptr85)
						{
							void* ptr86 = ptr31;
							void* ptr87 = ptr16;
							void* ptr88 = ptr85;
							void* ptr89 = ptr86;
							void* ptr90 = ptr87;
							void* ptr91 = ptr89;
							void* ptr92 = ptr88;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr90, ptr91, 8L, isVolatile: false);
								ptr90 = (byte*)ptr90 + 8;
								ptr91 = (byte*)ptr91 + 8;
							}
							while (ptr90 < ptr92);
							ptr31 = (byte*)ptr31 + ((long)ptr85 - (long)ptr16);
							ptr16 = ptr85;
						}
						while (ptr16 < ptr36)
						{
							void* ptr93 = ptr31;
							ptr31 = (byte*)ptr93 + 1;
							sbyte b4 = *(sbyte*)ptr93;
							void* ptr94 = ptr16;
							ptr16 = (byte*)ptr94 + 1;
							*(sbyte*)ptr94 = b4;
						}
					}
					else
					{
						llvm_memcpy_p0_p0_i64.Invoke(ptr16, ptr31, 8L, isVolatile: false);
						if ((ulong)num18 > 16uL)
						{
							void* intPtr3 = ptr36;
							sbyte* ptr95 = (sbyte*)ptr31 + 8;
							sbyte* ptr96 = (sbyte*)ptr16 + 8;
							void* ptr97 = intPtr3;
							void* ptr98 = ptr95;
							void* ptr99 = ptr96;
							void* ptr100 = ptr98;
							void* ptr101 = ptr97;
							do
							{
								llvm_memcpy_p0_p0_i64.Invoke(ptr99, ptr100, 8L, isVolatile: false);
								ptr99 = (byte*)ptr99 + 8;
								ptr100 = (byte*)ptr100 + 8;
							}
							while (ptr99 < ptr101);
						}
					}
					ptr16 = ptr36;
				}
			}
			goto IL_0de5;
		}
		IL_13ca:
		num18 = unchecked(num18 + 4L);
		goto IL_13da;
		IL_192a:
		num15 = unchecked((int)((long)ptr16 - (long)ptr13));
		goto IL_1966;
		IL_193e:
		num15 = unchecked((int)checked(-unchecked((long)ptr - (long)ptr14))) - 1;
		goto IL_1966;
		IL_196e:
		if (num <= 0)
		{
			return num;
		}
		unchecked
		{
			((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize += num;
			int num54 = num;
			void** prefixEnd = &((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd;
			*prefixEnd = (byte*)(*prefixEnd) + num54;
			goto IL_1aad;
		}
		IL_1966:
		num = num15;
		goto IL_196e;
	}
}
