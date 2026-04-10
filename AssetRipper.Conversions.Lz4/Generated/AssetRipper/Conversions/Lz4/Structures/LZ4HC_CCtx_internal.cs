using System.Runtime.InteropServices;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.InlineArrays;

namespace AssetRipper.Conversions.Lz4.Structures;

[StructLayout(LayoutKind.Explicit, Size = 262192)]
[MangledName("struct.LZ4HC_CCtx_internal")]
public partial struct LZ4HC_CCtx_internal
{
	[FieldOffset(0)]
	public InlineArray32768_Int32 hashTable;

	[FieldOffset(131072)]
	public InlineArray65536_Int16 chainTable;

	[FieldOffset(262144)]
	public unsafe void* end;

	[FieldOffset(262152)]
	public unsafe void* prefixStart;

	[FieldOffset(262160)]
	public unsafe void* dictStart;

	[FieldOffset(262168)]
	public int dictLimit;

	[FieldOffset(262172)]
	public int lowLimit;

	[FieldOffset(262176)]
	public int nextToUpdate;

	[FieldOffset(262180)]
	public short compressionLevel;

	[FieldOffset(262182)]
	public sbyte favorDecSpeed;

	[FieldOffset(262183)]
	public sbyte dirty;

	[FieldOffset(262184)]
	public unsafe void* dictCtx;
}
