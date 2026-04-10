using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_fast_extState_fastReset
{
	public unsafe static int Invoke(void* state, void* src, void* dst, int srcSize, int dstCapacity, int acceleration)
	{
		int num = acceleration;
		if (num < 1)
		{
			num = 1;
		}
		if (num > 65537)
		{
			num = 65537;
		}
		unchecked
		{
			if (dstCapacity >= LZ4_compressBound.Invoke(srcSize))
			{
				if (srcSize < 65547)
				{
					LZ4_prepareTable.Invoke(state, srcSize, 3);
					if (((LZ4_stream_t_internal*)state)->currentOffset != 0)
					{
						return LZ4_compress_generic.Invoke(state, src, dst, srcSize, null, 0, 0, 3, 0, 1, num);
					}
					return LZ4_compress_generic.Invoke(state, src, dst, srcSize, null, 0, 0, 3, 0, 0, num);
				}
				LZ4_prepareTable.Invoke(state, srcSize, 2);
				return LZ4_compress_generic.Invoke(state, src, dst, srcSize, null, 0, 0, 2, 0, 0, num);
			}
			if (srcSize < 65547)
			{
				LZ4_prepareTable.Invoke(state, srcSize, 3);
				if (((LZ4_stream_t_internal*)state)->currentOffset != 0)
				{
					return LZ4_compress_generic.Invoke(state, src, dst, srcSize, null, dstCapacity, 1, 3, 0, 1, num);
				}
				return LZ4_compress_generic.Invoke(state, src, dst, srcSize, null, dstCapacity, 1, 3, 0, 0, num);
			}
			LZ4_prepareTable.Invoke(state, srcSize, 2);
			return LZ4_compress_generic.Invoke(state, src, dst, srcSize, null, dstCapacity, 1, 2, 0, 0, num);
		}
	}
}
