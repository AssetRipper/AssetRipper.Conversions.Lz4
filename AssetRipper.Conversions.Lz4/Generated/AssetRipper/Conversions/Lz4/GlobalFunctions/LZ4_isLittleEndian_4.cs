using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

[MangledName("LZ4_isLittleEndian.4")]
[DemangledName("LZ4_isLittleEndian.4")]
internal static partial class LZ4_isLittleEndian_4
{
	public unsafe static int Invoke()
	{
		anon anon2 = default(anon);
		llvm_memcpy_p0_p0_i64.Invoke(&anon2, _9.Pointer, 4L, isVolatile: false);
		return unchecked((byte)(*(sbyte*)(&anon2)));
	}
}
