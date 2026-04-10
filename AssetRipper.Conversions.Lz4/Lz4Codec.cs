using System;

namespace AssetRipper.Conversions.Lz4;

public static partial class Lz4Codec
{
	public static unsafe int LZ4_decompress_safe(ReadOnlySpan<byte> source, Span<byte> destination)
	{
		fixed (byte* pSource = source)
		fixed (byte* pDestination = destination)
		{
			return LZ4_decompress_safe(pSource, pDestination, source.Length, destination.Length);
		}
	}
}
