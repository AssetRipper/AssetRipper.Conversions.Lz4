using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_freeStreamHC
{
	public unsafe static int Invoke(void* LZ4_streamHCPtr)
	{
		if (LZ4_streamHCPtr == null)
		{
			return 0;
		}
		free.Invoke(LZ4_streamHCPtr);
		return 0;
	}
}
