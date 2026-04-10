namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_continue
{
	public unsafe static int Invoke(void* LZ4_stream, void* source, void* dest, int inputSize)
	{
		return LZ4_compress_fast_continue.Invoke(LZ4_stream, source, dest, inputSize, LZ4_compressBound.Invoke(inputSize), 1);
	}
}
