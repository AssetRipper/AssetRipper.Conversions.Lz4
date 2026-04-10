namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_decoderRingBufferSize
{
	public static int Invoke(int maxBlockSize)
	{
		int num = maxBlockSize;
		if (num < 0)
		{
			return 0;
		}
		if (num > 2113929216)
		{
			return 0;
		}
		if (num < 16)
		{
			num = 16;
		}
		return 65550 + num;
	}
}
