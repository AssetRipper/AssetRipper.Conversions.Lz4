namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compressHC2_continue
{
	public unsafe static int Invoke(void* LZ4HC_Data, void* src, void* dst, int srcSize, int cLevel)
	{
		int num = srcSize;
		return LZ4HC_compress_generic.Invoke(LZ4HC_Data, src, dst, &num, 0, cLevel, 0);
	}
}
