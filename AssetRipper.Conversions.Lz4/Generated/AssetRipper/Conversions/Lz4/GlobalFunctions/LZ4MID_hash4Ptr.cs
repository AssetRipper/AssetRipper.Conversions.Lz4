namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4MID_hash4Ptr
{
	public unsafe static int Invoke(void* ptr)
	{
		return LZ4MID_hash4.Invoke(LZ4_read32_7.Invoke(ptr));
	}
}
