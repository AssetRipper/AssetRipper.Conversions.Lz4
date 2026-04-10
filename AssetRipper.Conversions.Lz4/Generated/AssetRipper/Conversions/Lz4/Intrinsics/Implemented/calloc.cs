using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;

namespace AssetRipper.Conversions.Lz4.Intrinsics.Implemented;

internal static partial class calloc
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe static void* Invoke(long elementCount, long elementSize)
	{
		return IntrinsicFunctions.CAlloc(elementCount, elementSize);
	}
}
