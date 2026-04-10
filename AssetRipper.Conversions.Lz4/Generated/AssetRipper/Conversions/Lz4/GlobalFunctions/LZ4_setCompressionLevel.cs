using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_setCompressionLevel
{
	public unsafe static void Invoke(void* LZ4_streamHCPtr, int compressionLevel)
	{
		int num = compressionLevel;
		if (num < 1)
		{
			num = 9;
		}
		if (num > 12)
		{
			num = 12;
		}
		unchecked
		{
			((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->compressionLevel = (short)num;
		}
	}
}
