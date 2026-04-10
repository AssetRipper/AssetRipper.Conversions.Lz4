using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_hash5
{
	public static int Invoke(long sequence, int tableType)
	{
		int num = InstructionHelper.Select(tableType == 3, 13, 12);
		unchecked
		{
			if (LZ4_isLittleEndian.Invoke() != 0)
			{
				return (int)((sequence << 24) * 889523592379L >>> (int)(uint)(64 - num));
			}
			return (int)((sequence >>> 24) * -7046029288634856825L >>> (int)(uint)(64 - num));
		}
	}
}
