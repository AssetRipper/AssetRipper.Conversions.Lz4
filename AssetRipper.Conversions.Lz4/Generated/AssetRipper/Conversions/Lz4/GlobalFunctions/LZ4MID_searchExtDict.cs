using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4MID_searchExtDict
{
	public unsafe static readonly void* __pointer = PointerIndices.Register((delegate*<LZ4HC_match_t*, void*, int, void*, void*, int, void>)(&Invoke));

	public unsafe static void Invoke([MangledName("agg.result")] LZ4HC_match_t* agg_result, void* ip, int ipIndex, void* iHighLimit, void* dictCtx, int gDictEndIndex)
	{
		long num;
		void* hashTable;
		int num3;
		int num6;
		unchecked
		{
			num = (long)((LZ4HC_CCtx_internal*)dictCtx)->end - (long)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit;
			hashTable = &((LZ4HC_CCtx_internal*)dictCtx)->hashTable;
			int num2 = ((int*)((byte*)hashTable + 65536))[(uint)LZ4MID_hash8Ptr.Invoke(ip)];
			num3 = num2 + gDictEndIndex - (int)num;
			if ((uint)(ipIndex - num3) > 65535u)
			{
				goto IL_02a8;
			}
			void* ptr = (byte*)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit) + (uint)num2;
			byte* num4 = (byte*)ip + (((ulong)(num - (uint)num2) >= (ulong)((long)iHighLimit - (long)ip)) ? ((long)iHighLimit - (long)ip) : (num - (uint)num2));
			void* ptr2 = ptr;
			void* ptr3 = ip;
			void* ptr4 = num4;
			void* ptr5 = ptr2;
			void* ptr6 = ptr3;
			void* ptr7 = ptr6;
			if (ptr6 < (byte*)ptr4 + -7)
			{
				long num5 = LZ4_read_ARCH_5.Invoke(ptr5) ^ LZ4_read_ARCH_5.Invoke(ptr6);
				if (num5 != 0L)
				{
					num6 = LZ4_NbCommonBytes_6.Invoke(num5);
					goto IL_0270;
				}
				ptr6 = (byte*)ptr6 + 8;
				ptr5 = (byte*)ptr5 + 8;
			}
			while (true)
			{
				if (ptr6 < (byte*)ptr4 + -7)
				{
					long num7 = LZ4_read_ARCH_5.Invoke(ptr5) ^ LZ4_read_ARCH_5.Invoke(ptr6);
					if (num7 == 0L)
					{
						ptr6 = (byte*)ptr6 + 8;
						ptr5 = (byte*)ptr5 + 8;
						continue;
					}
					num6 = (int)((long)((byte*)ptr6 + (uint)LZ4_NbCommonBytes_6.Invoke(num7)) - (long)ptr7);
					break;
				}
				if (ptr6 < (byte*)ptr4 + -3 && LZ4_read32_2.Invoke(ptr5) == LZ4_read32_2.Invoke(ptr6))
				{
					ptr6 = (byte*)ptr6 + 4;
					ptr5 = (byte*)ptr5 + 4;
				}
				if (ptr6 < (byte*)ptr4 + -1 && (ushort)LZ4_read16_3.Invoke(ptr5) == (ushort)LZ4_read16_3.Invoke(ptr6))
				{
					ptr6 = (byte*)ptr6 + 2;
					ptr5 = (byte*)ptr5 + 2;
				}
				if (ptr6 < ptr4 && (byte)(*(sbyte*)ptr5) == (byte)(*(sbyte*)ptr6))
				{
					ptr6 = (byte*)ptr6 + 1;
				}
				num6 = (int)((long)ptr6 - (long)ptr7);
				break;
			}
			goto IL_0270;
		}
		IL_04ef:
		llvm_memset_p0_i64.Invoke(agg_result, 0, 12L, isVolatile: false);
		return;
		IL_04b9:
		int num9;
		int num8 = num9;
		if (num8 < 4)
		{
			goto IL_04ef;
		}
		agg_result->nbSearches = num8;
		int num10;
		agg_result->strat = unchecked(ipIndex - num10);
		agg_result->targetLength = 0;
		return;
		IL_02a8:
		unchecked
		{
			int num11 = ((int*)hashTable)[(uint)LZ4MID_hash4Ptr.Invoke(ip)];
			num10 = num11 + gDictEndIndex - (int)num;
			if ((uint)(ipIndex - num10) > 65535u)
			{
				goto IL_04ef;
			}
			void* ptr8 = (byte*)((LZ4HC_CCtx_internal*)dictCtx)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)dictCtx)->dictLimit) + (uint)num11;
			byte* num12 = (byte*)ip + (((ulong)(num - (uint)num11) >= (ulong)((long)iHighLimit - (long)ip)) ? ((long)iHighLimit - (long)ip) : (num - (uint)num11));
			void* ptr9 = ptr8;
			void* ptr10 = num12;
			void* ptr11 = ptr9;
			void* ptr12 = ip;
			void* ptr13 = ptr12;
			if (ptr12 < (byte*)ptr10 + -7)
			{
				long num13 = LZ4_read_ARCH_5.Invoke(ptr11) ^ LZ4_read_ARCH_5.Invoke(ptr12);
				if (num13 != 0L)
				{
					num9 = LZ4_NbCommonBytes_6.Invoke(num13);
					goto IL_04b9;
				}
				ptr12 = (byte*)ptr12 + 8;
				ptr11 = (byte*)ptr11 + 8;
			}
			while (true)
			{
				if (ptr12 < (byte*)ptr10 + -7)
				{
					long num14 = LZ4_read_ARCH_5.Invoke(ptr11) ^ LZ4_read_ARCH_5.Invoke(ptr12);
					if (num14 == 0L)
					{
						ptr12 = (byte*)ptr12 + 8;
						ptr11 = (byte*)ptr11 + 8;
						continue;
					}
					num9 = (int)((long)((byte*)ptr12 + (uint)LZ4_NbCommonBytes_6.Invoke(num14)) - (long)ptr13);
					break;
				}
				if (ptr12 < (byte*)ptr10 + -3 && LZ4_read32_2.Invoke(ptr11) == LZ4_read32_2.Invoke(ptr12))
				{
					ptr12 = (byte*)ptr12 + 4;
					ptr11 = (byte*)ptr11 + 4;
				}
				if (ptr12 < (byte*)ptr10 + -1 && (ushort)LZ4_read16_3.Invoke(ptr11) == (ushort)LZ4_read16_3.Invoke(ptr12))
				{
					ptr12 = (byte*)ptr12 + 2;
					ptr11 = (byte*)ptr11 + 2;
				}
				if (ptr12 < ptr10 && (byte)(*(sbyte*)ptr11) == (byte)(*(sbyte*)ptr12))
				{
					ptr12 = (byte*)ptr12 + 1;
				}
				num9 = (int)((long)ptr12 - (long)ptr13);
				break;
			}
			goto IL_04b9;
		}
		IL_0270:
		int num15 = num6;
		if (num15 < 4)
		{
			goto IL_02a8;
		}
		agg_result->nbSearches = num15;
		agg_result->strat = unchecked(ipIndex - num3);
		agg_result->targetLength = 0;
	}
}
