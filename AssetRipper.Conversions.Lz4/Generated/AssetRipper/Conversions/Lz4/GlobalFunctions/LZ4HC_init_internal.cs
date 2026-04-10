using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_init_internal
{
	public unsafe static void Invoke(void* hc4, void* start)
	{
		unchecked
		{
			long num = (long)((LZ4HC_CCtx_internal*)hc4)->end - (long)((LZ4HC_CCtx_internal*)hc4)->prefixStart + (uint)((LZ4HC_CCtx_internal*)hc4)->dictLimit;
			if ((ulong)num > 1073741824uL)
			{
				LZ4HC_clearTables.Invoke(hc4);
				num = 0L;
			}
			num += 65536L;
			((LZ4HC_CCtx_internal*)hc4)->nextToUpdate = (int)num;
			((LZ4HC_CCtx_internal*)hc4)->prefixStart = start;
			((LZ4HC_CCtx_internal*)hc4)->end = start;
			((LZ4HC_CCtx_internal*)hc4)->dictStart = start;
			((LZ4HC_CCtx_internal*)hc4)->dictLimit = (int)num;
			((LZ4HC_CCtx_internal*)hc4)->lowLimit = (int)num;
		}
	}
}
