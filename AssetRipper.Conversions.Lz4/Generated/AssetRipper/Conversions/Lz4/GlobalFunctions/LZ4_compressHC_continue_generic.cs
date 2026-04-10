using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compressHC_continue_generic
{
	public unsafe static int Invoke(void* LZ4_streamHCPtr, void* src, void* dst, void* srcSizePtr, int dstCapacity, int limit)
	{
		unchecked
		{
			if (((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->prefixStart == null)
			{
				LZ4HC_init_internal.Invoke(LZ4_streamHCPtr, src);
			}
			if ((ulong)((long)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end - (long)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->prefixStart + (uint)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictLimit) > 2147483648uL)
			{
				long num = (long)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end - (long)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->prefixStart;
				if ((ulong)num > 65536uL)
				{
					num = 65536L;
				}
				LZ4_loadDictHC.Invoke(LZ4_streamHCPtr, (byte*)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end + -num, (int)num);
			}
			if (src != ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end)
			{
				LZ4HC_setExternalDict.Invoke(LZ4_streamHCPtr, src);
			}
			void* ptr = (byte*)src + *(int*)srcSizePtr;
			void* dictStart = ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictStart;
			void* ptr2 = (byte*)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictStart + (uint)(((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictLimit - ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->lowLimit);
			if (ptr > dictStart && src < ptr2)
			{
				if (ptr > ptr2)
				{
					ptr = ptr2;
				}
				void* intPtr = ptr;
				void* dictStart2 = ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictStart;
				((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->lowLimit += (int)((long)intPtr - (long)dictStart2);
				int num2 = (int)((long)ptr - (long)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictStart);
				void** dictStart3 = &((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictStart;
				*dictStart3 = (byte*)(*dictStart3) + (uint)num2;
				if ((uint)(((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictLimit - ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->lowLimit) < 4u)
				{
					((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->lowLimit = ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictLimit;
					((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->dictStart = ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->prefixStart;
				}
			}
			return LZ4HC_compress_generic.Invoke(LZ4_streamHCPtr, src, dst, srcSizePtr, dstCapacity, ((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->compressionLevel, limit);
		}
	}
}
