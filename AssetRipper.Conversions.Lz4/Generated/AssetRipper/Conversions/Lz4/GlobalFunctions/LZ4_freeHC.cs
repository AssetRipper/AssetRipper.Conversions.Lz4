using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_freeHC
{
	public unsafe static int Invoke(void* LZ4HC_Data)
	{
		if (LZ4HC_Data == null)
		{
			return 0;
		}
		free.Invoke(LZ4HC_Data);
		return 0;
	}
}
