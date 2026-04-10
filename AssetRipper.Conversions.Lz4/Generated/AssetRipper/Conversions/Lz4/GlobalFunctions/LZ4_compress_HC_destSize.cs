namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_compress_HC_destSize
{
	public unsafe static int Invoke(void* state, void* source, void* dest, void* sourceSizePtr, int targetDestSize, int cLevel)
	{
		void* ptr = LZ4_initStreamHC.Invoke(state, 262200L);
		if (ptr == null)
		{
			return 0;
		}
		LZ4HC_init_internal.Invoke(ptr, source);
		LZ4_setCompressionLevel.Invoke(ptr, cLevel);
		return LZ4HC_compress_generic.Invoke(ptr, source, dest, sourceSizePtr, targetDestSize, cLevel, 2);
	}
}
