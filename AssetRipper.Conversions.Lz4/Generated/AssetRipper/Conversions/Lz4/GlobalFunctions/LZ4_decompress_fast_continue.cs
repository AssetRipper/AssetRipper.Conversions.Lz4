using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_fast_continue
{
	public unsafe static int Invoke(void* LZ4_streamDecode, void* source, void* dest, int originalSize)
	{
		unchecked
		{
			int num;
			if (((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize == 0L)
			{
				num = LZ4_decompress_fast.Invoke(source, dest, originalSize);
				if (num <= 0)
				{
					return num;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize = originalSize;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd = (byte*)dest + originalSize;
			}
			else if (((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd == dest)
			{
				num = LZ4_decompress_unsafe_generic.Invoke(dictSize: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize, dictStart: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict, istart: source, ostart: dest, decompressedSize: originalSize, prefixSize: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize);
				if (num <= 0)
				{
					return num;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize += originalSize;
				void** prefixEnd = &((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd;
				*prefixEnd = (byte*)(*prefixEnd) + originalSize;
			}
			else
			{
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize = ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict = (byte*)((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd + -((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize;
				num = LZ4_decompress_fast_extDict.Invoke(dictSize: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize, source: source, dest: dest, originalSize: originalSize, dictStart: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict);
				if (num <= 0)
				{
					return num;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize = originalSize;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd = (byte*)dest + originalSize;
			}
			return num;
		}
	}
}
