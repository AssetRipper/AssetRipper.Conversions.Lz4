namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_isAligned
{
	public unsafe static int Invoke(void* ptr, long alignment)
	{
		return (unchecked((ulong)ptr & (ulong)(alignment - 1L)) == 0L) ? 1 : 0;
	}
}
