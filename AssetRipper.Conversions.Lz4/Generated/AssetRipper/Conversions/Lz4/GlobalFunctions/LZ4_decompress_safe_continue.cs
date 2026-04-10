using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_continue
{
	public unsafe static int Invoke(void* LZ4_streamDecode, void* source, void* dest, int compressedSize, int maxOutputSize)
	{
		unchecked
		{
			int num;
			if (((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize == 0L)
			{
				num = LZ4_decompress_safe.Invoke(source, dest, compressedSize, maxOutputSize);
				if (num <= 0)
				{
					return num;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize = num;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd = (byte*)dest + num;
			}
			else if (((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd == dest)
			{
				num = (((ulong)((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize < 65535uL) ? ((((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize != 0L) ? LZ4_decompress_safe_doubleDict.Invoke(dictSize: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize, dictStart: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict, source: source, dest: dest, compressedSize: compressedSize, maxOutputSize: maxOutputSize, prefixSize: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize) : LZ4_decompress_safe_withSmallPrefix.Invoke(source, dest, compressedSize, maxOutputSize, ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize)) : LZ4_decompress_safe_withPrefix64k.Invoke(source, dest, compressedSize, maxOutputSize));
				if (num <= 0)
				{
					return num;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize += num;
				int num2 = num;
				void** prefixEnd = &((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd;
				*prefixEnd = (byte*)(*prefixEnd) + num2;
			}
			else
			{
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize = ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict = (byte*)((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd + -((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize;
				num = LZ4_decompress_safe_forceExtDict.Invoke(dictSize: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->extDictSize, source: source, dest: dest, compressedSize: compressedSize, maxOutputSize: maxOutputSize, dictStart: ((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->externalDict);
				if (num <= 0)
				{
					return num;
				}
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixSize = num;
				((LZ4_streamDecode_t_internal*)LZ4_streamDecode)->prefixEnd = (byte*)dest + num;
			}
			return num;
		}
	}
}
