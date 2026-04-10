namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_withSmallPrefix
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int maxOutputSize, long prefixSize)
	{
		return LZ4_decompress_generic.Invoke(source, dest, compressedSize, maxOutputSize, 0, 0, unchecked((byte*)dest + -prefixSize), null, 0L);
	}
}
