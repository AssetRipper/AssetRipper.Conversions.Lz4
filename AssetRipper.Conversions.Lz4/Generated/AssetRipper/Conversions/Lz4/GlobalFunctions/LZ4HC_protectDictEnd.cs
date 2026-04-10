namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_protectDictEnd
{
	public static int Invoke(int dictLimit, int matchIndex)
	{
		return (unchecked((uint)(dictLimit - 1 - matchIndex)) >= 3u) ? 1 : 0;
	}
}
