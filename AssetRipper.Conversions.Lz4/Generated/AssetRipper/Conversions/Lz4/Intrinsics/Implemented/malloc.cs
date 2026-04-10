using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

internal static partial class malloc
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe static void* Invoke(long size)
	{
		return IntrinsicFunctions.Alloc(size);
	}
}
