using System.Runtime.InteropServices;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;

namespace AssetRipper.Conversions.Lz4.Structures;

[StructLayout(LayoutKind.Explicit, Size = 16416)]
[MangledName("struct.LZ4_stream_t_internal")]
public partial struct LZ4_stream_t_internal
{
	[FieldOffset(0)]
	public InlineArray4096_Int32 hashTable;

	[FieldOffset(16384)]
	public unsafe void* dictionary;

	[FieldOffset(16392)]
	public unsafe void* dictCtx;

	[FieldOffset(16400)]
	public int currentOffset;

	[FieldOffset(16404)]
	public int tableType;

	[FieldOffset(16408)]
	public int dictSize;
}
