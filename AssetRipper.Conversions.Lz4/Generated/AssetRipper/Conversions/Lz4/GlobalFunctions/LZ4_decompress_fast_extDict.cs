namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_fast_extDict
{
	public unsafe static int Invoke(void* source, void* dest, int originalSize, void* dictStart, long dictSize)
	{
		return LZ4_decompress_unsafe_generic.Invoke(source, dest, originalSize, 0L, dictStart, dictSize);
	}
}
