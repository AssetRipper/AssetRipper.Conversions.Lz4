using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_setExternalDict
{
	public unsafe static void Invoke(void* ctxPtr, void* newBlock)
	{
		LZ4HC_match_t lZ4HC_match_t = default(LZ4HC_match_t);
		unchecked
		{
			if (((LZ4HC_CCtx_internal*)ctxPtr)->end >= (byte*)((LZ4HC_CCtx_internal*)ctxPtr)->prefixStart + 4)
			{
				LZ4HC_getCLevelParams.Invoke(&lZ4HC_match_t, ((LZ4HC_CCtx_internal*)ctxPtr)->compressionLevel);
				if (lZ4HC_match_t.strat != 0)
				{
					byte* num = (byte*)((LZ4HC_CCtx_internal*)ctxPtr)->end + -3;
					void* ptr = ctxPtr;
					void* ptr2 = num;
					void* ptr3 = ptr;
					void* chainTable = &((LZ4HC_CCtx_internal*)ptr3)->chainTable;
					void* ptr4 = ptr3;
					void* prefixStart = ((LZ4HC_CCtx_internal*)ptr3)->prefixStart;
					int dictLimit = ((LZ4HC_CCtx_internal*)ptr3)->dictLimit;
					int num2 = (int)((long)ptr2 - (long)prefixStart) + dictLimit;
					for (int i = ((LZ4HC_CCtx_internal*)ptr3)->nextToUpdate; (uint)i < (uint)num2; i++)
					{
						int num3 = LZ4HC_hashPtr.Invoke((byte*)prefixStart + (uint)i + (0L - (long)(uint)dictLimit));
						long num4 = (uint)(i - ((int*)ptr4)[(uint)num3]);
						if ((ulong)num4 > 65535uL)
						{
							num4 = 65535L;
						}
						((short*)chainTable)[(ushort)(short)i] = (short)num4;
						((int*)ptr4)[(uint)num3] = i;
					}
					((LZ4HC_CCtx_internal*)ptr3)->nextToUpdate = num2;
				}
			}
			((LZ4HC_CCtx_internal*)ctxPtr)->lowLimit = ((LZ4HC_CCtx_internal*)ctxPtr)->dictLimit;
			((LZ4HC_CCtx_internal*)ctxPtr)->dictStart = ((LZ4HC_CCtx_internal*)ctxPtr)->prefixStart;
			void* end = ((LZ4HC_CCtx_internal*)ctxPtr)->end;
			void* prefixStart2 = ((LZ4HC_CCtx_internal*)ctxPtr)->prefixStart;
			((LZ4HC_CCtx_internal*)ctxPtr)->dictLimit += (int)((long)end - (long)prefixStart2);
			((LZ4HC_CCtx_internal*)ctxPtr)->prefixStart = newBlock;
			((LZ4HC_CCtx_internal*)ctxPtr)->end = newBlock;
			((LZ4HC_CCtx_internal*)ctxPtr)->nextToUpdate = ((LZ4HC_CCtx_internal*)ctxPtr)->dictLimit;
			((LZ4HC_CCtx_internal*)ctxPtr)->dictCtx = null;
		}
	}
}
