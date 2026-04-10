using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

[MangledName("llvm.cttz.i32")]
[DemangledName("llvm.cttz.i32")]
internal static partial class llvm_cttz_i32
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Invoke(int parameter_0, bool parameter_1)
	{
		return NumericHelper.CtTz(parameter_0);
	}
}
