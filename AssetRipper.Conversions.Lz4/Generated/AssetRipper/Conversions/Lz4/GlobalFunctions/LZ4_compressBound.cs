namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compressBound
{
	public static int Invoke(int isize)
	{
		return (unchecked((uint)isize) <= 2113929216u) ? (isize + unchecked(isize / 255) + 16) : 0;
	}
}
