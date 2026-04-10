using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_renormDictT
{
	public unsafe static void Invoke(void* LZ4_dict, int nextSize)
	{
		unchecked
		{
			if ((uint)(((LZ4_stream_t_internal*)LZ4_dict)->currentOffset + nextSize) <= 2147483648u)
			{
				return;
			}
			int num = ((LZ4_stream_t_internal*)LZ4_dict)->currentOffset - 65536;
			void* ptr = (byte*)((LZ4_stream_t_internal*)LZ4_dict)->dictionary + (uint)((LZ4_stream_t_internal*)LZ4_dict)->dictSize;
			for (int i = 0; i < 4096; i = checked(i + 1))
			{
				if ((uint)((int*)(&((LZ4_stream_t_internal*)LZ4_dict)->hashTable))[i] < (uint)num)
				{
					((int*)(&((LZ4_stream_t_internal*)LZ4_dict)->hashTable))[i] = 0;
				}
				else
				{
					((int*)(&((LZ4_stream_t_internal*)LZ4_dict)->hashTable))[i] -= num;
				}
			}
			((LZ4_stream_t_internal*)LZ4_dict)->currentOffset = 65536;
			if ((uint)((LZ4_stream_t_internal*)LZ4_dict)->dictSize > 65536u)
			{
				((LZ4_stream_t_internal*)LZ4_dict)->dictSize = 65536;
			}
			((LZ4_stream_t_internal*)LZ4_dict)->dictionary = (byte*)ptr + (0L - (long)(uint)((LZ4_stream_t_internal*)LZ4_dict)->dictSize);
		}
	}
}
