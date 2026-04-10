namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_sequencePrice
{
	public static int Invoke(int litlen, int mlen)
	{
		int num = 3 + LZ4HC_literalsPrice.Invoke(litlen);
		if (mlen >= 19)
		{
			num += 1 + unchecked(checked(mlen - 19) / 255);
		}
		return num;
	}
}
