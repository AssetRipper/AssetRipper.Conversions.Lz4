namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4HC_hashPtr
{
	public unsafe static int Invoke(void* ptr)
	{
		return unchecked(LZ4_read32_2.Invoke(ptr) * -1640531535) >>> 17;
	}
}
