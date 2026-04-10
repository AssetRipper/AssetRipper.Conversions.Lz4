using AssetRipper.Conversions.Lz4.GlobalVariables;
using AssetRipper.Conversions.Lz4.Intrinsics.Implemented;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.GlobalFunctions;

internal static partial class LZ4_isLittleEndian
{
	public unsafe static int Invoke()
	{
		anon anon2 = default(anon);
		llvm_memcpy_p0_p0_i64.Invoke(&anon2, one.Pointer, 4L, isVolatile: false);
		return unchecked((byte)(*(sbyte*)(&anon2)));
	}
}
