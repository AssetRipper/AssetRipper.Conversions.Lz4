using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

[MangledName("LZ4_isAligned.1")]
[DemangledName("LZ4_isAligned.1")]
internal static partial class LZ4_isAligned_1
{
	public unsafe static int Invoke(void* ptr, long alignment)
	{
		return (unchecked((ulong)ptr & (ulong)(alignment - 1L)) == 0L) ? 1 : 0;
	}
}
