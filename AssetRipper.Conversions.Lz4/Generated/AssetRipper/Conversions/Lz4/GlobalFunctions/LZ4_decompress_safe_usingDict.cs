namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_usingDict
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int maxOutputSize, void* dictStart, int dictSize)
	{
		if (dictSize == 0)
		{
			return LZ4_decompress_safe.Invoke(source, dest, compressedSize, maxOutputSize);
		}
		if (unchecked((byte*)dictStart) + dictSize == dest)
		{
			if (dictSize >= 65535)
			{
				return LZ4_decompress_safe_withPrefix64k.Invoke(source, dest, compressedSize, maxOutputSize);
			}
			return LZ4_decompress_safe_withSmallPrefix.Invoke(source, dest, compressedSize, maxOutputSize, dictSize);
		}
		return LZ4_decompress_safe_forceExtDict.Invoke(source, dest, compressedSize, maxOutputSize, dictStart, dictSize);
	}
}
