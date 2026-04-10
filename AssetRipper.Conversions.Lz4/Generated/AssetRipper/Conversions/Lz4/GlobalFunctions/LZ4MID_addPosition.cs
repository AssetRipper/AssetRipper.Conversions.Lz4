namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4MID_addPosition
{
	public unsafe static void Invoke(void* hTable, int hValue, int index)
	{
		unchecked(((int*)hTable)[(uint)hValue]) = index;
	}
}
