namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_create
{
	public unsafe static void* Invoke(void* inputBuffer)
	{
		return LZ4_createStream.Invoke();
	}
}
