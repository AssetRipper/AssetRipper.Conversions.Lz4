using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_resetStreamHC_fast
{
	public unsafe static void Invoke(void* LZ4_streamHCPtr, int compressionLevel)
	{
		unchecked
		{
			if (((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dirty != 0)
			{
				LZ4_initStreamHC.Invoke(LZ4_streamHCPtr, 262200L);
			}
			else
			{
				void* end = ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end;
				void* prefixStart = ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->prefixStart;
				((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictLimit += (int)((long)end - (long)prefixStart);
				((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->prefixStart = null;
				((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end = null;
				((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictCtx = null;
			}
			LZ4_setCompressionLevel.Invoke(LZ4_streamHCPtr, compressionLevel);
		}
	}
}
