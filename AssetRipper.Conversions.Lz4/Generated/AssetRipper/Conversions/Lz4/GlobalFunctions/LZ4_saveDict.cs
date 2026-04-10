using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_saveDict
{
	public unsafe static int Invoke(void* LZ4_dict, void* safeBuffer, int dictSize)
	{
		int num = dictSize;
		unchecked
		{
			if ((uint)num > 65536u)
			{
				num = 65536;
			}
			if ((uint)num > (uint)((LZ4_stream_t_internal*)LZ4_dict)->dictSize)
			{
				num = ((LZ4_stream_t_internal*)LZ4_dict)->dictSize;
			}
			if (safeBuffer != null)
			{
			}
			if (num > 0)
			{
				llvm_memmove_p0_p0_i64.Invoke(safeBuffer, (byte*)((LZ4_stream_t_internal*)LZ4_dict)->dictionary + (uint)((LZ4_stream_t_internal*)LZ4_dict)->dictSize + -num, num, isVolatile: false);
			}
			((LZ4_stream_t_internal*)LZ4_dict)->dictionary = safeBuffer;
			((LZ4_stream_t_internal*)LZ4_dict)->dictSize = num;
			return num;
		}
	}
}
