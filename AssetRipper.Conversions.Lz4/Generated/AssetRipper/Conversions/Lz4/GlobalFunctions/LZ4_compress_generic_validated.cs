using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_generic_validated
{
	public unsafe static int Invoke(void* cctx, void* source, void* dest, int inputSize, void* inputConsumed, int maxOutputSize, int outputDirective, int tableType, int dictDirective, int dictIssue, int acceleration)
	{
		void* ptr = source;
		unchecked
		{
			int currentOffset = ((LZ4_stream_t_internal*)cctx)->currentOffset;
			void* ptr2 = (byte*)source + (0L - (long)(uint)currentOffset);
			void* dictCtx = ((LZ4_stream_t_internal*)cctx)->dictCtx;
			void* ptr3 = ((dictDirective != 3) ? ((LZ4_stream_t_internal*)cctx)->dictionary : ((LZ4_stream_t_internal*)dictCtx)->dictionary);
			int num = ((dictDirective != 3) ? ((LZ4_stream_t_internal*)cctx)->dictSize : ((LZ4_stream_t_internal*)dictCtx)->dictSize);
			int num2 = ((dictDirective == 3) ? (currentOffset - ((LZ4_stream_t_internal*)dictCtx)->currentOffset) : 0);
			int num3 = ((dictDirective != 2) ? ((dictDirective == 3) ? 1 : 0) : (-1));
			int num4 = currentOffset - num;
			void* ptr4 = ((ptr3 == null) ? ptr3 : ((byte*)ptr3 + (uint)num));
			void* ptr5 = source;
			void* ptr6 = (byte*)ptr + inputSize;
			void* ptr7 = (byte*)ptr6 + -12 + 1;
			void* ptr8 = (byte*)ptr6 + -5;
			void* ptr9 = ((ptr3 != null) ? ((dictDirective != 3) ? ((byte*)ptr3 + (uint)num + (0L - (long)(uint)currentOffset)) : ((byte*)ptr3 + (uint)num + (0L - (long)(uint)((LZ4_stream_t_internal*)dictCtx)->currentOffset))) : null);
			void* ptr10 = dest;
			void* ptr11 = (byte*)ptr10 + maxOutputSize;
			int num5 = 0;
			if (tableType != 3)
			{
			}
			if (tableType != 1)
			{
			}
			if (outputDirective == 2 && maxOutputSize < 1)
			{
				return 0;
			}
			void* ptr12 = (byte*)source + (0L - (long)(uint)((dictDirective == 1) ? num : 0));
			if (dictDirective == 3)
			{
				((LZ4_stream_t_internal*)cctx)->dictCtx = null;
				((LZ4_stream_t_internal*)cctx)->dictSize = inputSize;
			}
			else
			{
				((LZ4_stream_t_internal*)cctx)->dictSize += inputSize;
			}
			((LZ4_stream_t_internal*)cctx)->currentOffset += inputSize;
			((LZ4_stream_t_internal*)cctx)->tableType = tableType;
			if (inputSize >= 13)
			{
				int h = LZ4_hashPosition.Invoke(ptr, tableType);
				if (tableType == 1)
				{
					LZ4_putPositionOnHash.Invoke(ptr, h, &((LZ4_stream_t_internal*)cctx)->hashTable, 1);
				}
				else
				{
					LZ4_putIndexOnHash.Invoke(currentOffset, h, &((LZ4_stream_t_internal*)cctx)->hashTable, tableType);
				}
				ptr = (byte*)ptr + 1;
				int num6 = LZ4_hashPosition.Invoke(ptr, tableType);
				while (true)
				{
					void* ptr14;
					if (tableType == 1)
					{
						void* ptr13 = ptr;
						int num7 = 1;
						int num8 = acceleration << 6;
						while (true)
						{
							int h2 = num6;
							ptr = ptr13;
							ptr13 = (byte*)ptr13 + num7;
							num7 = checked(num8++) >> 6;
							if (ptr13 > ptr7)
							{
								break;
							}
							ptr14 = LZ4_getPositionOnHash.Invoke(h2, &((LZ4_stream_t_internal*)cctx)->hashTable, tableType);
							num6 = LZ4_hashPosition.Invoke(ptr13, tableType);
							LZ4_putPositionOnHash.Invoke(ptr, h2, &((LZ4_stream_t_internal*)cctx)->hashTable, tableType);
							if (((byte*)ptr14 + 65535 >= ptr) ? (LZ4_read32.Invoke(ptr14) != LZ4_read32.Invoke(ptr)) : true)
							{
								continue;
							}
							goto IL_05b2;
						}
						break;
					}
					void* ptr15 = ptr;
					int num9 = 1;
					int num10 = acceleration << 6;
					while (true)
					{
						int h3 = num6;
						int num11 = (int)((long)ptr15 - (long)ptr2);
						int num12 = LZ4_getIndexOnHash.Invoke(h3, &((LZ4_stream_t_internal*)cctx)->hashTable, tableType);
						ptr = ptr15;
						ptr15 = (byte*)ptr15 + num9;
						num9 = checked(num10++) >> 6;
						if (ptr15 > ptr7)
						{
							break;
						}
						switch (dictDirective)
						{
						case 3:
							if ((uint)num12 < (uint)currentOffset)
							{
								num12 = LZ4_getIndexOnHash.Invoke(h3, &((LZ4_stream_t_internal*)dictCtx)->hashTable, 2);
								ptr14 = (byte*)ptr9 + (uint)num12;
								num12 += num2;
								ptr12 = ptr3;
							}
							else
							{
								ptr14 = (byte*)ptr2 + (uint)num12;
								ptr12 = source;
							}
							break;
						case 2:
							if ((uint)num12 < (uint)currentOffset)
							{
								ptr14 = (byte*)ptr9 + (uint)num12;
								ptr12 = ptr3;
							}
							else
							{
								ptr14 = (byte*)ptr2 + (uint)num12;
								ptr12 = source;
							}
							break;
						default:
							ptr14 = (byte*)ptr2 + (uint)num12;
							break;
						}
						num6 = LZ4_hashPosition.Invoke(ptr15, tableType);
						LZ4_putIndexOnHash.Invoke(num11, h3, &((LZ4_stream_t_internal*)cctx)->hashTable, tableType);
						if ((dictIssue != 1 || (uint)num12 >= (uint)num4) && (tableType == 3 || (uint)(num12 + 65535) >= (uint)num11) && LZ4_read32.Invoke(ptr14) == LZ4_read32.Invoke(ptr))
						{
							if (num3 != 0)
							{
								num5 = num11 - num12;
							}
						}
						else if (uint.MaxValue != 0)
						{
							continue;
						}
						goto IL_05b2;
					}
					break;
					IL_0cc2:
					int tableType2 = tableType;
					sbyte* ptr16 = (sbyte*)ptr + 1;
					ptr = ptr16;
					num6 = LZ4_hashPosition.Invoke(ptr16, tableType2);
					continue;
					IL_05b2:
					void* ptr17 = ptr;
					if (ptr14 > ptr12 && (byte)((sbyte*)ptr)[-1] == (byte)((sbyte*)ptr14)[-1])
					{
						do
						{
							ptr = (byte*)ptr + -1;
							ptr14 = (byte*)ptr14 + -1;
						}
						while (ptr > ptr5 && ptr14 > ptr12 && (byte)((sbyte*)ptr)[-1] == (byte)((sbyte*)ptr14)[-1]);
					}
					int num13 = (int)((long)ptr - (long)ptr5);
					void* ptr18 = ptr10;
					ptr10 = (byte*)ptr18 + 1;
					void* ptr19 = ptr18;
					if (outputDirective == 1 && (byte*)ptr10 + (uint)num13 + 8 + (uint)num13 / 255u > ptr11)
					{
						return 0;
					}
					if (outputDirective == 2 && (byte*)ptr10 + (uint)(num13 + 240) / 255u + (uint)num13 + 2 + 1 + 12 + -4 > ptr11)
					{
						ptr10 = (byte*)ptr10 + -1;
						break;
					}
					if ((uint)num13 >= 15u)
					{
						int num14 = num13 - 15;
						*(sbyte*)ptr19 = -16;
						while ((uint)num14 >= 255u)
						{
							void* ptr20 = ptr10;
							ptr10 = (byte*)ptr20 + 1;
							*(sbyte*)ptr20 = -1;
							num14 -= 255;
						}
						sbyte b = (sbyte)num14;
						void* ptr21 = ptr10;
						ptr10 = (byte*)ptr21 + 1;
						*(sbyte*)ptr21 = b;
					}
					else
					{
						*(sbyte*)ptr19 = (sbyte)(num13 << 4);
					}
					LZ4_wildCopy8.Invoke(ptr10, ptr5, (byte*)ptr10 + (uint)num13);
					ptr10 = (byte*)ptr10 + (uint)num13;
					while (true)
					{
						if (outputDirective == 2 && (byte*)ptr10 + 2 + 1 + 12 + -4 > ptr11)
						{
							ptr10 = ptr19;
							break;
						}
						if (num3 != 0)
						{
							LZ4_writeLE16.Invoke(ptr10, (short)num5);
							ptr10 = (byte*)ptr10 + 2;
						}
						else
						{
							LZ4_writeLE16.Invoke(ptr10, (short)((long)ptr - (long)ptr14));
							ptr10 = (byte*)ptr10 + 2;
						}
						int num15;
						if ((dictDirective == 2 || dictDirective == 3) && ptr12 == ptr3)
						{
							void* ptr22 = (byte*)ptr + ((long)ptr4 - (long)ptr14);
							if (ptr22 > ptr8)
							{
								ptr22 = ptr8;
							}
							num15 = LZ4_count.Invoke((byte*)ptr + 4, (byte*)ptr14 + 4, ptr22);
							ptr = (byte*)ptr + ((long)(uint)num15 + 4L);
							if (ptr == ptr22)
							{
								int num16 = LZ4_count.Invoke(ptr22, source, ptr8);
								num15 += num16;
								ptr = (byte*)ptr + (uint)num16;
							}
						}
						else
						{
							num15 = LZ4_count.Invoke((byte*)ptr + 4, (byte*)ptr14 + 4, ptr8);
							ptr = (byte*)ptr + ((long)(uint)num15 + 4L);
						}
						if (outputDirective != 0 && (byte*)ptr10 + 6 + (uint)(num15 + 240) / 255u > ptr11)
						{
							if (outputDirective != 2)
							{
								return 0;
							}
							int num17 = 14 + ((int)((long)ptr11 - (long)ptr10) - 1 - 5) * 255;
							ptr = (byte*)ptr + (0L - (long)(uint)(num15 - num17));
							num15 = num17;
							if (ptr <= ptr17)
							{
								for (void* ptr23 = ptr; ptr23 <= ptr17; ptr23 = (byte*)ptr23 + 1)
								{
									LZ4_clearHash.Invoke(LZ4_hashPosition.Invoke(ptr23, tableType), &((LZ4_stream_t_internal*)cctx)->hashTable, tableType);
								}
							}
						}
						if ((uint)num15 >= 15u)
						{
							void* ptr24 = ptr19;
							*(sbyte*)ptr24 = (sbyte)((byte)(*(sbyte*)ptr24) + 15);
							num15 -= 15;
							LZ4_write32.Invoke(ptr10, -1);
							while ((uint)num15 >= 1020u)
							{
								ptr10 = (byte*)ptr10 + 4;
								LZ4_write32.Invoke(ptr10, -1);
								num15 -= 1020;
							}
							ptr10 = (byte*)ptr10 + (uint)num15 / 255u;
							sbyte b2 = (sbyte)((uint)num15 % 255u);
							void* ptr25 = ptr10;
							ptr10 = (byte*)ptr25 + 1;
							*(sbyte*)ptr25 = b2;
						}
						else
						{
							int num18 = (byte)(sbyte)num15;
							void* ptr26 = ptr19;
							*(sbyte*)ptr26 = (sbyte)checked(unchecked((byte)(*(sbyte*)ptr26)) + num18);
						}
						ptr5 = ptr;
						if (ptr >= ptr7)
						{
							break;
						}
						int h4 = LZ4_hashPosition.Invoke((byte*)ptr + -2, tableType);
						if (tableType == 1)
						{
							LZ4_putPositionOnHash.Invoke((byte*)ptr + -2, h4, &((LZ4_stream_t_internal*)cctx)->hashTable, 1);
						}
						else
						{
							LZ4_putIndexOnHash.Invoke((int)((long)((byte*)ptr + -2) - (long)ptr2), h4, &((LZ4_stream_t_internal*)cctx)->hashTable, tableType);
						}
						if (tableType == 1)
						{
							ptr14 = LZ4_getPosition.Invoke(ptr, &((LZ4_stream_t_internal*)cctx)->hashTable, tableType);
							LZ4_putPosition.Invoke(ptr, &((LZ4_stream_t_internal*)cctx)->hashTable, tableType);
							if ((byte*)ptr14 + 65535 >= ptr && LZ4_read32.Invoke(ptr14) == LZ4_read32.Invoke(ptr))
							{
								void* ptr27 = ptr10;
								ptr10 = (byte*)ptr27 + 1;
								ptr19 = ptr27;
								*(sbyte*)ptr19 = 0;
								continue;
							}
						}
						else
						{
							int h5 = LZ4_hashPosition.Invoke(ptr, tableType);
							int num19 = (int)((long)ptr - (long)ptr2);
							int num20 = LZ4_getIndexOnHash.Invoke(h5, &((LZ4_stream_t_internal*)cctx)->hashTable, tableType);
							switch (dictDirective)
							{
							case 3:
								if ((uint)num20 < (uint)currentOffset)
								{
									num20 = LZ4_getIndexOnHash.Invoke(h5, &((LZ4_stream_t_internal*)dictCtx)->hashTable, 2);
									ptr14 = (byte*)ptr9 + (uint)num20;
									ptr12 = ptr3;
									num20 += num2;
								}
								else
								{
									ptr14 = (byte*)ptr2 + (uint)num20;
									ptr12 = source;
								}
								break;
							case 2:
								if ((uint)num20 < (uint)currentOffset)
								{
									ptr14 = (byte*)ptr9 + (uint)num20;
									ptr12 = ptr3;
								}
								else
								{
									ptr14 = (byte*)ptr2 + (uint)num20;
									ptr12 = source;
								}
								break;
							default:
								ptr14 = (byte*)ptr2 + (uint)num20;
								break;
							}
							LZ4_putIndexOnHash.Invoke(num19, h5, &((LZ4_stream_t_internal*)cctx)->hashTable, tableType);
							if (dictIssue == 1)
							{
								if ((uint)num20 < (uint)num4)
								{
									goto IL_0cc2;
								}
							}
							else if (-1 == 0)
							{
								goto IL_0cc2;
							}
							if (tableType == 3)
							{
								if (-1 == 0)
								{
									goto IL_0cc2;
								}
							}
							else if ((uint)(num20 + 65535) < (uint)num19)
							{
								goto IL_0cc2;
							}
							if (LZ4_read32.Invoke(ptr14) == LZ4_read32.Invoke(ptr))
							{
								void* ptr28 = ptr10;
								ptr10 = (byte*)ptr28 + 1;
								ptr19 = ptr28;
								*(sbyte*)ptr19 = 0;
								if (num3 != 0)
								{
									num5 = num19 - num20;
								}
								continue;
							}
						}
						goto IL_0cc2;
					}
					break;
				}
			}
			long num21 = (long)ptr6 - (long)ptr5;
			if (outputDirective != 0 && (byte*)ptr10 + num21 + 1 + (ulong)(num21 + 255L - 15L) / 255uL > ptr11)
			{
				if (outputDirective != 2)
				{
					return 0;
				}
				num21 = (long)ptr11 - (long)ptr10 - 1L;
				num21 -= (long)((ulong)(num21 + 256L - 15L) / 256uL);
			}
			if ((ulong)num21 >= 15uL)
			{
				long num22 = num21 - 15L;
				void* ptr29 = ptr10;
				ptr10 = (byte*)ptr29 + 1;
				*(sbyte*)ptr29 = -16;
				while ((ulong)num22 >= 255uL)
				{
					void* ptr30 = ptr10;
					ptr10 = (byte*)ptr30 + 1;
					*(sbyte*)ptr30 = -1;
					num22 -= 255L;
				}
				sbyte b3 = (sbyte)num22;
				void* ptr31 = ptr10;
				ptr10 = (byte*)ptr31 + 1;
				*(sbyte*)ptr31 = b3;
			}
			else
			{
				sbyte b4 = (sbyte)(num21 << 4);
				void* ptr32 = ptr10;
				ptr10 = (byte*)ptr32 + 1;
				*(sbyte*)ptr32 = b4;
			}
			llvm_memcpy_p0_p0_i64.Invoke(ptr10, ptr5, num21, isVolatile: false);
			ptr = (byte*)ptr5 + num21;
			ptr10 = (byte*)ptr10 + num21;
			if (outputDirective == 2)
			{
				*(int*)inputConsumed = (int)((long)ptr - (long)source);
			}
			return (int)((long)ptr10 - (long)dest);
		}
	}
}
