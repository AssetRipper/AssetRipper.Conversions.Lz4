namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_loadDict
{
	public unsafe static int Invoke(void* LZ4_dict, void* dictionary, int dictSize)
	{
		return LZ4_loadDict_internal.Invoke(LZ4_dict, dictionary, dictSize, 0);
	}
}
