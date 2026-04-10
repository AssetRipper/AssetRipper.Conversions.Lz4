namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_hash4
{
	public static int Invoke(int sequence, int tableType)
	{
		unchecked
		{
			if (tableType == 3)
			{
				return sequence * -1640531535 >>> 19;
			}
			return sequence * -1640531535 >>> 20;
		}
	}
}
