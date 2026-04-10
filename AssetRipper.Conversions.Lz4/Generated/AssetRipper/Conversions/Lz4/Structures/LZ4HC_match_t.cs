using System.Runtime.InteropServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.Structures;

[StructLayout(LayoutKind.Explicit, Size = 12)]
[MangledName("struct.LZ4HC_match_t")]
public partial struct LZ4HC_match_t
{
	[FieldOffset(0)]
	public int strat;

	[FieldOffset(4)]
	public int nbSearches;

	[FieldOffset(8)]
	public int targetLength;
}
