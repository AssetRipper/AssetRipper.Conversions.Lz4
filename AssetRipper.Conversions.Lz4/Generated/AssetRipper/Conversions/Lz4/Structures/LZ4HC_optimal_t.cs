using System.Runtime.InteropServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.Structures;

[StructLayout(LayoutKind.Explicit, Size = 16)]
[MangledName("struct.LZ4HC_optimal_t")]
public partial struct LZ4HC_optimal_t
{
	[FieldOffset(0)]
	public int price;

	[FieldOffset(4)]
	public int off;

	[FieldOffset(8)]
	public int mlen;

	[FieldOffset(12)]
	public int litlen;
}
