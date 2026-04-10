using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_compress_optimal
{
	public unsafe static int Invoke(void* ctx, void* source, void* dst, void* srcSizePtr, int dstCapacity, int nbSearches, long sufficient_len, int limit, int fullUpdate, int dict, int favorDecSpeed)
	{
		void* ptr = null;
		void* ptr2 = null;
		void* ptr3 = null;
		cParams_t cParams_t2 = default(cParams_t);
		cParams_t cParams_t3 = default(cParams_t);
		cParams_t cParams_t4 = default(cParams_t);
		cParams_t cParams_t5 = default(cParams_t);
		long num = sufficient_len;
		int result = 0;
		void* ptr4 = malloc.Invoke(65584L);
		ptr = source;
		ptr2 = ptr;
		unchecked
		{
			void* ptr5 = (byte*)ptr + *(int*)srcSizePtr;
			void* ptr6 = (byte*)ptr5 + -12;
			void* iHighLimit = (byte*)ptr5 + -5;
			ptr3 = dst;
			void* ptr7 = (byte*)ptr3 + dstCapacity;
			if (ptr4 != null)
			{
				*(int*)srcSizePtr = 0;
				if (limit == 2)
				{
					ptr7 = (byte*)ptr7 + -5;
				}
				if ((ulong)num >= 4096uL)
				{
					num = 4095L;
				}
				while (true)
				{
					if (ptr > ptr6)
					{
						goto IL_0a26;
					}
					int num2 = (int)((long)ptr - (long)ptr2);
					LZ4HC_FindLongerMatch.Invoke(&cParams_t2, ctx, ptr, iHighLimit, 3, nbSearches, dict, favorDecSpeed);
					if (cParams_t2.nbSearches == 0)
					{
						ptr = (byte*)ptr + 1;
						continue;
					}
					void* ptr8;
					int num3;
					int offset;
					if ((ulong)cParams_t2.nbSearches > (ulong)num)
					{
						int nbSearches2 = cParams_t2.nbSearches;
						ptr8 = ptr3;
						if (LZ4HC_encodeSequence.Invoke(&ptr, &ptr3, &ptr2, nbSearches2, cParams_t2.strat, limit, ptr7) == 0)
						{
							continue;
						}
						num3 = nbSearches2;
						offset = cParams_t2.strat;
						goto IL_0bc1;
					}
					int num4;
					int num13;
					int mlen;
					int off;
					checked
					{
						for (int i = 0; i < 4; i++)
						{
							int price = LZ4HC_literalsPrice.Invoke(num2 + i);
							unchecked
							{
								((LZ4HC_optimal_t*)ptr4)[i].mlen = 1;
								((LZ4HC_optimal_t*)ptr4)[i].off = 0;
								((LZ4HC_optimal_t*)ptr4)[i].litlen = checked(num2 + i);
								((LZ4HC_optimal_t*)ptr4)[i].price = price;
							}
						}
						int nbSearches3 = cParams_t2.nbSearches;
						int strat = cParams_t2.strat;
						for (int j = 4; j <= nbSearches3; j++)
						{
							int price2 = LZ4HC_sequencePrice.Invoke(num2, j);
							unchecked
							{
								((LZ4HC_optimal_t*)ptr4)[j].mlen = j;
								((LZ4HC_optimal_t*)ptr4)[j].off = strat;
								((LZ4HC_optimal_t*)ptr4)[j].litlen = num2;
								((LZ4HC_optimal_t*)ptr4)[j].price = price2;
							}
						}
						num4 = cParams_t2.nbSearches;
						for (int k = 1; k <= 3; k++)
						{
							unchecked((LZ4HC_optimal_t*)ptr4)[num4 + k].mlen = 1;
							unchecked((LZ4HC_optimal_t*)ptr4)[num4 + k].off = 0;
							unchecked((LZ4HC_optimal_t*)ptr4)[num4 + k].litlen = k;
							int price3 = unchecked((LZ4HC_optimal_t*)ptr4)[num4].price + LZ4HC_literalsPrice.Invoke(k);
							unchecked((LZ4HC_optimal_t*)ptr4)[num4 + k].price = price3;
						}
						int num5 = 1;
						int num6;
						int num7;
						while (true)
						{
							if (num5 < num4)
							{
								void* ptr9 = unchecked((byte*)ptr) + num5;
								if (ptr9 <= ptr6)
								{
									if (fullUpdate != 0)
									{
										if (unchecked((LZ4HC_optimal_t*)ptr4)[num5 + 1].price <= unchecked((LZ4HC_optimal_t*)ptr4)[num5].price && unchecked((LZ4HC_optimal_t*)ptr4)[num5 + 4].price < unchecked((LZ4HC_optimal_t*)ptr4)[num5].price + 3)
										{
											goto IL_08b7;
										}
									}
									else if (unchecked((LZ4HC_optimal_t*)ptr4)[num5 + 1].price <= unchecked((LZ4HC_optimal_t*)ptr4)[num5].price)
									{
										goto IL_08b7;
									}
									if (fullUpdate != 0)
									{
										LZ4HC_FindLongerMatch.Invoke(&cParams_t4, ctx, ptr9, iHighLimit, 3, nbSearches, dict, favorDecSpeed);
										llvm_memcpy_p0_p0_i64.Invoke(&cParams_t3, &cParams_t4, 12L, isVolatile: false);
									}
									else
									{
										LZ4HC_FindLongerMatch.Invoke(&cParams_t5, ctx, ptr9, iHighLimit, num4 - num5, nbSearches, dict, favorDecSpeed);
										llvm_memcpy_p0_p0_i64.Invoke(&cParams_t3, &cParams_t5, 12L, isVolatile: false);
									}
									if (cParams_t3.nbSearches != 0)
									{
										if (unchecked((ulong)cParams_t3.nbSearches > (ulong)num) || cParams_t3.nbSearches + num5 >= 4096)
										{
											num6 = cParams_t3.nbSearches;
											num7 = cParams_t3.strat;
											num4 = num5 + 1;
											break;
										}
										int litlen = unchecked((LZ4HC_optimal_t*)ptr4)[num5].litlen;
										for (int l = 1; l < 4; l++)
										{
											int num8 = unchecked((LZ4HC_optimal_t*)ptr4)[num5].price - LZ4HC_literalsPrice.Invoke(litlen) + LZ4HC_literalsPrice.Invoke(litlen + l);
											int num9 = num5 + l;
											unchecked
											{
												if (num8 < ((LZ4HC_optimal_t*)ptr4)[num9].price)
												{
													((LZ4HC_optimal_t*)ptr4)[num9].mlen = 1;
													((LZ4HC_optimal_t*)ptr4)[num9].off = 0;
													((LZ4HC_optimal_t*)ptr4)[num9].litlen = checked(litlen + l);
													((LZ4HC_optimal_t*)ptr4)[num9].price = num8;
												}
											}
										}
										int nbSearches4 = cParams_t3.nbSearches;
										for (int m = 4; m <= nbSearches4; m++)
										{
											int num10 = num5 + m;
											int strat2 = cParams_t3.strat;
											int num11;
											int num12;
											if (unchecked((LZ4HC_optimal_t*)ptr4)[num5].mlen == 1)
											{
												num11 = unchecked((LZ4HC_optimal_t*)ptr4)[num5].litlen;
												num12 = ((num5 > num11) ? unchecked((LZ4HC_optimal_t*)ptr4)[num5 - num11].price : 0) + LZ4HC_sequencePrice.Invoke(num11, m);
											}
											else
											{
												num11 = 0;
												num12 = unchecked((LZ4HC_optimal_t*)ptr4)[num5].price + LZ4HC_sequencePrice.Invoke(0, m);
											}
											if (num10 > num4 + 3 || num12 <= unchecked((LZ4HC_optimal_t*)ptr4)[num10].price - favorDecSpeed)
											{
												if (m == nbSearches4 && num4 < num10)
												{
													num4 = num10;
												}
												unchecked
												{
													((LZ4HC_optimal_t*)ptr4)[num10].mlen = m;
													((LZ4HC_optimal_t*)ptr4)[num10].off = strat2;
													((LZ4HC_optimal_t*)ptr4)[num10].litlen = num11;
													((LZ4HC_optimal_t*)ptr4)[num10].price = num12;
												}
											}
										}
										for (int n = 1; n <= 3; n++)
										{
											unchecked((LZ4HC_optimal_t*)ptr4)[num4 + n].mlen = 1;
											unchecked((LZ4HC_optimal_t*)ptr4)[num4 + n].off = 0;
											unchecked((LZ4HC_optimal_t*)ptr4)[num4 + n].litlen = n;
											int price4 = unchecked((LZ4HC_optimal_t*)ptr4)[num4].price + LZ4HC_literalsPrice.Invoke(n);
											unchecked((LZ4HC_optimal_t*)ptr4)[num4 + n].price = price4;
										}
									}
									goto IL_08b7;
								}
							}
							unchecked
							{
								num6 = ((LZ4HC_optimal_t*)ptr4)[num4].mlen;
								num7 = ((LZ4HC_optimal_t*)ptr4)[num4].off;
							}
							num5 = num4 - num6;
							break;
							IL_08b7:
							num5++;
						}
						num13 = num5;
						mlen = num6;
						off = num7;
					}
					while (true)
					{
						int mlen2 = ((LZ4HC_optimal_t*)ptr4)[num13].mlen;
						int off2 = ((LZ4HC_optimal_t*)ptr4)[num13].off;
						((LZ4HC_optimal_t*)ptr4)[num13].mlen = mlen;
						((LZ4HC_optimal_t*)ptr4)[num13].off = off;
						mlen = mlen2;
						off = off2;
						if (mlen2 > num13)
						{
							break;
						}
						num13 = checked(num13 - mlen2);
					}
					int num14 = 0;
					int mlen3;
					int off3;
					while (num14 < num4)
					{
						mlen3 = ((LZ4HC_optimal_t*)ptr4)[num14].mlen;
						off3 = ((LZ4HC_optimal_t*)ptr4)[num14].off;
						if (mlen3 == 1)
						{
							ptr = (byte*)ptr + 1;
							num14 = checked(num14 + 1);
							continue;
						}
						num14 = checked(num14 + mlen3);
						ptr8 = ptr3;
						if (LZ4HC_encodeSequence.Invoke(&ptr, &ptr3, &ptr2, mlen3, off3, limit, ptr7) == 0)
						{
							continue;
						}
						goto IL_0a0d;
					}
					continue;
					IL_0a26:
					long num15 = (long)ptr5 - (long)ptr2;
					long num16 = (long)(1L + (ulong)(num15 + 255L - 15L) / 255uL) + num15;
					if (limit == 2)
					{
						ptr7 = (byte*)ptr7 + 5;
					}
					if (limit != 0 && (byte*)ptr3 + num16 > ptr7)
					{
						if (limit == 1)
						{
							result = 0;
							break;
						}
						num15 = (long)ptr7 - (long)ptr3 - 1L;
						num15 -= (long)((ulong)(num15 + 256L - 15L) / 256uL);
					}
					ptr = (byte*)ptr2 + num15;
					if ((ulong)num15 >= 15uL)
					{
						long num17 = num15 - 15L;
						void* ptr10 = ptr3;
						ptr3 = (byte*)ptr10 + 1;
						*(sbyte*)ptr10 = -16;
						while ((ulong)num17 >= 255uL)
						{
							void* ptr11 = ptr3;
							ptr3 = (byte*)ptr11 + 1;
							*(sbyte*)ptr11 = -1;
							num17 -= 255L;
						}
						sbyte b = (sbyte)num17;
						void* ptr12 = ptr3;
						ptr3 = (byte*)ptr12 + 1;
						*(sbyte*)ptr12 = b;
					}
					else
					{
						sbyte b2 = (sbyte)(num15 << 4);
						void* ptr13 = ptr3;
						ptr3 = (byte*)ptr13 + 1;
						*(sbyte*)ptr13 = b2;
					}
					llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr2, num15, isVolatile: false);
					ptr3 = (byte*)ptr3 + num15;
					*(int*)srcSizePtr = (int)((long)ptr - (long)source);
					result = (int)((long)ptr3 - (long)dst);
					break;
					IL_0a0d:
					num3 = mlen3;
					offset = off3;
					goto IL_0bc1;
					IL_0bc1:
					if (limit != 2)
					{
						break;
					}
					long num18 = (long)ptr - (long)ptr2;
					long num19 = (long)(1L + (ulong)(num18 + 240L) / 255uL) + num18;
					void* ptr14 = (byte*)ptr7 + -3;
					ptr3 = ptr8;
					if ((byte*)ptr3 + num19 <= ptr14)
					{
						long num20 = 18L + ((long)ptr14 - (long)((byte*)ptr3 + num19)) * 255L;
						if ((ulong)num3 > (ulong)num20)
						{
							num3 = (int)num20;
						}
						checked
						{
							if (unchecked((long)((byte*)ptr7 + 5) - (long)((byte*)ptr3 + num19 + 2)) - 1L + num3 >= 12L)
							{
								LZ4HC_encodeSequence.Invoke(&ptr, &ptr3, &ptr2, num3, offset, 0, ptr7);
							}
						}
					}
					goto IL_0a26;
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
