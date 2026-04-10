using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_freeStreamDecode
{
	public unsafe static int Invoke(void* LZ4_stream)
	{
		if (LZ4_stream == null)
		{
			return 0;
		}
		free.Invoke(LZ4_stream);
		return 0;
	}
}
