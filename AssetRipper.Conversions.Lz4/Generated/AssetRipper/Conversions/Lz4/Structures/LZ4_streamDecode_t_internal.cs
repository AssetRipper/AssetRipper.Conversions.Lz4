using System.Runtime.InteropServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.Structures;

[StructLayout(LayoutKind.Explicit, Size = 32)]
[MangledName("struct.LZ4_streamDecode_t_internal")]
public partial struct LZ4_streamDecode_t_internal
{
	[FieldOffset(0)]
	public unsafe void* externalDict;

	[FieldOffset(8)]
	public unsafe void* prefixEnd;

	[FieldOffset(16)]
	public long extDictSize;

	[FieldOffset(24)]
	public long prefixSize;
}
