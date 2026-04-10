namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_putPosition
{
	public unsafe static void Invoke(void* p, void* tableBase, int tableType)
	{
		LZ4_putPositionOnHash.Invoke(p, LZ4_hashPosition.Invoke(p, tableType), tableBase, tableType);
	}
}
