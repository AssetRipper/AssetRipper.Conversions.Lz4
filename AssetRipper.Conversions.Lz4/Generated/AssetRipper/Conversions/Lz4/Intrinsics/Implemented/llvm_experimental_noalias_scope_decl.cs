using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

[MangledName("llvm.experimental.noalias.scope.decl")]
[DemangledName("llvm.experimental.noalias.scope.decl")]
internal static partial class llvm_experimental_noalias_scope_decl
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Invoke(object parameter)
	{
		IntrinsicFunctions.DoNothing(parameter);
	}
}
