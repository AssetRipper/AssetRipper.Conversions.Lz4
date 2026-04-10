using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4MID_compress
{
	public unsafe static int Invoke(void* ctx, void* src, void* dst, void* srcSizePtr, int maxOutputSize, int limit, int dict)
	{
		void* ptr = null;
		void* ptr2 = null;
		void* ptr3 = null;
		cParams_t cParams_t2 = default(cParams_t);
		unchecked
		{
			void* hashTable = &((LZ4HC_CCtx_internal*)ctx)->hashTable;
			void* ptr4 = (byte*)hashTable + 65536;
			ptr = src;
			ptr2 = ptr;
			void* ptr5 = (byte*)ptr + *(int*)srcSizePtr;
			void* ptr6 = (byte*)ptr5 + -12;
			void* ptr7 = (byte*)ptr5 + -5;
			void* ptr8 = (byte*)ptr5 + -8;
			ptr3 = dst;
			void* ptr9 = (byte*)ptr3 + maxOutputSize;
			void* prefixStart = ((LZ4HC_CCtx_internal*)ctx)->prefixStart;
			int dictLimit = ((LZ4HC_CCtx_internal*)ctx)->dictLimit;
			int num = (int)((long)ptr8 - (long)prefixStart) + dictLimit;
			void* dictStart = ((LZ4HC_CCtx_internal*)ctx)->dictStart;
			int lowLimit = ((LZ4HC_CCtx_internal*)ctx)->lowLimit;
			int lowLimit2 = ((LZ4HC_CCtx_internal*)ctx)->lowLimit;
			void* ptr10 = ((dict != 1) ? null : select_searchDict_function.Invoke(((LZ4HC_CCtx_internal*)ctx)->dictCtx));
			if (dict != 1)
			{
			}
			if (limit == 2)
			{
				ptr9 = (byte*)ptr9 + -5;
			}
			if (*(int*)srcSizePtr >= 13)
			{
				while (ptr <= ptr6)
				{
					int num2 = (int)((long)ptr - (long)prefixStart) + dictLimit;
					int num3 = LZ4MID_hash8Ptr.Invoke(ptr);
					int num4 = ((int*)ptr4)[(uint)num3];
					LZ4MID_addPosition.Invoke(ptr4, num3, num2);
					int num5;
					int num6;
					if ((uint)(num2 - num4) <= 65535u)
					{
						if ((uint)num4 >= (uint)dictLimit)
						{
							num5 = LZ4_count_9.Invoke(ptr, (byte*)prefixStart + (uint)num4 + (0L - (long)(uint)dictLimit), ptr7);
							if ((uint)num5 >= 4u)
							{
								num6 = num2 - num4;
								goto IL_04ef;
							}
						}
						else if ((uint)num4 >= (uint)lowLimit)
						{
							num5 = LZ4_count_9.Invoke(ptr, (byte*)dictStart + (uint)(num4 - lowLimit), (byte*)ptr + (((ulong)(uint)(dictLimit - num4) >= (ulong)((long)ptr7 - (long)ptr)) ? ((long)ptr7 - (long)ptr) : ((uint)(dictLimit - num4))));
							if ((uint)num5 >= 4u)
							{
								num6 = num2 - num4;
								goto IL_04ef;
							}
						}
					}
					int num7 = LZ4MID_hash4Ptr.Invoke(ptr);
					int num8 = ((int*)hashTable)[(uint)num7];
					LZ4MID_addPosition.Invoke(hashTable, num7, num2);
					if ((uint)(num2 - num8) <= 65535u)
					{
						if ((uint)num8 >= (uint)dictLimit)
						{
							num5 = LZ4_count_9.Invoke(ptr, (byte*)prefixStart + (uint)(num8 - dictLimit), ptr7);
							if ((uint)num5 >= 4u)
							{
								int num9 = LZ4MID_hash8Ptr.Invoke((byte*)ptr + 1);
								int num10 = ((int*)ptr4)[(uint)num9];
								int num11 = num2 + 1 - num10;
								num6 = num2 - num8;
								if ((uint)num11 <= 65535u && (uint)num10 >= (uint)dictLimit && ptr < ptr6)
								{
									int num12 = LZ4_count_9.Invoke((byte*)ptr + 1, (byte*)prefixStart + (uint)(num10 - dictLimit), ptr7);
									if ((uint)num12 > (uint)num5)
									{
										LZ4MID_addPosition.Invoke(ptr4, num9, num2 + 1);
										ptr = (byte*)ptr + 1;
										num5 = num12;
										num6 = num11;
									}
								}
								goto IL_04ef;
							}
						}
						else if ((uint)num8 >= (uint)lowLimit)
						{
							num5 = LZ4_count_9.Invoke(ptr, (byte*)dictStart + (uint)(num8 - lowLimit), (byte*)ptr + (((ulong)(uint)(dictLimit - num8) >= (ulong)((long)ptr7 - (long)ptr)) ? ((long)ptr7 - (long)ptr) : ((uint)(dictLimit - num8))));
							if ((uint)num5 >= 4u)
							{
								num6 = num2 - num8;
								goto IL_04ef;
							}
						}
					}
					if (dict == 1 && (uint)(num2 - lowLimit2) < 65527u)
					{
						void* ptr11 = ptr10;
						int num13 = lowLimit2;
						void* dictCtx = ((LZ4HC_CCtx_internal*)ctx)->dictCtx;
						((delegate*<cParams_t*, void*, int, void*, void*, int, void>)ptr11)(&cParams_t2, ptr, num2, ptr7, dictCtx, num13);
						if (cParams_t2.nbSearches >= 4)
						{
							num5 = cParams_t2.nbSearches;
							num6 = cParams_t2.strat;
							goto IL_04ef;
						}
					}
					ptr = (byte*)ptr + checked(1L + (unchecked((long)ptr - (long)ptr2) >> 9));
					continue;
					IL_04ef:
					while (ptr > ptr2 && (uint)((long)ptr - (long)prefixStart) > (uint)num6 && (byte)((sbyte*)ptr)[-1] == (byte)((sbyte*)ptr)[checked(-num6 - 1)])
					{
						ptr = (byte*)ptr + -1;
						num5++;
					}
					LZ4MID_addPosition.Invoke(ptr4, LZ4MID_hash8Ptr.Invoke((byte*)ptr + 1), num2 + 1);
					LZ4MID_addPosition.Invoke(ptr4, LZ4MID_hash8Ptr.Invoke((byte*)ptr + 2), num2 + 2);
					LZ4MID_addPosition.Invoke(hashTable, LZ4MID_hash4Ptr.Invoke((byte*)ptr + 1), num2 + 1);
					void* ptr12 = ptr3;
					if (LZ4HC_encodeSequence.Invoke(&ptr, &ptr3, &ptr2, num5, num6, limit, ptr9) != 0)
					{
						ptr3 = ptr12;
						if (limit == 2)
						{
							long num14 = (long)ptr - (long)ptr2;
							long num15 = (long)(1L + (ulong)(num14 + 240L) / 255uL) + num14;
							void* ptr13 = (byte*)ptr9 + -3;
							if ((byte*)ptr3 + num15 <= ptr13)
							{
								long num16 = 18L + ((long)ptr13 - (long)((byte*)ptr3 + num15)) * 255L;
								if ((ulong)(uint)num5 > (ulong)num16)
								{
									num5 = (int)num16;
								}
								checked
								{
									if (unchecked((long)((byte*)ptr9 + 5) - (long)((byte*)ptr3 + num15 + 2)) - 1L + unchecked((uint)num5) >= 12L)
									{
										LZ4HC_encodeSequence.Invoke(&ptr, &ptr3, &ptr2, num5, num6, 0, ptr9);
									}
								}
							}
							break;
						}
						return 0;
					}
					int num17 = (int)((long)ptr - (long)prefixStart) + dictLimit;
					if ((uint)(num17 - 2) < (uint)num)
					{
						if ((long)ptr - (long)prefixStart > 5L)
						{
							LZ4MID_addPosition.Invoke(ptr4, LZ4MID_hash8Ptr.Invoke((byte*)ptr + -5), num17 - 5);
						}
						LZ4MID_addPosition.Invoke(ptr4, LZ4MID_hash8Ptr.Invoke((byte*)ptr + -3), num17 - 3);
						LZ4MID_addPosition.Invoke(ptr4, LZ4MID_hash8Ptr.Invoke((byte*)ptr + -2), num17 - 2);
						LZ4MID_addPosition.Invoke(hashTable, LZ4MID_hash4Ptr.Invoke((byte*)ptr + -2), num17 - 2);
						LZ4MID_addPosition.Invoke(hashTable, LZ4MID_hash4Ptr.Invoke((byte*)ptr + -1), num17 - 1);
					}
				}
			}
			long num18 = (long)ptr5 - (long)ptr2;
			long num19 = (long)(1L + (ulong)(num18 + 255L - 15L) / 255uL) + num18;
			if (limit == 2)
			{
				ptr9 = (byte*)ptr9 + 5;
			}
			if (limit != 0 && (byte*)ptr3 + num19 > ptr9)
			{
				if (limit == 1)
				{
					return 0;
				}
				num18 = (long)ptr9 - (long)ptr3 - 1L;
				num18 -= (long)((ulong)(num18 + 256L - 15L) / 256uL);
			}
			ptr = (byte*)ptr2 + num18;
			if ((ulong)num18 >= 15uL)
			{
				long num20 = num18 - 15L;
				void* ptr14 = ptr3;
				ptr3 = (byte*)ptr14 + 1;
				*(sbyte*)ptr14 = -16;
				while ((ulong)num20 >= 255uL)
				{
					void* ptr15 = ptr3;
					ptr3 = (byte*)ptr15 + 1;
					*(sbyte*)ptr15 = -1;
					num20 -= 255L;
				}
				sbyte b = (sbyte)num20;
				void* ptr16 = ptr3;
				ptr3 = (byte*)ptr16 + 1;
				*(sbyte*)ptr16 = b;
			}
			else
			{
				sbyte b2 = (sbyte)(num18 << 4);
				void* ptr17 = ptr3;
				ptr3 = (byte*)ptr17 + 1;
				*(sbyte*)ptr17 = b2;
			}
			llvm_memcpy_p0_p0_i64.Invoke(ptr3, ptr2, num18, isVolatile: false);
			ptr3 = (byte*)ptr3 + num18;
			*(int*)srcSizePtr = (int)((long)ptr - (long)src);
			return (int)((long)ptr3 - (long)dst);
		}
	}
}
