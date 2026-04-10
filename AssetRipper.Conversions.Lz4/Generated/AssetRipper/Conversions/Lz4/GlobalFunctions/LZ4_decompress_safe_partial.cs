namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_partial
{
	public unsafe static int Invoke(void* src, void* dst, int compressedSize, int targetOutputSize, int dstCapacity)
	{
		int num = dstCapacity;
		return LZ4_decompress_generic.Invoke(src, dst, compressedSize, (targetOutputSize >= num) ? num : targetOutputSize, 1, 0, dst, null, 0L);
	}
}
