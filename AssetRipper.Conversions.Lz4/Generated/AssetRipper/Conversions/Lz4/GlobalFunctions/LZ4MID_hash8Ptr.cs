namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4MID_hash8Ptr
{
	public unsafe static int Invoke(void* ptr)
	{
		return LZ4MID_hash7.Invoke(LZ4_readLE64.Invoke(ptr));
	}
}
