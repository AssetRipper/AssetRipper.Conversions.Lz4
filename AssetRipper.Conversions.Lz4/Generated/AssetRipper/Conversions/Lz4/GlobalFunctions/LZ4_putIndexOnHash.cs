namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_putIndexOnHash
{
	public unsafe static void Invoke(int idx, int h, void* tableBase, int tableType)
	{
		unchecked
		{
			switch (tableType)
			{
			case 0:
			case 1:
				break;
			case 2:
				((int*)tableBase)[(uint)h] = idx;
				break;
			case 3:
				((short*)tableBase)[(uint)h] = (short)idx;
				break;
			}
		}
	}
}
