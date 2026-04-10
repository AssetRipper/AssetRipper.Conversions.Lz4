namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_resetStreamHC
{
	public unsafe static void Invoke(void* LZ4_streamHCPtr, int compressionLevel)
	{
		LZ4_initStreamHC.Invoke(LZ4_streamHCPtr, 262200L);
		LZ4_setCompressionLevel.Invoke(LZ4_streamHCPtr, compressionLevel);
	}
}
