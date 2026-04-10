namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_getPositionOnHash
{
	public unsafe static void* Invoke(int h, void* tableBase, int tableType)
	{
		return unchecked(((void**)tableBase)[(uint)h]);
	}
}
