namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_uncompress_unknownOutputSize
{
	public unsafe static int Invoke(void* source, void* dest, int isize, int maxOutputSize)
	{
		return LZ4_decompress_safe.Invoke(source, dest, isize, maxOutputSize);
	}
}
