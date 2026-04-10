namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_partial_withSmallPrefix
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int targetOutputSize, int dstCapacity, long prefixSize)
	{
		int num = dstCapacity;
		return LZ4_decompress_generic.Invoke(source, dest, compressedSize, (targetOutputSize >= num) ? num : targetOutputSize, 1, 0, unchecked((byte*)dest + -prefixSize), null, 0L);
	}
}
