using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_loadDictHC
{
	public unsafe static int Invoke(void* LZ4_streamHCPtr, void* dictionary, int dictSize)
	{
		LZ4HC_match_t lZ4HC_match_t = default(LZ4HC_match_t);
		LZ4HC_match_t lZ4HC_match_t2 = default(LZ4HC_match_t);
		int num = dictSize;
		void* ptr = dictionary;
		unchecked
		{
			if (num > 65536)
			{
				ptr = (byte*)ptr + (num - 65536L);
				num = 65536;
			}
			int num2 = ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->compressionLevel;
			LZ4_initStreamHC.Invoke(LZ4_streamHCPtr, 262200L);
			LZ4_setCompressionLevel.Invoke(LZ4_streamHCPtr, num2);
			LZ4HC_getCLevelParams.Invoke(&lZ4HC_match_t2, num2);
			llvm_memcpy_p0_p0_i64.Invoke(&lZ4HC_match_t, &lZ4HC_match_t2, 12L, isVolatile: false);
			LZ4HC_init_internal.Invoke(LZ4_streamHCPtr, ptr);
			((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end = (byte*)ptr + num;
			if (lZ4HC_match_t.strat == 0)
			{
				LZ4MID_fillHTable.Invoke(LZ4_streamHCPtr, ptr, num);
			}
			else if (num >= 4)
			{
				byte* num3 = (byte*)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end + -3;
				void* ptr2 = LZ4_streamHCPtr;
				void* ptr3 = num3;
				void* ptr4 = ptr2;
				void* chainTable = &((LZ4HC_CCtx_internal*)ptr4)->chainTable;
				void* ptr5 = ptr4;
				void* prefixStart = ((LZ4HC_CCtx_internal*)ptr4)->prefixStart;
				int dictLimit = ((LZ4HC_CCtx_internal*)ptr4)->dictLimit;
				int num4 = (int)((long)ptr3 - (long)prefixStart) + dictLimit;
				for (int i = ((LZ4HC_CCtx_internal*)ptr4)->nextToUpdate; (uint)i < (uint)num4; i++)
				{
					int num5 = LZ4HC_hashPtr.Invoke((byte*)prefixStart + (uint)i + (0L - (long)(uint)dictLimit));
					long num6 = (uint)(i - ((int*)ptr5)[(uint)num5]);
					if ((ulong)num6 > 65535uL)
					{
						num6 = 65535L;
					}
					((short*)chainTable)[(ushort)(short)i] = (short)num6;
					((int*)ptr5)[(uint)num5] = i;
				}
				((LZ4HC_CCtx_internal*)ptr4)->nextToUpdate = num4;
			}
			return num;
		}
	}
}
