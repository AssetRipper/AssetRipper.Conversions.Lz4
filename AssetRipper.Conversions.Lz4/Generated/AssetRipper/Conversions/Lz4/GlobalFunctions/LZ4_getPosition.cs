namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_getPosition
{
	public unsafe static void* Invoke(void* p, void* tableBase, int tableType)
	{
		return LZ4_getPositionOnHash.Invoke(LZ4_hashPosition.Invoke(p, tableType), tableBase, tableType);
	}
}
