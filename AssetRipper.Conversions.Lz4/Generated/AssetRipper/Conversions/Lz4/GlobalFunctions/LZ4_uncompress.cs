namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_uncompress
{
	public unsafe static int Invoke(void* source, void* dest, int outputSize)
	{
		return LZ4_decompress_fast.Invoke(source, dest, outputSize);
	}
}
