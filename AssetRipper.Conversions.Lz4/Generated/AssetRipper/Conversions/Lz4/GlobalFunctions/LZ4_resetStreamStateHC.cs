namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_resetStreamStateHC
{
	public unsafe static int Invoke(void* state, void* inputBuffer)
	{
		void* ptr = LZ4_initStreamHC.Invoke(state, 262200L);
		if (ptr == null)
		{
			return 1;
		}
		LZ4HC_init_internal.Invoke(ptr, inputBuffer);
		return 0;
	}
}
