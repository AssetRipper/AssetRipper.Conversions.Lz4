using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_resetStream_fast
{
	public unsafe static void Invoke(void* ctx)
	{
		int num = 2;
		int num2 = 0;
		unchecked
		{
			if (((LZ4_stream_t_internal*)ctx)->tableType != 0 && (((LZ4_stream_t_internal*)ctx)->tableType != num || (num == 3 && (uint)(((LZ4_stream_t_internal*)ctx)->currentOffset + num2) >= 65535u) || (num == 2 && (uint)((LZ4_stream_t_internal*)ctx)->currentOffset > 1073741824u) || num == 1 || num2 >= 4096))
			{
				llvm_memset_p0_i64.Invoke(ctx, 0, 16384L, isVolatile: false);
				((LZ4_stream_t_internal*)ctx)->currentOffset = 0;
				((LZ4_stream_t_internal*)ctx)->tableType = 0;
			}
			if (((LZ4_stream_t_internal*)ctx)->currentOffset != 0 && num == 2)
			{
				((LZ4_stream_t_internal*)ctx)->currentOffset += 65536;
			}
			((LZ4_stream_t_internal*)ctx)->dictCtx = null;
			((LZ4_stream_t_internal*)ctx)->dictionary = null;
			((LZ4_stream_t_internal*)ctx)->dictSize = 0;
		}
	}
}
