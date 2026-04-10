namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4MID_hash4
{
	public static int Invoke(int v)
	{
		return unchecked(v * -1640531535) >>> 18;
	}
}
