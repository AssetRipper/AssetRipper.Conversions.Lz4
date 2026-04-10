using System.Runtime.InteropServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.Structures;

[StructLayout(LayoutKind.Explicit, Size = 4)]
[MangledName("union.anon")]
public partial struct anon
{
	[FieldOffset(0)]
	public int field_0;
}
