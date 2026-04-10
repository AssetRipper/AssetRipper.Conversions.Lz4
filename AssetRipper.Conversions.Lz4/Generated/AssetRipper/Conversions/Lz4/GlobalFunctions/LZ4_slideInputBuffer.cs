using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_slideInputBuffer
{
	public unsafe static void* Invoke(void* state)
	{
		return unchecked((LZ4_stream_t_internal*)state)->dictionary;
	}
}
