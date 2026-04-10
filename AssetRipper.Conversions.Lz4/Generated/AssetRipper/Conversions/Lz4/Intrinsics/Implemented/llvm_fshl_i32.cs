using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

[MangledName("llvm.fshl.i32")]
[DemangledName("llvm.fshl.i32")]
internal static partial class llvm_fshl_i32
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int Invoke(int parameter_0, int parameter_1, int parameter_2)
	{
		return NumericHelper.FShL(parameter_0, parameter_1, parameter_2);
	}
}
