namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_forceExtDict
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int maxOutputSize, void* dictStart, long dictSize)
	{
		return LZ4_decompress_generic.Invoke(source, dest, compressedSize, maxOutputSize, 0, 2, dest, dictStart, dictSize);
	}
}
