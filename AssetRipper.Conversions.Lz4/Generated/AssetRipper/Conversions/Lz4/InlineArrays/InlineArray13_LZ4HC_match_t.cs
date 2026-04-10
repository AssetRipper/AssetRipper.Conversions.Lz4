using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using AssetRipper.Conversions.Lz4.Helpers;
using AssetRipper.Conversions.Lz4.Structures;

namespace AssetRipper.Conversions.Lz4.InlineArrays;

[InlineArray(13)]
public partial struct InlineArray13_LZ4HC_match_t : IEquatable<InlineArray13_LZ4HC_match_t>, IEqualityOperators<InlineArray13_LZ4HC_match_t, InlineArray13_LZ4HC_match_t, bool>, IEnumerable, IInlineArray<InlineArray13_LZ4HC_match_t, LZ4HC_match_t>
{
	private LZ4HC_match_t __element0;

	public static int Length => 13;

	public static bool operator ==(InlineArray13_LZ4HC_match_t x, InlineArray13_LZ4HC_match_t y)
	{
		return InlineArrayHelper.Equals<InlineArray13_LZ4HC_match_t, LZ4HC_match_t>(x, y);
	}

	public static bool operator !=(InlineArray13_LZ4HC_match_t x, InlineArray13_LZ4HC_match_t y)
	{
		return !(x == y);
	}

	public bool Equals(InlineArray13_LZ4HC_match_t other)
	{
		return this == other;
	}

	public override bool Equals(object other)
	{
		if (other is InlineArray13_LZ4HC_match_t)
		{
			return Equals((InlineArray13_LZ4HC_match_t)other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return this.GetHashCode<InlineArray13_LZ4HC_match_t, LZ4HC_match_t>();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<LZ4HC_match_t>)this).GetEnumerator();
	}
}
