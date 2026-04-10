using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_forceExtDict
{
	public unsafe static int Invoke(void* LZ4_dict, void* source, void* dest, int srcSize)
	{
		LZ4_renormDictT.Invoke(LZ4_dict, srcSize);
		unchecked
		{
			int result = (((uint)((LZ4_stream_t_internal*)LZ4_dict)->dictSize >= 65536u || (uint)((LZ4_stream_t_internal*)LZ4_dict)->dictSize >= (uint)((LZ4_stream_t_internal*)LZ4_dict)->currentOffset) ? LZ4_compress_generic.Invoke(LZ4_dict, source, dest, srcSize, null, 0, 0, 2, 2, 0, 1) : LZ4_compress_generic.Invoke(LZ4_dict, source, dest, srcSize, null, 0, 0, 2, 2, 1, 1));
			((LZ4_stream_t_internal*)LZ4_dict)->dictionary = source;
			((LZ4_stream_t_internal*)LZ4_dict)->dictSize = srcSize;
			return result;
		}
	}
}
