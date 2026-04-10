using System.Runtime.InteropServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.Structures;

[StructLayout(LayoutKind.Explicit, Size = 16416)]
[MangledName("union.LZ4_stream_u")]
public partial struct LZ4_stream_u
{
	[FieldOffset(0)]
	public LZ4_stream_t_internal field_0;
}
