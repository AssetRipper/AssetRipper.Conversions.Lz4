namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int maxDecompressedSize)
	{
		return LZ4_decompress_generic.Invoke(source, dest, compressedSize, maxDecompressedSize, 0, 0, dest, null, 0L);
	}
}
