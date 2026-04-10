using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_setStreamDecode
{
	public unsafe static int Invoke(void* LZ4_streamDecode, void* dictionary, int dictSize)
	{
		unchecked
		{
			((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize = dictSize;
			if (dictSize != 0)
			{
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd = (byte*)dictionary + dictSize;
			}
			else
			{
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd = dictionary;
			}
			((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict = null;
			((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize = 0L;
			return 1;
		}
	}
}
