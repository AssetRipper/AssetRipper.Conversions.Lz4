using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_compress_hashChain
{
	public unsafe static int Invoke(void* ctx, void* src, void* dst, void* srcSizePtr, int maxOutputSize, int maxNbAttempts, int limit, int dict)
	{
		void* ptr = null;
		void* ptr2 = null;
		void* ptr3 = null;
		cParams_t cParams_t2 = default(cParams_t);
		cParams_t cParams_t3 = default(cParams_t);
		cParams_t cParams_t4 = default(cParams_t);
		cParams_t cParams_t5 = default(cParams_t);
		cParams_t cParams_t6 = default(cParams_t);
		cParams_t cParams_t7 = default(cParams_t);
		cParams_t cParams_t8 = default(cParams_t);
		cParams_t cParams_t9 = default(cParams_t);
		unchecked
		{
			int num = *(int*)srcSizePtr;
			int num2 = ((maxNbAttempts > 128) ? 1 : 0);
			ptr = src;
			ptr2 = ptr;
			void* ptr4 = (byte*)ptr + num;
			void* ptr5 = (byte*)ptr4 + -12;
			void* ptr6 = (byte*)ptr4 + -5;
			ptr3 = dst;
			void* ptr7 = (byte*)ptr3 + maxOutputSize;
			void* ptr8 = null;
			void* ptr9 = null;
			llvm_memset_p0_i64.Invoke(&cParams_t6, 0, 12L, isVolatile: false);
			*(int*)srcSizePtr = 0;
			if (limit == 2)
			{
				ptr7 = (byte*)ptr7 + -5;
			}
			if (num >= 13)
			{
				while (ptr <= ptr5)
				{
					LZ4HC_InsertAndFindBestMatch.Invoke(&cParams_t7, ctx, ptr, ptr6, maxNbAttempts, num2, dict);
					llvm_memcpy_p0_p0_i64.Invoke(&cParams_t3, &cParams_t7, 12L, isVolatile: false);
					if (cParams_t3.nbSearches < 4)
					{
						ptr = (byte*)ptr + 1;
						continue;
					}
					void* ptr10 = ptr;
					llvm_memcpy_p0_p0_i64.Invoke(&cParams_t2, &cParams_t3, 12L, isVolatile: false);
					void* ptr11;
					while (true)
					{
						if ((byte*)ptr + cParams_t3.nbSearches <= ptr5)
						{
							ptr8 = (byte*)ptr + cParams_t3.nbSearches + -2;
							LZ4HC_InsertAndGetWiderMatch.Invoke(dict: dict, patternAnalysis: num2, maxNbAttempts: maxNbAttempts, longest: cParams_t3.nbSearches, agg_result: &cParams_t8, hc4: ctx, ip: ptr8, iLowLimit: ptr, iHighLimit: ptr6, chainSwap: 0, favorDecSpeed: 0);
							llvm_memcpy_p0_p0_i64.Invoke(&cParams_t4, &cParams_t8, 12L, isVolatile: false);
							ptr8 = (byte*)ptr8 + cParams_t4.targetLength;
						}
						else
						{
							llvm_memcpy_p0_p0_i64.Invoke(&cParams_t4, &cParams_t6, 12L, isVolatile: false);
						}
						if (cParams_t4.nbSearches <= cParams_t3.nbSearches)
						{
							ptr11 = ptr3;
							if (LZ4HC_encodeSequence.Invoke(oend: ptr7, limit: limit, offset: cParams_t3.strat, ip: &ptr, op: &ptr3, anchor: &ptr2, matchLength: cParams_t3.nbSearches) == 0)
							{
								break;
							}
						}
						else
						{
							if (ptr10 < ptr && ptr8 < (byte*)ptr + cParams_t2.nbSearches)
							{
								ptr = ptr10;
								llvm_memcpy_p0_p0_i64.Invoke(&cParams_t3, &cParams_t2, 12L, isVolatile: false);
							}
							if ((long)ptr8 - (long)ptr < 3L)
							{
								ptr = ptr8;
								llvm_memcpy_p0_p0_i64.Invoke(&cParams_t3, &cParams_t4, 12L, isVolatile: false);
								continue;
							}
							while (true)
							{
								if ((long)ptr8 - (long)ptr < 18L)
								{
									int num3 = cParams_t3.nbSearches;
									if (num3 > 18)
									{
										num3 = 18;
									}
									checked
									{
										if (unchecked((byte*)ptr + num3 > (byte*)ptr8 + cParams_t4.nbSearches + -4))
										{
											num3 = unchecked((int)((long)ptr8 - (long)ptr)) + cParams_t4.nbSearches - 4;
										}
										int num4 = num3 - unchecked((int)((long)ptr8 - (long)ptr));
										if (num4 > 0)
										{
											ptr8 = unchecked((byte*)ptr8) + num4;
											cParams_t4.nbSearches -= num4;
										}
									}
								}
								if ((byte*)ptr8 + cParams_t4.nbSearches <= ptr5)
								{
									ptr9 = (byte*)ptr8 + cParams_t4.nbSearches + -3;
									LZ4HC_InsertAndGetWiderMatch.Invoke(&cParams_t9, ctx, ptr9, ptr8, ptr6, cParams_t4.nbSearches, maxNbAttempts, num2, 0, dict, 0);
									llvm_memcpy_p0_p0_i64.Invoke(&cParams_t5, &cParams_t9, 12L, isVolatile: false);
									ptr9 = (byte*)ptr9 + cParams_t5.targetLength;
								}
								else
								{
									llvm_memcpy_p0_p0_i64.Invoke(&cParams_t5, &cParams_t6, 12L, isVolatile: false);
								}
								if (cParams_t5.nbSearches <= cParams_t4.nbSearches)
								{
									break;
								}
								if (ptr9 < (byte*)ptr + cParams_t3.nbSearches + 3)
								{
									if (ptr9 < (byte*)ptr + cParams_t3.nbSearches)
									{
										ptr8 = ptr9;
										llvm_memcpy_p0_p0_i64.Invoke(&cParams_t4, &cParams_t5, 12L, isVolatile: false);
										continue;
									}
									goto IL_056f;
								}
								if (ptr8 < (byte*)ptr + cParams_t3.nbSearches)
								{
									if ((long)ptr8 - (long)ptr < 18L)
									{
										if (cParams_t3.nbSearches > 18)
										{
											cParams_t3.nbSearches = 18;
										}
										checked
										{
											if (unchecked((byte*)ptr + cParams_t3.nbSearches > (byte*)ptr8 + cParams_t4.nbSearches + -4))
											{
												cParams_t3.nbSearches = unchecked((int)((long)ptr8 - (long)ptr)) + cParams_t4.nbSearches - 4;
											}
											int num5 = cParams_t3.nbSearches - unchecked((int)((long)ptr8 - (long)ptr));
											if (num5 > 0)
											{
												ptr8 = unchecked((byte*)ptr8) + num5;
												cParams_t4.nbSearches -= num5;
											}
										}
									}
									else
									{
										cParams_t3.nbSearches = (int)((long)ptr8 - (long)ptr);
									}
								}
								ptr11 = ptr3;
								if (LZ4HC_encodeSequence.Invoke(oend: ptr7, limit: limit, offset: cParams_t3.strat, ip: &ptr, op: &ptr3, anchor: &ptr2, matchLength: cParams_t3.nbSearches) != 0)
								{
									goto IL_097c;
								}
								ptr = ptr8;
								llvm_memcpy_p0_p0_i64.Invoke(&cParams_t3, &cParams_t4, 12L, isVolatile: false);
								ptr8 = ptr9;
								llvm_memcpy_p0_p0_i64.Invoke(&cParams_t4, &cParams_t5, 12L, isVolatile: false);
							}
							if (ptr8 < (byte*)ptr + cParams_t3.nbSearches)
							{
								cParams_t3.nbSearches = (int)((long)ptr8 - (long)ptr);
							}
							ptr11 = ptr3;
							if (LZ4HC_encodeSequence.Invoke(oend: ptr7, limit: limit, offset: cParams_t3.strat, ip: &ptr, op: &ptr3, anchor: &ptr2, matchLength: cParams_t3.nbSearches) == 0)
							{
								ptr = ptr8;
								ptr11 = ptr3;
								if (LZ4HC_encodeSequence.Invoke(oend: ptr7, limit: limit, offset: cParams_t4.strat, ip: &ptr, op: &ptr3, anchor: &ptr2, matchLength: cParams_t4.nbSearches) == 0)
								{
									break;
								}
								llvm_memcpy_p0_p0_i64.Invoke(&cParams_t3, &cParams_t4, 12L, isVolatile: false);
							}
						}
						goto IL_097c;
						IL_097c:
						if (limit != 2)
						{
							return 0;
						}
						goto IL_0988;
						IL_056f:
						if (ptr8 < (byte*)ptr + cParams_t3.nbSearches)
						{
							int num6 = (int)((long)((byte*)ptr + cParams_t3.nbSearches) - (long)ptr8);
							ptr8 = (byte*)ptr8 + num6;
							checked
							{
								cParams_t4.nbSearches -= num6;
								if (cParams_t4.nbSearches < 4)
								{
									ptr8 = ptr9;
									llvm_memcpy_p0_p0_i64.Invoke(&cParams_t4, &cParams_t5, 12L, isVolatile: false);
								}
							}
						}
						ptr11 = ptr3;
						if (LZ4HC_encodeSequence.Invoke(oend: ptr7, limit: limit, offset: cParams_t3.strat, ip: &ptr, op: &ptr3, anchor: &ptr2, matchLength: cParams_t3.nbSearches) != 0)
						{
							goto IL_097c;
						}
						ptr = ptr9;
						llvm_memcpy_p0_p0_i64.Invoke(&cParams_t3, &cParams_t5, 12L, isVolatile: false);
						ptr10 = ptr8;
						llvm_memcpy_p0_p0_i64.Invoke(&cParams_t2, &cParams_t4, 12L, isVolatile: false);
					}
					continue;
					IL_0988:
					long num7 = (long)ptr - (long)ptr2;
					long num8 = (long)(1L + (ulong)(num7 + 240L) / 255uL) + num7;
					void* ptr12 = (byte*)ptr7 + -3;
					ptr3 = ptr11;
					if ((byte*)ptr3 + num8 <= ptr12)
					{
						long num9 = 18L + ((long)ptr12 - (long)((byte*)ptr3 + num8)) * 255L;
						if ((ulong)cParams_t3.nbSearches > (ulong)num9)
						{
							cParams_t3.nbSearches = (int)num9;
						}
						checked
						{
							if (unchecked((long)((byte*)ptr7 + 5) - (long)((byte*)ptr3 + num8 + 2)) - 1L + cParams_t3.nbSearches >= 12L)
							{
								LZ4HC_encodeSequence.Invoke(oend: ptr7, offset: cParams_t3.strat, ip: &ptr, op: &ptr3, anchor: &ptr2, matchLength: cParams_t3.nbSearches, limit: 0);
							}
						}
					}
					break;
				}
			}
			long num10 = (long)ptr4 - (long)ptr2;
			long num11 = (long)(1L + (ulong)(num10 + 255L - 15L) / 255uL) + num10;
			if (limit == 2)
			{
				ptr7 = (byte*)ptr7 + 5;
			}
			if (limit != 0 && (byte*)ptr3 + num11 > ptr7)
			{
				if (limit == 1)
				{
					return 0;
				}
				num10 = (long)ptr7 - (long)ptr3 - 1L;
				num10 -= (long)((ulong)(num10 + 256L - 15L) / 256uL);
			}
			ptr = (byte*)ptr2 + num10;
			if ((ulong)num10 >= 15uL)
			{
				long num12 = num10 - 15L;
				void* ptr13 = ptr3;
				ptr3 = (byte*)ptr13 + 1;
				*(sbyte*)ptr13 = -16;
				while ((ulong)num12 >= 255uL)
				{
					void* ptr14 = ptr3;
					ptr3 = (byte*)ptr14 + 1;
					*(sbyte*)ptr14 = -1;
					num12 -= 255L;
				}
				sbyte b = (sbyte)num12;
				void* ptr15 = ptr3;
				ptr3 = (byte*)ptr15 + 1;
				*(sbyte*)ptr15 = b;
			}
			else
			{
				sbyte b2 = (sbyte)(num10 << 4);
				void* ptr16 = ptr3;
				ptr3 = (byte*)ptr16 + 1;
				*(sbyte*)ptr16 = b2;
			}
			llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr2, num10, isVolatile: false);
			ptr3 = (byte*)ptr3 + num10;
			*(int*)srcSizePtr = (int)((long)ptr - (long)src);
			return (int)((long)ptr3 - (long)dst);
		}
	}
}
