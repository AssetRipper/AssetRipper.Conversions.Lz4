namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_limitedOutput
{
	public unsafe static int Invoke(void* source, void* dest, int inputSize, int maxOutputSize)
	{
		return LZ4_compress_default.Invoke(source, dest, inputSize, maxOutputSize);
	}
}
