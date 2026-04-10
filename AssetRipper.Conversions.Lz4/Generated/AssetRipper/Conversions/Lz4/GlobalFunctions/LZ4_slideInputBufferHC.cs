using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_slideInputBufferHC
{
	public unsafe static void* Invoke(void* LZ4HC_Data)
	{
		unchecked
		{
			byte* num = (byte*)((LZ4HC_CCtx_internal*)LZ4HC_Data)->prefixStart + (0L - (long)(uint)((LZ4HC_CCtx_internal*)LZ4HC_Data)->dictLimit) + (uint)((LZ4HC_CCtx_internal*)LZ4HC_Data)->lowLimit;
			LZ4_resetStreamHC_fast.Invoke(LZ4HC_Data, ((LZ4HC_CCtx_internal*)LZ4HC_Data)->compressionLevel);
			return num;
		}
	}
}
