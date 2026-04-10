namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_resetStreamState
{
	public unsafe static int Invoke(void* state, void* inputBuffer)
	{
		LZ4_resetStream.Invoke(state);
		return 0;
	}
}
