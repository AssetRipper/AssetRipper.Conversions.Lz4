using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_setExternalDict
{
	public unsafe static void Invoke(void* ctxPtr, void* newBlock)
	{
		cParams_t cParams_t2 = default(cParams_t);
		unchecked
		{
			if (((LZ4HC_CCtx_internal*)ctxPtr)->end >= (byte*)((LZ4HC_CCtx_internal*)ctxPtr)->prefixStart + 4)
			{
				LZ4HC_getCLevelParams.Invoke(&cParams_t2, ((LZ4HC_CCtx_internal*)ctxPtr)->compressionLevel);
				if (cParams_t2.strat != 0)
				{
					LZ4HC_Insert.Invoke(ctxPtr, (byte*)((LZ4HC_CCtx_internal*)ctxPtr)->end + -3);
				}
			}
			((LZ4HC_CCtx_internal*)ctxPtr)->lowLimit = ((LZ4HC_CCtx_internal*)ctxPtr)->dictLimit;
			((LZ4HC_CCtx_internal*)ctxPtr)->dictStart = ((LZ4HC_CCtx_internal*)ctxPtr)->prefixStart;
			void* end = ((LZ4HC_CCtx_internal*)ctxPtr)->end;
			void* prefixStart = ((LZ4HC_CCtx_internal*)ctxPtr)->prefixStart;
			((LZ4HC_CCtx_internal*)ctxPtr)->dictLimit += (int)((long)end - (long)prefixStart);
			((LZ4HC_CCtx_internal*)ctxPtr)->prefixStart = newBlock;
			((LZ4HC_CCtx_internal*)ctxPtr)->end = newBlock;
			((LZ4HC_CCtx_internal*)ctxPtr)->nextToUpdate = ((LZ4HC_CCtx_internal*)ctxPtr)->dictLimit;
			((LZ4HC_CCtx_internal*)ctxPtr)->dictCtx = null;
		}
	}
}
