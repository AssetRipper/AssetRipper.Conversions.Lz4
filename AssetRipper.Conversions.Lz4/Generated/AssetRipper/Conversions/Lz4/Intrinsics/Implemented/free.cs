using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

internal static partial class free
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe static void Invoke(void* ptr)
	{
		IntrinsicFunctions.Free(ptr);
	}
}
