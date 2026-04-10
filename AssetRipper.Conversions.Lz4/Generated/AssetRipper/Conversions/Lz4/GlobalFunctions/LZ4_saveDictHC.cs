using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_saveDictHC
{
	public unsafe static int Invoke(void* LZ4_streamHCPtr, void* safeBuffer, int dictSize)
	{
		int num = dictSize;
		unchecked
		{
			int num2 = (int)((long)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end - (long)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->prefixStart);
			if (num > 65536)
			{
				num = 65536;
			}
			if (num < 4)
			{
				num = 0;
			}
			if (num > num2)
			{
				num = num2;
			}
			if (safeBuffer != null)
			{
			}
			if (num > 0)
			{
				llvm_memmove_p0_p0_i64.Invoke(safeBuffer, (byte*)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end + -num, num, isVolatile: false);
			}
			int num3 = (int)((long)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end - (long)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->prefixStart) + ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictLimit;
			((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end = ((safeBuffer != null) ? ((byte*)safeBuffer + num) : null);
			((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->prefixStart = safeBuffer;
			((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictLimit = num3 - num;
			((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->lowLimit = num3 - num;
			((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictStart = ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->prefixStart;
			if ((uint)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->nextToUpdate < (uint)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictLimit)
			{
				((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->nextToUpdate = ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictLimit;
			}
			return num;
		}
	}
}
