namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_withPrefix64k
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int maxOutputSize)
	{
		return LZ4_decompress_generic.Invoke(source, dest, compressedSize, maxOutputSize, 0, 1, unchecked((byte*)dest) + -65536, null, 0L);
	}
}
