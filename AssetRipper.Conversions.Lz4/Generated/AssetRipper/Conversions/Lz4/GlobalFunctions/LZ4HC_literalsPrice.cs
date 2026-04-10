namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_literalsPrice
{
	public static int Invoke(int litlen)
	{
		int num = litlen;
		if (litlen >= 15)
		{
			num += 1 + unchecked(checked(litlen - 15) / 255);
		}
		return num;
	}
}
