namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_createHC
{
	public unsafe static void* Invoke(void* inputBuffer)
	{
		void* ptr = LZ4_createStreamHC.Invoke();
		if (ptr == null)
		{
			return null;
		}
		LZ4HC_init_internal.Invoke(ptr, inputBuffer);
		return ptr;
	}
}
