using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_loadDictHC
{
	public unsafe static int Invoke(void* LZ4_streamHCPtr, void* dictionary, int dictSize)
	{
		cParams_t cParams_t2 = default(cParams_t);
		cParams_t cParams_t3 = default(cParams_t);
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
			LZ4HC_getCLevelParams.Invoke(&cParams_t3, num2);
			llvm_memcpy_p0_p0_i64.Invoke(&cParams_t2, &cParams_t3, 12L, isVolatile: false);
			LZ4HC_init_internal.Invoke(LZ4_streamHCPtr, ptr);
			((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end = (byte*)ptr + num;
			if (cParams_t2.strat == 0)
			{
				LZ4MID_fillHTable.Invoke(LZ4_streamHCPtr, ptr, num);
			}
			else if (num >= 4)
			{
				LZ4HC_Insert.Invoke(LZ4_streamHCPtr, (byte*)((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->end + -3);
			}
			return num;
		}
	}
}
