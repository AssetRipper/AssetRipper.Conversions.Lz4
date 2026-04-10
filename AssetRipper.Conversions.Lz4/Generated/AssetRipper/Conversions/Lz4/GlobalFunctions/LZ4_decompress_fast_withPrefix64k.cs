namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_fast_withPrefix64k
{
	public unsafe static int Invoke(void* source, void* dest, int originalSize)
	{
		return LZ4_decompress_unsafe_generic.Invoke(source, dest, originalSize, 65536L, null, 0L);
	}
}
