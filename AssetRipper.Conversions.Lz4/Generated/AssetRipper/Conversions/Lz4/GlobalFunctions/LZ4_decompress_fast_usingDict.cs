namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_fast_usingDict
{
	public unsafe static int Invoke(void* source, void* dest, int originalSize, void* dictStart, int dictSize)
	{
		if (dictSize == 0 || unchecked((byte*)dictStart) + dictSize == dest)
		{
			return LZ4_decompress_unsafe_generic.Invoke(source, dest, originalSize, dictSize, null, 0L);
		}
		return LZ4_decompress_fast_extDict.Invoke(source, dest, originalSize, dictStart, dictSize);
	}
}
