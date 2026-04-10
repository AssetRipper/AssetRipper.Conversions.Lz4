namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_partial_usingDict
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int targetOutputSize, int dstCapacity, void* dictStart, int dictSize)
	{
		if (dictSize == 0)
		{
			return LZ4_decompress_safe_partial.Invoke(source, dest, compressedSize, targetOutputSize, dstCapacity);
		}
		if (unchecked((byte*)dictStart) + dictSize == dest)
		{
			if (dictSize >= 65535)
			{
				return LZ4_decompress_safe_partial_withPrefix64k.Invoke(source, dest, compressedSize, targetOutputSize, dstCapacity);
			}
			return LZ4_decompress_safe_partial_withSmallPrefix.Invoke(source, dest, compressedSize, targetOutputSize, dstCapacity, dictSize);
		}
		return LZ4_decompress_safe_partial_forceExtDict.Invoke(source, dest, compressedSize, targetOutputSize, dstCapacity, dictStart, dictSize);
	}
}
