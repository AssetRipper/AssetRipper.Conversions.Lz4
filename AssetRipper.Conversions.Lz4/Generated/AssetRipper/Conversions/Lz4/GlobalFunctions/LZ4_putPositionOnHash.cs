namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_putPositionOnHash
{
	public unsafe static void Invoke(void* p, int h, void* tableBase, int tableType)
	{
		*unchecked((void**)((byte*)tableBase + (nint)(uint)h * (nint)sizeof(void*))) = p;
	}
}
