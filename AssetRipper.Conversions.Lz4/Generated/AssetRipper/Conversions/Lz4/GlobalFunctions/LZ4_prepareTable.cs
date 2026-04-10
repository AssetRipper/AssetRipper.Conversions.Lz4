using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_prepareTable
{
	public unsafe static void Invoke(void* cctx, int inputSize, int tableType)
	{
		unchecked
		{
			if (((LZ4_stream_t_internal*)cctx)->tableType != 0 && (((LZ4_stream_t_internal*)cctx)->tableType != tableType || (tableType == 3 && (uint)(((LZ4_stream_t_internal*)cctx)->currentOffset + inputSize) >= 65535u) || (tableType == 2 && (uint)((LZ4_stream_t_internal*)cctx)->currentOffset > 1073741824u) || tableType == 1 || inputSize >= 4096))
			{
				llvm_memset_p0_i64.Invoke(&((LZ4_stream_t_internal*)cctx)->hashTable, 0, 16384L, isVolatile: false);
				((LZ4_stream_t_internal*)cctx)->currentOffset = 0;
				((LZ4_stream_t_internal*)cctx)->tableType = 0;
			}
			if (((LZ4_stream_t_internal*)cctx)->currentOffset != 0 && tableType == 2)
			{
				((LZ4_stream_t_internal*)cctx)->currentOffset += 65536;
			}
			((LZ4_stream_t_internal*)cctx)->dictCtx = null;
			((LZ4_stream_t_internal*)cctx)->dictionary = null;
			((LZ4_stream_t_internal*)cctx)->dictSize = 0;
		}
	}
}
