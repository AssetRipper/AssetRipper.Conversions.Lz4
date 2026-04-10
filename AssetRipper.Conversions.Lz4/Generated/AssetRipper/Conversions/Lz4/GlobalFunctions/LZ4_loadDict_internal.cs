using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_loadDict_internal
{
	public unsafe static int Invoke(void* LZ4_dict, void* dictionary, int dictSize, [MangledName("_ld")] int ld)
	{
		void* ptr = dictionary;
		unchecked
		{
			void* ptr2 = (byte*)ptr + dictSize;
			LZ4_resetStream.Invoke(LZ4_dict);
			((LZ4_stream_t_internal*)LZ4_dict)->currentOffset += 65536;
			if (dictSize < 8)
			{
				return 0;
			}
			if ((long)ptr2 - (long)ptr > 65536L)
			{
				ptr = (byte*)ptr2 + -65536;
			}
			((LZ4_stream_t_internal*)LZ4_dict)->dictionary = ptr;
			((LZ4_stream_t_internal*)LZ4_dict)->dictSize = (int)((long)ptr2 - (long)ptr);
			((LZ4_stream_t_internal*)LZ4_dict)->tableType = 2;
			int num = ((LZ4_stream_t_internal*)LZ4_dict)->currentOffset - ((LZ4_stream_t_internal*)LZ4_dict)->dictSize;
			while (ptr <= (byte*)ptr2 + -8)
			{
				LZ4_putIndexOnHash.Invoke(num, LZ4_hashPosition.Invoke(ptr, 2), &((LZ4_stream_t_internal*)LZ4_dict)->hashTable, 2);
				ptr = (byte*)ptr + 3;
				num += 3;
			}
			if (ld == 1)
			{
				ptr = ((LZ4_stream_t_internal*)LZ4_dict)->dictionary;
				num = ((LZ4_stream_t_internal*)LZ4_dict)->currentOffset - ((LZ4_stream_t_internal*)LZ4_dict)->dictSize;
				while (ptr <= (byte*)ptr2 + -8)
				{
					int h = LZ4_hashPosition.Invoke(ptr, 2);
					int num2 = ((LZ4_stream_t_internal*)LZ4_dict)->currentOffset - 65536;
					if ((uint)LZ4_getIndexOnHash.Invoke(h, &((LZ4_stream_t_internal*)LZ4_dict)->hashTable, 2) <= (uint)num2)
					{
						LZ4_putIndexOnHash.Invoke(num, h, &((LZ4_stream_t_internal*)LZ4_dict)->hashTable, 2);
					}
					ptr = (byte*)ptr + 1;
					num++;
				}
			}
			return ((LZ4_stream_t_internal*)LZ4_dict)->dictSize;
		}
	}
}
