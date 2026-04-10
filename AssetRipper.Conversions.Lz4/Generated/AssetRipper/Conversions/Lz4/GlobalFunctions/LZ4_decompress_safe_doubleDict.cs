namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_doubleDict
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int maxOutputSize, long prefixSize, void* dictStart, long dictSize)
	{
		return LZ4_decompress_generic.Invoke(source, dest, compressedSize, maxOutputSize, 0, 2, unchecked((byte*)dest + -prefixSize), dictStart, dictSize);
	}
}
