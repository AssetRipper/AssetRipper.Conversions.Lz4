namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decompress_safe_partial_forceExtDict
{
	public unsafe static int Invoke(void* source, void* dest, int compressedSize, int targetOutputSize, int dstCapacity, void* dictStart, long dictSize)
	{
		int num = dstCapacity;
		return LZ4_decompress_generic.Invoke(source, dest, compressedSize, (targetOutputSize >= num) ? num : targetOutputSize, 1, 2, dest, dictStart, dictSize);
	}
}
