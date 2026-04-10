using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_favorDecompressionSpeed
{
	public unsafe static void Invoke(void* LZ4_streamHCPtr, int favor)
	{
		unchecked((LZ4HC_CCtx_internal*)LZ4_streamHCPtr)->favorDecSpeed = ((favor != 0) ? ((sbyte)1) : ((sbyte)0));
	}
}
