namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_hashPosition
{
	public unsafe static int Invoke(void* p, int tableType)
	{
		if (tableType != 3)
		{
			return LZ4_hash5.Invoke(LZ4_read_ARCH.Invoke(p), tableType);
		}
		return LZ4_hash4.Invoke(LZ4_read32.Invoke(p), tableType);
	}
}
