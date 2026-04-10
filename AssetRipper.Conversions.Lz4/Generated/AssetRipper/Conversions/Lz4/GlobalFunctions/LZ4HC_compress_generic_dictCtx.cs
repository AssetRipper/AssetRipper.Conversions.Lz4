using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_compress_generic_dictCtx
{
	public unsafe static int Invoke(void* ctx, void* src, void* dst, void* srcSizePtr, int dstCapacity, int cLevel, int limit)
	{
		unchecked
		{
			long num = (long)((LZ4HC_CCtx_internal*)ctx)->end - (long)((LZ4HC_CCtx_internal*)ctx)->prefixStart + (uint)(((LZ4HC_CCtx_internal*)ctx)->dictLimit - ((LZ4HC_CCtx_internal*)ctx)->lowLimit);
			if ((ulong)num >= 65536uL)
			{
				((LZ4HC_CCtx_internal*)ctx)->dictCtx = null;
				return LZ4HC_compress_generic_noDictCtx.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, cLevel, limit);
			}
			if (num == 0L && *(int*)srcSizePtr > 4096 && isStateCompatible.Invoke(ctx, ((LZ4HC_CCtx_internal*)ctx)->dictCtx) != 0)
			{
				llvm_memcpy_p0_p0_i64.Invoke(ctx, ((LZ4HC_CCtx_internal*)ctx)->dictCtx, 262192L, isVolatile: false);
				LZ4HC_setExternalDict.Invoke(ctx, src);
				((LZ4HC_CCtx_internal*)ctx)->compressionLevel = (short)cLevel;
				return LZ4HC_compress_generic_noDictCtx.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, cLevel, limit);
			}
			return LZ4HC_compress_generic_internal.Invoke(ctx, src, dst, srcSizePtr, dstCapacity, cLevel, limit, 1);
		}
	}
}
