namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_getIndexOnHash
{
	public unsafe static int Invoke(int h, void* tableBase, int tableType)
	{
		return unchecked(tableType switch
		{
			2 => ((int*)tableBase)[(uint)h], 
			3 => (ushort)((short*)tableBase)[(uint)h], 
			_ => 0, 
		});
	}
}
